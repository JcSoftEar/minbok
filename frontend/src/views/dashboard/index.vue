<template>
  <div class="dashboard">
    <!-- Welcome Banner -->
    <div class="welcome-banner">
      <div class="welcome-left">
        <div class="welcome-avatar">
          <el-avatar :size="48">{{ userInitial }}</el-avatar>
        </div>
        <div class="welcome-text">
          <h2>{{ greeting }}，{{ userName }}！</h2>
          <p>今天是 {{ todayDate }}，祝您工作愉快。</p>
        </div>
      </div>
      <div class="welcome-right">
        <div class="welcome-stat">
          <div class="ws-icon" style="background: #e0f2fe"><el-icon><TrendCharts /></el-icon></div>
          <div class="ws-content">
            <div class="ws-value">{{ formattedNumber(dashboardData?.tenants?.total ?? 0) }}</div>
            <div class="ws-label">总租户</div>
          </div>
        </div>
        <div class="welcome-stat">
          <div class="ws-icon" style="background: #fef3c7"><el-icon><Coin /></el-icon></div>
          <div class="ws-content">
            <div class="ws-value">{{ formatMoney(dashboardData?.revenue?.total ?? 0) }}</div>
            <div class="ws-label">平台营收</div>
          </div>
        </div>
        <div class="welcome-stat">
          <div class="ws-icon" style="background: #dcfce7"><el-icon><CircleCheck /></el-icon></div>
          <div class="ws-content">
            <div class="ws-value">{{ formattedNumber(dashboardData?.tenants?.active ?? 0) }}</div>
            <div class="ws-label">活跃租户</div>
          </div>
        </div>
      </div>
    </div>

    <!-- Main Grid -->
    <el-row :gutter="20" class="main-grid">
      <!-- Left Column (70%) -->
      <el-col :lg="17" :md="24">
        <!-- Top Stats -->
        <el-row :gutter="16" class="stats-row">
          <el-col :span="6" v-for="stat in statCards" :key="stat.label">
            <div class="stat-card" :style="{ borderTop: `3px solid ${stat.color}` }">
              <div class="stat-top">
                <div class="stat-label">{{ stat.label }}</div>
                <el-tag :type="stat.trend > 0 ? 'success' : 'danger'" size="small">
                  {{ stat.trend > 0 ? '+' : '' }}{{ stat.trend }}%
                </el-tag>
              </div>
              <div class="stat-value">{{ stat.formatter(stat.value) }}</div>
              <div class="stat-icon" :style="{ background: stat.bg }">
                <el-icon :color="stat.color"><component :is="stat.icon" /></el-icon>
              </div>
            </div>
          </el-col>
        </el-row>

        <!-- Charts Row -->
        <el-row :gutter="16" class="charts-row">
          <el-col :span="14">
            <div class="card">
              <div class="card-header">
                <h3 class="card-title">营收趋势</h3>
                <el-radio-group v-model="revenuePeriod" size="small">
                  <el-radio-button value="7">近7天</el-radio-button>
                  <el-radio-button value="30">近30天</el-radio-button>
                  <el-radio-button value="90">近90天</el-radio-button>
                </el-radio-group>
              </div>
              <div ref="revenueChartRef" class="chart-holder"></div>
            </div>
          </el-col>
          <el-col :span="10">
            <div class="card">
              <div class="card-header">
                <h3 class="card-title">服务类型分布</h3>
              </div>
              <div ref="serviceChartRef" class="chart-holder pie-holder"></div>
            </div>
          </el-col>
        </el-row>

        <!-- Tenant Growth Chart -->
        <div class="card">
          <div class="card-header">
            <h3 class="card-title">租户增长</h3>
            <el-radio-group v-model="tenantPeriod" size="small">
              <el-radio-button value="month">按月</el-radio-button>
              <el-radio-button value="week">按周</el-radio-button>
            </el-radio-group>
          </div>
          <div ref="tenantChartRef" class="chart-holder"></div>
        </div>
      </el-col>

      <!-- Right Column (30%) -->
      <el-col :lg="7" :md="24">
        <!-- Quick Actions -->
        <div class="card">
          <div class="card-header">
            <h3 class="card-title">快捷操作</h3>
          </div>
          <div class="quick-actions">
            <div class="qa-item" @click="$router.push('/system/tenants')">
              <div class="qa-icon" style="background: #dbeafe"><el-icon color="#2563eb"><OfficeBuilding /></el-icon></div>
              <span>租户管理</span>
            </div>
            <div class="qa-item" @click="$router.push('/system/tenant-approval')">
              <div class="qa-icon" style="background: #fef3c7"><el-icon color="#d97706"><CircleCheck /></el-icon></div>
              <span>租户审核</span>
            </div>
            <div class="qa-item" @click="$router.push('/system/tenants')">
              <div class="qa-icon" style="background: #dcfce7"><el-icon color="#16a34a"><UserFilled /></el-icon></div>
              <span>用户管理</span>
            </div>
            <div class="qa-item" @click="$router.push('/system/packages')">
              <div class="qa-icon" style="background: #fce7f3"><el-icon color="#db2777"><Box /></el-icon></div>
              <span>套餐管理</span>
            </div>
            <div class="qa-item" @click="$router.push('/system/config')">
              <div class="qa-icon" style="background: #ede9fe"><el-icon color="#7c3aed"><Setting /></el-icon></div>
              <span>系统配置</span>
            </div>
            <div class="qa-item" @click="$router.push('/profile')">
              <div class="qa-icon" style="background: #f3e8ff"><el-icon color="#8b5cf6"><User /></el-icon></div>
              <span>个人中心</span>
            </div>
          </div>
        </div>

        <!-- Recent Tenants -->
        <div class="card">
          <div class="card-header">
            <h3 class="card-title">最近注册</h3>
            <el-link type="primary" :underline="false">查看全部</el-link>
          </div>
          <div class="recent-list" v-loading="loading">
            <div class="recent-item" v-for="tenant in recentTenants" :key="tenant.id">
              <div class="recent-avatar">
                <el-avatar :size="36">{{ tenant.tenantName[0] }}</el-avatar>
              </div>
              <div class="recent-info">
                <div class="recent-name">{{ tenant.tenantName }}</div>
                <div class="recent-time">{{ formatDate(tenant.createTime) }}</div>
              </div>
              <div class="recent-status">
                <el-tag :type="tenant.status === 1 ? 'success' : 'warning'" size="small">
                  {{ tenant.status === 1 ? '已启用' : '待审核' }}
                </el-tag>
              </div>
            </div>
            <el-empty v-if="recentTenants.length === 0" description="暂无数据" :image-size="60" />
          </div>
        </div>

        <!-- System Health -->
        <div class="card">
          <div class="card-header">
            <h3 class="card-title">系统状态</h3>
          </div>
          <div class="system-status">
            <div class="ss-item">
              <div class="ss-label">服务器状态</div>
              <div class="ss-value"><el-tag type="success" effect="light">正常</el-tag></div>
            </div>
            <div class="ss-item">
              <div class="ss-label">数据库状态</div>
              <div class="ss-value"><el-tag type="success" effect="light">正常</el-tag></div>
            </div>
            <div class="ss-item">
              <div class="ss-label">今日API请求</div>
              <div class="ss-value ss-number">12,435</div>
            </div>
            <div class="ss-item">
              <div class="ss-label">系统版本</div>
              <div class="ss-value ss-number">v1.0.0</div>
            </div>
          </div>
        </div>

        <!-- Top Tenants (by Activity) -->
        <div class="card">
          <div class="card-header">
            <h3 class="card-title">活跃租户 TOP5</h3>
          </div>
          <div class="top-tenants">
            <div class="tt-item" v-for="(tenant, idx) in topTenants" :key="tenant.id">
              <div class="tt-rank" :class="'rank-' + (idx + 1)">{{ idx + 1 }}</div>
              <div class="tt-name">{{ tenant.tenantName }}</div>
              <div class="tt-count">{{ tenant.activity }} 次</div>
            </div>
          </div>
        </div>
      </el-col>
    </el-row>
  </div>
</template>

<script setup>
import { ref, computed, onMounted, nextTick, onBeforeUnmount, watch } from 'vue'
import { getPlatformDashboard } from '../../api/dashboard'
import { useAuthStore } from '../../stores/auth'
import * as echarts from 'echarts'
import {
  OfficeBuilding, UserFilled, Coin, TrendCharts, Box, Setting, User, CircleCheck
} from '@element-plus/icons-vue'

const authStore = useAuthStore()
const loading = ref(false)
const dashboardData = ref(null)
const revenuePeriod = ref('30')
const tenantPeriod = ref('month')

let revenueChart = null, serviceChart = null, tenantChart = null
const revenueChartRef = ref(null)
const serviceChartRef = ref(null)
const tenantChartRef = ref(null)

// User info
const userName = computed(() => authStore.userInfo?.nickname || authStore.userInfo?.username || '管理员')
const userInitial = computed(() => userName.value[0]?.toUpperCase() || 'A')

// Greeting
const greeting = computed(() => {
  const hour = new Date().getHours()
  if (hour < 6) return '深夜好'
  if (hour < 9) return '早上好'
  if (hour < 12) return '上午好'
  if (hour < 14) return '中午好'
  if (hour < 18) return '下午好'
  return '晚上好'
})

const todayDate = computed(() => {
  const d = new Date()
  return `${d.getFullYear()}年${d.getMonth() + 1}月${d.getDate()}日 星期${['日', '一', '二', '三', '四', '五', '六'][d.getDay()]}`
})

// Formatters
function formattedNumber(num) {
  return num.toLocaleString()
}
function formatMoney(num) {
  return '¥' + num.toLocaleString('zh-CN', { minimumFractionDigits: 0, maximumFractionDigits: 0 })
}
function formatDate(dateStr) {
  if (!dateStr) return ''
  const d = new Date(dateStr)
  const month = (d.getMonth() + 1).toString().padStart(2, '0')
  const day = d.getDate().toString().padStart(2, '0')
  const h = d.getHours().toString().padStart(2, '0')
  const m = d.getMinutes().toString().padStart(2, '0')
  return `${month}-${day} ${h}:${m}`
}

// Stats cards
const statCards = computed(() => [
  {
    label: '租户总数',
    value: dashboardData.value?.tenants?.total ?? 0,
    formatter: formattedNumber,
    trend: 12.5,
    color: '#2563eb',
    bg: '#dbeafe',
    icon: 'OfficeBuilding'
  },
  {
    label: '活跃租户',
    value: dashboardData.value?.tenants?.active ?? 0,
    formatter: formattedNumber,
    trend: 8.3,
    color: '#16a34a',
    bg: '#dcfce7',
    icon: 'CircleCheck'
  },
  {
    label: '本月营收',
    value: dashboardData.value?.revenue?.monthRevenue ?? 0,
    formatter: formatMoney,
    trend: 23.6,
    color: '#d97706',
    bg: '#fef3c7',
    icon: 'Coin'
  },
  {
    label: '本月新增',
    value: dashboardData.value?.tenants?.newThisMonth ?? 0,
    formatter: formattedNumber,
    trend: 18.2,
    color: '#7c3aed',
    bg: '#ede9fe',
    icon: 'UserFilled'
  }
])

// Recent tenants
// Mock fallback — 无真实数据时演示，后续替换为 API 返回
const recentTenants = computed(() => {
  const real = dashboardData.value?.recentTenants ?? []
  return real.length > 0 ? real : [
    { id: 1, tenantName: '美之约美容院', createTime: new Date().toISOString(), status: 1 },
    { id: 2, tenantName: '瑜伽时光馆', createTime: new Date().toISOString(), status: 0 },
    { id: 3, tenantName: '丝念理发店', createTime: new Date().toISOString(), status: 1 },
    { id: 4, tenantName: '康体养生馆', createTime: new Date().toISOString(), status: 1 },
    { id: 5, tenantName: '美甲小屋', createTime: new Date().toISOString(), status: 0 }
  ]
})

// Top tenants mock — 无真实数据时展示，后续替换为 API 数据
const topTenants = computed(() => [
  { id: 1, tenantName: '美之约美容院', activity: 1452 },
  { id: 2, tenantName: '丝念理发店', activity: 1134 },
  { id: 3, tenantName: '瑜伽时光馆', activity: 987 },
  { id: 4, tenantName: '康体养生馆', activity: 856 },
  { id: 5, tenantName: '美甲小屋', activity: 645 }
])

// Fetch data
async function fetchDashboard() {
  loading.value = true
  try {
    const res = await getPlatformDashboard()
    dashboardData.value = res.data
    await nextTick()
    renderCharts()
  } catch {
    // Fallback to demo
    await nextTick()
    renderCharts()
  } finally {
    loading.value = false
  }
}

// Charts
function renderCharts() {
  // Revenue trend
  if (revenueChartRef.value) {
    if (!revenueChart) revenueChart = echarts.init(revenueChartRef.value)
    // Mock data — 后续替换为 API 返回的营收趋势数据
    const dates = []
    const values = []
    const count = parseInt(revenuePeriod.value)
    for (let i = count - 1; i >= 0; i--) {
      const d = new Date()
      d.setDate(d.getDate() - i)
      dates.push(`${d.getMonth() + 1}/${d.getDate()}`)
      values.push(Math.round(5000 + Math.random() * 10000))
    }
    revenueChart.setOption({
      tooltip: { trigger: 'axis', backgroundColor: '#fff', borderColor: '#e5e7eb', textStyle: { color: '#374151' } },
      grid: { left: 60, right: 20, top: 30, bottom: 40 },
      xAxis: { type: 'category', data: dates, axisLine: { show: false }, axisTick: { show: false }, axisLabel: { color: '#9ca3af' } },
      yAxis: { type: 'value', splitLine: { lineStyle: { color: '#f3f4f6' } }, axisLabel: { color: '#9ca3af' } },
      series: [{
        type: 'line',
        smooth: true,
        data: values,
        areaStyle: { color: { type: 'linear', x: 0, y: 0, x2: 0, y2: 1, colorStops: [{ offset: 0, color: 'rgba(37,99,235,0.2)' }, { offset: 1, color: 'rgba(37,99,235,0)' }] } },
        itemStyle: { color: '#2563eb' },
        lineStyle: { width: 2 }
      }]
    }, true)
  }

  // Service pie
  if (serviceChartRef.value) {
    if (!serviceChart) serviceChart = echarts.init(serviceChartRef.value)
    // Mock data — 后续替换为 API 返回的服务类型分布数据
    serviceChart.setOption({
      tooltip: { trigger: 'item', backgroundColor: '#fff', borderColor: '#e5e7eb', textStyle: { color: '#374151' } },
      legend: { bottom: '0', left: 'center', itemGap: 16, icon: 'circle', textStyle: { color: '#6b7280' } },
      series: [{
        type: 'pie',
        radius: ['0%', '60%'],
        center: ['50%', '45%'],
        data: [
          { value: 35, name: '美容服务', itemStyle: { color: '#6366f1' } },
          { value: 25, name: '美发造型', itemStyle: { color: '#22c55e' } },
          { value: 20, name: '瑜伽健身', itemStyle: { color: '#f59e0b' } },
          { value: 15, name: '养生按摩', itemStyle: { color: '#ef4444' } },
          { value: 5, name: '其他', itemStyle: { color: '#94a3b8' } }
        ],
        label: { show: false }
      }]
    }, true)
  }

  // Tenant growth
  if (tenantChartRef.value) {
    if (!tenantChart) tenantChart = echarts.init(tenantChartRef.value)
    // Mock data — 后续替换为 API 返回的租户增长数据
    const isMonth = tenantPeriod.value === 'month'
    const labels = isMonth
      ? ['1月', '2月', '3月', '4月', '5月', '6月', '7月', '8月', '9月', '10月', '11月', '12月']
      : ['W1', 'W2', 'W3', 'W4', 'W5', 'W6', 'W7', 'W8', 'W9', 'W10', 'W11', 'W12']
    const data1 = [20, 35, 45, 52, 68, 75, 82, 90, 105, 120, 135, 150]
    const data2 = [5, 8, 12, 15, 18, 22, 25, 28, 32, 38, 42, 50]

    tenantChart.setOption({
      tooltip: { trigger: 'axis', backgroundColor: '#fff', borderColor: '#e5e7eb', textStyle: { color: '#374151' } },
      legend: { top: '0', right: '10', itemGap: 16, textStyle: { color: '#6b7280' } },
      grid: { left: 60, right: 20, top: 40, bottom: 40 },
      xAxis: { type: 'category', data: labels, axisLine: { show: false }, axisTick: { show: false }, axisLabel: { color: '#9ca3af' } },
      yAxis: { type: 'value', splitLine: { lineStyle: { color: '#f3f4f6' } }, axisLabel: { color: '#9ca3af' } },
      series: [
        {
          name: '新增租户',
          type: 'bar',
          data: data1,
          barWidth: '30%',
          itemStyle: { color: '#6366f1', borderRadius: [4, 4, 0, 0] }
        },
        {
          name: '活跃租户',
          type: 'line',
          smooth: true,
          data: data2,
          itemStyle: { color: '#22c55e' },
          lineStyle: { width: 2 }
        }
      ]
    }, true)
  }
}

function handleResize() {
  revenueChart?.resize()
  serviceChart?.resize()
  tenantChart?.resize()
}

watch([revenuePeriod, tenantPeriod], () => {
  renderCharts()
})

onMounted(() => {
  fetchDashboard()
  window.addEventListener('resize', handleResize)
})

onBeforeUnmount(() => {
  window.removeEventListener('resize', handleResize)
  revenueChart?.dispose()
  serviceChart?.dispose()
  tenantChart?.dispose()
})
</script>

<style scoped>
.dashboard {
  padding: 0;
}

/* ===== Welcome Banner ===== */
.welcome-banner {
  background: linear-gradient(135deg, #1e3a8a 0%, #3b82f6 100%);
  border-radius: 16px;
  padding: 24px 28px;
  margin-bottom: 20px;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.welcome-left {
  display: flex;
  align-items: center;
  gap: 16px;
}

.welcome-avatar {
  flex-shrink: 0;
}

.welcome-text h2 {
  font-size: 20px;
  font-weight: 700;
  color: #fff;
  margin: 0 0 4px;
}

.welcome-text p {
  font-size: 13px;
  color: rgba(255,255,255,0.7);
  margin: 0;
}

.welcome-right {
  display: flex;
  gap: 16px;
}

.welcome-stat {
  background: rgba(255,255,255,0.15);
  border-radius: 12px;
  padding: 12px 16px;
  display: flex;
  align-items: center;
  gap: 10px;
}

.ws-icon {
  width: 36px;
  height: 36px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.ws-value {
  font-size: 16px;
  font-weight: 700;
  color: #fff;
  line-height: 1.2;
}

.ws-label {
  font-size: 11px;
  color: rgba(255,255,255,0.7);
}

/* ===== Main Grid ===== */
.main-grid {
}

/* ===== Stats Cards ===== */
.stats-row {
  margin-bottom: 20px;
}

.stat-card {
  background: #fff;
  border-radius: 14px;
  padding: 20px;
  position: relative;
  box-shadow: 0 2px 4px rgba(0,0,0,0.02);
}

.stat-top {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 8px;
}

.stat-label {
  font-size: 13px;
  color: #9ca3af;
}

.stat-value {
  font-size: 24px;
  font-weight: 700;
  color: #111827;
  line-height: 1.2;
}

.stat-icon {
  position: absolute;
  bottom: 16px;
  right: 16px;
  width: 40px;
  height: 40px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
}

/* ===== Cards ===== */
.card {
  background: #fff;
  border-radius: 14px;
  padding: 20px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.02);
  border: 1px solid #f1f1f1;
  margin-bottom: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 16px;
}

.card-title {
  font-size: 15px;
  font-weight: 600;
  color: #111827;
  margin: 0;
}

/* ===== Charts ===== */
.chart-holder {
  height: 240px;
  width: 100%;
}

.pie-holder {
  height: 260px;
}

/* ===== Quick Actions ===== */
.quick-actions {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 10px;
}

.qa-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8px;
  padding: 14px 10px;
  border-radius: 10px;
  cursor: pointer;
  transition: all 0.2s;
  background: #f9fafb;
  border: 1px solid #f3f4f6;
}

.qa-item:hover {
  background: #eff6ff;
  border-color: #dbeafe;
  transform: translateY(-2px);
}

.qa-icon {
  width: 36px;
  height: 36px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.qa-item span {
  font-size: 12px;
  color: #4b5563;
  text-align: center;
}

/* ===== Recent List ===== */
.recent-list {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.recent-item {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 8px;
  border-radius: 8px;
  transition: background 0.2s;
}

.recent-item:hover {
  background: #f9fafb;
}

.recent-info {
  flex: 1;
}

.recent-name {
  font-size: 13px;
  font-weight: 500;
  color: #111827;
}

.recent-time {
  font-size: 11px;
  color: #9ca3af;
}

/* ===== System Status ===== */
.system-status {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.ss-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.ss-label {
  font-size: 13px;
  color: #6b7280;
}

.ss-number {
  font-size: 14px;
  font-weight: 600;
  color: #111827;
}

/* ===== Top Tenants ===== */
.top-tenants {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.tt-item {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 6px 0;
}

.tt-rank {
  width: 24px;
  height: 24px;
  border-radius: 6px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 12px;
  font-weight: 700;
  color: #fff;
}

.tt-rank.rank-1 { background: #fbbf24; }
.tt-rank.rank-2 { background: #9ca3af; }
.tt-rank.rank-3 { background: #d97706; }
.tt-rank.rank-4, .tt-rank.rank-5 { background: #e5e7eb; color: #6b7280; }

.tt-name {
  flex: 1;
  font-size: 13px;
  color: #111827;
}

.tt-count {
  font-size: 13px;
  font-weight: 600;
  color: #6366f1;
}
</style>