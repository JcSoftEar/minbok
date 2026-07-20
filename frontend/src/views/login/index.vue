<template>
  <div class="login-page">
    <div class="login-card">
      <div class="login-brand">
        <div class="brand-icon">
          <svg width="40" height="40" viewBox="0 0 40 40" fill="none">
            <rect width="40" height="40" rx="10" fill="#6366F1"/>
            <path d="M12 26V14L20 20L28 14V26" stroke="white" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"/>
          </svg>
        </div>
        <h2 class="brand-title">{{ appStore.config.site_title || 'MinBok' }}</h2>
        <p class="brand-desc">{{ appStore.config.site_description || '管理后台' }}</p>
      </div>
      <el-form ref="formRef" :model="form" :rules="rules" class="login-form">
        <el-form-item prop="username">
          <el-input v-model="form.username" placeholder="用户名" :prefix-icon="User" size="large" />
        </el-form-item>
        <el-form-item prop="password">
          <el-input v-model="form.password" type="password" placeholder="密码" :prefix-icon="Lock" size="large" show-password />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :loading="loading" size="large" class="login-btn" @click="handleLogin">
            登 录
          </el-button>
        </el-form-item>
        <div class="login-register-link">
          还没有账号？<router-link to="/register">立即注册</router-link>
        </div>
      </el-form>
      <div class="login-footer">
        <span v-if="appStore.config.site_copyright" class="copyright">{{ appStore.config.site_copyright }}</span>
        <a v-if="appStore.config.site_icp" class="icp" href="https://beian.miit.gov.cn/" target="_blank">
          {{ appStore.config.site_icp }}
        </a>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../../stores/auth'
import { useAppStore } from '../../stores/app'
import { User, Lock } from '@element-plus/icons-vue'

const router = useRouter()
const authStore = useAuthStore()
const appStore = useAppStore()
const formRef = ref(null)
const loading = ref(false)

const form = reactive({
  username: '',
  password: ''
})

const rules = {
  username: [{ required: true, message: '请输入用户名', trigger: 'blur' }],
  password: [{ required: true, message: '请输入密码', trigger: 'blur' }]
}

onMounted(() => {
  appStore.fetchConfig()
})

async function handleLogin() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return

  loading.value = true
  try {
    await authStore.login({ username: form.username, password: form.password })
    router.push('/dashboard')
  } catch {
    // error handled by interceptor
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.login-page {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  background: #FAFBFC;
}

.login-card {
  width: 400px;
  padding: 48px 40px 32px;
  background: #fff;
  border-radius: 16px;
  box-shadow: 0 1px 3px rgba(0,0,0,0.04), 0 4px 16px rgba(0,0,0,0.04);
}

.login-brand {
  text-align: center;
  margin-bottom: 36px;
}

.brand-icon {
  display: inline-flex;
  margin-bottom: 16px;
}

.brand-title {
  font-size: 24px;
  font-weight: 700;
  color: #1E293B;
  margin: 0 0 8px;
}

.brand-desc {
  font-size: 14px;
  color: #94A3B8;
  margin: 0;
}

.login-form {
  margin-bottom: 8px;
}

.login-form :deep(.el-form-item) {
  margin-bottom: 20px;
}

.login-form :deep(.el-input__wrapper) {
  background: transparent !important;
  box-shadow: none !important;
  border: 1px solid #E2E8F0;
  border-radius: 10px;
  padding: 4px 12px;
  transition: border-color 0.2s, box-shadow 0.2s;
}

.login-form :deep(.el-input__wrapper:hover) {
  border-color: #A5B4FC;
}

.login-form :deep(.el-input__wrapper.is-focus) {
  border-color: var(--brand-primary);
  box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.1);
}

.login-form :deep(.el-input__inner) {
  height: 44px;
  background: transparent;
}

/* 覆盖浏览器自动填充的蓝色背景 */
.login-form :deep(.el-input__inner:-webkit-autofill) {
  -webkit-box-shadow: 0 0 0 1000px #fff inset !important;
  -webkit-text-fill-color: #1E293B !important;
  caret-color: #1E293B;
}

.login-form :deep(.el-input__prefix) {
  color: #94A3B8;
}

.login-btn {
  width: 100%;
  height: 44px;
  font-size: 15px;
  font-weight: 600;
  border-radius: 10px;
  margin-top: 4px;
}

.login-footer {
  text-align: center;
  margin-top: 36px;
  font-size: 12px;
  color: #CBD5E1;
  line-height: 1.8;
}

.login-footer .copyright {
  display: block;
}

.login-footer .icp {
  color: #CBD5E1;
  text-decoration: none;
}

.login-footer .icp:hover {
  color: var(--brand-primary);
}

.login-register-link {
  text-align: center;
  font-size: 14px;
  color: #94A3B8;
  margin-top: -8px;
}

.login-register-link a {
  color: #6366F1;
  text-decoration: none;
  font-weight: 500;
}

.login-register-link a:hover {
  text-decoration: underline;
}
</style>
