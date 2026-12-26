import { api } from '@/api/client'
import type {
  Id,
  Organization,
  OrganizationListItem,
  OrganizationRequest,
  PagedResponse,
} from '@/types/api'

// Organization endpoints (backend: OrganizationsController).
// Access rules, answered by the backend (the UI only hides what the user cannot do):
// - list/detail: any member; a non-member gets 404 ORGANIZATION_NOT_FOUND (existence is not leaked)
// - update/delete: ADMIN only; other members get 403 FORBIDDEN
// - name: required, at most 100 characters (400 VALIDATION_ERROR with errors.name)

const base = '/organizations'
const orgPath = (id: Id) => `${base}/${encodeURIComponent(id)}`

export type OrganizationListParams = { page?: number; pageSize?: number }

/** GET /api/organizations: the organizations the signed-in user belongs to, by name. */
export function listOrganizations(params: OrganizationListParams = {}, signal?: AbortSignal) {
  return api.get<PagedResponse<OrganizationListItem>>(base, {
    query: { page: params.page, pageSize: params.pageSize },
    ...(signal && { signal }),
  })
}

/** GET /api/organizations/{id}. */
export function getOrganization(id: Id, signal?: AbortSignal) {
  return api.get<Organization>(orgPath(id), { ...(signal && { signal }) })
}

/** POST /api/organizations (201). The creator becomes ADMIN. */
export function createOrganization(payload: OrganizationRequest, signal?: AbortSignal) {
  return api.post<Organization>(base, { body: payload, ...(signal && { signal }) })
}

/** PUT /api/organizations/{id}. ADMIN only. */
export function updateOrganization(id: Id, payload: OrganizationRequest, signal?: AbortSignal) {
  return api.put<Organization>(orgPath(id), { body: payload, ...(signal && { signal }) })
}

/** DELETE /api/organizations/{id} (204). ADMIN only; memberships are removed with it. */
export function deleteOrganization(id: Id, signal?: AbortSignal) {
  return api.delete<void>(orgPath(id), { ...(signal && { signal }) })
}
