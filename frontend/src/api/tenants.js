import request from '../utils/request'

export function getTenantList(params) {
  return request.get('/api/v1/tenants', { params })
}

export function getTenantDetail(id) {
  return request.get(`/api/v1/tenants/${id}`)
}

export function createTenant(data) {
  return request.post('/api/v1/tenants', data)
}

export function updateTenant(id, data) {
  return request.put(`/api/v1/tenants/${id}`, data)
}

export function deleteTenant(id) {
  return request.delete(`/api/v1/tenants/${id}`)
}

export function getTenantPermissions(id) {
  return request.get(`/api/v1/tenants/${id}/permissions`)
}

export function setTenantPermissions(id, permissionCodes) {
  return request.put(`/api/v1/tenants/${id}/permissions`, { permissionCodes })
}
