// Shared API types.
// "Verified" sections mirror backend code that exists today.
// "ASSUMED" sections follow teamflow_project_plan_v2.md and are NOT a final contract:
// confirm with the backend (A) before relying on them.

/** UTC ISO-8601 timestamp, e.g. "2026-12-06T09:49:41Z". */
export type IsoDateString = string
export type Id = string

// ---- Errors (verified: backend ApiErrorResponse) ----
export type FieldErrorCodes = Record<string, string[]>

export type ApiErrorBody = {
  status: number
  code: string
  errors?: FieldErrorCodes
}

// ---- Pagination (verified: GET /api/tasks) ----
export type PagedResponse<T> = {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
}

// ---- Roles ----
export type SiteRole = 'USER' | 'SITE_ADMIN'
// Verified: OrganizationRole enum in the backend feat/organizations branch.
export type OrganizationRole = 'ADMIN' | 'MANAGER' | 'MEMBER'

// ---- Auth (verified) ----
export type RegisterRequest = { name: string; email: string; password: string }
export type LoginRequest = { email: string; password: string }

/** POST /api/auth/register -> 201. The user is not signed in afterwards. */
export type RegisterResponse = { id: Id; name: string; email: string }

/** POST /api/auth/login and GET /api/auth/me (204 with no body when signed out). */
export type CurrentUser = {
  id: Id
  name: string
  email: string | null
  avatarUrl: string | null
  siteRole: SiteRole
}

// ---- Tasks ----
export type TaskStatus = 'TODO' | 'IN_PROGRESS' | 'DONE'
// ASSUMED: priority (plan v2 section 8); not in the backend yet.
export type TaskPriority = 'LOW' | 'MEDIUM' | 'HIGH'

/** Verified: fields the backend returns today. `version` is the concurrency token. */
export type TaskBase = {
  id: Id
  title: string
  status: TaskStatus
  createdAt: IsoDateString
  version: number
}

/** ASSUMED: full task as planned in plan v2 section 8. */
export type Task = TaskBase & {
  description: string | null
  priority: TaskPriority
  deadline: IsoDateString | null
  projectId: Id
  assignedUserId: Id | null
  createdByUserId: Id | null
  updatedAt: IsoDateString
}

// ---- Organizations ----
// Verified against the backend branch feat/organizations (OrganizationDtos.cs); that branch is
// not on main yet, so re-check after it is merged.

/** POST /api/organizations and PUT /api/organizations/{id}: the name is trimmed by the backend. */
export type OrganizationRequest = { name: string }

/** GET /api/organizations/{id}, POST (201) and PUT. `myRole` is the caller's role in this organization. */
export type Organization = {
  id: Id
  name: string
  ownerId: Id | null
  myRole: OrganizationRole
  createdAt: IsoDateString
  updatedAt: IsoDateString
}

/** One row of GET /api/organizations (only organizations the caller is a member of). */
export type OrganizationListItem = {
  id: Id
  name: string
  myRole: OrganizationRole
  createdAt: IsoDateString
}

// ---- Organization members and projects (ASSUMED: plan v2 sections 5 and 7) ----
export type OrganizationMember = {
  id: Id
  userId: Id
  organizationId: Id
  role: OrganizationRole
  joinedAt: IsoDateString
}

export type Project = {
  id: Id
  name: string
  description: string | null
  organizationId: Id
  createdByUserId: Id | null
  createdAt: IsoDateString
  updatedAt: IsoDateString
}
