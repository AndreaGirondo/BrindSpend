import { useState, type FormEvent } from 'react'
import { api, type TransparencyEntry } from '../api/client'
import { formatMonth } from '../format'
import { ExchangeCard } from './ExchangeCard'

type Props = {
  month: string
}

// Ask a question in plain language. Next to the answer: exactly what the AI received to produce it.
export function Assistant({ month }: Props) {
  const [question, setQuestion] = useState('')
  const [answer, setAnswer] = useState<string | null>(null)
  const [exchanges, setExchanges] = useState<TransparencyEntry[]>([])
  const [error, setError] = useState<string | null>(null)
  const [asking, setAsking] = useState(false)

  const suggestions = [
    `How much did I spend on restaurants in ${formatMonth(month)}?`,
    `How much went on groceries in ${formatMonth(month)}?`,
    `Can I afford a 400 euro weekend in Prague, given what is left in ${formatMonth(month)}?`,
  ]

  async function ask(text: string) {
    const trimmed = text.trim()
    if (!trimmed) {
      setError('Type a question first.')
      return
    }

    setAsking(true)
    setError(null)
    const { data, response } = await api.POST('/api/questions', { body: { question: trimmed } })
    setAsking(false)

    if (!data) {
      setAnswer(null)
      setExchanges([])
      setError(
        response.status === 503
          ? 'The AI is unavailable. Start the app with Aspire so Ollama runs, then try again.'
          : 'The question could not be answered.',
      )
      return
    }

    setAnswer(data.answer)
    const { data: log } = await api.GET('/api/transparency-log', { params: { query: { take: 20 } } })
    const ids = new Set(data.transparencyLogIds)
    setExchanges((log ?? []).filter((entry) => ids.has(entry.id)).reverse())
  }

  function submit(event: FormEvent) {
    event.preventDefault()
    void ask(question)
  }

  return (
    <section className="panel" aria-labelledby="assistant-title">
      <header className="panel-head">
        <h2 id="assistant-title">Ask BlindSpend</h2>
      </header>

      <form className="ask" onSubmit={submit}>
        <label htmlFor="question" className="sr-only">
          Your question
        </label>
        <input
          id="question"
          value={question}
          maxLength={500}
          placeholder="How much did I spend on restaurants this month?"
          onChange={(event) => {
            setQuestion(event.target.value)
            setError(null)
          }}
        />
        <button type="submit" disabled={asking}>
          {asking ? 'Thinking…' : 'Ask'}
        </button>
      </form>

      <div className="chips">
        {suggestions.map((s) => (
          <button
            key={s}
            type="button"
            className="chip"
            onClick={() => {
              setQuestion(s)
              void ask(s)
            }}
          >
            {s}
          </button>
        ))}
      </div>

      {error && (
        <p className="error" role="alert">
          {error}
        </p>
      )}

      {answer && (
        <div className="split">
          <div className="answer" aria-live="polite">
            <h3>Answer</h3>
            <p>{answer}</p>
          </div>
          <div>
            <h3>What the AI received</h3>
            <p className="muted small">Your question, then rounded totals only. Never a transaction.</p>
            {exchanges.map((entry) => (
              <ExchangeCard key={entry.id} entry={entry} />
            ))}
          </div>
        </div>
      )}
    </section>
  )
}
