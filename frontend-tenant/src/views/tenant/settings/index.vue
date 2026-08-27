<template>
  <div class="page-container">
    <div class="page-header">
      <span class="page-title">租户设置</span>
    </div>

    <el-tabs v-model="activeTab">
      <!-- Tab 1: 租户信息 -->
      <el-tab-pane label="租户信息" name="info">
        <div class="settings-layout">
          <div class="settings-form-section">
            <h3 class="section-title">基本信息</h3>
            <el-form ref="infoFormRef" :model="infoForm" :rules="infoRules" label-width="100px" style="max-width: 500px">
              <el-form-item label="租户名称">
                <el-input :model-value="tenantInfo.tenantName" disabled />
              </el-form-item>
              <el-form-item label="联系人" prop="contactName">
                <el-input v-model="infoForm.contactName" placeholder="联系人姓名" />
              </el-form-item>
              <el-form-item label="联系电话" prop="contactPhone">
                <el-input v-model="infoForm.contactPhone" placeholder="联系电话" />
              </el-form-item>
              <el-form-item label="所属行业">
                <el-input :model-value="industryLabels[tenantInfo.industryType] || '未设置'" disabled />
                <div class="form-tip">
                  行业类型决定了注册时初始化的默认服务分类和项目
                  <el-button type="warning" link size="small" :loading="reinitLoading" @click="handleReinitializeServices">重新初始化</el-button>
                </div>
              </el-form-item>
              <el-form-item label="预约端域名">
                <el-input v-model="infoForm.bookingDomain" :placeholder="defaultBookingDomain ? `留空则使用平台默认：${defaultBookingDomain}` : '如：https://book.example.com（需含 http:// 或 https:// 前缀）'" />
                <div class="form-tip">
                  客户扫码预约时使用的 H5 域名，配置后二维码将指向此域名。需以 http:// 或 https:// 开头。
                  <template v-if="defaultBookingDomain">当前平台默认：<strong>{{ defaultBookingDomain }}</strong></template>
                </div>
              </el-form-item>
              <el-form-item label="预约端模板">
                <div class="theme-picker">
                  <div
                    v-for="t in themeOptions"
                    :key="t.value"
                    :class="['theme-option', { active: infoForm.theme === t.value }]"
                    @click="infoForm.theme = t.value"
                  >
                    <div class="theme-swatch" :style="{ background: t.color }" />
                    <div class="theme-name">{{ t.label }}</div>
                    <div v-if="infoForm.theme === t.value" class="theme-check">
                      <el-icon><Check /></el-icon>
                    </div>
                  </div>
                </div>
              </el-form-item>
              <el-form-item>
                <el-button type="primary" :loading="infoLoading" @click="handleUpdateInfo">保存</el-button>
              </el-form-item>
            </el-form>
          </div>

          <div class="settings-package-section">
            <h3 class="section-title">当前套餐</h3>
            <el-card shadow="never" class="package-card">
              <div class="package-name">{{ packageInfo.packageName || '未设置' }}</div>
              <div class="package-level-tag">
                <el-tag :type="levelTagType" size="small">{{ packageInfo.levelLabel }}</el-tag>
              </div>
              <el-divider />
              <div class="package-details">
                <div class="detail-row">
                  <span class="detail-label">到期时间</span>
                  <span class="detail-value">{{ packageInfo.packageExpireTime || '永久' }}</span>
                </div>
                <div class="detail-row">
                  <span class="detail-label">员工上限</span>
                  <span class="detail-value">{{ packageInfo.staffLimit > 0 ? packageInfo.staffLimit + ' 人' : '不限' }}</span>
                </div>
                <div class="detail-row">
                  <span class="detail-label">门店上限</span>
                  <span class="detail-value">{{ packageInfo.storeLimit > 0 ? packageInfo.storeLimit + ' 个' : '不限' }}</span>
                </div>
                <div class="detail-row">
                  <span class="detail-label">月订单上限</span>
                  <span class="detail-value">{{ packageInfo.monthOrderLimit > 0 ? packageInfo.monthOrderLimit + ' 单' : '不限' }}</span>
                </div>
                <div class="detail-row">
                  <span class="detail-label">短信余额</span>
                  <span class="detail-value">{{ packageInfo.smsBalance }} 条</span>
                </div>
              </div>
              <el-divider />
              <el-button type="primary" plain @click="activeTab = 'upgrade'">升级套餐</el-button>
            </el-card>
          </div>
        </div>
      </el-tab-pane>

      <!-- Tab 2: 升级套餐 -->
      <el-tab-pane label="升级套餐" name="upgrade">
        <div style="margin-top: 16px">
          <div v-if="upgradeLoading" v-loading="true" style="height: 200px" />
          <template v-else>
            <div v-if="upgradeError" class="error-state">
              <el-result icon="error" title="加载失败" :sub-title="upgradeError">
                <template #extra>
                  <el-button type="primary" @click="loadPackages">重新加载</el-button>
                </template>
              </el-result>
            </div>
            <template v-else>
              <div class="upgrade-hint">
                当前套餐：<strong>{{ tenantInfo.packageName || '未设置' }}</strong>
                <span v-if="!canUpgrade" style="margin-left: 12px; color: #909399">（已是最高级套餐）</span>
              </div>
              <el-row :gutter="20" style="margin-top: 16px">
                <el-col v-for="pkg in availablePackages" :key="pkg.id" :span="8">
                  <el-card
                    shadow="hover"
                    :class="['package-option', { 'is-selected': upgradeForm.packageId === pkg.id, 'is-current': pkg.id === tenantInfo.packageId }]"
                    @click="selectPackage(pkg)"
                  >
                    <div class="package-option-header">
                      <span class="package-option-name">{{ pkg.name }}</span>
                      <el-tag v-if="pkg.id === tenantInfo.packageId" type="info" size="small">当前</el-tag>
                    </div>
                    <div class="package-option-price">¥{{ pkg.price }}/月</div>
                    <el-divider />
                    <div class="package-option-features">
                      <div class="feature-item" v-for="f in pkg.featureList" :key="f">
                        <el-icon><Check /></el-icon> {{ f }}
                      </div>
                    </div>
                  </el-card>
                </el-col>
              </el-row>
              <div v-if="upgradeForm.packageId" style="margin-top: 24px">
                <el-button type="primary" :loading="upgradeSubmitLoading" size="large" @click="handleUpgrade">
                  确认升级至 {{ selectedPackage?.name }}
                </el-button>
              </div>
            </template>
          </template>
        </div>
      </el-tab-pane>

      </el-tabs>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Check } from '@element-plus/icons-vue'
import { getTenantSettings, updateTenantSettings, upgradeTenantPackage, reinitializeServices } from '../../../api/tenant-settings'
import { getPublicPackages } from '../../../api/packages'

const activeTab = ref('info')

const industryLabels = {
  1: '美容美发',
  2: '教育培训',
  3: '健身运动',
  4: '医疗诊所',
  5: '宠物服务',
  6: '摄影写真',
  7: '汽车服务',
  8: '家政保洁',
  99: '其他'
}

const themeOptions = [
  { value: 'emerald', label: '青绿', color: '#0FA47A' },
  { value: 'blue', label: '雾蓝', color: '#3D6BFF' },
  { value: 'coral', label: '珊瑚', color: '#FF6B5E' },
  { value: 'violet', label: '紫罗兰', color: '#7C5CFF' }
]

// ---- Tenant info ----
const tenantInfo = reactive({
  id: 0,
  tenantName: '',
  contactName: '',
  contactPhone: '',
  industryType: null,
  packageId: 0,
  packageName: ''
})

const packageInfo = computed(() => {
  const levelNames = ['', '免费版', '基础版', '标准版', '高级版', '旗舰版']
  const level = tenantInfo.packageLevel || 0
  return {
    packageName: tenantInfo.packageName || '未设置',
    packageExpireTime: tenantInfo.packageExpireTime
      ? new Date(tenantInfo.packageExpireTime).toLocaleDateString('zh-CN')
      : '永久',
    staffLimit: tenantInfo.staffLimit,
    storeLimit: tenantInfo.storeLimit,
    monthOrderLimit: tenantInfo.monthOrderLimit,
    smsBalance: tenantInfo.smsBalance,
    levelLabel: levelNames[level] || '未知',
    level: level
  }
})

const levelTagType = computed(() => {
  const map = ['', 'info', 'info', 'warning', 'success', 'danger']
  return map[packageInfo.value.level] || 'info'
})

const infoFormRef = ref(null)
const infoLoading = ref(false)
const infoForm = reactive({
  contactName: '',
  contactPhone: '',
  bookingDomain: '',
  theme: 'emerald'
})
const defaultBookingDomain = ref('')
const reinitLoading = ref(false)
const infoRules = {
  contactName: [{ required: true, message: '请输入联系人', trigger: 'blur' }],
  contactPhone: [{ required: true, message: '请输入联系电话', trigger: 'blur' }]
}

// ---- Package upgrade ----
const upgradeLoading = ref(false)
const upgradeError = ref('')
const packages = ref([])
const upgradeForm = reactive({ packageId: 0 })
const upgradeSubmitLoading = ref(false)

const availablePackages = computed(() => {
  return packages.value.filter(p => p.level > (tenantInfo.packageLevel || 0))
})

const canUpgrade = computed(() => availablePackages.value.length > 0)

const selectedPackage = computed(() => {
  return packages.value.find(p => p.id === upgradeForm.packageId) || null
})

function selectPackage(pkg) {
  if (pkg.id === tenantInfo.packageId) return
  upgradeForm.packageId = pkg.id
}

onMounted(async () => {
  await loadTenantSettings()
  await loadPackages()
})

async function loadTenantSettings() {
  try {
    const res = await getTenantSettings()
    const data = res.data
    Object.assign(tenantInfo, data)
    infoForm.contactName = data.contactName || ''
    infoForm.contactPhone = data.contactPhone || ''
    infoForm.bookingDomain = data.bookingDomain || ''
    infoForm.theme = data.theme || 'emerald'
    defaultBookingDomain.value = data.defaultBookingDomain || ''
  } catch {
    // handled by interceptor
  }
}

async function loadPackages() {
  upgradeLoading.value = true
  upgradeError.value = ''
  try {
    const res = await getPublicPackages()
    packages.value = res.data || []
  } catch (e) {
    upgradeError.value = e.message || '加载套餐列表失败'
  } finally {
    upgradeLoading.value = false
  }
}

async function handleUpdateInfo() {
  const valid = await infoFormRef.value.validate().catch(() => false)
  if (!valid) return
  infoLoading.value = true
  try {
    await updateTenantSettings({
      tenantName: tenantInfo.tenantName,
      contactName: infoForm.contactName,
      contactPhone: infoForm.contactPhone,
      bookingDomain: infoForm.bookingDomain,
      theme: infoForm.theme
    })
    ElMessage.success('保存成功')
    await loadTenantSettings()
  } catch {
    // handled by interceptor
  } finally {
    infoLoading.value = false
  }
}

async function handleReinitializeServices() {
  try {
    await ElMessageBox.confirm(
      '重新初始化将清空当前所有服务分类和项目，并根据行业类型重新创建默认数据。确定继续？',
      '确认重新初始化',
      { type: 'warning', confirmButtonText: '确认', cancelButtonText: '取消' }
    )
  } catch {
    return
  }
  reinitLoading.value = true
  try {
    await reinitializeServices()
    ElMessage.success('服务分类和项目已重新初始化')
  } catch {
    // handled by interceptor
  } finally {
    reinitLoading.value = false
  }
}

async function handleUpgrade() {
  if (!upgradeForm.packageId) return
  try {
    await ElMessageBox.confirm(
      `确认升级套餐至「${selectedPackage.value?.name}」？升级后套餐权限将立即生效。`,
      '确认升级',
      { type: 'warning', confirmButtonText: '确认升级', cancelButtonText: '取消' }
    )
  } catch {
    return
  }

  upgradeSubmitLoading.value = true
  try {
    const expireTime = new Date()
    expireTime.setFullYear(expireTime.getFullYear() + 1)
    await upgradeTenantPackage({
      packageId: upgradeForm.packageId,
      expireTime: expireTime.toISOString()
    })
    ElMessage.success('升级成功，套餐权限已更新')
    upgradeForm.packageId = 0
    await loadTenantSettings()
    activeTab.value = 'info'
  } catch {
    // handled by interceptor
  } finally {
    upgradeSubmitLoading.value = false
  }
}

</script>

<style scoped>
.settings-layout {
  display: flex;
  gap: 32px;
  margin-top: 20px;
  flex-wrap: wrap;
}

.settings-form-section {
  flex: 1;
  min-width: 400px;
}

.settings-package-section {
  width: 360px;
}

.section-title {
  font-size: 16px;
  font-weight: 600;
  color: #1E293B;
  margin: 0 0 16px 0;
  padding-bottom: 12px;
  border-bottom: 1px solid #E2E8F0;
}

.package-card {
  border-radius: 8px;
}

.package-name {
  font-size: 20px;
  font-weight: 700;
  color: #1E293B;
}

.package-level-tag {
  margin-top: 8px;
}

.package-details {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.detail-row {
  display: flex;
  justify-content: space-between;
  font-size: 14px;
}

.detail-label {
  color: #64748B;
}

.detail-value {
  color: #1E293B;
  font-weight: 500;
}

.upgrade-hint {
  font-size: 14px;
  color: #64748B;
  padding: 12px 16px;
  background: #F8FAFC;
  border-radius: 6px;
  border: 1px solid #E2E8F0;
}

.package-option {
  cursor: pointer;
  transition: all 0.2s;
  border: 2px solid transparent;
  margin-bottom: 16px;
}

.package-option:hover {
  border-color: #409EFF;
}

.package-option.is-selected {
  border-color: #409EFF;
  background: #F0F9FF;
}

.package-option.is-current {
  opacity: 0.7;
  cursor: not-allowed;
}

.package-option-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.package-option-name {
  font-size: 16px;
  font-weight: 600;
  color: #1E293B;
}

.package-option-price {
  font-size: 14px;
  color: #F56C6C;
  margin-top: 8px;
  font-weight: 500;
}

.package-option-features {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.feature-item {
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 13px;
  color: #475569;
}

.feature-item .el-icon {
  color: #67C23A;
  font-size: 14px;
}

.error-state {
  display: flex;
  justify-content: center;
  padding: 40px 0;
}

.form-tip {
  font-size: 12px;
  color: #94A3B8;
  line-height: 1.5;
  margin-top: 4px;
}

.theme-picker {
  display: flex;
  gap: 16px;
  flex-wrap: wrap;
}

.theme-option {
  position: relative;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8px;
  padding: 16px 20px;
  border: 2px solid #E2E8F0;
  border-radius: 12px;
  cursor: pointer;
  transition: all 0.2s;
  min-width: 90px;
}

.theme-option:hover {
  border-color: #C7D2FE;
}

.theme-option.active {
  border-color: #6366F1;
  background: #EEF2FF;
}

.theme-swatch {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  flex-shrink: 0;
}

.theme-name {
  font-size: 13px;
  color: #1E293B;
  font-weight: 500;
}

.theme-check {
  position: absolute;
  top: -8px;
  right: -8px;
  width: 22px;
  height: 22px;
  border-radius: 50%;
  background: #6366F1;
  color: #fff;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 14px;
}
</style>