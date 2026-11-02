import { Navigate, Outlet, useLocation } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'

/**
 * Client-side route guard.
 * - Not logged in → redirect to /login, and come back here after logging in.
 * - requireAdmin and the user is not a teacher → send back to the dashboard.
 * NOTE: The API must enforce the same rules with [Authorize]; this only improves UX.
 */
export function ProtectedRoute({ requireAdmin = false }) {
  const { user, isAdmin } = useAuth()
  const location = useLocation()

  if (!user) {
    return <Navigate to="/login" replace state={{ from: location.pathname }} />
  }

  if (requireAdmin && !isAdmin) {
    return <Navigate to="/" replace />
  }

  return <Outlet />
}