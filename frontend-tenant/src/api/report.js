import request from '../utils/request'

export function getReportDashboard(params) {
  return request.get('/api/v1/admin/reports/dashboard', { params })
}

export function getRevenueTrend(params) {
  return request.get('/api/v1/admin/reports/revenue-trend', { params })
}

export function getAppointmentDistribution(params) {
  return request.get('/api/v1/admin/reports/appointment-distribution', { params })
}

export function getServiceDistribution(params) {
  return request.get('/api/v1/admin/reports/service-distribution', { params })
}

export function getEmployeeRanking(params) {
  return request.get('/api/v1/admin/reports/employee-ranking', { params })
}