<template>
  <div class="marketing-page">
    <!-- Page Header -->
    <div class="page-header">
      <div>
        <h2 class="page-title">营销工具</h2>
        <p class="page-subtitle">通过优惠券、满减活动和会员专属福利，提升客户转化与复购</p>
      </div>
    </div>

    <!-- Feature Entry Cards -->
    <div class="feature-grid">
      <div
        v-for="(f, idx) in featureCards"
        :key="idx"
        class="feature-card"
        :class="{ active: activeFeature === idx }"
        @click="activeFeature = idx"
      >
        <span v-if="f.badge" class="feature-card-badge">{{ f.badge }}</span>
        <div class="feature-card-icon" :style="{ background: f.iconBg }">{{ f.icon }}</div>
        <div class="feature-card-title">{{ f.title }}</div>
        <div class="feature-card-desc">{{ f.desc }}</div>
      </div>
    </div>

    <!-- Marketing Stats -->
    <div class="section-title">营销数据概览</div>
    <div class="stats-grid">
      <div v-for="(s, idx) in statsData" :key="idx" class="stat-card">
        <div class="stat-icon" :class="s.iconClass">{{ s.icon }}</div>
        <div class="stat-info">
          <div class="stat-label">{{ s.label }}</div>
          <div class="stat-value">{{ s.value }} <span v-if="s.unit" class="unit">{{ s.unit }}</span></div>
          <div class="stat-trend" :class="s.trend > 0 ? 'up' : 'down'">
            {{ s.trend > 0 ? '↑' : '↓' }} {{ Math.abs(s.trend) }}% 较上月
          </div>
        </div>
      </div>
    </div>

    <!-- Coupon Management -->
    <el-card shadow="never" class="section-card">
      <template #header>
        <div class="card-header">
          <span class="card-title">优惠券管理</span>
          <div class="card-actions">
            <el-select v-model="couponFilter.type" placeholder="全部类型" size="small" style="width:120px" clearable>
              <el-option label="全部类型" value="" />
              <el-option label="满减券" value="满减券" />
              <el-option label="折扣券" value="折扣券" />
              <el-option label="代金券" value="代金券" />
            </el-select>
            <el-select v-model="couponFilter.status" placeholder="全部状态" size="small" style="width:110px" clearable>
              <el-option label="全部状态" value="" />
              <el-option label="启用中" value="true" />
              <el-option label="已禁用" value="false" />
            </el-select>
            <el-button type="primary" size="small" @click="openCouponDialog()">＋ 新增优惠券</el-button>
          </div>
        </div>
      </template>
      <el-table :data="filteredCoupons" style="width:100%" stripe>
        <el-table-column label="优惠券名称" min-width="200">
          <template #default="{ row }">
            <div class="coupon-name-cell">
              <div class="coupon-type-icon" :class="row.typeClass">{{ row.typeShort }}</div>
              <span>{{ row.name }}</span>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="类型" width="100">
          <template #default="{ row }">
            <el-tag :type="row.tagType" size="small" effect="plain">{{ row.type }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="面额" width="120">
          <template #default="{ row }">
            <div class="amount-cell">
              <span class="amount-text">{{ row.amountText }}</span>
              <div class="threshold-text">{{ row.thresholdText }}</div>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="有效期" min-width="180">
          <template #default="{ row }">
            <span class="validity-text">{{ row.validity }}</span>
          </template>
        </el-table-column>
        <el-table-column label="已领取/已使用" width="130">
          <template #default="{ row }">
            <span>{{ row.claimed }} / {{ row.used }}</span>
          </template>
        </el-table-column>
        <el-table-column label="核销率" width="160">
          <template #default="{ row }">
            <div class="rate-cell">
              <el-progress :percentage="row.rate" :color="row.rate >= 70 ? '#22c55e' : row.rate >= 50 ? '#f59e0b' : '#6366f1'" :stroke-width="6" />
            </div>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-switch v-model="row.enabled" @change="handleToggle(row)" />
          </template>
        </el-table-column>
        <el-table-column label="操作" width="140" fixed="right">
          <template #default="{ row }">
            <el-button text size="small" @click="openCouponDialog(row)">编辑</el-button>
            <el-button text size="small" type="danger" @click="handleDelete(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
      <div class="pagination-bar">
        <span class="page-info">共 {{ couponList.length }} 条记录</span>
        <el-pagination
          v-model:current-page="couponPage"
          :page-size="10"
          layout="prev, pager, next"
          :total="couponList.length"
          small
        />
      </div>
    </el-card>

    <!-- Activity List -->
    <el-card shadow="never" class="section-card">
      <template #header>
        <div class="card-header">
          <span class="card-title">营销活动列表</span>
          <el-button type="primary" size="small" @click="handleCreateActivity">＋ 创建活动</el-button>
        </div>
      </template>
      <div class="activity-tabs">
        <el-tabs v-model="activityTab">
          <el-tab-pane label="全部活动" name="all" />
          <el-tab-pane label="进行中" name="active" />
          <el-tab-pane label="已结束" name="ended" />
          <el-tab-pane label="草稿" name="draft" />
        </el-tabs>
      </div>
      <div class="activity-list">
        <div v-for="act in filteredActivities" :key="act.id" class="activity-row">
          <div class="activity-icon" :style="{ background: act.iconBg }">{{ act.icon }}</div>
          <div class="activity-info">
            <div class="activity-name">{{ act.name }}</div>
            <div class="activity-time">{{ act.dateRange }} · {{ act.category }}</div>
          </div>
          <div class="activity-stats">
            <div class="activity-stat">
              <div class="activity-stat-val">{{ act.stat1Val }}</div>
              <div class="activity-stat-label">{{ act.stat1Label }}</div>
            </div>
            <div class="activity-stat">
              <div class="activity-stat-val">{{ act.stat2Val }}</div>
              <div class="activity-stat-label">{{ act.stat2Label }}</div>
            </div>
            <div class="activity-stat">
              <div class="activity-stat-val">{{ act.stat3Val }}</div>
              <div class="activity-stat-label">{{ act.stat3Label }}</div>
            </div>
          </div>
          <el-tag :type="act.statusTag" size="small" effect="plain" class="activity-status-tag">{{ act.statusText }}</el-tag>
          <div class="activity-actions">
            <el-button v-if="act.status !== 'draft'" text size="small">查看</el-button>
            <el-button text size="small" @click="handleEditActivity(act)">{{ act.status === 'ended' ? '复制' : '编辑' }}</el-button>
            <el-button v-if="act.status === 'draft'" text size="small" type="danger" @click="handleDeleteActivity(act)">删除</el-button>
          </div>
        </div>
      </div>
    </el-card>

    <!-- Coupon Dialog -->
    <el-dialog v-model="couponDialogVisible" :title="isEditingCoupon ? '编辑优惠券' : '新增优惠券'" width="600px">
      <el-form :model="couponForm" label-position="top" size="small">
        <!-- Type -->
        <el-form-item label="优惠券类型" required>
          <div class="type-selector">
            <div
              v-for="t in couponTypes"
              :key="t.value"
              class="type-option"
              :class="{ active: couponForm.type === t.value }"
              @click="couponForm.type = t.value"
            >
              <div class="type-option-icon">{{ t.icon }}</div>
              <div class="type-option-label">{{ t.label }}</div>
              <div class="type-option-desc">{{ t.desc }}</div>
            </div>
          </div>
        </el-form-item>

        <!-- Name -->
        <el-form-item label="优惠券名称" required>
          <el-input v-model="couponForm.name" placeholder="例如：新客专享满减券" />
        </el-form-item>

        <!-- Amount & Threshold -->
        <el-row :gutter="16">
          <el-col :span="12">
            <el-form-item label="面额 / 折扣" required>
              <el-input v-model="couponForm.amount" placeholder="例如：20">
                <template #suffix>{{ couponForm.type === 'discount' ? '折' : '元' }}</template>
              </el-input>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="使用门槛">
              <el-input v-model="couponForm.threshold" placeholder="例如：100">
                <template #suffix>元</template>
              </el-input>
              <div class="form-hint">满 XX 元可用，留空则无门槛</div>
            </el-form-item>
          </el-col>
        </el-row>

        <!-- Expiry -->
        <el-row :gutter="16">
          <el-col :span="8">
            <el-form-item label="有效期类型" required>
              <el-select v-model="couponForm.expiryType" style="width:100%">
                <el-option label="固定日期" value="fixed" />
                <el-option label="领取后 N 天" value="dynamic" />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="16">
            <el-form-item v-if="couponForm.expiryType === 'fixed'" label="有效期" required>
              <el-date-picker
                v-model="couponForm.dateRange"
                type="daterange"
                range-separator="至"
                format="YYYY-MM-DD"
                value-format="YYYY-MM-DD"
                style="width:100%"
              />
            </el-form-item>
            <el-form-item v-else label="有效天数" required>
              <div class="dynamic-day-input">
                <el-input-number v-model="couponForm.validDays" :min="1" :max="365" controls-position="right" />
                <span class="day-unit">天</span>
              </div>
              <div class="form-hint">用户领取后在指定天数内有效</div>
            </el-form-item>
          </el-col>
        </el-row>

        <!-- Quantity -->
        <el-form-item label="发放数量" required>
          <el-input-number v-model="couponForm.quantity" :min="1" :max="99999" controls-position="right" style="width:200px" />
          <div class="form-hint">建议根据预算合理设置，系统将在达到上限后自动停止发放</div>
        </el-form-item>

        <!-- Scope -->
        <el-form-item label="适用范围" required>
          <el-select v-model="couponForm.scope" style="width:100%">
            <el-option label="全部服务" value="all" />
            <el-option label="指定服务" value="custom" />
          </el-select>
        </el-form-item>

        <!-- Description -->
        <el-form-item label="使用说明">
          <el-input v-model="couponForm.description" type="textarea" :rows="3" placeholder="例如：本券仅限新客使用，每人限领1张，不可与其他优惠叠加" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="couponDialogVisible = false">取 消</el-button>
        <el-button type="primary" @click="handleSaveCoupon" :loading="savingCoupon">确认{{ isEditingCoupon ? '更新' : '创建' }}</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getCouponList, createCoupon, updateCoupon, toggleCoupon, deleteCoupon, getCouponStats, getActivityList } from '../../../api/marketing.js'

// ===== Loading & Error =====
const loading = ref({ stats: false, coupons: false, activities: false })
const loadError = ref({ stats: '', coupons: '', activities: '' })

// ===== Feature Cards =====
const activeFeature = ref(0)
const featureCards = [
  { icon: '🎫', iconBg: '#fef3c7', title: '优惠券管理', desc: '创建并管理各类优惠券，吸引客户消费', badge: '' },
  { icon: '💰', iconBg: '#fce7f3', title: '满减活动', desc: '设置满额自动减免，提升客单价', badge: '' },
  { icon: '🌟', iconBg: '#d1fae5', title: '新客立减', desc: '新客首次消费立减优惠，降低决策门槛', badge: '' },
  { icon: '👑', iconBg: '#ede9fe', title: '会员专属', desc: '会员等级专属折扣与特权，提升忠诚度', badge: '' }
]

// ===== Stats =====
const statsData = ref([])

async function fetchStats() {
  loading.value.stats = true
  loadError.value.stats = ''
  try {
    const res = await getCouponStats()
    const d = res.data
    statsData.value = [
      { icon: '🎫', iconClass: 'purple', label: '已发放优惠券', value: (d.sentCount || 0).toLocaleString(), unit: '张', trend: 0 },
      { icon: '✅', iconClass: 'green', label: '已使用数', value: (d.usedCount || 0).toLocaleString(), unit: '张', trend: 0 },
      { icon: '📈', iconClass: 'amber', label: '带来新增营收', value: `¥${(d.revenue || 0).toLocaleString()}`, unit: '', trend: 0 },
      { icon: '📊', iconClass: 'blue', label: 'ROI 投入产出比', value: `1 : ${d.roi || 0}`, unit: '', trend: 0 }
    ]
  } catch (e) {
    loadError.value.stats = '加载营销数据失败'
  } finally {
    loading.value.stats = false
  }
}

// ===== Coupon Data =====
const couponList = ref([])
const couponPage = ref(1)
const couponFilter = reactive({ type: '', status: '' })
const couponDialogVisible = ref(false)
const isEditingCoupon = ref(false)
const savingCoupon = ref(false)
const editingCouponId = ref(0)

const couponTypes = [
  { value: 'manjian', icon: '💰', label: '满减券', desc: '满X元减Y元' },
  { value: 'discount', icon: '🏷️', label: '折扣券', desc: '享受X折优惠' },
  { value: 'daijin', icon: '🎫', label: '代金券', desc: '直接抵扣金额' }
]

const couponForm = reactive({
  type: 'manjian',
  name: '',
  amount: '',
  threshold: '',
  expiryType: 'fixed',
  dateRange: [],
  validDays: 30,
  quantity: 500,
  scope: 'all',
  description: ''
})

const typeTagMap = {
  manjian: { tagType: 'warning', typeClass: 'manjian', typeShort: '减', type: '满减券' },
  discount: { tagType: 'info', typeClass: 'zhekou', typeShort: '折', type: '折扣券' },
  daijin: { tagType: 'primary', typeClass: 'daijin', typeShort: '券', type: '代金券' }
}

function formatDate(d) {
  if (!d) return ''
  const date = new Date(d)
  const y = date.getFullYear()
  const m = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${y}-${m}-${day}`
}

function mapCoupon(c) {
  const typeInfo = typeTagMap[c.couponType] || typeTagMap.manjian
  const amountText = c.couponType === 'discount' ? `${c.amount}折` : `¥${c.amount}`
  const thresholdText = c.threshold > 0 ? `满${c.threshold}可用` : '无门槛'
  const validity = c.expiryType === 0
    ? `${formatDate(c.startDate)} 至 ${formatDate(c.endDate)}`
    : `领取后${c.validDays}天内有效`
  const rate = c.receivedCount > 0 ? Math.round((c.usedCount / c.receivedCount) * 100) : 0
  return {
    id: c.id,
    name: c.name,
    type: typeInfo.type,
    typeClass: typeInfo.typeClass,
    typeShort: typeInfo.typeShort,
    tagType: typeInfo.tagType,
    amountText,
    thresholdText,
    validity,
    claimed: c.receivedCount,
    used: c.usedCount,
    rate,
    enabled: c.status === 1
  }
}

async function fetchCoupons() {
  loading.value.coupons = true
  loadError.value.coupons = ''
  try {
    const res = await getCouponList({ page: couponPage.value, pageSize: 10 })
    couponList.value = (res.data || []).map(mapCoupon)
  } catch (e) {
    loadError.value.coupons = '加载优惠券列表失败'
  } finally {
    loading.value.coupons = false
  }
}

const filteredCoupons = computed(() => {
  let list = couponList.value
  if (couponFilter.type) {
    list = list.filter(c => c.type === couponFilter.type)
  }
  if (couponFilter.status !== '') {
    list = list.filter(c => String(c.enabled) === couponFilter.status)
  }
  return list
})

// ===== Activity Data =====
const activityTab = ref('all')
const activityList = ref([])

const activityTypeMap = {
  manjian: { icon: '💰', iconBg: '#fef3c7', category: '满减活动' },
  xinke: { icon: '🌟', iconBg: '#d1fae5', category: '新客立减' },
  huiyuan: { icon: '👑', iconBg: '#ede9fe', category: '会员专属' },
  custom: { icon: '📝', iconBg: '#f3f4f6', category: '自定义' }
}

const activityStatusMap = {
  0: { status: 'draft', statusText: '草稿', statusTag: 'warning' },
  1: { status: 'active', statusText: '进行中', statusTag: 'success' },
  2: { status: 'ended', statusText: '已结束', statusTag: 'info' },
  3: { status: 'ended', statusText: '已取消', statusTag: 'danger' }
}

function mapActivity(a) {
  const typeInfo = activityTypeMap[a.activityType] || { icon: '🎉', iconBg: '#fce7f3', category: a.activityType }
  const statusInfo = activityStatusMap[a.status] || activityStatusMap[0]
  const stat1Val = a.participantCount > 0 ? a.participantCount.toLocaleString() : '—'
  const stat2Val = a.revenue > 0 ? `¥${a.revenue.toLocaleString()}` : '—'
  return {
    id: a.id,
    icon: typeInfo.icon,
    iconBg: typeInfo.iconBg,
    name: a.name,
    dateRange: `${formatDate(a.startDate)} 至 ${formatDate(a.endDate)}`,
    category: typeInfo.category,
    stat1Val,
    stat1Label: '参与人次',
    stat2Val,
    stat2Label: '带动营收',
    stat3Val: '—',
    stat3Label: '转化率',
    ...statusInfo
  }
}

async function fetchActivities() {
  loading.value.activities = true
  loadError.value.activities = ''
  try {
    const params = activityTab.value === 'all' ? {} : { status: activityTab.value }
    const res = await getActivityList({ ...params, page: 1, pageSize: 50 })
    activityList.value = (res.data || []).map(mapActivity)
  } catch (e) {
    loadError.value.activities = '加载活动列表失败'
  } finally {
    loading.value.activities = false
  }
}

const filteredActivities = computed(() => {
  if (activityTab.value === 'all') return activityList.value
  return activityList.value.filter(a => a.status === activityTab.value)
})

// ===== Coupon Actions =====
function openCouponDialog(row) {
  if (row) {
    isEditingCoupon.value = true
    editingCouponId.value = row.id
    couponForm.type = row.typeClass || 'manjian'
    couponForm.name = row.name
    couponForm.amount = row.amountText?.replace(/[¥折]/g, '') || ''
    couponForm.threshold = row.thresholdText?.replace(/[^\d]/g, '') || ''
    couponForm.expiryType = 'fixed'
    couponForm.dateRange = []
    couponForm.validDays = 30
    couponForm.quantity = 500
    couponForm.scope = 'all'
    couponForm.description = ''
  } else {
    isEditingCoupon.value = false
    editingCouponId.value = 0
    resetCouponForm()
  }
  couponDialogVisible.value = true
}

function resetCouponForm() {
  couponForm.type = 'manjian'
  couponForm.name = ''
  couponForm.amount = ''
  couponForm.threshold = ''
  couponForm.expiryType = 'fixed'
  couponForm.dateRange = []
  couponForm.validDays = 30
  couponForm.quantity = 500
  couponForm.scope = 'all'
  couponForm.description = ''
}

async function handleSaveCoupon() {
  if (!couponForm.name || !couponForm.amount) {
    ElMessage.warning('请填写完整信息')
    return
  }
  savingCoupon.value = true
  try {
    const payload = {
      couponType: couponForm.type,
      name: couponForm.name,
      amount: parseFloat(couponForm.amount),
      threshold: couponForm.threshold ? parseFloat(couponForm.threshold) : null,
      expiryType: couponForm.expiryType === 'fixed' ? 0 : 1,
      startDate: couponForm.dateRange?.[0] || null,
      endDate: couponForm.dateRange?.[1] || null,
      validDays: couponForm.expiryType === 'dynamic' ? couponForm.validDays : null,
      totalCount: couponForm.quantity,
      scope: couponForm.scope,
      description: couponForm.description
    }
    if (isEditingCoupon.value) {
      await updateCoupon(editingCouponId.value, payload)
      ElMessage.success('优惠券已更新')
    } else {
      await createCoupon(payload)
      ElMessage.success('优惠券已创建')
    }
    couponDialogVisible.value = false
    await fetchCoupons()
    await fetchStats()
  } catch (e) {
    // Error message already shown by interceptor
  } finally {
    savingCoupon.value = false
  }
}

async function handleToggle(row) {
  const originEnabled = row.enabled
  try {
    const res = await toggleCoupon(row.id)
    row.enabled = res.data.status === 1
    ElMessage.success(row.enabled ? '已启用' : '已禁用')
  } catch (e) {
    row.enabled = originEnabled
  }
}

function handleDelete(row) {
  ElMessageBox.confirm(`确定删除优惠券「${row.name}」吗？`, '确认删除', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      await deleteCoupon(row.id)
      ElMessage.success('已删除')
      await fetchCoupons()
      await fetchStats()
    } catch (e) {
      // Error message already shown by interceptor
    }
  }).catch(() => {})
}

// ===== Activity Actions =====
function handleCreateActivity() {
  ElMessage.success('活动创建功能开发中')
}

function handleEditActivity(act) {
  ElMessage.success(`正在${act.status === 'ended' ? '复制' : '编辑'}活动「${act.name}」`)
}

function handleDeleteActivity(act) {
  ElMessageBox.confirm(`确定删除活动「${act.name}」吗？`, '确认删除', {
    confirmButtonText: '确定',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    try {
      const { deleteActivity } = await import('../../../api/marketing.js')
      await deleteActivity(act.id)
      ElMessage.success('已删除')
      await fetchActivities()
    } catch (e) {
      // Error message already shown by interceptor
    }
  }).catch(() => {})
}

// ===== Lifecycle =====
onMounted(() => {
  fetchStats()
  fetchCoupons()
  fetchActivities()
})
</script>

<style scoped>
.marketing-page {
  padding: 0;
}

.page-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 24px;
}

.page-title {
  font-size: 22px;
  font-weight: 700;
  color: #111827;
  margin: 0;
}

.page-subtitle {
  font-size: 14px;
  color: #9ca3af;
  margin: 4px 0 0;
}

/* ===== Section Title ===== */
.section-title {
  font-size: 16px;
  font-weight: 600;
  color: #1f2937;
  margin-bottom: 16px;
  display: flex;
  align-items: center;
  gap: 8px;
}

.section-title::before {
  content: '';
  width: 3px;
  height: 16px;
  background: #6366f1;
  border-radius: 2px;
}

/* ===== Feature Cards ===== */
.feature-grid {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 16px;
  margin-bottom: 32px;
}

.feature-card {
  background: #fff;
  border-radius: 12px;
  padding: 24px;
  border: 1px solid #e5e7eb;
  cursor: pointer;
  transition: all 0.25s ease;
  position: relative;
  overflow: hidden;
}

.feature-card:hover {
  border-color: #818cf8;
  box-shadow: 0 4px 6px -1px rgba(0,0,0,0.1), 0 2px 4px -1px rgba(0,0,0,0.06);
  transform: translateY(-2px);
}

.feature-card.active {
  border-color: #6366f1;
  background: #eef2ff;
  box-shadow: 0 0 0 1px #6366f1;
}

.feature-card-badge {
  position: absolute;
  top: 12px;
  right: 12px;
  background: #6366f1;
  color: #fff;
  font-size: 11px;
  padding: 2px 8px;
  border-radius: 10px;
  font-weight: 500;
}

.feature-card-icon {
  width: 44px;
  height: 44px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 22px;
  margin-bottom: 14px;
}

.feature-card-title {
  font-size: 15px;
  font-weight: 600;
  color: #1f2937;
  margin-bottom: 4px;
}

.feature-card-desc {
  font-size: 12px;
  color: #9ca3af;
  line-height: 1.5;
}

/* ===== Stats ===== */
.stats-grid {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 16px;
  margin-bottom: 32px;
}

.stat-card {
  background: #fff;
  border-radius: 12px;
  padding: 20px 24px;
  border: 1px solid #e5e7eb;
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

.stat-info { flex: 1; }
.stat-label { font-size: 13px; color: #9ca3af; margin-bottom: 4px; }
.stat-value { font-size: 24px; font-weight: 700; color: #111827; line-height: 1.2; }
.stat-value .unit { font-size: 14px; font-weight: 500; color: #9ca3af; }
.stat-trend { font-size: 12px; margin-top: 4px; display: flex; align-items: center; gap: 4px; }
.stat-trend.up { color: #22c55e; }
.stat-trend.down { color: #ef4444; }

/* ===== Section Card ===== */
.section-card {
  margin-bottom: 24px;
  border-radius: 12px;
}

.section-card :deep(.el-card__header) {
  padding: 16px 24px;
  border-bottom: 1px solid #f3f4f6;
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.card-title {
  font-size: 16px;
  font-weight: 600;
  color: #1f2937;
}

.card-actions {
  display: flex;
  gap: 8px;
  align-items: center;
}

/* ===== Coupon Table ===== */
.coupon-name-cell {
  display: flex;
  align-items: center;
  gap: 8px;
}

.coupon-type-icon {
  width: 28px;
  height: 28px;
  border-radius: 6px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 13px;
  flex-shrink: 0;
}

.coupon-type-icon.manjian { background: #fef3c7; color: #d97706; }
.coupon-type-icon.zhekou { background: #dbeafe; color: #2563eb; }
.coupon-type-icon.daijin { background: #fce7f3; color: #db2777; }

.amount-cell { line-height: 1.4; }
.amount-text { font-weight: 700; color: #ef4444; }
.threshold-text { font-size: 11px; color: #9ca3af; }
.validity-text { font-size: 13px; color: #6b7280; }

.rate-cell {
  display: flex;
  align-items: center;
  gap: 8px;
  padding-right: 16px;
}

.pagination-bar {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 12px 24px;
  border-top: 1px solid #f3f4f6;
}

.page-info {
  font-size: 13px;
  color: #9ca3af;
}

/* ===== Activity List ===== */
.activity-tabs {
  padding: 0 24px;
  border-bottom: 1px solid #f3f4f6;
}

.activity-tabs :deep(.el-tabs__header) {
  margin: 0;
}

.activity-tabs :deep(.el-tabs__item) {
  font-size: 13px;
  font-weight: 500;
  height: 44px;
  line-height: 44px;
  color: #9ca3af;
}

.activity-tabs :deep(.el-tabs__item.is-active) {
  color: #6366f1;
}

.activity-tabs :deep(.el-tabs__active-bar) {
  background: #6366f1;
}

.activity-list {
  padding: 0;
}

.activity-row {
  display: flex;
  align-items: center;
  padding: 16px 24px;
  border-bottom: 1px solid #f3f4f6;
  transition: background 0.15s;
}

.activity-row:last-child {
  border-bottom: none;
}

.activity-row:hover {
  background: #f9fafb;
}

.activity-icon {
  width: 40px;
  height: 40px;
  border-radius: 10px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 18px;
  margin-right: 16px;
  flex-shrink: 0;
}

.activity-info {
  flex: 1;
  min-width: 0;
}

.activity-name {
  font-size: 14px;
  font-weight: 500;
  color: #1f2937;
}

.activity-time {
  font-size: 12px;
  color: #9ca3af;
  margin-top: 2px;
}

.activity-stats {
  display: flex;
  gap: 32px;
  align-items: center;
  margin: 0 24px;
}

.activity-stat {
  text-align: center;
  min-width: 80px;
}

.activity-stat-val {
  font-size: 16px;
  font-weight: 600;
  color: #1f2937;
}

.activity-stat-label {
  font-size: 11px;
  color: #9ca3af;
  margin-top: 2px;
}

.activity-status-tag {
  margin-left: 16px;
  flex-shrink: 0;
}

.activity-actions {
  display: flex;
  gap: 4px;
  margin-left: 16px;
  flex-shrink: 0;
}

/* ===== Coupon Dialog ===== */
.type-selector {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 10px;
}

.type-option {
  padding: 14px 12px;
  border: 1px solid #e5e7eb;
  border-radius: 8px;
  cursor: pointer;
  text-align: center;
  transition: all 0.15s;
}

.type-option:hover {
  border-color: #818cf8;
}

.type-option.active {
  border-color: #6366f1;
  background: #eef2ff;
}

.type-option-icon {
  font-size: 24px;
  margin-bottom: 6px;
}

.type-option-label {
  font-size: 13px;
  font-weight: 500;
  color: #374151;
}

.type-option-desc {
  font-size: 11px;
  color: #9ca3af;
  margin-top: 2px;
}

.form-hint {
  font-size: 12px;
  color: #9ca3af;
  margin-top: 4px;
  line-height: 1.4;
}

.dynamic-day-input {
  display: flex;
  align-items: center;
  gap: 8px;
}

.day-unit {
  font-size: 13px;
  color: #6b7280;
}

/* ===== Responsive ===== */
@media (max-width: 900px) {
  .feature-grid, .stats-grid { grid-template-columns: repeat(2, 1fr); }
  .activity-stats { gap: 16px; }
}

@media (max-width: 600px) {
  .feature-grid, .stats-grid { grid-template-columns: 1fr; }
  .activity-stats { display: none; }
}
</style>