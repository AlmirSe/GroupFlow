import { useEffect, useRef } from 'react'

/**
 * Pop-up that asks "Are you sure?" before deleting something.
 * Uses the browser's built-in <dialog> element (Esc closes it).
 */
export function ConfirmDialog({ open, title, message, confirmLabel = 'Delete', busy = false, onConfirm, onCancel }) {
  const dialogRef = useRef(null)

  // Open or close the dialog when the "open" prop changes.
  useEffect(() => {
    const dialog = dialogRef.current
    if (!dialog) return
    if (open && !dialog.open) dialog.showModal()
    if (!open && dialog.open) dialog.close()
  }, [open])

  return (
    <dialog ref={dialogRef} className="dialog" onCancel={onCancel}>
      <h2>{title}</h2>
      <p className="muted">{message}</p>
      <div className="dialog-actions">
        <button type="button" className="btn btn-secondary" onClick={onCancel} disabled={busy}>
          Cancel
        </button>
        <button type="button" className="btn btn-danger" onClick={onConfirm} disabled={busy}>
          {busy ? 'Deleting…' : confirmLabel}
        </button>
      </div>
    </dialog>
  )
}