<template>
  <div class="dashboard">
    <div class="welcome-card card">
      <h2>欢迎回来，{{ authStore.userInfo?.nickname || authStore.userInfo?.username }}</h2>
      <p>今天也是充满活力的一天！</p>
    </div>

    <el-row :gutter="20" class="stats-row">
      <el-col :span="6" v-for="stat in stats" :key="stat.label">
        <div class="stat-card card" :class="stat.bgClass">
          <div class="stat-value" :style="{ color: stat.textColor }">{{ stat.value }}</div>
          <div class="stat-label" :style="{ color: stat.textColor, opacity: 0.8 }">{{ stat.label }}</div>
          <div class="stat-trend" v-if="stat.trend">
            <span :style="{ color: stat.trendColor }">{{ stat.trend }}</span>
            <span class="trend-label">比昨天增加</span>
          </div>
        </div>
      </el-col>
    </el-row>

    <el-row :gutter="20">
      <el-col :span="12">
        <div class="card">
          <h3 class="card-title">系统信息</h3>
          <el-descriptions :column="1" border>
            <el-descriptions-item label="系统名称">MinBok</el-descriptions-item>
            <el-descriptions-item label="系统版本">v1.0.0</el-descriptions-item>
            <el-descriptions-item label="后端框架">.NET Core 8</el-descriptions-item>
            <el-descriptions-item label="前端框架">Vue 3 + Element Plus</el-descriptions-item>
            <el-descriptions-item label="数据库">SQLite</el-descriptions-item>
          </el-descriptions>
        </div>
      </el-col>
      <el-col :span="12">
        <div class="card">
          <h3 class="card-title">快捷操作</h3>
          <div class="quick-actions">
            <el-button v-permission="'system:user:query'" @click="$router.push('/system/users')">用户管理</el-button>
            <el-button v-permission="'system:role:query'" @click="$router.push('/system/roles')">角色管理</el-button>
            <el-button v-permission="'system:permission:query'" @click="$router.push('/system/permissions')">权限管理</el-button>
            <el-button @click="$router.push('/profile')">个人中心</el-button>
          </div>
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
  { label: '今日销售额', value: '$1,280', bgClass: 'stat-bg-pink', textColor: '#BE123C', trend: '+12.5%', trendColor: '#E11D48' },
  { label: '总订单数', value: '486', bgClass: 'stat-bg-orange', textColor: '#92400E', trend: '+8.2%', trendColor: '#D97706' },
  { label: '活跃用户', value: '3,682', bgClass: 'stat-bg-green', textColor: '#065F46', trend: '+5.7%', trendColor: '#059669' },
  { label: '新客户', value: '156', bgClass: 'stat-bg-purple', textColor: '#5B21B6', trend: '+18.3%', trendColor: '#7C3AED' }
])
</script>

<style scoped>
.welcome-card {
  margin-bottom: 20px;
}

.welcome-card h2 {
  font-size: 22px;
  margin-bottom: 8px;
  color: #1E293B;
}

.welcome-card p {
  color: #64748B;
}

.stats-row {
  margin-bottom: 20px;
}

.stat-card {
  text-align: center;
  padding: 20px;
  border: none !important;
}

.stat-value {
  font-size: 28px;
  font-weight: 700;
  margin-bottom: 4px;
}

.stat-label {
  font-size: 14px;
}

.stat-trend {
  margin-top: 8px;
  font-size: 12px;
}

.trend-label {
  color: inherit;
  opacity: 0.6;
  margin-left: 4px;
}

.card-title {
  font-size: 16px;
  font-weight: 600;
  margin-bottom: 16px;
  padding-bottom: 12px;
  border-bottom: 1px solid #E2E8F0;
  color: #1E293B;
}

.quick-actions {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
}
</style>
