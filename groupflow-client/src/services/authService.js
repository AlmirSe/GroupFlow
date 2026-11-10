
import { request, ApiError } from './httpClient'
import { USE_MOCK } from './config'
import { mockAuth } from './mock/mockAuth'
import { tokenStorage } from './tokenStorage'

// Map ASP.NET Identity validation errors to form fields.
function toFormErrors(fieldErrors = {}) {
  const result = {}

  Object.entries(fieldErrors).forEach(([code, message]) => {
    const field = code.toLowerCase().includes('password')
      ? 'password'
      : 'email'

    if (!result[field]) {
      result[field] = message
    }
  })

  return result
}

async function login({ email, password }) {
  try {
    const response = await request('/auth/login?useCookies=false', {
      method: 'POST',
      body: { email, password },
    })

    const token = response.accessToken

    // Save token so /auth/me can authenticate.
    tokenStorage.save({
      token,
      email: email.trim().toLowerCase(),
      role: 'Student',
    })

    try {
      // Read the actual role from ASP.NET Identity.
      const profile = await request('/auth/me')

      return {
        token,
        email: profile.email,
        role: profile.role,
      }
    } catch (error) {
      tokenStorage.clear()
      throw error
    }
  } catch (err) {
    if (err.status === 401) {
      throw new ApiError('Invalid email or password.', 401)
    }

    throw err
  }
}

async function register({ email, password }) {
  try {
    await request('/auth/register', {
      method: 'POST',
      body: { email, password },
    })
  } catch (err) {
    if (err.status === 400) {
      const fieldErrors = toFormErrors(err.fieldErrors)
      const firstMessage =
        Object.values(fieldErrors)[0] ?? err.message

      throw new ApiError(firstMessage, 400, fieldErrors)
    }

    throw err
  }

  return login({ email, password })
}

const httpAuthService = {
  login,
  register,
}

export const authService = USE_MOCK
  ? mockAuth
  : httpAuthService
