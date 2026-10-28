import { useEffect, useState } from 'react'
import { getGroups } from '../services/groupService'

export default function DashboardPage() {
  const [groups, setGroups] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    async function loadGroups() {
      try {
        const data = await getGroups()
        setGroups(data)
      } catch (err) {
        setError(err.message || 'Could not load groups.')
      } finally {
        setLoading(false)
      }
    }

    loadGroups()
  }, [])

  return (
    <main style={{ padding: '24px 0' }}>
      <h1>Dashboard</h1>
      <p>Student groups from the GroupFlow API</p>

      {loading && <p>Loading groups...</p>}

      {error && (
        <p role="alert" style={{ color: 'crimson' }}>
          {error}
        </p>
      )}

      {!loading && !error && groups.length === 0 && (
        <p>No groups found.</p>
      )}

      {!loading && !error && groups.length > 0 && (
        <div style={{ display: 'grid', gap: '16px', marginTop: '24px' }}>
          {groups.map((group) => (
            <article
              key={group.id}
              style={{
                padding: '20px',
                background: 'white',
                border: '1px solid #ddd',
                borderRadius: '12px',
              }}
            >
              <h2>{group.groupName}</h2>
              <p>Project topic: {group.projectTopic}</p>
              <p>Course ID: {group.courseSessionId}</p>
            </article>
          ))}
        </div>
      )}
    </main>
  )
}
