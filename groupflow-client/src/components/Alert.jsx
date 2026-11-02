/** Inline message box. type: "error" | "info" | "success". */
export function Alert({ type = 'info', title, children, onClose }) {
  return (
    <div className={`alert alert-${type}`} role={type === 'error' ? 'alert' : 'status'}>
      <div>
        {title && <strong className="alert-title">{title}</strong>}
        {children}
      </div>
      {onClose && (
        <button type="button" className="alert-close" onClick={onClose} aria-label="Close">
          ×
        </button>
      )}
    </div>
  )
}