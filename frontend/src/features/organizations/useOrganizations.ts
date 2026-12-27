import { useCallback } from 'react'
import { useApiResource } from '@/hooks/useApiResource'
import type { Id } from '@/types/api'
import { getOrganization, listOrganizations, type OrganizationListParams } from './organizationApi'

/** One page of the signed-in user's organizations. */
export function useOrganizations({ page, pageSize }: OrganizationListParams = {}) {
  const load = useCallback(
    (signal: AbortSignal) =>
      listOrganizations(
        { ...(page !== undefined && { page }), ...(pageSize !== undefined && { pageSize }) },
        signal,
      ),
    [page, pageSize],
  )
  return useApiResource(load)
}

/** A single organization, including the caller's role in it. */
export function useOrganization(id: Id) {
  const load = useCallback((signal: AbortSignal) => getOrganization(id, signal), [id])
  return useApiResource(load)
}
