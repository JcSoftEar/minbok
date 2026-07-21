import request from '../utils/request'

// ===== Coupons =====

export function getCouponList(params) {
  return request.get('/api/v1/admin/coupons', { params })
}

export function createCoupon(data) {
  return request.post('/api/v1/admin/coupons', data)
}

export function updateCoupon(id, data) {
  return request.put(`/api/v1/admin/coupons/${id}`, data)
}

export function toggleCoupon(id) {
  return request.put(`/api/v1/admin/coupons/${id}/toggle`)
}

export function deleteCoupon(id) {
  return request.delete(`/api/v1/admin/coupons/${id}`)
}

export function getCouponStats() {
  return request.get('/api/v1/admin/coupons/stats')
}

// ===== Activities =====

export function getActivityList(params) {
  return request.get('/api/v1/admin/activities', { params })
}

export function createActivity(data) {
  return request.post('/api/v1/admin/activities', data)
}

export function updateActivity(id, data) {
  return request.put(`/api/v1/admin/activities/${id}`, data)
}

export function deleteActivity(id) {
  return request.delete(`/api/v1/admin/activities/${id}`)
}