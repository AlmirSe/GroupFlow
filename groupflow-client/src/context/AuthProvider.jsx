
import { useCallback, useEffect, useMemo, useState } from 'react'
import { AuthContext } from './authContext'
import { authService } from '../services/authService'
import { tokenStorage } from '../services/tokenStorage'
import { AUTH_EXPIRED_EVENT } from '../services/httpClient'

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => tokenStorage.load())

  const startSession = useCallback((session) => {
    tokenStorage.save(session)
    setUser(session)
    return session
  }, [])

  const login = useCallback(
    async (credentials) => startSession(await authService.login(credentials)),
    [startSession],
  )

  const register = useCallback(
    async (data) => startSession(await authService.register(data)),
    [startSession],
  )

  const logout = useCallback(() => {
    tokenStorage.clear()
    setUser(null)
  }, [])

  useEffect(() => {
    window.addEventListener(AUTH_EXPIRED_EVENT, logout)
    return () => window.removeEventListener(AUTH_EXPIRED_EVENT, logout)
  }, [logout])

  const value = useMemo(
    () => ({ user, isAdmin: user?.role === 'Admin', login, register, logout }),
    [user, login, register, logout],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
