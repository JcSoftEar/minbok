import request from '../utils/request'

export function getTenantApprovalList(params) {
  return request.get('/api/v1/admin/tenant-approvals', { params })
}

export function approveTenant(tenantId, data) {
  return request.post(`/api/v1/admin/tenant-approvals/${tenantId}/approve`, data)
}

export function getTenantApprovalHistory(tenantId) {
  return request.get(`/api/v1/admin/tenant-approvals/${tenantId}/history`)
}

export function getTenantApprovalCounts() {
  return request.get('/api/v1/admin/tenant-approvals/counts')
}

export function getAdminConfigList() {
  return request.get('/api/v1/admin/config/list')
}

export function getAdminConfig(key) {
  return request.get(`/api/v1/admin/config/${key}`)
}

export function updateAdminConfig(key, data) {
  return request.put(`/api/v1/admin/config/${key}`, data)
}

export function testDingTalk() {
  return request.post('/api/v1/admin/config/test-dingtalk')
}