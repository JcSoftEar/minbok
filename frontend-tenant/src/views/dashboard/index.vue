<template>
  <div class="dashboard">
    <div class="welcome-card card">
      <h2>欢迎回来，{{ authStore.userInfo?.realName || authStore.userInfo?.username }}</h2>
      <p>{{ authStore.tenantName }} · 今天也是充满活力的一天！</p>
    </div>

    <el-row :gutter="20" class="stats-row">
      <el-col :span="6" v-for="stat in stats" :key="stat.label">
        <div class="stat-card card" :class="stat.bgClass">
          <div class="stat-icon">{{ stat.icon }}</div>
          <div class="stat-value" :style="{ color: stat.textColor }">{{ stat.value }}</div>
          <div class="stat-label" :style="{ color: stat.textColor, opacity: 0.8 }">{{ stat.label }}</div>
        </div>
      </el-col>
    </el-row>

    <el-row :gutter="20">
      <el-col :span="12">
        <div class="card">
          <h3 class="card-title">快捷操作</h3>
          <div class="quick-actions">
            <el-button type="primary" @click="$router.push('/app/tenant/reservations')">
              📋 预约管理
            </el-button>
            <el-button @click="$router.push('/app/tenant/services/items')">
              💇 服务项目
            </el-button>
            <el-button @click="$router.push('/app/tenant/stores')">
              🏪 门店管理
            </el-button>
            <el-button @click="$router.push('/app/tenant/customers')">
              👥 客户管理
            </el-button>
          </div>
        </div>
      </el-col>
      <el-col :span="12">
        <div class="card">
          <h3 class="card-title">系统信息</h3>
          <el-descriptions :column="1" border size="small">
            <el-descriptions-item label="系统名称">敏约 MinBok</el-descriptions-item>
            <el-descriptions-item label="系统版本">v1.0.0</el-descriptions-item>
            <el-descriptions-item label="店铺">{{ authStore.tenantName }}</el-descriptions-item>
          </el-descriptions>
        </div>
      </el-col>
    </el-row>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useAuthStore } from '../../stores/auth'

const authStore = useAuthStore()

const stats = ref([
  { label: '今日预约', value: '0', icon: '📋', bgClass: 'stat-bg-blue', textColor: '#1E40AF' },
  { label: '待确认', value: '0', icon: '⏳', bgClass: 'stat-bg-yellow', textColor: '#92400E' },
  { label: '本月客户', value: '0', icon: '👥', bgClass: 'stat-bg-green', textColor: '#065F46' },
  { label: '本月营收', value: '¥0', icon: '💰', bgClass: 'stat-bg-purple', textColor: '#5B21B6' }
])
</script>

<style scoped>
.dashboard {
  padding: 0;
}
.welcome-card {
  margin-bottom: 20px;
  background: linear-gradient(135deg, #6366F1, #8B5CF6);
  color: white;
}
.welcome-card h2 { font-size: 22px; margin-bottom: 8px; color: white; }
.welcome-card p { color: rgba(255,255,255,0.8); }
.stats-row { margin-bottom: 20px; }
.stat-card {
  text-align: center;
  padding: 20px;
  border: none !important;
  border-radius: 12px;
  transition: transform 0.2s;
}
.stat-card:hover { transform: translateY(-2px); }
.stat-icon { font-size: 28px; margin-bottom: 8px; }
.stat-value { font-size: 28px; font-weight: 700; margin-bottom: 4px; }
.stat-label { font-size: 13px; }
.stat-bg-blue { background: #EFF6FF; }
.stat-bg-yellow { background: #FFFBEB; }
.stat-bg-green { background: #ECFDF5; }
.stat-bg-purple { background: #F5F3FF; }
.card { background: white; border-radius: 12px; padding: 20px; box-shadow: 0 1px 3px rgba(0,0,0,0.04); }
.card-title { font-size: 16px; font-weight: 600; color: #1E293B; margin-bottom: 16px; }
.quick-actions { display: flex; gap: 12px; flex-wrap: wrap; }
.quick-actions .el-button { flex: 1; min-width: 120px; height: 44px; }
</style>
