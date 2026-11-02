import { useCallback, useState } from 'react'
import { Link, useLocation, useParams } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'
import { useAsync } from '../hooks/useAsync'
import { useDebounce } from '../hooks/useDebounce'
import { getCourse } from '../services/courseService'
import { getGroups, deleteGroup } from '../services/groupService'
import { PageHeader } from '../components/PageHeader'
import { LoadingState } from '../components/LoadingState'
import { ErrorState } from '../components/ErrorState'
import { EmptyState } from '../components/EmptyState'
import { ConfirmDialog } from '../components/ConfirmDialog'
import { Alert } from '../components/Alert'
import { formatSemester } from '../utils/semesters'

/** All groups in one course: /courses/:courseId/groups */
export function GroupsPage() {
  const { courseId } = useParams()
  const { isAdmin } = useAuth()

  // Success message sent from the group form after create/edit.
  const location = useLocation()
  const [successMessage, setSuccessMessage] = useState(location.state?.message ?? null)

  // The course, for the page title.
  const loadCourse = useCallback(() => getCourse(courseId), [courseId])
  const courseState = useAsync(loadCourse)

  // Multi-parameter search, done on the SERVER:
  // GET /api/StudentGroups?courseSessionId=1&groupName=...&projectTopic=...
  const [search, setSearch] = useState('')
  const [topic, setTopic] = useState('')
  const debouncedSearch = useDebounce(search)
  const debouncedTopic = useDebounce(topic)

  const loadGroups = useCallback(
    () => getGroups({ courseSessionId: courseId, groupName: debouncedSearch, projectTopic: debouncedTopic }),
    [courseId, debouncedSearch, debouncedTopic],
  )
  const { data: groups, loading, error, reload } = useAsync(loadGroups)

  // Delete flow (teachers only).
  const [pendingDelete, setPendingDelete] = useState(null)
  const [deleting, setDeleting] = useState(false)
  const [deleteError, setDeleteError] = useState(null)

  const confirmDelete = async () => {
    setDeleting(true)
    setDeleteError(null)
    try {
      await deleteGroup(pendingDelete.id)
      setSuccessMessage(`"${pendingDelete.groupName}" was deleted.`)
      setPendingDelete(null)
      await reload()
    } catch (err) {
      setDeleteError(err.message)
      setPendingDelete(null)
    } finally {
      setDeleting(false)
    }
  }

  const hasFilters = search !== '' || topic !== ''
  const clearFilters = () => {
    setSearch('')
    setTopic('')
  }

  if (courseState.error) return <ErrorState error={courseState.error} onRetry={courseState.reload} />

  const course = courseState.data

  return (
    <>
      <Link to="/courses" className="back-link">← All courses</Link>

      <PageHeader
        eyebrow={course ? `${course.courseName} · ${formatSemester(course.semester)}` : 'Groups'}
        title="Groups"
        description="Find a group for your project, or create a new one."
        actions={
          <Link to={`/courses/${courseId}/groups/new`} className="btn btn-primary">+ New group</Link>
        }
      />

      {successMessage && (
        <Alert type="success" onClose={() => setSuccessMessage(null)}>{successMessage}</Alert>
      )}
      {deleteError && (
        <Alert type="error" title="Could not delete group" onClose={() => setDeleteError(null)}>
          {deleteError}
        </Alert>
      )}

      <div className="filter-bar">
        <input
          type="search"
          className="control"
          placeholder="Group name…"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          aria-label="Search by group name"
        />
        <input
          type="search"
          className="control"
          placeholder="Project topic…"
          value={topic}
          onChange={(e) => setTopic(e.target.value)}
          aria-label="Search by project topic"
        />
        {hasFilters && (
          <button type="button" className="btn btn-ghost" onClick={clearFilters}>Clear</button>
        )}
      </div>

      {loading && !groups && <LoadingState />}
      {error && <ErrorState error={error} onRetry={reload} />}

      {groups && groups.length === 0 && (
        <EmptyState
          title={hasFilters ? 'No groups match your search' : 'No groups yet'}
          text={hasFilters ? 'Try another name or topic.' : 'Be the first to create a group in this course.'}
          action={
            hasFilters ? (
              <button type="button" className="btn btn-secondary" onClick={clearFilters}>Clear filters</button>
            ) : (
              <Link to={`/courses/${courseId}/groups/new`} className="btn btn-primary">Create group</Link>
            )
          }
        />
      )}

      {groups && groups.length > 0 && (
        <div className="card-grid">
          {groups.map((group) => (
            <article key={group.id} className="card group-card">
              <h3>{group.groupName}</h3>
              <p className="muted">{group.projectTopic}</p>

              {/* Only teachers can edit and delete groups */}
              {isAdmin && (
                <div className="card-actions">
                  <Link to={`/groups/${group.id}/edit`} className="btn btn-ghost btn-sm">Edit</Link>
                  <button
                    type="button"
                    className="btn btn-danger-ghost btn-sm"
                    onClick={() => setPendingDelete(group)}
                  >
                    Delete
                  </button>
                </div>
              )}
            </article>
          ))}
        </div>
      )}

      <ConfirmDialog
        open={pendingDelete !== null}
        title="Delete group?"
        message={`"${pendingDelete?.groupName}" will be permanently deleted. Its members will be without a group.`}
        busy={deleting}
        onConfirm={confirmDelete}
        onCancel={() => setPendingDelete(null)}
      />
    </>
  )
}