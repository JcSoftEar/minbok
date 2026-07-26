<template>
  <div class="navbar">
    <div class="navbar-left">
      <el-icon class="collapse-btn" @click="appStore.toggleSidebar">
        <Fold v-if="!appStore.sidebarCollapsed" />
        <Expand v-else />
      </el-icon>
      <span class="greeting">您好，{{ authStore.userInfo?.realName || authStore.userInfo?.username }}，{{ greeting }}</span>
    </div>
    <div class="navbar-right">
      <el-dropdown trigger="click">
        <div class="user-info">
          <el-avatar :size="32" icon="UserFilled" />
          <span class="username">{{ authStore.userInfo?.realName || authStore.userInfo?.username }}</span>
        </div>
        <template #dropdown>
          <el-dropdown-menu>
            <el-dropdown-item disabled>
              <span style="color:#64748B">套餐：{{ authStore.packageName || '免费版' }}</span>
            </el-dropdown-item>
            <el-dropdown-item divided @click="goProfile">个人中心</el-dropdown-item>
            <el-dropdown-item @click="handleLogout">退出登录</el-dropdown-item>
          </el-dropdown-menu>
        </template>
      </el-dropdown>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { useAppStore } from '../stores/app'

const router = useRouter()
const authStore = useAuthStore()
const appStore = useAppStore()

const greeting = ref('')
let timer = null

function updateGreeting() {
  const now = new Date()
  const year = now.getFullYear()
  const month = now.getMonth() + 1
  const day = now.getDate()
  const weekdays = ['日', '一', '二', '三', '四', '五', '六']
  const weekday = weekdays[now.getDay()]
  const hours = String(now.getHours()).padStart(2, '0')
  const minutes = String(now.getMinutes()).padStart(2, '0')
  const seconds = String(now.getSeconds()).padStart(2, '0')

  let timeGreeting = ''
  const hour = now.getHours()
  if (hour < 6) timeGreeting = '凌晨好'
  else if (hour < 9) timeGreeting = '早上好'
  else if (hour < 12) timeGreeting = '上午好'
  else if (hour < 14) timeGreeting = '中午好'
  else if (hour < 18) timeGreeting = '下午好'
  else if (hour < 22) timeGreeting = '晚上好'
  else timeGreeting = '夜深了'

  greeting.value = `${timeGreeting}，今天是${year}年${month}月${day}日 星期${weekday}，现在是${hours}:${minutes}:${seconds}`
}

onMounted(() => {
  updateGreeting()
  timer = setInterval(updateGreeting, 1000)
})

onUnmounted(() => {
  if (timer) clearInterval(timer)
})

function goProfile() {
  router.push('/app/profile')
}

async function handleLogout() {
  await authStore.logout()
  router.push('/login')
}
</script>

<style scoped>
.navbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 64px;
  padding: 0 24px;
  background: #fff;
  border-bottom: 1px solid #E2E8F0;
  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.04);
}
.navbar-left {
  display: flex;
  align-items: center;
  gap: 12px;
}
.collapse-btn {
  font-size: 20px;
  cursor: pointer;
  color: #64748B;
}
.greeting {
  font-size: 14px;
  color: #64748B;
}
.navbar-right {
  display: flex;
  align-items: center;
}
.user-info {
  display: flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
}
.username {
  font-size: 14px;
  color: #1E293B;
}
</style>
