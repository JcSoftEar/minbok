import request from '../utils/request'

export function getStoreList(params) {
  return request.get('/api/v1/stores', { params })
}

export function createStore(data) {
  return request.post('/api/v1/stores', data)
}

export function updateStore(id, data) {
  return request.put(`/api/v1/stores/${id}`, data)
}

export function deleteStore(id) {
  return request.delete(`/api/v1/stores/${id}`)
}
