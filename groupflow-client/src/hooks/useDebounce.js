import { useEffect, useState } from 'react'

/**
 * Returns `value`, but only after it has stopped changing for `delay` ms.
 * Used for live search, so we don't call the API on every key press.
 */
export function useDebounce(value, delay = 300) {
  const [debounced, setDebounced] = useState(value)

  useEffect(() => {
    const timer = setTimeout(() => setDebounced(value), delay)
    // If the value changes again before the delay, cancel the old timer.
    return () => clearTimeout(timer)
  }, [value, delay])

  return debounced
}