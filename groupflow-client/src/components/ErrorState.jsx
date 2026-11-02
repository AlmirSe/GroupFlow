import { Alert } from './Alert'

/** Shown when loading data fails. Offers a "Try again" button. */
export function ErrorState({ error, onRetry }) {
  const notFound = error?.status === 404

  return (
    <Alert type="error" title={notFound ? 'Not found' : 'Could not load data'}>
      <p>{error?.message ?? 'Unknown error.'}</p>
      {onRetry && !notFound && (
        <button type="button" className="btn btn-secondary btn-sm" onClick={onRetry}>
          Try again
        </button>
      )}
    </Alert>
  )
}