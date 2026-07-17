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

    <!-- Package Edit Dialog -->
    <el-dialog v-model="dialogVisible" title="编辑套餐" width="550px" :close-on-click-modal="false">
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
        <el-form-item label="功能特性" prop="features">
          <el-input v-model="form.features" type="textarea" :rows="3" placeholder="用逗号分隔功能特性" />
        </el-form-item>
        <el-form-item label="描述" prop="description">
          <el-input v-model="form.description" type="textarea" :rows="2" />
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
import { ref, onMounted } from 'vue'
import { getPackageList, updatePackage } from '@/api/packages'
import { ElMessage } from 'element-plus'

const loading = ref(false)
const packageList = ref([])
const dialogVisible = ref(false)
const submitLoading = ref(false)
const formRef = ref(null)
const editId = ref(null)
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
  price: [{ required: true, message: '请输入价格', trigger: 'blur' }],
  maxStaff: [{ required: true, message: '请输入最大员工数', trigger: 'blur' }]
}

async function fetchData() {
  loading.value = true
  try {
    const { data } = await getPackageList()
    packageList.value = data.data || data.rows || []
  } catch (e) {
    packageList.value = []
  } finally {
    loading.value = false
  }
}

function openEdit(row) {
  editId.value = row.id
  form.value = { ...row, features: row.features || '' }
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return
  submitLoading.value = true
  try {
    await updatePackage(editId.value, { ...form.value })
    ElMessage.success('编辑成功')
    dialogVisible.value = false
    fetchData()
  } catch (e) {
    // error handled by interceptor
  } finally {
    submitLoading.value = false
  }
}

onMounted(fetchData)
</script>
