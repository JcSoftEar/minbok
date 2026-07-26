任务：优化 7200 租户端首页套餐展示和注册流程

项目路径: /f/projects/企业后台/minbok/frontend-tenant

## 需要修改的文件

### 1. src/config/pricing.js — 套餐数据优化

**问题1：功能模块显示太薄弱**
需要把每个套餐的功能写得更详细，让用户一眼看明白值不值。

**问题2：显示了 code（如 feature:booking）**
需要改成用户友好的名称。

**修改内容：**

更新 pricingPlans 的 features 数组，每个套餐的功能要详细列出：

```javascript
export const pricingPlans = [
  {
    id: 'free',
    title: '免费版',
    subtitle: '零门槛开始经营',
    price: 0,
    priceNote: '永久免费',
    badge: '',
    recommended: false,
    features: [
      '📱 在线预约（客户自助预约）',
      '🏪 门店信息展示',
      '📋 服务分类管理',
      '💇 服务项目管理（含价格/时长）',
      '👤 员工信息展示',
      '📊 基础预约看板',
      '👨‍💼 1 个管理员账号',
      '🏪 1 家门店',
      '👥 最多 5 名员工'
    ],
    cta: { text: '免费注册', route: '/register' },
    trial: false
  },
  {
    id: 'basic',
    title: '基础版',
    subtitle: '适合个体店铺',
    price: 99,
    priceNote: '仅 ¥8.3/月',
    badge: '',
    recommended: false,
    features: [
      '✅ 免费版全部功能',
      '➕ 服务分类完整管理（增删改）',
      '➕ 服务项目完整管理（增删改）',
      '➕ 员工管理（增删改 + 排班）',
      '➕ 门店信息编辑',
      '👨‍💼 2 个管理员账号',
      '🏪 3 家门店',
      '👥 最多 20 名员工'
    ],
    cta: { text: '免费试用 7 天', route: '/register?plan=basic' },
    trial: true
  },
  {
    id: 'standard',
    title: '标准版',
    subtitle: '适合成长型店铺',
    price: 199,
    priceNote: '仅 ¥16.6/月',
    badge: '最受欢迎',
    recommended: true,
    features: [
      '✅ 基础版全部功能',
      '➕ 预约完整管理（确认/取消/完成）',
      '➕ 客户档案管理（增删改）',
      '➕ 门店完整管理（增删改）',
      '➕ 员工完整管理（含权限分配）',
      '➕ 排班管理（完整）',
      '➕ 基础数据报表',
      '👨‍💼 5 个管理员账号',
      '🏪 10 家门店',
      '👥 最多 50 名员工'
    ],
    cta: { text: '免费试用 7 天', route: '/register?plan=standard' },
    trial: true
  },
  {
    id: 'business',
    title: '商务版',
    subtitle: '适合连锁品牌',
    price: 399,
    priceNote: '仅 ¥33.3/月',
    badge: '',
    recommended: false,
    features: [
      '✅ 标准版全部功能',
      '➕ 会员管理系统',
      '➕ 会员卡（储值卡/次卡）',
      '➕ 会员等级与积分',
      '➕ 多门店统一管理',
      '➕ 高级数据报表',
      '➕ 营销活动管理',
      '➕ 优惠券管理',
      '👨‍💼 10 个管理员账号',
      '🏪 50 家门店',
      '👥 最多 200 名员工'
    ],
    cta: { text: '免费试用 7 天', route: '/register?plan=business' },
    trial: true
  },
  {
    id: 'enterprise',
    title: '旗舰版',
    subtitle: '适合集团客户',
    price: 599,
    priceNote: '仅 ¥49.9/月',
    badge: '',
    recommended: false,
    features: [
      '✅ 商务版全部功能',
      '➕ 门店不限',
      '➕ 员工不限',
      '➕ 管理员不限',
      '➕ 专属客服支持',
      '➕ 定制开发服务',
      '➕ 私有部署可选',
      '➕ API 接口开放',
      '➕ 优先技术支持'
    ],
    cta: { text: '免费试用 7 天', route: '/register?plan=enterprise' },
    trial: true
  }
]
```

### 2. src/views/register/index.vue — 注册页面增加套餐选择

**问题：注册时没有套餐选择，从首页带入的 plan 无法修改**

**修改内容：**

在注册表单中添加套餐选择区域，放在密码输入框之后、同意协议之前：

```vue
<!-- 套餐选择 -->
<div class="plan-select" v-if="!selectedPlan">
  <label class="plan-label">选择套餐</label>
  <div class="plan-options">
    <div 
      v-for="plan in availablePlans" 
      :key="plan.id"
      class="plan-option"
      :class="{ active: form.plan === plan.id }"
      @click="form.plan = plan.id"
    >
      <div class="plan-name">{{ plan.name }}</div>
      <div class="plan-price">{{ plan.price }}</div>
      <div v-if="plan.trial" class="plan-trial">7天免费试用</div>
    </div>
  </div>
</div>

<!-- 已选套餐显示 -->
<div class="selected-plan" v-else>
  <div class="selected-plan-info">
    <span class="selected-plan-name">{{ selectedPlanName }}</span>
    <span class="selected-plan-price">{{ selectedPlanPrice }}</span>
    <el-button type="primary" link @click="clearPlan">更换套餐</el-button>
  </div>
</div>
```

在 script 中添加：

```javascript
import { pricingPlans } from '../../config/pricing'

const selectedPlan = ref('')
const selectedPlanName = ref('')
const selectedPlanPrice = ref('')

const availablePlans = pricingPlans.map(p => ({
  id: p.id,
  name: p.title,
  price: p.price === 0 ? '免费' : `¥${p.price}/年`,
  trial: p.trial
}))

onMounted(() => {
  if (route.query.plan) {
    form.plan = route.query.plan
    const plan = pricingPlans.find(p => p.id === route.query.plan)
    if (plan) {
      selectedPlan.value = plan.id
      selectedPlanName.value = plan.title
      selectedPlanPrice.value = plan.price === 0 ? '永久免费' : `¥${plan.price}/年`
    }
  }
})

function clearPlan() {
  selectedPlan.value = ''
  form.plan = ''
}
```

### 3. src/views/pricing/index.vue — 套餐卡片按钮文案

**修改：**
- 免费版：按钮显示"免费注册"
- 其他版本：按钮显示"免费试用 7 天"
- 按钮点击跳转到注册页面，带上 plan 参数

### 4. featureRows 数据优化

更新 featureRows，让功能对比表更详细：

```javascript
export const featureRows = [
  {
    category: '预约管理',
    items: [
      { name: '客户自助预约', free: '✅', basic: '✅', standard: '✅', business: '✅', enterprise: '✅' },
      { name: '预约确认/取消/完成', free: '❌', basic: '❌', standard: '✅', business: '✅', enterprise: '✅' },
      { name: '排班管理', free: '❌', basic: '✅', standard: '✅', business: '✅', enterprise: '✅' },
      { name: '预约提醒通知', free: '❌', basic: '❌', standard: '✅', business: '✅', enterprise: '✅' }
    ]
  },
  {
    category: '服务管理',
    items: [
      { name: '服务分类', free: '✅ 3个', basic: '✅ 不限', standard: '✅ 不限', business: '✅ 不限', enterprise: '✅ 不限' },
      { name: '服务项目', free: '✅ 5个', basic: '✅ 不限', standard: '✅ 不限', business: '✅ 不限', enterprise: '✅ 不限' },
      { name: '服务图片', free: '❌', basic: '✅', standard: '✅', business: '✅', enterprise: '✅' }
    ]
  },
  {
    category: '员工管理',
    items: [
      { name: '员工信息', free: '✅ 5人', basic: '✅ 20人', standard: '✅ 50人', business: '✅ 200人', enterprise: '✅ 不限' },
      { name: '员工排班', free: '❌', basic: '✅', standard: '✅', business: '✅', enterprise: '✅' },
      { name: '员工业绩', free: '❌', basic: '❌', standard: '✅', business: '✅', enterprise: '✅' }
    ]
  },
  {
    category: '客户管理',
    items: [
      { name: '客户档案', free: '❌', basic: '❌', standard: '✅', business: '✅', enterprise: '✅' },
      { name: '客户预约记录', free: '❌', basic: '❌', standard: '✅', business: '✅', enterprise: '✅' },
      { name: '客户标签', free: '❌', basic: '❌', standard: '✅', business: '✅', enterprise: '✅' }
    ]
  },
  {
    category: '门店管理',
    items: [
      { name: '门店信息', free: '✅ 1家', basic: '✅ 3家', standard: '✅ 10家', business: '✅ 50家', enterprise: '✅ 不限' },
      { name: '多门店管理', free: '❌', basic: '❌', standard: '❌', business: '✅', enterprise: '✅' },
      { name: '门店数据汇总', free: '❌', basic: '❌', standard: '❌', business: '✅', enterprise: '✅' }
    ]
  },
  {
    category: '会员体系',
    items: [
      { name: '会员管理', free: '❌', basic: '❌', standard: '❌', business: '✅', enterprise: '✅' },
      { name: '会员卡（储值/次卡）', free: '❌', basic: '❌', standard: '❌', business: '✅', enterprise: '✅' },
      { name: '会员等级与积分', free: '❌', basic: '❌', standard: '❌', business: '✅', enterprise: '✅' }
    ]
  },
  {
    category: '营销工具',
    items: [
      { name: '优惠券', free: '❌', basic: '❌', standard: '❌', business: '✅', enterprise: '✅' },
      { name: '营销活动', free: '❌', basic: '❌', standard: '❌', business: '❌', enterprise: '✅' },
      { name: '积分商城', free: '❌', basic: '❌', standard: '❌', business: '❌', enterprise: '✅' }
    ]
  },
  {
    category: '数据报表',
    items: [
      { name: '基础报表', free: '❌', basic: '❌', standard: '✅', business: '✅', enterprise: '✅' },
      { name: '高级报表', free: '❌', basic: '❌', standard: '❌', business: '✅', enterprise: '✅' },
      { name: '数据导出', free: '❌', basic: '❌', standard: '❌', business: '✅', enterprise: '✅' }
    ]
  },
  {
    category: '技术支持',
    items: [
      { name: '在线客服', free: '❌', basic: '✅', standard: '✅', business: '✅', enterprise: '✅' },
      { name: '专属客服', free: '❌', basic: '❌', standard: '❌', business: '❌', enterprise: '✅' },
      { name: '定制开发', free: '❌', basic: '❌', standard: '❌', business: '❌', enterprise: '✅' }
    ]
  }
]
```

## 注意事项

- 保持现有页面样式和布局
- 套餐选择区域要美观，与现有表单风格一致
- 已选套餐要清晰显示，方便用户确认
- 免费试用按钮文案要突出"7天免费"
- 不要删除现有功能，只修改显示内容
- 修改后前端可以正常运行：npm run dev

完成后告诉我修改了哪些文件，以及前端是否可以正常运行。
