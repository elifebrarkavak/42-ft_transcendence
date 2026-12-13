import { fileURLToPath, URL } from 'node:url'
import { defineConfig } from 'vitest/config'

const alias = { '@': fileURLToPath(new URL('./src', import.meta.url)) }

// Separate from vite.config.ts so tests do not load the app's dev-only plugins.
// Plain logic tests run in node; component and routing tests (*.test.tsx) run in jsdom.
export default defineConfig({
  test: {
    projects: [
      {
        resolve: { alias },
        test: { name: 'logic', environment: 'node', include: ['src/**/*.test.ts'] },
      },
      {
        resolve: { alias },
        test: {
          name: 'ui',
          environment: 'jsdom',
          include: ['src/**/*.test.tsx'],
          setupFiles: ['src/test/setup.ts'],
        },
      },
    ],
  },
})
