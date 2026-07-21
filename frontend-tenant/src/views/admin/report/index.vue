<template>
  <div class="report-page">
    <!-- Page Header -->
    <div class="page-header">
      <h1>数据报表</h1>
    </div>

    <!-- Filter Bar -->
    <el-card shadow="never" class="filter-bar">
      <div class="filter-group">
        <label>时间范围</label>
        <el-radio-group v-model="timeRange" size="small">
          <el-radio-button value="today">今日</el-radio-button>
          <el-radio-button value="7days">近7日</el-radio-button>
          <el-radio-button value="30days">近30日</el-radio-button>
          <el-radio-button value="custom">自定义</el-radio-button>
        </el-radio-group>
        <template v-if="timeRange === 'custom'">
          <el-date-picker v-model="dateFrom" type="date" format="YYYY-MM-DD" value-format="YYYY-MM-DD" style="width:140px" />
          <span class="date-sep">至</span>
          <el-date-picker v-model="dateTo" type="date" format="YYYY-MM-DD" value-format="YYYY-MM-DD" style="width:140px" />
        </template>
      </div>
      <div class="filter-group">
        <label>员工</label>
        <el-select v-model="selectedStaff" placeholder="全部员工" clearable style="width:130px">
          <el-option v-for="s in staffList" :key="s.id" :label="s.name" :value="s.id" />
        </el-select>
      </div>
      <div class="filter-group">
        <label>服务项目</label>
        <el-select v-model="selectedService" placeholder="全部项目" clearable style="width:130px">
          <el-option v-for="s in serviceList" :key="s.id" :label="s.name" :value="s.id" />
        </el-select>
      </div>
      <div class="filter-actions">
        <el-button @click="refreshData">刷新</el-button>
        <el-dropdown trigger="click" @command="handleExport">
          <el-button type="primary">
            导出
            <el-icon><ArrowDown /></el-icon>
          </el-button>
          <template #dropdown>
            <el-dropdown-menu>
              <el-dropdown-item command="excel">导出 Excel</el-dropdown-item>
              <el-dropdown-item command="pdf">导出 PDF</el-dropdown-item>
            </el-dropdown-menu>
          </template>
        </el-dropdown>
      </div>
    </el-card>

    <!-- Stat Cards -->
    <el-row :gutter="20" class="stat-cards">
      <el-col :span="6">
        <el-card shadow="never" class="stat-card">
          <div class="stat-card-header">
            <span class="stat-card-title">本月营业额</span>
            <div class="stat-card-icon revenue">¥</div>
          </div>
          <div class="stat-card-value">¥{{ formatNumber(dashboard.revenue?.value || 0) }}</div>
          <span class="stat-card-change" :class="getChangeClass(dashboard.revenue?.change)">
            {{ getChangeArrow(dashboard.revenue?.change) }}{{ dashboard.revenue?.change }}% 同比
          </span>
          <div class="stat-card-footer">较上月同期 ¥{{ formatNumber(dashboard.revenue?.prevValue || 0) }}</div>
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="never" class="stat-card">
          <div class="stat-card-header">
            <span class="stat-card-title">本月预约数</span>
            <div class="stat-card-icon appointments">📅</div>
          </div>
          <div class="stat-card-value">{{ dashboard.appointments?.value || 0 }} <span class="unit">单</span></div>
          <span class="stat-card-change" :class="getChangeClass(dashboard.appointments?.change)">
            {{ getChangeArrow(dashboard.appointments?.change) }}{{ dashboard.appointments?.change }}% 同比
          </span>
          <div class="stat-card-footer">日均 {{ dashboard.appointments?.dailyAvg || 0 }} 单</div>
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="never" class="stat-card">
          <div class="stat-card-header">
            <span class="stat-card-title">新增客户</span>
            <div class="stat-card-icon customers">👤</div>
          </div>
          <div class="stat-card-value">{{ dashboard.newCustomers?.value || 0 }} <span class="unit">人</span></div>
          <div class="stat-card-footer">累计客户 {{ dashboard.newCustomers?.totalCustomers || 0 }} 人</div>
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="never" class="stat-card">
          <div class="stat-card-header">
            <span class="stat-card-title">客户复购率</span>
            <div class="stat-card-icon repurchase">📊</div>
          </div>
          <div class="stat-card-value">{{ dashboard.repurchaseRate?.value || 0 }}<span class="unit">%</span></div>
          <div class="stat-card-footer">行业均值 52%</div>
        </el-card>
      </el-col>
    </el-row>

    <!-- Revenue Trend Chart -->
    <el-card shadow="never" class="chart-card">
      <template #header>
        <div class="chart-header">
          <div>
            <span class="chart-title">营业额趋势</span>
            <span class="chart-subtitle">展示营业额走势变化</span>
          </div>
          <el-radio-group v-model="revenuePeriod" size="small" @change="updateRevenueChart">
            <el-radio-button value="7">近7日</el-radio-button>
            <el-radio-button value="30">近30日</el-radio-button>
          </el-radio-group>
        </div>
      </template>
      <div class="chart-body">
        <canvas id="revenueChart" height="280"></canvas>
      </div>
    </el-card>

    <!-- Charts Row -->
    <el-row :gutter="20" class="chart-row">
      <el-col :span="12">
        <el-card shadow="never" class="chart-card">
          <template #header>
            <div class="chart-header">
              <div>
                <span class="chart-title">预约时段分布</span>
                <span class="chart-subtitle">各时段预约数量</span>
              </div>
            </div>
          </template>
          <div class="chart-body">
            <canvas id="appointmentChart" height="240"></canvas>
          </div>
        </el-card>
      </el-col>
      <el-col :span="12">
        <el-card shadow="never" class="chart-card">
          <template #header>
            <div class="chart-header">
              <div>
                <span class="chart-title">服务项目占比</span>
                <span class="chart-subtitle">各服务项目营业额占比</span>
              </div>
            </div>
          </template>
          <div class="chart-body">
            <canvas id="servicePieChart" height="240"></canvas>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- Employee Ranking -->
    <el-card shadow="never" class="table-card">
      <template #header>
        <div class="chart-header">
          <span class="chart-title">员工业绩排行</span>
        </div>
      </template>
      <el-table :data="employeeRanking" style="width:100%" stripe>
        <el-table-column label="排名" width="80">
          <template #default="{ $index }">
            <span class="rank-badge" :class="getRankClass($index)">{{ $index + 1 }}</span>
          </template>
        </el-table-column>
        <el-table-column label="员工" min-width="180">
          <template #default="{ row }">
            <div class="employee-info">
              <el-avatar :size="34" :style="{ background: row.color }">{{ row.name?.charAt(0) }}</el-avatar>
              <div>
                <div class="emp-name">{{ row.name }}</div>
                <div class="emp-role">{{ row.title || '员工' }}</div>
              </div>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="服务数" prop="serviceCount" align="center" width="100" />
        <el-table-column label="营业额" align="right" width="150">
          <template #default="{ row }">
            <span class="revenue-value">¥{{ formatNumber(row.revenue) }}</span>
          </template>
        </el-table-column>
        <el-table-column label="评分" align="center" width="180">
          <template #default="{ row }">
            <el-rate :model-value="row.rating" disabled show-score text-color="#fbbf24" score-template="{value}" />
          </template>
        </el-table-column>
        <el-table-column label="完成率" align="center" width="160">
          <template #default="{ row }">
            <el-progress :percentage="row.completionRate" :color="row.completionRate >= 90 ? '#22c55e' : row.completionRate >= 75 ? '#f59e0b' : '#ef4444'" />
          </template>
        </el-table-column>
        <el-table-column label="好评率" align="center" width="100">
          <template #default="{ row }">
            <span :style="{ color: row.positiveRate >= 95 ? '#22c55e' : row.positiveRate >= 90 ? '#f59e0b' : '#ef4444', fontWeight: 500 }">
              {{ row.positiveRate }}%
            </span>
          </template>
        </el-table-column>
      </el-table>
    </el-card>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, nextTick, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { ArrowDown } from '@element-plus/icons-vue'
import { getReportDashboard, getRevenueTrend, getAppointmentDistribution, getServiceDistribution, getEmployeeRanking } from '../../../api/report.js'
import { getAllStaff } from '../../../api/staff.js'
import { getServiceItemList } from '../../../api/service-items.js'

// ===== State =====
const timeRange = ref('30days')
const dateFrom = ref('')
const dateTo = ref('')
const selectedStaff = ref(null)
const selectedService = ref(null)
const revenuePeriod = ref('7')
const staffList = ref([])
const serviceList = ref([])
const dashboard = ref({})
const employeeRanking = ref([])

let revenueChart = null
let appointmentChart = null
let servicePieChart = null

// ===== Helpers =====
function formatNumber(num) {
  if (!num) return '0'
  return num.toLocaleString()
}

function getChangeClass(change) {
  if (!change) return ''
  return change > 0 ? 'up' : 'down'
}

function getChangeArrow(change) {
  if (!change) return ''
  return change > 0 ? '↑ ' : '↓ '
}

function getRankClass(index) {
  if (index === 0) return 'gold'
  if (index === 1) return 'silver'
  if (index === 2) return 'bronze'
  return 'default'
}

// ===== Charts =====
function initRevenueChart(data) {
  const ctx = document.getElementById('revenueChart')?.getContext('2d')
  if (!ctx) return
  if (revenueChart) revenueChart.destroy()

  const labels = data?.labels || []
  const values = data?.revenue || []

  revenueChart = new Chart(ctx, {
    type: 'line',
    data: {
      labels,
      datasets: [{
        label: '营业额 (¥)',
        data: values,
        borderColor: '#6366f1',
        backgroundColor: 'rgba(99, 102, 241, 0.08)',
        borderWidth: 2.5,
        pointBackgroundColor: '#6366f1',
        pointBorderColor: '#fff',
        pointBorderWidth: 2,
        pointRadius: 5,
        pointHoverRadius: 7,
        fill: true,
        tension: 0.4
      }]
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: { display: false },
        tooltip: {
          backgroundColor: '#1f2937',
          padding: 12,
          cornerRadius: 8,
          displayColors: false,
          callbacks: {
            label: ctx => '营业额: ¥' + ctx.parsed.y.toLocaleString()
          }
        }
      },
      scales: {
        x: { grid: { display: false }, ticks: { color: '#9ca3af' }, border: { display: false } },
        y: {
          grid: { color: 'rgba(0,0,0,0.04)' },
          ticks: { color: '#9ca3af', callback: v => '¥' + (v / 1000).toFixed(1) + 'k' },
          border: { display: false },
          beginAtZero: false
        }
      },
      interaction: { intersect: false, mode: 'index' }
    }
  })
}

function initAppointmentChart(data) {
  const ctx = document.getElementById('appointmentChart')?.getContext('2d')
  if (!ctx) return
  if (appointmentChart) appointmentChart.destroy()

  const labels = data?.labels || []
  const values = data?.data || []

  appointmentChart = new Chart(ctx, {
    type: 'bar',
    data: {
      labels,
      datasets: [{
        label: '预约数',
        data: values,
        backgroundColor: values.map(v => {
          if (v >= 25) return 'rgba(99, 102, 241, 0.9)'
          if (v >= 15) return 'rgba(99, 102, 241, 0.65)'
          return 'rgba(99, 102, 241, 0.4)'
        }),
        borderRadius: 6,
        borderSkipped: false,
        barThickness: 28
      }]
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      plugins: {
        legend: { display: false },
        tooltip: {
          backgroundColor: '#1f2937',
          padding: 12,
          cornerRadius: 8,
          displayColors: false,
          callbacks: {
            label: ctx => '预约数: ' + ctx.parsed.y + ' 单'
          }
        }
      },
      scales: {
        x: { grid: { display: false }, ticks: { color: '#9ca3af' }, border: { display: false } },
        y: { grid: { color: 'rgba(0,0,0,0.04)' }, ticks: { color: '#9ca3af' }, border: { display: false }, beginAtZero: true }
      }
    }
  })
}

function initServicePieChart(data) {
  const ctx = document.getElementById('servicePieChart')?.getContext('2d')
  if (!ctx) return
  if (servicePieChart) servicePieChart.destroy()

  const categories = data?.categories || []
  const pieColors = ['#6366f1', '#3b82f6', '#10b981', '#f59e0b', '#ef4444']

  servicePieChart = new Chart(ctx, {
    type: 'doughnut',
    data: {
      labels: categories.map(c => c.name),
      datasets: [{
        data: categories.map(c => c.percent),
        backgroundColor: pieColors.slice(0, categories.length),
        borderWidth: 3,
        borderColor: '#ffffff',
        hoverBorderWidth: 0,
        hoverOffset: 8
      }]
    },
    options: {
      responsive: true,
      maintainAspectRatio: false,
      cutout: '62%',
      plugins: {
        legend: {
          position: 'bottom',
          labels: { padding: 16, usePointStyle: true, pointStyle: 'circle' }
        },
        tooltip: {
          backgroundColor: '#1f2937',
          padding: 12,
          cornerRadius: 8,
          callbacks: {
            label: ctx => ctx.label + ': ' + ctx.parsed + '%'
          }
        }
      }
    }
  })
}

// ===== Data Fetching =====
async function refreshData() {
  try {
    const params = { timeRange: timeRange.value }
    if (timeRange.value === 'custom') {
      params.dateFrom = dateFrom.value
      params.dateTo = dateTo.value
    }
    if (selectedStaff.value) params.staffId = selectedStaff.value
    if (selectedService.value) params.serviceId = selectedService.value

    const [dashboardRes, trendRes, appointRes, serviceRes, rankingRes] = await Promise.all([
      getReportDashboard(params),
      getRevenueTrend(params),
      getAppointmentDistribution(params),
      getServiceDistribution(params),
      getEmployeeRanking(params)
    ])

    dashboard.value = dashboardRes.data || {}
    employeeRanking.value = rankingRes.data || []

    nextTick(() => {
      initRevenueChart(trendRes.data)
      initAppointmentChart(appointRes.data)
      initServicePieChart(serviceRes.data)
    })
  } catch (e) {
    // ignore
  }
}

function updateRevenueChart() {
  refreshData()
}

function handleExport(cmd) {
  ElMessage.success(`正在生成 ${cmd === 'excel' ? 'Excel' : 'PDF'} 文件...`)
}

// ===== Watch =====
watch(timeRange, () => { refreshData() })

// ===== Lifecycle =====
onMounted(async () => {
  try {
    const [staffRes, serviceRes] = await Promise.all([
      getAllStaff(),
      getServiceItemList({ page: 1, pageSize: 100 })
    ])
    staffList.value = staffRes.data || []
    serviceList.value = serviceRes.data || []
  } catch (e) {
    // ignore
  }
  // Load Chart.js from CDN
  if (!window.Chart) {
    const script = document.createElement('script')
    script.src = 'https://unpkg.com/chart.js@4.4.1/dist/chart.umd.min.js'
    script.onload = () => refreshData()
    document.head.appendChild(script)
  } else {
    refreshData()
  }
})
</script>

<style scoped>
.report-page {
  padding: 0;
}
.page-header {
  margin-bottom: 20px;
}
.page-header h1 {
  font-size: 22px;
  font-weight: 600;
  color: #1f2937;
  margin: 0;
}
.filter-bar {
  margin-bottom: 24px;
}
.filter-bar :deep(.el-card__body) {
  display: flex;
  align-items: center;
  gap: 16px;
  flex-wrap: wrap;
  padding: 16px 20px;
}
.filter-group {
  display: flex;
  align-items: center;
  gap: 8px;
}
.filter-group label {
  font-size: 13px;
  color: #6b7280;
  white-space: nowrap;
  font-weight: 500;
}
.date-sep {
  color: #9ca3af;
  font-size: 13px;
}
.filter-actions {
  margin-left: auto;
  display: flex;
  gap: 8px;
}
.stat-cards {
  margin-bottom: 24px;
}
.stat-card {
  padding: 0;
}
.stat-card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 12px;
}
.stat-card-title {
  font-size: 13px;
  color: #6b7280;
  font-weight: 500;
}
.stat-card-icon {
  width: 40px;
  height: 40px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 18px;
  font-weight: 600;
}
.stat-card-icon.revenue { background: #eef2ff; color: #6366f1; }
.stat-card-icon.appointments { background: #eff6ff; color: #3b82f6; }
.stat-card-icon.customers { background: #ecfdf5; color: #10b981; }
.stat-card-icon.repurchase { background: #fffbeb; color: #f59e0b; }
.stat-card-value {
  font-size: 26px;
  font-weight: 700;
  color: #111827;
  letter-spacing: -1px;
  margin-bottom: 4px;
}
.stat-card-value .unit {
  font-size: 14px;
  font-weight: 400;
  color: #9ca3af;
}
.stat-card-change {
  display: inline-flex;
  align-items: center;
  gap: 4px;
  font-size: 12px;
  font-weight: 500;
  padding: 2px 8px;
  border-radius: 20px;
}
.stat-card-change.up { color: #22c55e; background: #f0fdf4; }
.stat-card-change.down { color: #ef4444; background: #fef2f2; }
.stat-card-footer {
  margin-top: 6px;
  font-size: 12px;
  color: #9ca3af;
}
.chart-card {
  margin-bottom: 24px;
}
.chart-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
.chart-title {
  font-size: 16px;
  font-weight: 600;
  color: #1f2937;
}
.chart-subtitle {
  font-size: 12px;
  color: #9ca3af;
  margin-left: 8px;
}
.chart-body {
  padding: 8px 0;
  position: relative;
}
.chart-body canvas {
  width: 100% !important;
}
.chart-row {
  margin-bottom: 24px;
}
.table-card {
  margin-bottom: 24px;
}
.rank-badge {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  width: 28px;
  height: 28px;
  border-radius: 50%;
  font-size: 12px;
  font-weight: 700;
}
.rank-badge.gold {
  background: linear-gradient(135deg, #fbbf24, #f59e0b);
  color: white;
}
.rank-badge.silver {
  background: linear-gradient(135deg, #d1d5db, #9ca3af);
  color: white;
}
.rank-badge.bronze {
  background: linear-gradient(135deg, #d97706, #b45309);
  color: white;
}
.rank-badge.default {
  background: #f3f4f6;
  color: #6b7280;
}
.employee-info {
  display: flex;
  align-items: center;
  gap: 10px;
}
.emp-name {
  font-weight: 500;
  color: #1f2937;
}
.emp-role {
  font-size: 12px;
  color: #9ca3af;
}
.revenue-value {
  font-weight: 600;
  color: #1f2937;
}
</style>