import { useCallback, useState } from 'react'
import { api, type Category, type Transaction } from '../api/client'
import { formatDate, formatMoney, toNumber } from '../format'
import { useApi } from '../hooks/useApi'
import { MonthPicker } from './MonthPicker'

type Props = {
  month: string
  onMonthChange: (month: string) => void
}

// Where each category comes from: the first level of the chain that answered.
const sourceLabels: Record<string, string> = {
  Provider: 'Bank',
  Mcc: 'MCC',
  Rule: 'Rule',
  ML: 'ML.NET',
  AI: 'AI',
  User: 'You',
}

// The month's transactions. Choosing a category is a correction: it becomes final,
// a rule is learnt, and similar transactions are categorised right away.
export function Transactions({ month, onMonthChange }: Props) {
  const loadTransactions = useCallback(() => api.GET('/api/transactions', { params: { query: { month } } }), [month])
  const { data: transactions, error: loadError, reload } = useApi(
    loadTransactions,
    'Transactions could not be loaded. Is the API running?',
  )
  const loadCategories = useCallback(() => api.GET('/api/categories'), [])
  const { data: categories } = useApi<Category[]>(loadCategories, 'Categories could not be loaded.')

  const [notice, setNotice] = useState<string | null>(null)
  const [correctionError, setCorrectionError] = useState<string | null>(null)

  async function correct(transaction: Transaction, categoryId: string) {
    const { data, error: failure } = await api.PUT('/api/transactions/{id}/category', {
      params: { path: { id: transaction.id } },
      body: { categoryId },
    })
    if (failure || !data) {
      setCorrectionError('The category could not be changed.')
      return
    }
    setCorrectionError(null)
    setNotice(
      data.ruleCreated
        ? `Rule learnt: ${data.otherTransactionsCategorised} similar transactions categorised.`
        : `Category saved. ${data.otherTransactionsCategorised} similar transactions categorised.`,
    )
    reload()
  }

  const error = correctionError ?? loadError

  return (
    <section className="panel" aria-labelledby="transactions-title">
      <header className="panel-head">
        <h2 id="transactions-title">Transactions</h2>
        <MonthPicker month={month} onChange={onMonthChange} />
      </header>

      {notice && (
        <p className="notice" role="status">
          {notice}
        </p>
      )}
      {error && (
        <p className="error" role="alert">
          {error}
        </p>
      )}

      {transactions && transactions.length === 0 && <p className="muted">No transactions this month.</p>}

      {transactions && transactions.length > 0 && (
        <div className="table-wrap">
          <table>
            <thead>
              <tr>
                <th scope="col">Date</th>
                <th scope="col">Label</th>
                <th scope="col" className="num">
                  Amount
                </th>
                <th scope="col">Category</th>
                <th scope="col">Source</th>
              </tr>
            </thead>
            <tbody>
              {transactions.map((t) => (
                <tr key={t.id}>
                  <td className="nowrap">{formatDate(t.bookingDate)}</td>
                  <td>
                    {t.rawLabel}
                    {t.status === 'Pending' && <span className="pill pending">Pending</span>}
                  </td>
                  <td className={`num ${toNumber(t.amount) < 0 ? '' : 'income'}`}>{formatMoney(t.amount, t.currency)}</td>
                  <td>
                    <select
                      aria-label={`Category of ${t.rawLabel}`}
                      value={t.categoryId ?? ''}
                      onChange={(event) => void correct(t, event.target.value)}
                    >
                      <option value="" disabled>
                        Choose…
                      </option>
                      {(categories ?? []).map((c) => (
                        <option key={c.id} value={c.id}>
                          {c.name}
                        </option>
                      ))}
                    </select>
                  </td>
                  <td>
                    {t.categorySource ? (
                      <span className={`pill source-${t.categorySource.toLowerCase()}`}>{sourceLabels[t.categorySource]}</span>
                    ) : (
                      <span className="muted">—</span>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </section>
  )
}
