export interface Customer {
  id: string
  tenantId: string
  name: string
  phone: string
  avatar?: string
  gender?: number
  lastLoginTime?: string
}

export interface ClientTenant {
  id: string
  name: string
  logo?: string
  contactPhone?: string
  contactWechat?: string
  theme?: string
}

export interface Store {
  id: string
  storeName: string
  contactName: string
  contactPhone: string
  address?: string
  businessHours?: string
}

export interface ServiceCategory {
  id: string
  name: string
  sort: number
}

export interface ServiceItem {
  id: string
  categoryId: string
  categoryName?: string
  name: string
  duration: number
  price: number
  originalPrice?: number
  description?: string
  imageUrl?: string
}

export interface Staff {
  id: string
  storeId: string
  name: string
  avatar?: string
  title?: string
  description?: string
}

export interface Schedule {
  id: string
  staffId: string
  staffName?: string
  storeId: string
  dateType: number
  dayOfWeek?: number
  specificDate?: string
  startTime: string
  endTime: string
}

export interface ReservationItem {
  id: string
  serviceItemId: string
  serviceItemName?: string
  staffId?: string
  staffName?: string
  startTime: string
  endTime: string
  price: number
  duration: number
  status: number
}

export interface Reservation {
  id: string
  storeId: string
  storeName?: string
  customerName: string
  customerPhone: string
  status: number
  appointmentDate: string
  totalPrice: number
  totalDuration: number
  cancelReason?: string
  cancelBy?: string
  remark?: string
  createTime: string
  confirmTime?: string
  arriveTime?: string
  completeTime?: string
  cancelTime?: string
  items: ReservationItem[]
}
