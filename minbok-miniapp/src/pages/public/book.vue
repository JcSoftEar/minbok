<template>
  <view class="page">
    <view v-if="loading" class="loading">加载中...</view>

    <view v-else-if="loadError" class="empty">
      <text>{{ loadError }}</text>
      <text class="empty-sub">请联系商家确认</text>
    </view>

    <template v-else>
      <!-- 商家信息 -->
      <view class="header">
        <view class="header-store">{{ tenantInfo?.tenantName }}</view>
        <view v-if="tenantInfo?.contactPhone" class="header-phone">
          <u-icon name="phone" size="28rpx" color="#fff" />
          <text style="margin-left: 8rpx">{{ tenantInfo.contactPhone }}</text>
        </view>
      </view>

      <view class="form-wrap">
        <!-- 门店选择 -->
        <view v-if="stores.length > 1" class="section">
          <view class="section-title">选择门店</view>
          <view class="picker-row" @click="showStorePicker = true">
            <text :class="['picker-value', { placeholder: !form.storeId }]">
              {{ selectedStore ? selectedStore.storeName : '请选择门店' }}
            </text>
            <u-icon name="arrow-right" size="28rpx" color="var(--ink-3)" />
          </view>
          <view v-if="selectedStore" class="store-detail">
            <text v-if="selectedStore.address">
              <u-icon name="map" size="24rpx" color="var(--ink-2)" />
              <text style="margin-left: 6rpx">{{ selectedStore.address }}</text>
            </text>
            <text v-if="selectedStore.businessHours" style="margin-top: 4rpx">
              <u-icon name="clock" size="24rpx" color="var(--ink-2)" />
              <text style="margin-left: 6rpx">{{ selectedStore.businessHours }}</text>
            </text>
          </view>
        </view>

        <!-- 预约日期 -->
        <view class="section">
          <view class="section-title">预约日期</view>
          <scroll-view scroll-x class="chip-scroll" :show-scrollbar="false">
            <view class="chip-list">
              <view
                v-for="d in dateList"
                :key="d.date"
                :class="['date-chip', { active: form.appointmentDate === d.date }]"
                @click="selectDate(d.date)"
              >
                <view class="date-chip-week">{{ d.weekday }}</view>
                <view class="date-chip-day">{{ d.day }}</view>
              </view>
            </view>
          </scroll-view>
        </view>

        <!-- 时间段 -->
        <view class="section">
          <view class="section-title">时间段</view>
          <view v-if="!form.appointmentDate" class="section-hint">请先选择日期</view>
          <view v-else-if="timeGrid.length === 0" class="section-hint">
            {{ dateAvailabilityHint?.type === 'closed' ? '当天不可预约' : '暂无可用时间段' }}
          </view>
          <view v-else class="time-grid">
            <view
              v-for="slot in timeGrid"
              :key="slot.time"
              :class="['time-chip', { active: form.startTime === slot.time, disabled: !slot.available }]"
              @click="slot.available && (form.startTime = slot.time)"
            >
              {{ slot.label }}
            </view>
          </view>
        </view>

        <!-- 服务项目 -->
        <view class="section">
          <view class="section-title">选择服务项目</view>
          <view v-if="serviceItems.length === 0" class="section-hint">暂无可预约的服务项目</view>
          <view v-else class="service-list">
            <view
              v-for="item in serviceItems"
              :key="item.id"
              :class="['service-card', { selected: selectedServiceIds.includes(item.id) }]"
              @click="toggleService(item)"
            >
              <view class="service-main">
                <view class="service-name">{{ item.name }}</view>
                <view v-if="item.categoryName" class="service-cat">{{ item.categoryName }}</view>
                <view class="service-meta">
                  <u-icon name="clock" size="24rpx" color="var(--ink-2)" />
                  <text style="margin-left: 6rpx">{{ item.duration }}分钟</text>
                </view>
              </view>
              <view class="service-right">
                <view class="service-price">¥{{ formatPrice(item.price) }}</view>
                <view v-if="item.originalPrice && item.originalPrice > item.price" class="service-original">¥{{ formatPrice(item.originalPrice) }}</view>
                <view :class="['service-check', { checked: selectedServiceIds.includes(item.id) }]">
                  <u-icon v-if="selectedServiceIds.includes(item.id)" name="checkmark" size="28rpx" color="#fff" />
                  <u-icon v-else name="plus" size="28rpx" color="var(--ink-3)" />
                </view>
              </view>
            </view>
          </view>
        </view>

        <!-- 员工选择 -->
        <view v-if="form.items.length > 0" class="section">
          <view class="section-title">选择员工（可不指定）</view>
          <view v-for="(item, idx) in form.items" :key="idx" class="staff-item">
            <view class="staff-item-name">{{ getServiceName(item.serviceItemId) }}</view>
            <scroll-view class="chip-scroll" scroll-x :show-scrollbar="false">
              <view class="chip-list">
                <view
                  :class="['staff-chip', { active: !item.staffId }]"
                  @click="setStaff(idx, '')"
                >
                  <view class="staff-avatar any">
                    <u-icon name="account" size="40rpx" color="var(--brand)" />
                  </view>
                  <view class="staff-name">不指定</view>
                </view>
                <view
                  v-for="st in storeStaff"
                  :key="st.id"
                  :class="['staff-chip', { active: item.staffId === st.id }]"
                  @click="setStaff(idx, st.id)"
                >
                  <u-avatar :src="st.avatar || ''" size="80rpx" shape="square" />
                  <view class="staff-name">{{ st.name }}</view>
                </view>
              </view>
            </scroll-view>
          </view>
        </view>

        <!-- 客户信息 -->
        <view class="section">
          <view class="section-title">{{ isLoggedIn ? '预约人' : '您的信息' }}</view>
          <u-input
            v-model="form.customerName"
            placeholder="请输入姓名"
            border="surround"
            clearable
            :custom-style="{ marginBottom: '20rpx' }"
          />
          <view v-if="isLoggedIn && !editingPhone" class="phone-masked-row">
            <view class="phone-masked-label">
              <u-icon name="phone" size="24rpx" color="var(--ink-2)" />
              <text class="phone-masked-text">{{ maskPhone(auth.customer?.phone || '') }}</text>
            </view>
            <text class="change-phone-link" @click="onStartChangePhone">更换手机号</text>
          </view>
          <view v-else class="phone-input-wrap">
            <u-input
              v-model="form.customerPhone"
              placeholder="请输入手机号"
              type="number"
              maxlength="11"
              border="surround"
              clearable
              :custom-style="{ marginBottom: '20rpx' }"
            />
          </view>
          <view v-if="isLoggedIn && editingPhone" class="code-row">
            <u-input
              v-model="form.code"
              placeholder="请输入验证码"
              type="number"
              maxlength="6"
              border="surround"
              clearable
              :custom-style="{ flex: 1 }"
            />
            <u-button
              :text="codeCountdown > 0 ? codeCountdown + 's' : '获取验证码'"
              :disabled="codeCountdown > 0 || codeSending || form.customerPhone.length !== 11"
              :loading="codeSending"
              size="medium"
              type="primary"
              :custom-style="{ width: '220rpx', flexShrink: 0, marginLeft: '16rpx' }"
              @click="sendChangePhoneCode"
            />
          </view>
          <view v-if="!isLoggedIn" class="code-row">
            <u-input
              v-model="form.code"
              placeholder="请输入验证码"
              type="number"
              maxlength="6"
              border="surround"
              clearable
              :custom-style="{ flex: 1 }"
            />
            <u-button
              :text="codeCountdown > 0 ? codeCountdown + 's' : '获取验证码'"
              :disabled="codeCountdown > 0 || codeSending"
              :loading="codeSending"
              size="medium"
              type="primary"
              :custom-style="{ width: '220rpx', flexShrink: 0, marginLeft: '16rpx' }"
              @click="sendCode"
            />
          </view>
          <view v-if="!isLoggedIn" class="agree-row">
            <label class="agree-label" @click="form.agreeToTerms = !form.agreeToTerms">
              <text :class="['agree-checkbox', { checked: form.agreeToTerms }]">
                <u-icon v-if="form.agreeToTerms" name="checkmark" size="24rpx" color="#fff" />
              </text>
              <text class="agree-text">我已阅读并同意</text>
            </label>
            <text class="agree-link" @click="showAgreement">《注册协议》</text>
          </view>
        </view>

        <!-- 备注 -->
        <view class="section">
          <view class="section-title">备注（选填）</view>
          <textarea
            v-model="form.remark"
            class="remark-input"
            placeholder="如有特殊要求请填写"
            maxlength="200"
          />
        </view>

        <!-- 价格汇总 -->
        <view v-if="selectedServices.length > 0" class="summary-box">
          <text class="summary-text">共 {{ selectedServices.length }} 项 · {{ totalDuration }}分钟</text>
          <text class="summary-price">¥{{ formatPrice(totalPrice) }}</text>
        </view>

        <!-- 底部占位 -->
        <view style="height: 200rpx" />

        <!-- 底部栏 -->
        <view class="bottom-bar">
          <view class="total">
            <text class="total-label">合计</text>
            <text class="total-price">¥{{ formatPrice(totalPrice) }}</text>
          </view>
          <view class="submit-btn">
            <u-button text="提交预约" type="primary" shape="circle" :loading="submitting" @click="handleSubmit" />
          </view>
        </view>
      </view>

      <!-- 门店选择弹窗 -->
      <u-popup :show="showStorePicker" mode="bottom" round="20rpx" @close="showStorePicker = false">
        <view class="picker-popup">
          <view class="picker-popup-title">选择门店</view>
          <scroll-view scroll-y style="max-height: 600rpx">
            <view
              v-for="s in stores"
              :key="s.id"
              :class="['picker-popup-item', { active: form.storeId === s.id }]"
              @click="onStoreSelect(s.id)"
            >
              <view class="picker-popup-info">
                <view class="picker-popup-name">{{ s.storeName }}</view>
                <view v-if="s.address" class="picker-popup-sub">{{ s.address }}</view>
              </view>
              <u-icon v-if="form.storeId === s.id" name="checkmark" size="32rpx" color="var(--brand)" />
            </view>
          </scroll-view>
        </view>
      </u-popup>

      <TabBar :current="1" />
    </template>
  </view>
</template>

<script setup lang="ts">
import { ref, reactive, computed } from 'vue'
import { onLoad, onUnload } from '@dcloudio/uni-app'
import { getBookingInfo, createPublicReservation, createAuthReservation, sendBookingCode } from '@/api/public-booking'
import type { PublicReservationResponse } from '@/api/public-booking'
import { setToken, setTenantId, getTenantId } from '@/utils/request'
import type { PublicTenantInfo, PublicStore, PublicStaff, PublicBookingRule, PublicReservationItemPayload } from '@/api/public-booking'
import type { ServiceItem } from '@/types/models'
import { formatPrice } from '@/utils/format'
import TabBar from '@/components/TabBar.vue'
import { useThemeStore } from '@/store/theme'
import { useAuthStore } from '@/store/auth'

const tenantId = ref('')
const loading = ref(true)
const loadError = ref('')
const submitting = ref(false)
const showStorePicker = ref(false)
const codeSending = ref(false)
const codeCountdown = ref(0)
let countdownTimer: ReturnType<typeof setInterval> | null = null

const auth = useAuthStore()
const isLoggedIn = computed(() => auth.isLoggedIn)
const editingPhone = ref(false)

function maskPhone(phone: string): string {
  if (!phone || phone.length < 7) return phone || ''
  return phone.slice(0, 3) + '****' + phone.slice(-4)
}

function onStartChangePhone() {
  editingPhone.value = true
  form.customerPhone = auth.customer?.phone || ''
}

const tenantInfo = ref<PublicTenantInfo | null>(null)
const stores = ref<PublicStore[]>([])
const serviceItems = ref<ServiceItem[]>([])
const staffList = ref<PublicStaff[]>([])
const bookingRules = ref<PublicBookingRule[]>([])

const form = reactive({
  storeId: '',
  customerName: '',
  customerPhone: '',
  appointmentDate: '',
  startTime: '',
  remark: '',
  code: '',
  agreeToTerms: false,
  items: [] as PublicReservationItemPayload[]
})

const selectedStore = computed(() => stores.value.find(s => s.id === form.storeId))
const selectedServiceIds = computed(() => form.items.map(i => i.serviceItemId))
const selectedServices = computed(() => serviceItems.value.filter(s => selectedServiceIds.value.includes(s.id)))
const totalPrice = computed(() => selectedServices.value.reduce((sum, s) => sum + Number(s.price), 0))
const totalDuration = computed(() => selectedServices.value.reduce((sum, s) => sum + s.duration, 0))

// 当前门店下的员工
const storeStaff = computed(() => staffList.value.filter(s => s.storeId === form.storeId))

// 近 8 天可选日期（今天 + 后 7 天），格式 YYYY-MM-DD
const WEEKDAY_LABELS = ['周日', '周一', '周二', '周三', '周四', '周五', '周六']
const dateList = computed(() => {
  const result: { date: string; weekday: string; day: number; isToday: boolean }[] = []
  const now = new Date()
  for (let i = 0; i < 8; i++) {
    const d = new Date(now)
    d.setDate(now.getDate() + i)
    const yyyy = d.getFullYear()
    const mm = String(d.getMonth() + 1).padStart(2, '0')
    const dd = String(d.getDate()).padStart(2, '0')
    const dateStr = `${yyyy}-${mm}-${dd}`
    result.push({
      date: dateStr,
      weekday: i === 0 ? '今天' : WEEKDAY_LABELS[d.getDay()],
      day: d.getDate(),
      isToday: i === 0
    })
  }
  return result
})

interface TimeGridItem {
  time: string      // 区间开始时间（作为 startTime）
  end: string       // 区间结束时间
  label: string     // 显示文本，如 "09:00 - 12:00"
  available: boolean
}

// 当前日期对应的可预约区间（分钟数）
const dayAvailableRanges = computed<{ start: number; end: number }[]>(() => {
  if (!form.appointmentDate || !selectedStore.value) return []

  const dateObj = new Date(form.appointmentDate)
  const jsDay = dateObj.getDay()
  const weekday = jsDay === 0 ? 7 : jsDay

  const rules = bookingRules.value || []
  const rule = rules.find(
    r => r && r.storeId === form.storeId && r.weekday === weekday
  )

  if (rule && !rule.isAvailable) return []

  // 过滤掉非数组或长度不足的元素，防御后端数据异常
  const ruleSlots = (rule?.timeSlots || []).filter(
    s => Array.isArray(s) && s.length === 2 && s[0] && s[1]
  )
  if (ruleSlots.length > 0) {
    return ruleSlots.map(s => ({
      start: parseTimeToMinutes(s[0]),
      end: parseTimeToMinutes(s[1])
    }))
  }

  if (selectedStore.value.businessHours) {
    const match = selectedStore.value.businessHours.match(/(\d{1,2}:\d{2})\s*[-~]\s*(\d{1,2}:\d{2})/)
    if (match) {
      return [{ start: parseTimeToMinutes(match[1]), end: parseTimeToMinutes(match[2]) }]
    }
  }
  return []
})

// 可选时间段：直接展示规则/营业时间中配置的区间块（如 09:00-12:00）
// 每个区间作为一个整体可选时段，选中后 startTime 取区间开始时间
const timeGrid = computed<TimeGridItem[]>(() => {
  const ranges = dayAvailableRanges.value
  if (ranges.length === 0) return []

  const result: TimeGridItem[] = []
  for (const r of ranges) {
    result.push({
      time: minutesToTime(r.start),
      end: minutesToTime(r.end),
      label: `${minutesToTime(r.start)} - ${minutesToTime(r.end)}`,
      // 区间长度不足所选项目总时长时标灰不可选
      available: (r.end - r.start) >= totalDuration.value
    })
  }
  return result
})

function parseTimeToMinutes(time: string): number {
  const [h, m] = time.split(':').map(Number)
  return h * 60 + m
}

// 当前所选日期对应的可预约信息（用于空状态文案区分）
const dateAvailabilityHint = computed<{ type: string; text: string } | null>(() => {
  if (!form.appointmentDate || !selectedStore.value) return null

  const dateObj = new Date(form.appointmentDate)
  const jsDay = dateObj.getDay()
  const weekday = jsDay === 0 ? 7 : jsDay

  const rules = bookingRules.value || []
  const rule = rules.find(
    r => r && r.storeId === form.storeId && r.weekday === weekday
  )

  if (rule && !rule.isAvailable) {
    return { type: 'closed', text: '当天不可预约' }
  }

  return null
})

function minutesToTime(minutes: number): string {
  const h = Math.floor(minutes / 60)
  const m = minutes % 60
  return `${String(h).padStart(2, '0')}:${String(m).padStart(2, '0')}`
}

function toggleService(service: ServiceItem) {
  const idx = form.items.findIndex(i => i.serviceItemId === service.id)
  if (idx >= 0) {
    form.items.splice(idx, 1)
  } else {
    form.items.push({
      serviceItemId: service.id,
      staffId: undefined,
      startTime: ''
    })
  }
}

function setStaff(idx: number, staffId: string) {
  form.items[idx].staffId = staffId || undefined
}

function getServiceName(id: string) {
  return serviceItems.value.find(s => s.id === id)?.name || ''
}

function selectDate(date: string) {
  if (form.appointmentDate === date) return
  form.appointmentDate = date
  // 切换日期后清空已选时间段，避免上一个日期的时段残留
  form.startTime = ''
}

function onStoreSelect(id: string) {
  if (form.storeId !== id) {
    // 切换门店时清空员工选择（员工按门店过滤）和时间段
    form.items.forEach(i => { i.staffId = undefined })
    form.startTime = ''
  }
  form.storeId = id
  showStorePicker.value = false
}

function handleSubmit() {
  if (!form.storeId && stores.value.length > 0) {
    uni.showToast({ title: '请选择门店', icon: 'none' })
    return
  }
  if (!form.appointmentDate) {
    uni.showToast({ title: '请选择预约日期', icon: 'none' })
    return
  }
  if (!form.startTime) {
    uni.showToast({ title: '请选择时间段', icon: 'none' })
    return
  }
  if (form.items.length === 0) {
    uni.showToast({ title: '请至少选择一个服务项目', icon: 'none' })
    return
  }
  if (!form.customerName.trim()) {
    uni.showToast({ title: '请填写姓名', icon: 'none' })
    return
  }
  if (!/^1\d{10}$/.test(form.customerPhone.trim())) {
    uni.showToast({ title: '请填写正确的手机号', icon: 'none' })
    return
  }
  if (!isLoggedIn) {
    if (!form.code.trim()) {
      uni.showToast({ title: '请填写验证码', icon: 'none' })
      return
    }
    if (!form.agreeToTerms) {
      uni.showToast({ title: '请先阅读并同意注册协议', icon: 'none' })
      return
    }
  }

  submitting.value = true

  const items = form.items.map(i => ({
    serviceItemId: i.serviceItemId,
    staffId: i.staffId,
    startTime: form.startTime
  }))

  const promise = isLoggedIn
    ? createAuthReservation(tenantId.value, {
        storeId: form.storeId || stores.value[0]?.id || '',
        customerName: form.customerName.trim() || undefined,
        customerPhone: editingPhone.value ? form.customerPhone.trim() : undefined,
        code: form.code.trim() || undefined,
        appointmentDate: form.appointmentDate,
        remark: form.remark || undefined,
        items
      })
    : createPublicReservation(tenantId.value, {
        storeId: form.storeId || stores.value[0]?.id || '',
        customerName: form.customerName.trim(),
        customerPhone: form.customerPhone.trim(),
        appointmentDate: form.appointmentDate,
        remark: form.remark || undefined,
        code: form.code.trim(),
        agreeToTerms: form.agreeToTerms,
        items
      })

  promise
    .then((data: PublicReservationResponse) => {
      // 自动登录：保存 token 和租户信息
      setToken(data.token)
      setTenantId(tenantId.value)

      // 更新 store 中的 customer 信息
      if (data.customer) {
        auth.setTenant(String(data.customer.tenantId))
      }

      uni.showModal({
        title: '预约提交成功',
        content: '预约已提交，请等待商家确认',
        showCancel: false,
        confirmText: '查看我的预约',
        success: (res) => {
          if (res.confirm) {
            uni.switchTab({ url: '/pages/profile/index' })
          }
        }
      })
    })
    .catch(() => {
      // 错误已由 request 拦截器提示
    })
    .finally(() => {
      submitting.value = false
    })
}

function sendCode() {
  if (!/^1\d{10}$/.test(form.customerPhone.trim())) {
    uni.showToast({ title: '请先填写正确的手机号', icon: 'none' })
    return
  }
  codeSending.value = true
  sendBookingCode(tenantId.value, form.customerPhone.trim())
    .then(() => {
      uni.showToast({ title: '验证码已发送', icon: 'success' })
      codeCountdown.value = 60
      countdownTimer = setInterval(() => {
        codeCountdown.value--
        if (codeCountdown.value <= 0) {
          if (countdownTimer) clearInterval(countdownTimer)
          countdownTimer = null
        }
      }, 1000)
    })
    .catch(() => {})
    .finally(() => {
      codeSending.value = false
    })
}

function sendChangePhoneCode() {
  if (!/^1\d{10}$/.test(form.customerPhone.trim())) {
    uni.showToast({ title: '请先填写正确的手机号', icon: 'none' })
    return
  }
  codeSending.value = true
  sendBookingCode(tenantId.value, form.customerPhone.trim())
    .then(() => {
      uni.showToast({ title: '验证码已发送', icon: 'success' })
      codeCountdown.value = 60
      countdownTimer = setInterval(() => {
        codeCountdown.value--
        if (codeCountdown.value <= 0) {
          if (countdownTimer) clearInterval(countdownTimer)
          countdownTimer = null
        }
      }, 1000)
    })
    .catch(() => {})
    .finally(() => {
      codeSending.value = false
    })
}

function showAgreement() {
  uni.showModal({
    title: '注册协议',
    content: '预约即表示您同意将您的个人信息（姓名、手机号）提供给商家用于预约服务。商家承诺保护您的隐私安全，不会将您的信息用于预约以外的用途。',
    showCancel: false,
    confirmText: '我知道了'
  })
}

onUnload(() => {
  if (countdownTimer) clearInterval(countdownTimer)
})

onLoad((q) => {
  tenantId.value = String(q?.tenantId || getTenantId() || '')
  if (!tenantId.value) {
    loadError.value = '缺少商家信息'
    loading.value = false
    return
  }

  // 进入预约页立即保存 tenantId，确保后续 API 调用能正确携带租户标识
  setTenantId(tenantId.value)

  // 已登录用户确保 customer 已加载并自动填充信息
  if (auth.isLoggedIn) {
    if (!auth.customer) {
      auth.fetchProfile().then(() => {
        if (auth.customer) {
          form.customerName = auth.customer.name || ''
          form.customerPhone = auth.customer.phone || ''
        }
      }).catch(() => {})
    } else {
      form.customerName = auth.customer.name || ''
      form.customerPhone = auth.customer.phone || ''
    }
  }

  getBookingInfo(tenantId.value)
    .then((data) => {
      tenantInfo.value = data.tenant
      stores.value = data.stores || []
      serviceItems.value = data.serviceItems || []
      staffList.value = data.staffList || []
      bookingRules.value = data.bookingRules || []
      if (stores.value.length === 1) {
        form.storeId = stores.value[0].id
      }
      // 应用服务端主题
      if (data.tenant?.theme) {
        const theme = useThemeStore()
        theme.apply(data.tenant.theme as 'emerald' | 'blue' | 'coral' | 'violet')
      }
    })
    .catch((err) => {
      loadError.value = err.message || '加载失败'
    })
    .finally(() => {
      loading.value = false
    })
})
</script>

<style lang="scss" scoped>
.page {
  min-height: 100vh;
  background: var(--bg);
}

// ===== Status States =====
.loading, .empty {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  min-height: 100vh;
  gap: 16rpx;
  font-size: 28rpx;
  color: var(--ink-3);
}
.empty-sub {
  font-size: 24rpx;
  color: var(--ink-3);
}

// ===== Gradient Header =====
.header {
  padding: 40rpx 32rpx;
  background: linear-gradient(135deg, var(--brand), var(--brand-2));
  color: #fff;

  .header-store {
    font-size: 40rpx;
    font-weight: 600;
  }

  .header-phone {
    display: flex;
    align-items: center;
    margin-top: 12rpx;
    font-size: 26rpx;
    opacity: 0.9;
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
    padding: 24rpx;
    background: var(--bg);
    border-radius: var(--radius-sm);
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

  .date-chip-week {
    font-size: 22rpx;
    color: var(--ink-2);

    &.active {
      color: var(--brand);
      font-weight: 600;
    }
  }

  .date-chip-day {
    font-size: 32rpx;
    font-weight: 600;
    color: var(--ink);

    &.active {
      color: var(--brand);
      font-weight: 700;
    }
  }
}

// ===== Picker Row =====
.picker-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  background: var(--bg);
  border-radius: var(--radius-sm);
  padding: 28rpx 32rpx;
  border: 2rpx solid transparent;
  transition: border-color 0.2s;

  .picker-value {
    font-size: 30rpx;
    color: var(--ink);

    &.placeholder {
      color: var(--ink-3);
    }
  }
}

// ===== Store Detail =====
.store-detail {
  margin-top: 16rpx;
  display: flex;
  flex-direction: column;
  gap: 8rpx;
  font-size: 24rpx;
  color: var(--ink-2);
}

// ===== Time Slot Grid =====
.time-grid {
  display: flex;
  flex-wrap: wrap;
  gap: 12rpx;
}

.time-chip {
  width: calc((100% - 24rpx) / 3);
  box-sizing: border-box;
  padding: 18rpx 0;
  text-align: center;
  background: var(--bg);
  border: 2rpx solid transparent;
  border-radius: var(--radius-sm);
  font-size: 26rpx;
  color: var(--ink);
  transition: all 0.2s;

  &.active {
    background: var(--brand);
    border-color: var(--brand);
    color: #fff;
    font-weight: 600;
  }

  &.disabled {
    background: var(--bg);
    color: var(--ink-3);
    text-decoration: line-through;
    border-color: var(--line);
  }
}

// ===== Service List =====
.service-list {
  display: flex;
  flex-direction: column;
  gap: 20rpx;
}

.service-card {
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: var(--bg);
  border: 2rpx solid transparent;
  border-radius: var(--radius);
  padding: 28rpx;
  transition: all 0.2s;

  &.selected {
    border-color: var(--brand);
    background: var(--brand-soft);
  }

  .service-main { flex: 1; }

  .service-name {
    font-size: 30rpx;
    font-weight: 600;
    color: var(--ink);
    margin-bottom: 4rpx;
  }

  .service-cat {
    font-size: 24rpx;
    color: var(--ink-3);
    margin-bottom: 8rpx;
  }

  .service-meta {
    font-size: 24rpx;
    color: var(--ink-2);
  }

  .service-right {
    display: flex;
    flex-direction: column;
    align-items: flex-end;
    gap: 8rpx;
  }

  .service-price {
    font-size: 36rpx;
    font-weight: 700;
    color: var(--brand);
  }

  .service-original {
    font-size: 24rpx;
    color: var(--ink-3);
    text-decoration: line-through;
  }

  .service-check {
    width: 56rpx;
    height: 56rpx;
    border-radius: 50%;
    display: flex;
    align-items: center;
    justify-content: center;
    border: 2rpx solid var(--ink-3);
    transition: all 0.2s;

    &.checked {
      background: var(--brand);
      border-color: var(--brand);
    }
  }
}

// ===== Staff Selection =====
.staff-item {
  margin-bottom: 32rpx;

  &:last-child {
    margin-bottom: 0;
  }

  .staff-item-name {
    font-size: 28rpx;
    font-weight: 500;
    color: var(--ink);
    margin-bottom: 16rpx;
  }
}

.staff-chip {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8rpx;
  padding: 16rpx 12rpx;
  border-radius: var(--radius-sm);
  border: 2rpx solid transparent;
  transition: all 0.2s;

  &.active {
    border-color: var(--brand);
    background: var(--brand-soft);
  }

  .staff-avatar {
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
    font-size: 22rpx;
    color: var(--ink-2);
    text-align: center;
    line-height: 1.2;
  }
}

// ===== Phone Masked Row =====
.phone-masked-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  background: var(--bg);
  border-radius: var(--radius-sm);
  padding: 28rpx 24rpx;
  margin-bottom: 20rpx;
}

.phone-input-wrap {
  // wrapper for v-else phone input, inherits spacing from parent
}

.phone-masked-label {
  display: flex;
  align-items: center;
  gap: 12rpx;
}

.phone-masked-text {
  font-size: 28rpx;
  color: var(--ink);
  font-weight: 500;
  letter-spacing: 2rpx;
}

.change-phone-link {
  font-size: 24rpx;
  color: var(--brand);
  font-weight: 500;
  flex-shrink: 0;
}

// ===== Verification Code Row =====
.code-row {
  display: flex;
  align-items: center;
  gap: 0;
}

// ===== Agreement Checkbox =====
.agree-row {
  display: flex;
  align-items: center;
  padding: 16rpx 0 0;
  font-size: 26rpx;
}

.agree-label {
  display: flex;
  align-items: center;
  gap: 12rpx;
}

.agree-checkbox {
  width: 36rpx;
  height: 36rpx;
  border-radius: 6rpx;
  border: 2rpx solid var(--ink-3);
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;

  &.checked {
    background: var(--brand);
    border-color: var(--brand);
  }
}

.agree-text {
  color: var(--ink-2);
}

.agree-link {
  color: var(--brand);
  text-decoration: underline;
}

// ===== Form Inputs =====
:deep(.u-input) {
  margin-bottom: 20rpx;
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

// ===== Price Summary =====
.summary-box {
  background: var(--card);
  border-radius: var(--radius-sm);
  padding: 28rpx 32rpx;
  margin: 24rpx 32rpx;
  display: flex;
  justify-content: space-between;
  align-items: center;

  .summary-text {
    font-size: 28rpx;
    color: var(--ink-2);
  }

  .summary-price {
    font-size: 40rpx;
    font-weight: 700;
    color: var(--brand);
  }
}

// ===== Fixed Bottom Bar =====
.bottom-bar {
  position: fixed;
  left: 0;
  right: 0;
  bottom: 100rpx;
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
      font-size: 40rpx;
      font-weight: 700;
      color: var(--brand);
    }
  }

  .submit-btn {
    flex: 1;
  }
}

// ===== Store Picker Popup =====
.picker-popup {
  padding: 32rpx;

  .picker-popup-title {
    font-size: 32rpx;
    font-weight: 600;
    color: var(--ink);
    text-align: center;
    margin-bottom: 24rpx;
  }

  .picker-popup-item {
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 28rpx 24rpx;
    border-radius: var(--radius-sm);
    margin-bottom: 12rpx;
    background: var(--bg);

    &.active {
      background: var(--brand-soft);
    }

    .picker-popup-info { flex: 1; }

    .picker-popup-name {
      font-size: 30rpx;
      font-weight: 500;
      color: var(--ink);
      margin-bottom: 4rpx;
    }

    .picker-popup-sub {
      font-size: 24rpx;
      color: var(--ink-3);
    }
  }
}
</style>
