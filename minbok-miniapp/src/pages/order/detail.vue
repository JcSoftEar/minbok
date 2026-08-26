<template>
  <view class="page page-container">
    <view v-if="loading" class="loading-state">加载中...</view>
    <view v-else-if="!detail" class="empty-state">预约不存在</view>
    <view v-else class="detail">
      <!-- 状态头部 -->
      <view class="hero" :style="{ background: `linear-gradient(135deg, var(--brand), var(--brand-2))` }">
        <view class="status" :style="{ color: '#fff' }">{{ statusText(detail.status) }}</view>
        <view class="store">{{ detail.storeName || '门店' }}</view>
        <view class="date">{{ formatDate(detail.appointmentDate, 'YYYY-MM-DD HH:mm') }}</view>
      </view>

      <!-- 基本信息 -->
      <view class="info-card card">
        <view class="row"><text class="label">联系人</text><text class="value">{{ detail.customerName }}</text></view>
        <view class="row"><text class="label">手机号</text><text class="value">{{ detail.customerPhone }}</text></view>
        <view class="row"><text class="label">总价</text><text class="value price">¥{{ formatPrice(detail.totalPrice) }}</text></view>
        <view class="row"><text class="label">总时长</text><text class="value">{{ detail.totalDuration }}分钟</text></view>
        <view v-if="detail.remark" class="row"><text class="label">备注</text><text class="value">{{ detail.remark }}</text></view>
        <view v-if="detail.cancelReason" class="row"><text class="label">取消原因</text><text class="value cancel">{{ detail.cancelReason }}</text></view>
      </view>

      <!-- 服务项目 -->
      <view class="items-card card">
        <view class="card-title">服务项目</view>
        <view v-for="it in detail.items" :key="it.id" class="item">
          <view class="item-name">{{ it.serviceItemName }}</view>
          <view class="item-meta">
            <text>{{ it.startTime }}-{{ it.endTime }}</text>
            <text v-if="it.staffName" class="staff">员工：{{ it.staffName }}</text>
            <text class="price">¥{{ formatPrice(it.price) }}</text>
          </view>
        </view>
      </view>

      <!-- 取消按钮 -->
      <view v-if="canCancel" class="actions">
        <u-button text="取消预约" type="error" plain shape="circle" @click="onCancel" />
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { onLoad, onShow } from '@dcloudio/uni-app'
import { getDetail, cancel } from '@/api/reservation'
import { formatDate, formatPrice, statusText, statusColor, ReservationStatus } from '@/utils/format'
import type { Reservation } from '@/types/models'

const detail = ref<Reservation | null>(null)
const loading = ref(true)
const id = ref('')

onLoad((q) => {
  id.value = String(q?.id || '')
})

const canCancel = computed(() => {
  const s = detail.value?.status
  return s === ReservationStatus.Pending || s === ReservationStatus.Confirmed || s === ReservationStatus.Arrived
})

async function load() {
  if (!id.value) {
    loading.value = false
    return
  }
  loading.value = true
  try {
    detail.value = await getDetail(id.value)
  } catch {
    // ignore
  } finally {
    loading.value = false
  }
}

onShow(load)

function onCancel() {
  uni.showModal({
    title: '取消预约',
    content: '确定取消此预约吗？',
    editable: true,
    placeholderText: '请输入取消原因',
    success: async (res) => {
      if (res.confirm) {
        try {
          await cancel(id.value, res.content || '客户取消')
          uni.showToast({ title: '已取消', icon: 'success' })
          load()
        } catch {
          // ignore
        }
      }
    }
  })
}
</script>

<style lang="scss" scoped>
.hero {
  padding: 48rpx 32rpx;
  color: #fff;

  .status { font-size: 36rpx; font-weight: 600; }
  .store { margin-top: 12rpx; font-size: 28rpx; opacity: 0.9; }
  .date { margin-top: 8rpx; font-size: 26rpx; opacity: 0.85; }
}

.info-card, .items-card {
  margin: 24rpx 32rpx;
  padding: 24rpx;
}

.row {
  display: flex;
  justify-content: space-between;
  padding: 16rpx 0;
  border-bottom: 1rpx solid var(--line);

  &:last-child { border-bottom: none; }

  .label { color: var(--ink-3); font-size: 26rpx; }
  .value { color: var(--ink); font-size: 28rpx; }
  .price { color: var(--brand); font-weight: 600; }
  .cancel { color: var(--danger); }
}

.card-title {
  font-size: 30rpx;
  font-weight: 600;
  color: var(--ink);
  padding-bottom: 16rpx;
  border-bottom: 1rpx solid var(--line);
}

.item {
  padding: 16rpx 0;

  .item-name { font-size: 28rpx; color: var(--ink); }
  .item-meta {
    margin-top: 8rpx;
    display: flex;
    gap: 16rpx;
    font-size: 24rpx;
    color: var(--ink-3);

    .price { color: var(--brand); }
  }
}

.actions {
  margin: 24rpx 32rpx;
  padding-bottom: 40rpx;
}
</style>