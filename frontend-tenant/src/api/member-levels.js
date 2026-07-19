import request from '../utils/request'

export function getMemberLevelList(params) {
  return request.get('/api/v1/tenant/member-levels', { params })
}

export function getAllMemberLevels() {
  return request.get('/api/v1/tenant/member-levels/all')
}

export function createMemberLevel(data) {
  return request.post('/api/v1/tenant/member-levels', data)
}

export function updateMemberLevel(id, data) {
  return request.put(`/api/v1/tenant/member-levels/${id}`, data)
}

export function deleteMemberLevel(id) {
  return request.delete(`/api/v1/tenant/member-levels/${id}`)
}
