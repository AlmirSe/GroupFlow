// low-level HTTP client. This is the ONLY place in the app that calls fetch().
// pages never talk to the network directly; they use the entity services
// (courseService, groupService, ...) which use this client.

import { API_BASE_URL } from './config'
import { tokenStorage } from './tokenStorage'

/** event fired when the server answers 401, so the app can log the user out. */
export const AUTH_EXPIRED_EVENT = 'groupflow:auth-expired'

/**
 * Error type thrown by every service call.
 * - status: HTTP status code (0 = network error)
 * - fieldErrors: { fieldName: "message" } from ASP.NET validation responses
 */
export class ApiError extends Error {
  constructor(message, status = 0, fieldErrors = {}) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.fieldErrors = fieldErrors
  }
}

/** Builds a URL with query parameters, skipping empty values. */
function buildUrl(path, query) {
  const params = new URLSearchParams()

  Object.entries(query ?? {}).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== '') {
      params.append(key, value)
    }
  })

  const queryString = params.toString()
  return `${API_BASE_URL}${path}${queryString ? `?${queryString}` : ''}`
}

/**
 * Converts ASP.NET validation errors ({ errors: { CourseName: ["..."] } })
 * into { courseName: "..." } so the keys match our form field names.
 */
function normalizeFieldErrors(errors) {
  if (!errors || typeof errors !== 'object') return {}

  return Object.fromEntries(
    Object.entries(errors).map(([key, messages]) => {
      const field = key.charAt(0).toLowerCase() + key.slice(1)
      const message = Array.isArray(messages) ? messages[0] : String(messages)
      return [field, message]
    }),
  )
}

/** Picks the most useful error message from the server response. */
function extractMessage(data, status) {
  if (typeof data === 'string' && data.trim()) return data
  if (data?.message) return data.message
  if (data?.detail) return data.detail
  if (data?.title) return data.title

  switch (status) {
    case 400: return 'The request was not valid.'
    case 401: return 'Your session has expired. Please log in again.'
    case 403: return 'You do not have permission to do this.'
    case 404: return 'The requested item was not found.'
    case 409: return 'The request conflicts with existing data.'
    default: return 'Something went wrong on the server. Please try again.'
  }
}

/**
 * Sends a JSON request to the API.
 * @param {string} path e.g. "/courses/3"
 * @param {{ method?: string, body?: unknown, query?: Record<string, unknown> }} options
 */
export async function request(path, { method = 'GET', body, query } = {}) {
  const headers = { Accept: 'application/json' }
  if (body !== undefined) headers['Content-Type'] = 'application/json'

  // Attach the login token so the API knows who we are.
  const token = tokenStorage.getToken()
  if (token) headers.Authorization = `Bearer ${token}`

  let response
  try {
    response = await fetch(buildUrl(path, query), {
      method,
      headers,
      body: body !== undefined ? JSON.stringify(body) : undefined,
    })
  } catch {
    throw new ApiError('Could not reach the server. Check that the API is running.', 0)
  }

  // 204 No Content: success without a body (typical for PUT/DELETE).
  if (response.status === 204) return null

  // Some error responses have an empty or non-JSON body.
  const text = await response.text()
  let data = null
  if (text) {
    try {
      data = JSON.parse(text)
    } catch {
      data = text
    }
  }

  if (!response.ok) {
    if (response.status === 401) {
      tokenStorage.clear()
      window.dispatchEvent(new Event(AUTH_EXPIRED_EVENT))
    }

    throw new ApiError(
      extractMessage(data, response.status),
      response.status,
      normalizeFieldErrors(data?.errors),
    )
  }

  return data
}