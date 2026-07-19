<template>
  <div>
    <div class="search-form">
      <el-form :model="query" :inline="true">
        <el-form-item label="租户名称">
          <el-input v-model="query.name" placeholder="租户名称" clearable />
        </el-form-item>
        <el-form-item label="租户编码">
          <el-input v-model="query.tenantCode" placeholder="租户编码" clearable style="width: 130px" />
        </el-form-item>
        <el-form-item label="联系人">
          <el-input v-model="query.contactName" placeholder="联系人" clearable />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="search">查询</el-button>
          <el-button @click="resetSearch">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div class="page-container">
      <div class="table-actions">
        <el-button v-permission="'system:tenant:add'" type="primary" @click="openCreate">新增租户</el-button>
      </div>

      <el-table :data="tenantList" v-loading="loading" stripe style="width: 100%">
        <el-table-column label="ID" header-align="center" align="center"  width="200">
          <template #default="{ row }">
            <div style="display: inline-flex; align-items: center; gap: 4px;">
              <el-tooltip :content="String(row.id)" placement="top" effect="dark">
                <span style="font-family: monospace; cursor: pointer;">{{ String(row.id).slice(-8) }}</span>
              </el-tooltip>
              <el-icon class="copy-icon" @click="copyId(row.id)"><CopyDocument /></el-icon>
            </div>
          </template>
        </el-table-column>
        <el-table-column prop="tenantCode" header-align="center" align="center"  label="租户编码" width="80" />
        <el-table-column prop="tenantName" header-align="center" align="center"  label="租户名称" width="250" />
        <el-table-column prop="contactName" header-align="center" align="center"  label="联系人" width="120" />
        <el-table-column prop="contactPhone" header-align="center" align="center"  label="联系电话" width="140" />
        <el-table-column prop="packageId" header-align="center" align="center"  label="套餐" width="100">
          <template #default="{ row }">
            <el-tag :type="Number(row.packageId) === 4 ? 'danger' : Number(row.packageId) >= 2 ? 'warning' : 'info'">
              {{ { 0: '免费版', 1: '基础版', 2: '标准版', 3: '商务版', 4: '企业版' }[Number(row.packageId)] || '未设置' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column header-align="center" align="center"  label="到期时间" width="250">
          <template #default="{ row }">{{ formatTime(row.packageExpireTime) }}</template>
        </el-table-column>
        <el-table-column label="功能" header-align="center" align="center" width="220">
          <template #default="{ row }">
            <el-tag v-if="row.hasSchedule" size="small" style="margin: 2px">排班</el-tag>
            <el-tag v-if="row.hasMember" size="small" type="success" style="margin: 2px">会员</el-tag>
            <el-tag v-if="row.hasCard" size="small" type="warning" style="margin: 2px">会员卡</el-tag>
            <el-tag v-if="row.hasMarketing" size="small" type="danger" style="margin: 2px">营销</el-tag>
            <el-tag v-if="row.hasReport" size="small" type="info" style="margin: 2px">报表</el-tag>
            <el-tag v-if="row.hasMultiStore" size="small" type="primary" style="margin: 2px">多门店</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="上限" header-align="center" align="center" width="170">
          <template #default="{ row }">
            <div style="font-size: 12px; line-height: 1.6">
              <div>员工 {{ row.staffLimit ?? 0 }}</div>
              <div>门店 {{ row.storeLimit ?? 0 }}</div>
              <div v-if="row.monthOrderLimit > 0">月订单 {{ row.monthOrderLimit }}</div>
              <div v-else>月订单 不限</div>
            </div>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : 'danger'">{{ row.status === 1 ? '启用' : '禁用' }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="创建时间" header-align="center" align="center"  min-width="250">
          <template #default="{ row }">{{ formatTime(row.createTime) }}</template>
        </el-table-column>
        <el-table-column label="操作" header-align="center" align="center"  width="220" fixed="right">
          <template #default="{ row }">
            <el-button v-permission="'system:tenant:edit'" type="primary" link size="small" @click="openEdit(row)">编辑</el-button>
            <el-button v-permission="'system:tenant:edit'" type="success" link size="small" @click="openPackageEdit(row)">套餐</el-button>
            <el-button v-permission="'system:tenant:delete'" type="danger" link size="small" @click="handleDelete(row)">删除</el-button>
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
    </div>

    <!-- Tenant Form Dialog -->
    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑租户' : '新增租户'" width="620px" :close-on-click-modal="false">
      <el-form ref="formRef" :model="form" :rules="formRules" label-width="100px">
        <el-tabs v-model="activeTab">
          <el-tab-pane label="基本信息" name="basic">
            <el-form-item v-if="isEdit" label="租户ID">
              <div style="display: inline-flex; align-items: center; gap: 8px;">
                <span style="font-family: monospace; color: #606266;">{{ editId }}</span>
                <el-icon class="copy-icon" @click="copyId(editId)"><CopyDocument /></el-icon>
              </div>
            </el-form-item>
            <el-form-item label="租户名称" prop="tenantName">
              <el-input v-model="form.tenantName" placeholder="租户名称" />
            </el-form-item>
            <el-form-item label="租户编码" prop="tenantCode">
              <el-input v-model="form.tenantCode" placeholder="留空自动生成（5位数字）" maxlength="10" />
              <template #tip><span style="color: #999; font-size: 12px;">留空自动生成 00001、00002…</span></template>
            </el-form-item>
            <el-form-item label="联系人" prop="contactName">
              <el-input v-model="form.contactName" placeholder="联系人" />
            </el-form-item>
            <el-form-item label="联系电话" prop="contactPhone">
              <el-input v-model="form.contactPhone" placeholder="联系电话" />
            </el-form-item>
            <el-form-item label="邮箱" prop="email">
              <el-input v-model="form.email" placeholder="邮箱" />
            </el-form-item>
            <el-form-item label="套餐">
              <el-select v-model="form.packageId" placeholder="请选择套餐" style="width: 100%">
                <el-option :value="0" label="免费版" />
                <el-option :value="1" label="基础版 - 99元/年" />
                <el-option :value="2" label="标准版 - 199元/年" />
                <el-option :value="3" label="商务版 - 399元/年" />
                <el-option :value="4" label="企业版 - 599元/年" />
              </el-select>
            </el-form-item>
            <el-form-item label="到期时间">
              <el-date-picker v-model="form.packageExpireTime" type="date" placeholder="选择到期时间" style="width: 100%" value-format="YYYY-MM-DD" />
            </el-form-item>
            <el-form-item label="状态" prop="status">
              <el-radio-group v-model="form.status">
                <el-radio :value="1">启用</el-radio>
                <el-radio :value="0">禁用</el-radio>
              </el-radio-group>
            </el-form-item>
          </el-tab-pane>

          <el-tab-pane label="功能配置" name="feature">
            <p style="color: #999; font-size: 12px; margin: 0 0 16px;">从套餐复制，可针对本租户独立调整</p>

            <el-form-item label="员工上限">
              <el-input-number v-model="form.staffLimit" :min="0" :max="99999" controls-position="right" />
              <span style="color: #999; font-size: 12px; margin-left: 8px">0 表示不限</span>
            </el-form-item>

            <el-form-item label="门店上限">
              <el-input-number v-model="form.storeLimit" :min="1" :max="999" controls-position="right" />
            </el-form-item>

            <el-form-item label="月订单上限">
              <el-input-number v-model="form.monthOrderLimit" :min="0" :max="999999" controls-position="right" />
              <span style="color: #999; font-size: 12px; margin-left: 8px">0 表示不限</span>
            </el-form-item>

            <el-form-item label="短信余额">
              <el-input-number v-model="form.smsBalance" :min="0" :max="999999" controls-position="right" />
            </el-form-item>

            <el-form-item label="权限配置">
              <div class="permission-wrapper">
                <div class="permission-toolbar">
                  <el-checkbox v-model="permissionExpandAll" @change="handleExpandAll">展开/折叠全部</el-checkbox>
                </div>
                <div style="max-height: 400px; overflow-y: auto;">
                  <el-tree
                    v-if="permissionTree.length"
                    ref="permTreeRef"
                    :data="permissionTree"
                    node-key="id"
                    show-checkbox
                    :default-expand-all="permissionExpandAll"
                    :props="{ children: 'children', label: 'name' }"
                    v-loading="permLoading"
                  >
                    <template #default="{ data }">
                      <span class="perm-node">
                        <span>{{ data.name }}</span>
                        <el-tag v-if="data.type === 0" type="info" size="small" style="margin-left: 8px">菜单</el-tag>
                        <el-tag v-else-if="data.type === 1" type="success" size="small" style="margin-left: 8px">按钮</el-tag>
                        <el-tag v-else-if="data.type === 2" type="warning" size="small" style="margin-left: 8px">功能</el-tag>
                        <span class="perm-code">{{ data.code }}</span>
                      </span>
                    </template>
                  </el-tree>
                  <el-empty v-else description="暂无权限数据" :image-size="80" style="padding: 40px 0;" />
                </div>
              </div>
            </el-form-item>
          </el-tab-pane>
        </el-tabs>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmit">确认</el-button>
      </template>
    </el-dialog>

    <!-- Package Assignment Dialog -->
    <el-dialog v-model="pkgDialogVisible" title="设置套餐" width="450px" :close-on-click-modal="false">
      <el-form :model="pkgForm" label-width="100px">
        <el-form-item label="租户">
          <span>{{ pkgForm.tenantName }}</span>
        </el-form-item>
        <el-form-item label="套餐等级" prop="packageLevel">
          <el-select v-model="pkgForm.packageLevel" style="width: 100%">
            <el-option :value="0" label="免费版" />
            <el-option :value="1" label="基础版 - 99元/年" />
            <el-option :value="2" label="标准版 - 199元/年" />
            <el-option :value="3" label="商务版 - 399元/年" />
            <el-option :value="4" label="企业版 - 599元/年" />
          </el-select>
        </el-form-item>
        <el-form-item label="到期时间" prop="expireTime">
          <el-date-picker v-model="pkgForm.expireTime" type="date" placeholder="选择到期时间" style="width: 100%" value-format="YYYY-MM-DD" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="pkgDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="pkgLoading" @click="handlePackageSubmit">确认</el-button>
      </template>
    </el-dialog>

    <!-- Credentials Dialog -->
    <el-dialog v-model="credentialDialogVisible" title="租户创建成功" width="480px" :close-on-click-modal="false">
      <div style="padding: 10px 0">
        <el-alert title="请妥善保管以下账号信息，关闭后不再显示" type="warning" :closable="false" show-icon style="margin-bottom: 16px" />
        <el-descriptions :column="1" border>
          <el-descriptions-item label="租户编码">{{ credentials.tenantCode }}</el-descriptions-item>
          <el-descriptions-item label="管理员账号">{{ credentials.username }}</el-descriptions-item>
          <el-descriptions-item label="管理员密码">
            <span style="font-family: monospace; font-size: 14px; color: #e6a23c; font-weight: bold">{{ credentials.password }}</span>
          </el-descriptions-item>
        </el-descriptions>
      </div>
      <template #footer>
        <el-button :icon="CopyDocument" @click="copyCredentials">复制账号密码</el-button>
        <el-button type="primary" @click="credentialDialogVisible = false">我已保存，关闭</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, nextTick } from 'vue'
import { getTenantList, createTenant, updateTenant, deleteTenant, getTenantPermissions, setTenantPermissions } from '@/api/tenants'
import { getTenantPermissionTree } from '@/api/tenant-permission'
import { formatTime } from '@/utils/format'
import { ElMessage, ElMessageBox } from 'element-plus'
import { CopyDocument } from '@element-plus/icons-vue'

const loading = ref(false)
const tenantList = ref([])
const total = ref(0)
const query = reactive({
  page: 1,
  pageSize: 10,
  name: '',
  tenantCode: '',
  contactName: ''
})

const dialogVisible = ref(false)
const isEdit = ref(false)
const submitLoading = ref(false)
const formRef = ref(null)
const activeTab = ref('basic')
const form = reactive({
  tenantName: '',
  tenantCode: '',
  contactName: '',
  contactPhone: '',
  email: '',
  packageId: 0,
  packageExpireTime: null,
  status: 1,
  staffLimit: 10,
  storeLimit: 1,
  monthOrderLimit: 0,
  smsBalance: 0,
  hasSchedule: true,
  hasMember: false,
  hasCard: false,
  hasMarketing: false,
  hasReport: true,
  hasMultiStore: false
})
const editId = ref(null)

const formRules = {
  tenantName: [{ required: true, message: '请输入租户名称', trigger: 'blur' }],
  contactName: [{ required: true, message: '请输入联系人', trigger: 'blur' }]
}

const permTreeRef = ref(null)
const permissionTree = ref([])
const permLoading = ref(false)
const permissionExpandAll = ref(true)

const pkgDialogVisible = ref(false)
const pkgLoading = ref(false)
const pkgForm = reactive({
  tenantId: null,
  tenantName: '',
  packageLevel: 0,
  expireTime: null
})

const credentialDialogVisible = ref(false)
const credentials = reactive({
  tenantCode: '',
  username: '',
  password: ''
})

async function copyCredentials() {
  const text = `租户编码：${credentials.tenantCode}\n管理员账号：${credentials.username}\n管理员密码：${credentials.password}`
  try {
    await navigator.clipboard.writeText(text)
    ElMessage.success('已复制账号密码到剪贴板')
  } catch {
    ElMessage.error('复制失败，请手动复制')
  }
}

async function copyId(id) {
  try {
    await navigator.clipboard.writeText(String(id))
    ElMessage.success('已复制 ID')
  } catch {
    ElMessage.error('复制失败')
  }
}

function search() {
  query.page = 1
  fetchData()
}

function resetSearch() {
  query.name = ''
  query.tenantCode = ''
  query.contactName = ''
  query.page = 1
  fetchData()
}

async function fetchData() {
  loading.value = true
  try {
    const res = await getTenantList(query)
    tenantList.value = res.data || []
    total.value = res.total || 0
  } catch (e) {
    tenantList.value = []
    total.value = 0
  } finally {
    loading.value = false
  }
}

function openCreate() {
  isEdit.value = false
  editId.value = null
  form.tenantName = ''
  form.tenantCode = ''
  form.contactName = ''
  form.contactPhone = ''
  form.email = ''
  form.packageId = 0
  form.packageExpireTime = null
  form.status = 1
  form.staffLimit = 10
  form.storeLimit = 1
  form.monthOrderLimit = 0
  form.smsBalance = 0
  form.hasSchedule = true
  form.hasMember = false
  form.hasCard = false
  form.hasMarketing = false
  form.hasReport = true
  form.hasMultiStore = false
  activeTab.value = 'basic'
  dialogVisible.value = true
}

async function openEdit(row) {
  isEdit.value = true
  editId.value = row.id
  form.tenantName = row.tenantName || ''
  form.tenantCode = row.tenantCode || ''
  form.contactName = row.contactName || ''
  form.contactPhone = row.contactPhone || ''
  form.email = row.email || ''
  form.packageId = Number(row.packageId ?? 0)
  form.packageExpireTime = formatDateToYYYYMMDD(row.packageExpireTime)
  form.status = row.status
  form.staffLimit = Number(row.staffLimit ?? 0)
  form.storeLimit = Number(row.storeLimit ?? 1)
  form.monthOrderLimit = Number(row.monthOrderLimit ?? 0)
  form.smsBalance = Number(row.smsBalance ?? 0)
  form.hasSchedule = !!row.hasSchedule
  form.hasMember = !!row.hasMember
  form.hasCard = !!row.hasCard
  form.hasMarketing = !!row.hasMarketing
  form.hasReport = !!row.hasReport
  form.hasMultiStore = !!row.hasMultiStore
  activeTab.value = 'basic'
  permissionTree.value = []
  dialogVisible.value = true
  await loadTenantPermissions(row.id)
}

function formatDateToYYYYMMDD(dateStr) {
  if (!dateStr) return null
  const d = new Date(dateStr)
  if (isNaN(d.getTime())) return null
  const year = d.getFullYear()
  const month = String(d.getMonth() + 1).padStart(2, '0')
  const day = String(d.getDate()).padStart(2, '0')
  return `${year}-${month}-${day}`
}

async function loadTenantPermissions(tenantId) {
  permLoading.value = true
  try {
    const [treeRes, permRes] = await Promise.all([
      getTenantPermissionTree(),
      getTenantPermissions(tenantId)
    ])
    permissionTree.value = treeRes.data || []
    const checkedCodes = permRes.data?.permissionCodes || []
    const checkedIds = findNodeIdsByCodes(permissionTree.value, checkedCodes)
    await nextTick()
    permTreeRef.value?.setCheckedKeys(checkedIds)
  } finally {
    permLoading.value = false
  }
}

function findNodeIdsByCodes(nodes, codes) {
  const ids = []
  const walk = (list) => {
    list.forEach(n => {
      if (codes.includes(n.code) && !n.children?.length) ids.push(n.id)
      if (n.children?.length) walk(n.children)
    })
  }
  walk(nodes || [])
  return ids
}

function handleExpandAll(val) {
  const tree = permTreeRef.value
  if (!tree) return
  const walk = (nodes) => {
    nodes.forEach(n => {
      tree.getNode(n.id)?.expand(val)
      if (n.children?.length) walk(n.children)
    })
  }
  walk(permissionTree.value)
}

async function handleSubmit() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return
  submitLoading.value = true
  try {
    if (isEdit.value) {
      const body = {
        id: editId.value,
        tenantName: form.tenantName,
        tenantCode: form.tenantCode || undefined,
        contactName: form.contactName,
        contactPhone: form.contactPhone,
        status: form.status,
        packageId: form.packageId || undefined,
        packageExpireTime: form.packageExpireTime || undefined,
        staffLimit: form.staffLimit,
        storeLimit: form.storeLimit,
        monthOrderLimit: form.monthOrderLimit,
        smsBalance: form.smsBalance,
        hasSchedule: form.hasSchedule,
        hasMember: form.hasMember,
        hasCard: form.hasCard,
        hasMarketing: form.hasMarketing,
        hasReport: form.hasReport,
        hasMultiStore: form.hasMultiStore
      }
      if (!body.tenantCode) delete body.tenantCode
      await updateTenant(editId.value, body)

      const checkedNodes = permTreeRef.value?.getCheckedNodes() || []
      const halfChecked = permTreeRef.value?.getHalfCheckedNodes() || []
      const allChecked = [...checkedNodes, ...halfChecked]
      const codes = allChecked.map(n => n.code).filter(Boolean)
      await setTenantPermissions(editId.value, codes)

      ElMessage.success('编辑成功')
      dialogVisible.value = false
    } else {
      const body = {
        tenantName: form.tenantName,
        tenantCode: form.tenantCode || undefined,
        contactName: form.contactName,
        contactPhone: form.contactPhone,
        email: form.email,
        packageId: form.packageId || undefined,
        packageExpireTime: form.packageExpireTime || undefined
      }
      const res = await createTenant(body)
      dialogVisible.value = false
      if (res.data?.adminPassword) {
        credentials.tenantCode = res.data.tenantCode || body.tenantCode || ''
        credentials.username = res.data.adminUsername
        credentials.password = res.data.adminPassword
        credentialDialogVisible.value = true
      } else {
        ElMessage.success('新增成功')
      }
    }
    fetchData()
  } catch (e) {
    // error handled by interceptor
  } finally {
    submitLoading.value = false
  }
}

function handleDelete(row) {
  ElMessageBox.confirm(`确认删除租户「${row.tenantName}」？`, '警告', {
    confirmButtonText: '确认',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    await deleteTenant(row.id)
    ElMessage.success('删除成功')
    fetchData()
  }).catch(() => {})
}

function openPackageEdit(row) {
  pkgForm.tenantId = row.id
  pkgForm.tenantName = row.tenantName
  pkgForm.packageLevel = Number(row.packageId ?? 0)
  pkgForm.expireTime = formatDateToYYYYMMDD(row.packageExpireTime)
  pkgDialogVisible.value = true
}

async function handlePackageSubmit() {
  pkgLoading.value = true
  try {
    await updateTenant(pkgForm.tenantId, {
      packageId: pkgForm.packageLevel,
      packageExpireTime: pkgForm.expireTime
    })
    ElMessage.success('套餐设置成功')
    pkgDialogVisible.value = false
    fetchData()
  } catch (e) {
    // error handled by interceptor
  } finally {
    pkgLoading.value = false
  }
}

onMounted(fetchData)
</script>

<style scoped>
.copy-icon {
  cursor: pointer;
  color: #909399;
  transition: color 0.2s;
}
.copy-icon:hover {
  color: #409eff;
}

.permission-wrapper {
  width: 100%;
}

.permission-toolbar {
  display: flex;
  justify-content: flex-end;
  align-items: center;
  margin-bottom: 12px;
}

.perm-node {
  display: inline-flex;
  align-items: center;
}

.perm-code {
  margin-left: 8px;
  font-size: 12px;
  color: #94A3B8;
  font-family: monospace;
}
</style>
