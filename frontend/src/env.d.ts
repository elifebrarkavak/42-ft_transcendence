/// <reference types="msw/vite/client" />

interface ImportMetaEnv {
  /** TEMPORARY dev-only switch used until the real Auth Context exists. */
  readonly VITE_TEMP_AUTH?: string
  /** Dev-only: serve the mock API (MSW) instead of the real backend. */
  readonly VITE_USE_MOCK?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
