
import { useMemo, useState } from 'react'
import { Link, useLocation } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'
import { useAsync } from '../hooks/useAsync'
import { getCourses, deleteCourse } from '../services/courseService'
import { createMember, getMembers, deleteMember } from '../services/memberService'
import { PageHeader } from '../components/PageHeader'
import { LoadingState } from '../components/LoadingState'
import { ErrorState } from '../components/ErrorState'
import { EmptyState } from '../components/EmptyState'
import { ConfirmDialog } from '../components/ConfirmDialog'
import { Alert } from '../components/Alert'
import { formatSemester } from '../utils/semesters'

export function CoursesPage() {
  const { user, isAdmin } = useAuth()
  const location = useLocation()

  const [successMessage, setSuccessMessage] = useState(
    location.state?.message ?? null
  )
  const [actionError, setActionError] = useState(null)
  const [busyCourseId, setBusyCourseId] = useState(null)

  const {
    data: courses,
    loading,
    error,
    reload,
  } = useAsync(getCourses)

  const {
    data: members,
    loading: membersLoading,
    error: membersError,
    reload: reloadMembers,
  } = useAsync(getMembers)

  const [search, setSearch] = useState('')
  const [semester, setSemester] = useState('')

  const semesters = useMemo(
    () => [...new Set((courses ?? []).map((c) => c.semester))].sort(),
    [courses]
  )

  const filteredCourses = useMemo(() => {
    const text = search.trim().toLowerCase()

    return (courses ?? []).filter((course) => {
      const matchesText =
        !text ||
        course.courseName.toLowerCase().includes(text) ||
        course.joinCode.toLowerCase().includes(text)

      const matchesSemester =
        !semester || course.semester === semester

      return matchesText && matchesSemester
    })
  }, [courses, search, semester])

  const myMembers = useMemo(() => {
    if (!user?.email || !members) return []

    return members.filter(
      (member) =>
        member.email?.trim().toLowerCase() ===
        user.email.trim().toLowerCase()
    )
  }, [members, user?.email])

  const getMyMember = (courseId) =>
    myMembers.find(
      (member) => member.courseSessionId === Number(courseId)
    )

  const joinCourse = async (course) => {
    if (!user?.email) {
      setActionError('You must be logged in to join a course.')
      return
    }

    const name = window.prompt(
      'Enter your name to join this course:'
    )

    if (name === null) return

    if (!name.trim()) {
      setActionError('Name is required.')
      return
    }

    setBusyCourseId(course.id)
    setActionError(null)
    setSuccessMessage(null)

    try {
      await createMember({
        name: name.trim(),
        email: user.email,
        courseSessionId: course.id,
      })

      await reloadMembers()

      setSuccessMessage(
        `You successfully joined "${course.courseName}".`
      )
    } catch (err) {
      setActionError(err.message)
    } finally {
      setBusyCourseId(null)
    }
  }

  const leaveCourse = async (course) => {
    const member = getMyMember(course.id)
    if (!member) return

    const confirmed = window.confirm(
      `Are you sure you want to leave "${course.courseName}"?`
    )

    if (!confirmed) return

    setBusyCourseId(course.id)
    setActionError(null)
    setSuccessMessage(null)

    try {
      await deleteMember(member.id)
      await reloadMembers()

      setSuccessMessage(
        `You left "${course.courseName}".`
      )
    } catch (err) {
      setActionError(err.message)
    } finally {
      setBusyCourseId(null)
    }
  }

  const [pendingDelete, setPendingDelete] = useState(null)
  const [deleting, setDeleting] = useState(false)

  const confirmDelete = async () => {
    if (!pendingDelete) return

    setDeleting(true)
    setActionError(null)

    try {
      await deleteCourse(pendingDelete.id)
      setSuccessMessage(
        `"${pendingDelete.courseName}" was deleted.`
      )
      setPendingDelete(null)

      await reload()
      await reloadMembers()
    } catch (err) {
      setActionError(err.message)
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
            : 'Find a course and register to join groups.'
        }
        actions={
          isAdmin && (
            <Link
              to="/courses/new"
              className="btn btn-primary"
            >
              + New course
            </Link>
          )
        }
      />

      {successMessage && (
        <Alert
          type="success"
          onClose={() => setSuccessMessage(null)}
        >
          {successMessage}
        </Alert>
      )}

      {actionError && (
        <Alert
          type="error"
          title="That did not work"
          onClose={() => setActionError(null)}
        >
          {actionError}
        </Alert>
      )}

      {membersError && (
        <ErrorState
          error={membersError}
          onRetry={reloadMembers}
        />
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
            <option key={s} value={s}>
              {formatSemester(s)}
            </option>
          ))}
        </select>

        {hasFilters && (
          <button
            type="button"
            className="btn btn-ghost"
            onClick={clearFilters}
          >
            Clear
          </button>
        )}
      </div>

      {loading && !courses && <LoadingState />}

      {error && (
        <ErrorState error={error} onRetry={reload} />
      )}

      {courses && filteredCourses.length === 0 && (
        <EmptyState
          title={
            hasFilters
              ? 'No courses match your search'
              : 'No courses yet'
          }
          text={
            hasFilters
              ? 'Try another search word or semester.'
              : undefined
          }
          action={
            hasFilters && (
              <button
                type="button"
                className="btn btn-secondary"
                onClick={clearFilters}
              >
                Clear filters
              </button>
            )
          }
        />
      )}

      {courses && filteredCourses.length > 0 && (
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
                {filteredCourses.map((course) => {
                  const myMember = getMyMember(course.id)
                  const isBusy = busyCourseId === course.id

                  return (
                    <tr key={course.id}>
                      <td data-label="Course">
                        <strong>{course.courseName}</strong>
                      </td>

                      <td data-label="Semester">
                        {formatSemester(course.semester)}
                      </td>

                      <td data-label="Join code">
                        <code className="join-code">
                          {course.joinCode}
                        </code>
                      </td>

                      <td className="text-right actions-cell">
                        <Link
                          to={`/courses/${course.id}/groups`}
                          className="btn btn-secondary btn-sm"
                        >
                          Groups
                        </Link>

                        {!isAdmin && !membersError && (
                          myMember ? (
                            <button
                              type="button"
                              className="btn btn-secondary btn-sm"
                              disabled={isBusy || membersLoading}
                              onClick={() => leaveCourse(course)}
                            >
                              {isBusy ? 'Please wait…' : 'Leave course'}
                            </button>
                          ) : (
                            <button
                              type="button"
                              className="btn btn-primary btn-sm"
                              disabled={isBusy || membersLoading || !members}
                              onClick={() => joinCourse(course)}
                            >
                              {isBusy ? 'Joining…' : 'Join course'}
                            </button>
                          )
                        )}

                        {isAdmin && (
                          <>
                            <Link
                              to={`/courses/${course.id}/edit`}
                              className="btn btn-ghost btn-sm"
                            >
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
                  )
                })}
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
