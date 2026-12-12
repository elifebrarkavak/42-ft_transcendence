// Tiny event hub so the API client can report global conditions without importing React
// code (router, toasts, auth state). The app subscribes once, e.g. in the Auth Context.
import type { ApiError } from './errors'

type Handler = (error: ApiError) => void

function createChannel() {
  const handlers = new Set<Handler>()
  return {
    subscribe(handler: Handler): () => void {
      handlers.add(handler)
      return () => {
        handlers.delete(handler)
      }
    },
    emit(error: ApiError) {
      handlers.forEach((handler) => handler(error))
    },
  }
}

/** Emitted when a request fails with 401 (unless the request opted out). */
export const unauthorizedEvents = createChannel()
