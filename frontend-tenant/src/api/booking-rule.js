import request from '../utils/request'

export function getBookingRule(storeId) {
  return request.get('/api/v1/tenant/booking-rule', { params: { storeId } })
}

export function saveBookingRule(data) {
  return request.put('/api/v1/tenant/booking-rule', data)
}
