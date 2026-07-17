import request from '../utils/request'

export function getPackageList(params) {
  return request.get('/api/v1/packages', { params })
}

export function getPackageDetail(id) {
  return request.get(`/api/v1/packages/${id}`)
}

export function updatePackage(id, data) {
  return request.put(`/api/v1/packages/${id}`, data)
}
