import { msw } from 'msw/vite'
import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { fileURLToPath, URL } from 'node:url'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), tailwindcss(), msw()],
  // Dev proxy kept from the Docker setup's vite.config.js so /api stays same-origin.
  server: {
    proxy: {
      '/api': {
        target: 'http://localhost:5120',
        changeOrigin: true,
      },
    },
  },
  resolve: {
    alias: { '@': fileURLToPath(new URL('./src', import.meta.url)) },
  },
})
