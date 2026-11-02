import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'

/**
 * Client-side route guard.
 * Not logged in → redirect to /login, and come back here after logging in.
 * NOTE: The API must enforce the same rule with [Authorize]; this only improves UX.
 */
export function ProtectedRoute() {
  const { user } = useAuth()
  const location = useLocation()

  if (!user) {
    return <Navigate to="/login" replace state={{ from: location.pathname }} />
  }

  return <Outlet />
}