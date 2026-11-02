import { useState } from 'react'
import { NavLink, Outlet, useNavigate } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'

/**
 * Shared page frame for all logged-in pages:
 * navigation bar on top, page content in the middle, footer at the bottom.
 * <Outlet /> is where React Router renders the current page.
 */
export function Layout() {
  const [menuOpen, setMenuOpen] = useState(false)
  const closeMenu = () => setMenuOpen(false)

    const { user, isAdmin, logout } = useAuth()
  const navigate = useNavigate()

  const handleLogout = () => {
    logout()
    navigate('/login')
  }

  return (
    <div className="app-shell">
      <header className="navbar">
        <div className="container navbar-inner">
          <NavLink to="/" className="brand" onClick={closeMenu}>
            <span className="brand-mark">G</span>
            GroupFlow
          </NavLink>

          {/* Menu button, only visible on small screens */}
          <button
            type="button"
            className="menu-toggle"
            aria-expanded={menuOpen}
            onClick={() => setMenuOpen((open) => !open)}
          >
            {menuOpen ? 'Close' : 'Menu'}
          </button>

                    <nav className={`nav ${menuOpen ? 'nav-open' : ''}`}>
            <NavLink to="/" end onClick={closeMenu}>Dashboard</NavLink>
            <NavLink to="/courses" onClick={closeMenu}>Courses</NavLink>
            {isAdmin && <NavLink to="/members" onClick={closeMenu}>Members</NavLink>}

            {/* Conditional rendering: different content when logged in or not */}
            <div className="nav-user">
              {user ? (
                <>
                  <span className="nav-email">{user.email}</span>
                  <span className={`badge ${isAdmin ? 'badge-primary' : 'badge-neutral'}`}>
                    {isAdmin ? 'Teacher' : 'Student'}
                  </span>
                  <button type="button" className="btn btn-ghost btn-sm" onClick={handleLogout}>
                    Log out
                  </button>
                </>
              ) : (
                <NavLink to="/login" onClick={closeMenu}>Log in</NavLink>
              )}
            </div>
          </nav>
        </div>
      </header>

      <main className="main">
        <div className="container">
          <Outlet />
        </div>
      </main>

      <footer className="footer">
        <div className="container">
          <strong>GroupFlow</strong> · course and group management
        </div>
      </footer>
    </div>
  )
}