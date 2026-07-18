<template>
  <view class="page">
    <view class="placeholder">
      <u-icon name="calendar" size="120rpx" color="#CBD5E1" />
      <view class="title">预约创建</view>
      <view class="desc">该页面待后续实现完整预约流程</view>
      <view class="info">门店 ID: {{ storeId || '-' }}</view>
      <view v-if="serviceItemId" class="info">服务项目 ID: {{ serviceItemId }}</view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { onLoad } from '@dcloudio/uni-app'

const storeId = ref('')
const serviceItemId = ref('')

onLoad((q) => {
  storeId.value = String(q?.storeId || '')
  serviceItemId.value = String(q?.serviceItemId || '')
})
</script>

<style lang="scss" scoped>
.page { min-height: 100vh; background: #F8FAFC; display: flex; align-items: center; justify-content: center; }
.placeholder { display: flex; flex-direction: column; align-items: center; padding: 64rpx;
  .title { margin-top: 32rpx; font-size: 36rpx; font-weight: 600; color: #1E293B; }
  .desc { margin-top: 12rpx; font-size: 26rpx; color: #94A3B8; }
  .info { margin-top: 24rpx; font-size: 24rpx; color: #CBD5E1; }
}
</style>
