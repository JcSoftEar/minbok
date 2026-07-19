import request from '../utils/request'

export function getCardList(params) {
  return request.get('/api/v1/tenant/cards', { params })
}

export function getCard(id) {
  return request.get(`/api/v1/tenant/cards/${id}`)
}

export function createCard(data) {
  return request.post('/api/v1/tenant/cards', data)
}

export function updateCard(id, data) {
  return request.put(`/api/v1/tenant/cards/${id}`, data)
}

export function deleteCard(id) {
  return request.delete(`/api/v1/tenant/cards/${id}`)
}

export function rechargeCard(id, data) {
  return request.post(`/api/v1/tenant/cards/${id}/recharge`, data)
}

export function consumeCard(id, data) {
  return request.post(`/api/v1/tenant/cards/${id}/consume`, data)
}

export function refundCard(id, data) {
  return request.post(`/api/v1/tenant/cards/${id}/refund`, data)
}
