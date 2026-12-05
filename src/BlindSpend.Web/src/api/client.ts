import createClient from 'openapi-fetch'
import type { components, paths } from './schema'

// Typed API client: paths, parameters and bodies come from schema.ts, generated from the API's
// OpenAPI document ("npm run generate:api"). A renamed field in C# breaks the build here.
export const api = createClient<paths>({
  baseUrl: window.location.origin,
  // Resolved on each call, so tests can replace fetch.
  fetch: (request) => globalThis.fetch(request),
})

type Schemas = components['schemas']

export type Category = Schemas['CategoryDto']
export type Transaction = Schemas['TransactionDto']
export type Spending = Schemas['SpendingResponse']
export type SyncResult = Schemas['SyncResponse']
export type TransparencyEntry = Schemas['TransparencyLogEntry']
