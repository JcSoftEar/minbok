import request from '../utils/request'

export function getTenantUserList(params) {
  return request.get('/api/v1/tenant-users', { params })
}

export function createTenantUser(data) {
  return request.post('/api/v1/tenant-users', data)
}

export function updateTenantUser(id, data) {
  return request.put(`/api/v1/tenant-users/${id}`, data)
}

export function deleteTenantUser(id) {
  return request.delete(`/api/v1/tenant-users/${id}`)
}

export function resetTenantUserPassword(id, data) {
  return request.put(`/api/v1/tenant-users/${id}/reset-password`, data)
}
