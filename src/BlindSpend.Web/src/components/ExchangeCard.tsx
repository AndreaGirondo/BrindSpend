import type { TransparencyEntry } from '../api/client'
import { prettyPayload } from '../format'

// One send to the AI, exactly as the model received it.
export function ExchangeCard({ entry }: { entry: TransparencyEntry }) {
  const isPrompt = entry.functionCalled === 'Question' || entry.functionCalled === 'SuggestCategory'
  const time = new Date(entry.createdAt).toLocaleString('en-GB', { dateStyle: 'short', timeStyle: 'medium' })

  return (
    <article className="exchange">
      <header>
        <span className="pill ai">{entry.functionCalled}</span>
        <time dateTime={entry.createdAt} className="muted">
          {time}
        </time>
      </header>
      {isPrompt ? (
        <details>
          <summary>Instructions and question sent</summary>
          <pre>{entry.payloadSent}</pre>
        </details>
      ) : (
        <pre>{prettyPayload(entry.payloadSent)}</pre>
      )}
    </article>
  )
}
