<template>
  <div>
    <div class="page-container">
      <div class="table-actions">
        <el-button type="primary" @click="openCreate">新增等级</el-button>
      </div>

      <el-table :data="list" v-loading="loading" stripe style="width: 100%">
        <el-table-column prop="sort" label="排序" width="80" />
        <el-table-column prop="name" label="等级名" width="140" />
        <el-table-column prop="minPoints" label="阈值积分" width="120" />
        <el-table-column label="折扣" width="100">
          <template #default="{ row }">{{ row.discount }}</template>
        </el-table-column>
        <el-table-column prop="giftPoints" label="升级赠送积分" width="130" />
        <el-table-column label="状态" width="90">
          <template #default="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : 'info'">{{ row.status === 1 ? '启用' : '禁用' }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="remark" label="备注" min-width="180" show-overflow-tooltip />
        <el-table-column label="操作" width="160" fixed="right">
          <template #default="{ row }">
            <el-button type="primary" link size="small" @click="openEdit(row)">编辑</el-button>
            <el-button type="danger" link size="small" @click="handleDelete(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑等级' : '新增等级'" width="480px" :close-on-click-modal="false">
      <el-form ref="formRef" :model="form" :rules="formRules" label-width="110px">
        <el-form-item label="等级名" prop="name">
          <el-input v-model="form.name" placeholder="如：普通/银卡/金卡/钻石" />
        </el-form-item>
        <el-form-item label="排序" prop="sort">
          <el-input-number v-model="form.sort" :min="1" :step="1" />
          <div style="color: #999; font-size: 12px; margin-top: 4px">数字越小等级越低，1 为最低等级</div>
        </el-form-item>
        <el-form-item label="阈值积分" prop="minPoints">
          <el-input-number v-model="form.minPoints" :min="0" :step="500" />
          <div style="color: #999; font-size: 12px; margin-top: 4px">累计积分达到此值将自动升级到此等级</div>
        </el-form-item>
        <el-form-item label="折扣" prop="discount">
          <el-input-number v-model="form.discount" :min="0.01" :max="1.00" :step="0.05" :precision="2" />
        </el-form-item>
        <el-form-item label="升级赠送积分">
          <el-input-number v-model="form.giftPoints" :min="0" :step="50" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="form.remark" type="textarea" :rows="2" />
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
import { ref, reactive, onMounted } from 'vue'
import {
  getMemberLevelList, createMemberLevel, updateMemberLevel, deleteMemberLevel
} from '../../../api/member-levels'
import { ElMessage, ElMessageBox } from 'element-plus'
import { formatTime } from '../../../utils/format'

const loading = ref(false)
const list = ref([])
const dialogVisible = ref(false)
const isEdit = ref(false)
const submitLoading = ref(false)
const formRef = ref(null)
const editId = ref(null)
const form = reactive({
  name: '', sort: 1, minPoints: 0, discount: 1.00, giftPoints: 0, remark: ''
})

const formRules = {
  name: [{ required: true, message: '请输入等级名', trigger: 'blur' }],
  sort: [{ required: true, message: '请输入排序', trigger: 'blur' }],
  minPoints: [{ required: true, message: '请输入阈值积分', trigger: 'blur' }],
  discount: [{ required: true, message: '请输入折扣', trigger: 'blur' }]
}

async function fetchData() {
  loading.value = true
  try {
    const res = await getMemberLevelList({ page: 1, pageSize: 100 })
    list.value = (res.data || []).sort((a, b) => a.sort - b.sort)
  } catch { list.value = [] } finally { loading.value = false }
}

function openCreate() {
  isEdit.value = false
  editId.value = null
  Object.assign(form, { name: '', sort: list.value.length + 1, minPoints: 0, discount: 1.00, giftPoints: 0, remark: '' })
  dialogVisible.value = true
}

function openEdit(row) {
  isEdit.value = true
  editId.value = row.id
  Object.assign(form, {
    name: row.name, sort: row.sort, minPoints: row.minPoints,
    discount: row.discount, giftPoints: row.giftPoints, remark: row.remark || ''
  })
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return
  submitLoading.value = true
  try {
    if (isEdit.value) {
      await updateMemberLevel(editId.value, form)
      ElMessage.success('编辑成功')
    } else {
      await createMemberLevel(form)
      ElMessage.success('新增成功')
    }
    dialogVisible.value = false
    fetchData()
  } catch {} finally { submitLoading.value = false }
}

async function handleDelete(row) {
  try {
    await ElMessageBox.confirm(`确认删除等级「${row.name}」？`, '警告', {
      confirmButtonText: '确认', cancelButtonText: '取消', type: 'warning'
    })
    await deleteMemberLevel(row.id)
    ElMessage.success('删除成功')
    fetchData()
  } catch {}
}

onMounted(fetchData)
</script>
