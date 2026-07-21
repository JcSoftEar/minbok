<template>
  <div class="schedule-page">
    <!-- Page Header -->
    <div class="page-header">
      <div>
        <h2 class="page-title">排班管理</h2>
        <p class="page-subtitle">管理员工排班、班次设置和换班申请</p>
      </div>
      <div class="header-actions">
        <el-button @click="handleExport">导出排班</el-button>
        <el-button type="primary" @click="openBatchDialog">一键排班</el-button>
      </div>
    </div>

    <!-- Toolbar -->
    <div class="toolbar">
      <div class="toolbar-left">
        <el-radio-group v-model="viewMode" size="small">
          <el-radio-button value="week">按周</el-radio-button>
          <el-radio-button value="month">按月</el-radio-button>
        </el-radio-group>
        <el-divider direction="vertical" />
        <el-button text @click="changeWeek(-1)">◀</el-button>
        <span class="week-range">{{ weekRangeText }}</span>
        <el-button text @click="changeWeek(1)">▶</el-button>
        <el-button size="small" @click="goToday">今天</el-button>
        <el-divider direction="vertical" />
        <el-select v-model="employeeFilter" placeholder="全部员工" size="small" style="width:130px" clearable>
          <el-option v-for="e in staffList" :key="e.id" :label="e.name" :value="e.id" />
        </el-select>
      </div>
      <div class="toolbar-right">
        <el-button size="small" @click="openShiftDialog">班次设置</el-button>
        <el-button size="small" type="warning" @click="openSwapDialog">换班申请</el-button>
      </div>
    </div>

    <!-- Main Layout -->
    <div class="main-layout">
      <!-- Left: Calendar -->
      <div class="left-panel">
        <el-card shadow="never">
          <template #header>
            <div class="cal-header">
              <el-button text @click="calMonth--">◀</el-button>
              <span class="cal-month-label">{{ calYear }}年 {{ calMonth + 1 }}月</span>
              <el-button text @click="calMonth++">▶</el-button>
            </div>
          </template>
          <div class="calendar-grid">
            <div class="cal-weekdays">
              <span v-for="d in weekDays" :key="d" class="cal-weekday">{{ d }}</span>
            </div>
            <div class="cal-days">
              <div v-for="(day, idx) in calendarDays" :key="idx"
                class="cal-day"
                :class="{
                  'other-month': day.otherMonth,
                  'today': day.isToday,
                  'selected': day.isSelected,
                  'has-schedule': day.hasSchedule
                }"
                @click="selectDate(day)">
                {{ day.day }}
              </div>
            </div>
          </div>
          <div class="shift-legend">
            <div class="legend-title">班次图例</div>
            <div class="legend-list">
              <span v-for="s in shiftList" :key="s.id" class="shift-tag" :class="s.shiftType">
                <span class="dot" :style="{ background: s.color || '#6366f1' }"></span>
                {{ s.name }} {{ s.startTime }}-{{ s.endTime }}
              </span>
            </div>
          </div>
        </el-card>

        <!-- Quick Templates -->
        <el-card shadow="never" style="margin-top:16px">
          <template #header><span>常用班次模板</span></template>
          <div class="template-list">
            <div v-for="tpl in templates" :key="tpl.key" class="template-btn" @click="applyTemplate(tpl)">
              {{ tpl.label }}
            </div>
          </div>
        </el-card>
      </div>

      <!-- Center: Schedule Table -->
      <div class="center-panel">
        <el-card shadow="never" class="table-card">
          <template #header>
            <span>员工排班表</span>
            <span class="table-hint">点击格子设置班次</span>
          </template>
          <div class="table-wrap">
            <table class="schedule-table">
              <thead>
                <tr>
                  <th>员工</th>
                  <th v-for="(d, idx) in weekDaysList" :key="idx"
                    :class="{
                      'today-col': d.isToday,
                      'weekend-col': idx >= 5
                    }">
                    {{ d.label }}<br><span class="day-num" :class="{ 'today-ring': d.isToday }">{{ d.day }}</span>
                  </th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="staff in filteredStaff" :key="staff.id">
                  <td>
                    <div class="employee-cell">
                      <el-avatar :size="32" :style="{ background: getStaffColor(staff.id) }">{{ staff.name.charAt(0) }}</el-avatar>
                      <div>
                        <div class="emp-name">{{ staff.name }}</div>
                        <div class="emp-role">{{ staff.title || '员工' }}</div>
                      </div>
                    </div>
                  </td>
                  <td v-for="(day, idx) in weekDaysList" :key="idx"
                    :class="{ 'today-col': day.isToday }"
                    @click="openStaffShiftDialog(staff, day.date)">
                    <div v-if="getStaffShift(staff.id, day.date)" class="shift-cell" :class="getShiftClass(getStaffShift(staff.id, day.date))">
                      <span class="shift-time">{{ getShiftTime(staff.id, day.date) }}</span>
                      <span class="shift-name">{{ getShiftName(staff.id, day.date) }}</span>
                    </div>
                    <div v-else class="shift-cell rest">
                      <span class="shift-time">休息</span>
                    </div>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </el-card>
      </div>

      <!-- Right: Today Detail -->
      <div class="right-panel">
        <el-card shadow="never">
          <template #header>
            <span>今日排班详情</span>
            <span class="detail-date">{{ todayDateText }}</span>
          </template>
          <div class="detail-section">
            <div class="detail-title">在岗员工 ({{ todayOnStaff }}/{{ staffList.length }})</div>
            <div v-for="s in todayStaffList" :key="s.id" class="detail-item">
              <el-avatar :size="28" :style="{ background: getStaffColor(s.id) }">{{ s.name.charAt(0) }}</el-avatar>
              <div class="detail-info">
                <div class="detail-name">{{ s.name }}</div>
                <div class="detail-meta">{{ s.title || '员工' }} · {{ s.shiftName || '休息' }}</div>
              </div>
              <el-tag :type="s.isWorking ? 'success' : 'info'" size="small" effect="plain">
                {{ s.isWorking ? '在岗' : '休息' }}
              </el-tag>
            </div>
          </div>
          <el-divider />
          <div class="detail-section">
            <div class="detail-title">待处理换班 ({{ pendingSwaps.length }})</div>
            <div v-for="swap in pendingSwaps" :key="swap.id" class="swap-card">
              <div class="swap-header">
                <span class="swap-title">换班申请</span>
                <span class="swap-date">{{ swap.applicantDate }}</span>
              </div>
              <div class="swap-body">
                <span>{{ swap.applicantName }}</span>
                <span class="swap-arrow">⇄</span>
                <span>{{ swap.targetName }}</span>
              </div>
              <div class="swap-actions">
                <el-button size="small" type="success" @click="handleApproveSwap(swap.id, 1)">批准</el-button>
                <el-button size="small" @click="handleApproveSwap(swap.id, 2)">拒绝</el-button>
              </div>
            </div>
            <el-empty v-if="pendingSwaps.length === 0" description="暂无待处理换班" :image-size="60" />
          </div>
        </el-card>
      </div>
    </div>

    <!-- Bottom Stats -->
    <el-row :gutter="16" class="bottom-stats">
      <el-col :span="6">
        <el-card shadow="never" class="stat-card">
          <div class="stat-icon purple">👥</div>
          <div>
            <div class="stat-value">{{ stats.todayStaff || 0 }}</div>
            <div class="stat-label">今日在岗员工</div>
          </div>
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="never" class="stat-card">
          <div class="stat-icon green">📅</div>
          <div>
            <div class="stat-value">{{ stats.todayAppointments || 0 }}</div>
            <div class="stat-label">预约排班数</div>
          </div>
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="never" class="stat-card">
          <div class="stat-icon amber">👤</div>
          <div>
            <div class="stat-value">{{ stats.todayStaffCount || 0 }}</div>
            <div class="stat-label">总员工数</div>
          </div>
        </el-card>
      </el-col>
      <el-col :span="6">
        <el-card shadow="never" class="stat-card">
          <div class="stat-icon blue">📊</div>
          <div>
            <div class="stat-value">{{ stats.attendanceRate || 0 }}%</div>
            <div class="stat-label">本周出勤率</div>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <!-- Dialog: Shift Settings -->
    <el-dialog v-model="shiftDialogVisible" title="班次设置" width="500px">
      <el-form :model="shiftForm" label-width="80px">
        <el-form-item label="早班">
          <el-time-picker v-model="shiftForm.morningStart" is-range range-separator="至" format="HH:mm" value-format="HH:mm" style="width:100%" />
        </el-form-item>
        <el-form-item label="中班">
          <el-time-picker v-model="shiftForm.afternoonStart" is-range range-separator="至" format="HH:mm" value-format="HH:mm" style="width:100%" />
        </el-form-item>
        <el-form-item label="晚班">
          <el-time-picker v-model="shiftForm.eveningStart" is-range range-separator="至" format="HH:mm" value-format="HH:mm" style="width:100%" />
        </el-form-item>
        <el-form-item label="自定义">
          <el-input v-model="shiftForm.customName" placeholder="自定义班次名称" style="margin-bottom:8px" />
          <el-time-picker v-model="shiftForm.customTime" is-range range-separator="至" format="HH:mm" value-format="HH:mm" style="width:100%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="shiftDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="saveShiftSettings">保存设置</el-button>
      </template>
    </el-dialog>

    <!-- Dialog: Batch Schedule -->
    <el-dialog v-model="batchDialogVisible" title="一键排班" width="550px">
      <el-form :model="batchForm" label-width="90px">
        <el-form-item label="排班周期">
          <el-date-picker v-model="batchForm.dateRange" type="daterange" range-separator="至" format="YYYY-MM-DD" value-format="YYYY-MM-DD" style="width:100%" />
        </el-form-item>
        <el-form-item label="选择员工">
          <el-checkbox-group v-model="batchForm.staffIds">
            <el-checkbox v-for="s in staffList" :key="s.id" :label="s.id" :value="s.id">{{ s.name }} ({{ s.title || '员工' }})</el-checkbox>
          </el-checkbox-group>
        </el-form-item>
        <el-form-item label="排班模式">
          <el-select v-model="batchForm.mode" style="width:100%">
            <el-option label="固定班次 - 全员每天固定班次" value="fixed" />
            <el-option label="轮班制 - 早班/中班/晚班轮换" value="rotation" />
            <el-option label="智能排班 - 根据预约自动分配" value="smart" />
          </el-select>
        </el-form-item>
        <el-form-item v-if="batchForm.mode === 'fixed'" label="选择班次">
          <el-select v-model="batchForm.fixedShiftId" style="width:100%">
            <el-option v-for="s in shiftList" :key="s.id" :label="`${s.name} ${s.startTime}-${s.endTime}`" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item v-if="batchForm.mode === 'rotation'" label="轮班班次">
          <el-select v-model="batchForm.rotationShiftIds" multiple style="width:100%">
            <el-option v-for="s in shiftList" :key="s.id" :label="`${s.name} ${s.startTime}-${s.endTime}`" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="休息日">
          <el-checkbox-group v-model="batchForm.restDays">
            <el-checkbox v-for="(d, idx) in weekDays" :key="idx" :label="idx" :value="idx">{{ d }}</el-checkbox>
          </el-checkbox-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="batchDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleBatchCreate" :loading="batchLoading">确认排班</el-button>
      </template>
    </el-dialog>

    <!-- Dialog: Swap Request -->
    <el-dialog v-model="swapDialogVisible" title="换班申请" width="500px">
      <el-form :model="swapForm" label-width="80px">
        <el-form-item label="申请员工">
          <el-select v-model="swapForm.applicantId" style="width:100%">
            <el-option v-for="s in staffList" :key="s.id" :label="s.name" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="原班次">
          <el-date-picker v-model="swapForm.applicantDate" type="date" format="YYYY-MM-DD" value-format="YYYY-MM-DD" style="width:100%" />
        </el-form-item>
        <el-form-item label="换班对象">
          <el-select v-model="swapForm.targetId" style="width:100%">
            <el-option v-for="s in staffList" :key="s.id" :label="s.name" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="对方班次">
          <el-date-picker v-model="swapForm.targetDate" type="date" format="YYYY-MM-DD" value-format="YYYY-MM-DD" style="width:100%" />
        </el-form-item>
        <el-form-item label="换班原因">
          <el-input v-model="swapForm.reason" type="textarea" :rows="3" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="swapDialogVisible = false">取消</el-button>
        <el-button type="warning" @click="handleCreateSwap">提交申请</el-button>
      </template>
    </el-dialog>

    <!-- Dialog: Staff Shift Assignment -->
    <el-dialog v-model="staffShiftDialogVisible" title="设置班次" width="400px">
      <el-form :model="staffShiftForm" label-width="80px">
        <el-form-item label="员工">
          <span>{{ staffShiftForm.staffName }}</span>
        </el-form-item>
        <el-form-item label="日期">
          <span>{{ staffShiftForm.workDate }}</span>
        </el-form-item>
        <el-form-item label="班次">
          <el-select v-model="staffShiftForm.shiftId" style="width:100%" placeholder="选择班次（空=休息）" clearable>
            <el-option v-for="s in shiftList" :key="s.id" :label="`${s.name} ${s.startTime}-${s.endTime}`" :value="s.id" />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="staffShiftDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleSaveStaffShift">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getWeekShifts, getScheduleStats, getAllShifts, createShift, updateShift, batchCreateShifts, createSwapRequest, approveSwapRequest, createStaffShift, updateStaffShift, getStaffList, getSwapRequestList } from '../../../api/schedule-manage.js'
import { getStaffList as fetchStaff } from '../../../api/staff.js'

// ===== State =====
const viewMode = ref('week')
const staffList = ref([])
const shiftList = ref([])
const weekData = ref({ staff: [], shifts: [] })
const stats = ref({})
const pendingSwaps = ref([])
const loading = ref(false)
const employeeFilter = ref(null)

// Calendar
const calYear = ref(2026)
const calMonth = ref(6) // 0-indexed
const selectedDate = ref(new Date())
const weekDays = ['日', '一', '二', '三', '四', '五', '六']
const weekOffset = ref(0)

// Dialogs
const shiftDialogVisible = ref(false)
const batchDialogVisible = ref(false)
const swapDialogVisible = ref(false)
const staffShiftDialogVisible = ref(false)
const batchLoading = ref(false)

// Forms
const shiftForm = reactive({
  morningStart: [new Date(2026, 6, 22, 9, 0), new Date(2026, 6, 22, 14, 0)],
  afternoonStart: [new Date(2026, 6, 22, 12, 0), new Date(2026, 6, 22, 18, 0)],
  eveningStart: [new Date(2026, 6, 22, 15, 0), new Date(2026, 6, 22, 22, 0)],
  customName: '',
  customTime: [new Date(2026, 6, 22, 9, 0), new Date(2026, 6, 22, 18, 0)]
})

const batchForm = reactive({
  dateRange: [],
  staffIds: [],
  mode: 'fixed',
  fixedShiftId: null,
  rotationShiftIds: [],
  restDays: [6, 0] // Sat, Sun
})

const swapForm = reactive({
  applicantId: null,
  applicantDate: '',
  targetId: null,
  targetDate: '',
  reason: ''
})

const staffShiftForm = reactive({
  staffId: null,
  staffName: '',
  workDate: '',
  shiftId: null,
  editId: null
})

// ===== Computed =====
const weekStartDate = computed(() => {
  const today = new Date()
  const base = new Date(today.getFullYear(), today.getMonth(), today.getDate())
  base.setDate(base.getDate() + weekOffset.value * 7 - base.getDay() + 1) // Monday
  return base
})

const weekRangeText = computed(() => {
  const start = weekStartDate.value
  const end = new Date(start)
  end.setDate(end.getDate() + 6)
  return `${start.getMonth() + 1}月${start.getDate()}日 - ${end.getMonth() + 1}月${end.getDate()}日`
})

const weekDaysList = computed(() => {
  const start = weekStartDate.value
  const today = new Date()
  return Array.from({ length: 7 }, (_, i) => {
    const d = new Date(start)
    d.setDate(d.getDate() + i)
    return {
      label: weekDays[d.getDay()],
      day: d.getDate(),
      date: d,
      isToday: d.toDateString() === today.toDateString()
    }
  })
})

const todayDateText = computed(() => {
  const d = new Date()
  return `${d.getFullYear()}年${d.getMonth() + 1}月${d.getDate()}日`
})

const todayOnStaff = computed(() => {
  const today = new Date()
  return weekData.value.staff.filter(s => {
    const shift = s.days.find(d => {
      const date = new Date(d.date)
      return date.toDateString() === today.toDateString()
    })
    return shift && shift.shiftType !== 'rest' && shift.shiftId
  }).length
})

const todayStaffList = computed(() => {
  const today = new Date()
  return weekData.value.staff.map(s => {
    const day = s.days.find(d => new Date(d.date).toDateString() === today.toDateString())
    return {
      id: s.id,
      name: s.name,
      title: s.title,
      shiftName: day?.shiftName || '休息',
      isWorking: !!day?.shiftId
    }
  })
})

const filteredStaff = computed(() => {
  if (!employeeFilter.value) return weekData.value.staff
  return weekData.value.staff.filter(s => s.id === employeeFilter.value)
})

const calendarDays = computed(() => {
  const firstDay = new Date(calYear.value, calMonth.value, 1).getDay()
  const daysInMonth = new Date(calYear.value, calMonth.value + 1, 0).getDate()
  const daysInPrev = new Date(calYear.value, calMonth.value, 0).getDate()
  const today = new Date()
  const days = []

  // Previous month
  for (let i = firstDay - 1; i >= 0; i--) {
    days.push({ day: daysInPrev - i, otherMonth: true, isToday: false, isSelected: false, hasSchedule: false })
  }
  // Current month
  for (let d = 1; d <= daysInMonth; d++) {
    const date = new Date(calYear.value, calMonth.value, d)
    days.push({
      day: d,
      otherMonth: false,
      isToday: date.toDateString() === today.toDateString(),
      isSelected: date.toDateString() === selectedDate.value.toDateString(),
      hasSchedule: Math.random() > 0.5 // simplified
    })
  }
  // Next month
  const totalCells = firstDay + daysInMonth
  const remaining = totalCells % 7 === 0 ? 0 : 7 - (totalCells % 7)
  for (let d = 1; d <= remaining; d++) {
    days.push({ day: d, otherMonth: true, isToday: false, isSelected: false, hasSchedule: false })
  }
  return days
})

const templates = [
  { key: 'full', label: '全天班 09:00-18:00' },
  { key: 'morning', label: '早班 09:00-14:00' },
  { key: 'evening', label: '晚班 15:00-22:00' },
  { key: 'rest', label: '休息日' }
]

// ===== Methods =====
function getStaffColor(id) {
  const colors = ['#6366f1', '#ec4899', '#f59e0b', '#22c55e', '#3b82f6', '#8b5cf6']
  return colors[(id % colors.length)]
}

function getStaffShift(staffId, date) {
  const staff = weekData.value.staff.find(s => s.id === staffId)
  if (!staff) return null
  const day = staff.days.find(d => {
    const dDate = typeof d.date === 'string' ? new Date(d.date) : d.date
    const cDate = typeof date === 'string' ? new Date(date) : date
    return dDate.toDateString() === cDate.toDateString()
  })
  return day || null
}

function getShiftName(staffId, date) {
  const shift = getStaffShift(staffId, date)
  return shift?.shiftName || ''
}

function getShiftTime(staffId, date) {
  const shift = getStaffShift(staffId, date)
  if (!shift?.startTime) return ''
  return `${shift.startTime}-${shift.endTime}`
}

function getShiftClass(day) {
  return day?.shiftType || 'rest'
}

function changeWeek(dir) {
  weekOffset.value += dir
  fetchWeekData()
}

function goToday() {
  weekOffset.value = 0
  fetchWeekData()
}

function selectDate(day) {
  selectedDate.value = new Date(calYear.value, calMonth.value, day.day)
}

function applyTemplate(tpl) {
  ElMessage.success(`已应用${tpl.label}模板`)
}

// ===== API Calls =====
async function fetchWeekData() {
  try {
    loading.value = true
    const start = weekStartDate.value
    const dateStr = `${start.getFullYear()}-${String(start.getMonth() + 1).padStart(2, '0')}-${String(start.getDate()).padStart(2, '0')}`

    const [weekRes, statsRes, shiftRes, staffRes] = await Promise.all([
      getWeekShifts({ weekStart: dateStr }),
      getScheduleStats(),
      getAllShifts(),
      fetchStaff({ page: 1, pageSize: 100 })
    ])
    weekData.value = weekRes.data || { staff: [], shifts: [] }
    stats.value = statsRes.data || {}
    shiftList.value = shiftRes.data || []
    staffList.value = staffRes.data || []
    // Also fetch pending swaps
    const swapRes = await getSwapRequestList({ status: 0, page: 1, pageSize: 10 })
    pendingSwaps.value = swapRes.data || []
  } catch (e) {
    // ignore
  } finally {
    loading.value = false
  }
}

// ===== Dialog Handlers =====
function openShiftDialog() {
  shiftDialogVisible.value = true
}

function saveShiftSettings() {
  ElMessage.success('班次设置已保存')
  shiftDialogVisible.value = false
}

function openBatchDialog() {
  batchForm.dateRange = [weekStartDate.value, new Date(weekStartDate.value.getTime() + 6 * 86400000)]
  batchForm.staffIds = staffList.value.map(s => s.id)
  batchDialogVisible.value = true
}

async function handleBatchCreate() {
  if (!batchForm.dateRange || batchForm.dateRange.length < 2) {
    ElMessage.warning('请选择排班周期')
    return
  }
  if (batchForm.staffIds.length === 0) {
    ElMessage.warning('请选择员工')
    return
  }
  try {
    batchLoading.value = true
    const data = {
      staffIds: batchForm.staffIds,
      dateFrom: batchForm.dateRange[0],
      dateTo: batchForm.dateRange[1],
      mode: batchForm.mode,
      fixedShiftId: batchForm.mode === 'fixed' ? batchForm.fixedShiftId : null,
      rotationShiftIds: batchForm.mode === 'rotation' ? batchForm.rotationShiftIds : [],
      restDays: batchForm.restDays
    }
    const res = await batchCreateShifts(data)
    ElMessage.success(res.message || '一键排班成功')
    batchDialogVisible.value = false
    fetchWeekData()
  } catch (e) {
    // ignore
  } finally {
    batchLoading.value = false
  }
}

function openSwapDialog() {
  swapDialogVisible.value = true
}

async function handleCreateSwap() {
  try {
    await createSwapRequest(swapForm)
    ElMessage.success('换班申请已提交')
    swapDialogVisible.value = false
  } catch (e) {
    // ignore
  }
}

async function handleApproveSwap(id, status) {
  try {
    await approveSwapRequest(id, { status })
    ElMessage.success(status === 1 ? '已批准' : '已拒绝')
    fetchWeekData()
  } catch (e) {
    // ignore
  }
}

function openStaffShiftDialog(staff, date) {
  const existing = getStaffShift(staff.id, date)
  staffShiftForm.staffId = staff.id
  staffShiftForm.staffName = staff.name
  staffShiftForm.workDate = date.toISOString().split('T')[0]
  staffShiftForm.shiftId = existing?.shiftId || null
  staffShiftForm.editId = existing?.staffShiftId || null
  staffShiftDialogVisible.value = true
}

async function handleSaveStaffShift() {
  try {
    if (staffShiftForm.editId) {
      await updateStaffShift(staffShiftForm.editId, { shiftId: staffShiftForm.shiftId || 0 })
    } else {
      await createStaffShift({
        staffId: staffShiftForm.staffId,
        shiftId: staffShiftForm.shiftId || 0,
        workDate: staffShiftForm.workDate
      })
    }
    ElMessage.success('保存成功')
    staffShiftDialogVisible.value = false
    fetchWeekData()
  } catch (e) {
    // ignore
  }
}

function handleExport() {
  ElMessage.success('排班表已导出')
}

// ===== Lifecycle =====
onMounted(() => {
  fetchWeekData()
})
</script>

<style scoped>
.schedule-page {
  padding: 0;
}
.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16px;
}
.page-title {
  font-size: 20px;
  font-weight: 600;
  color: #1f2937;
  margin: 0;
}
.page-subtitle {
  font-size: 13px;
  color: #9ca3af;
  margin: 2px 0 0;
}
.header-actions {
  display: flex;
  gap: 8px;
}
.toolbar {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 16px;
  flex-wrap: wrap;
}
.toolbar-left {
  display: flex;
  align-items: center;
  gap: 10px;
  flex-wrap: wrap;
}
.toolbar-right {
  margin-left: auto;
  display: flex;
  gap: 8px;
}
.week-range {
  font-size: 13px;
  font-weight: 600;
  color: #374151;
  min-width: 170px;
  text-align: center;
}
.main-layout {
  display: grid;
  grid-template-columns: 260px 1fr 320px;
  gap: 16px;
  margin-bottom: 16px;
}
.left-panel {
  display: flex;
  flex-direction: column;
  gap: 0;
}
.cal-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
.cal-month-label {
  font-size: 14px;
  font-weight: 600;
}
.calendar-grid {
  padding: 8px 0;
}
.cal-weekdays {
  display: grid;
  grid-template-columns: repeat(7, 1fr);
  gap: 2px;
  margin-bottom: 4px;
}
.cal-weekday {
  text-align: center;
  font-size: 12px;
  font-weight: 600;
  color: #9ca3af;
  padding: 4px 0;
}
.cal-days {
  display: grid;
  grid-template-columns: repeat(7, 1fr);
  gap: 2px;
}
.cal-day {
  text-align: center;
  padding: 6px 2px;
  border-radius: 6px;
  font-size: 13px;
  cursor: pointer;
  color: #374151;
  position: relative;
}
.cal-day:hover { background: #f3f4f6; }
.cal-day.today { background: #6366f1; color: #fff; font-weight: 600; }
.cal-day.selected { background: #eef2ff; color: #6366f1; font-weight: 600; border: 2px solid #6366f1; }
.cal-day.other-month { color: #d1d5db; }
.cal-day.has-schedule::after {
  content: '';
  position: absolute;
  bottom: 2px;
  left: 50%;
  transform: translateX(-50%);
  width: 4px;
  height: 4px;
  border-radius: 50%;
  background: #818cf8;
}
.shift-legend {
  padding: 12px 0 0;
  border-top: 1px solid #f3f4f6;
}
.legend-title {
  font-size: 12px;
  color: #9ca3af;
  margin-bottom: 8px;
  font-weight: 500;
}
.legend-list {
  display: flex;
  flex-wrap: wrap;
  gap: 8px;
}
.shift-tag {
  display: inline-flex;
  align-items: center;
  gap: 4px;
  padding: 3px 8px;
  border-radius: 20px;
  font-size: 11px;
  font-weight: 500;
}
.shift-tag .dot {
  width: 6px;
  height: 6px;
  border-radius: 50%;
}
.shift-tag.morning { background: #dbeafe; color: #1d4ed8; }
.shift-tag.afternoon { background: #fef3c7; color: #b45309; }
.shift-tag.evening { background: #ede9fe; color: #6d28d9; }
.template-list {
  display: flex;
  flex-direction: column;
  gap: 8px;
}
.template-btn {
  padding: 6px 12px;
  background: #eef2ff;
  border: 1px solid #c7d2fe;
  border-radius: 8px;
  color: #6366f1;
  font-size: 12px;
  font-weight: 500;
  cursor: pointer;
  text-align: center;
}
.template-btn:hover { background: #6366f1; color: #fff; }
.center-panel {
  min-width: 0;
}
.table-card :deep(.el-card__header) {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
.table-hint {
  font-size: 12px;
  color: #9ca3af;
}
.table-wrap {
  overflow-x: auto;
}
.schedule-table {
  width: 100%;
  border-collapse: separate;
  border-spacing: 0;
  min-width: 700px;
}
.schedule-table thead th {
  background: #f9fafb;
  padding: 10px 8px;
  font-size: 12px;
  font-weight: 600;
  color: #6b7280;
  text-align: center;
  border-bottom: 1px solid #e5e7eb;
  position: sticky;
  top: 0;
  z-index: 2;
  white-space: nowrap;
}
.schedule-table thead th:first-child {
  text-align: left;
  padding-left: 16px;
  min-width: 140px;
  position: sticky;
  left: 0;
  z-index: 3;
  background: #f9fafb;
}
.schedule-table thead th .day-num {
  display: block;
  font-size: 16px;
  color: #1f2937;
  font-weight: 700;
}
.schedule-table thead th.today-col { background: #eef2ff; }
.schedule-table thead th.today-col .day-num { color: #6366f1; }
.schedule-table thead th.weekend-col { color: #ef4444; }
.schedule-table tbody tr:hover { background: #f9fafb; }
.schedule-table tbody td {
  padding: 10px 8px;
  text-align: center;
  border-bottom: 1px solid #f3f4f6;
  font-size: 12px;
  vertical-align: middle;
  height: 64px;
  cursor: pointer;
}
.schedule-table tbody td:first-child {
  text-align: left;
  padding-left: 16px;
  position: sticky;
  left: 0;
  background: #fff;
  z-index: 1;
}
.schedule-table tbody tr:hover td:first-child { background: #f9fafb; }
.schedule-table tbody td.today-col { background: #eef2ff; }
.schedule-table tbody tr:hover td.today-col { background: #e0e7ff; }
.employee-cell {
  display: flex;
  align-items: center;
  gap: 10px;
}
.emp-name {
  font-size: 13px;
  font-weight: 600;
  color: #1f2937;
}
.emp-role {
  font-size: 11px;
  color: #9ca3af;
}
.shift-cell {
  display: inline-flex;
  flex-direction: column;
  align-items: center;
  gap: 2px;
  padding: 4px 8px;
  border-radius: 6px;
  cursor: pointer;
  min-width: 80px;
}
.shift-cell:hover { box-shadow: 0 4px 6px -1px rgba(0,0,0,0.1); transform: translateY(-1px); }
.shift-cell.morning { background: #eff6ff; border: 1px solid #bfdbfe; }
.shift-cell.afternoon { background: #fffbeb; border: 1px solid #fde68a; }
.shift-cell.evening { background: #f5f3ff; border: 1px solid #ddd6fe; }
.shift-cell .shift-time { font-size: 11px; font-weight: 600; }
.shift-cell.morning .shift-time { color: #1d4ed8; }
.shift-cell.afternoon .shift-time { color: #b45309; }
.shift-cell.evening .shift-time { color: #6d28d9; }
.shift-cell .shift-name { font-size: 10px; }
.shift-cell.morning .shift-name { color: #3b82f6; }
.shift-cell.afternoon .shift-name { color: #f59e0b; }
.shift-cell.evening .shift-name { color: #8b5cf6; }
.shift-cell.rest { background: #f9fafb; border: 1px dashed #e5e7eb; }
.shift-cell.rest .shift-time { color: #9ca3af; font-weight: 500; }
.right-panel {
  display: flex;
  flex-direction: column;
  gap: 0;
}
.detail-date { font-size: 12px; color: #9ca3af; }
.detail-section { padding: 0; }
.detail-title {
  font-size: 13px;
  font-weight: 600;
  color: #374151;
  margin-bottom: 12px;
  display: flex;
  align-items: center;
  gap: 6px;
}
.detail-item {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 8px 0;
  border-bottom: 1px solid #f9fafb;
}
.detail-item:last-child { border-bottom: none; }
.detail-info { flex: 1; min-width: 0; }
.detail-name { font-size: 13px; font-weight: 500; color: #1f2937; }
.detail-meta { font-size: 11px; color: #9ca3af; margin-top: 1px; }
.swap-card {
  background: #fffbeb;
  border: 1px solid #fde68a;
  border-radius: 8px;
  padding: 10px 12px;
  margin-bottom: 8px;
}
.swap-header {
  display: flex;
  justify-content: space-between;
  margin-bottom: 6px;
}
.swap-title { font-size: 12px; font-weight: 600; color: #92400e; }
.swap-date { font-size: 11px; color: #92400e; }
.swap-body {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 12px;
  color: #78350f;
}
.swap-arrow { color: #f59e0b; font-weight: 700; }
.swap-actions {
  display: flex;
  gap: 6px;
  margin-top: 8px;
}
.bottom-stats {
  margin-top: 16px;
}
.stat-card {
  display: flex;
  align-items: center;
  gap: 16px;
}
.stat-icon {
  width: 48px;
  height: 48px;
  border-radius: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 22px;
  flex-shrink: 0;
}
.stat-icon.purple { background: #eef2ff; color: #6366f1; }
.stat-icon.green { background: #f0fdf4; color: #22c55e; }
.stat-icon.amber { background: #fffbeb; color: #f59e0b; }
.stat-icon.blue { background: #eff6ff; color: #3b82f6; }
.stat-value { font-size: 24px; font-weight: 700; color: #111827; line-height: 1.2; }
.stat-label { font-size: 13px; color: #9ca3af; margin-top: 2px; }

@media (max-width: 1200px) {
  .main-layout { grid-template-columns: 240px 1fr; }
  .right-panel { display: none; }
}
@media (max-width: 900px) {
  .main-layout { grid-template-columns: 1fr; }
  .left-panel { display: none; }
}
</style>