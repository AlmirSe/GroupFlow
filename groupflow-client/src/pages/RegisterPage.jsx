import { useState } from 'react'
import { Link, Navigate, useNavigate } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'
import { useForm } from '../hooks/useForm'
import { validateRegister } from '../utils/validation'
import { FormField } from '../components/FormField'
import { Alert } from '../components/Alert'

export function RegisterPage() {
  const { user, register } = useAuth()
  const navigate = useNavigate()
  const [submitting, setSubmitting] = useState(false)
  const [error, setError] = useState(null)
  const form = useForm({ email: '', password: '', confirmPassword: '' }, validateRegister)

  if (user) return <Navigate to="/" replace />

  const handleSubmit = async (event) => {
    event.preventDefault()
    if (!form.validateAll()) return

    setSubmitting(true)
    setError(null)
    try {
      await register({ email: form.values.email.trim(), password: form.values.password })
      navigate('/', { replace: true })
    } catch (err) {
      // Show server errors (e.g. "email already exists") under the right field.
      form.setServerErrors(err.fieldErrors ?? {})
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
        <h1>Create account</h1>
        <p className="muted">Create an account to manage courses and groups.</p>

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
            autoComplete="new-password"
            hint="At least 6 characters, with an uppercase letter, a lowercase letter, a digit and a special character."
            value={form.values.password}
            onChange={form.handleChange}
            onBlur={form.handleBlur}
            error={form.errorFor('password')}
          />
          <FormField
            label="Confirm password"
            name="confirmPassword"
            type="password"
            autoComplete="new-password"
            value={form.values.confirmPassword}
            onChange={form.handleChange}
            onBlur={form.handleBlur}
            error={form.errorFor('confirmPassword')}
          />
          <button type="submit" className="btn btn-primary btn-block" disabled={submitting}>
            {submitting ? 'Creating account…' : 'Create account'}
          </button>
        </form>

        <p className="auth-switch">
          Already have an account? <Link to="/login">Log in</Link>
        </p>
      </div>
    </div>
  )
}