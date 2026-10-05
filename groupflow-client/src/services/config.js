// central configuration for the client-side API service layer.
// values come from the .env file (see .env.example).

/** When true, all services use mock data instead of the real API. */
export const USE_MOCK = import.meta.env.VITE_USE_MOCK !== 'false'

/** Base URL for the real API, e.g. "/api" (dev proxy) or a full https URL in production. */
export const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || '/api'

/** Business rule shared with the server: max number of students per group. */
export const MAX_GROUP_MEMBERS = 5