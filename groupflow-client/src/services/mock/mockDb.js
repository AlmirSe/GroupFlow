// tiny in-browser "database" for the mock backend
// lets the React app be developed before the real ASP.NET API is ready.
// data is kept in localStorage so it survives page reloads.

import { ApiError } from '../httpClient'
import { tokenStorage } from '../tokenStorage'
import { createSeedData } from './seedData'

const DB_KEY = 'groupflow.mockdb.v1'
const LATENCY_MS = 250

let memoryDb = null

export function loadDb() {
  if (memoryDb) return memoryDb
  try {
    const raw = localStorage.getItem(DB_KEY)
    // new collections added to the seed data later are filled in automatically.
    memoryDb = { ...createSeedData(), ...(raw ? JSON.parse(raw) : {}) }
  } catch {
    memoryDb = createSeedData()
  }
  return memoryDb
}

export function saveDb(db) {
  memoryDb = db
  try {
    localStorage.setItem(DB_KEY, JSON.stringify(db))
  } catch {
    // Storage blocked: data only lives until reload.
  }
}

/** Resets all mock data to the seed data */
export function resetDb() {
  saveDb(createSeedData())
}

/** next free id in a list (like an auto-increment column). */
export function nextId(items) {
  return items.reduce((max, item) => Math.max(max, item.id), 0) + 1
}

/** returns the logged-in user, or throws 401 (like [Authorize] on the API). */
export function currentUser(db) {
  const token = tokenStorage.getToken()
  const email = token?.startsWith('mock-token:') ? token.slice('mock-token:'.length) : null
  const user = db.users.find((u) => u.email === email)
  if (!user) throw new ApiError('You must be logged in.', 401)
  return user
}

/** Throws 403 unless the user is a teacher (like [Authorize(Roles = "Admin")]). */
export function requireAdmin(user) {
  if (user.role !== 'Admin') {
    throw new ApiError('Only teachers (admins) can do this.', 403)
  }
}

/**
 * Wraps a mock endpoint so it behaves like a real HTTP call:
 * it is async, has a small delay, and returns a copy of the data.
 */
export function handle(fn) {
  return (...args) =>
    new Promise((resolve, reject) => {
      setTimeout(() => {
        try {
          const result = fn(loadDb(), ...args)
          resolve(result === undefined ? null : structuredClone(result))
        } catch (error) {
          reject(error instanceof ApiError ? error : new ApiError('Unexpected error in mock API.', 500))
        }
      }, LATENCY_MS)
    })
}