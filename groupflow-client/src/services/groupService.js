import { request } from './httpClient'

// Get all groups, optionally filtered by course, name and topic
export async function getGroups(filters = {}) {
  return request('/StudentGroups', {
    query: filters,
  })
}

// Get one group by ID
export async function getGroup(id) {
  return request(`/StudentGroups/${id}`)
}

// Create a new group
export async function createGroup(group) {
  return request('/StudentGroups', {
    method: 'POST',
    body: group,
  })
}

// Update an existing group
export async function updateGroup(id, group) {
  return request(`/StudentGroups/${id}`, {
    method: 'PUT',
    body: {
      ...group,
      id: Number(id),
    },
  })
}

// Delete a group
export async function deleteGroup(id) {
  return request(`/StudentGroups/${id}`, {
    method: 'DELETE',
  })
}

// Join a group
export async function joinGroup(groupId, courseMemberId) {
  return request(`/StudentGroups/${groupId}/join`, {
    method: 'POST',
    body: { courseMemberId },
  })
}

// Leave a group
export async function leaveGroup(groupId, courseMemberId) {
  return request(`/StudentGroups/${groupId}/leave/${courseMemberId}`, {
    method: 'DELETE',
  })
}
