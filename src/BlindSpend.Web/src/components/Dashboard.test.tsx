import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { json, mockApi } from '../test/mockApi'
import { Dashboard } from './Dashboard'

const spending = {
  month: '2026-11',
  totalSpent: 480.88,
  lines: [
    { categoryId: 'c1', categoryName: 'Restaurants', total: 255.38 },
    { categoryId: null, categoryName: null, total: 225.5 },
  ],
}

describe('Dashboard', () => {
  it('shows the month total and one bar per category, uncategorised included', async () => {
    mockApi({ 'GET /api/spending': () => json(spending) })

    render(<Dashboard month="2026-11" onMonthChange={vi.fn()} />)

    expect(await screen.findByText('€480.88')).toBeInTheDocument()
    expect(screen.getByText('Restaurants')).toBeInTheDocument()
    expect(screen.getByText('€255.38')).toBeInTheDocument()
    expect(screen.getByText('Uncategorised')).toBeInTheDocument()
  })

  it('asks the API for the selected month', async () => {
    const api = mockApi({ 'GET /api/spending': () => json(spending) })

    render(<Dashboard month="2026-11" onMonthChange={vi.fn()} />)
    await screen.findByText('€480.88')

    const request = api.find('GET', '/api/spending')[0]
    expect(new URL(request.url).searchParams.get('month')).toBe('2026-11')
  })

  it('syncs the bank, reports the counts and reloads the spending', async () => {
    const api = mockApi({
      'GET /api/spending': () => json(spending),
      'POST /api/sync': () =>
        json({
          accountsAdded: 0,
          transactionsAdded: 3,
          transactionsBooked: 4,
          transactionsRemoved: 0,
          transactionsCategorised: 2,
          stillUncategorised: 1,
        }),
    })
    render(<Dashboard month="2026-11" onMonthChange={vi.fn()} />)
    await screen.findByText('€480.88')

    await userEvent.click(screen.getByRole('button', { name: /sync bank/i }))

    expect(await screen.findByRole('status')).toHaveTextContent('3 new transactions, 2 categorised, 1 left to categorise.')
    expect(new URL(api.find('POST', '/api/sync')[0].url).searchParams.get('days')).toBe('90')
    expect(api.find('GET', '/api/spending')).toHaveLength(2)
  })

  it('moves to the previous month', async () => {
    mockApi({ 'GET /api/spending': () => json(spending) })
    const onMonthChange = vi.fn()
    render(<Dashboard month="2026-11" onMonthChange={onMonthChange} />)

    await userEvent.click(screen.getByRole('button', { name: 'Previous month' }))

    expect(onMonthChange).toHaveBeenCalledWith('2026-10')
  })

  it('explains when the API cannot be reached', async () => {
    mockApi({ 'GET /api/spending': () => new Response(null, { status: 500 }) })

    render(<Dashboard month="2026-11" onMonthChange={vi.fn()} />)

    expect(await screen.findByRole('alert')).toHaveTextContent('Is the API running?')
  })
})
