// Authentication service: login / register
// returns { token, email, role } on success
// uses the mock backend or the real API depending on VITE_USE_MOCK.

import { request } from './httpClient'
import { USE_MOCK } from './config'
import { mockAuth } from './mock/mockAuth'

const httpAuthService = {
  login: (credentials) => request('/auth/login', { method: 'POST', body: credentials }),
  register: (data) => request('/auth/register', { method: 'POST', body: data }),
}

export const authService = USE_MOCK ? mockAuth : httpAuthService