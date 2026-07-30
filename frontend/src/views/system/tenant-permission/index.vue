<template>
  <div>
    <div class="search-form">
      <el-form :model="query" :inline="true">
        <el-form-item label="模块">
          <el-select v-model="query.module" placeholder="全部模块" clearable style="width: 180px">
            <el-option v-for="m in moduleOptions" :key="m" :label="m" :value="m" />
          </el-select>
        </el-form-item>
        <el-form-item label="关联功能">
          <el-select v-model="query.featureCode" placeholder="全部功能" clearable style="width: 180px">
            <el-option v-for="f in featureList" :key="f.code" :label="f.name" :value="f.code" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="search">查询</el-button>
          <el-button @click="resetSearch">重置</el-button>
          <el-button @click="expandAll = !expandAll">{{ expandAll ? '折叠全部' : '展开全部' }}</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div class="page-container">
      <div class="table-actions">
        <el-button v-permission="'system:tenant-permission:add'" type="primary" @click="openCreate(0)">新增顶级权限</el-button>
        <el-button v-permission="'system:tenant-permission:sync'" type="success" plain @click="handleSync">从代码同步</el-button>
      </div>

      <el-table
        ref="tableRef"
        :data="permissionList"
        v-loading="loading"
        row-key="id"
        :default-expand-all="expandAll"
        :tree-props="{ children: 'children', hasChildren: 'hasChildren' }"
        stripe
        @row-click="handleRowClick"
      >
        <el-table-column prop="name" label="名称" min-width="200">
          <template #default="{ row }">
            <el-icon v-if="row.icon" style="margin-right: 6px; vertical-align: middle">
              <component :is="row.icon" />
            </el-icon>
            {{ row.name }}
          </template>
        </el-table-column>
        <el-table-column prop="code" label="权限编码" width="200" />
        <el-table-column label="类型" width="100">
          <template #default="{ row }">
            <el-tag v-if="row.type === 0" type="info">菜单</el-tag>
            <el-tag v-else-if="row.type === 1" type="success">按钮</el-tag>
            <el-tag v-else-if="row.type === 2" type="warning">功能开关</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="module" label="模块" width="120" />
        <el-table-column label="关联功能" width="150">
          <template #default="{ row }">
            {{ row.featureCode ? (featureMap[row.featureCode] || row.featureCode) : '—' }}
          </template>
        </el-table-column>
        <el-table-column prop="action" label="操作" width="100" />
        <el-table-column prop="sort" label="排序" width="70" />
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : 'danger'">
              {{ row.status === 1 ? '启用' : '禁用' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="200" fixed="right">
          <template #default="{ row }">
            <el-button v-permission="'system:tenant-permission:add'" type="primary" link size="small" @click.stop="openCreate(row.id)">新增子项</el-button>
            <el-button v-permission="'system:tenant-permission:edit'" type="primary" link size="small" @click.stop="openEdit(row)">编辑</el-button>
            <el-button v-permission="'system:tenant-permission:delete'" type="danger" link size="small" @click.stop="handleDelete(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑权限' : '新增权限'" width="650px" :close-on-click-modal="false">
      <el-tabs v-model="activeTab">
        <!-- Tab 1: Basic Info -->
        <el-tab-pane label="基础信息" name="basic">
          <el-form ref="formRef" :model="form" :rules="formRules" label-width="100px" style="margin-top: 10px">
            <el-form-item label="上级权限">
              <el-cascader
                v-model="form.parentId"
                :options="permissionOptions"
                :props="{ value: 'id', label: 'name', emitPath: false, checkStrictly: true, expandTrigger: 'hover' }"
                clearable
                placeholder="留空视为顶级权限"
                style="width: 100%"
              />
            </el-form-item>
            <el-form-item label="名称" prop="name">
              <el-input v-model="form.name" placeholder="如：查看门店" />
            </el-form-item>
            <el-form-item label="权限编码" prop="code">
              <el-input v-model="form.code" placeholder="如：store:view" :disabled="isEdit" />
            </el-form-item>
            <el-form-item label="类型" prop="type">
              <el-radio-group v-model="form.type">
                <el-radio :value="0">菜单</el-radio>
                <el-radio :value="2">功能开关</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="模块" prop="module">
              <el-input v-model="form.module" placeholder="如：store / feature" />
            </el-form-item>
            <el-form-item label="关联功能">
              <el-select v-model="form.featureCode" placeholder="选择关联的功能模块" clearable style="width: 100%">
                <el-option v-for="f in featureList" :key="f.code" :label="f.name" :value="f.code" />
              </el-select>
            </el-form-item>
            <el-form-item label="路由地址" v-if="form.type === 0">
              <el-input v-model="form.path" placeholder="如：/tenant/stores" />
            </el-form-item>
            <el-form-item label="图标" v-if="form.type !== 1">
              <el-input v-model="form.icon" placeholder="图标名称" />
            </el-form-item>
            <el-form-item label="排序">
              <el-input-number v-model="form.sort" :min="0" :max="999" />
            </el-form-item>
            <el-form-item label="是否显示" v-if="form.type !== 1">
              <el-radio-group v-model="form.visible">
                <el-radio :value="1">显示</el-radio>
                <el-radio :value="0">隐藏</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="状态">
              <el-radio-group v-model="form.status">
                <el-radio :value="1">启用</el-radio>
                <el-radio :value="0">禁用</el-radio>
              </el-radio-group>
            </el-form-item>
          </el-form>
        </el-tab-pane>

        <!-- Tab 2: Button Permissions (edit mode only) -->
        <el-tab-pane v-if="isEdit" label="按钮权限" name="buttons">
          <div class="button-section-header">
            <span class="button-section-tip">管理当前菜单下的按钮权限</span>
            <el-button type="primary" size="small" @click="openButtonCreate">新增按钮</el-button>
          </div>
          <el-table :data="buttonList" size="small" max-height="350" stripe v-loading="btnLoading" style="margin-top: 12px">
            <el-table-column prop="name" label="名称" min-width="120" />
            <el-table-column prop="code" label="权限编码" width="200" />
            <el-table-column prop="sort" label="排序" width="70" />
            <el-table-column label="操作" width="130">
              <template #default="{ row }">
                <el-button type="primary" link size="small" @click="openButtonEdit(row)">编辑</el-button>
                <el-button type="danger" link size="small" @click="handleButtonDelete(row)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <div v-if="!buttonList.length" class="button-empty">
            暂无按钮权限，点击「新增按钮」添加
          </div>
        </el-tab-pane>
      </el-tabs>

      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmit">确认</el-button>
      </template>
    </el-dialog>

    <!-- Button Form Sub-Dialog -->
    <el-dialog v-model="btnDialogVisible" :title="btnIsEdit ? '编辑按钮' : '新增按钮'" width="420px" :close-on-click-modal="false">
      <el-form ref="btnFormRef" :model="btnForm" :rules="btnFormRules" label-width="80px">
        <el-form-item label="名称" prop="name">
          <el-input v-model="btnForm.name" placeholder="按钮名称" />
        </el-form-item>
        <el-form-item label="权限编码" prop="code">
          <el-input v-model="btnForm.code" placeholder="如：store:view" />
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="btnForm.sort" :min="0" :max="999" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="btnDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="btnSubmitLoading" @click="handleButtonSubmit">确认</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import {
  getTenantPermissionTree,
  createTenantPermission,
  updateTenantPermission,
  deleteTenantPermission,
  syncTenantPermissions
} from '@/api/tenant-permission'
import { getFeatureList } from '@/api/features'

const loading = ref(false)
const submitLoading = ref(false)
const dialogVisible = ref(false)
const expandAll = ref(false)
const isEdit = ref(false)
const editId = ref(0)
const tableRef = ref()
const formRef = ref()
const activeTab = ref('basic')

// ---- Button permission state ----

const buttonList = ref([])
const btnLoading = ref(false)
const btnDialogVisible = ref(false)
const btnIsEdit = ref(false)
const btnEditId = ref(null)
const btnSubmitLoading = ref(false)
const btnFormRef = ref()
const btnForm = reactive({
  name: '',
  code: '',
  sort: 0,
  featureCode: ''
})
const btnFormRules = {
  name: [{ required: true, message: '请输入按钮名称', trigger: 'blur' }],
  code: [
    { required: true, message: '请输入权限编码', trigger: 'blur' },
    { pattern: /^[a-z][a-z0-9_-]*:[a-z][a-z0-9_-]*$/, message: '权限编码格式为 模块:操作（如 store:view）', trigger: 'blur' }
  ]
}

const permissionList = ref([])
const permissionOptionsRaw = ref([])

const query = reactive({ module: '', featureCode: '' })

const form = reactive({
  parentId: null,
  name: '',
  code: '',
  type: 0,
  module: '',
  path: '',
  icon: '',
  sort: 0,
  visible: 1,
  status: 1,
  featureCode: ''
})

const formRules = {
  name: [{ required: true, message: '请输入名称', trigger: 'blur' }],
  code: [
    { required: true, message: '请输入权限编码', trigger: 'blur' },
    { pattern: /^[a-z][a-z0-9_-]*:[a-z][a-z0-9_-]*$/, message: '权限编码格式为 模块:操作（如 store:view）', trigger: 'blur' }
  ],
  type: [{ required: true, message: '请选择类型', trigger: 'change' }],
  module: [{ required: true, message: '请输入模块', trigger: 'blur' }]
}

const moduleOptions = computed(() => {
  const set = new Set()
  const walk = (nodes) => {
    (nodes || []).forEach(n => {
      if (n.module) set.add(n.module)
      if (n.children) walk(n.children)
    })
  }
  walk(permissionOptionsRaw.value)
  return Array.from(set).sort()
})

const featureList = ref([])
const featureMap = computed(() => {
  const map = {}
  featureList.value.forEach(f => { map[f.code] = f.name })
  return map
})

const permissionOptions = computed(() => {
  const menus = filterMenuTree(permissionOptionsRaw.value || [])
  return [{ id: '0', name: '顶级权限' }, ...menus]
})

onMounted(async () => {
  await fetchData()
  await fetchFeatureList()
})

async function fetchFeatureList() {
  try {
    const res = await getFeatureList()
    featureList.value = res.data || []
  } catch {}
}

function filterMenuTree(nodes) {
  return (nodes || [])
    .filter(n => {
      if (n.type !== 0 && n.type !== 2) return false
      if (query.module && n.module !== query.module) return false
      if (query.featureCode && n.featureCode !== query.featureCode) return false
      return true
    })
    .map(n => ({
      ...n,
      children: n.children ? filterMenuTree(n.children) : []
    }))
}

function findPermissionInTree(tree, id) {
  for (const node of tree) {
    if (node.id === id) return node
    if (node.children) {
      const found = findPermissionInTree(node.children, id)
      if (found) return found
    }
  }
  return null
}

async function fetchData() {
  loading.value = true
  try {
    const res = await getTenantPermissionTree()
    permissionOptionsRaw.value = res.data || []
    permissionList.value = filterMenuTree(res.data || [])
  } finally {
    loading.value = false
  }
}

function search() { fetchData() }
function resetSearch() { query.module = ''; query.featureCode = ''; fetchData() }

function handleRowClick(row) {
  tableRef.value?.toggleRowExpansion(row)
}

function openCreate(parentId) {
  isEdit.value = false
  editId.value = 0
  activeTab.value = 'basic'
  form.parentId = parentId || null
  form.name = ''
  form.code = ''
  form.type = 0
  form.module = ''
  form.path = ''
  form.icon = ''
  form.sort = 0
  form.visible = 1
  form.status = 1
  form.featureCode = ''
  buttonList.value = []
  dialogVisible.value = true
}

function openEdit(row) {
  isEdit.value = true
  editId.value = row.id
  activeTab.value = 'basic'
  form.parentId = row.parentId || null
  form.name = row.name
  form.code = row.code
  form.type = row.type
  form.module = row.module
  form.path = row.path || ''
  form.icon = row.icon || ''
  form.sort = row.sort
  form.visible = row.visible
  form.status = row.status
  form.featureCode = row.featureCode || ''

  // Load button children for this menu
  const fullNode = findPermissionInTree(permissionOptionsRaw.value, row.id)
  buttonList.value = fullNode ? (fullNode.children || []).filter(c => c.type === 1) : []

  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return

  submitLoading.value = true
  try {
    const data = {
      parentId: form.parentId || 0,
      name: form.name,
      code: form.code,
      type: form.type,
      module: form.module,
      path: form.path || null,
      icon: form.icon || null,
      sort: form.sort,
      visible: form.visible,
      status: form.status,
      featureCode: form.featureCode || null
    }
    if (isEdit.value) {
      await updateTenantPermission(editId.value, { id: editId.value, ...data })
      ElMessage.success('更新成功')
    } else {
      await createTenantPermission(data)
      ElMessage.success('创建成功')
    }
    dialogVisible.value = false
    await fetchData()
  } finally {
    submitLoading.value = false
  }
}

async function handleDelete(row) {
  try {
    await ElMessageBox.confirm(`确认删除权限 "${row.name}"？此操作将同时删除其下所有子项。`, '警告', { type: 'warning' })
    await deleteTenantPermission(row.id)
    ElMessage.success('删除成功')
    await fetchData()
  } catch {}
}

// ---- Button CRUD ----

function openButtonCreate() {
  btnIsEdit.value = false
  btnEditId.value = null
  btnForm.name = ''
  btnForm.code = ''
  btnForm.sort = 0
  btnForm.featureCode = form.featureCode || ''
  btnDialogVisible.value = true
}

function openButtonEdit(row) {
  btnIsEdit.value = true
  btnEditId.value = row.id
  btnForm.name = row.name
  btnForm.code = row.code
  btnForm.sort = row.sort
  btnForm.featureCode = row.featureCode || form.featureCode || ''
  btnDialogVisible.value = true
}

async function handleButtonSubmit() {
  const valid = await btnFormRef.value.validate().catch(() => false)
  if (!valid) return

  btnSubmitLoading.value = true
  try {
    if (btnIsEdit.value) {
      await updateTenantPermission(btnEditId.value, {
        id: btnEditId.value,
        name: btnForm.name,
        code: btnForm.code,
        sort: btnForm.sort,
        type: 1,
        parentId: editId.value,
        featureCode: btnForm.featureCode || null
      })
      ElMessage.success('按钮更新成功')
    } else {
      await createTenantPermission({
        name: btnForm.name,
        code: btnForm.code,
        sort: btnForm.sort,
        type: 1,
        parentId: editId.value,
        visible: 0,
        featureCode: btnForm.featureCode || null
      })
      ElMessage.success('按钮创建成功')
    }
    btnDialogVisible.value = false
    // Refresh data and re-populate button list
    await fetchData()
    const root = findPermissionInTree(permissionOptionsRaw.value, editId.value)
    if (root) {
      buttonList.value = (root.children || []).filter(c => c.type === 1)
    }
  } finally {
    btnSubmitLoading.value = false
  }
}

async function handleButtonDelete(row) {
  try {
    await ElMessageBox.confirm(`确认删除按钮 "${row.name}"？`, '警告', { type: 'warning' })
    await deleteTenantPermission(row.id)
    ElMessage.success('删除成功')
    await fetchData()
    const root = findPermissionInTree(permissionOptionsRaw.value, editId.value)
    if (root) {
      buttonList.value = (root.children || []).filter(c => c.type === 1)
    }
  } catch {}
}

async function handleSync() {
  try {
    await ElMessageBox.confirm('将从代码中扫描 [TenantPermission] 特性并自动同步目录。已存在的项不会被覆盖。', '提示', { type: 'info' })
    loading.value = true
    const res = await syncTenantPermissions()
    ElMessage.success(res.message || '同步成功')
    await fetchData()
  } catch {} finally {
    loading.value = false
  }
}
</script>

<style scoped>
.button-section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.button-section-tip {
  font-size: 13px;
  color: #64748B;
}

.button-empty {
  text-align: center;
  padding: 32px 0;
  font-size: 13px;
  color: #94A3B8;
}

:deep(.el-table__row) {
  cursor: pointer;
}
</style>
