<template>
  <view class="profile">
    <view class="header">
      <view v-if="!auth.isLoggedIn" class="not-login" @click="goLogin">
        <u-avatar :src="''" size="120rpx" />
        <view class="hint">点击登录</view>
      </view>
      <view v-else class="user-info">
        <u-avatar :src="auth.customer?.avatar || ''" size="120rpx" />
        <view class="info">
          <view class="name">{{ auth.customer?.name || '用户' }}</view>
          <view class="phone">{{ auth.customer?.phone }}</view>
        </view>
      </view>
    </view>

    <view class="menu">
      <view class="menu-item" @click="goOrders">
        <u-icon name="order" size="40rpx" color="#6366F1" />
        <text class="menu-text">我的预约</text>
        <u-icon name="arrow-right" size="28rpx" color="#CBD5E1" />
      </view>
      <view class="menu-item" @click="editProfile">
        <u-icon name="edit-pen" size="40rpx" color="#6366F1" />
        <text class="menu-text">编辑资料</text>
        <u-icon name="arrow-right" size="28rpx" color="#CBD5E1" />
      </view>
    </view>

    <view v-if="auth.isLoggedIn" class="logout">
      <u-button text="退出登录" type="error" plain shape="circle" @click="onLogout" />
    </view>
  </view>
</template>

<script setup lang="ts">
import { useAuthStore } from '@/store/auth'

const auth = useAuthStore()

function goLogin() {
  uni.navigateTo({ url: '/pages/login/index' })
}

function goOrders() {
  if (!auth.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    return
  }
  uni.switchTab({ url: '/pages/order/list' })
}

function editProfile() {
  if (!auth.isLoggedIn) {
    uni.showToast({ title: '请先登录', icon: 'none' })
    return
  }
  uni.showToast({ title: '编辑资料功能待实现', icon: 'none' })
}

function onLogout() {
  uni.showModal({
    title: '提示',
    content: '确定退出登录吗？',
    success: (res) => {
      if (res.confirm) {
        auth.logout()
        uni.showToast({ title: '已退出', icon: 'success' })
      }
    }
  })
}
</script>

<style lang="scss" scoped>
.profile {
  min-height: 100vh;
  background: #F8FAFC;
}

.header {
  padding: 64rpx 32rpx;
  background: linear-gradient(135deg, #6366F1 0%, #818CF8 100%);
  color: #fff;
}

.not-login, .user-info {
  display: flex;
  align-items: center;
  gap: 24rpx;
}

.hint {
  font-size: 32rpx;
  opacity: 0.9;
}

.user-info .info {
  .name {
    font-size: 36rpx;
    font-weight: 600;
  }
  .phone {
    margin-top: 8rpx;
    font-size: 26rpx;
    opacity: 0.85;
  }
}

.menu {
  margin: 24rpx 32rpx;
  background: #fff;
  border-radius: 20rpx;
  overflow: hidden;
}

.menu-item {
  display: flex;
  align-items: center;
  gap: 24rpx;
  padding: 32rpx;
  border-bottom: 1rpx solid #F1F5F9;

  &:last-child { border-bottom: none; }

  .menu-text {
    flex: 1;
    font-size: 30rpx;
    color: #1E293B;
  }
}

.logout {
  margin: 48rpx 32rpx;
}
</style>
