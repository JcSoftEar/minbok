<template>
  <view class="home">
    <view class="header">
      <view class="header-title">{{ tenantName || 'MinBok' }}</view>
      <view class="header-sub">选择门店开始预约</view>
    </view>

    <view v-if="loading || isRedirecting" class="loading">加载中...</view>
    <view v-else-if="stores.length === 0" class="empty">暂无门店</view>
    <view v-else class="store-list">
      <view
        v-for="s in stores"
        :key="s.id"
        class="store-card"
        @click="goDetail(s.id)"
      >
        <view class="store-name">{{ s.storeName }}</view>
        <view class="store-row">
          <u-icon name="map" size="28rpx" color="#94A3B8" />
          <text class="store-text">{{ s.address || '暂无地址' }}</text>
        </view>
        <view class="store-row">
          <u-icon name="clock" size="28rpx" color="#94A3B8" />
          <text class="store-text">{{ s.businessHours || '09:00-21:00' }}</text>
        </view>
        <view class="store-row">
          <u-icon name="phone" size="28rpx" color="#94A3B8" />
          <text class="store-text">{{ s.contactPhone || '暂无电话' }}</text>
        </view>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { onShow, onLoad } from '@dcloudio/uni-app'
import { useTenantStore } from '@/store/tenant'
import { getStores } from '@/api/store'
import type { Store } from '@/types/models'

const tenantStore = useTenantStore()
const tenantName = computed(() => tenantStore.info?.name || '')

const stores = ref<Store[]>([])
const loading = ref(true)
const isRedirecting = ref(false)

async function load() {
  loading.value = true
  try {
    stores.value = await getStores()
  } catch {
    // 错误已在拦截器提示
  } finally {
    loading.value = false
  }
}

function goDetail(id: string) {
  uni.navigateTo({ url: `/pages/store/detail?id=${id}` })
}

onLoad(() => {
  // #ifdef H5
  const path = window.location.pathname
  const match = path.match(/^\/book\/(\d+)/)
  if (match) {
    isRedirecting.value = true
    // history 模式下跳转到预约页，再用 replaceState 把 URL 改回 /book/xxx 保持美观
    uni.redirectTo({
      url: `/pages/public/book?tenantId=${match[1]}`,
      complete: () => {
        history.replaceState(null, '', `/book/${match[1]}`)
      }
    })
  }
  // #endif
})

onMounted(() => {
  if (isRedirecting.value) return
  if (!tenantStore.loaded) {
    tenantStore.fetchInfo().catch(() => {})
  }
  load()
})

onShow(() => {
  if (isRedirecting.value) return
  if (stores.value.length === 0) load()
})
</script>

<style lang="scss" scoped>
.home {
  min-height: 100vh;
  background: #F8FAFC;
  padding-bottom: 32rpx;
}

.header {
  padding: 48rpx 32rpx 32rpx;
  background: linear-gradient(135deg, #6366F1 0%, #818CF8 100%);
  color: #fff;

  &-title {
    font-size: 44rpx;
    font-weight: 600;
  }

  &-sub {
    margin-top: 8rpx;
    font-size: 26rpx;
    opacity: 0.9;
  }
}

.store-list {
  padding: 24rpx 32rpx;
}

.store-card {
  background: #fff;
  border-radius: 20rpx;
  padding: 32rpx;
  margin-bottom: 24rpx;
  box-shadow: 0 4rpx 16rpx rgba(0, 0, 0, 0.04);

  .store-name {
    font-size: 34rpx;
    font-weight: 600;
    color: #1E293B;
    margin-bottom: 16rpx;
  }

  .store-row {
    display: flex;
    align-items: center;
    gap: 12rpx;
    margin-top: 12rpx;
  }

  .store-text {
    font-size: 26rpx;
    color: #64748B;
  }
}

.loading, .empty {
  text-align: center;
  padding: 80rpx 0;
  color: #94A3B8;
  font-size: 28rpx;
}
</style>
