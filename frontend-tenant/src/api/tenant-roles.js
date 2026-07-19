import request from '../utils/request'

export function getRoleList(params) {
  return request.get('/api/v1/tenant/roles', { params })
}

export function getAllRoles() {
  return request.get('/api/v1/tenant/roles/all')
}

export function createRole(data) {
  return request.post('/api/v1/tenant/roles', data)
}

export function updateRole(id, data) {
  return request.put(`/api/v1/tenant/roles/${id}`, data)
}

export function deleteRole(id) {
  return request.delete(`/api/v1/tenant/roles/${id}`)
}

export function getRolePermissions(id) {
  return request.get(`/api/v1/tenant/roles/${id}/permissions`)
}

export function getAssignablePermissions(id) {
  return request.get(`/api/v1/tenant/roles/${id}/assignable-permissions`)
}

export function setRolePermissions(id, data) {
  return request.put(`/api/v1/tenant/roles/${id}/permissions`, data)
}
