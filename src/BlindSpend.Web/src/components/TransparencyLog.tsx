import { useCallback } from 'react'
import { api } from '../api/client'
import { useApi } from '../hooks/useApi'
import { ExchangeCard } from './ExchangeCard'

// Everything the AI model has ever received, newest first: the user can check it never got raw data.
export function TransparencyLog() {
  const loadLog = useCallback(() => api.GET('/api/transparency-log', { params: { query: { take: 50 } } }), [])
  const { data: entries, error, reload } = useApi(loadLog, 'The transparency log could not be loaded.')

  return (
    <section className="panel" aria-labelledby="log-title">
      <header className="panel-head">
        <h2 id="log-title">Transparency log</h2>
        <button type="button" className="ghost" onClick={reload}>
          Refresh
        </button>
      </header>
      <p className="muted">Every send to the AI model, recorded before it left the server.</p>

      {error && (
        <p className="error" role="alert">
          {error}
        </p>
      )}
      {entries && entries.length === 0 && <p className="muted">The AI has not received anything yet.</p>}
      {entries?.map((entry) => (
        <div key={entry.id} className="log-entry">
          <p className="log-question">{entry.question}</p>
          <ExchangeCard entry={entry} />
        </div>
      ))}
    </section>
  )
}
