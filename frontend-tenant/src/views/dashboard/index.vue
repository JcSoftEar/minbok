<template>
  <div class="dashboard">
    <!-- 欢迎 -->
    <div class="welcome-card card">
      <div class="welcome-left">
        <h2>欢迎回来，{{ authStore.userInfo?.realName || authStore.userInfo?.username }}</h2>
        <p>{{ authStore.tenantName }} · {{ authStore.packageName || '免费版' }} · 今天也是充满活力的一天！</p>
      </div>
      <div class="welcome-date">{{ today }}</div>
    </div>

    <!-- 今日概览 -->
    <div class="section-title">今日概览</div>
    <el-row :gutter="16" class="stats-row">
      <el-col :span="6" v-for="stat in todayStats" :key="stat.label">
        <div class="stat-card card" :style="{ borderLeft: `4px solid ${stat.color}` }">
          <div class="stat-header">
            <span class="stat-icon">{{ stat.icon }}</span>
            <span class="stat-label">{{ stat.label }}</span>
          </div>
          <div class="stat-value" :style="{ color: stat.color }">{{ stat.value }}</div>
        </div>
      </el-col>
    </el-row>

    <!-- 本月数据 -->
    <div class="section-title">本月数据</div>
    <el-row :gutter="16" class="stats-row">
      <el-col :span="6" v-for="stat in monthStats" :key="stat.label">
        <div class="stat-card card" :style="{ borderLeft: `4px solid ${stat.color}` }">
          <div class="stat-header">
            <span class="stat-icon">{{ stat.icon }}</span>
            <span class="stat-label">{{ stat.label }}</span>
          </div>
          <div class="stat-value" :style="{ color: stat.color }">{{ stat.value }}</div>
        </div>
      </el-col>
    </el-row>

    <!-- 图表区 -->
    <el-row :gutter="16" class="chart-row">
      <el-col :span="12">
        <div class="card chart-card">
          <h3 class="card-title">📅 近7天预约趋势</h3>
          <div ref="lineChartRef" class="chart-container"></div>
        </div>
      </el-col>
      <el-col :span="12">
        <div class="card chart-card">
          <h3 class="card-title">💇 服务项目分布</h3>
          <div ref="pieChartRef" class="chart-container"></div>
        </div>
      </el-col>
    </el-row>

    <!-- 最近预约 + 快捷操作 -->
    <el-row :gutter="16">
      <el-col :span="14">
        <div class="card">
          <h3 class="card-title">📋 最近预约</h3>
          <el-table :data="recentReservations" size="small" stripe>
            <el-table-column prop="customerName" label="客户" width="100" />
            <el-table-column prop="serviceName" label="服务" />
            <el-table-column prop="time" label="时间" width="80" />
            <el-table-column label="状态" width="80">
              <template #default="{ row }">
                <el-tag :type="row.statusType" size="small">{{ row.statusText }}</el-tag>
              </template>
            </el-table-column>
          </el-table>
          <div v-if="!recentReservations.length" class="empty-tip">暂无预约记录</div>
        </div>
      </el-col>
      <el-col :span="10">
        <div class="card">
          <h3 class="card-title">⚡ 快捷操作</h3>
          <div class="quick-actions">
            <div class="action-item qr-action" @click="qrVisible = true">
              <span class="action-icon">📱</span>
              <span class="action-label">预约二维码</span>
            </div>
            <div v-for="action in quickActions" :key="action.label" class="action-item" @click="$router.push(action.path)">
              <span class="action-icon">{{ action.icon }}</span>
              <span class="action-label">{{ action.label }}</span>
            </div>
          </div>
        </div>
      </el-col>
    </el-row>

    <!-- 预约二维码弹窗 -->
    <QrCodeDialog v-model="qrVisible" :tenant-id="authStore.userInfo?.tenantId" :tenant-name="authStore.tenantName" />
  </div>
</template>

<script setup>
import { ref, onMounted, computed, nextTick } from 'vue'
import { useAuthStore } from '../../stores/auth'
import QrCodeDialog from '../../components/QrCodeDialog.vue'
import * as echarts from 'echarts'

const authStore = useAuthStore()
const lineChartRef = ref(null)
const pieChartRef = ref(null)

const qrVisible = ref(false)

const today = computed(() => {
  const d = new Date()
  const weekdays = ['日', '一', '二', '三', '四', '五', '六']
  return `${d.getFullYear()}年${d.getMonth() + 1}月${d.getDate()}日 星期${weekdays[d.getDay()]}`
})

// 今日数据（后续从API获取）
const todayStats = ref([
  { label: '今日预约', value: '0', icon: '📋', color: '#3B82F6' },
  { label: '待确认', value: '0', icon: '⏳', color: '#F59E0B' },
  { label: '今日完成', value: '0', icon: '✅', color: '#10B981' },
  { label: '今日营收', value: '¥0', icon: '💰', color: '#EF4444' }
])

// 本月数据
const monthStats = ref([
  { label: '本月预约', value: '0', icon: '📊', color: '#3B82F6' },
  { label: '本月客户', value: '0', icon: '👥', color: '#06B6D4' },
  { label: '本月营收', value: '¥0', icon: '💵', color: '#10B981' },
  { label: '回头客', value: '0', icon: '🔄', color: '#60A5FA' }
])

// 最近预约
const recentReservations = ref([])

// 根据套餐生成快捷操作
const quickActions = computed(() => {
  const perms = authStore.permissions || []
  const features = authStore.userInfo?.features || []
  const actions = []

  // 基础功能 - 所有套餐都有
  actions.push({ icon: '📋', label: '预约管理', path: '/app/tenant/reservations' })
  actions.push({ icon: '💇', label: '服务项目', path: '/app/tenant/services/items' })
  actions.push({ icon: '🏪', label: '门店管理', path: '/app/tenant/stores' })

  // 员工相关
  if (features.includes('feature:scheduling') || perms.includes('staff:view')) {
    actions.push({ icon: '👤', label: '员工管理', path: '/app/tenant/services/staff' })
    actions.push({ icon: '📅', label: '排班管理', path: '/app/tenant/services/schedule' })
  }

  // 客户相关
  if (perms.includes('customer:view')) {
    actions.push({ icon: '👥', label: '客户管理', path: '/app/tenant/customers' })
  }

  // 会员相关
  if (features.includes('feature:member')) {
    actions.push({ icon: '💳', label: '会员管理', path: '/app/tenant/members' })
  }

  // 设置
  if (perms.includes('settings:view')) {
    actions.push({ icon: '⚙️', label: '系统设置', path: '/app/tenant/settings' })
  }

  return actions
})

// 初始化图表
function initCharts() {
  // 折线图 - 近7天预约趋势
  if (lineChartRef.value) {
    const lineChart = echarts.init(lineChartRef.value)
    const days = []
    const counts = []
    for (let i = 6; i >= 0; i--) {
      const d = new Date()
      d.setDate(d.getDate() - i)
      days.push(`${d.getMonth() + 1}/${d.getDate()}`)
      counts.push(0) // 后续从API获取
    }
    lineChart.setOption({
      tooltip: { trigger: 'axis' },
      grid: { top: 20, right: 20, bottom: 30, left: 40 },
      xAxis: { type: 'category', data: days, axisLine: { lineStyle: { color: '#E2E8F0' } }, axisLabel: { color: '#64748B' } },
      yAxis: { type: 'value', axisLine: { show: false }, splitLine: { lineStyle: { color: '#F1F5F9' } }, axisLabel: { color: '#64748B' } },
      series: [{
        type: 'line', data: counts, smooth: true,
        lineStyle: { color: '#3B82F6', width: 3 },
        areaStyle: { color: new echarts.graphic.LinearGradient(0, 0, 0, 1, [{ offset: 0, color: 'rgba(59,130,246,0.3)' }, { offset: 1, color: 'rgba(59,130,246,0.02)' }]) },
        itemStyle: { color: '#3B82F6' }
      }]
    })
    window.addEventListener('resize', () => lineChart.resize())
  }

  // 饼图 - 服务项目分布
  if (pieChartRef.value) {
    const pieChart = echarts.init(pieChartRef.value)
    pieChart.setOption({
      tooltip: { trigger: 'item', formatter: '{b}: {c} ({d}%)' },
      legend: { orient: 'vertical', right: 10, top: 'center', textStyle: { color: '#64748B', fontSize: 12 } },
      series: [{
        type: 'pie', radius: ['40%', '70%'], center: ['40%', '50%'],
        label: { show: false },
        emphasis: { label: { show: true, fontSize: 14, fontWeight: 'bold' } },
        data: [{ value: 0, name: '暂无数据', itemStyle: { color: '#E2E8F0' } }]
      }]
    })
    window.addEventListener('resize', () => pieChart.resize())
  }
}

onMounted(() => {
  nextTick(() => initCharts())
})
</script>

<style scoped>
.dashboard { padding: 0; }
.card { background: white; border-radius: 12px; padding: 20px; box-shadow: 0 1px 3px rgba(0,0,0,0.04); margin-bottom: 16px; }
.card-title { font-size: 15px; font-weight: 600; color: #1E293B; margin: 0 0 14px; }
.section-title { font-size: 14px; font-weight: 600; color: #64748B; margin-bottom: 10px; text-transform: uppercase; letter-spacing: 0.5px; }

/* 欢迎 */
.welcome-card { display: flex; justify-content: space-between; align-items: center; background: linear-gradient(135deg, #3B82F6, #60A5FA); color: white; }
.welcome-card h2 { font-size: 20px; margin: 0 0 6px; color: white; }
.welcome-card p { color: rgba(255,255,255,0.8); margin: 0; font-size: 13px; }
.welcome-date { font-size: 13px; color: rgba(255,255,255,0.7); }

/* 统计卡片 */
.stat-card { padding: 16px 20px; transition: transform 0.2s; }
.stat-card:hover { transform: translateY(-2px); }
.stat-header { display: flex; align-items: center; gap: 8px; margin-bottom: 8px; }
.stat-icon { font-size: 18px; }
.stat-label { font-size: 13px; color: #64748B; }
.stat-value { font-size: 26px; font-weight: 700; }

/* 图表 */
.chart-card { padding: 16px 20px; }
.chart-container { height: 260px; }

/* 最近预约 */
.empty-tip { text-align: center; color: #94A3B8; padding: 30px 0; font-size: 13px; }

/* 快捷操作 */
.quick-actions { display: grid; grid-template-columns: repeat(3, 1fr); gap: 12px; }
.action-item {
  display: flex; flex-direction: column; align-items: center; justify-content: center;
  padding: 16px 8px; border: 1px solid #E2E8F0; border-radius: 10px;
  cursor: pointer; transition: all 0.2s; text-decoration: none;
}
.action-item:hover { border-color: #3B82F6; background: #EFF6FF; transform: translateY(-2px); }
.action-item.qr-action { border-color: #6366F1; background: #EDE9FE; }
.action-item.qr-action:hover { border-color: #6366F1; background: #DDD6FE; }
.action-item.qr-action .action-label { color: #6366F1; font-weight: 600; }
.action-icon { font-size: 24px; margin-bottom: 6px; }
.action-label { font-size: 12px; color: #475569; font-weight: 500; }
</style>
