import request from '../utils/request'

// ===== Schedule Shifts =====

export function getShiftList(params) {
  return request.get('/api/v1/admin/schedule/shifts', { params })
}

export function getAllShifts() {
  return request.get('/api/v1/admin/schedule/shifts/all')
}

export function createShift(data) {
  return request.post('/api/v1/admin/schedule/shifts', data)
}

export function updateShift(id, data) {
  return request.put(`/api/v1/admin/schedule/shifts/${id}`, data)
}

export function deleteShift(id) {
  return request.delete(`/api/v1/admin/schedule/shifts/${id}`)
}

// ===== Staff Shifts =====

export function getWeekShifts(params) {
  return request.get('/api/v1/admin/schedule/week', { params })
}

export function getStaffShiftList(params) {
  return request.get('/api/v1/admin/schedule/staff-shifts', { params })
}

export function createStaffShift(data) {
  return request.post('/api/v1/admin/schedule/staff-shifts', data)
}

export function updateStaffShift(id, data) {
  return request.put(`/api/v1/admin/schedule/staff-shifts/${id}`, data)
}

export function deleteStaffShift(id) {
  return request.delete(`/api/v1/admin/schedule/staff-shifts/${id}`)
}

export function batchCreateShifts(data) {
  return request.post('/api/v1/admin/schedule/batch', data)
}

// ===== Swap Requests =====

export function getSwapRequestList(params) {
  return request.get('/api/v1/admin/schedule/swap-requests', { params })
}

export function createSwapRequest(data) {
  return request.post('/api/v1/admin/schedule/swap-requests', data)
}

export function approveSwapRequest(id, data) {
  return request.put(`/api/v1/admin/schedule/swap-requests/${id}/approve`, data)
}

// ===== Stats =====

export function getScheduleStats() {
  return request.get('/api/v1/admin/schedule/stats')
}