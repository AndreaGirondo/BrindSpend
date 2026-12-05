import { describe, expect, it } from 'vitest'
import { currentMonth, formatMonth, formatMoney, prettyPayload, shiftMonth, toNumber } from './format'

describe('format', () => {
  it('reads decimals sent as numbers or strings', () => {
    expect(toNumber(255.38)).toBe(255.38)
    expect(toNumber('255.38')).toBe(255.38)
  })

  it('formats money with the currency', () => {
    expect(formatMoney('255.38')).toBe('€255.38')
    expect(formatMoney(-42.5, 'EUR')).toBe('-€42.50')
  })

  it('works with months written yyyy-MM', () => {
    expect(currentMonth(new Date(2026, 10, 29))).toBe('2026-11')
    expect(shiftMonth('2026-01', -1)).toBe('2025-12')
    expect(shiftMonth('2026-12', 1)).toBe('2027-01')
    expect(formatMonth('2026-11')).toBe('November 2026')
  })

  it('pretty-prints JSON payloads and leaves other text unchanged', () => {
    expect(prettyPayload('{"totalSpent":260}')).toBe('{\n  "totalSpent": 260\n}')
    expect(prettyPayload('You are BlindSpend')).toBe('You are BlindSpend')
  })
})
