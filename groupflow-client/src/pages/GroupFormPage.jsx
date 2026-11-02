import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { useForm } from '../hooks/useForm'
import { getGroup, createGroup, updateGroup } from '../services/groupService'
import { validateGroup } from '../utils/validation'
import { PageHeader } from '../components/PageHeader'
import { FormField } from '../components/FormField'
import { Alert } from '../components/Alert'
import { LoadingState } from '../components/LoadingState'
import { ErrorState } from '../components/ErrorState'

/**
 * One form for both creating and editing a group:
 *   /courses/:courseId/groups/new → create a group in that course
 *   /groups/:id/edit              → edit an existing group
 */
export function GroupFormPage() {
  const { id, courseId: courseIdFromUrl } = useParams()
  const isEdit = Boolean(id)
  const navigate = useNavigate()

  const form = useForm({ groupName: '', projectTopic: '' }, validateGroup)
  const { reset } = form
  // When editing, the course id comes from the loaded group instead of the URL.
  const [courseId, setCourseId] = useState(courseIdFromUrl)
  const [loading, setLoading] = useState(isEdit)
  const [loadError, setLoadError] = useState(null)
  const [submitError, setSubmitError] = useState(null)
  const [submitting, setSubmitting] = useState(false)

  useEffect(() => {
    if (!isEdit) return
    let cancelled = false

    getGroup(id)
      .then((group) => {
        if (cancelled) return
        reset({ groupName: group.groupName, projectTopic: group.projectTopic })
        setCourseId(String(group.courseSessionId))
      })
      .catch((err) => !cancelled && setLoadError(err))
      .finally(() => !cancelled && setLoading(false))

    return () => {
      cancelled = true
    }
  }, [id, isEdit, reset])

  const backTo = `/courses/${courseId}/groups`

  const handleSubmit = async (event) => {
    event.preventDefault()
    if (!form.validateAll()) return

    // Same shape as SaveStudentGroupDto in the API.
    const dto = {
      groupName: form.values.groupName.trim(),
      projectTopic: form.values.projectTopic.trim(),
      courseSessionId: Number(courseId),
    }

    setSubmitting(true)
    setSubmitError(null)
    try {
      if (isEdit) {
        await updateGroup(id, dto)
        navigate(backTo, { state: { message: `"${dto.groupName}" was updated.` } })
      } else {
        await createGroup(dto)
        navigate(backTo, { state: { message: `"${dto.groupName}" was created.` } })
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
        eyebrow="Groups"
        title={isEdit ? 'Edit group' : 'New group'}
        description="Give the group a name and describe what you will work on."
      />

      <form className="form-card" onSubmit={handleSubmit} noValidate>
        {submitError && (
          <Alert type="error" onClose={() => setSubmitError(null)}>{submitError}</Alert>
        )}

        <FormField
          label="Group name"
          name="groupName"
          placeholder="e.g. Team Alpha"
          value={form.values.groupName}
          onChange={form.handleChange}
          onBlur={form.handleBlur}
          error={form.errorFor('groupName')}
        />

        <FormField
          as="textarea"
          rows={3}
          label="Project topic"
          name="projectTopic"
          placeholder="e.g. Study room booking tool"
          hint={`${form.values.projectTopic.length} / 200 characters`}
          value={form.values.projectTopic}
          onChange={form.handleChange}
          onBlur={form.handleBlur}
          error={form.errorFor('projectTopic')}
        />

        <div className="form-actions">
          <Link to={backTo} className="btn btn-secondary">Cancel</Link>
          <button type="submit" className="btn btn-primary" disabled={submitting}>
            {submitting ? 'Saving…' : isEdit ? 'Save changes' : 'Create group'}
          </button>
        </div>
      </form>
    </div>
  )
}