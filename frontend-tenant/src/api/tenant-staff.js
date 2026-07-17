import request from '../utils/request'

export function getTenantStaffList(params) {
  return request.get('/api/v1/tenant/users', { params })
}

export function createTenantStaff(data) {
  return request.post('/api/v1/tenant/users', data)
}

export function updateTenantStaff(id, data) {
  return request.put(`/api/v1/tenant/users/${id}`, data)
}

export function resetTenantStaffPassword(id, data) {
  return request.put(`/api/v1/tenant/users/${id}/reset-password`, data)
}

export function deleteTenantStaff(id) {
  return request.delete(`/api/v1/tenant/users/${id}`)
}
