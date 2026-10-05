// stores the logged-in session (JWT token + basic user info) in localStorage.
// every access is wrapped in try/catch because storage can be blocked
// (private browsing, strict browser settings).

const STORAGE_KEY = 'groupflow.session'

export const tokenStorage = {
  /** @returns {{ token: string, email: string, role: string } | null} */
  load() {
    try {
      const raw = localStorage.getItem(STORAGE_KEY)
      return raw ? JSON.parse(raw) : null
    } catch {
      return null
    }
  },

  save(session) {
    try {
      localStorage.setItem(STORAGE_KEY, JSON.stringify(session))
    } catch {
      // Ignore: the session will only live in memory.
    }
  },

  clear() {
    try {
      localStorage.removeItem(STORAGE_KEY)
    } catch {
      // Ignore
    }
  },

  getToken() {
    return this.load()?.token ?? null
  },
}