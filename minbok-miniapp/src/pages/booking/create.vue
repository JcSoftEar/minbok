<template>
  <view class="page">
    <!-- Loading state -->
    <view v-if="pageLoading" class="loading">加载中...</view>

    <!-- Error state -->
    <view v-else-if="pageError" class="empty">{{ pageError }}</view>

    <template v-else>
      <!-- Header: Store & Service Info -->
      <view class="header">
        <view class="store-name">{{ store?.storeName || '门店加载中...' }}</view>
        <view v-if="serviceItem" class="service-info">
          <text>{{ serviceItem.name }}</text>
          <text class="dot">·</text>
          <text>{{ serviceItem.duration }}分钟</text>
          <text class="dot">·</text>
          <text class="price">¥{{ formatPrice(serviceItem.price) }}</text>
        </view>
      </view>

      <!-- Staff Selection -->
      <view class="section">
        <view class="section-title">选择技师</view>
        <scroll-view class="chip-scroll" scroll-x show-scrollbar="false">
          <view class="chip-list">
            <view
              class="staff-chip"
              :class="{ active: selectedStaffId === '' }"
              @click="onStaffSelect('')"
            >
              <view class="staff-avatar-wrap any">
                <u-icon name="account" size="40rpx" color="#6366F1" />
              </view>
              <view class="staff-name" :class="{ active: selectedStaffId === '' }">不指定</view>
            </view>
            <view
              v-for="s in staffList"
              :key="s.id"
              class="staff-chip"
              :class="{ active: selectedStaffId === s.id }"
              @click="onStaffSelect(s.id)"
            >
              <u-avatar :src="s.avatar || ''" size="80rpx" shape="square" />
              <view class="staff-name" :class="{ active: selectedStaffId === s.id }">{{ s.name }}</view>
            </view>
          </view>
        </scroll-view>
      </view>

      <!-- Date Selection -->
      <view class="section">
        <view class="section-title">选择日期</view>
        <scroll-view class="chip-scroll" scroll-x show-scrollbar="false">
          <view class="chip-list">
            <view
              v-for="d in dateOptions"
              :key="d.value"
              class="date-chip"
              :class="{ active: selectedDate === d.value }"
              @click="onDateSelect(d.value)"
            >
              <view class="date-weekday" :class="{ active: selectedDate === d.value }">{{ d.weekday }}</view>
              <view class="date-num" :class="{ active: selectedDate === d.value }">{{ d.label }}</view>
            </view>
          </view>
        </scroll-view>
      </view>

      <!-- Time Slot Selection -->
      <view class="section">
        <view class="section-title">选择时间</view>
        <view v-if="!selectedDate" class="section-hint">请先选择日期</view>
        <view v-else-if="timeLoading" class="section-hint">加载可用时间...</view>
        <view v-else-if="timeSlots.length === 0" class="section-hint">该日期暂无可用时间</view>
        <view v-else class="time-grid">
          <view
            v-for="slot in timeSlots"
            :key="slot.value"
            class="time-chip"
            :class="{ active: selectedTime === slot.value }"
            @click="onTimeSelect(slot.value)"
          >
            {{ slot.label }}
          </view>
        </view>
      </view>

      <!-- Remark -->
      <view class="section">
        <view class="section-title">备注（选填）</view>
        <textarea
          v-model="remark"
          class="remark-input"
          placeholder="如有特殊需求请在此备注..."
          maxlength="200"
        />
      </view>

      <!-- Spacer for fixed bottom -->
      <view style="height: 180rpx" />

      <!-- Fixed Bottom Bar -->
      <view class="bottom-bar">
        <view class="total">
          <text class="total-label">合计</text>
          <text class="total-price">¥{{ serviceItem ? formatPrice(serviceItem.price) : '0.00' }}</text>
        </view>
        <view class="submit-btn">
          <u-button
            text="确认预约"
            type="primary"
            shape="circle"
            :loading="submitting"
            :disabled="!canSubmit"
            @click="onSubmit"
          />
        </view>
      </view>
    </template>
  </view>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import { getStoreDetail } from '@/api/store'
import { getItems } from '@/api/service'
import { getStaff, getSchedules } from '@/api/staff'
import { create as createReservation } from '@/api/reservation'
import { useAuthStore } from '@/store/auth'
import { formatDate, formatPrice } from '@/utils/format'
import type { Store, ServiceItem, Staff, Schedule } from '@/types/models'

const WEEKDAY_NAMES = ['日', '一', '二', '三', '四', '五', '六']
const SLOT_INTERVAL = 30 // minutes between time slots

// ===== URL Params =====
const storeId = ref('')
const serviceItemId = ref('')

// ===== Page State =====
const pageLoading = ref(true)
const pageError = ref('')
const submitting = ref(false)

// ===== Data =====
const store = ref<Store | null>(null)
const serviceItem = ref<ServiceItem | null>(null)
const staffList = ref<Staff[]>([])
const selectedStaffId = ref('')
const selectedDate = ref('')
const selectedTime = ref('')
const timeSlots = ref<{ value: string; label: string }[]>([])
const timeLoading = ref(false)
const remark = ref('')

const auth = useAuthStore()

// ===== Computed =====

/** Next 7 days as selectable date options */
const dateOptions = computed(() => {
  const options: { value: string; weekday: string; label: string }[] = []
  const today = new Date()
  for (let i = 0; i < 7; i++) {
    const d = new Date(today)
    d.setDate(d.getDate() + i)
    const value = formatDate(d, 'YYYY-MM-DD')
    const weekday = WEEKDAY_NAMES[d.getDay()]
    const label = `${d.getMonth() + 1}/${d.getDate()}`
    options.push({ value, weekday, label })
  }
  return options
})

/** Whether the submit button should be enabled */
const canSubmit = computed(() => {
  return !!serviceItem.value && !!selectedDate.value && !!selectedTime.value && !submitting.value
})

// ===== Data Loading =====

async function loadStore() {
  try {
    store.value = await getStoreDetail(storeId.value)
  } catch {
    pageError.value = '加载门店信息失败，请稍后重试'
  }
}

async function loadServiceItem() {
  try {
    const items = await getItems({ storeId: storeId.value })
    const found = items.find(i => i.id === serviceItemId.value)
    if (found) {
      serviceItem.value = found
    } else {
      pageError.value = '未找到该服务项目'
    }
  } catch {
    pageError.value = '加载服务信息失败，请稍后重试'
  }
}

async function loadStaff() {
  try {
    staffList.value = await getStaff({ storeId: storeId.value })
  } catch {
    // Error already shown by request interceptor
  }
}

// ===== Time Slot Generation =====

/** Request counter for race condition prevention */
let loadTimeSlotsReqId = 0

/** Generate available time slots for the given schedules and service duration */
function generateTimeSlots(schedules: Schedule[], duration: number): { value: string; label: string }[] {
  const slots: { value: string; label: string }[] = []
  const seen = new Set<string>()

  for (const schedule of schedules) {
    const startMinutes = parseTimeToMinutes(schedule.startTime)
    const endMinutes = parseTimeToMinutes(schedule.endTime)

    // Generate slots at SLOT_INTERVAL-minute intervals
    for (let m = startMinutes; m + duration <= endMinutes; m += SLOT_INTERVAL) {
      const h = Math.floor(m / 60)
      const min = m % 60
      const value = `${String(h).padStart(2, '0')}:${String(min).padStart(2, '0')}`
      if (!seen.has(value)) {
        seen.add(value)
        slots.push({ value, label: value })
      }
    }
  }

  slots.sort((a, b) => a.value.localeCompare(b.value))
  return slots
}

/** Parse "HH:MM" string to total minutes */
function parseTimeToMinutes(time: string): number {
  const [h, m] = time.split(':').map(Number)
  return h * 60 + m
}

/** Generate default time slots from store business hours (fallback) */
function generateDefaultSlots(businessHours: string, duration: number): { value: string; label: string }[] {
  const match = businessHours.match(/(\d{2}:\d{2})\s*[-~]\s*(\d{2}:\d{2})/)
  if (!match) return []

  const startMinutes = parseTimeToMinutes(match[1])
  const endMinutes = parseTimeToMinutes(match[2])
  const slots: { value: string; label: string }[] = []
  const seen = new Set<string>()

  for (let m = startMinutes; m + duration <= endMinutes; m += SLOT_INTERVAL) {
    const h = Math.floor(m / 60)
    const min = m % 60
    const value = `${String(h).padStart(2, '0')}:${String(min).padStart(2, '0')}`
    if (!seen.has(value)) {
      seen.add(value)
      slots.push({ value, label: value })
    }
  }

  return slots
}

async function loadTimeSlots() {
  if (!selectedDate.value || !serviceItem.value) {
    timeSlots.value = []
    return
  }

  const reqId = ++loadTimeSlotsReqId
  timeLoading.value = true
  timeSlots.value = []
  selectedTime.value = ''

  try {
    const duration = serviceItem.value.duration

    if (selectedStaffId.value) {
      // Load schedules for the specific staff member
      const schedules = await getSchedules({
        staffId: selectedStaffId.value,
        date: selectedDate.value
      })
      if (reqId !== loadTimeSlotsReqId) return // race: superseded
      if (schedules.length > 0) {
        timeSlots.value = generateTimeSlots(schedules, duration)
      }
    } else {
      // No staff selected — try to get all schedules for the date
      const schedules = await getSchedules({ date: selectedDate.value })
      if (reqId !== loadTimeSlotsReqId) return // race: superseded
      if (schedules.length > 0) {
        timeSlots.value = generateTimeSlots(schedules, duration)
      } else if (store.value?.businessHours) {
        // Fallback: generate slots from store business hours
        timeSlots.value = generateDefaultSlots(store.value.businessHours, duration)
      }
    }
  } catch {
    // Error already shown by request interceptor
  } finally {
    if (reqId === loadTimeSlotsReqId) {
      timeLoading.value = false
    }
  }
}

// ===== User Interactions =====

function onStaffSelect(id: string) {
  if (selectedStaffId.value === id) return
  selectedStaffId.value = id
  selectedTime.value = ''
  loadTimeSlots()
}

function onDateSelect(date: string) {
  if (selectedDate.value === date) return
  selectedDate.value = date
  selectedTime.value = ''
  loadTimeSlots()
}

function onTimeSelect(time: string) {
  selectedTime.value = time
}

async function onSubmit() {
  if (!canSubmit.value) return

  if (!auth.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    uni.navigateTo({ url: '/pages/login/index' })
    return
  }

  submitting.value = true
  try {
    const payload = {
      storeId: storeId.value,
      customerName: auth.customer?.name || undefined,
      customerPhone: auth.customer?.phone || undefined,
      appointmentDate: selectedDate.value,
      remark: remark.value || undefined,
      items: [{
        serviceItemId: serviceItemId.value,
        staffId: selectedStaffId.value || undefined,
        startTime: selectedTime.value
      }]
    }

    const res = await createReservation(payload)
    uni.showToast({ title: '预约提交成功', icon: 'success' })
    uni.navigateTo({ url: `/pages/booking/success?id=${res.id}` })
  } catch {
    // Error already shown by request interceptor
  } finally {
    submitting.value = false
  }
}

// ===== Lifecycle =====

onLoad((q) => {
  storeId.value = String(q?.storeId || '')
  serviceItemId.value = String(q?.serviceItemId || '')
})

onMounted(async () => {
  if (!storeId.value) {
    pageError.value = '参数错误：缺少门店信息'
    pageLoading.value = false
    return
  }
  if (!serviceItemId.value) {
    pageError.value = '参数错误：缺少服务项目信息'
    pageLoading.value = false
    return
  }

  // Load store info, service item, and staff list in parallel
  await Promise.all([
    loadStore(),
    loadServiceItem(),
    loadStaff()
  ])

  pageLoading.value = false
})
</script>

<style lang="scss" scoped>
.page {
  min-height: 100vh;
  background: var(--bg);
  padding-bottom: 32rpx;
}

// ===== Status States =====
.loading, .empty {
  text-align: center;
  padding: 80rpx 0;
  color: var(--ink-3);
  font-size: 28rpx;
}

// ===== Gradient Header =====
.header {
  padding: 40rpx 32rpx;
  background: linear-gradient(135deg, var(--brand), var(--brand-2));
  color: #fff;

  .store-name {
    font-size: 40rpx;
    font-weight: 600;
  }

  .service-info {
    display: flex;
    align-items: center;
    flex-wrap: wrap;
    margin-top: 16rpx;
    font-size: 28rpx;
    opacity: 0.92;

    .dot {
      margin: 0 12rpx;
      opacity: 0.5;
    }

    .price {
      font-weight: 600;
      font-size: 30rpx;
    }
  }
}

// ===== Card Sections =====
.section {
  margin: 24rpx 32rpx;
  background: var(--card);
  border-radius: var(--radius);
  padding: 32rpx;
  box-shadow: var(--shadow);

  .section-title {
    font-size: 32rpx;
    font-weight: 600;
    color: var(--ink);
    margin-bottom: 20rpx;
  }

  .section-hint {
    font-size: 26rpx;
    color: var(--ink-3);
    text-align: center;
    padding: 20rpx 0;
  }
}

// ===== Chip Scroll =====
.chip-scroll {
  white-space: nowrap;
  overflow: hidden;
}

.chip-list {
  display: inline-flex;
  gap: 16rpx;
}

// ===== Staff Chips =====
.staff-chip {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 12rpx;
  padding: 20rpx 24rpx;
  border-radius: var(--radius-sm);
  background: var(--bg);
  min-width: 100rpx;
  transition: all 0.2s;
  border: 2rpx solid transparent;

  &.active {
    background: var(--brand-soft);
    border-color: var(--brand);
  }

  .staff-avatar-wrap {
    width: 80rpx;
    height: 80rpx;
    border-radius: var(--radius-sm);
    display: flex;
    align-items: center;
    justify-content: center;
    overflow: hidden;

    &.any {
      background: var(--brand-soft);
    }
  }

  .staff-name {
    font-size: 24rpx;
    color: var(--ink-2);
    text-align: center;
    line-height: 1.2;

    &.active {
      color: var(--brand);
      font-weight: 600;
    }
  }
}

// ===== Date Chips =====
.date-chip {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8rpx;
  padding: 16rpx 28rpx;
  border-radius: var(--radius-sm);
  background: var(--bg);
  border: 2rpx solid transparent;
  transition: all 0.2s;

  &.active {
    background: var(--brand-soft);
    border-color: var(--brand);
  }

  .date-weekday {
    font-size: 26rpx;
    color: var(--ink-2);

    &.active {
      color: var(--brand);
      font-weight: 600;
    }
  }

  .date-num {
    font-size: 30rpx;
    color: var(--ink);
    font-weight: 500;

    &.active {
      color: var(--brand);
      font-weight: 700;
    }
  }
}

// ===== Time Slot Grid =====
.time-grid {
  display: flex;
  flex-wrap: wrap;
  gap: 16rpx;
}

.time-chip {
  padding: 16rpx 32rpx;
  border-radius: var(--radius-sm);
  background: var(--bg);
  font-size: 28rpx;
  color: var(--ink);
  border: 2rpx solid transparent;
  transition: all 0.2s;

  &.active {
    background: var(--brand);
    color: #fff;
    border-color: var(--brand);
    font-weight: 600;
  }
}

// ===== Remark Textarea =====
.remark-input {
  width: 100%;
  min-height: 120rpx;
  background: var(--bg);
  border-radius: var(--radius-sm);
  padding: 20rpx;
  font-size: 28rpx;
  color: var(--ink);
  box-sizing: border-box;
  border: 2rpx solid transparent;
  transition: border-color 0.2s;
}

.remark-input:focus {
  border-color: var(--brand);
}

// ===== Fixed Bottom Bar =====
.bottom-bar {
  position: fixed;
  left: 0;
  right: 0;
  bottom: 0;
  background: var(--card);
  padding: 20rpx 32rpx;
  padding-bottom: calc(20rpx + constant(safe-area-inset-bottom));
  padding-bottom: calc(20rpx + env(safe-area-inset-bottom));
  display: flex;
  align-items: center;
  gap: 24rpx;
  box-shadow: 0 -4rpx 16rpx rgba(0, 0, 0, 0.06);
  z-index: 100;

  .total {
    flex-shrink: 0;

    .total-label {
      font-size: 26rpx;
      color: var(--ink-3);
    }

    .total-price {
      margin-left: 8rpx;
      font-size: 36rpx;
      font-weight: 700;
      color: var(--brand);
    }
  }

  .submit-btn {
    flex: 1;
  }
}
</style>
