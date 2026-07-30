import request from '../utils/request'

export function getPlatformDashboard() {
  return request.get('/api/v1/platform/dashboard')
}