import { useCallback, useEffect, useState } from 'react'

type Result<T> = { data?: T; error?: unknown }

// Loads data when `request` changes (wrap it in useCallback with its own dependencies).
// State is only set from the resolved promise, and a stale response (e.g. the month changed
// meanwhile) is ignored. `reload` fetches again, e.g. after a sync or a correction.
export function useApi<T>(request: () => Promise<Result<T>>, errorMessage: string) {
  const [state, setState] = useState<{ data: T | null; error: string | null }>({ data: null, error: null })
  const [version, setVersion] = useState(0)

  useEffect(() => {
    let ignore = false

    request()
      .then(({ data, error }) => {
        if (!ignore) {
          setState(data !== undefined && !error ? { data, error: null } : { data: null, error: errorMessage })
        }
      })
      .catch(() => {
        if (!ignore) {
          setState({ data: null, error: errorMessage })
        }
      })

    return () => {
      ignore = true
    }
  }, [request, errorMessage, version])

  const reload = useCallback(() => setVersion((v) => v + 1), [])

  return { ...state, reload }
}
