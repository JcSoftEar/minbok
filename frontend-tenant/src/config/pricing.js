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
      { name: '预约管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 基础' },
      { name: '门店管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 1家' },
      { name: '服务管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 基础' },
      { name: '员工管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 5人' },
      { name: '排班管理', value: '<span style="color:#EF4444">✗</span>' },
      { name: '客户管理', value: '<span style="color:#EF4444">✗</span>' },
      { name: '会员体系', value: '<span style="color:#EF4444">✗</span>' },
      { name: '数据报表', value: '<span style="color:#EF4444">✗</span>' },
      { name: '营销工具', value: '<span style="color:#EF4444">✗</span>' },
      { name: '管理员账号', value: '1 个' },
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
      { name: '预约管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 基础' },
      { name: '门店管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 3家' },
      { name: '服务管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 完整' },
      { name: '员工管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 20人' },
      { name: '排班管理', value: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '客户管理', value: '<span style="color:#EF4444">✗</span>' },
      { name: '会员体系', value: '<span style="color:#EF4444">✗</span>' },
      { name: '数据报表', value: '<span style="color:#EF4444">✗</span>' },
      { name: '营销工具', value: '<span style="color:#EF4444">✗</span>' },
      { name: '管理员账号', value: '2 个' },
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
      { name: '预约管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 完整' },
      { name: '门店管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 10家' },
      { name: '服务管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 完整' },
      { name: '员工管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 50人' },
      { name: '排班管理', value: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '客户管理', value: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '会员体系', value: '<span style="color:#EF4444">✗</span>' },
      { name: '数据报表', value: '<span style="color:#10B981;font-weight:bold">✓</span> 基础' },
      { name: '营销工具', value: '<span style="color:#EF4444">✗</span>' },
      { name: '管理员账号', value: '5 个' },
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
      { name: '预约管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 完整' },
      { name: '门店管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 50家' },
      { name: '服务管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 完整' },
      { name: '员工管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 200人' },
      { name: '排班管理', value: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '客户管理', value: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '会员体系', value: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '数据报表', value: '<span style="color:#10B981;font-weight:bold">✓</span> 高级' },
      { name: '营销工具', value: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '管理员账号', value: '10 个' },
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
      { name: '预约管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 完整' },
      { name: '门店管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 不限' },
      { name: '服务管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 完整' },
      { name: '员工管理', value: '<span style="color:#10B981;font-weight:bold">✓</span> 不限' },
      { name: '排班管理', value: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '客户管理', value: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '会员体系', value: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '数据报表', value: '<span style="color:#10B981;font-weight:bold">✓</span> 高级' },
      { name: '营销工具', value: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '管理员账号', value: '不限' },
    ],
    cta: { text: '免费试用 7 天', route: '/register?plan=enterprise' },
    trial: true
  }
]

export const featureRows = [
  {
    category: '预约管理',
    items: [
      { name: '客户自助预约', free: '<span style="color:#10B981;font-weight:bold">✓</span>', basic: '<span style="color:#10B981;font-weight:bold">✓</span>', standard: '<span style="color:#10B981;font-weight:bold">✓</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '预约确认/取消/完成', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#10B981;font-weight:bold">✓</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '排班管理', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#10B981;font-weight:bold">✓</span>', standard: '<span style="color:#10B981;font-weight:bold">✓</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '预约提醒通知', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#10B981;font-weight:bold">✓</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' }
    ]
  },
  {
    category: '服务管理',
    items: [
      { name: '服务分类', free: '<span style="color:#10B981;font-weight:bold">✓</span> 3个', basic: '<span style="color:#10B981;font-weight:bold">✓</span> 不限', standard: '<span style="color:#10B981;font-weight:bold">✓</span> 不限', business: '<span style="color:#10B981;font-weight:bold">✓</span> 不限', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span> 不限' },
      { name: '服务项目', free: '<span style="color:#10B981;font-weight:bold">✓</span> 5个', basic: '<span style="color:#10B981;font-weight:bold">✓</span> 不限', standard: '<span style="color:#10B981;font-weight:bold">✓</span> 不限', business: '<span style="color:#10B981;font-weight:bold">✓</span> 不限', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span> 不限' },
      { name: '服务图片', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#10B981;font-weight:bold">✓</span>', standard: '<span style="color:#10B981;font-weight:bold">✓</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' }
    ]
  },
  {
    category: '员工管理',
    items: [
      { name: '员工信息', free: '<span style="color:#10B981;font-weight:bold">✓</span> 5人', basic: '<span style="color:#10B981;font-weight:bold">✓</span> 20人', standard: '<span style="color:#10B981;font-weight:bold">✓</span> 50人', business: '<span style="color:#10B981;font-weight:bold">✓</span> 200人', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span> 不限' },
      { name: '员工排班', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#10B981;font-weight:bold">✓</span>', standard: '<span style="color:#10B981;font-weight:bold">✓</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '员工业绩', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#10B981;font-weight:bold">✓</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' }
    ]
  },
  {
    category: '客户管理',
    items: [
      { name: '客户档案', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#10B981;font-weight:bold">✓</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '客户预约记录', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#10B981;font-weight:bold">✓</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '客户标签', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#10B981;font-weight:bold">✓</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' }
    ]
  },
  {
    category: '门店管理',
    items: [
      { name: '门店信息', free: '<span style="color:#10B981;font-weight:bold">✓</span> 1家', basic: '<span style="color:#10B981;font-weight:bold">✓</span> 3家', standard: '<span style="color:#10B981;font-weight:bold">✓</span> 10家', business: '<span style="color:#10B981;font-weight:bold">✓</span> 50家', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span> 不限' },
      { name: '多门店管理', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#EF4444">✗</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '门店数据汇总', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#EF4444">✗</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' }
    ]
  },
  {
    category: '会员体系',
    items: [
      { name: '会员管理', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#EF4444">✗</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '会员卡（储值/次卡）', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#EF4444">✗</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '会员等级与积分', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#EF4444">✗</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' }
    ]
  },
  {
    category: '营销工具',
    items: [
      { name: '优惠券', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#EF4444">✗</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '营销活动', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#EF4444">✗</span>', business: '<span style="color:#EF4444">✗</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '积分商城', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#EF4444">✗</span>', business: '<span style="color:#EF4444">✗</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' }
    ]
  },
  {
    category: '数据报表',
    items: [
      { name: '基础报表', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#10B981;font-weight:bold">✓</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '高级报表', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#EF4444">✗</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '数据导出', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#EF4444">✗</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' }
    ]
  },
  {
    category: '技术支持',
    items: [
      { name: '在线客服', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#10B981;font-weight:bold">✓</span>', standard: '<span style="color:#10B981;font-weight:bold">✓</span>', business: '<span style="color:#10B981;font-weight:bold">✓</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '专属客服', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#EF4444">✗</span>', business: '<span style="color:#EF4444">✗</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' },
      { name: '定制开发', free: '<span style="color:#EF4444">✗</span>', basic: '<span style="color:#EF4444">✗</span>', standard: '<span style="color:#EF4444">✗</span>', business: '<span style="color:#EF4444">✗</span>', enterprise: '<span style="color:#10B981;font-weight:bold">✓</span>' }
    ]
  }
]

export const faqItems = [
  {
    q: '免费版可以一直免费使用吗？',
    a: '是的！敏约免费版永久免费，不收取任何费用。您可以免费使用基础功能，零门槛开始经营。'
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
