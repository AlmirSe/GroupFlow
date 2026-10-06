import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'

// TEMPORARY: quick demo login to test the auth logic.
// Replaced by a real login form with validation in the next step.
export function LoginPage() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const [error, setError] = useState(null)

  const loginAs = async (email, password) => {
    try {
      await login({ email, password })
      navigate('/')
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <div className="container" style={{ padding: '48px 16px' }}>
      <h1>Log in</h1>
      {error && <p style={{ color: 'var(--danger)' }}>{error}</p>}
      <div style={{ display: 'flex', gap: 8 }}>
        <button className="btn btn-primary" onClick={() => loginAs('admin@groupflow.no', 'Admin123')}>
          Log in as teacher
        </button>
        <button className="btn btn-secondary" onClick={() => loginAs('student@groupflow.no', 'Student123')}>
          Log in as student
        </button>
        <button className="btn btn-ghost" onClick={() => loginAs('admin@groupflow.no', 'wrong')}>
          Wrong password (test)
        </button>
      </div>
    </div>
  )
}