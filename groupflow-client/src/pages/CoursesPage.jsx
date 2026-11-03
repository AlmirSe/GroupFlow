import { useMemo, useState } from 'react'
import { Link, useLocation } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'
import { useAsync } from '../hooks/useAsync'
import { getCourses, deleteCourse } from '../services/courseService'
import { PageHeader } from '../components/PageHeader'
import { LoadingState } from '../components/LoadingState'
import { ErrorState } from '../components/ErrorState'
import { EmptyState } from '../components/EmptyState'
import { ConfirmDialog } from '../components/ConfirmDialog'
import { Alert } from '../components/Alert'
import { formatSemester } from '../utils/semesters'

export function CoursesPage() {
  const { isAdmin } = useAuth()

  
  // Success message sent from the form page after create/edit.
  const location = useLocation()
  const [successMessage, setSuccessMessage] = useState(location.state?.message ?? null)

  // Load all courses from the API (GET /api/CourseSessions).
  const { data: courses, loading, error, reload } = useAsync(getCourses)

  // Multi-parameter search: free text + semester filter.
  const [search, setSearch] = useState('')
  const [semester, setSemester] = useState('')

  // Semesters that actually exist in the data, for the filter dropdown.
  const semesters = useMemo(
    () => [...new Set((courses ?? []).map((c) => c.semester))].sort(),
    [courses],
  )

  // The list shown in the table, after search and filter.
  const filteredCourses = useMemo(() => {
    const text = search.trim().toLowerCase()
    return (courses ?? []).filter((course) => {
      const matchesText =
        !text ||
        course.courseName.toLowerCase().includes(text) ||
        course.joinCode.toLowerCase().includes(text)
      const matchesSemester = !semester || course.semester === semester
      return matchesText && matchesSemester
    })
  }, [courses, search, semester])

  // Delete flow: pick a course → confirm dialog → call API → reload list.
  const [pendingDelete, setPendingDelete] = useState(null)
  const [deleting, setDeleting] = useState(false)
  const [deleteError, setDeleteError] = useState(null)

  const confirmDelete = async () => {
    setDeleting(true)
    setDeleteError(null)
    try {
      await deleteCourse(pendingDelete.id)
      setPendingDelete(null)
      await reload()
    } catch (err) {
      setDeleteError(err.message)
      setPendingDelete(null)
    } finally {
      setDeleting(false)
    }
  }

  const hasFilters = search !== '' || semester !== ''
  const clearFilters = () => {
    setSearch('')
    setSemester('')
  }

  return (
    <>
            <PageHeader
        eyebrow="Courses"
        title="Course sessions"
        description={
          isAdmin
            ? 'Create course sessions and share the join code with your students.'
            : 'All course sessions.'
        }
        actions={
          isAdmin && <Link to="/courses/new" className="btn btn-primary">+ New course</Link>
        }
      />

      {successMessage && (
        <Alert type="success" onClose={() => setSuccessMessage(null)}>{successMessage}</Alert>
      )}

      {deleteError && (
        <Alert type="error" title="Could not delete course" onClose={() => setDeleteError(null)}>
          {deleteError}
        </Alert>
      )}

      <div className="filter-bar">
        <input
          type="search"
          className="control"
          placeholder="Search by course name or join code…"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          aria-label="Search courses"
        />
        <select
          className="control"
          value={semester}
          onChange={(e) => setSemester(e.target.value)}
          aria-label="Filter by semester"
        >
          <option value="">All semesters</option>
          {semesters.map((s) => (
            <option key={s} value={s}>{formatSemester(s)}</option>
          ))}
        </select>
        {hasFilters && (
          <button type="button" className="btn btn-ghost" onClick={clearFilters}>Clear</button>
        )}
      </div>

      {/* Conditional rendering: loading → error → empty → table */}
      {loading && !courses && <LoadingState />}
      {error && <ErrorState error={error} onRetry={reload} />}

      {courses && filteredCourses.length === 0 && (
        <EmptyState
          title={hasFilters ? 'No courses match your search' : 'No courses yet'}
          text={hasFilters ? 'Try another search word or semester.' : undefined}
          action={
            hasFilters && (
              <button type="button" className="btn btn-secondary" onClick={clearFilters}>Clear filters</button>
            )
          }
        />
      )}

      {filteredCourses.length > 0 && (
        <>
          <p className="muted result-count">
            Showing {filteredCourses.length} of {courses.length} courses
          </p>
          <div className="table-card">
            <table className="table">
              <thead>
                <tr>
                  <th>Course</th>
                  <th>Semester</th>
                  <th>Join code</th>
                  <th className="text-right">Actions</th>
                </tr>
              </thead>
              <tbody>
                {filteredCourses.map((course) => (
                  <tr key={course.id}>
                    <td data-label="Course"><strong>{course.courseName}</strong></td>
                    <td data-label="Semester">{formatSemester(course.semester)}</td>
                    <td data-label="Join code"><code className="join-code">{course.joinCode}</code></td>
                                        <td className="text-right actions-cell">
                      <Link to={`/courses/${course.id}/groups`} className="btn btn-secondary btn-sm">
                        Groups
                      </Link>
                      {isAdmin && (
                        <>
                          <Link to={`/courses/${course.id}/edit`} className="btn btn-ghost btn-sm">
                            Edit
                          </Link>
                          <button
                            type="button"
                            className="btn btn-danger-ghost btn-sm"
                            onClick={() => setPendingDelete(course)}
                          >
                            Delete
                          </button>
                        </>
                      )}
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
        title="Delete course?"
        message={`"${pendingDelete?.courseName}" will be permanently deleted. Courses that still have groups or students cannot be deleted.`}
        busy={deleting}
        onConfirm={confirmDelete}
        onCancel={() => setPendingDelete(null)}
      />
    </>
  )
}