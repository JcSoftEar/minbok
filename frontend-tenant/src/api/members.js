import request from '../utils/request'

export function getMemberList(params) {
  return request.get('/api/v1/tenant/members', { params })
}

export function getMember(id) {
  return request.get(`/api/v1/tenant/members/${id}`)
}

export function createMember(data) {
  return request.post('/api/v1/tenant/members', data)
}

export function updateMember(id, data) {
  return request.put(`/api/v1/tenant/members/${id}`, data)
}

export function deleteMember(id) {
  return request.delete(`/api/v1/tenant/members/${id}`)
}

export function convertFromCustomer(data) {
  return request.post('/api/v1/tenant/members/convert-from-customer', data)
}

export function adjustMemberPoints(id, data) {
  return request.post(`/api/v1/tenant/members/${id}/adjust-points`, data)
}

export function adjustMemberLevel(id, data) {
  return request.post(`/api/v1/tenant/members/${id}/adjust-level`, data)
}

export function getMemberTransactions(id, params) {
  return request.get(`/api/v1/tenant/members/${id}/transactions`, { params })
}
