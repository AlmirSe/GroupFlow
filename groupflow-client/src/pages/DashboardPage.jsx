import { Link } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'
import { useAsync } from '../hooks/useAsync'
import { getCourses } from '../services/courseService'
import { getMembers } from '../services/memberService'
import { getGroups } from '../services/groupService'
import { PageHeader } from '../components/PageHeader'
import { LoadingState } from '../components/LoadingState'
import { ErrorState } from '../components/ErrorState'
import { EmptyState } from '../components/EmptyState'
import { formatSemester } from '../utils/semesters'

// Load courses, members and groups at the same time (in parallel).
// Defined outside the component so the function never changes between renders.
async function loadDashboardData() {
  const [courses, members, groups] = await Promise.all([getCourses(), getMembers(), getGroups()])
  return { courses, members, groups }
}

/** Start page after login. Different content for teachers and students. */
export default function DashboardPage() {
  const { user, isAdmin } = useAuth()
  const { data, loading, error, reload } = useAsync(loadDashboardData)

  if (loading && !data) return <LoadingState />
  if (error) return <ErrorState error={error} onRetry={reload} />

  const { courses, members, groups } = data
  const firstName = user.email.split('@')[0]

  return (
    <>
      <PageHeader
        eyebrow="Dashboard"
        title={`Hi, ${firstName} 👋`}
        description={isAdmin ? 'Overview of all course sessions.' : 'Your courses and groups at a glance.'}
        actions={
          isAdmin && <Link to="/courses/new" className="btn btn-primary">+ New course</Link>
        }
      />

      {/* Conditional rendering: teachers and students see different dashboards */}
      {isAdmin ? (
        <TeacherDashboard courses={courses} members={members} groups={groups} />
      ) : (
        <StudentDashboard courses={courses} members={members} groups={groups} email={user.email} />
      )}
    </>
  )
}

/** Teacher: totals and one card per course. */
function TeacherDashboard({ courses, members, groups }) {
  return (
    <>
      <div className="stats">
        <StatTile value={courses.length} label="Course sessions" />
        <StatTile value={groups.length} label="Groups" />
        <StatTile value={members.length} label="Students" />
      </div>

      <h2 className="section-title">Course sessions</h2>

      {courses.length === 0 ? (
        <EmptyState
          title="No course sessions yet"
          text="Create a course to get a join code for your students."
          action={<Link to="/courses/new" className="btn btn-primary">Create course</Link>}
        />
      ) : (
        <div className="card-grid">
          {courses.map((course) => {
            const groupCount = groups.filter((g) => g.courseSessionId === course.id).length
            const studentCount = members.filter((m) => m.courseSessionId === course.id).length

            return (
              <Link key={course.id} to={`/courses/${course.id}/groups`} className="card card-link">
                <div className="course-avatar">{course.courseName.charAt(0)}</div>
                <h3>{course.courseName}</h3>
                <p className="muted">{formatSemester(course.semester)}</p>
                <div className="card-meta">
                  <span>{groupCount} {groupCount === 1 ? 'group' : 'groups'}</span>
                  <span>{studentCount} {studentCount === 1 ? 'student' : 'students'}</span>
                </div>
              </Link>
            )
          })}
        </div>
      )}
    </>
  )
}

/** Student: the courses I am registered in, and my group in each. */
function StudentDashboard({ courses, members, groups, email }) {
  // My registrations: course members with my email (one per course).
  const myMemberships = members.filter((m) => m.email === email)

  const myCourses = myMemberships
    .map((member) => {
      const course = courses.find((c) => c.id === member.courseSessionId)
      const myGroup = groups.find((g) => g.members.some((gm) => gm.id === member.id))
      return course ? { course, myGroup } : null
    })
    .filter(Boolean)

  const coursesWithGroup = myCourses.filter((c) => c.myGroup).length

  if (myCourses.length === 0) {
    return (
      <EmptyState
        title="You are not registered in any course yet"
        text={`Ask your teacher to add you with the email ${email}.`}
      />
    )
  }

  return (
    <>
      <div className="stats">
        <StatTile value={myCourses.length} label="My courses" />
        <StatTile value={`${coursesWithGroup} / ${myCourses.length}`} label="Courses with a group" />
      </div>

      <h2 className="section-title">My courses</h2>

      <div className="card-grid">
        {myCourses.map(({ course, myGroup }) => (
          <Link key={course.id} to={`/courses/${course.id}/groups`} className="card card-link">
            <div className="course-avatar">{course.courseName.charAt(0)}</div>
            <h3>{course.courseName}</h3>
            <p className="muted">{formatSemester(course.semester)}</p>
            <div className="card-meta">
              {myGroup ? (
                <span className="badge badge-primary">Your group: {myGroup.groupName}</span>
              ) : (
                <span className="badge badge-warning">No group yet – find one</span>
              )}
            </div>
          </Link>
        ))}
      </div>
    </>
  )
}

/** One number with a label, e.g. "3 Course sessions". */
function StatTile({ value, label }) {
  return (
    <div className="stat">
      <span className="stat-value">{value}</span>
      <span className="stat-label">{label}</span>
    </div>
  )
}