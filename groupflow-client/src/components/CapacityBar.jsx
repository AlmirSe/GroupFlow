/** Visual "3 / 5 members" bar for a group. */
export function CapacityBar({ count, max }) {
  const percent = Math.min(100, Math.round((count / max) * 100))
  // Colour changes as the group fills up.
  const level = count >= max ? 'full' : count >= max - 1 ? 'almost' : 'ok'

  return (
    <div className="capacity">
      <div className="capacity-track" aria-hidden="true">
        <div className={`capacity-fill capacity-${level}`} style={{ width: `${percent}%` }} />
      </div>
      <span className="capacity-label">{count} / {max} members</span>
    </div>
  )
}