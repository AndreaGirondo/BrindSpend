import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { json, mockApi } from '../test/mockApi'
import { TransparencyLog } from './TransparencyLog'

describe('TransparencyLog', () => {
  it('lists what the AI received, with the question and the payload', async () => {
    mockApi({
      'GET /api/transparency-log': () =>
        json([
          {
            id: 'log-1',
            createdAt: '2026-12-04T15:45:31Z',
            question: 'Categorisation of a merchant',
            functionCalled: 'SuggestCategory',
            payloadSent: 'Categories: Groceries, Restaurants\nMerchant: Marche Bio',
          },
        ]),
    })

    render(<TransparencyLog />)

    expect(await screen.findByText('Categorisation of a merchant')).toBeInTheDocument()
    expect(screen.getByText('SuggestCategory')).toBeInTheDocument()
    expect(screen.getByText(/Merchant: Marche Bio/)).toBeInTheDocument()
  })

  it('says so when the AI has not received anything', async () => {
    mockApi({ 'GET /api/transparency-log': () => json([]) })

    render(<TransparencyLog />)

    expect(await screen.findByText('The AI has not received anything yet.')).toBeInTheDocument()
  })
})
