import request from '../utils/request'

export function getFeatureList() {
  return request.get('/api/v1/features')
}

export function getFeatureDetail(id) {
  return request.get(`/api/v1/features/${id}`)
}

export function createFeature(data) {
  return request.post('/api/v1/features', data)
}

export function updateFeature(id, data) {
  return request.put(`/api/v1/features/${id}`, data)
}

export function deleteFeature(id) {
  return request.delete(`/api/v1/features/${id}`)
}

export function updateFeatureStatus(id, status) {
  return request.put(`/api/v1/features/${id}/status`, { status })
}
