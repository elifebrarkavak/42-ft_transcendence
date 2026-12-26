import { network } from 'virtual:msw'
import { handlers } from './handlers'

/** Starts the mock API in the browser. Only ever imported from the dev-only branch in main.tsx. */
export async function enableMocking(): Promise<void> {
  network.configure({ handlers })
  await network.enable()
}
