import request from '../utils/request'

export function getCategoryList(params) {
  return request.get('/api/v1/service-categories', { params })
}

export function getAllCategories() {
  return request.get('/api/v1/service-categories/all')
}

export function createCategory(data) {
  return request.post('/api/v1/service-categories', data)
}

export function updateCategory(id, data) {
  return request.put(`/api/v1/service-categories/${id}`, data)
}

export function deleteCategory(id) {
  return request.delete(`/api/v1/service-categories/${id}`)
}
