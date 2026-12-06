interface ImportMetaEnv {
  /** TEMPORARY dev-only switch used until the real Auth Context exists. */
  readonly VITE_TEMP_AUTH?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
