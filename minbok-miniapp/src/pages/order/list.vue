<template>
  <view class="orders">
    <view class="tabs">
      <view
        v-for="t in tabs"
        :key="t.value"
        class="tab"
        :class="{ active: currentTab === t.value }"
        @click="onTab(t.value)"
      >
        {{ t.label }}
      </view>
    </view>

    <view v-if="loading" class="loading">加载中...</view>
    <view v-else-if="filtered.length === 0" class="empty">暂无预约</view>
    <view v-else class="list">
      <view v-for="r in filtered" :key="r.id" class="order-card" @click="goDetail(r.id)">
        <view class="card-head">
          <text class="store">{{ r.storeName || '门店' }}</text>
          <text class="status" :style="{ color: statusColor(r.status) }">{{ statusText(r.status) }}</text>
        </view>
        <view class="card-row">
          <text class="label">预约日期</text>
          <text class="value">{{ formatDate(r.appointmentDate, 'YYYY-MM-DD') }}</text>
        </view>
        <view class="card-row">
          <text class="label">服务项目</text>
          <text class="value">{{ r.items?.[0]?.serviceItemName || '-' }}{{ r.items?.length > 1 ? ` 等${r.items.length}项` : '' }}</text>
        </view>
        <view class="card-row">
          <text class="label">总价</text>
          <text class="value price">¥{{ formatPrice(r.totalPrice) }}</text>
        </view>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { getMine } from '@/api/reservation'
import { useAuthStore } from '@/store/auth'
import { formatDate, formatPrice, statusText, statusColor, ReservationStatus } from '@/utils/format'
import type { Reservation } from '@/types/models'

const auth = useAuthStore()

const tabs = [
  { value: -1, label: '全部' },
  { value: ReservationStatus.Pending, label: '待确认' },
  { value: ReservationStatus.Confirmed, label: '已确认' },
  { value: ReservationStatus.Completed, label: '已完成' },
  { value: ReservationStatus.Cancelled, label: '已取消' }
]

const currentTab = ref(-1)
const list = ref<Reservation[]>([])
const loading = ref(true)

const filtered = computed(() => {
  if (currentTab.value === -1) return list.value
  return list.value.filter(r => r.status === currentTab.value)
})

function onTab(v: number) {
  currentTab.value = v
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

onMounted(load)
onShow(load)
</script>

<style lang="scss" scoped>
.orders {
  min-height: 100vh;
  background: #F8FAFC;
}

.tabs {
  display: flex;
  background: #fff;
  padding: 0 16rpx;
  border-bottom: 1rpx solid #F1F5F9;
  overflow-x: auto;
}

.tab {
  padding: 24rpx 24rpx;
  font-size: 28rpx;
  color: #64748B;
  white-space: nowrap;
  position: relative;

  &.active {
    color: #6366F1;
    font-weight: 600;

    &::after {
      content: '';
      position: absolute;
      left: 24rpx;
      right: 24rpx;
      bottom: 0;
      height: 4rpx;
      background: #6366F1;
      border-radius: 2rpx;
    }
  }
}

.list {
  padding: 24rpx 32rpx;
}

.order-card {
  background: #fff;
  border-radius: 20rpx;
  padding: 24rpx;
  margin-bottom: 24rpx;

  .card-head {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding-bottom: 16rpx;
    border-bottom: 1rpx solid #F1F5F9;

    .store {
      font-size: 32rpx;
      font-weight: 600;
      color: #1E293B;
    }
    .status {
      font-size: 26rpx;
    }
  }

  .card-row {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 16rpx 0;

    .label {
      font-size: 26rpx;
      color: #94A3B8;
    }
    .value {
      font-size: 28rpx;
      color: #475569;
    }
    .price {
      color: #EF4444;
      font-weight: 600;
    }
  }
}

.loading, .empty {
  text-align: center;
  padding: 80rpx 0;
  color: #94A3B8;
  font-size: 28rpx;
}
</style>
