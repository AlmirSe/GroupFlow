import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { useForm } from '../hooks/useForm'
import { useAsync } from '../hooks/useAsync'
import { getMember, createMember, updateMember } from '../services/memberService'
import { getCourses } from '../services/courseService'
import { validateMember } from '../utils/validation'
import { PageHeader } from '../components/PageHeader'
import { FormField } from '../components/FormField'
import { Alert } from '../components/Alert'
import { LoadingState } from '../components/LoadingState'
import { ErrorState } from '../components/ErrorState'

/**
 * One form for both adding and editing a student:
 *   /members/new             → add (optional ?courseId=1 to preselect a course)
 *   /members/:id/edit        → edit
 */
export function MemberFormPage() {
  const { id } = useParams()
  const [searchParams] = useSearchParams()
  const isEdit = Boolean(id)
  const navigate = useNavigate()

  const form = useForm(
    { name: '', email: '', courseSessionId: searchParams.get('courseId') ?? '' },
    validateMember,
  )
  const { reset } = form

  // Courses for the dropdown.
  const { data: courses } = useAsync(getCourses)

  const [loading, setLoading] = useState(isEdit)
  const [loadError, setLoadError] = useState(null)
  const [submitError, setSubmitError] = useState(null)
  const [submitting, setSubmitting] = useState(false)

  // When editing: load the student and fill in the form.
  useEffect(() => {
    if (!isEdit) return
    let cancelled = false

    getMember(id)
      .then((m) => {
        if (cancelled) return
        reset({ name: m.name, email: m.email, courseSessionId: String(m.courseSessionId) })
      })
      .catch((err) => !cancelled && setLoadError(err))
      .finally(() => !cancelled && setLoading(false))

    return () => {
      cancelled = true
    }
  }, [id, isEdit, reset])

  const handleSubmit = async (event) => {
    event.preventDefault()
    if (!form.validateAll()) return

    const dto = {
      name: form.values.name.trim(),
      email: form.values.email.trim().toLowerCase(),
      courseSessionId: Number(form.values.courseSessionId),
    }

    setSubmitting(true)
    setSubmitError(null)
    try {
      if (isEdit) {
        await updateMember(id, dto)
        navigate('/members', { state: { message: `${dto.name} was updated.` } })
      } else {
        await createMember(dto)
        navigate('/members', { state: { message: `${dto.name} was added.` } })
      }
    } catch (err) {
      form.setServerErrors(err.fieldErrors ?? {})
      setSubmitError(err.message)
      setSubmitting(false)
    }
  }

  if (loading) return <LoadingState />
  if (loadError) return <ErrorState error={loadError} />

  return (
    <div className="form-page">
      <PageHeader
        eyebrow="Members"
        title={isEdit ? 'Edit student' : 'Add student'}
        description="Register a student in a course session."
      />

      <form className="form-card" onSubmit={handleSubmit} noValidate>
        {submitError && (
          <Alert type="error" onClose={() => setSubmitError(null)}>{submitError}</Alert>
        )}

        <FormField
          label="Full name"
          name="name"
          autoComplete="name"
          value={form.values.name}
          onChange={form.handleChange}
          onBlur={form.handleBlur}
          error={form.errorFor('name')}
        />
        <FormField
          label="Email"
          name="email"
          type="email"
          autoComplete="email"
          hint="Use the same email the student logs in with."
          value={form.values.email}
          onChange={form.handleChange}
          onBlur={form.handleBlur}
          error={form.errorFor('email')}
        />
        <FormField
          as="select"
          label="Course"
          name="courseSessionId"
          value={form.values.courseSessionId}
          onChange={form.handleChange}
          onBlur={form.handleBlur}
          error={form.errorFor('courseSessionId')}
        >
          <option value="">{courses ? 'Choose course…' : 'Loading courses…'}</option>
          {courses?.map((c) => (
            <option key={c.id} value={c.id}>{c.courseName} ({c.semester})</option>
          ))}
        </FormField>

        <div className="form-actions">
          <Link to="/members" className="btn btn-secondary">Cancel</Link>
          <button type="submit" className="btn btn-primary" disabled={submitting}>
            {submitting ? 'Saving…' : isEdit ? 'Save changes' : 'Add student'}
          </button>
        </div>
      </form>
    </div>
  )
}