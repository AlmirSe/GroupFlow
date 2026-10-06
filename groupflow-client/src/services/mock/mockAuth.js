// Mock version of POST /api/auth/login and /api/auth/register.

import { ApiError } from '../httpClient'
import { handle, nextId, saveDb } from './mockDb'

export const mockAuth = {
  login: handle((db, { email, password }) => {
    const user = db.users.find((u) => u.email === email?.trim().toLowerCase())
    if (!user || user.password !== password) {
      throw new ApiError('Invalid email or password.', 401)
    }
    return { token: `mock-token:${user.email}`, email: user.email, role: user.role }
  }),

  register: handle((db, { email, password }) => {
    const normalized = email.trim().toLowerCase()
    if (db.users.some((u) => u.email === normalized)) {
      throw new ApiError('An account with this email already exists.', 409, {
        email: 'An account with this email already exists.',
      })
    }
    // New accounts are always students. Teachers are created on the server.
    const user = { id: nextId(db.users), email: normalized, password, role: 'Student' }
    saveDb({ ...db, users: [...db.users, user] })
    return { token: `mock-token:${user.email}`, email: user.email, role: user.role }
  }),
}