// Manages host-injected OAuth2 / JWT session context from the Alkami banking container
const DEMO_SESSION = {
  memberId: 'M-4821',
  memberName: 'Andrew Jarrett',
  memberNumber: '•••• 4821',
  scopes: ['accounts:read', 'transfers:write'],
  token: 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJtZW1iZXJfaWQiOiJNLTI0ODIxIiwic2NvcGUiOiJhY2NvdW50czpyZWFkIHRyYW5zZmVyczp3cml0ZSJ9.demo-signature',
  expiresAt: Date.now() + 15 * 60 * 1000
}

export function getActiveMemberSession() {
  const isExpired = Date.now() > DEMO_SESSION.expiresAt
  return {
    isAuthenticated: !isExpired,
    ...DEMO_SESSION
  }
}

export function getAuthHeaders() {
  const session = getActiveMemberSession()
  if (!session.isAuthenticated) {
    throw new Error('Session expired. Please re-authenticate via the host banking portal.')
  }

  return {
    'Authorization': `Bearer ${session.token}`,
    'Content-Type': 'application/json',
    'X-Alkami-Member-Context': session.memberId
  }
}
