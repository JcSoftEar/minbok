import request from '../utils/request'

export function getScheduleList(params) {
  return request.get('/api/v1/tenant/schedules', { params })
}

export function createSchedule(data) {
  return request.post('/api/v1/tenant/schedules', data)
}

export function updateSchedule(id, data) {
  return request.put(`/api/v1/tenant/schedules/${id}`, data)
}

export function deleteSchedule(id) {
  return request.delete(`/api/v1/tenant/schedules/${id}`)
}
