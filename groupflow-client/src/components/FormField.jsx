/**
 * Label + input/select/textarea + validation message.
 * Use as="select" or as="textarea" for other field types.
 */
export function FormField({ label, name, error, hint, as = 'input', className = 'control', children, ...inputProps }) {
  const Control = as
  const describedBy = error ? `${name}-error` : hint ? `${name}-hint` : undefined

  return (
    <div className="field">
      <label htmlFor={name}>{label}</label>
      <Control
        id={name}
        name={name}
        className={`${className} ${error ? 'control-invalid' : ''}`}
        aria-invalid={Boolean(error)}
        aria-describedby={describedBy}
        {...inputProps}
      >
        {children}
      </Control>
      {error ? (
        <p id={`${name}-error`} className="field-error">{error}</p>
      ) : (
        hint && <p id={`${name}-hint`} className="field-hint">{hint}</p>
      )}
    </div>
  )
}