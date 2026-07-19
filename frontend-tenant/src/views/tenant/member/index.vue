<template>
  <div>
    <div class="search-form">
      <el-form :model="query" :inline="true">
        <el-form-item label="姓名">
          <el-input v-model="query.name" placeholder="会员姓名" clearable />
        </el-form-item>
        <el-form-item label="手机号">
          <el-input v-model="query.phone" placeholder="手机号" clearable />
        </el-form-item>
        <el-form-item label="等级">
          <el-select v-model="query.level" placeholder="全部" clearable style="width: 120px">
            <el-option v-for="lv in levels" :key="lv.sort" :label="lv.name" :value="lv.sort" />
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
        <el-button type="primary" @click="openCreate">新增会员</el-button>
        <el-button @click="openConvert">从客户转会员</el-button>
      </div>

      <el-table :data="list" v-loading="loading" stripe style="width: 100%">
        <el-table-column prop="name" label="姓名" width="120" />
        <el-table-column prop="phone" label="手机号" width="140" />
        <el-table-column label="等级" width="100">
          <template #default="{ row }">{{ levelName(row.level) }}</template>
        </el-table-column>
        <el-table-column prop="points" label="积分" width="100" />
        <el-table-column label="累计充值" width="120">
          <template #default="{ row }">¥{{ row.totalRecharge }}</template>
        </el-table-column>
        <el-table-column label="累计消费" width="120">
          <template #default="{ row }">¥{{ row.totalConsume }}</template>
        </el-table-column>
        <el-table-column label="状态" width="90">
          <template #default="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : 'info'">{{ row.status === 1 ? '正常' : '禁用' }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="创建时间" width="170">
          <template #default="{ row }">{{ formatTime(row.createTime) }}</template>
        </el-table-column>
        <el-table-column label="操作" width="280" fixed="right">
          <template #default="{ row }">
            <el-button type="primary" link size="small" @click="openDetail(row)">详情</el-button>
            <el-button type="primary" link size="small" @click="openAdjustPoints(row)">调整积分</el-button>
            <el-button type="primary" link size="small" @click="openAdjustLevel(row)">调整等级</el-button>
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

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑会员' : '新增会员'" width="500px" :close-on-click-modal="false">
      <el-form ref="formRef" :model="form" :rules="formRules" label-width="90px">
        <el-form-item label="姓名" prop="name">
          <el-input v-model="form.name" placeholder="会员姓名" />
        </el-form-item>
        <el-form-item label="手机号" prop="phone">
          <el-input v-model="form.phone" placeholder="手机号" />
        </el-form-item>
        <el-form-item label="性别">
          <el-radio-group v-model="form.gender">
            <el-radio :value="1">男</el-radio>
            <el-radio :value="2">女</el-radio>
            <el-radio :value="0">未知</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="初始等级">
          <el-select v-model="form.level" style="width: 100%">
            <el-option v-for="lv in levels" :key="lv.sort" :label="lv.name" :value="lv.sort" />
          </el-select>
        </el-form-item>
        <el-form-item label="初始积分">
          <el-input-number v-model="form.points" :min="0" :step="100" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="form.remark" type="textarea" :rows="2" placeholder="备注" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmit">确认</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="convertVisible" title="从客户转会员" width="500px" :close-on-click-modal="false">
      <el-form :model="convertForm" label-width="90px">
        <el-form-item label="选择客户">
          <el-select v-model="convertForm.customerId" filterable placeholder="搜索客户姓名/手机号" style="width: 100%" :loading="customerLoading" @change="onCustomerSelect">
            <el-option v-for="c in customers" :key="c.id" :label="`${c.name} (${c.phone})`" :value="c.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="姓名">
          <el-input v-model="convertForm.name" disabled />
        </el-form-item>
        <el-form-item label="手机号">
          <el-input v-model="convertForm.phone" disabled />
        </el-form-item>
        <el-form-item label="初始等级">
          <el-select v-model="convertForm.level" style="width: 100%">
            <el-option v-for="lv in levels" :key="lv.sort" :label="lv.name" :value="lv.sort" />
          </el-select>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="convertForm.remark" type="textarea" :rows="2" placeholder="备注" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="convertVisible = false">取消</el-button>
        <el-button type="primary" :loading="convertLoading" @click="handleConvert">确认转换</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="pointsVisible" title="调整积分" width="420px" :close-on-click-modal="false">
      <el-form :model="pointsForm" label-width="100px">
        <el-form-item label="当前积分">
          <span>{{ pointsForm.currentPoints }}</span>
        </el-form-item>
        <el-form-item label="变动值">
          <el-input-number v-model="pointsForm.delta" :step="100" />
          <div style="color: #999; font-size: 12px; margin-top: 4px">正数增加，负数扣减</div>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="pointsForm.remark" type="textarea" :rows="2" placeholder="调整原因" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="pointsVisible = false">取消</el-button>
        <el-button type="primary" :loading="pointsLoading" @click="handleSubmitPoints">确认</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="levelVisible" title="调整等级" width="420px" :close-on-click-modal="false">
      <el-form :model="levelForm" label-width="100px">
        <el-form-item label="当前等级">
          <span>{{ levelName(levelForm.currentLevel) }}</span>
        </el-form-item>
        <el-form-item label="目标等级">
          <el-select v-model="levelForm.level" style="width: 100%">
            <el-option v-for="lv in levels" :key="lv.sort" :label="`${lv.name} (≥${lv.minPoints})`" :value="lv.sort" />
          </el-select>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="levelForm.remark" type="textarea" :rows="2" placeholder="调整原因" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="levelVisible = false">取消</el-button>
        <el-button type="primary" :loading="levelLoading" @click="handleSubmitLevel">确认</el-button>
      </template>
    </el-dialog>

    <el-drawer v-model="detailVisible" :title="`会员详情 - ${detail?.name || ''}`" size="640px">
      <el-tabs v-model="detailTab">
        <el-tab-pane label="基本信息" name="info">
          <el-descriptions :column="1" border v-if="detail">
            <el-descriptions-item label="姓名">{{ detail.name }}</el-descriptions-item>
            <el-descriptions-item label="手机号">{{ detail.phone }}</el-descriptions-item>
            <el-descriptions-item label="等级">{{ levelName(detail.level) }}</el-descriptions-item>
            <el-descriptions-item label="当前积分">{{ detail.points }}</el-descriptions-item>
            <el-descriptions-item label="累计积分">{{ detail.totalPoints }}</el-descriptions-item>
            <el-descriptions-item label="累计充值">¥{{ detail.totalRecharge }}</el-descriptions-item>
            <el-descriptions-item label="累计消费">¥{{ detail.totalConsume }}</el-descriptions-item>
            <el-descriptions-item label="最近消费">{{ formatTime(detail.lastConsumeTime) || '—' }}</el-descriptions-item>
            <el-descriptions-item label="备注">{{ detail.remark || '—' }}</el-descriptions-item>
            <el-descriptions-item label="创建时间">{{ formatTime(detail.createTime) }}</el-descriptions-item>
          </el-descriptions>
        </el-tab-pane>
        <el-tab-pane label="会员卡" name="cards">
          <el-table :data="detail?.cards || []" stripe size="small">
            <el-table-column prop="cardNo" label="卡号" width="140" />
            <el-table-column label="类型" width="80">
              <template #default="{ row }">{{ row.cardType === 0 ? '储值卡' : '次卡' }}</template>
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
            <el-table-column label="创建时间">
              <template #default="{ row }">{{ formatTime(row.createTime) }}</template>
            </el-table-column>
          </el-table>
          <div v-if="!detail?.cards?.length" style="color: #999; padding: 20px; text-align: center">暂无会员卡</div>
        </el-tab-pane>
        <el-tab-pane label="流水记录" name="transactions">
          <el-table :data="transactions" stripe size="small" v-loading="txnLoading">
            <el-table-column label="类型" width="100">
              <template #default="{ row }">
                <el-tag :type="txnTypeColor(row.type)" size="small">{{ txnTypeName(row.type) }}</el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="amount" label="金额" width="90" />
            <el-table-column prop="points" label="积分" width="90" />
            <el-table-column label="操作后余额" width="110">
              <template #default="{ row }">
                <span v-if="row.balanceAfter">¥{{ row.balanceAfter }}</span>
                <span v-else>—</span>
              </template>
            </el-table-column>
            <el-table-column prop="remark" label="备注" show-overflow-tooltip />
            <el-table-column label="时间">
              <template #default="{ row }">{{ formatTime(row.createTime) }}</template>
            </el-table-column>
          </el-table>
          <el-pagination
            v-model:current-page="txnQuery.page"
            v-model:page-size="txnQuery.pageSize"
            :total="txnTotal"
            :page-sizes="[10, 20, 50]"
            layout="total, prev, pager, next"
            @change="fetchTransactions"
            style="margin-top: 12px; justify-content: flex-end"
          />
        </el-tab-pane>
      </el-tabs>
    </el-drawer>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import {
  getMemberList, getMember, createMember, updateMember, deleteMember,
  convertFromCustomer, adjustMemberPoints, adjustMemberLevel, getMemberTransactions
} from '../../../api/members'
import { getAllMemberLevels } from '../../../api/member-levels'
import { getCustomerList } from '../../../api/customers'
import { formatTime } from '../../../utils/format'
import { ElMessage, ElMessageBox } from 'element-plus'

const loading = ref(false)
const list = ref([])
const total = ref(0)
const query = reactive({ page: 1, pageSize: 10, name: '', phone: '', level: null })
const levels = ref([])

const dialogVisible = ref(false)
const isEdit = ref(false)
const submitLoading = ref(false)
const formRef = ref(null)
const form = reactive({ name: '', phone: '', gender: 0, level: 1, points: 0, remark: '' })
const editId = ref(null)

const formRules = {
  name: [{ required: true, message: '请输入会员姓名', trigger: 'blur' }],
  phone: [{ required: true, message: '请输入手机号', trigger: 'blur' }]
}

const convertVisible = ref(false)
const convertLoading = ref(false)
const customerLoading = ref(false)
const customers = ref([])
const convertForm = reactive({ customerId: null, name: '', phone: '', level: 1, remark: '' })

const pointsVisible = ref(false)
const pointsLoading = ref(false)
const pointsForm = reactive({ memberId: null, currentPoints: 0, delta: 0, remark: '' })

const levelVisible = ref(false)
const levelLoading = ref(false)
const levelForm = reactive({ memberId: null, currentLevel: 1, level: 1, remark: '' })

const detailVisible = ref(false)
const detail = ref(null)
const detailTab = ref('info')
const txnLoading = ref(false)
const transactions = ref([])
const txnTotal = ref(0)
const txnQuery = reactive({ page: 1, pageSize: 10 })

function levelName(sort) {
  const lv = levels.value.find(l => l.sort === sort)
  return lv ? lv.name : `Lv${sort}`
}

function cardStatusName(s) {
  return ['禁用', '正常', '已冻结', '已作废'][s] ?? '未知'
}

function cardStatusType(s) {
  return ['info', 'success', 'warning', 'danger'][s] ?? 'info'
}

function txnTypeName(t) {
  return ['', '充值', '消费', '退款', '积分调整', '发卡赠送', '升级赠送'][t] ?? '未知'
}

function txnTypeColor(t) {
  return ['', 'success', 'warning', 'danger', 'info', 'success', 'success'][t] ?? 'info'
}

function search() { query.page = 1; fetchData() }
function resetSearch() { query.name = ''; query.phone = ''; query.level = null; query.page = 1; fetchData() }

async function fetchData() {
  loading.value = true
  try {
    const res = await getMemberList(query)
    list.value = res.data || []
    total.value = res.total || 0
  } catch {
    list.value = []; total.value = 0
  } finally { loading.value = false }
}

async function fetchLevels() {
  try {
    const res = await getAllMemberLevels()
    levels.value = res.data || []
  } catch { levels.value = [] }
}

function openCreate() {
  isEdit.value = false
  editId.value = null
  Object.assign(form, { name: '', phone: '', gender: 0, level: 1, points: 0, remark: '' })
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return
  submitLoading.value = true
  try {
    if (isEdit.value) {
      await updateMember(editId.value, form)
      ElMessage.success('编辑成功')
    } else {
      await createMember(form)
      ElMessage.success('新增成功')
    }
    dialogVisible.value = false
    fetchData()
  } catch {} finally { submitLoading.value = false }
}

async function handleDelete(row) {
  try {
    await ElMessageBox.confirm(`确认删除会员「${row.name}」？`, '警告', {
      confirmButtonText: '确认', cancelButtonText: '取消', type: 'warning'
    })
    await deleteMember(row.id)
    ElMessage.success('删除成功')
    fetchData()
  } catch {}
}

async function openConvert() {
  Object.assign(convertForm, { customerId: null, name: '', phone: '', level: 1, remark: '' })
  customerLoading.value = true
  try {
    const res = await getCustomerList({ page: 1, pageSize: 200 })
    customers.value = res.data || []
  } catch { customers.value = [] } finally { customerLoading.value = false }
  convertVisible.value = true
}

function onCustomerSelect(id) {
  const c = customers.value.find(x => x.id === id)
  if (c) {
    convertForm.name = c.name
    convertForm.phone = c.phone
  }
}

async function handleConvert() {
  if (!convertForm.customerId) {
    ElMessage.warning('请选择客户')
    return
  }
  convertLoading.value = true
  try {
    await convertFromCustomer({
      customerId: convertForm.customerId,
      level: convertForm.level,
      remark: convertForm.remark
    })
    ElMessage.success('转换成功')
    convertVisible.value = false
    fetchData()
  } catch {} finally { convertLoading.value = false }
}

function openAdjustPoints(row) {
  Object.assign(pointsForm, { memberId: row.id, currentPoints: row.points, delta: 0, remark: '' })
  pointsVisible.value = true
}

async function handleSubmitPoints() {
  if (pointsForm.delta === 0) {
    ElMessage.warning('积分变动不能为 0')
    return
  }
  pointsLoading.value = true
  try {
    await adjustMemberPoints(pointsForm.memberId, { delta: pointsForm.delta, remark: pointsForm.remark })
    ElMessage.success('调整成功')
    pointsVisible.value = false
    fetchData()
  } catch {} finally { pointsLoading.value = false }
}

function openAdjustLevel(row) {
  Object.assign(levelForm, { memberId: row.id, currentLevel: row.level, level: row.level, remark: '' })
  levelVisible.value = true
}

async function handleSubmitLevel() {
  levelLoading.value = true
  try {
    await adjustMemberLevel(levelForm.memberId, { level: levelForm.level, remark: levelForm.remark })
    ElMessage.success('调整成功')
    levelVisible.value = false
    fetchData()
  } catch {} finally { levelLoading.value = false }
}

async function openDetail(row) {
  detailTab.value = 'info'
  detail.value = null
  transactions.value = []
  txnTotal.value = 0
  txnQuery.page = 1
  detailVisible.value = true
  try {
    const res = await getMember(row.id)
    detail.value = res.data
  } catch {}
  fetchTransactions()
}

async function fetchTransactions() {
  if (!detail.value) return
  txnLoading.value = true
  try {
    const res = await getMemberTransactions(detail.value.id, txnQuery)
    transactions.value = res.data || []
    txnTotal.value = res.total || 0
  } catch { transactions.value = []; txnTotal.value = 0 } finally { txnLoading.value = false }
}

onMounted(() => {
  fetchLevels()
  fetchData()
})
</script>
