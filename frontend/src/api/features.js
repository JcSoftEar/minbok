import request from '../utils/request'

export function getFeatureList() {
  return request.get('/api/v1/features')
}

export function updateFeatureStatus(id, status) {
  return request.put(`/api/v1/features/${id}/status`, { status })
}