<template>
  <view class="orders">
    <!-- 标题栏 -->
    <view class="navbar">
      <text class="nav-title">我的订单</text>
    </view>

    <!-- 状态 pill 切换 -->
    <view class="otabs">
      <view
        v-for="t in tabs"
        :key="t.value"
        :class="['otab', { on: currentTab === t.value }]"
        @click="onTab(t.value)"
      >
        {{ t.label }}
      </view>
    </view>

    <scroll-view scroll-y class="screen">
      <view class="screen-inner">
        <view v-if="loading" class="loading-state">加载中...</view>
        <view v-else-if="filtered.length === 0" class="empty-state">暂无预约</view>
        <view v-else class="list">
          <view v-for="r in filtered" :key="r.id" class="order-card" @click="goDetail(r.id)">
            <!-- 顶部：门店 + 状态 -->
            <view class="order-top">
              <view class="shop">
                <Icon name="pin" :size="14" color="var(--brand)" />
                <text class="shop-name">{{ r.storeName || '门店' }}</text>
              </view>
              <text :class="['status-pill', statusPillClass(r.status)]">{{ statusText(r.status) }}</text>
            </view>

            <!-- 主体：服务图标 + 信息 -->
            <view class="order-body">
              <view class="svc-thumb">
                <Icon :name="svcIcon(r.items?.[0]?.serviceItemName)" :size="26" color="var(--brand)" />
              </view>
              <view class="info">
                <text class="svc-name">{{ r.items?.[0]?.serviceItemName || '服务' }}{{ r.items?.length > 1 ? ` 等${r.items.length}项` : '' }}</text>
                <view class="info-line">
                  <Icon name="user" :size="12" color="var(--ink-3)" />
                  <text class="info-text">{{ r.items?.[0]?.staffName || '未指定' }}</text>
                  <Icon name="calendar" :size="12" color="var(--ink-3)" />
                  <text class="info-text">{{ formatDate(r.appointmentDate, 'MM月DD日') }} {{ r.items?.[0]?.startTime || '' }}</text>
                </view>
              </view>
            </view>

            <!-- 底部：价格 + 操作 -->
            <view class="order-foot">
              <text class="amt">实付 <text class="amt-val">¥{{ formatPrice(r.totalPrice) }}</text></text>
              <view class="acts">
                <text v-if="r.status <= 2" class="o-btn" @click.stop="onCancel(r.id)">取消预约</text>
                <text v-if="r.status <= 2" class="o-btn" @click.stop="onReschedule(r)">修改时间</text>
                <text v-if="r.status <= 2" class="o-btn ghost" @click.stop="onContact(r)">联系门店</text>
                <text v-if="r.status === 3" class="o-btn primary" @click.stop="onRebook(r)">再次预约</text>
                <text v-if="r.status === 3" class="o-btn">评价</text>
                <text v-if="r.status === 4" class="o-btn primary" @click.stop="onRebook(r)">重新预约</text>
              </view>
            </view>
          </view>
        </view>
        <view style="height: 140rpx" />
      </view>
    </scroll-view>

    <!-- 修改时间弹窗 -->
    <view v-if="showReschedule" class="overlay" @click="showReschedule = false">
      <view class="popup" @click.stop>
        <text class="popup-title">修改预约时间</text>
        <view class="popup-row">
          <text class="popup-label">日期</text>
          <picker mode="date" :value="newDate" @change="onDateChange">
            <text class="popup-val">{{ newDate || '请选择' }}</text>
          </picker>
        </view>
        <view class="popup-row">
          <text class="popup-label">时间</text>
          <picker mode="time" :value="newTime" @change="onTimeChange">
            <text class="popup-val">{{ newTime || '请选择' }}</text>
          </picker>
        </view>
        <view class="popup-acts">
          <text class="popup-btn" @click="showReschedule = false">取消</text>
          <text class="popup-btn primary" @click="onRescheduleConfirm">确定</text>
        </view>
      </view>
    </view>

    <TabBar :current="2" />
  </view>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { getMine, cancel as cancelApi, reschedule as rescheduleApi } from '@/api/reservation'
import { useAuthStore } from '@/store/auth'
import { formatDate, formatPrice, statusText, ReservationStatus } from '@/utils/format'
import Icon from '@/components/Icon.vue'
import TabBar from '@/components/TabBar.vue'
import type { Reservation } from '@/types/models'

const auth = useAuthStore()

const tabs = [
  { value: -1, label: '全部' },
  { value: 0, label: '待服务' },
  { value: 3, label: '已完成' },
  { value: 4, label: '已取消' }
]

const currentTab = ref(-1)
const list = ref<Reservation[]>([])
const loading = ref(true)

// 修改时间弹窗
const showReschedule = ref(false)
const rescheduleId = ref('')
const newDate = ref('')
const newTime = ref('')

const filtered = computed(() => {
  if (currentTab.value === -1) return list.value
  if (currentTab.value === 0) return list.value.filter(r => r.status <= 2)
  return list.value.filter(r => r.status === currentTab.value)
})

function onTab(v: number) {
  currentTab.value = v
}

function statusPillClass(status: number): string {
  if (status <= 2) return 'st-wait'
  if (status === 3) return 'st-done'
  return 'st-cancel'
}

function svcIcon(name?: string): string {
  if (!name) return 'cut'
  if (name.includes('spa') || name.includes('护理') || name.includes('补水')) return 'spa'
  if (name.includes('烫') || name.includes('染') || name.includes('花')) return 'flower'
  return 'cut'
}

async function load() {
  if (!auth.isLoggedIn) {
    loading.value = false
    list.value = []
    return
  }
  loading.value = true
  try {
    list.value = await getMine()
  } catch {
    // ignore
  } finally {
    loading.value = false
  }
}

function goDetail(id: string) {
  uni.navigateTo({ url: `/pages/order/detail?id=${id}` })
}

async function onCancel(id: string) {
  try {
    await cancelApi(id, '用户取消')
    uni.showToast({ title: '已取消', icon: 'success' })
    load()
  } catch {
    uni.showToast({ title: '取消失败', icon: 'none' })
  }
}

function onReschedule(r: Reservation) {
  rescheduleId.value = r.id
  newDate.value = formatDate(r.appointmentDate, 'YYYY-MM-DD')
  newTime.value = r.items?.[0]?.startTime || ''
  showReschedule.value = true
}

function onDateChange(e: any) {
  newDate.value = e.detail.value
}

function onTimeChange(e: any) {
  newTime.value = e.detail.value
}

async function onRescheduleConfirm() {
  if (!newDate.value) {
    uni.showToast({ title: '请选择日期', icon: 'none' })
    return
  }
  try {
    await rescheduleApi(rescheduleId.value, {
      appointmentDate: newDate.value,
      startTime: newTime.value || undefined
    })
    uni.showToast({ title: '修改成功', icon: 'success' })
    showReschedule.value = false
    load()
  } catch {
    uni.showToast({ title: '修改失败', icon: 'none' })
  }
}

function onContact(r: Reservation) {
  uni.showToast({ title: '联系门店功能开发中', icon: 'none' })
}

function onRebook(r: Reservation) {
  const storeId = r.storeId
  const itemId = r.items?.[0]?.serviceItemId || ''
  uni.navigateTo({ url: `/pages/booking/create?storeId=${storeId}&serviceItemId=${itemId}` })
}

onMounted(load)
onShow(load)
</script>

<style lang="scss" scoped>
.orders {
  display: flex;
  flex-direction: column;
  height: 100vh;
  background: var(--bg);
}

.navbar {
  flex-shrink: 0;
  padding: 12rpx 32rpx 20rpx;
}

.nav-title {
  font-size: 34rpx;
  font-weight: 700;
  color: var(--ink);
}

/* pill tabs */
.otabs {
  flex-shrink: 0;
  display: flex;
  gap: 12rpx;
  padding: 0 32rpx 20rpx;
}

.otab {
  flex: 1;
  text-align: center;
  font-size: 26rpx;
  color: var(--ink-2);
  padding: 14rpx 0;
  border-radius: var(--chip);
  font-weight: 500;
}

.otab.on {
  background: var(--brand);
  color: #fff;
  font-weight: 600;
}

/* 滚动区 */
.screen {
  flex: 1;
}

.screen-inner {
  padding: 0 32rpx;
  overflow-x: hidden;
}

.list {
  padding-bottom: 20rpx;
}

/* 订单卡片 */
// ===== Loading & Empty States =====
.loading-state, .empty-state {
  text-align: center;
  padding: 120rpx 0;
  font-size: 28rpx;
  color: var(--ink-3);
}

.order-card {
  background: var(--card);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
  padding: 26rpx;
  margin-bottom: 24rpx;
  box-sizing: border-box;
}

.order-top {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.shop {
  display: flex;
  align-items: center;
  gap: 8rpx;
}

.shop-name {
  font-size: 26rpx;
  font-weight: 700;
  color: var(--ink);
}

.status-pill {
  font-size: 22rpx;
  font-weight: 600;
  padding: 6rpx 20rpx;
  border-radius: 40rpx;
}

.st-wait { color: var(--warn, #FF9F43); background: rgba(255, 159, 67, 0.13); }
.st-done { color: var(--ok, #31C48D); background: rgba(49, 196, 141, 0.13); }
.st-cancel { color: var(--ink-3); background: var(--bg); }

/* 卡片主体 */
.order-body {
  display: flex;
  gap: 22rpx;
  margin-top: 22rpx;
}

.svc-thumb {
  width: 112rpx;
  height: 112rpx;
  border-radius: var(--radius-sm);
  background: var(--brand-soft);
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.info {
  flex: 1;
  min-width: 0;
}

.svc-name {
  font-size: 29rpx;
  font-weight: 700;
  color: var(--ink);
  display: block;
}

.info-line {
  margin-top: 8rpx;
  display: flex;
  align-items: center;
  gap: 14rpx;
  flex-wrap: wrap;
}

.info-text {
  font-size: 24rpx;
  color: var(--ink-3);
}

/* 卡片底部 */
.order-foot {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-top: 22rpx;
  padding-top: 22rpx;
  border-top: 2rpx dashed var(--line);
}

.amt {
  font-size: 28rpx;
  color: var(--ink);
}

.amt-val {
  font-size: 34rpx;
  font-weight: 700;
  color: var(--ink);
}

.acts {
  display: flex;
  flex-wrap: wrap;
  gap: 16rpx;
  justify-content: flex-end;
}

.o-btn {
  font-size: 24rpx;
  font-weight: 600;
  padding: 12rpx 30rpx;
  border-radius: 36rpx;
  border: 2rpx solid var(--line);
  color: var(--ink-2);
  background: var(--card);
}

.o-btn.primary {
  background: var(--brand);
  color: #fff;
  border-color: var(--brand);
}

.o-btn.ghost {
  color: var(--brand);
  border-color: var(--brand);
}

/* 弹窗 */
.overlay {
  position: fixed;
  inset: 0;
  background: rgba(0,0,0,0.45);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 100;
}

.popup {
  width: 580rpx;
  background: var(--card);
  border-radius: var(--radius);
  padding: 40rpx;
}

.popup-title {
  font-size: 32rpx;
  font-weight: 700;
  color: var(--ink);
  display: block;
  margin-bottom: 32rpx;
  text-align: center;
}

.popup-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 24rpx 0;
  border-bottom: 2rpx solid var(--line);
}

.popup-label {
  font-size: 28rpx;
  color: var(--ink);
}

.popup-val {
  font-size: 28rpx;
  color: var(--brand);
  font-weight: 600;
}

.popup-acts {
  display: flex;
  gap: 20rpx;
  margin-top: 40rpx;
}

.popup-btn {
  flex: 1;
  text-align: center;
  font-size: 28rpx;
  font-weight: 600;
  padding: 22rpx 0;
  border-radius: 36rpx;
  border: 2rpx solid var(--line);
  color: var(--ink-2);
}

.popup-btn.primary {
  background: var(--brand);
  color: #fff;
  border-color: var(--brand);
}
</style>