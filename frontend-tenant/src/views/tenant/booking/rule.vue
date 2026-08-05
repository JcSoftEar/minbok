<template>
  <div class="app-container">
    <el-card shadow="never">
      <template #header>
        <div class="card-header">
          <span>预约设置</span>
          <el-button type="primary" :loading="saving" :disabled="!storeId" @click="handleSave">保存设置</el-button>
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
            <div v-for="(slot, idx) in rule.timeSlots" :key="idx" class="slot-item">
              <el-time-select
                v-model="slot.start"
                :max-time="slot.end"
                placeholder="开始时间"
                start="00:00"
                step="00:30"
                end="23:30"
                style="width: 140px"
              />
              <span class="slot-sep">~</span>
              <el-time-select
                v-model="slot.end"
                :min-time="slot.start"
                placeholder="结束时间"
                start="00:00"
                step="00:30"
                end="23:30"
                style="width: 140px"
              />
              <el-button type="danger" text @click="removeSlot(rule, idx)">
                <el-icon><Delete /></el-icon>
              </el-button>
            </div>
            <el-button type="primary" text @click="addSlot(rule)">
              <el-icon><Plus /></el-icon> 添加时间段
            </el-button>
          </div>
          <div v-else class="rule-closed">当天不可预约</div>
        </div>
      </div>

      <el-empty v-else description="请先选择门店" />
    </el-card>
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { Delete, Plus } from '@element-plus/icons-vue'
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

async function loadStores() {
  try {
    const res = await getStoreList({ page: 1, pageSize: 100 })
    stores.value = res.data?.list || []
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
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.slot-item {
  display: flex;
  align-items: center;
  gap: 8px;
}

.slot-sep {
  color: #94A3B8;
}

.rule-closed {
  color: #EF4444;
  font-size: 14px;
  padding: 4px 0;
}
</style>
