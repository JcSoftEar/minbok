<template>
  <div class="app-layout">
    <div class="sidebar" :class="{ collapsed: appStore.sidebarCollapsed }">
      <div class="logo">
        <img v-if="!appStore.sidebarCollapsed" src="@/assets/brand/favicon.png" class="logo-img" />
        <span v-if="!appStore.sidebarCollapsed" class="logo-text">敏约</span>
        <img v-else src="@/assets/brand/favicon.png" class="logo-img-small" />
      </div>
      <Sidebar />
    </div>
    <div class="main-container">
      <Navbar />
      <div class="main-content">
        <router-view />
      </div>
      <div class="footer" v-if="appStore.config.site_copyright || appStore.config.site_icp">
        <span>{{ appStore.config.site_copyright }}</span>
        <a href="https://github.com/JcSoftEar/minbok" target="_blank">GitHub</a>
        <a v-if="appStore.config.site_icp" href="https://beian.miit.gov.cn/" target="_blank">
          {{ appStore.config.site_icp }}
        </a>
      </div>
    </div>
  </div>
</template>

<script setup>
import { onMounted } from 'vue'
import { useAuthStore } from '../stores/auth'
import { useAppStore } from '../stores/app'
import Navbar from './Navbar.vue'
import Sidebar from './Sidebar.vue'

const authStore = useAuthStore()
const appStore = useAppStore()

onMounted(async () => {
  if (authStore.token) {
    await authStore.fetchProfile()
    await authStore.fetchMenus()
  }
  appStore.fetchConfig()
})
</script>

<style scoped>
.app-layout {
  display: flex;
  height: 100vh;
  overflow: hidden;
}

.sidebar {
  width: 240px;
  background: #fff;
  transition: width 0.3s;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  border-right: 1px solid #E2E8F0;
  z-index: 10;
}

.sidebar.collapsed {
  width: 64px;
}

.logo {
  height: 60px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-bottom: 1px solid #E2E8F0;
}

.logo-text {
  font-size: 20px;
  font-weight: bold;
  color: #6366F1;
  margin-left: 6px;
}

.logo-img {
  width: 28px;
  height: 28px;
  object-fit: contain;
}

.logo-img-small {
  width: 24px;
  height: 24px;
  object-fit: contain;
}

.main-container {
  flex: 1;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  background: #F8FAFC;
}

.main-content {
  flex: 1;
  padding: 24px;
  overflow-y: auto;
}

.footer {
  text-align: center;
  padding: 12px 24px;
  font-size: 12px;
  color: #94A3B8;
  background: #fff;
  border-top: 1px solid #E2E8F0;
  display: flex;
  justify-content: center;
  gap: 16px;
}

.footer a {
  color: #94A3B8;
  text-decoration: none;
}

.footer a:hover {
  color: #6366F1;
}
</style>
