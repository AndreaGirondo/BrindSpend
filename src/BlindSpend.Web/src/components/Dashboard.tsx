import { useCallback, useState } from 'react'
import { api, type SyncResult } from '../api/client'
import { formatMoney, toNumber } from '../format'
import { useApi } from '../hooks/useApi'
import { MonthPicker } from './MonthPicker'

type Props = {
  month: string
  onMonthChange: (month: string) => void
}

// Spending of the month per category (exact figures: they stay in the user's browser and the API),
// plus the button that imports the latest bank data.
export function Dashboard({ month, onMonthChange }: Props) {
  const loadSpending = useCallback(() => api.GET('/api/spending', { params: { query: { month } } }), [month])
  const { data: spending, error, reload } = useApi(loadSpending, 'Spending could not be loaded. Is the API running?')

  const [syncing, setSyncing] = useState(false)
  const [syncResult, setSyncResult] = useState<SyncResult | null>(null)
  const [syncError, setSyncError] = useState<string | null>(null)

  async function sync() {
    setSyncing(true)
    setSyncError(null)
    const { data } = await api.POST('/api/sync', { params: { query: { days: 90 } } })
    setSyncing(false)
    if (data) {
      setSyncResult(data)
      reload()
    } else {
      setSyncError('The bank sync failed. Try again.')
    }
  }

  const max = Math.max(1, ...(spending?.lines ?? []).map((line) => toNumber(line.total)))
  const problem = syncError ?? error

  return (
    <section className="panel" aria-labelledby="dashboard-title">
      <header className="panel-head">
        <h2 id="dashboard-title">Spending</h2>
        <MonthPicker month={month} onChange={onMonthChange} />
        <button type="button" onClick={sync} disabled={syncing}>
          {syncing ? 'Syncing…' : 'Sync bank (90 days)'}
        </button>
      </header>

      {syncResult && (
        <p className="notice" role="status">
          {syncResult.transactionsAdded} new transactions, {syncResult.transactionsCategorised} categorised,{' '}
          {syncResult.stillUncategorised} left to categorise.
        </p>
      )}
      {problem && (
        <p className="error" role="alert">
          {problem}
        </p>
      )}

      {spending && (
        <>
          <p className="total">
            <span className="muted">Total spent</span>
            <strong>{formatMoney(spending.totalSpent)}</strong>
          </p>
          {spending.lines.length === 0 ? (
            <p className="muted">No spending this month. Sync the bank to import transactions.</p>
          ) : (
            <ul className="bars">
              {spending.lines.map((line) => (
                <li key={line.categoryId ?? 'uncategorised'}>
                  <span className="bar-label">{line.categoryName ?? 'Uncategorised'}</span>
                  <span className="bar-track">
                    <span className="bar" style={{ width: `${(toNumber(line.total) / max) * 100}%` }} />
                  </span>
                  <span className="amount">{formatMoney(line.total)}</span>
                </li>
              ))}
            </ul>
          )}
        </>
      )}
    </section>
  )
}
