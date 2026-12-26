import { http, HttpResponse } from 'msw'

// Mirrors GET /api/health on the real backend.
export const systemHandlers = [
  http.get('/api/health', () =>
    HttpResponse.json({
      status: 'ok',
      application: 'TeamFlow',
      database: 'ok',
      time: new Date().toISOString(),
    }),
  ),
]
