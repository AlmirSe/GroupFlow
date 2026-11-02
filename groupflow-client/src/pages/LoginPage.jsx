import { useState } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'
import { useForm } from '../hooks/useForm'
import { validateLogin } from '../utils/validation'
import { FormField } from '../components/FormField'
import { Alert } from '../components/Alert'
import { USE_MOCK } from '../services/config'

export function LoginPage() {
  const { user, login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const [submitting, setSubmitting] = useState(false)
  const [error, setError] = useState(null)
  const form = useForm({ email: '', password: '' }, validateLogin)

  // Already logged in: go straight into the app.
  if (user) return <Navigate to="/" replace />

  const handleSubmit = async (event) => {
    event.preventDefault()
    if (!form.validateAll()) return

    setSubmitting(true)
    setError(null)
    try {
      await login({ email: form.values.email.trim(), password: form.values.password })
      // Go back to the page the user tried to open before logging in.
      navigate(location.state?.from ?? '/', { replace: true })
    } catch (err) {
      setError(err.message)
      setSubmitting(false)
    }
  }

  return (
    <div className="auth-page">
      <div className="auth-card">
        <div className="auth-brand">
          <span className="brand-mark">G</span>
          <span>GroupFlow</span>
        </div>
        <h1>Welcome back</h1>
        <p className="muted">Log in to manage your courses and groups.</p>

        {error && <Alert type="error" onClose={() => setError(null)}>{error}</Alert>}

        <form onSubmit={handleSubmit} noValidate>
          <FormField
            label="Email"
            name="email"
            type="email"
            autoComplete="email"
            value={form.values.email}
            onChange={form.handleChange}
            onBlur={form.handleBlur}
            error={form.errorFor('email')}
          />
          <FormField
            label="Password"
            name="password"
            type="password"
            autoComplete="current-password"
            value={form.values.password}
            onChange={form.handleChange}
            onBlur={form.handleBlur}
            error={form.errorFor('password')}
          />
          <button type="submit" className="btn btn-primary btn-block" disabled={submitting}>
            {submitting ? 'Logging in…' : 'Log in'}
          </button>
        </form>

        <p className="auth-switch">
          No account yet? <Link to="/register">Create one</Link>
        </p>

        {/* Demo accounts are only shown when running with mock data */}
        {USE_MOCK && (
          <div className="demo-accounts">
            <strong>Demo accounts</strong>
            <span>Teacher: admin@groupflow.no / Admin123</span>
            <span>Student: student@groupflow.no / Student123</span>
          </div>
        )}
      </div>
    </div>
  )
}