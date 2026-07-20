export const pricingPlans = [
  {
    id: 'free',
    title: '免费版',
    subtitle: '基础经营工具',
    price: 0,
    priceNote: '永久免费',
    badge: '',
    recommended: false,
    features: [
      '基础预约服务',
      '客户管理（上限 50 人）',
      '员工管理（查看）',
      '门店管理（查看）',
      '排班功能'
    ],
    cta: { text: '免费注册', route: '/register' }
  },
  {
    id: 'basic',
    title: '基础版',
    subtitle: '适合小型店铺',
    price: 99,
    priceNote: '仅 ¥99/年',
    badge: '',
    recommended: false,
    features: [
      '免费版全部功能',
      '服务分类/项目完整管理（增删改）',
      '员工管理（增删改）',
      '排班管理（增删改）',
      '最多 3 个门店',
      '最多 20 名员工'
    ],
    cta: { text: '立即购买', route: '/register?plan=basic' }
  },
  {
    id: 'standard',
    title: '标准版',
    subtitle: '适合中型连锁',
    price: 199,
    priceNote: '仅 ¥199/年',
    badge: '最受欢迎',
    recommended: true,
    features: [
      '基础版全部功能',
      '预约完整管理（增删改）',
      '客户完整管理（增删改）',
      '门店管理（增删改）',
      '数据报表',
      '最多 10 个门店',
      '最多 50 名员工'
    ],
    cta: { text: '立即购买', route: '/register?plan=standard' }
  },
  {
    id: 'business',
    title: '商务版',
    subtitle: '适合大型连锁',
    price: 399,
    priceNote: '仅 ¥399/年',
    badge: '',
    recommended: false,
    features: [
      '标准版全部功能',
      '会员管理',
      '会员卡（含储值）',
      '多门店管理',
      '最多 50 个门店',
      '最多 200 名员工'
    ],
    cta: { text: '立即购买', route: '/register?plan=business' }
  },
  {
    id: 'enterprise',
    title: '企业版',
    subtitle: '适合集团客户',
    price: 599,
    priceNote: '仅 ¥599/年',
    badge: '',
    recommended: false,
    features: [
      '商务版全部功能',
      '营销活动管理',
      '门店不限',
      '专属客服',
      '定制开发',
      '私有部署可选'
    ],
    cta: { text: '联系销售', route: '/register?plan=enterprise' }
  }
]

export const featureRows = [
  {
    category: '预约管理',
    items: [
      { name: '在线预约', free: '✅ 基础预约', basic: '✅ 基础预约', standard: '✅ 完整管理', business: '✅ 完整管理', enterprise: '✅ 完整管理' },
      { name: '预约日历', free: '✅', basic: '✅', standard: '✅', business: '✅', enterprise: '✅' },
      { name: '预约提醒', free: '✅', basic: '✅', standard: '✅', business: '✅', enterprise: '✅' },
      { name: '多人排班', free: '✅ 基础', basic: '✅ 完整', standard: '✅ 完整', business: '✅ 完整', enterprise: '✅ 完整' },
      { name: '自动确认/取消', free: '✅', basic: '✅', standard: '✅', business: '✅', enterprise: '✅' }
    ]
  },
  {
    category: '客户管理',
    items: [
      { name: '客户档案', free: '✅ 查看', basic: '✅ 查看', standard: '✅ 增改', business: '✅ 完整管理', enterprise: '✅ 完整管理' },
      { name: '标签分组', free: '❌', basic: '❌', standard: '✅', business: '✅', enterprise: '✅' },
      { name: '消费记录', free: '✅', basic: '✅', standard: '✅', business: '✅', enterprise: '✅' },
      { name: '导入导出', free: '❌', basic: '❌', standard: '❌', business: '✅', enterprise: '✅' }
    ]
  },
  {
    category: '服务管理',
    items: [
      { name: '服务分类', free: '✅ 增改', basic: '✅ 完整管理', standard: '✅ 完整管理', business: '✅ 完整管理', enterprise: '✅ 完整管理' },
      { name: '服务项目', free: '✅ 增改', basic: '✅ 完整管理', standard: '✅ 完整管理', business: '✅ 完整管理', enterprise: '✅ 完整管理' },
      { name: '员工管理', free: '✅ 查看', basic: '✅ 增改', standard: '✅ 完整管理', business: '✅ 完整管理', enterprise: '✅ 完整管理' },
      { name: '排班管理', free: '❌', basic: '✅ 完整管理', standard: '✅ 完整管理', business: '✅ 完整管理', enterprise: '✅ 完整管理' }
    ]
  },
  {
    category: '门店管理',
    items: [
      { name: '门店信息', free: '✅ 查看', basic: '✅ 查看', standard: '✅ 增改', business: '✅ 完整管理', enterprise: '✅ 完整管理' },
      { name: '多门店支持', free: '❌', basic: '❌', standard: '❌', business: '✅ 最多 50 个', enterprise: '✅ 不限' }
    ]
  },
  {
    category: '会员体系',
    items: [
      { name: '会员卡', free: '❌', basic: '❌', standard: '❌', business: '✅', enterprise: '✅' },
      { name: '储值管理', free: '❌', basic: '❌', standard: '❌', business: '✅', enterprise: '✅' },
      { name: '积分系统', free: '❌', basic: '❌', standard: '❌', business: '✅', enterprise: '✅' },
      { name: '会员等级', free: '❌', basic: '❌', standard: '❌', business: '✅', enterprise: '✅' }
    ]
  },
  {
    category: '营销工具',
    items: [
      { name: '优惠券', free: '❌', basic: '❌', standard: '❌', business: '❌', enterprise: '✅' },
      { name: '拼团活动', free: '❌', basic: '❌', standard: '❌', business: '❌', enterprise: '✅' },
      { name: '转介绍裂变', free: '❌', basic: '❌', standard: '❌', business: '❌', enterprise: '✅' }
    ]
  },
  {
    category: '数据报表',
    items: [
      { name: '经营看板', free: '❌', basic: '❌', standard: '✅', business: '✅', enterprise: '✅' },
      { name: '营收分析', free: '❌', basic: '❌', standard: '✅', business: '✅', enterprise: '✅' }
    ]
  }
]

export const faqItems = [
  {
    q: '免费版可以一直免费使用吗？',
    a: '是的！MinBok 免费版永久免费，不收取任何费用。您可以免费使用基础功能，零门槛开始经营。'
  },
  {
    q: '各套餐有哪些付款方式？',
    a: '支持微信支付、支付宝、银行转账。所有套餐均为年付价格，一次性支付全年费用。'
  },
  {
    q: '购买套餐后不满意可以退款吗？',
    a: '我们提供 14 天无理由退款保证。购买后 14 天内，如果觉得不适合，可全额退款。'
  },
  {
    q: '免费版的数据升级到更高套餐后还在吗？',
    a: '所有数据完整保留，升级后功能自动解锁，无需任何迁移操作。'
  },
  {
    q: '不同套餐之间可以互相升级吗？',
    a: '可以。您可以在后台设置中随时升级到更高套餐，按差价补足即可，即时生效。'
  },
  {
    q: '企业版支持私有部署吗？',
    a: '企业版支持私有部署方案，详情请联系销售团队获取定制化报价。'
  },
  {
    q: '套餐有使用人数限制吗？',
    a: '各套餐的员工数量上限不同：免费版 5 人、基础版 20 人、标准版 50 人、商务版 200 人、企业版不限。每个账号独立登录。'
  },
  {
    q: '如何从当前套餐升级？',
    a: '登录后台 → 设置 → 套餐管理 → 选择目标套餐 → 完成支付即可。升级即时生效。'
  }
]