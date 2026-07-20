import request from '../utils/request'

export function tenantLogin(data) {
  return request.post('/api/v1/auth/tenant-login', data)
}

export function logout() {
  return request.post('/api/v1/auth/logout')
}

export function getProfile() {
  return request.get('/api/v1/auth/profile')
}

export function getUserMenus() {
  return request.get('/api/v1/auth/menus')
}

export function updateProfile(data) {
  return request.put('/api/v1/auth/profile', data)
}

export function changePassword(data) {
  return request.put('/api/v1/auth/password', data)
}

export function register(data) {
  return request.post('/api/v1/auth/register', data)
}

export function checkPhone(phone) {
  return request.get('/api/v1/auth/check-phone', { params: { phone } })
}

export function checkUsername(username) {
  return request.get('/api/v1/auth/check-username', { params: { username } })
}
