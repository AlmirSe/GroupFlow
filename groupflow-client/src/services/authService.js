// Authentication service: login / register.
// Returns { token, email, role } on success, the same shape for mock and real API.

import { request, ApiError } from './httpClient'
import { USE_MOCK } from './config'
import { mockAuth } from './mock/mockAuth'

/**
 * ASP.NET Identity returns errors with codes as keys, e.g. "DuplicateUserName"
 * or "PasswordRequiresUpper". Map them to the fields in our form.
 */
function toFormErrors(fieldErrors) {
  const result = {}
  Object.entries(fieldErrors).forEach(([code, message]) => {
    const field = code.toLowerCase().includes('password') ? 'password' : 'email'
    if (!result[field]) result[field] = message
  })
  return result
}

async function login({ email, password }) {
  try {
    // POST /api/auth/login → { tokenType, accessToken, expiresIn, refreshToken }
    const data = await request('/auth/login', { method: 'POST', body: { email, password } })
    return {
      token: data.accessToken,
      email: email.trim().toLowerCase(),
      // The API has no roles: every logged-in user may do everything
      // (allowed by the assignment: "assume all users as admins").
      role: 'Admin',
    }
  } catch (err) {
    if (err.status === 401) throw new ApiError('Invalid email or password.', 401)
    throw err
  }
}

async function register({ email, password }) {
  try {
    // POST /api/auth/register → 200 with an empty body
    await request('/auth/register', { method: 'POST', body: { email, password } })
  } catch (err) {
    if (err.status === 400) {
      const fieldErrors = toFormErrors(err.fieldErrors)
      const firstMessage = Object.values(fieldErrors)[0] ?? err.message
      throw new ApiError(firstMessage, 400, fieldErrors)
    }
    throw err
  }
  // Registering does not log the user in, so we log in right after.
  return login({ email, password })
}

const httpAuthService = { login, register }

export const authService = USE_MOCK ? mockAuth : httpAuthService