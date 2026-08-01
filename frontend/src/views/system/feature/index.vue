<template>
  <div>
    <div class="search-form">
      <el-form :model="query" :inline="true">
        <el-form-item label="功能名称">
          <el-input v-model="query.keyword" placeholder="功能名称/编码" clearable @keyup.enter="search" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="search">查询</el-button>
          <el-button @click="resetSearch">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div class="page-container">
  
      <div class="table-actions">
        <el-button v-permission="'system:feature:add'" type="primary" @click="openCreate">新增功能</el-button>
      </div>

      <el-table :data="filteredList" v-loading="loading" stripe>
        <el-table-column prop="code" label="功能编码" width="180" />
        <el-table-column prop="name" label="功能名称" width="180" />
        <el-table-column prop="description" label="描述" min-width="250" show-overflow-tooltip />
        <el-table-column prop="icon" label="图标" width="100" />
        <el-table-column prop="sort" label="排序" width="80" />
        <el-table-column label="状态" width="100">
          <template #default="{ row }">
            <el-switch
              v-model="row.status"
              :active-value="1"
              :inactive-value="0"
              :loading="row._statusLoading"
              @change="(val) => handleStatusChange(row, val)"
            />
          </template>
        </el-table-column>
        <el-table-column label="操作" width="160" fixed="right">
          <template #default="{ row }">
            <el-button v-permission="'system:feature:edit'" type="primary" link size="small" @click="openEdit(row)">编辑</el-button>
            <el-button v-permission="'system:feature:delete'" type="danger" link size="small" @click="handleDelete(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑功能' : '新增功能'" width="520px" :close-on-click-modal="false">
      <el-form ref="formRef" :model="form" :rules="formRules" label-width="100px">
        <el-form-item label="功能编码" prop="code">
          <el-input v-model="form.code" placeholder="功能编码，如 feature:booking" :disabled="isEdit" />
        </el-form-item>
        <el-form-item label="功能名称" prop="name">
          <el-input v-model="form.name" placeholder="功能名称" />
        </el-form-item>
        <el-form-item label="图标" prop="icon">
          <el-input v-model="form.icon" placeholder="图标名称（可选）" />
        </el-form-item>
        <el-form-item label="排序" prop="sort">
          <el-input-number v-model="form.sort" :min="0" :max="999" style="width: 100%" />
        </el-form-item>
        <el-form-item label="状态" prop="status" v-if="!isEdit">
          <el-radio-group v-model="form.status">
            <el-radio :value="1">启用</el-radio>
            <el-radio :value="0">禁用</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="描述" prop="description">
          <el-input v-model="form.description" type="textarea" :rows="3" placeholder="功能描述" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmit">确认</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { getFeatureList, createFeature, updateFeature, deleteFeature, updateFeatureStatus } from '@/api/features'
import { ElMessage, ElMessageBox } from 'element-plus'

const loading = ref(false)
const featureList = ref([])

const query = reactive({
  keyword: ''
})

const filteredList = computed(() => {
  const kw = query.keyword.trim().toLowerCase()
  if (!kw) return featureList.value
  return featureList.value.filter(f =>
    (f.name || '').toLowerCase().includes(kw) ||
    (f.code || '').toLowerCase().includes(kw)
  )
})

const dialogVisible = ref(false)
const isEdit = ref(false)
const editId = ref(null)
const submitLoading = ref(false)
const formRef = ref(null)

const form = reactive({
  code: '',
  name: '',
  description: '',
  icon: '',
  sort: 0,
  status: 1
})

const formRules = {
  code: [{ required: true, message: '请输入功能编码', trigger: 'blur' }],
  name: [{ required: true, message: '请输入功能名称', trigger: 'blur' }]
}

async function fetchData() {
  loading.value = true
  try {
    const res = await getFeatureList()
    featureList.value = (res.data || []).map(f => ({ ...f, _statusLoading: false }))
  } catch (e) {
    featureList.value = []
  } finally {
    loading.value = false
  }
}

function search() {
  // 前端过滤，filtered 计算属性自动响应
}

function resetSearch() {
  query.keyword = ''
}

function openCreate() {
  isEdit.value = false
  editId.value = null
  form.code = ''
  form.name = ''
  form.description = ''
  form.icon = ''
  form.sort = 0
  form.status = 1
  dialogVisible.value = true
}

function openEdit(row) {
  isEdit.value = true
  editId.value = row.id
  form.code = row.code
  form.name = row.name
  form.description = row.description || ''
  form.icon = row.icon || ''
  form.sort = row.sort ?? 0
  form.status = row.status ?? 1
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return

  submitLoading.value = true
  try {
    if (isEdit.value) {
      await updateFeature(editId.value, {
        id: editId.value,
        name: form.name,
        description: form.description,
        icon: form.icon,
        sort: form.sort
      })
      ElMessage.success('更新成功')
    } else {
      await createFeature({
        code: form.code,
        name: form.name,
        description: form.description,
        icon: form.icon,
        sort: form.sort,
        status: form.status
      })
      ElMessage.success('创建成功')
    }
    dialogVisible.value = false
    await fetchData()
  } catch (e) {
    // error handled by interceptor
  } finally {
    submitLoading.value = false
  }
}

async function handleDelete(row) {
  try {
    await ElMessageBox.confirm(`确认删除功能 "${row.name}"？`, '警告', { type: 'warning' })
    await deleteFeature(row.id)
    ElMessage.success('删除成功')
    await fetchData()
  } catch {}
}

async function handleStatusChange(row, val) {
  row._statusLoading = true
  try {
    await updateFeatureStatus(row.id, val)
    ElMessage.success(val === 1 ? '已启用' : '已禁用')
  } catch {
    row.status = val === 1 ? 0 : 1
  } finally {
    row._statusLoading = false
  }
}

onMounted(fetchData)
</script>
