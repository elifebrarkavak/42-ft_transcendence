import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import App from '@/app/App'

async function start() {
  // Mock API: development only, and only when VITE_USE_MOCK=true.
  // The import.meta.env.DEV guard lets the bundler drop all mock code from production builds.
  if (import.meta.env.DEV && import.meta.env.VITE_USE_MOCK === 'true') {
    try {
      const { enableMocking } = await import('@/mocks/enable')
      await enableMocking()
    } catch (error) {
      // Keep the app usable (against the real API) if the mock worker cannot start.
      console.error('Mock API could not be started', error)
    }
  }

  createRoot(document.getElementById('root')!).render(
    <StrictMode>
      <App />
    </StrictMode>,
  )
}

void start()
