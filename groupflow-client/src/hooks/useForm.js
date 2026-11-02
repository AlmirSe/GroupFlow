import { useCallback, useState } from 'react'

/**
 * Small form helper: keeps the values, validation errors and "touched" state.
 * - An error is shown for a field after the user leaves it (blur) or after submit.
 * - Errors from the server (ApiError.fieldErrors) can be added with setServerErrors.
 *
 * @param {Record<string, string>} initialValues
 * @param {(values: Record<string, string>) => Record<string, string>} validate
 */
export function useForm(initialValues, validate) {
  const [values, setValues] = useState(initialValues)
  const [touched, setTouched] = useState({})
  const [serverErrors, setServerErrors] = useState({})
  const [submitted, setSubmitted] = useState(false)

  const clientErrors = validate(values)
  const errors = { ...serverErrors, ...clientErrors }

  /** Error message to show for a field (or undefined). */
  const errorFor = (field) => (touched[field] || submitted ? errors[field] : undefined)

  const handleChange = (event) => {
    const { name, value } = event.target
    setValues((current) => ({ ...current, [name]: value }))
    // A server error for a field disappears as soon as the user edits it.
    if (serverErrors[name]) {
      setServerErrors((current) => {
        const rest = { ...current }
        delete rest[name]
        return rest
      })
    }
  }

  const handleBlur = (event) => {
    setTouched((current) => ({ ...current, [event.target.name]: true }))
  }

  /** Call at the start of onSubmit. Returns true when the form is valid. */
  const validateAll = () => {
    setSubmitted(true)
    return Object.keys(clientErrors).length === 0
  }

  /** Replace all values, e.g. after loading an item to edit. */
  const reset = useCallback((newValues) => {
    setValues(newValues)
    setTouched({})
    setServerErrors({})
    setSubmitted(false)
  }, [])

  return { values, errorFor, handleChange, handleBlur, validateAll, setServerErrors, reset }
}