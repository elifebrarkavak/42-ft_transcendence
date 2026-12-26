import { createBrowserRouter } from 'react-router'
import { routeConfig } from './routeConfig'

// The route table lives in routeConfig so tests can render it with a memory router.
export const router = createBrowserRouter(routeConfig)
