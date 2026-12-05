import { render, screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { json, mockApi } from '../test/mockApi'
import { Transactions } from './Transactions'

const categories = [
  { id: 'groceries', name: 'Groceries', parentId: null },
  { id: 'shopping', name: 'Shopping', parentId: null },
]

const market = {
  id: 'tx-1',
  bookingDate: '2026-11-20',
  amount: -24.1,
  currency: 'EUR',
  rawLabel: 'CB SQ *MARCHE BIO 20/11',
  merchant: 'Marche Bio',
  status: 'Pending',
  categoryId: null,
  categoryName: null,
  categorySource: null,
}

const salary = {
  ...market,
  id: 'tx-2',
  amount: 2850,
  rawLabel: 'VIR SEPA SALAIRE ACME SAS',
  status: 'Booked',
  categoryId: 'groceries',
  categoryName: 'Groceries',
  categorySource: 'Provider',
}

describe('Transactions', () => {
  it('lists the month transactions with their category source and pending status', async () => {
    mockApi({
      'GET /api/transactions': () => json([market, salary]),
      'GET /api/categories': () => json(categories),
    })

    render(<Transactions month="2026-11" onMonthChange={vi.fn()} />)

    const marketRow = (await screen.findByText('CB SQ *MARCHE BIO 20/11')).closest('tr')!
    expect(within(marketRow).getByText('Pending')).toBeInTheDocument()
    expect(within(marketRow).getByText('-€24.10')).toBeInTheDocument()
    const salaryRow = screen.getByText('VIR SEPA SALAIRE ACME SAS').closest('tr')!
    expect(within(salaryRow).getByText('Bank')).toBeInTheDocument()
  })

  it('sends a correction and reports the learnt rule', async () => {
    const api = mockApi({
      'GET /api/transactions': () => json([market]),
      'GET /api/categories': () => json(categories),
      'PUT /api/transactions/tx-1/category': () => json({ ruleCreated: true, otherTransactionsCategorised: 12 }),
    })
    render(<Transactions month="2026-11" onMonthChange={vi.fn()} />)
    const select = await screen.findByRole('combobox', { name: 'Category of CB SQ *MARCHE BIO 20/11' })
    await screen.findByRole('option', { name: 'Groceries' })

    await userEvent.selectOptions(select, 'groceries')

    expect(await screen.findByRole('status')).toHaveTextContent('Rule learnt: 12 similar transactions categorised.')
    const put = api.find('PUT', '/api/transactions/tx-1/category')[0]
    expect(await put.json()).toEqual({ categoryId: 'groceries' })
    expect(api.find('GET', '/api/transactions')).toHaveLength(2)
  })

  it('says so when the month is empty', async () => {
    mockApi({
      'GET /api/transactions': () => json([]),
      'GET /api/categories': () => json(categories),
    })

    render(<Transactions month="2026-11" onMonthChange={vi.fn()} />)

    expect(await screen.findByText('No transactions this month.')).toBeInTheDocument()
  })
})
