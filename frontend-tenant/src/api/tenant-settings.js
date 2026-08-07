import request from '../utils/request'

export function getTenantSettings() {
  return request.get('/api/v1/tenant/settings')
}

export function updateTenantSettings(data) {
  return request.put('/api/v1/tenant/settings', data)
}

export function upgradeTenantPackage(data) {
  return request.post('/api/v1/tenant/settings/upgrade', data)
}

export function reinitializeServices() {
  return request.post('/api/v1/tenant/settings/reinitialize-services')
}