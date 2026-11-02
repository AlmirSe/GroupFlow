import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { useForm } from '../hooks/useForm'
import { getCourse, createCourse, updateCourse } from '../services/courseService'
import { validateCourse } from '../utils/validation'
import { semesterOptions, formatSemester } from '../utils/semesters'
import { PageHeader } from '../components/PageHeader'
import { FormField } from '../components/FormField'
import { Alert } from '../components/Alert'
import { LoadingState } from '../components/LoadingState'
import { ErrorState } from '../components/ErrorState'

/**
 * One form for both creating and editing a course:
 *   /courses/new       → create
 *   /courses/:id/edit  → edit (the id comes from the URL)
 */
export function CourseFormPage() {
  const { id } = useParams()
  const isEdit = Boolean(id)
  const navigate = useNavigate()

  const form = useForm({ courseName: '', semester: '' }, validateCourse)
  const { reset } = form
  const [joinCode, setJoinCode] = useState('')
  const [loading, setLoading] = useState(isEdit)
  const [loadError, setLoadError] = useState(null)
  const [submitError, setSubmitError] = useState(null)
  const [submitting, setSubmitting] = useState(false)

  // When editing: load the existing course and fill in the form.
  useEffect(() => {
    if (!isEdit) return
    let cancelled = false

    getCourse(id)
      .then((course) => {
        if (cancelled) return
        reset({ courseName: course.courseName, semester: course.semester })
        setJoinCode(course.joinCode)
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
      courseName: form.values.courseName.trim(),
      semester: form.values.semester,
    }

    setSubmitting(true)
    setSubmitError(null)
    try {
      if (isEdit) {
        // The join code is not editable, but the API model expects it.
        await updateCourse(id, { ...dto, joinCode })
        navigate('/courses', { state: { message: `"${dto.courseName}" was updated.` } })
      } else {
        const created = await createCourse(dto)
        navigate('/courses', {
          state: { message: `"${created.courseName}" was created. Join code: ${created.joinCode}` },
        })
      }
    } catch (err) {
      // Validation errors from the server are shown under the right field.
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
        eyebrow="Courses"
        title={isEdit ? 'Edit course' : 'New course session'}
        description={
          isEdit
            ? 'Change the course name or semester. The join code stays the same.'
            : 'A unique join code is generated automatically when the course is created.'
        }
      />

      <form className="form-card" onSubmit={handleSubmit} noValidate>
        {submitError && (
          <Alert type="error" onClose={() => setSubmitError(null)}>{submitError}</Alert>
        )}

        <FormField
          label="Course name"
          name="courseName"
          placeholder="e.g. Web Applications"
          value={form.values.courseName}
          onChange={form.handleChange}
          onBlur={form.handleBlur}
          error={form.errorFor('courseName')}
        />

        <FormField
          as="select"
          label="Semester"
          name="semester"
          value={form.values.semester}
          onChange={form.handleChange}
          onBlur={form.handleBlur}
          error={form.errorFor('semester')}
        >
          <option value="">Choose semester…</option>
          {semesterOptions(1, 2).map((s) => (
            <option key={s} value={s}>{formatSemester(s)} ({s})</option>
          ))}
        </FormField>

        {isEdit && (
          <p className="muted">
            Join code: <code className="join-code">{joinCode}</code>
          </p>
        )}

        <div className="form-actions">
          <Link to="/courses" className="btn btn-secondary">Cancel</Link>
          <button type="submit" className="btn btn-primary" disabled={submitting}>
            {submitting ? 'Saving…' : isEdit ? 'Save changes' : 'Create course'}
          </button>
        </div>
      </form>
    </div>
  )
}