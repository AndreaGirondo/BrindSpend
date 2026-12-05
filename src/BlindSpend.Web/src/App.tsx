import { useEffect, useState } from 'react'
import { Assistant } from './components/Assistant'
import { Dashboard } from './components/Dashboard'
import { Transactions } from './components/Transactions'
import { TransparencyLog } from './components/TransparencyLog'
import { currentMonth } from './format'

const tabs = [
  { id: 'dashboard', label: 'Spending' },
  { id: 'transactions', label: 'Transactions' },
  { id: 'assistant', label: 'Ask' },
  { id: 'transparency', label: 'Transparency log' },
] as const

type TabId = (typeof tabs)[number]['id']

// The open tab lives in the URL hash, so a link or a refresh lands on the same screen.
function tabFromHash(): TabId {
  const hash = window.location.hash.slice(1)
  return tabs.some((t) => t.id === hash) ? (hash as TabId) : 'dashboard'
}

export function App() {
  const [tab, setTab] = useState<TabId>(tabFromHash)
  const [month, setMonth] = useState(currentMonth)

  useEffect(() => {
    const onHashChange = () => setTab(tabFromHash())
    window.addEventListener('hashchange', onHashChange)
    return () => window.removeEventListener('hashchange', onHashChange)
  }, [])

  return (
    <div className="app">
      <header className="topbar">
        <div className="brand">
          <span className="logo" aria-hidden="true">
            ••••
          </span>
          <div>
            <h1>BlindSpend</h1>
            <p className="muted small">Your budget, answered by an AI that never sees your data.</p>
          </div>
        </div>
        <nav aria-label="Sections">
          {tabs.map((t) => (
            <a key={t.id} href={`#${t.id}`} aria-current={tab === t.id ? 'page' : undefined}>
              {t.label}
            </a>
          ))}
        </nav>
      </header>

      <main>
        {tab === 'dashboard' && <Dashboard month={month} onMonthChange={setMonth} />}
        {tab === 'transactions' && <Transactions month={month} onMonthChange={setMonth} />}
        {tab === 'assistant' && <Assistant month={month} />}
        {tab === 'transparency' && <TransparencyLog />}
      </main>
    </div>
  )
}
