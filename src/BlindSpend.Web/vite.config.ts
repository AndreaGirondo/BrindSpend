/// <reference types="vitest/config" />
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// Under Aspire, the API address is injected as services__api__https__0 (or http).
// Without Aspire, the API's own launch profile is used.
const apiTarget =
  process.env.services__api__https__0 ?? process.env.services__api__http__0 ?? 'https://localhost:7007'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: process.env.PORT ? Number(process.env.PORT) : 5173,
    // Same-origin calls to /api: no CORS to configure, and the browser never knows the API's address.
    proxy: {
      '/api': { target: apiTarget, changeOrigin: true, secure: false },
    },
  },
  test: {
    environment: 'jsdom',
    setupFiles: './src/test/setup.ts',
    restoreMocks: true,
  },
})
