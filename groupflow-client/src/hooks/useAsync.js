import { useCallback, useEffect, useState } from 'react'

/**
 * Runs an async loader (a service call) and keeps track of loading and error state.
 * The caller must wrap the loader in useCallback, so it only runs again
 * when its inputs change.
 *
 * @returns {{ data, loading, error, reload }}
 */
export function useAsync(loader) {
  const [state, setState] = useState({ data: null, loading: true, error: null })

  // Used by "Try again" buttons and after create/delete.
  const reload = useCallback(async () => {
    setState((current) => ({ ...current, loading: true, error: null }))
    try {
      const data = await loader()
      setState({ data, loading: false, error: null })
    } catch (error) {
      setState({ data: null, loading: false, error })
    }
  }, [loader])

  useEffect(() => {
    // Ignore the answer if the component was closed before it arrived.
    let cancelled = false

    loader()
      .then((data) => {
        if (!cancelled) setState({ data, loading: false, error: null })
      })
      .catch((error) => {
        if (!cancelled) setState({ data: null, loading: false, error })
      })

    return () => {
      cancelled = true
    }
  }, [loader])

  return { ...state, reload }
}