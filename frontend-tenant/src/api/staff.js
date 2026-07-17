import request from '../utils/request'

export function getStaffList(params) {
  return request.get('/api/v1/staff', { params })
}

export function getAllStaff() {
  return request.get('/api/v1/staff/all')
}

export function createStaff(data) {
  return request.post('/api/v1/staff', data)
}

export function updateStaff(id, data) {
  return request.put(`/api/v1/staff/${id}`, data)
}

export function deleteStaff(id) {
  return request.delete(`/api/v1/staff/${id}`)
}
