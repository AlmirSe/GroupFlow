import { request } from './httpClient'

// All calls for course sessions (GET/POST/PUT/DELETE /api/CourseSessions).
// Pages call these functions and never use fetch() directly.

// Get all course sessions
export async function getCourses() {
  return request('/CourseSessions')
}

// Get one course session by ID
export async function getCourse(id) {
  return request(`/CourseSessions/${id}`)
}

// Create a new course session. The server generates the join code,
// but the API model still requires the field, so we send a placeholder.
export async function createCourse(course) {
  return request('/CourseSessions', {
    method: 'POST',
    body: { ...course, joinCode: 'PENDING' },
  })
}

// Update an existing course session (name and semester only)
export async function updateCourse(id, course) {
  return request(`/CourseSessions/${id}`, {
    method: 'PUT',
    body: { ...course, id: Number(id) },
  })
}

// Delete a course session (also deletes its groups and members)
export async function deleteCourse(id) {
  return request(`/CourseSessions/${id}`, {
    method: 'DELETE',
  })
}