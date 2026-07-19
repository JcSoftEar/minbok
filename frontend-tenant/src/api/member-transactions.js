import request from '../utils/request'

export function getMemberTransactionList(params) {
  return request.get('/api/v1/tenant/member-transactions', { params })
}
