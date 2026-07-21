<template>
  <div class="success-page">
    <div class="success-card">
      <div class="success-icon">
        <svg width="56" height="56" viewBox="0 0 56 56" fill="none">
          <circle cx="28" cy="28" r="28" fill="#E8F5E9"/>
          <path d="M18 28L24 34L38 22" stroke="#4CAF50" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
        </svg>
      </div>
      <h2 class="success-title">注册申请已提交</h2>
      <p class="success-desc">
        您的账号信息已收到，平台管理员将尽快审核。<br>
        审核结果将通过短信通知您，请保持联系方式畅通。
      </p>

      <div class="info-card">
        <div class="info-row">
          <span class="info-label">商户名称</span>
          <span class="info-value">{{ tenantName }}</span>
        </div>
        <div class="info-row">
          <span class="info-label">联系人</span>
          <span class="info-value">{{ contactName }}</span>
        </div>
        <div class="info-row">
          <span class="info-label">联系电话</span>
          <span class="info-value">{{ contactPhone }}</span>
        </div>
      </div>

      <el-button type="primary" size="large" class="action-btn" @click="goToLogin">
        我知道了
      </el-button>

      <p class="help-text">
        未收到通知？请联系客服
      </p>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'

const router = useRouter()
const route = useRoute()

const tenantName = ref('')
const contactName = ref('')
const contactPhone = ref('')

onMounted(() => {
  tenantName.value = route.query.tenantName || ''
  contactName.value = route.query.contactName || ''
  contactPhone.value = route.query.contactPhone || ''
})

function goToLogin() {
  router.push('/login')
}
</script>

<style scoped>
.success-page {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  background: #FAFBFC;
  padding: 24px;
}

.success-card {
  width: 440px;
  padding: 48px 40px 40px;
  background: #fff;
  border-radius: 16px;
  box-shadow: 0 1px 3px rgba(0,0,0,0.04), 0 4px 16px rgba(0,0,0,0.04);
  text-align: center;
}

.success-icon {
  margin-bottom: 20px;
}

.success-title {
  font-size: 22px;
  font-weight: 700;
  color: #1E293B;
  margin: 0 0 12px;
}

.success-desc {
  font-size: 14px;
  color: #64748B;
  line-height: 1.6;
  margin: 0 0 28px;
}

.info-card {
  background: #F8FAFC;
  border-radius: 10px;
  padding: 16px 20px;
  margin-bottom: 28px;
  text-align: left;
}

.info-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 8px 0;
}

.info-row + .info-row {
  border-top: 1px solid #E2E8F0;
}

.info-label {
  font-size: 13px;
  color: #94A3B8;
}

.info-value {
  font-size: 14px;
  color: #1E293B;
  font-weight: 500;
}

.action-btn {
  width: 100%;
  height: 44px;
  font-size: 15px;
  font-weight: 600;
  border-radius: 10px;
}

.help-text {
  font-size: 12px;
  color: #94A3B8;
  margin: 16px 0 0;
}
</style>