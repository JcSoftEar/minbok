export interface ApiResponse<T = unknown> {
  code: number
  message: string
  data: T
  total?: number
}

export interface PageQuery {
  page?: number
  pageSize?: number
}
