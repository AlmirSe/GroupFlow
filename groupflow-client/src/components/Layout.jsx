import { useState } from 'react'
import { NavLink, Outlet } from 'react-router-dom'

/**
 * Shared page frame for all logged-in pages:
 * navigation bar on top, page content in the middle, footer at the bottom.
 * <Outlet /> is where React Router renders the current page.
 */
export function Layout() {
  const [menuOpen, setMenuOpen] = useState(false)
  const closeMenu = () => setMenuOpen(false)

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