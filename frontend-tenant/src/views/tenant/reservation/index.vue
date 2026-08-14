<template>
  <div>
    <div class="search-form">
      <el-form :model="query" :inline="true">
        <el-form-item label="门店">
          <el-select v-model="query.storeId" placeholder="选择门店" clearable filterable style="width: 180px">
            <el-option v-for="s in storeList" :key="s.id" :label="s.storeName" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="客户手机">
          <el-input v-model="query.customerPhone" placeholder="客户手机" clearable style="width: 140px" />
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="query.status" placeholder="全部" clearable style="width: 120px">
            <el-option label="待确认" :value="0" />
            <el-option label="已确认" :value="1" />
            <el-option label="已上门" :value="2" />
            <el-option label="已完成" :value="3" />
            <el-option label="已取消" :value="4" />
          </el-select>
        </el-form-item>
        <el-form-item label="日期">
          <el-date-picker v-model="dateRange" type="daterange" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期" style="width: 240px" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="search">查询</el-button>
          <el-button @click="resetSearch">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div class="page-container">
      <div class="table-actions">
        <div style="margin-left: auto">
          <el-button-group>
            <el-button :type="viewMode === 'calendar' ? 'primary' : 'default'" @click="switchToCalendar">日历视图</el-button>
            <el-button :type="viewMode === 'list' ? 'primary' : 'default'" @click="viewMode = 'list'">列表视图</el-button>
          </el-button-group>
        </div>
      </div>

      <!-- List View -->
      <template v-if="viewMode === 'list'">
        <div style="margin-bottom: 12px">
          <el-button type="primary" :icon="Plus" @click="openCreate()">新增预约</el-button>
          <el-button type="success" :icon="Promotion" @click="qrVisible = true">预约二维码</el-button>
        </div>
        <el-table :data="list" v-loading="loading" stripe style="width: 100%">
          <el-table-column prop="customerName" label="客户" width="100" />
          <el-table-column prop="customerPhone" label="客户手机" width="120" />
          <el-table-column prop="storeName" label="门店" width="120" />
          <el-table-column label="预约日期" width="110">
            <template #default="{ row }">{{ formatDate(row.appointmentDate) }}</template>
          </el-table-column>
          <el-table-column label="时间" width="140">
            <template #default="{ row }">
              <template v-if="row.items && row.items.length > 0">
                <span v-for="(item, idx) in row.items" :key="item.id">
                  <template v-if="item.startTime">{{ item.startTime }}-{{ item.endTime }}</template>
                  <template v-else>-</template>
                  <template v-if="idx < row.items.length - 1"> / </template>
                </span>
              </template>
              <span v-else>-</span>
            </template>
          </el-table-column>
          <el-table-column label="服务项目" min-width="160">
            <template #default="{ row }">
              <el-tag v-for="item in row.items" :key="item.id" size="small" style="margin-right: 4px; margin-bottom: 2px">
                {{ item.serviceItemName }}
              </el-tag>
            </template>
          </el-table-column>
          <el-table-column label="总时长" width="80">
            <template #default="{ row }">{{ row.totalDuration }}分</template>
          </el-table-column>
          <el-table-column label="状态" width="80">
            <template #default="{ row }">
              <el-tag :type="statusTagType(row.status)" size="small">{{ statusLabel(row.status) }}</el-tag>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="280" fixed="right">
            <template #default="{ row }">
              <el-button type="primary" link size="small" @click="openDetail(row)">详情</el-button>
              <el-button v-if="row.status === 0" type="success" link size="small" @click="openConfirm(row)">确认</el-button>
              <el-button v-if="row.status === 1" type="warning" link size="small" @click="handleArrive(row)">已上门</el-button>
              <el-button v-if="row.status === 2" type="primary" link size="small" @click="handleComplete(row)">完成</el-button>
              <el-button v-if="row.status < 3" type="danger" link size="small" @click="openCancel(row)">取消</el-button>
            </template>
          </el-table-column>
        </el-table>

        <el-pagination
          v-model:current-page="query.page"
          v-model:page-size="query.pageSize"
          :total="total"
          :page-sizes="[10, 20, 50]"
          layout="total, sizes, prev, pager, next, jumper"
          @change="fetchData"
          style="margin-top: 16px; justify-content: flex-end"
        />
      </template>

      <!-- Calendar View -->
      <template v-if="viewMode === 'calendar'">
        <div class="cal-wrap">
          <div class="cal-panel">
            <div class="cal-top">
              <button class="cal-nav-btn" @click="calMonthOffset(-1)">‹</button>
              <span class="cal-month">{{ calYear }} 年 {{ calMonth + 1 }} 月</span>
              <button class="cal-nav-btn" @click="calMonthOffset(1)">›</button>
              <button class="cal-today-btn" @click="calGoToday">今天</button>
              <div class="cal-spacer" />
              <div class="cal-legend">
                <span><i class="cal-dot" style="background:#BA7517"></i>待确认</span>
                <span><i class="cal-dot" style="background:#0F6E56"></i>已确认</span>
                <span><i class="cal-dot" style="background:#888780"></i>已完成</span>
                <span><i class="cal-dot" style="background:#A32D2D"></i>已取消</span>
              </div>
              <el-button type="success" :icon="Promotion" class="cal-qr-btn" @click="qrVisible = true">预约二维码</el-button>
              <el-button type="primary" :icon="Plus" class="cal-add-btn" @click="openCreate(selectedDate)">新增预约</el-button>
            </div>
            <div class="cal-grid-wrap">
              <div class="cal-week">
                <div v-for="w in weekDays" :key="w">{{ w }}</div>
              </div>
              <div class="cal-grid">
                <div
                  v-for="(cell, idx) in calCells"
                  :key="idx"
                  :class="['cal-cell', { out: !cell.isCurrent, today: cell.isToday, sel: cell.date === calSelected }]"
                  @click="selectCalendarDate(cell.date)"
                >
                  <div class="cal-d-row">
                    <div class="cal-d">{{ cell.day }}</div>
                    <button
                      v-if="cell.isCurrent"
                      class="cal-cell-add"
                      title="为该日期新增预约"
                      @click.stop="openCreate(cell.date)"
                    >+</button>
                  </div>
                  <div v-if="calendarReservations[cell.date]" class="cal-events">
                    <div
                      v-for="ev in calendarReservations[cell.date].slice(0, 3)"
                      :key="ev.id"
                      class="cal-ev"
                      @click.stop="openDetail(ev)"
                    >
                      <i class="cal-dot-sm" :style="{ background: dotColor(ev.status) }" />
                      <span class="cal-ev-time">{{ ev.items?.[0]?.startTime || '' }}</span>
                      <span class="cal-ev-name">{{ ev.customerName }}</span>
                    </div>
                    <div v-if="calendarReservations[cell.date].length > 3" class="cal-more">
                      +{{ calendarReservations[cell.date].length - 3 }} 更多
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
          <div class="cal-detail">
            <div class="dh">
              <span class="dh-title">{{ selectedDateLabel }}</span>
              <span class="dh-count">{{ calendarDayReservations.length }} 单</span>
            </div>
            <div class="cal-store-filter" v-if="storeList.length > 0">
              <el-select v-model="calStoreFilter" placeholder="全部门店" clearable size="small" style="width: 100%" @change="filterCalendarDayData">
                <el-option v-for="s in storeList" :key="s.id" :label="s.storeName" :value="s.id" />
              </el-select>
            </div>
            <div class="cal-stat">
              <div class="cs">
                <div class="cs-l">待确认</div>
                <div class="cs-v" style="color:#BA7517">{{ calStatByStatus(0) }}</div>
              </div>
              <div class="cs">
                <div class="cs-l">已确认</div>
                <div class="cs-v" style="color:#0F6E56">{{ calStatByStatus(1) }}</div>
              </div>
              <div class="cs">
                <div class="cs-l">已完成</div>
                <div class="cs-v" style="color:#888780">{{ calStatByStatus(3) }}</div>
              </div>
              <div class="cs">
                <div class="cs-l">已取消</div>
                <div class="cs-v" style="color:#A32D2D">{{ calStatByStatus(4) }}</div>
              </div>
            </div>
            <div v-if="calLoading" v-loading="true" style="height: 200px" />
            <template v-else>
              <div v-if="calendarDayReservations.length === 0" class="cal-empty">
                该日期暂无预约
              </div>
              <div v-else class="cal-list">
                <div v-for="res in calendarDayReservations" :key="res.id" class="cal-card" @click="openDetail(res)">
                  <div class="cal-card-top">
                    <span class="cal-card-time">{{ res.items?.[0]?.startTime || '--' }}</span>
                    <span :class="['badge', statusBadge(res.status)]">{{ statusLabel(res.status) }}</span>
                  </div>
                  <div class="cal-card-body">
                    <span class="cal-card-name">{{ res.customerName }}</span>
                    <span class="cal-card-phone">{{ res.customerPhone }}</span>
                  </div>
                  <div class="cal-card-items">
                    <span v-for="it in res.items" :key="it.id" class="cal-card-svc">
                      {{ it.serviceItemName }}<template v-if="it.staffName"> · {{ it.staffName }}</template>
                    </span>
                  </div>
                </div>
              </div>
            </template>
          </div>
        </div>
      </template>

      </div>

      <!-- Create Dialog -->
    <el-dialog v-model="createVisible" title="新增预约" width="650px" :close-on-click-modal="false">
      <el-form ref="createFormRef" :model="createForm" :rules="createRules" label-width="100px">
        <el-form-item label="门店" prop="storeId">
          <el-select v-model="createForm.storeId" placeholder="选择门店" filterable style="width: 100%" @change="onStoreChange">
            <el-option v-for="s in storeList" :key="s.id" :label="s.storeName" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="客户">
          <el-row :gutter="8" style="width: 100%">
            <el-col :span="12">
              <el-input v-model="createForm.customerName" placeholder="客户姓名" />
            </el-col>
            <el-col :span="12">
              <el-input v-model="createForm.customerPhone" placeholder="客户手机号" />
            </el-col>
          </el-row>
        </el-form-item>
        <el-form-item label="预约日期" prop="appointmentDate">
          <el-date-picker v-model="createForm.appointmentDate" type="date" placeholder="选择日期" style="width: 100%" />
        </el-form-item>
        <el-form-item label="服务项目" prop="items">
          <div style="width: 100%">
            <div v-for="(item, idx) in createForm.items" :key="idx" class="create-item-row">
              <el-select v-model="item.serviceItemId" placeholder="选择项目" filterable style="width: 160px" @change="onServiceItemChange(idx)">
                <el-option v-for="si in serviceItemList" :key="si.id" :label="si.name" :value="si.id" />
              </el-select>
              <el-time-select
                v-model="item.startTime"
                start="00:00"
                end="23:55"
                step="00:05"
                placeholder="开始时间"
                style="width: 130px"
              />
              <el-select v-if="!isFreeVersion" v-model="item.staffId" placeholder="选择员工" filterable clearable style="width: 140px">
                <el-option v-for="s in staffList" :key="s.id" :label="s.name" :value="s.id" />
              </el-select>
              <span v-if="item.startTime && item.serviceItemId" class="time-preview">
                {{ item.startTime }}-{{ calcEndTime(item) }}
              </span>
              <el-button type="danger" :icon="Delete" circle size="small" @click="removeItem(idx)" />
            </div>
            <el-button type="primary" link @click="addItem">+ 添加项目</el-button>
          </div>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="createForm.remark" type="textarea" :rows="2" placeholder="备注" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="createVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleCreate">确认创建</el-button>
      </template>
    </el-dialog>

    <!-- Confirm Dialog -->
    <el-dialog v-model="confirmVisible" title="确认预约" width="600px" :close-on-click-modal="false">
      <el-form ref="confirmFormRef" label-width="100px">
        <div v-for="item in confirmItems" :key="item.itemId" style="margin-bottom: 16px; padding: 12px; border: 1px solid #eee; border-radius: 8px">
          <div style="display: flex; align-items: center; justify-content: space-between; margin-bottom: 8px">
            <span style="font-weight: 600">{{ item.serviceItemName }}</span>
            <span style="font-size: 13px; color: #666">
              <template v-if="item.startTime">
                {{ item.startTime }} - {{ item.endTime }}（{{ item.duration }}分）
              </template>
              <template v-else>
                未设置时间
              </template>
            </span>
          </div>
          <el-form-item label="员工">
            <el-select v-model="item.staffId" placeholder="选择员工" filterable style="width: 100%">
              
              <el-option v-for="s in staffList" :key="s.id" :label="s.name" :value="s.id" />
              <el-option label="随机安排" value="__random__" />
            </el-select>
          </el-form-item>
          <el-form-item label="开始时间">
            <el-time-select v-model="item.startTime" start="00:00" end="23:55" step="00:05" placeholder="开始时间" style="width: 100%" />
          </el-form-item>
        </div>
      </el-form>
      <template #footer>
        <el-button @click="confirmVisible = false">取消</el-button>
        <el-button type="primary" :loading="confirmLoading" @click="handleConfirm">确认</el-button>
      </template>
    </el-dialog>

    <!-- Cancel Dialog -->
    <el-dialog v-model="cancelVisible" title="取消预约" width="500px" :close-on-click-modal="false">
      <el-form ref="cancelFormRef" :model="cancelForm" :rules="cancelRules" label-width="80px">
        <el-form-item label="取消原因" prop="reason">
          <el-input v-model="cancelForm.reason" type="textarea" :rows="4" placeholder="请填写取消原因" />
          <div style="display: flex; flex-wrap: wrap; gap: 8px; margin-top: 8px">
            <el-button size="small" @click="appendReason('行程变更')">行程变更</el-button>
            <el-button size="small" @click="appendReason('临时有事')">临时有事</el-button>
            <el-button size="small" @click="appendReason('客户取消')">客户取消</el-button>
            <el-button size="small" @click="appendReason('员工请假')">员工请假</el-button>
          </div>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="cancelVisible = false">返回</el-button>
        <el-button type="danger" :loading="cancelLoading" @click="handleCancel">确认取消</el-button>
      </template>
    </el-dialog>

    <!-- Detail Dialog -->
    <el-dialog v-model="detailVisible" title="预约详情" width="600px" :close-on-click-modal="false">
      <el-descriptions v-if="detailData" :column="2" border>
        <el-descriptions-item label="客户姓名" :span="1">{{ detailData.customerName }}</el-descriptions-item>
        <el-descriptions-item label="客户手机" :span="1">{{ detailData.customerPhone }}</el-descriptions-item>
        <el-descriptions-item label="门店" :span="1">{{ detailData.storeName }}</el-descriptions-item>
        <el-descriptions-item label="预约日期" :span="1">{{ formatDate(detailData.appointmentDate) }}</el-descriptions-item>
        <el-descriptions-item label="状态" :span="2">
          <el-tag :type="statusTagType(detailData.status)">{{ statusLabel(detailData.status) }}</el-tag>
        </el-descriptions-item>
        <el-descriptions-item label="总时长" :span="1">{{ detailData.totalDuration }} 分钟</el-descriptions-item>
        <el-descriptions-item label="备注" :span="2">{{ detailData.remark || '-' }}</el-descriptions-item>
        <el-descriptions-item v-if="detailData.cancelReason" label="取消原因" :span="2">{{ detailData.cancelReason }}</el-descriptions-item>
        <el-descriptions-item v-if="detailData.cancelBy" label="取消方" :span="2">{{ detailData.cancelBy === 'customer' ? '客户' : '商家' }}</el-descriptions-item>
      </el-descriptions>
      <el-divider />
      <div style="font-weight: 600; margin-bottom: 8px">服务项目</div>
      <el-table :data="detailData?.items || []" size="small">
        <el-table-column prop="serviceItemName" label="项目" />
        <el-table-column prop="staffName" label="员工" />
        <el-table-column prop="startTime" label="开始" width="80" />
        <el-table-column prop="endTime" label="结束" width="80" />
        <el-table-column prop="duration" label="时长" width="60">
          <template #default="{ row }">{{ row.duration }}分</template>
        </el-table-column>
      </el-table>
      <template #footer>
        <el-button type="success" v-if="detailData.status === 0" @click="handleDetailConfirm">预约确认</el-button>
        <el-button type="warning" v-if="detailData.status === 1" @click="handleDetailArrive">已上门</el-button>
        <el-button type="primary" v-if="detailData.status === 2" @click="handleDetailComplete">完成</el-button>
        <el-button type="info" v-if="detailData.status < 3" @click="openPostpone">延期</el-button>
        <el-button type="danger" v-if="detailData.status < 3" @click="handleDetailCancel">预约取消</el-button>
        <el-button @click="detailVisible = false">关闭</el-button>
      </template>
    </el-dialog>

    <!-- Postpone Dialog -->
    <el-dialog v-model="postponeVisible" title="延期预约" width="500px" :close-on-click-modal="false">
      <el-form ref="postponeFormRef" :model="postponeForm" :rules="postponeRules" label-width="100px">
        <el-form-item label="新日期" prop="appointmentDate">
          <el-date-picker v-model="postponeForm.appointmentDate" type="date" placeholder="选择新日期" :disabled-date="disabledPostponeDate" style="width: 100%" />
        </el-form-item>
        <el-form-item label="项目时间" prop="items">
          <div v-for="(item, idx) in postponeForm.items" :key="item.itemId" style="margin-bottom: 12px; padding: 8px; border: 1px solid #eee; border-radius: 6px">
            <div style="font-weight: 600; margin-bottom: 6px; font-size: 13px">{{ item.serviceItemName }}</div>
            <el-time-select
              v-model="item.startTime"
              start="00:00"
              end="23:55"
              step="00:05"
              placeholder="开始时间"
              style="width: 100%"
            />
          </div>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="postponeVisible = false">取消</el-button>
        <el-button type="primary" :loading="postponeLoading" @click="handlePostpone">确认延期</el-button>
      </template>
    </el-dialog>

    <!-- 预约二维码弹窗 -->
    <QrCodeDialog v-model="qrVisible" :tenant-id="authStore.userInfo?.tenantId" :tenant-name="authStore.tenantName" />
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { getReservationList, createReservation, confirmReservation, markArrived, completeReservation, cancelReservation, postponeReservation } from '../../../api/reservations'
import { getStoreList } from '../../../api/stores'
import { getServiceItemList } from '../../../api/service-items'
import QrCodeDialog from '../../../components/QrCodeDialog.vue'
import { getAllStaff } from '../../../api/staff'
import { useAuthStore } from '../../../stores/auth'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Delete, Plus, Promotion } from '@element-plus/icons-vue'

const authStore = useAuthStore()
const isFreeVersion = computed(() => authStore.packageId === 1)

const qrVisible = ref(false)

const loading = ref(false)
const list = ref([])
const total = ref(0)
const storeList = ref([])
const serviceItemList = ref([])
const staffList = ref([])
const dateRange = ref(null)

const query = reactive({
  page: 1,
  pageSize: 10,
  storeId: null,
  customerPhone: '',
  status: null,
  dateFrom: null,
  dateTo: null
})

const statusLabels = { 0: '待确认', 1: '已确认', 2: '已上门', 3: '已完成', 4: '已取消' }
const statusTagTypes = { 0: 'info', 1: 'primary', 2: 'warning', 3: 'success', 4: 'danger' }
function statusLabel(s) { return statusLabels[s] || '未知' }
function statusTagType(s) { return statusTagTypes[s] || 'info' }

function formatDate(val) {
  if (!val) return ''
  const d = new Date(val)
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`
}

function formatTime(val) {
  if (!val) return ''
  const d = new Date(val)
  return `${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`
}

// ---- Calendar View ----
const viewMode = ref('calendar')
const calYear = ref(2026)
const calMonth = ref(6) // 0-indexed
const calSelected = ref('')
const weekDays = ['日', '一', '二', '三', '四', '五', '六']
const calCells = ref([])
const calendarReservations = ref({})
const calendarDayReservations = ref([])
const calLoading = ref(false)
const calStoreFilter = ref(null)
const selectedDate = ref('')

const selectedDateLabel = computed(() => {
  if (!selectedDate.value) return '请选择日期'
  return formatDate(selectedDate.value)
})

const dotColors = { 0: '#BA7517', 1: '#0F6E56', 2: '#6C5CE7', 3: '#888780', 4: '#A32D2D' }
function dotColor(s) { return dotColors[s] || '#888780' }

function statusBadge(s) {
  const map = { 0: 'pending', 1: 'confirmed', 2: 'arrived', 3: 'done', 4: 'cancelled' }
  return map[s] || 'done'
}

function generateCalCells(year, month) {
  const firstDay = new Date(year, month, 1)
  const lastDay = new Date(year, month + 1, 0)
  const startWeekday = firstDay.getDay()
  const daysInMonth = lastDay.getDate()
  const today = new Date()
  const todayStr = formatDate(today)
  const cells = []

  // Previous month padding
  const prevLastDay = new Date(year, month, 0).getDate()
  for (let i = startWeekday - 1; i >= 0; i--) {
    const d = prevLastDay - i
    const date = formatDate(new Date(year, month - 1, d))
    cells.push({ day: d, date, isCurrent: false, isToday: date === todayStr })
  }

  // Current month
  for (let d = 1; d <= daysInMonth; d++) {
    const date = formatDate(new Date(year, month, d))
    cells.push({ day: d, date, isCurrent: true, isToday: date === todayStr })
  }

  // Next month padding (fill to 42)
  const remaining = 42 - cells.length
  for (let d = 1; d <= remaining; d++) {
    const date = formatDate(new Date(year, month + 1, d))
    cells.push({ day: d, date, isCurrent: false, isToday: date === todayStr })
  }

  return cells
}

function calMonthOffset(offset) {
  calMonth.value += offset
  if (calMonth.value < 0) { calMonth.value = 11; calYear.value-- }
  if (calMonth.value > 11) { calMonth.value = 0; calYear.value++ }
  calCells.value = generateCalCells(calYear.value, calMonth.value)
  loadCalendarMonth()
}

function calGoToday() {
  const now = new Date()
  calYear.value = now.getFullYear()
  calMonth.value = now.getMonth()
  calCells.value = generateCalCells(calYear.value, calMonth.value)
  selectCalendarDate(formatDate(now))
  loadCalendarMonth()
}

function calStatByStatus(status) {
  return calendarDayReservations.value.filter(r => r.status === status).length
}

async function switchToCalendar() {
  viewMode.value = 'calendar'
  const now = new Date()
  calYear.value = now.getFullYear()
  calMonth.value = now.getMonth()
  calCells.value = generateCalCells(calYear.value, calMonth.value)
  selectedDate.value = formatDate(now)
  calSelected.value = selectedDate.value
  await loadCalendarMonth()
}

function selectCalendarDate(dayStr) {
  selectedDate.value = dayStr
  calSelected.value = dayStr
  filterCalendarDayData()
}

function filterCalendarDayData() {
  const raw = calendarReservations.value[selectedDate.value] || []
  if (calStoreFilter.value) {
    calendarDayReservations.value = raw.filter(r => r.storeId === calStoreFilter.value)
  } else {
    calendarDayReservations.value = raw
  }
}

async function loadCalendarMonth() {
  calLoading.value = true
  try {
    const monthStart = new Date(calYear.value, calMonth.value, 1)
    const monthEnd = new Date(calYear.value, calMonth.value + 1, 0)

    const params = {
      page: 1,
      pageSize: 999,
      dateFrom: monthStart.toISOString(),
      dateTo: monthEnd.toISOString(),
      storeId: query.storeId || undefined,
      customerPhone: query.customerPhone || undefined,
      status: query.status || undefined
    }
    Object.keys(params).forEach(k => { if (params[k] === undefined || params[k] === '') delete params[k] })

    const res = await getReservationList(params)
    const data = res.data || []

    // Group by date
    const grouped = {}
    for (const r of data) {
      const dateKey = formatDate(r.appointmentDate)
      if (!grouped[dateKey]) grouped[dateKey] = []
      grouped[dateKey].push(r)
    }
    calendarReservations.value = grouped
    filterCalendarDayData()
  } catch {
    calendarReservations.value = {}
    calendarDayReservations.value = []
  } finally {
    calLoading.value = false
  }
}

function search() {
  query.page = 1
  if (dateRange.value) {
    query.dateFrom = dateRange.value[0]
    query.dateTo = dateRange.value[1]
  } else {
    query.dateFrom = null
    query.dateTo = null
  }
  fetchData()
}

function resetSearch() {
  query.storeId = null
  query.customerPhone = ''
  query.status = null
  query.dateFrom = null
  query.dateTo = null
  dateRange.value = null
  query.page = 1
  fetchData()
}

async function fetchData() {
  loading.value = true
  try {
    const params = { ...query }
    Object.keys(params).forEach(k => { if (params[k] === null || params[k] === '') delete params[k] })
    const res = await getReservationList(params)
    list.value = res.data || []
    total.value = res.total || 0
  } catch {
    list.value = []
    total.value = 0
  } finally {
    loading.value = false
  }
}

// Create
const createVisible = ref(false)
const submitLoading = ref(false)
const createFormRef = ref(null)
const createForm = reactive({
  storeId: null,
  customerName: '',
  customerPhone: '',
  appointmentDate: null,
  items: [],
  remark: ''
})
const createRules = {
  storeId: [{ required: true, message: '请选择门店', trigger: 'change' }],
  appointmentDate: [{ required: true, message: '请选择日期', trigger: 'change' }]
}

function addItem() {
  createForm.items.push({ serviceItemId: null, staffId: null, startTime: null })
}

function removeItem(idx) {
  createForm.items.splice(idx, 1)
}

function getServiceItemDuration(serviceItemId) {
  const item = serviceItemList.value.find(s => s.id === serviceItemId)
  return item ? item.duration : 0
}

function calcEndTime(item) {
  if (!item.startTime || !item.serviceItemId) return ''
  const dur = getServiceItemDuration(item.serviceItemId)
  if (!dur) return ''
  const [h, m] = item.startTime.split(':').map(Number)
  const totalMin = h * 60 + m + dur
  const endH = Math.floor(totalMin / 60) % 24
  const endM = totalMin % 60
  return `${String(endH).padStart(2, '0')}:${String(endM).padStart(2, '0')}`
}

function getStoreBusinessHours(storeId) {
  const store = storeList.value.find(s => s.id === storeId)
  return store?.businessHours || ''
}

function onStoreChange() {
  // Clear items when store changes to avoid stale data
}

function onServiceItemChange(idx) {
  // Clear time if duration changes
  const item = createForm.items[idx]
  if (item.startTime && !getServiceItemDuration(item.serviceItemId)) {
    item.startTime = null
  }
}

function openCreate(dateStr) {
  createForm.storeId = storeList.value.length === 1 ? storeList.value[0].id : null
  createForm.customerName = ''
  createForm.customerPhone = ''
  createForm.appointmentDate = dateStr ? new Date(dateStr) : null
  createForm.items = [{ serviceItemId: null, staffId: null, startTime: null }]
  createForm.remark = ''
  createVisible.value = true
}

async function handleCreate() {
  const valid = await createFormRef.value.validate().catch(() => false)
  if (!valid) return
  if (!createForm.customerName || !createForm.customerPhone) {
    ElMessage.error('请填写客户信息')
    return
  }
  if (createForm.items.length === 0 || createForm.items.some(item => !item.serviceItemId)) {
    ElMessage.error('请为每个项目选择服务项目')
    return
  }
  if (createForm.items.some(item => !item.startTime)) {
    ElMessage.error('请为每个项目选择开始时间')
    return
  }

  // Check business hours for each item
  const businessHours = getStoreBusinessHours(createForm.storeId)
  if (businessHours) {
    const match = businessHours.match(/(\d{2}:\d{2})\s*-\s*(\d{2}:\d{2})/)
    if (match) {
      const openTime = match[1]
      const closeTime = match[2]
      for (const item of createForm.items) {
        const endTime = calcEndTime(item)
        if (item.startTime < openTime || (endTime && endTime > closeTime)) {
          try {
            await ElMessageBox.confirm(
              `预约时间 ${item.startTime}-${endTime} 超出营业范围（${businessHours}），是否继续？`,
              '营业时间提醒',
              { confirmButtonText: '继续创建', cancelButtonText: '取消', type: 'warning' }
            )
          } catch {
            return // User cancelled
          }
          break // Only show once
        }
      }
    }
  }

  submitLoading.value = true
  try {
    await createReservation({
      storeId: createForm.storeId,
      customerName: createForm.customerName,
      customerPhone: createForm.customerPhone,
      appointmentDate: createForm.appointmentDate,
      remark: createForm.remark,
      items: createForm.items.map(item => ({
        serviceItemId: item.serviceItemId,
        staffId: item.staffId === '__random__' || item.staffId === null || item.staffId === '' ? null : Number(item.staffId),
        startTime: item.startTime
      }))
    })
    ElMessage.success('预约创建成功')
    createVisible.value = false
    fetchData()
  } catch {
    // handled by interceptor
  } finally {
    submitLoading.value = false
  }
}

// Confirm
const confirmVisible = ref(false)
const confirmLoading = ref(false)
const confirmFormRef = ref(null)
const confirmItems = ref([])
const currentReservationId = ref(null)

function openConfirm(row) {
  currentReservationId.value = row.id
  confirmItems.value = (row.items || []).map(item => ({
    itemId: item.id,
    serviceItemName: item.serviceItemName,
    staffId: item.staffId === '__random__' ? null : (item.staffId || null),
    startTime: item.startTime || null,
    endTime: item.endTime || null,
    duration: item.duration || 0
  }))
  confirmVisible.value = true
}

async function handleConfirm() {
  for (const item of confirmItems.value) {
    if (!item.startTime) {
      ElMessage.error(`请为「${item.serviceItemName}」选择开始时间`)
      return
    }
  }
  confirmLoading.value = true
  try {
    await confirmReservation(currentReservationId.value, {
      items: confirmItems.value.map(item => ({
        itemId: item.itemId,
        staffId: item.staffId === '__random__' || item.staffId === null || item.staffId === '' ? null : Number(item.staffId),
        startTime: item.startTime
      }))
    })
    ElMessage.success('已确认')
    confirmVisible.value = false
    // 重新获取数据刷新列表和日历
    await fetchData()
    await loadCalendarMonth()
  } catch {
    // handled by interceptor
  } finally {
    confirmLoading.value = false
  }
}

// Arrive
async function handleArrive(row) {
  try {
    await markArrived(row.id)
    ElMessage.success('已标记为已上门')
    fetchData()
  } catch {}
}

// Complete
async function handleComplete(row) {
  try {
    await completeReservation(row.id)
    ElMessage.success('已完成')
    fetchData()
  } catch {}
}

// Cancel
const cancelVisible = ref(false)
const cancelLoading = ref(false)
const cancelFormRef = ref(null)
const cancelForm = reactive({ reason: '' })
const cancelRules = { reason: [{ required: true, message: '请填写取消原因', trigger: 'blur' }] }
const cancelReservationId = ref(null)

function appendReason(text) {
  if (cancelForm.reason) {
    // 检查是否已存在
    const parts = cancelForm.reason.split('；').filter(p => p.trim())
    const idx = parts.findIndex(p => p.trim() === text)
    if (idx >= 0) {
      // 已存在，删除自身
      parts.splice(idx, 1)
      cancelForm.reason = parts.join('；')
    } else {
      // 不存在，追加
      parts.push(text)
      cancelForm.reason = parts.join('；')
    }
  } else {
    cancelForm.reason = text
  }
}

function openCancel(row) {
  cancelReservationId.value = row.id
  cancelForm.reason = ''
  cancelVisible.value = true
}

async function handleCancel() {
  const valid = await cancelFormRef.value.validate().catch(() => false)
  if (!valid) return
  cancelLoading.value = true
  try {
    const reason = cancelForm.reason.trim()
    if (!reason) {
      ElMessage.warning('请填写取消原因')
      cancelLoading.value = false
      return
    }
    await cancelReservation(cancelReservationId.value, { reason, cancelBy: 'merchant' })
    ElMessage.success('已取消')
    cancelVisible.value = false
    fetchData()
    loadCalendarMonth()
  } catch {
    // handled by interceptor
  } finally {
    cancelLoading.value = false
  }
}

// Detail
const detailVisible = ref(false)
const detailData = ref(null)

function openDetail(row) {
  detailData.value = row
  detailVisible.value = true
}

function handleDetailConfirm() {
  const row = detailData.value
  if (!row) return
  // 如果有多项目且未分配员工/时间的，走确认弹窗
  if (row.items && row.items.length > 0 && row.items.some(it => !it.staffId || !it.startTime)) {
    detailVisible.value = false
    openConfirm(row)
  } else {
    // 直接确认
    detailVisible.value = false
    ElMessageBox.confirm('确认该预约？', '提示', { type: 'warning' }).then(async () => {
      try {
        await confirmReservation(row.id, { items: [] })
        ElMessage.success('已确认')
        await fetchData()
        await loadCalendarMonth()
      } catch {
        // handled by interceptor
      }
    }).catch(() => {})
  }
}

function handleDetailCancel() {
  const row = detailData.value
  if (!row) return
  detailVisible.value = false
  if (row.cancelReason || row.cancelBy) {
    // 已取消的不可再取消
    return
  }
  openCancel(row)
}

function handleDetailArrive() {
  const row = detailData.value
  if (!row) return
  detailVisible.value = false
  ElMessageBox.confirm('确认该客户已上门？', '提示', { type: 'warning' }).then(async () => {
    try {
      await markArrived(row.id)
      ElMessage.success('已标记为已上门')
      await fetchData()
      await loadCalendarMonth()
    } catch {
      // handled by interceptor
    }
  }).catch(() => {})
}

function handleDetailComplete() {
  const row = detailData.value
  if (!row) return
  detailVisible.value = false
  ElMessageBox.confirm('确认完成该服务？', '提示', { type: 'warning' }).then(async () => {
    try {
      await completeReservation(row.id)
      ElMessage.success('已完成')
      await fetchData()
      await loadCalendarMonth()
    } catch {
      // handled by interceptor
    }
  }).catch(() => {})
}

// Postpone
const postponeVisible = ref(false)
const postponeLoading = ref(false)
const postponeFormRef = ref(null)
const postponeForm = reactive({
  appointmentDate: null,
  items: []
})
const postponeRules = {
  appointmentDate: [{ required: true, message: '请选择新日期', trigger: 'change' }],
  items: [{
    validator: (rule, value, callback) => {
      if (!value || value.length === 0 || value.some(it => !it.startTime)) {
        callback(new Error('请为每个项目选择开始时间'))
      } else {
        callback()
      }
    },
    trigger: 'change'
  }]
}

function disabledPostponeDate(date) {
  return date.getTime() < Date.now() - 86400000
}

function openPostpone() {
  const row = detailData.value
  if (!row) return
  currentReservationId.value = row.id
  postponeForm.appointmentDate = null
  postponeForm.items = (row.items || []).map(item => ({
    itemId: item.id,
    serviceItemName: item.serviceItemName,
    startTime: item.startTime || ''
  }))
  detailVisible.value = false
  postponeVisible.value = true
}

async function handlePostpone() {
  const valid = await postponeFormRef.value.validate().catch(() => false)
  if (!valid) return
  postponeLoading.value = true
  try {
    await postponeReservation(currentReservationId.value, {
      appointmentDate: postponeForm.appointmentDate,
      items: postponeForm.items.map(item => ({
        itemId: item.itemId,
        startTime: item.startTime
      }))
    })
    ElMessage.success('已延期')
    postponeVisible.value = false
    await fetchData()
    await loadCalendarMonth()
  } catch {
    // handled by interceptor
  } finally {
    postponeLoading.value = false
  }
}

onMounted(async () => {
  const [storesRes, staffRes, servicesRes] = await Promise.all([
    getStoreList({ page: 1, pageSize: 999 }),
    getAllStaff(),
    getServiceItemList({ page: 1, pageSize: 999 })
  ])
  storeList.value = storesRes.data || []
  staffList.value = staffRes.data || []
  serviceItemList.value = servicesRes.data || []
  const now = new Date()
  calYear.value = now.getFullYear()
  calMonth.value = now.getMonth()
  calCells.value = generateCalCells(calYear.value, calMonth.value)
  selectedDate.value = formatDate(now)
  calSelected.value = selectedDate.value
  await Promise.all([fetchData(), loadCalendarMonth()])
})
</script>
<style scoped>
.create-item-row {
  display: flex;
  gap: 8px;
  margin-bottom: 8px;
  align-items: center;
  flex-wrap: wrap;
}

.time-preview {
  font-size: 12px;
  color: #909399;
  white-space: nowrap;
}

:deep(.el-divider) { margin: 16px 0; }

.table-actions {
  display: flex;
  align-items: center;
  margin-bottom: 16px;
}

/* ===== Calendar View ===== */

.cal-wrap {
  display: flex;
  gap: 14px;
  align-items: flex-start;
  margin-top: 16px;
}

.cal-panel {
  flex: 0 1 1200px;
  max-width: 1200px;
  min-width: 0;
}

.cal-detail {
  flex: 1 1 360px;
  min-width: 320px;
  background: #fff;
  border: 1px solid #E7E5DF;
  border-radius: 14px;
  padding: 20px;
}

/* Top bar */
.cal-top {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 16px;
}

.cal-nav-btn {
  width: 34px;
  height: 34px;
  border: 1px solid #E7E5DF;
  border-radius: 8px;
  background: #fff;
  font-size: 18px;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #2C2C2A;
  transition: all 0.15s;
}

.cal-nav-btn:hover {
  background: #F3F1FE;
  border-color: #6C5CE7;
  color: #6C5CE7;
}

.cal-month {
  font-size: 18px;
  font-weight: 700;
  color: #2C2C2A;
  min-width: 140px;
  text-align: center;
}

.cal-today-btn {
  margin-left: 4px;
  padding: 6px 14px;
  border: 1px solid #E7E5DF;
  border-radius: 8px;
  background: #fff;
  font-size: 13px;
  cursor: pointer;
  color: #2C2C2A;
  transition: all 0.15s;
}

.cal-add-btn {
  margin-left: 8px;
}

.cal-qr-btn {
  margin-left: 8px;
}

.cal-today-btn:hover {
  background: #F3F1FE;
  border-color: #6C5CE7;
  color: #6C5CE7;
}

.cal-spacer {
  flex: 1;
}

.cal-legend {
  display: flex;
  gap: 16px;
  font-size: 12px;
  color: #6B6B68;
}

.cal-legend span {
  display: flex;
  align-items: center;
  gap: 4px;
}

.cal-dot {
  width: 8px;
  height: 8px;
  border-radius: 50%;
  display: inline-block;
}

/* Week header */
.cal-week {
  display: grid;
  grid-template-columns: repeat(7, 1fr);
  background: #FAF9F6;
  border: 1px solid #E7E5DF;
  border-bottom: none;
  border-radius: 14px 14px 0 0;
}

.cal-week div {
  padding: 10px 0;
  text-align: center;
  font-size: 12px;
  font-weight: 600;
  color: #6B6B68;
  border-right: 1px solid #E7E5DF;
}

.cal-week div:last-child { border-right: none; }

/* Grid */
.cal-grid-wrap {
  border: 1px solid #E7E5DF;
  border-radius: 0 0 14px 14px;
  overflow: hidden;
  background: #fff;
}

.cal-grid {
  display: grid;
  grid-template-columns: repeat(7, 1fr);
}

.cal-cell {
  min-height: 104px;
  padding: 8px;
  border-right: 1px solid #F0EFEA;
  border-bottom: 1px solid #F0EFEA;
  cursor: pointer;
  transition: background 0.1s;
  position: relative;
}

.cal-cell:nth-child(7n) { border-right: none; }

.cal-cell:hover {
  background: #FBFAF8;
}

.cal-cell.out {
  background: #FCFBF9;
}

.cal-cell.out .cal-d {
  color: #C5C4BF;
}

.cal-cell.today {
  box-shadow: inset 0 0 0 2px #6C5CE7;
}

.cal-cell.sel {
  background: #F3F1FE;
}

.cal-d {
  font-size: 14px;
  font-weight: 500;
  color: #2C2C2A;
  margin-bottom: 4px;
}

.cal-d-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 4px;
}

.cal-d-row .cal-d {
  margin-bottom: 0;
}

.cal-cell-add {
  width: 18px;
  height: 18px;
  border: none;
  border-radius: 50%;
  background: #6C5CE7;
  color: #fff;
  font-size: 14px;
  line-height: 1;
  cursor: pointer;
  display: none;
  align-items: center;
  justify-content: center;
  padding: 0;
  transition: background 0.15s, transform 0.15s;
}

.cal-cell-add:hover {
  background: #5a4ad8;
  transform: scale(1.08);
}

.cal-cell:hover .cal-cell-add {
  display: flex;
}

/* Event chips */
.cal-events {
  display: flex;
  flex-direction: column;
  gap: 2px;
}

.cal-ev {
  display: flex;
  align-items: center;
  gap: 4px;
  padding: 2px 6px;
  border-radius: 6px;
  font-size: 11px;
  cursor: pointer;
  transition: background 0.15s;
  border: 1px solid #E7E5DF;
  background: #fff;
  overflow: hidden;
}

.cal-ev:hover {
  background: #F3F1FE;
  border-color: #6C5CE7;
}

.cal-dot-sm {
  width: 6px;
  height: 6px;
  border-radius: 50%;
  flex-shrink: 0;
}

.cal-ev-time {
  color: #6B6B68;
  flex-shrink: 0;
  font-weight: 500;
}

.cal-ev-name {
  color: #2C2C2A;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.cal-more {
  font-size: 11px;
  color: #6C5CE7;
  padding: 2px 6px;
  cursor: pointer;
  font-weight: 500;
}

.cal-more:hover {
  text-decoration: underline;
}

/* Detail sidebar */
.dh {
  display: flex;
  justify-content: space-between;
  align-items: baseline;
  margin-bottom: 16px;
}

.dh-title {
  font-size: 16px;
  font-weight: 700;
  color: #2C2C2A;
}

.dh-count {
  font-size: 13px;
  color: #6B6B68;
}

/* Stat cards */
.cal-stat {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 8px;
  margin-bottom: 20px;
}

.cs {
  background: #F7F6F3;
  border-radius: 10px;
  padding: 12px 8px;
  text-align: center;
}

.cs-l {
  font-size: 11px;
  color: #6B6B68;
  margin-bottom: 4px;
}

.cs-v {
  font-size: 20px;
  font-weight: 700;
}

/* Reservation cards */
.cal-empty {
  text-align: center;
  padding: 48px 0;
  color: #C5C4BF;
  font-size: 14px;
}

.cal-list {
  display: flex;
  flex-direction: column;
  gap: 8px;
  max-height: 460px;
  overflow-y: auto;
}

.cal-card {
  border: 1px solid #E7E5DF;
  border-radius: 10px;
  padding: 12px;
  cursor: pointer;
  transition: all 0.15s;
  background: #fff;
}

.cal-card:hover {
  border-color: #6C5CE7;
  box-shadow: 0 2px 8px rgba(108, 92, 231, 0.08);
}

.cal-card-top {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 6px;
}

.cal-card-time {
  font-size: 14px;
  font-weight: 600;
  color: #6C5CE7;
}

.cal-card-body {
  display: flex;
  gap: 8px;
  align-items: center;
  margin-bottom: 4px;
}

.cal-card-name {
  font-size: 14px;
  font-weight: 600;
  color: #2C2C2A;
}

.cal-card-phone {
  font-size: 12px;
  color: #6B6B68;
}

.cal-card-items {
  display: flex;
  flex-wrap: wrap;
  gap: 4px;
}

.cal-card-svc {
  font-size: 12px;
  color: #6B6B68;
  background: #F7F6F3;
  padding: 2px 8px;
  border-radius: 4px;
}

.cal-store-filter {
  margin-bottom: 14px;
}

/* Status badges */
.badge {
  font-size: 11px;
  padding: 2px 8px;
  border-radius: 4px;
  font-weight: 500;
}

.badge.pending {
  background: #FEF3D7;
  color: #BA7517;
}

.badge.confirmed {
  background: #E0F2E9;
  color: #0F6E56;
}

.badge.arrived {
  background: #F3F1FE;
  color: #6C5CE7;
}

.badge.done {
  background: #F0EFEA;
  color: #6B6B68;
}

.badge.cancelled {
  background: #FBE6E6;
  color: #A32D2D;
}
</style>