import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it } from 'vitest'
import { json, mockApi } from '../test/mockApi'
import { Assistant } from './Assistant'

const question = 'How much did I spend on restaurants in November 2026?'

const log = [
  {
    id: 'log-2',
    createdAt: '2026-12-04T15:45:31Z',
    question,
    functionCalled: 'GetSpending',
    payloadSent: '{"category":"Restaurants","period":"2026-11","totalSpent":260,"rounded":true}',
  },
  {
    id: 'log-1',
    createdAt: '2026-12-04T15:45:07Z',
    question,
    functionCalled: 'Question',
    payloadSent: 'You are BlindSpend...\n' + question,
  },
  {
    id: 'other',
    createdAt: '2026-12-04T15:00:00Z',
    question: 'Another question',
    functionCalled: 'GetMonthlyMargin',
    payloadSent: '{"remainingAfterExpenses":230}',
  },
]

describe('Assistant', () => {
  it('shows the answer and exactly what the AI received for it, oldest first', async () => {
    const api = mockApi({
      'POST /api/questions': () => json({ answer: 'About €260 on restaurants.', transparencyLogIds: ['log-1', 'log-2'] }),
      'GET /api/transparency-log': () => json(log),
    })
    render(<Assistant month="2026-11" />)

    await userEvent.type(screen.getByLabelText('Your question'), question)
    await userEvent.click(screen.getByRole('button', { name: 'Ask' }))

    expect(await screen.findByText('About €260 on restaurants.')).toBeInTheDocument()
    const functions = (await screen.findAllByText(/^(Question|GetSpending|GetMonthlyMargin)$/)).map((e) => e.textContent)
    expect(functions).toEqual(['Question', 'GetSpending']) // the unrelated exchange is not shown
    expect(screen.getByText(/"totalSpent": 260/)).toBeInTheDocument()
    expect(await api.find('POST', '/api/questions')[0].json()).toEqual({ question })
  })

  it('asks a suggested question in one click', async () => {
    const api = mockApi({
      'POST /api/questions': () => json({ answer: 'About €260.', transparencyLogIds: [] }),
      'GET /api/transparency-log': () => json([]),
    })
    render(<Assistant month="2026-11" />)

    await userEvent.click(screen.getByRole('button', { name: question }))

    expect(await screen.findByText('About €260.')).toBeInTheDocument()
    expect(await api.find('POST', '/api/questions')[0].json()).toEqual({ question })
  })

  it('explains that the AI is unavailable when the API answers 503', async () => {
    mockApi({ 'POST /api/questions': () => json({ title: 'The AI assistant is unavailable.' }, 503) })
    render(<Assistant month="2026-11" />)

    await userEvent.type(screen.getByLabelText('Your question'), question)
    await userEvent.click(screen.getByRole('button', { name: 'Ask' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('The AI is unavailable')
  })

  it('does not call the API for an empty question', async () => {
    const api = mockApi({})
    render(<Assistant month="2026-11" />)

    await userEvent.click(screen.getByRole('button', { name: 'Ask' }))

    expect(screen.getByRole('alert')).toHaveTextContent('Type a question first.')
    expect(api.requests).toHaveLength(0)
  })
})
