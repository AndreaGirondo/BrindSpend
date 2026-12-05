import { vi } from 'vitest'

type Handler = (request: Request) => Response | Promise<Response>

// Replaces fetch with a fake API: routes are "METHOD /path". Every request is recorded.
export function mockApi(routes: Record<string, Handler>) {
  const requests: Request[] = []

  vi.stubGlobal(
    'fetch',
    vi.fn(async (input: RequestInfo | URL) => {
      const request = input instanceof Request ? input : new Request(input)
      requests.push(request)
      const handler = routes[`${request.method} ${new URL(request.url).pathname}`]
      return handler ? handler(request) : new Response('Not found', { status: 404 })
    }),
  )

  return {
    requests,
    find: (method: string, path: string) =>
      requests.filter((r) => r.method === method && new URL(r.url).pathname === path),
  }
}

export function json(body: unknown, status = 200): Response {
  return new Response(JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } })
}
