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

    <TabBar :current="2" />
  </view>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { getMine } from '@/api/reservation'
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

function onCancel(id: string) {
  uni.showModal({
    title: '取消预约',
    content: '确定要取消此预约吗？',
    success: (res) => {
      if (res.confirm) {
        uni.showToast({ title: '已申请取消', icon: 'none' })
      }
    }
  })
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
  gap: 16rpx;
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
</style>