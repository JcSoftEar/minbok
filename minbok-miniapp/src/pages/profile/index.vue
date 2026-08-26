<template>
  <view class="profile page-container">
    <!-- 用户头部 -->
    <view class="user-header" :style="{ background: `linear-gradient(135deg, var(--brand), var(--brand-2))` }">
      <view v-if="!auth.isLoggedIn" class="not-login" @click="goLogin">
        <u-avatar :src="''" size="120rpx" />
        <view class="hint">点击登录 / 注册</view>
      </view>
      <view v-else class="user-info">
        <u-avatar :src="auth.customer?.avatar || ''" size="120rpx" />
        <view class="info">
          <view class="name">{{ auth.customer?.name || '用户' }}</view>
          <view class="phone">{{ auth.customer?.phone }}</view>
        </view>
        <view class="edit-btn" @click="editProfile">编辑资料</view>
      </view>
    </view>

    <!-- 快捷入口 -->
    <view class="quick-grid card">
      <view class="quick-item" @click="goOrders">
        <view class="quick-icon" :style="{ background: 'var(--brand-soft)' }">
          <Icon name="order" :size="24" color="var(--brand)" />
        </view>
        <text class="quick-label">我的预约</text>
      </view>
      <view class="quick-item" @click="goCardPkg">
        <view class="quick-icon" :style="{ background: 'var(--brand-soft)' }">
          <Icon name="card" :size="24" color="var(--brand)" />
        </view>
        <text class="quick-label">我的卡包</text>
      </view>
      <view class="quick-item" @click="goCoupons">
        <view class="quick-icon" :style="{ background: 'var(--brand-soft)' }">
          <Icon name="ticket" :size="24" color="var(--brand)" />
        </view>
        <text class="quick-label">优惠券</text>
      </view>
      <view class="quick-item" @click="goFavorites">
        <view class="quick-icon" :style="{ background: 'var(--brand-soft)' }">
          <Icon name="star" :size="24" color="var(--brand)" />
        </view>
        <text class="quick-label">我的收藏</text>
      </view>
    </view>

    <!-- 菜单列表 -->
    <view class="menu-list card">
      <view class="menu-item" @click="goOrders">
        <text class="menu-text">我的预约</text>
        <Icon name="chevron-right" :size="18" color="var(--ink-3)" />
      </view>
      <view class="divider" />
      <view class="menu-item" @click="editProfile">
        <text class="menu-text">编辑资料</text>
        <Icon name="chevron-right" :size="18" color="var(--ink-3)" />
      </view>
      <view class="divider" />
      <view class="menu-item" @click="goSettings">
        <text class="menu-text">设置</text>
        <Icon name="chevron-right" :size="18" color="var(--ink-3)" />
      </view>
    </view>

    <!-- 退出登录 -->
    <view v-if="auth.isLoggedIn" class="logout-wrap">
      <view class="btn-outline" @click="onLogout">退出登录</view>
    </view>

    <view style="height: 120rpx" />
    <TabBar :current="4" />
  </view>
</template>

<script setup lang="ts">
import { useAuthStore } from '@/store/auth'
import Icon from '@/components/Icon.vue'
import TabBar from '@/components/TabBar.vue'

const auth = useAuthStore()

function goLogin() {
  uni.navigateTo({ url: '/pages/login/index' })
}

function goOrders() {
  uni.switchTab({ url: '/pages/order/list' })
}

function goCardPkg() {}
function goCoupons() {}
function goFavorites() {}
function editProfile() {}
function goSettings() {}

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
.user-header {
  padding: 60rpx 32rpx;
  color: #fff;
}

.not-login, .user-info {
  display: flex;
  align-items: center;
  gap: 24rpx;
}

.hint {
  font-size: 28rpx;
  opacity: 0.9;
}

.info {
  flex: 1;
}

.name {
  font-size: 36rpx;
  font-weight: 700;
}

.phone {
  font-size: 26rpx;
  opacity: 0.85;
  margin-top: 6rpx;
}

.edit-btn {
  font-size: 24rpx;
  opacity: 0.8;
  padding: 8rpx 16rpx;
  border: 1rpx solid rgba(255,255,255,0.5);
  border-radius: var(--radius-sm);
}

/* 快捷入口 */
.quick-grid {
  display: flex;
  justify-content: space-around;
  padding: 24rpx;
  margin: -32rpx 32rpx 24rpx;
  position: relative;
  z-index: 1;
}

.quick-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8rpx;
}

.quick-icon {
  width: 80rpx;
  height: 80rpx;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
}

.quick-label {
  font-size: 22rpx;
  color: var(--ink-2);
}

/* 菜单列表 */
.menu-list {
  margin: 24rpx 32rpx;
  padding: 0 24rpx;
}

.menu-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 28rpx 0;
}

.menu-text {
  font-size: 28rpx;
  color: var(--ink);
}

/* 退出 */
.logout-wrap {
  margin: 40rpx 32rpx;
}

.logout-wrap .btn-outline {
  text-align: center;
  padding: 24rpx 0;
  font-size: 28rpx;
}
</style>