<template>
  <div class="app-container">
    <el-card shadow="never">
      <template #header>
        <div class="card-header">
          <span>预约设置</span>
          <div class="header-actions">
            <el-button :disabled="!storeId" @click="openQuickSetup">快捷设置</el-button>
            <el-button :disabled="!storeId" @click="openBatchSetup">批量设置</el-button>
            <el-button type="primary" :loading="saving" :disabled="!storeId" @click="handleSave">保存设置</el-button>
          </div>
        </div>
      </template>

      <!-- 门店选择 -->
      <el-form :inline="true" class="store-select-form">
        <el-form-item label="选择门店">
          <el-select v-model="storeId" placeholder="请选择门店" @change="loadRule" style="width: 240px">
            <el-option
              v-for="s in stores"
              :key="s.id"
              :label="s.storeName"
              :value="s.id"
            />
          </el-select>
        </el-form-item>
        <el-form-item v-if="currentBusinessHours">
          <span class="business-hours">门店营业时间：{{ currentBusinessHours }}</span>
        </el-form-item>
      </el-form>

      <el-alert
        v-if="storeId"
        type="info"
        :closable="false"
        show-icon
        style="margin-bottom: 16px"
      >
        <template #title>
          每天可设置是否可预约及多个时间段。时间段为空表示使用门店营业时间作为可预约时段。
        </template>
      </el-alert>

      <!-- 规则列表 -->
      <div v-if="storeId">
        <div v-for="rule in rules" :key="rule.weekday" class="rule-row">
          <div class="rule-day">
            <span class="day-name">{{ weekdayName(rule.weekday) }}</span>
            <el-switch v-model="rule.isAvailable" active-text="可预约" inactive-text="不可预约" />
          </div>
          <div class="rule-slots" v-if="rule.isAvailable">
            <div class="slots-grid">
              <div v-for="(slot, idx) in visibleSlots(rule)" :key="idx" class="slot-item">
                <el-time-select
                  v-model="slot.start"
                  :max-time="slot.end"
                  placeholder="开始时间"
                  start="00:00"
                  step="00:30"
                  end="23:30"
                  class="slot-time"
                />
                <span class="slot-sep">~</span>
                <el-time-select
                  v-model="slot.end"
                  :min-time="slot.start"
                  placeholder="结束时间"
                  start="00:00"
                  step="00:30"
                  end="23:30"
                  class="slot-time"
                />
                <el-button type="danger" text @click="removeSlot(rule, idx)" class="slot-del">
                  <el-icon><Delete /></el-icon>
                </el-button>
              </div>
            </div>
            <div class="rule-slots-actions">
              <el-button
                v-if="rule.timeSlots.length > COLLAPSE_THRESHOLD"
                type="primary"
                link
                @click="toggleExpand(rule.weekday)"
              >
                {{ isExpanded(rule.weekday) ? '收起' : `更多（共 ${rule.timeSlots.length} 个）` }}
                <el-icon class="el-icon--right">
                  <ArrowUp v-if="isExpanded(rule.weekday)" />
                  <ArrowDown v-else />
                </el-icon>
              </el-button>
              <el-button type="primary" text @click="addSlot(rule)">
                <el-icon><Plus /></el-icon> 添加时间段
              </el-button>
            </div>
          </div>
          <div v-else class="rule-closed">当天不可预约</div>
        </div>
      </div>

      <el-empty v-else description="请先选择门店" />
    </el-card>

    <!-- Dialog: 快捷设置 -->
    <el-dialog v-model="quickDialogVisible" title="快捷设置" width="560px">
      <el-alert
        type="info"
        :closable="false"
        show-icon
        style="margin-bottom: 16px"
      >
        <template #title>
          根据起止时间和时间间隔，自动切分生成多个时间段，应用到选定的星期。
        </template>
      </el-alert>
      <el-form :model="quickForm" label-width="90px">
        <el-form-item label="开始时间">
          <el-time-select
            v-model="quickForm.start"
            start="00:00"
            step="00:15"
            end="23:45"
            placeholder="开始时间"
            style="width: 200px"
          />
        </el-form-item>
        <el-form-item label="结束时间">
          <el-time-select
            v-model="quickForm.end"
            :min-time="quickForm.start"
            start="00:00"
            step="00:15"
            end="23:45"
            placeholder="结束时间"
            style="width: 200px"
          />
        </el-form-item>
        <el-form-item label="时间间隔">
          <el-radio-group v-model="quickForm.interval">
            <el-radio-button :value="30">30分钟</el-radio-button>
            <el-radio-button :value="45">45分钟</el-radio-button>
            <el-radio-button :value="60">1小时</el-radio-button>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="应用范围">
          <el-radio-group v-model="quickForm.scope">
            <el-radio value="selected">指定星期</el-radio>
            <el-radio value="all">所有可预约星期</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="quickForm.scope === 'selected'" label="目标星期">
          <el-checkbox-group v-model="quickForm.targetDays">
            <el-checkbox
              v-for="r in rules"
              :key="r.weekday"
              :label="r.weekday"
              :value="r.weekday"
            >{{ weekdayName(r.weekday) }}</el-checkbox>
          </el-checkbox-group>
        </el-form-item>
        <el-form-item label="预览">
          <div class="preview-slots">
            <el-tag
              v-for="(s, i) in previewSlots"
              :key="i"
              type="info"
              closable
              class="slot-tag"
              @close="removePreviewSlot(i)"
            >{{ s.start }} ~ {{ s.end }}</el-tag>
            <span v-if="previewSlots.length === 0" class="empty-tip">无法生成时间段，请检查时间范围</span>
          </div>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="quickDialogVisible = false">取消</el-button>
        <el-button type="primary" :disabled="previewSlots.length === 0" @click="applyQuickSetup">应用</el-button>
      </template>
    </el-dialog>

    <!-- Dialog: 批量设置 -->
    <el-dialog v-model="batchDialogVisible" title="批量设置" width="520px">
      <el-form :model="batchForm" label-width="90px">
        <el-form-item label="源星期">
          <el-select v-model="batchForm.sourceDay" style="width: 200px">
            <el-option
              v-for="r in rules"
              :key="r.weekday"
              :label="weekdayName(r.weekday)"
              :value="r.weekday"
            />
          </el-select>
        </el-form-item>
        <el-form-item v-if="sourceDayPreview" label="源天配置">
          <div class="preview-slots">
            <el-tag v-if="!sourceDayPreview.isAvailable" type="danger">不可预约</el-tag>
            <template v-else>
              <el-tag
                v-for="(s, i) in sourceDayPreview.timeSlots"
                :key="i"
                type="info"
                class="slot-tag"
              >{{ s.start }} ~ {{ s.end }}</el-tag>
              <span v-if="sourceDayPreview.timeSlots.length === 0" class="empty-tip">无时间段（使用门店营业时间）</span>
            </template>
          </div>
        </el-form-item>
        <el-form-item label="复制内容">
          <el-checkbox-group v-model="batchForm.copyFields">
            <el-checkbox label="timeSlots" value="timeSlots">时间段</el-checkbox>
            <el-checkbox label="isAvailable" value="isAvailable">可预约状态</el-checkbox>
          </el-checkbox-group>
        </el-form-item>
        <el-form-item label="目标星期">
          <el-checkbox-group v-model="batchForm.targetDays">
            <el-checkbox
              v-for="r in rules"
              :key="r.weekday"
              :label="r.weekday"
              :value="r.weekday"
              :disabled="r.weekday === batchForm.sourceDay"
            >{{ weekdayName(r.weekday) }}</el-checkbox>
          </el-checkbox-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="batchDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="applyBatchSetup">应用</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, computed, reactive, watch, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { ArrowDown, ArrowUp, Delete, Plus } from '@element-plus/icons-vue'
import { getStoreList } from '@/api/stores'
import { getBookingRule, saveBookingRule } from '@/api/booking-rule'

const WEEKDAY_NAMES = ['', '周一', '周二', '周三', '周四', '周五', '周六', '周日']

const stores = ref([])
const storeId = ref('')
const currentBusinessHours = ref('')
const rules = ref([])
const loading = ref(false)
const saving = ref(false)

function weekdayName(day) {
  return WEEKDAY_NAMES[day] || `未知(${day})`
}

// 时间字符串 <-> 分钟数互转
function timeToMinutes(t) {
  const [h, m] = t.split(':').map(Number)
  return h * 60 + m
}

function minutesToTime(min) {
  const h = Math.floor(min / 60)
  const m = min % 60
  return `${String(h).padStart(2, '0')}:${String(m).padStart(2, '0')}`
}

// ============ 时间段折叠展开 ============
const COLLAPSE_THRESHOLD = 3 // 超过此数量时折叠
const expandedDays = ref(new Set())

function isExpanded(weekday) {
  return expandedDays.value.has(weekday)
}

function toggleExpand(weekday) {
  const next = new Set(expandedDays.value)
  if (next.has(weekday)) {
    next.delete(weekday)
  } else {
    next.add(weekday)
  }
  expandedDays.value = next
}

function visibleSlots(rule) {
  if (rule.timeSlots.length <= COLLAPSE_THRESHOLD) return rule.timeSlots
  return isExpanded(rule.weekday) ? rule.timeSlots : rule.timeSlots.slice(0, COLLAPSE_THRESHOLD)
}

async function loadStores() {
  try {
    const res = await getStoreList({ page: 1, pageSize: 100 })
    stores.value = res.data || []
    if (stores.value.length > 0 && !storeId.value) {
      storeId.value = stores.value[0].id
      loadRule()
    }
  } catch {
    // 错误已由拦截器提示
  }
}

async function loadRule() {
  if (!storeId.value) return
  loading.value = true
  try {
    const res = await getBookingRule(storeId.value)
    const data = res.data
    currentBusinessHours.value = data.businessHours || ''
    // 后端返回 7 天，把 timeSlots 转成对象数组方便编辑
    rules.value = (data.rules || []).map(r => ({
      weekday: r.weekday,
      isAvailable: r.isAvailable,
      timeSlots: (r.timeSlots || []).map(s => ({ start: s[0], end: s[1] }))
    }))
  } catch {
    rules.value = []
  } finally {
    loading.value = false
  }
}

function addSlot(rule) {
  rule.timeSlots.push({ start: '09:00', end: '12:00' })
}

function removeSlot(rule, idx) {
  rule.timeSlots.splice(idx, 1)
}

async function handleSave() {
  if (!storeId.value) return
  saving.value = true
  try {
    await saveBookingRule({
      storeId: storeId.value,
      rules: rules.value.map(r => ({
        weekday: r.weekday,
        isAvailable: r.isAvailable,
        timeSlots: r.isAvailable ? r.timeSlots : []
      }))
    })
    ElMessage.success('保存成功')
  } catch {
    // 错误已由拦截器提示
  } finally {
    saving.value = false
  }
}

// ============ 快捷设置 ============
const quickDialogVisible = ref(false)
const quickForm = reactive({
  start: '09:00',
  end: '22:00',
  interval: 30, // 分钟
  scope: 'selected', // selected | all
  targetDays: []
})

// 按时间间隔切分生成时间段（参数变化时自动重新生成；用户也可手动删除单个时段）
const previewSlots = ref([])

function generatePreviewSlots() {
  const startMin = timeToMinutes(quickForm.start)
  const endMin = timeToMinutes(quickForm.end)
  if (endMin <= startMin) {
    previewSlots.value = []
    return
  }

  const slots = []
  let cur = startMin
  while (cur + quickForm.interval <= endMin) {
    slots.push({
      start: minutesToTime(cur),
      end: minutesToTime(cur + quickForm.interval)
    })
    cur += quickForm.interval
  }
  previewSlots.value = slots
}

watch(
  () => [quickForm.start, quickForm.end, quickForm.interval],
  generatePreviewSlots,
  { immediate: true }
)

function removePreviewSlot(idx) {
  previewSlots.value.splice(idx, 1)
}

function openQuickSetup() {
  if (!storeId.value) return
  // 默认选中所有可预约的星期
  quickForm.targetDays = rules.value
    .filter(r => r.isAvailable)
    .map(r => r.weekday)
  quickDialogVisible.value = true
}

function applyQuickSetup() {
  const slots = previewSlots.value
  if (slots.length === 0) {
    ElMessage.warning('无法生成时间段，请检查时间范围')
    return
  }

  let targetDays = []
  if (quickForm.scope === 'all') {
    targetDays = rules.value.filter(r => r.isAvailable).map(r => r.weekday)
  } else {
    targetDays = [...quickForm.targetDays]
  }

  if (targetDays.length === 0) {
    ElMessage.warning('请选择目标星期')
    return
  }

  const slotsCopy = slots.map(s => ({ ...s }))
  rules.value.forEach(r => {
    if (targetDays.includes(r.weekday)) {
      r.isAvailable = true
      r.timeSlots = slotsCopy.map(s => ({ ...s }))
    }
  })

  ElMessage.success(`已应用到 ${targetDays.length} 个星期`)
  quickDialogVisible.value = false
}

// ============ 批量设置 ============
const batchDialogVisible = ref(false)
const batchForm = reactive({
  sourceDay: 1,
  targetDays: [],
  copyFields: ['timeSlots', 'isAvailable']
})

const sourceDayPreview = computed(() =>
  rules.value.find(r => r.weekday === batchForm.sourceDay)
)

function openBatchSetup() {
  if (!storeId.value) return
  // 默认源天：第一个可预约且有时间段的天，否则第一个天
  const firstWithData = rules.value.find(r => r.isAvailable && r.timeSlots.length > 0)
  batchForm.sourceDay = (firstWithData || rules.value[0] || { weekday: 1 }).weekday
  // 默认目标：源天之外的所有天
  batchForm.targetDays = rules.value
    .filter(r => r.weekday !== batchForm.sourceDay)
    .map(r => r.weekday)
  batchForm.copyFields = ['timeSlots', 'isAvailable']
  batchDialogVisible.value = true
}

function applyBatchSetup() {
  if (batchForm.targetDays.length === 0) {
    ElMessage.warning('请选择目标星期')
    return
  }
  if (batchForm.copyFields.length === 0) {
    ElMessage.warning('请选择复制内容')
    return
  }

  const source = rules.value.find(r => r.weekday === batchForm.sourceDay)
  if (!source) return

  let count = 0
  rules.value.forEach(r => {
    if (batchForm.targetDays.includes(r.weekday)) {
      if (batchForm.copyFields.includes('isAvailable')) {
        r.isAvailable = source.isAvailable
      }
      if (batchForm.copyFields.includes('timeSlots')) {
        if (source.isAvailable) {
          r.isAvailable = true
          r.timeSlots = source.timeSlots.map(s => ({ ...s }))
        } else {
          // 源天不可预约，仅复制时间段时清空
          r.timeSlots = []
        }
      }
      count++
    }
  })

  ElMessage.success(`已复制到 ${count} 个星期`)
  batchDialogVisible.value = false
}

onMounted(() => {
  loadStores()
})
</script>

<style scoped>
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.header-actions {
  display: flex;
  gap: 8px;
}

.preview-slots {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
  align-items: center;
}

.slot-tag {
  margin: 0;
}

.empty-tip {
  color: #94A3B8;
  font-size: 13px;
}

.store-select-form {
  margin-bottom: 8px;
}

.business-hours {
  color: #94A3B8;
  font-size: 14px;
}

.rule-row {
  display: flex;
  align-items: flex-start;
  gap: 24px;
  padding: 16px 0;
  border-bottom: 1px solid #F1F5F9;
}

.rule-row:last-child {
  border-bottom: none;
}

.rule-day {
  width: 180px;
  flex-shrink: 0;
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.day-name {
  font-size: 15px;
  font-weight: 600;
  color: #1E293B;
}

.rule-slots {
  flex: 1;
  min-width: 0;
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.slots-grid {
  display: flex;
  flex-wrap: wrap;
  gap: 8px 12px;
}

.rule-slots-actions {
  display: flex;
  align-items: center;
  gap: 16px;
  flex-wrap: wrap;
}

.slot-item {
  display: flex;
  align-items: center;
  gap: 4px;
  flex-shrink: 0;
}

.slot-time {
  width: 130px;
}

.slot-sep {
  color: #94A3B8;
}

@media (max-width: 768px) {
  .rule-row {
    flex-direction: column;
    gap: 12px;
  }
  .rule-day {
    width: 100%;
    flex-direction: row;
    align-items: center;
    justify-content: space-between;
  }
  .slot-time {
    width: 110px;
  }
}

.rule-closed {
  color: #EF4444;
  font-size: 14px;
  padding: 4px 0;
}
</style>
