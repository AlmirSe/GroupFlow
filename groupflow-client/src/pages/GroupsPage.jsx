import { useCallback, useState } from 'react'
import { Link, useLocation, useParams } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'
import { useAsync } from '../hooks/useAsync'
import { useDebounce } from '../hooks/useDebounce'
import { getCourse } from '../services/courseService'
import { getGroups, deleteGroup, joinGroup, leaveGroup } from '../services/groupService'
import { getMembers } from '../services/memberService'
import { MAX_GROUP_MEMBERS } from '../services/config'
import { PageHeader } from '../components/PageHeader'
import { LoadingState } from '../components/LoadingState'
import { ErrorState } from '../components/ErrorState'
import { EmptyState } from '../components/EmptyState'
import { ConfirmDialog } from '../components/ConfirmDialog'
import { Alert } from '../components/Alert'
import { CapacityBar } from '../components/CapacityBar'
import { formatSemester } from '../utils/semesters'

/** All groups in one course: /courses/:courseId/groups */
export function GroupsPage() {
  const { courseId } = useParams()
  const { user, isAdmin } = useAuth()

  // Success message sent from the group form after create/edit.
  const location = useLocation()
  const [successMessage, setSuccessMessage] = useState(location.state?.message ?? null)
  const [actionError, setActionError] = useState(null)

  // The course, for the page title.
  const loadCourse = useCallback(() => getCourse(courseId), [courseId])
  const courseState = useAsync(loadCourse)

  // Find "me": the course member in this course with the same email as the logged-in user.
  const loadMyMember = useCallback(async () => {
    const members = await getMembers()
    return members.find((m) => m.courseSessionId === Number(courseId) && m.email === user.email) ?? null
  }, [courseId, user.email])
  const { data: myMember, loading: myMemberLoading } = useAsync(loadMyMember)

  // Multi-parameter search, done on the SERVER.
  const [search, setSearch] = useState('')
  const [topic, setTopic] = useState('')
  const debouncedSearch = useDebounce(search)
  const debouncedTopic = useDebounce(topic)

  const loadGroups = useCallback(
    () => getGroups({ courseSessionId: courseId, groupName: debouncedSearch, projectTopic: debouncedTopic }),
    [courseId, debouncedSearch, debouncedTopic],
  )
  const { data: groups, loading, error, reload } = useAsync(loadGroups)

  // The group I am in (if any) in this course.
  const myGroup = groups?.find((g) => g.members.some((m) => m.id === myMember?.id))

  // Join or leave a group. The SERVER checks the domain rules
  // (same course, one group per course, max 5) and returns an error if a rule is broken.
  const [busyGroupId, setBusyGroupId] = useState(null)

  const toggleMembership = async (group, isMine) => {
    setBusyGroupId(group.id)
    setActionError(null)
    try {
      if (isMine) {
        await leaveGroup(group.id, myMember.id)
        setSuccessMessage(`You left "${group.groupName}".`)
      } else {
        await joinGroup(group.id, myMember.id)
        setSuccessMessage(`You joined "${group.groupName}"!`)
      }
      await reload()
    } catch (err) {
      setActionError(err.message)
    } finally {
      setBusyGroupId(null)
    }
  }

  // Delete flow (teachers only).
  const [pendingDelete, setPendingDelete] = useState(null)
  const [deleting, setDeleting] = useState(false)

  const confirmDelete = async () => {
    setDeleting(true)
    setActionError(null)
    try {
      await deleteGroup(pendingDelete.id)
      setSuccessMessage(`"${pendingDelete.groupName}" was deleted.`)
      setPendingDelete(null)
      await reload()
    } catch (err) {
      setActionError(err.message)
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
        description={
          myGroup
            ? `You are in "${myGroup.groupName}". Leave it first if you want to switch group.`
            : 'Find a group with free spots, or create a new one.'
        }
        actions={
          <Link to={`/courses/${courseId}/groups/new`} className="btn btn-primary">+ New group</Link>
        }
      />

      {/* Students who are not registered in this course cannot join groups */}
      {!isAdmin && !myMemberLoading && !myMember && (
        <Alert type="info" title="You are not registered in this course">
          Ask your teacher to add you with the email {user.email} to join a group.
        </Alert>
      )}

      {successMessage && (
        <Alert type="success" onClose={() => setSuccessMessage(null)}>{successMessage}</Alert>
      )}
      {actionError && (
        <Alert type="error" title="That did not work" onClose={() => setActionError(null)}>
          {actionError}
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
          {groups.map((group) => {
            const isMine = group.id === myGroup?.id
            const isFull = group.memberCount >= MAX_GROUP_MEMBERS

            return (
              <article key={group.id} className={`card group-card ${isMine ? 'group-card-mine' : ''}`}>
                <div className="group-card-top">
                  <h3>{group.groupName}</h3>
                  {/* Three possible badges: mine, full or open */}
                  {isMine ? (
                    <span className="badge badge-primary">Your group</span>
                  ) : (
                    <span className={`badge ${isFull ? 'badge-danger' : 'badge-success'}`}>
                      {isFull ? 'Full' : 'Open'}
                    </span>
                  )}
                </div>

                <p className="muted">{group.projectTopic}</p>
                <CapacityBar count={group.memberCount} max={MAX_GROUP_MEMBERS} />

                {group.members.length > 0 && (
                  <ul className="member-chips">
                    {group.members.map((m) => (
                      <li key={m.id} title={m.email}>{m.name}</li>
                    ))}
                  </ul>
                )}

                <div className="card-actions">
                  {/* Students registered in the course can join or leave */}
                  {myMember && (
                    <button
                      type="button"
                      className={`btn btn-sm ${isMine ? 'btn-secondary' : 'btn-primary'}`}
                      disabled={busyGroupId === group.id || (!isMine && (isFull || Boolean(myGroup)))}
                      title={!isMine && myGroup ? 'You are already in a group in this course' : undefined}
                      onClick={() => toggleMembership(group, isMine)}
                    >
                      {busyGroupId === group.id ? 'Please wait…' : isMine ? 'Leave group' : 'Join group'}
                    </button>
                  )}

                  {/* Only teachers can edit and delete groups */}
                  {isAdmin && (
                    <>
                      <Link to={`/groups/${group.id}/edit`} className="btn btn-ghost btn-sm">Edit</Link>
                      <button
                        type="button"
                        className="btn btn-danger-ghost btn-sm"
                        onClick={() => setPendingDelete(group)}
                      >
                        Delete
                      </button>
                    </>
                  )}
                </div>
              </article>
            )
          })}
        </div>
      )}

      <ConfirmDialog
        open={pendingDelete !== null}
        title="Delete group?"
        message={`"${pendingDelete?.groupName}" will be permanently deleted. Its ${pendingDelete?.memberCount ?? 0} member(s) will be without a group.`}
        busy={deleting}
        onConfirm={confirmDelete}
        onCancel={() => setPendingDelete(null)}
      />
    </>
  )
}