<template>
  <div>
    <div class="search-form">
      <el-form :model="query" :inline="true">
        <el-form-item label="会员">
          <el-select v-model="query.memberId" filterable clearable placeholder="选择会员" style="width: 200px">
            <el-option v-for="m in members" :key="m.id" :label="`${m.name} (${m.phone})`" :value="m.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="卡号">
          <el-input v-model="query.cardNo" placeholder="卡号" clearable />
        </el-form-item>
        <el-form-item label="类型">
          <el-select v-model="query.cardType" clearable placeholder="全部" style="width: 120px">
            <el-option label="储值卡" :value="0" />
            <el-option label="次卡" :value="1" />
          </el-select>
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="query.status" clearable placeholder="全部" style="width: 120px">
            <el-option label="禁用" :value="0" />
            <el-option label="正常" :value="1" />
            <el-option label="已冻结" :value="2" />
            <el-option label="已作废" :value="3" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="search">查询</el-button>
          <el-button @click="resetSearch">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div class="page-container">
      <div class="table-actions">
        <el-button type="primary" @click="openCreate">发卡</el-button>
      </div>

      <el-table :data="list" v-loading="loading" stripe style="width: 100%">
        <el-table-column prop="cardNo" label="卡号" width="150" />
        <el-table-column label="会员" width="160">
          <template #default="{ row }">{{ memberName(row.memberId) }}</template>
        </el-table-column>
        <el-table-column label="类型" width="80">
          <template #default="{ row }">
            <el-tag :type="row.cardType === 0 ? 'primary' : 'warning'" size="small">{{ row.cardType === 0 ? '储值卡' : '次卡' }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="余额/次数" width="120">
          <template #default="{ row }">
            <span v-if="row.cardType === 0">¥{{ row.balance }}</span>
            <span v-else>{{ row.remainCount }} 次</span>
          </template>
        </el-table-column>
        <el-table-column label="折扣" width="80">
          <template #default="{ row }">{{ row.discount }}</template>
        </el-table-column>
        <el-table-column label="状态" width="90">
          <template #default="{ row }">
            <el-tag :type="cardStatusType(row.status)" size="small">{{ cardStatusName(row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="创建时间" width="170">
          <template #default="{ row }">{{ formatTime(row.createTime) }}</template>
        </el-table-column>
        <el-table-column label="操作" width="320" fixed="right">
          <template #default="{ row }">
            <el-button v-if="row.cardType === 0" type="success" link size="small" @click="openRecharge(row)">充值</el-button>
            <el-button type="warning" link size="small" @click="openConsume(row)">消费</el-button>
            <el-button type="danger" link size="small" @click="openRefund(row)">退款</el-button>
            <el-button type="primary" link size="small" @click="openEdit(row)">编辑</el-button>
            <el-button type="danger" link size="small" @click="handleDelete(row)">删除</el-button>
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

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑会员卡' : '发卡'" width="520px" :close-on-click-modal="false">
      <el-form ref="formRef" :model="form" :rules="formRules" label-width="100px">
        <el-form-item label="会员" prop="memberId">
          <el-select v-model="form.memberId" filterable placeholder="选择会员" style="width: 100%" :disabled="isEdit">
            <el-option v-for="m in members" :key="m.id" :label="`${m.name} (${m.phone})`" :value="m.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="卡号" prop="cardNo">
          <el-input v-model="form.cardNo" placeholder="卡号" :disabled="isEdit" />
        </el-form-item>
        <el-form-item label="卡类型" prop="cardType">
          <el-radio-group v-model="form.cardType" :disabled="isEdit">
            <el-radio :value="0">储值卡</el-radio>
            <el-radio :value="1">次卡</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="form.cardType === 0" label="初始余额" prop="balance">
          <el-input-number v-model="form.balance" :min="0" :step="100" :precision="2" />
        </el-form-item>
        <el-form-item v-else label="初始次数" prop="remainCount">
          <el-input-number v-model="form.remainCount" :min="0" :step="1" />
        </el-form-item>
        <el-form-item label="折扣">
          <el-input-number v-model="form.discount" :min="0.01" :max="1.00" :step="0.05" :precision="2" />
        </el-form-item>
        <el-form-item label="过期时间">
          <el-date-picker v-model="form.expireTime" type="datetime" placeholder="留空表示永久" value-format="YYYY-MM-DDTHH:mm:ss" style="width: 100%" />
        </el-form-item>
        <el-form-item v-if="!isEdit" label="发卡赠送积分">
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

    <el-dialog v-model="rechargeVisible" title="会员卡充值" width="420px" :close-on-click-modal="false">
      <el-form :model="rechargeForm" label-width="100px">
        <el-form-item label="卡号">
          <span>{{ rechargeForm.cardNo }}</span>
        </el-form-item>
        <el-form-item label="当前余额">
          <span>¥{{ rechargeForm.balance }}</span>
        </el-form-item>
        <el-form-item label="充值金额">
          <el-input-number v-model="rechargeForm.amount" :min="0.01" :step="100" :precision="2" />
        </el-form-item>
        <el-form-item label="赠送积分">
          <el-input-number v-model="rechargeForm.giftPoints" :min="0" :step="50" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="rechargeForm.remark" type="textarea" :rows="2" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="rechargeVisible = false">取消</el-button>
        <el-button type="primary" :loading="rechargeLoading" @click="handleRecharge">确认充值</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="consumeVisible" title="会员卡消费" width="420px" :close-on-click-modal="false">
      <el-form :model="consumeForm" label-width="100px">
        <el-form-item label="卡号">
          <span>{{ consumeForm.cardNo }}</span>
        </el-form-item>
        <el-form-item v-if="consumeForm.cardType === 0" label="当前余额">
          <span>¥{{ consumeForm.balance }}</span>
        </el-form-item>
        <el-form-item v-else label="剩余次数">
          <span>{{ consumeForm.remainCount }} 次</span>
        </el-form-item>
        <el-form-item label="消费金额">
          <el-input-number v-model="consumeForm.amount" :min="0.01" :step="50" :precision="2" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="consumeForm.remark" type="textarea" :rows="2" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="consumeVisible = false">取消</el-button>
        <el-button type="primary" :loading="consumeLoading" @click="handleConsume">确认消费</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="refundVisible" title="会员卡退款" width="420px" :close-on-click-modal="false">
      <el-form :model="refundForm" label-width="100px">
        <el-form-item label="卡号">
          <span>{{ refundForm.cardNo }}</span>
        </el-form-item>
        <el-form-item v-if="refundForm.cardType === 0" label="当前余额">
          <span>¥{{ refundForm.balance }}</span>
        </el-form-item>
        <el-form-item v-else label="剩余次数">
          <span>{{ refundForm.remainCount }} 次</span>
        </el-form-item>
        <el-form-item label="退款金额">
          <el-input-number v-model="refundForm.amount" :min="0.01" :step="50" :precision="2" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="refundForm.remark" type="textarea" :rows="2" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="refundVisible = false">取消</el-button>
        <el-button type="primary" :loading="refundLoading" @click="handleRefund">确认退款</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import {
  getCardList, createCard, updateCard, deleteCard,
  rechargeCard, consumeCard, refundCard
} from '../../../api/cards'
import { getMemberList } from '../../../api/members'
import { formatTime } from '../../../utils/format'
import { ElMessage, ElMessageBox } from 'element-plus'

const loading = ref(false)
const list = ref([])
const total = ref(0)
const query = reactive({ page: 1, pageSize: 10, memberId: null, cardNo: '', cardType: null, status: null })
const members = ref([])

const dialogVisible = ref(false)
const isEdit = ref(false)
const submitLoading = ref(false)
const formRef = ref(null)
const editId = ref(null)
const form = reactive({
  memberId: null, cardNo: '', cardType: 0,
  balance: 0, remainCount: 0, discount: 1.00,
  expireTime: null, giftPoints: 0, remark: ''
})
const formRules = {
  memberId: [{ required: true, message: '请选择会员', trigger: 'change' }],
  cardNo: [{ required: true, message: '请输入卡号', trigger: 'blur' }],
  cardType: [{ required: true, message: '请选择卡类型', trigger: 'change' }]
}

const rechargeVisible = ref(false)
const rechargeLoading = ref(false)
const rechargeForm = reactive({ id: null, cardNo: '', balance: 0, amount: 0, giftPoints: 0, remark: '' })

const consumeVisible = ref(false)
const consumeLoading = ref(false)
const consumeForm = reactive({ id: null, cardNo: '', cardType: 0, balance: 0, remainCount: 0, amount: 0, remark: '' })

const refundVisible = ref(false)
const refundLoading = ref(false)
const refundForm = reactive({ id: null, cardNo: '', cardType: 0, balance: 0, remainCount: 0, amount: 0, remark: '' })

function memberName(id) {
  const m = members.value.find(x => x.id === id)
  return m ? `${m.name} (${m.phone})` : id
}

function cardStatusName(s) { return ['禁用', '正常', '已冻结', '已作废'][s] ?? '未知' }
function cardStatusType(s) { return ['info', 'success', 'warning', 'danger'][s] ?? 'info' }

function search() { query.page = 1; fetchData() }
function resetSearch() {
  query.memberId = null; query.cardNo = ''; query.cardType = null; query.status = null
  query.page = 1; fetchData()
}

async function fetchData() {
  loading.value = true
  try {
    const res = await getCardList(query)
    list.value = res.data || []
    total.value = res.total || 0
  } catch { list.value = []; total.value = 0 } finally { loading.value = false }
}

async function fetchMembers() {
  try {
    const res = await getMemberList({ page: 1, pageSize: 500 })
    members.value = res.data || []
  } catch { members.value = [] }
}

function openCreate() {
  isEdit.value = false
  editId.value = null
  Object.assign(form, {
    memberId: null, cardNo: '', cardType: 0,
    balance: 0, remainCount: 0, discount: 1.00,
    expireTime: null, giftPoints: 0, remark: ''
  })
  dialogVisible.value = true
}

function openEdit(row) {
  isEdit.value = true
  editId.value = row.id
  Object.assign(form, {
    memberId: row.memberId, cardNo: row.cardNo, cardType: row.cardType,
    balance: row.balance, remainCount: row.remainCount,
    discount: row.discount, expireTime: row.expireTime,
    giftPoints: 0, remark: row.remark || ''
  })
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return
  submitLoading.value = true
  try {
    if (isEdit.value) {
      await updateCard(editId.value, {
        discount: form.discount,
        expireTime: form.expireTime,
        remark: form.remark
      })
      ElMessage.success('编辑成功')
    } else {
      await createCard(form)
      ElMessage.success('发卡成功')
    }
    dialogVisible.value = false
    fetchData()
  } catch {} finally { submitLoading.value = false }
}

async function handleDelete(row) {
  try {
    await ElMessageBox.confirm(`确认删除卡号「${row.cardNo}」？`, '警告', {
      confirmButtonText: '确认', cancelButtonText: '取消', type: 'warning'
    })
    await deleteCard(row.id)
    ElMessage.success('删除成功')
    fetchData()
  } catch {}
}

function openRecharge(row) {
  Object.assign(rechargeForm, { id: row.id, cardNo: row.cardNo, balance: row.balance, amount: 0, giftPoints: 0, remark: '' })
  rechargeVisible.value = true
}

async function handleRecharge() {
  if (rechargeForm.amount <= 0) { ElMessage.warning('充值金额必须大于 0'); return }
  rechargeLoading.value = true
  try {
    await rechargeCard(rechargeForm.id, {
      amount: rechargeForm.amount,
      giftPoints: rechargeForm.giftPoints,
      remark: rechargeForm.remark
    })
    ElMessage.success('充值成功')
    rechargeVisible.value = false
    fetchData()
  } catch {} finally { rechargeLoading.value = false }
}

function openConsume(row) {
  Object.assign(consumeForm, {
    id: row.id, cardNo: row.cardNo, cardType: row.cardType,
    balance: row.balance, remainCount: row.remainCount,
    amount: 0, remark: ''
  })
  consumeVisible.value = true
}

async function handleConsume() {
  if (consumeForm.amount <= 0) { ElMessage.warning('消费金额必须大于 0'); return }
  consumeLoading.value = true
  try {
    await consumeCard(consumeForm.id, {
      amount: consumeForm.amount,
      remark: consumeForm.remark
    })
    ElMessage.success('消费成功')
    consumeVisible.value = false
    fetchData()
  } catch {} finally { consumeLoading.value = false }
}

function openRefund(row) {
  Object.assign(refundForm, {
    id: row.id, cardNo: row.cardNo, cardType: row.cardType,
    balance: row.balance, remainCount: row.remainCount,
    amount: 0, remark: ''
  })
  refundVisible.value = true
}

async function handleRefund() {
  if (refundForm.amount <= 0) { ElMessage.warning('退款金额必须大于 0'); return }
  refundLoading.value = true
  try {
    await refundCard(refundForm.id, {
      amount: refundForm.amount,
      remark: refundForm.remark
    })
    ElMessage.success('退款成功')
    refundVisible.value = false
    fetchData()
  } catch {} finally { refundLoading.value = false }
}

onMounted(() => {
  fetchMembers()
  fetchData()
})
</script>
