/// <reference types="msw/vite/client" />

interface ImportMetaEnv {
  /** Dev-only: serve the mock API (MSW) instead of the real backend. */
  readonly VITE_USE_MOCK?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
