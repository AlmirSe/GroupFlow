import { request } from './httpClient'

// All calls for course members (GET/POST/PUT/DELETE /api/CourseMembers).
// A course member is a student registered in one course session.

// Get all course members
export async function getMembers() {
  return request('/CourseMembers')
}

// Get one course member by ID
export async function getMember(id) {
  return request(`/CourseMembers/${id}`)
}

// Register a student in a course: { name, email, courseSessionId }
export async function createMember(member) {
  return request('/CourseMembers', {
    method: 'POST',
    body: member,
  })
}

// Update a course member
export async function updateMember(id, member) {
  return request(`/CourseMembers/${id}`, {
    method: 'PUT',
    body: { ...member, id: Number(id) },
  })
}

// Remove a student from a course (also removes their group membership)
export async function deleteMember(id) {
  return request(`/CourseMembers/${id}`, {
    method: 'DELETE',
  })
}