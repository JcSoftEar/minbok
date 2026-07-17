import request from '../utils/request'

export function getServiceItemList(params) {
  return request.get('/api/v1/service-items', { params })
}

export function createServiceItem(data) {
  return request.post('/api/v1/service-items', data)
}

export function updateServiceItem(id, data) {
  return request.put(`/api/v1/service-items/${id}`, data)
}

export function deleteServiceItem(id) {
  return request.delete(`/api/v1/service-items/${id}`)
}
