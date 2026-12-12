# TeamFlow Frontend

React + TypeScript + Vite + Tailwind CSS single-page app. Owner of this part: B (application core).

## Getting started

Requires Node 22+ (developed on Node 24).

```bash
npm install
npm run dev      # http://localhost:5173, /api is proxied to http://localhost:5120
```

| Script                 | Purpose                   |
| ---------------------- | ------------------------- |
| `npm run build`        | Typecheck and build       |
| `npm run typecheck`    | `tsc -b` (strict mode)    |
| `npm run lint`         | ESLint                    |
| `npm run format:check` | Prettier check            |
| `npm test`             | Vitest (API client tests) |

TypeScript is pinned to 6.0.x because `typescript-eslint` does not support TypeScript 7 yet.

## Dev-only switch

Set this as an environment variable or in `.env.development.local` (git-ignored). It is ignored in production builds.

- `VITE_USE_MOCK=true` serves a mock API with MSW instead of the real backend. Handlers live in `src/mocks/` and grow per feature phase. Mocked so far: health and auth. Sample login: `alice@example.test` / `Password1`; `locked@example.test` gives 423, `ratelimit@example.test` gives 429, `error@example.test` gives 500.

The mock worker is provided by the MSW Vite plugin and is never emitted in production builds.

## Structure

```text
src/
  app/        App, route table (routes.tsx), URL constants (paths.ts), temporary text lookup
  api/        fetch client, ApiError, global 401/409 events
  features/   feature code (auth guard for now)
  layouts/    AppLayout (navbar + sidebar) and PublicLayout (footer links)
  pages/      route pages (many are placeholders)
  components/temporary/   stand-ins for the shared design system
  mocks/      MSW handlers and sample data (dev only)
  types/      shared API types
```

Import from `src` with the `@/` alias.

## API layer

- All calls go through `src/api/client.ts`: relative `/api` base, `credentials: 'include'` (auth is an httpOnly cookie, the frontend never handles tokens).
- Failures throw `ApiError` (`status`, `code`, optional field `errors`, `retryAfterSeconds`). Status `0` means a network failure.
- `unauthorizedEvents` (401) and `conflictEvents` (409 stale update) are emitted for the app to react to. Nothing subscribes yet.
- Types in `src/types/api.ts` are marked as verified against the backend or assumed from the project plan.

## Integration notes

- **Backend (A):** CSRF strategy for cookie auth is still open. Organization, project and full task DTOs are assumed, not final.
- **Design system and i18n (C):** `src/components/temporary/*` and `src/app/temporaryText.ts` are replaceable stand-ins. Text keys are meant to carry over to react-i18next.
- **DevOps (D):** the Dockerfile builds with `npm run build` and nginx serves `dist/` with an SPA fallback. `/api` must be proxied to the backend.
- **Legal pages:** `/privacy` and `/terms` are placeholders; the content owner is not confirmed.

## Route ownership

Public: `/login`, `/register`, `/privacy`, `/terms`. Protected: `/`, `/organizations`, `/organizations/:orgId`, `/projects/:projectId`, `/tasks`. Unknown URLs show the 404 page.
