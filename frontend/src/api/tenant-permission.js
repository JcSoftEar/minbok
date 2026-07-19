import request from '../utils/request'

export function getTenantPermissionTree() {
  return request.get('/api/v1/system/tenant-permissions/tree')
}

export function getTenantPermissionList(module) {
  return request.get('/api/v1/system/tenant-permissions/list', { params: { module } })
}

export function createTenantPermission(data) {
  return request.post('/api/v1/system/tenant-permissions', data)
}

export function updateTenantPermission(id, data) {
  return request.put(`/api/v1/system/tenant-permissions/${id}`, data)
}

export function deleteTenantPermission(id) {
  return request.delete(`/api/v1/system/tenant-permissions/${id}`)
}

export function syncTenantPermissions() {
  return request.post('/api/v1/system/tenant-permissions/sync')
}
