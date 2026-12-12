import { authHandlers } from './auth'
import { systemHandlers } from './system'

// Feature handlers (auth, organizations, projects, tasks, ...) are added in their own phases.
export const handlers = [...systemHandlers, ...authHandlers]
