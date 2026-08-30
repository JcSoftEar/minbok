<template>
  <view class="edit-page">
    <!-- Avatar -->
    <view class="edit-row" @click="onPickAvatar">
      <text class="row-label">头像</text>
      <view class="row-right">
        <image v-if="avatarUrl" :src="avatarUrl" class="avatar" />
        <view v-else class="avatar placeholder">{{ (auth.customer?.name || 'U').charAt(0) }}</view>
        <text class="chevron">›</text>
      </view>
    </view>

    <!-- Nickname -->
    <view class="edit-row">
      <text class="row-label">昵称</text>
      <input v-model="nickname" class="row-input" placeholder="请输入昵称" maxlength="20" />
    </view>

    <!-- Gender -->
    <view class="edit-row">
      <text class="row-label">性别</text>
      <view class="gender-list">
        <text
          class="gender-opt"
          :class="{ on: gender === 0 }"
          @click="gender = 0"
        >保密</text>
        <text
          class="gender-opt"
          :class="{ on: gender === 1 }"
          @click="gender = 1"
        >男</text>
        <text
          class="gender-opt"
          :class="{ on: gender === 2 }"
          @click="gender = 2"
        >女</text>
      </view>
    </view>

    <!-- Save -->
    <button class="btn-save" :disabled="saving" @click="onSave">
      {{ saving ? '保存中...' : '保存' }}
    </button>
  </view>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useAuthStore } from '@/store/auth'
import { uploadFile } from '@/api/auth'

const auth = useAuthStore()

const nickname = ref(auth.customer?.name || '')
const avatarUrl = ref(auth.customer?.avatar || '')
const gender = ref(auth.customer?.gender ?? 0)
const saving = ref(false)

function onPickAvatar() {
  uni.chooseImage({
    count: 1,
    sizeType: ['compressed'],
    sourceType: ['album', 'camera'],
    success: async (res) => {
      const tempPath = res.tempFilePaths[0]
      uni.showLoading({ title: '上传中...' })
      try {
        const url = await uploadFile(tempPath)
        avatarUrl.value = url
        uni.hideLoading()
      } catch {
        uni.hideLoading()
        uni.showToast({ title: '头像上传失败', icon: 'none' })
      }
    }
  })
}

async function onSave() {
  if (!nickname.value.trim()) {
    uni.showToast({ title: '请输入昵称', icon: 'none' })
    return
  }
  saving.value = true
  try {
    await auth.updateProfile({
      name: nickname.value.trim(),
      avatar: avatarUrl.value || undefined,
      gender: gender.value
    })
    uni.showToast({ title: '保存成功', icon: 'success' })
    setTimeout(() => uni.navigateBack(), 500)
  } catch {
    // handled by interceptor
  } finally {
    saving.value = false
  }
}
</script>

<style scoped>
.edit-page {
  min-height: 100vh;
  background: var(--bg);
  padding: 20rpx 0;
}

.edit-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 28rpx 32rpx;
  background: var(--card);
  margin-bottom: 2rpx;
}

.row-label {
  font-size: 28rpx;
  color: var(--ink);
  font-weight: 500;
  flex-shrink: 0;
}

.row-right {
  display: flex;
  align-items: center;
  gap: 16rpx;
}

.avatar {
  width: 100rpx;
  height: 100rpx;
  border-radius: 50%;
  object-fit: cover;
}

.avatar.placeholder {
  background: var(--brand-soft);
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 40rpx;
  font-weight: 700;
  color: var(--brand);
}

.chevron {
  font-size: 36rpx;
  color: var(--ink-3);
  font-weight: 300;
}

.row-input {
  flex: 1;
  text-align: right;
  font-size: 28rpx;
  color: var(--ink);
  border: none;
  outline: none;
  background: transparent;
  padding: 8rpx 0;
}

.row-input::placeholder {
  color: var(--ink-3);
}

.gender-list {
  display: flex;
  gap: 16rpx;
}

.gender-opt {
  font-size: 26rpx;
  color: var(--ink-3);
  padding: 8rpx 28rpx;
  border-radius: 30rpx;
  border: 2rpx solid var(--line);
}

.gender-opt.on {
  color: var(--brand);
  border-color: var(--brand);
  background: var(--brand-soft);
}

.btn-save {
  margin: 60rpx 32rpx 0;
  height: 88rpx;
  line-height: 88rpx;
  border-radius: 44rpx;
  background: var(--brand);
  color: #fff;
  font-size: 30rpx;
  font-weight: 600;
  border: none;
  text-align: center;
  box-shadow: 0 12rpx 36rpx var(--brand-soft);
  letter-spacing: 2rpx;
}

.btn-save:active {
  transform: scale(0.98);
}

.btn-save[disabled] {
  opacity: 0.5;
}
</style>