import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it } from 'vitest'
import { App } from './App'
import { json, mockApi } from './test/mockApi'

describe('App', () => {
  it('opens on the spending dashboard', async () => {
    mockApi({ 'GET /api/spending': () => json({ month: '2026-11', totalSpent: 0, lines: [] }) })

    render(<App />)

    expect(screen.getByRole('heading', { name: 'Spending' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Spending' })).toHaveAttribute('aria-current', 'page')
  })

  it('switches screen from the navigation and keeps it in the URL', async () => {
    mockApi({
      'GET /api/spending': () => json({ month: '2026-11', totalSpent: 0, lines: [] }),
      'GET /api/transparency-log': () => json([]),
    })
    render(<App />)

    await userEvent.click(screen.getByRole('link', { name: 'Transparency log' }))

    expect(await screen.findByRole('heading', { name: 'Transparency log' })).toBeInTheDocument()
    expect(window.location.hash).toBe('#transparency')
  })
})
