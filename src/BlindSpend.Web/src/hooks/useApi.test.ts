import { act, renderHook, waitFor } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import { useApi } from './useApi'

describe('useApi', () => {
  it('returns the data once loaded', async () => {
    const request = vi.fn(() => Promise.resolve({ data: [1, 2, 3] }))

    const { result } = renderHook(() => useApi(request, 'Failed'))

    await waitFor(() => expect(result.current.data).toEqual([1, 2, 3]))
    expect(result.current.error).toBeNull()
  })

  it('returns the error message when the API answers with an error', async () => {
    const request = () => Promise.resolve({ error: { status: 500 } })

    const { result } = renderHook(() => useApi(request, 'Failed'))

    await waitFor(() => expect(result.current.error).toBe('Failed'))
  })

  it('ignores a response that arrives after the request changed', async () => {
    let resolveOld: (value: { data: string }) => void = () => {}
    const oldRequest = () => new Promise<{ data: string }>((resolve) => (resolveOld = resolve))
    const newRequest = () => Promise.resolve({ data: 'November' })
    const { result, rerender } = renderHook(({ request }) => useApi(request, 'Failed'), {
      initialProps: { request: oldRequest },
    })

    rerender({ request: newRequest })
    await waitFor(() => expect(result.current.data).toBe('November'))
    await act(async () => resolveOld({ data: 'October' }))

    expect(result.current.data).toBe('November')
  })

  it('loads again on reload', async () => {
    const request = vi.fn(() => Promise.resolve({ data: 'ok' }))
    const { result } = renderHook(() => useApi(request, 'Failed'))
    await waitFor(() => expect(result.current.data).toBe('ok'))

    act(() => result.current.reload())

    await waitFor(() => expect(request).toHaveBeenCalledTimes(2))
  })
})
