import request from '../utils/request'

export function getReservationList(params) {
  return request.get('/api/v1/tenant/reservations', { params })
}

export function createReservation(data) {
  return request.post('/api/v1/tenant/reservations', data)
}

export function confirmReservation(id, data) {
  return request.put(`/api/v1/tenant/reservations/${id}/confirm`, data)
}

export function markArrived(id) {
  return request.put(`/api/v1/tenant/reservations/${id}/arrive`)
}

export function completeReservation(id) {
  return request.put(`/api/v1/tenant/reservations/${id}/complete`)
}

export function cancelReservation(id, data) {
  return request.put(`/api/v1/tenant/reservations/${id}/cancel`, data)
}

export function postponeReservation(id, data) {
  return request.put(`/api/v1/tenant/reservations/${id}/postpone`, data)
}

export function deleteReservation(id) {
  return request.delete(`/api/v1/tenant/reservations/${id}`)
}
