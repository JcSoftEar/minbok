import request from '../utils/request'

export function getBannerList(params) {
  return request.get('/api/v1/tenant/banners', { params })
}

export function createBanner(data) {
  return request.post('/api/v1/tenant/banners', data)
}

export function updateBanner(id, data) {
  return request.put(`/api/v1/tenant/banners/${id}`, data)
}

export function deleteBanner(id) {
  return request.delete(`/api/v1/tenant/banners/${id}`)
}

export function uploadFile(file) {
  const formData = new FormData()
  formData.append('file', file)
  return request.post('/api/v1/tenant/upload', formData, {
    headers: { 'Content-Type': 'multipart/form-data' }
  })
}