<template>
  <div>
    <div class="page-container">
      <el-alert title="套餐管理" type="info" description="平台套餐配置，修改后将影响新注册租户的默认套餐" show-icon :closable="false" style="margin-bottom: 16px" />

      <el-table :data="packageList" v-loading="loading" stripe>
        <el-table-column prop="level" label="级别" width="80">
          <template #default="{ row }">
            <el-tag :type="row.level === 4 ? 'danger' : row.level >= 2 ? 'warning' : 'info'">
              {{ { 0: '免费', 1: '基础', 2: '标准', 3: '商务', 4: '企业' }[row.level] || '未知' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="name" label="套餐名称" width="120" />
        <el-table-column prop="price" label="价格" width="120">
          <template #default="{ row }">{{ row.price }}元/年</template>
        </el-table-column>
        <el-table-column prop="maxStaff" label="最大员工数" width="120" />
        <el-table-column prop="maxStores" label="最大门店数" width="120" />
        <el-table-column prop="maxServices" label="最大服务数" width="120" />
        <el-table-column prop="features" label="功能特性" min-width="200" show-overflow-tooltip />
        <el-table-column prop="description" label="描述" min-width="200" show-overflow-tooltip />
        <el-table-column label="操作" width="120" fixed="right">
          <template #default="{ row }">
            <el-button v-permission="'system:package:edit'" type="primary" link size="small" @click="openEdit(row)">编辑</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <el-dialog v-model="dialogVisible" title="编辑套餐" width="750px" :close-on-click-modal="false">
      <el-tabs v-model="activeTab">
        <el-tab-pane label="基本信息" name="basic">
          <el-form ref="formRef" :model="form" :rules="formRules" label-width="120px">
            <el-form-item label="套餐名称" prop="name">
              <el-input v-model="form.name" disabled />
            </el-form-item>
            <el-form-item label="价格(元/年)" prop="price">
              <el-input-number v-model="form.price" :min="0" style="width: 100%" />
            </el-form-item>
            <el-form-item label="最大员工数" prop="maxStaff">
              <el-input-number v-model="form.maxStaff" :min="1" :max="99999" style="width: 100%" />
            </el-form-item>
            <el-form-item label="最大门店数" prop="maxStores">
              <el-input-number v-model="form.maxStores" :min="1" :max="999" style="width: 100%" />
            </el-form-item>
            <el-form-item label="最大服务数" prop="maxServices">
              <el-input-number v-model="form.maxServices" :min="1" :max="99999" style="width: 100%" />
            </el-form-item>
            <el-form-item label="功能模块" prop="features">
              <el-checkbox-group v-model="selectedFeatures">
                <el-checkbox v-for="f in featureOptions" :key="f.code" :label="f.code" :value="f.code">
                  {{ f.name }}
                </el-checkbox>
              </el-checkbox-group>
            </el-form-item>
            <el-form-item label="描述" prop="description">
              <el-input v-model="form.description" type="textarea" :rows="2" />
            </el-form-item>
          </el-form>
        </el-tab-pane>

        <el-tab-pane label="权限绑定" name="permissions">
          <div class="permission-toolbar">
            <span class="permission-tip">勾选当前套餐包含的权限。新创建的租户店长角色会自动复制此处所有勾选项。</span>
            <el-checkbox v-model="permissionExpandAll" @change="handleExpandAll">展开/折叠全部</el-checkbox>
          </div>
          <el-tree
            ref="permTreeRef"
            :data="permissionTree"
            node-key="id"
            show-checkbox
            :default-expand-all="permissionExpandAll"
            :props="{ children: 'children', label: 'name' }"
            :check-strictly="false"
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
        </el-tab-pane>
      </el-tabs>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmit">确认</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, onMounted, nextTick } from 'vue'
import { getPackageList, updatePackage } from '@/api/packages'
import { getPackagePermissions, updatePackagePermissions } from '@/api/package-permission'
import { getFeatureList } from '@/api/features'
import { ElMessage } from 'element-plus'

const loading = ref(false)
const packageList = ref([])
const dialogVisible = ref(false)
const submitLoading = ref(false)
const formRef = ref(null)
const editId = ref(null)
const activeTab = ref('basic')

const permTreeRef = ref(null)
const permissionTree = ref([])
const permLoading = ref(false)
const permissionExpandAll = ref(true)

const form = ref({
  name: '',
  price: 0,
  maxStaff: 1,
  maxStores: 1,
  maxServices: 1,
  features: '',
  description: ''
})

const formRules = {
  price: [{ required: true, type: 'number', message: '请输入价格', trigger: 'blur' }],
  maxStaff: [{ required: true, type: 'number', message: '请输入最大员工数', trigger: 'blur' }]
}

const featureOptions = ref([])
const selectedFeatures = ref([])

async function fetchData() {
  loading.value = true
  try {
    const res = await getPackageList()
    packageList.value = res.data || []
  } catch (e) {
    packageList.value = []
  } finally {
    loading.value = false
  }
}

async function openEdit(row) {
  editId.value = row.id
  form.value = {
    ...row,
    features: row.features || '',
    price: row.price ?? 0,
    maxStaff: row.maxStaff ?? 1,
    maxStores: row.maxStores ?? 1,
    maxServices: row.maxServices ?? 1
  }
  selectedFeatures.value = row.features ? row.features.split(',').map(s => s.trim()).filter(Boolean) : []
  activeTab.value = 'basic'
  permissionTree.value = []
  dialogVisible.value = true
  await loadPackagePermissions(row.id)
}

async function loadPackagePermissions(packageId) {
  permLoading.value = true
  try {
    const res = await getPackagePermissions(packageId)
    const tree = res.data || []
    permissionTree.value = tree
    const checkedIds = collectCheckedIds(tree)
    await nextTick()
    permTreeRef.value?.setCheckedKeys(checkedIds)
  } finally {
    permLoading.value = false
  }
}

function collectCheckedIds(nodes) {
  const ids = []
  const walk = (list) => {
    list.forEach(n => {
      if (n.isChecked && !n.children?.length) ids.push(n.id)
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
  if (activeTab.value === 'basic') {
    if (!formRef.value) {
      await nextTick()
    }
    if (formRef.value) {
      const valid = await formRef.value.validate().catch(() => false)
      if (!valid) return
    }
  }

  submitLoading.value = true
  try {
    await updatePackage(editId.value, { ...form.value, id: editId.value, features: selectedFeatures.value.join(',') })

    const checkedNodes = permTreeRef.value?.getCheckedNodes() || []
    const halfChecked = permTreeRef.value?.getHalfCheckedNodes() || []
    const allChecked = [...checkedNodes, ...halfChecked]
    const codes = allChecked.map(n => n.code).filter(Boolean)
    await updatePackagePermissions(editId.value, codes)

    ElMessage.success('编辑成功')
    dialogVisible.value = false
    fetchData()
  } catch (e) {
    // error handled by interceptor
  } finally {
    submitLoading.value = false
  }
}

async function loadFeatureOptions() {
  try {
    const res = await getFeatureList()
    featureOptions.value = res.data || []
  } catch {
    featureOptions.value = []
  }
}

onMounted(() => {
  fetchData()
  loadFeatureOptions()
})
</script>

<style scoped>
.permission-toolbar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 12px;
}

.permission-tip {
  font-size: 13px;
  color: #64748B;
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
