<template>
  <view class="page page-container">
    <view v-if="loading" class="loading-state">加载中...</view>
    <view v-else-if="!store" class="empty-state">门店不存在</view>
    <view v-else class="detail">
      <!-- 门店头部 -->
      <view class="store-hero">
        <view class="store-avatar">
          <u-avatar :src="store.logo || ''" size="160rpx" />
        </view>
        <view class="store-info">
          <view class="store-name">{{ store.storeName }}</view>
          <view v-if="store.contactName" class="store-contact">联系人：{{ store.contactName }}</view>
          <view class="store-rating">
            <text class="star">★</text>
            <text>5.0</text>
            <text class="store-sold">已服务 1000+</text>
          </view>
        </view>
      </view>

      <!-- 信息卡片 -->
      <view class="info-card card">
        <view class="info-row">
          <text class="info-label">📍 地址</text>
          <text class="info-value">{{ store.address || '暂无' }}</text>
        </view>
        <view class="divider" />
        <view class="info-row">
          <text class="info-label">🕐 营业时间</text>
          <text class="info-value">{{ store.businessHours || '09:00-21:00' }}</text>
        </view>
        <view class="divider" />
        <view class="info-row">
          <text class="info-label">📞 联系电话</text>
          <text class="info-value">{{ store.contactPhone || '暂无' }}</text>
        </view>
      </view>

      <!-- 门店简介 -->
      <view v-if="store.description" class="desc-card card">
        <text class="desc-title">门店简介</text>
        <text class="desc-text">{{ store.description }}</text>
      </view>

      <!-- 操作按钮 -->
      <view class="action-bar">
        <view class="btn-primary" @click="goService">
          <text>查看服务项目</text>
        </view>
        <view class="btn-primary" style="background: var(--brand-deep); margin-top: 20rpx;" @click="goBooking">
          <text>立即预约</text>
        </view>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import { getStoreDetail } from '@/api/store'
import type { Store } from '@/types/models'

const store = ref<Store | null>(null)
const loading = ref(true)
const storeId = ref('')

onLoad((q) => {
  storeId.value = String(q?.id || '')
})

onMounted(async () => {
  if (!storeId.value) {
    loading.value = false
    return
  }
  try {
    store.value = await getStoreDetail(storeId.value)
  } catch {
    // ignore
  } finally {
    loading.value = false
  }
})

function goService() {
  uni.navigateTo({ url: `/pages/service/list?storeId=${storeId.value}` })
}

function goBooking() {
  uni.navigateTo({ url: `/pages/booking/create?storeId=${storeId.value}` })
}
</script>

<style lang="scss" scoped>
.detail {
  padding: 32rpx;
}

.store-hero {
  display: flex;
  align-items: center;
  gap: 24rpx;
  margin-bottom: 32rpx;
}

.store-info {
  flex: 1;
}

.store-name {
  font-size: 36rpx;
  font-weight: 700;
  color: var(--ink);
  margin-bottom: 8rpx;
}

.store-contact {
  font-size: 26rpx;
  color: var(--ink-3);
  margin-bottom: 8rpx;
}

.store-rating {
  display: flex;
  align-items: center;
  gap: 6rpx;
  font-size: 24rpx;
  color: var(--ink-2);
}

.store-sold {
  margin-left: 12rpx;
}

.info-card {
  padding: 24rpx;
  margin-bottom: 24rpx;
}

.info-row {
  display: flex;
  align-items: flex-start;
  gap: 16rpx;
  padding: 12rpx 0;
}

.info-label {
  font-size: 26rpx;
  color: var(--ink-2);
  min-width: 120rpx;
}

.info-value {
  font-size: 26rpx;
  color: var(--ink);
  flex: 1;
}

.desc-card {
  padding: 24rpx;
  margin-bottom: 32rpx;
}

.desc-title {
  font-size: 28rpx;
  font-weight: 600;
  color: var(--ink);
  display: block;
  margin-bottom: 12rpx;
}

.desc-text {
  font-size: 26rpx;
  color: var(--ink-2);
  line-height: 1.6;
}

.action-bar {
  padding: 0 0 40rpx;
}

.action-bar .btn-primary {
  text-align: center;
  padding: 24rpx 0;
  font-size: 30rpx;
  font-weight: 600;
}
</style>