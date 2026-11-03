import { useMemo, useState } from 'react'
import { Link, useLocation } from 'react-router-dom'
import { useAsync } from '../hooks/useAsync'
import { getMembers, deleteMember } from '../services/memberService'
import { getCourses } from '../services/courseService'
import { PageHeader } from '../components/PageHeader'
import { LoadingState } from '../components/LoadingState'
import { ErrorState } from '../components/ErrorState'
import { EmptyState } from '../components/EmptyState'
import { ConfirmDialog } from '../components/ConfirmDialog'
import { Alert } from '../components/Alert'

// Load members and courses at the same time (in parallel).
// Defined outside the component so the function never changes between renders.
async function loadMembersAndCourses() {
  const [members, courses] = await Promise.all([getMembers(), getCourses()])
  return { members, courses }
}

/** Teacher page: every student registered in a course. */
export function MembersPage() {
  const location = useLocation()
  const [successMessage, setSuccessMessage] = useState(location.state?.message ?? null)

  const { data, loading, error, reload } = useAsync(loadMembersAndCourses)
  const members = data?.members
  const courses = useMemo(() => data?.courses ?? [], [data])

  // Look up a course name from its id, for the table.
  const courseNameById = useMemo(
    () => Object.fromEntries(courses.map((c) => [c.id, c.courseName])),
    [courses],
  )

  // Multi-parameter search: name/email + course filter.
  const [search, setSearch] = useState('')
  const [courseId, setCourseId] = useState('')

  const filteredMembers = useMemo(() => {
    const text = search.trim().toLowerCase()
    return (members ?? []).filter((m) => {
      const matchesText =
        !text || m.name.toLowerCase().includes(text) || m.email.toLowerCase().includes(text)
      const matchesCourse = !courseId || m.courseSessionId === Number(courseId)
      return matchesText && matchesCourse
    })
  }, [members, search, courseId])

  // Delete flow.
  const [pendingDelete, setPendingDelete] = useState(null)
  const [deleting, setDeleting] = useState(false)
  const [deleteError, setDeleteError] = useState(null)

  const confirmDelete = async () => {
    setDeleting(true)
    setDeleteError(null)
    try {
      await deleteMember(pendingDelete.id)
      setSuccessMessage(`${pendingDelete.name} was removed.`)
      setPendingDelete(null)
      await reload()
    } catch (err) {
      setDeleteError(err.message)
      setPendingDelete(null)
    } finally {
      setDeleting(false)
    }
  }

  const hasFilters = search !== '' || courseId !== ''
  const clearFilters = () => {
    setSearch('')
    setCourseId('')
  }

  return (
    <>
      <PageHeader
        eyebrow="Members"
        title="Students"
        description="Students registered in a course session."
        actions={<Link to="/members/new" className="btn btn-primary">+ Add student</Link>}
      />

      {successMessage && (
        <Alert type="success" onClose={() => setSuccessMessage(null)}>{successMessage}</Alert>
      )}
      {deleteError && (
        <Alert type="error" title="Could not remove student" onClose={() => setDeleteError(null)}>
          {deleteError}
        </Alert>
      )}

      <div className="filter-bar">
        <input
          type="search"
          className="control"
          placeholder="Search by name or email…"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          aria-label="Search students"
        />
        <select
          className="control"
          value={courseId}
          onChange={(e) => setCourseId(e.target.value)}
          aria-label="Filter by course"
        >
          <option value="">All courses</option>
          {courses.map((c) => (
            <option key={c.id} value={c.id}>{c.courseName}</option>
          ))}
        </select>
        {hasFilters && (
          <button type="button" className="btn btn-ghost" onClick={clearFilters}>Clear</button>
        )}
      </div>

      {loading && !data && <LoadingState />}
      {error && <ErrorState error={error} onRetry={reload} />}

      {members && filteredMembers.length === 0 && (
        <EmptyState
          title={hasFilters ? 'No students match your search' : 'No students yet'}
          text={hasFilters ? 'Try another name or course.' : 'Add students to a course to get started.'}
        />
      )}

      {filteredMembers.length > 0 && (
        <>
          <p className="muted result-count">
            Showing {filteredMembers.length} of {members.length} students
          </p>
          <div className="table-card">
            <table className="table">
              <thead>
                <tr>
                  <th>Name</th>
                  <th>Email</th>
                  <th>Course</th>
                  <th className="text-right">Actions</th>
                </tr>
              </thead>
              <tbody>
                {filteredMembers.map((member) => (
                  <tr key={member.id}>
                    <td data-label="Name"><strong>{member.name}</strong></td>
                    <td data-label="Email">{member.email}</td>
                    <td data-label="Course">{courseNameById[member.courseSessionId] ?? '—'}</td>
                    <td className="text-right actions-cell">
                      <Link to={`/members/${member.id}/edit`} className="btn btn-ghost btn-sm">Edit</Link>
                      <button
                        type="button"
                        className="btn btn-danger-ghost btn-sm"
                        onClick={() => setPendingDelete(member)}
                      >
                        Remove
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </>
      )}

      <ConfirmDialog
        open={pendingDelete !== null}
        title="Remove student?"
        message={`${pendingDelete?.name} will be removed from the course. Students who are in a group must leave it first.`}
        confirmLabel="Remove"
        busy={deleting}
        onConfirm={confirmDelete}
        onCancel={() => setPendingDelete(null)}
      />
    </>
  )
}