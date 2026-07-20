<template>
  <div class="home-page">
    <!-- Navbar -->
    <header class="navbar" :class="{ scrolled: scrolled }">
      <div class="container nav-inner">
        <span class="logo">MinBok</span>
        <div class="nav-links">
          <a href="#packages" class="nav-link">套餐</a>
          <a href="#features" class="nav-link">功能</a>
          <a href="#reviews" class="nav-link">评价</a>
          <a href="#faq" class="nav-link">常见问题</a>
        </div>
        <div class="nav-actions">
          <el-button class="btn-login" @click="$router.push('/login')">登录</el-button>
          <el-button type="primary" class="btn-register" @click="$router.push('/register')">免费注册</el-button>
        </div>
      </div>
    </header>

    <!-- Hero -->
    <section class="hero">
      <div class="hero-bg-shapes">
        <div class="shape shape-1"></div>
        <div class="shape shape-2"></div>
        <div class="shape shape-3"></div>
      </div>
      <div class="container hero-content">
        <div class="hero-badge">个体服务者的私域经营工具</div>
        <h1 class="hero-title">
          <span class="title-line">让每一位手艺人</span>
          <span class="title-gradient">都拥有自己的预约系统</span>
        </h1>
        <p class="hero-desc">
          从独立手艺人到连锁品牌，MinBok 提供一站式预约管理、客户经营与数据分析工具，助你轻松经营。
        </p>
        <div class="hero-social">
          <div class="social-stars">⭐⭐⭐⭐⭐</div>
          <span class="social-text">已有 <strong>1000+</strong> 手艺人选择</span>
        </div>
        <div class="hero-actions">
          <el-button type="primary" size="large" class="btn-cta" @click="$router.push('/register')">
            免费开始使用
            <span class="btn-arrow">→</span>
          </el-button>
          <el-button size="large" class="btn-ghost" @click="scrollTo('packages')">
            查看套餐
          </el-button>
        </div>
        <div class="hero-stats">
          <div class="hero-stat">
            <span class="hero-stat-num">50,000+</span>
            <span class="hero-stat-label">累计预约</span>
          </div>
          <div class="hero-stat-dot"></div>
          <div class="hero-stat">
            <span class="hero-stat-num">98%</span>
            <span class="hero-stat-label">满意度</span>
          </div>
          <div class="hero-stat-dot"></div>
          <div class="hero-stat">
            <span class="hero-stat-num">300+</span>
            <span class="hero-stat-label">覆盖城市</span>
          </div>
        </div>
      </div>
    </section>

    <!-- Pricing Cards -->
    <section id="packages" class="section packages-section">
      <div class="container">
        <div class="section-header">
          <h2 class="section-title">选择适合你的套餐</h2>
          <p class="section-desc">所有套餐均为年付，随时升级，永不丢失数据</p>
        </div>
        <div v-if="loading" class="loading-state">
          <span class="loading-text">加载中...</span>
        </div>
        <div v-else class="card-row">
          <div
            v-for="pkg in packages"
            :key="pkg.id"
            class="price-card"
            :class="{ 'price-card-rec': pkg.recommended }"
          >
            <div v-if="pkg.badge" class="card-badge">{{ pkg.badge }}</div>
            <div class="card-header">
              <h3 class="card-title">{{ pkg.name }}</h3>
              <p class="card-subtitle">{{ pkg.subtitle }}</p>
            </div>
            <div class="card-price">
              <span class="price-symbol">¥</span>
              <span class="price-num">{{ pkg.price > 0 ? pkg.price : 0 }}</span>
              <span class="price-period">/年</span>
            </div>
            <p class="card-price-note">{{ pkg.priceNote }}</p>
            <el-button
              :type="pkg.recommended ? 'primary' : 'default'"
              size="large"
              class="card-btn"
              :class="{ 'card-btn-ghost': !pkg.recommended }"
              @click="goRegister(pkg.level)"
            >
              {{ pkg.ctaText }}
            </el-button>
            <ul class="card-features">
              <li v-for="f in pkg.featureList" :key="f">{{ f }}</li>
            </ul>
            <div class="card-permission-info">
              <span class="perm-count">{{ pkg.permissionCount }}+ 项功能权限</span>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- Features -->
    <section id="features" class="section features-section">
      <div class="container">
        <div class="section-header">
          <h2 class="section-title">全方位的经营工具</h2>
          <p class="section-desc">从预约到数据分析，覆盖经营全链路</p>
        </div>
        <div class="feature-grid">
          <div v-for="(feat, i) in features" :key="i" class="feature-card">
            <div class="feature-icon" :style="{ background: feat.iconBg }">
              <span class="feature-emoji">{{ feat.icon }}</span>
            </div>
            <h3 class="feature-title">{{ feat.title }}</h3>
            <p class="feature-desc">{{ feat.desc }}</p>
            <ul class="feature-points">
              <li v-for="(pt, j) in feat.points" :key="j">{{ pt }}</li>
            </ul>
          </div>
        </div>
      </div>
    </section>

    <!-- Reviews -->
    <section id="reviews" class="section reviews-section">
      <div class="container">
        <div class="section-header">
          <h2 class="section-title">他们都在用 MinBok</h2>
          <p class="section-desc">听听真实用户怎么说</p>
        </div>
        <div class="review-grid">
          <div v-for="(r, i) in reviews" :key="i" class="review-card">
            <div class="review-stars">⭐⭐⭐⭐⭐</div>
            <p class="review-text">{{ r.text }}</p>
            <div class="review-author">
              <div class="review-avatar">{{ r.avatar }}</div>
              <div class="review-info">
                <div class="review-name">{{ r.name }}</div>
                <div class="review-role">{{ r.role }}</div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- FAQ -->
    <section id="faq" class="section faq-section">
      <div class="container">
        <div class="section-header">
          <h2 class="section-title">常见问题</h2>
          <p class="section-desc">你想知道的，都在这里</p>
        </div>
        <div class="faq-list">
          <div
            v-for="(item, i) in faqItems"
            :key="i"
            class="faq-item"
            :class="{ active: activeFaq === i }"
            @click="toggleFaq(i)"
          >
            <div class="faq-question">
              <span>{{ item.q }}</span>
              <span class="faq-icon">{{ activeFaq === i ? '−' : '+' }}</span>
            </div>
            <div class="faq-answer" :class="{ open: activeFaq === i }">
              <p>{{ item.a }}</p>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- Bottom CTA -->
    <section class="cta-section">
      <div class="container">
        <div class="cta-content">
          <h2 class="cta-title">准备好了吗？</h2>
          <p class="cta-desc">免费使用，无需信用卡，随时升级</p>
          <el-button type="primary" size="large" class="btn-cta btn-cta-lg" @click="$router.push('/register')">
            立即免费使用
            <span class="btn-arrow">→</span>
          </el-button>
        </div>
      </div>
    </section>

    <!-- Footer -->
    <footer class="footer">
      <div class="container">
        <div class="footer-inner">
          <div class="footer-brand">
            <span class="footer-logo">MinBok</span>
            <p class="footer-desc">让每一位手艺人拥有自己的预约系统</p>
          </div>
          <div class="footer-links">
            <div class="footer-col">
              <h4>产品</h4>
              <a href="#packages">套餐</a>
              <a href="#features">功能</a>
            </div>
            <div class="footer-col">
              <h4>支持</h4>
              <a href="#faq">常见问题</a>
              <a href="mailto:support@minbok.com">联系我们</a>
            </div>
            <div class="footer-col">
              <h4>法律</h4>
              <a href="#">隐私政策</a>
              <a href="#">服务条款</a>
            </div>
          </div>
        </div>
        <div class="footer-bottom">
          <span>&copy; {{ year }} MinBok. All rights reserved.</span>
        </div>
      </div>
    </footer>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { getPublicPackages } from '../../api/packages'

const router = useRouter()
const year = ref(new Date().getFullYear())
const scrolled = ref(false)
const loading = ref(true)
const packages = ref([])
const activeFaq = ref(null)

const features = [
  {
    icon: '📅',
    iconBg: 'linear-gradient(135deg, #667eea, #764ba2)',
    title: '预约管理',
    desc: '智能预约系统，让客户随时随地在线预约',
    points: ['在线预约，24小时自动接单', '排班管理，避免时间冲突', '预约提醒，减少爽约率', '多门店统一管理']
  },
  {
    icon: '👥',
    iconBg: 'linear-gradient(135deg, #f093fb, #f5576c)',
    title: '客户经营',
    desc: '完善的客户管理体系，提升复购率与客单价',
    points: ['客户档案管理，消费记录一目了然', '会员等级与储值卡体系', '次卡/套餐卡，锁定长期客户', '营销活动，精准触达']
  },
  {
    icon: '📊',
    iconBg: 'linear-gradient(135deg, #4facfe, #00f2fe)',
    title: '数据报表',
    desc: '实时数据看板，用数据驱动经营决策',
    points: ['经营数据总览，实时掌握', '员工业绩统计，公平考核', '服务项目分析，优化产品', '客户消费分析，精准营销']
  }
]

const reviews = [
  {
    text: '从美团转到 MinBok，客户终于归我自己了！现在每次剪完发都能约下次，回头客多了不少。',
    name: '张师傅',
    role: '美发师 · 北京',
    avatar: '张'
  },
  {
    text: '一年省下 ¥12,000，功能该有的都有，私教排课太方便了，学员自己就能约时间。',
    name: '李教练',
    role: '健身私教 · 上海',
    avatar: '李'
  },
  {
    text: '以前用微信接单乱七八糟的，现在客户自己约，系统自动提醒，省心多了。',
    name: '小王',
    role: '美甲师 · 深圳',
    avatar: '王'
  },
  {
    text: '次卡功能太实用了，家长直接在线买课时包，不用再手动记账，节省了大量时间。',
    name: '陈老师',
    role: '钢琴家教 · 广州',
    avatar: '陈'
  }
]

const faqItems = [
  { q: '免费版可以一直免费使用吗？', a: '是的！MinBok 免费版永久免费，不收取任何费用。您可以免费使用基础功能，零门槛开始经营。' },
  { q: '各套餐有哪些付款方式？', a: '支持微信支付、支付宝、银行转账。所有套餐均为年付价格，一次性支付全年费用。' },
  { q: '购买套餐后不满意可以退款吗？', a: '我们提供 14 天无理由退款保证。购买后 14 天内，如果觉得不适合，可全额退款。' },
  { q: '免费版的数据升级到更高套餐后还在吗？', a: '所有数据完整保留，升级后功能自动解锁，无需任何迁移操作。' },
  { q: '不同套餐之间可以互相升级吗？', a: '可以。您可以在后台设置中随时升级到更高套餐，按差价补足即可，即时生效。' },
  { q: '企业版支持私有部署吗？', a: '企业版支持私有部署方案，详情请联系销售团队获取定制化报价。' },
  { q: '套餐有使用人数限制吗？', a: '各套餐的员工数量上限不同：免费版 5 人、基础版 20 人、标准版 50 人、商务版 200 人、企业版不限。每个账号独立登录。' },
  { q: '如何从当前套餐升级？', a: '登录后台 → 设置 → 套餐管理 → 选择目标套餐 → 完成支付即可。升级即时生效。' }
]

const planMeta = [
  { level: 0, badge: '', recommended: false, subtitle: '基础经营工具', priceNote: '永久免费', ctaText: '免费注册' },
  { level: 1, badge: '', recommended: false, subtitle: '适合小型店铺', priceNote: '仅 ¥99/年', ctaText: '立即购买' },
  { level: 2, badge: '最受欢迎', recommended: true, subtitle: '适合中型连锁', priceNote: '仅 ¥199/年', ctaText: '立即购买' },
  { level: 3, badge: '', recommended: false, subtitle: '适合大型连锁', priceNote: '仅 ¥399/年', ctaText: '立即购买' },
  { level: 4, badge: '', recommended: false, subtitle: '适合集团客户', priceNote: '仅 ¥599/年', ctaText: '联系销售' }
]

const defaultFeatures = {
  0: ['基础预约服务', '客户管理', '员工管理', '门店管理', '服务分类/项目', '排班功能'],
  1: ['免费版全部功能', '服务项目完整管理', '员工管理', '排班管理', '最多 3 个门店', '最多 20 名员工'],
  2: ['基础版全部功能', '预约完整管理', '客户完整管理', '门店管理', '员工完整管理', '数据报表', '最多 10 个门店', '最多 50 名员工'],
  3: ['标准版全部功能', '会员管理', '会员卡', '门店完整管理', '多门店功能', '最多 50 个门店', '最多 200 名员工'],
  4: ['商务版全部功能', '营销活动管理', '门店不限', '专属客服', '定制开发', '私有部署可选']
}

function mapPackages(apiData) {
  return apiData.map((p) => {
    const meta = planMeta[p.level] || planMeta[0]
    return {
      ...p,
      ...meta,
      featureList: p.featureList && p.featureList.length > 0
        ? p.featureList
        : defaultFeatures[p.level] || defaultFeatures[0]
    }
  })
}

async function fetchPackages() {
  try {
    const res = await getPublicPackages()
    if (res.code === 200 && res.data) {
      packages.value = mapPackages(res.data)
    } else {
      throw new Error('API returned error')
    }
  } catch {
    packages.value = mapPackages([
      { id: 1, level: 0, name: '免费版', price: 0, maxStaff: 5, maxStores: 1, maxServices: 10, permissionCount: 20, featureList: [] },
      { id: 2, level: 1, name: '基础版', price: 99, maxStaff: 20, maxStores: 3, maxServices: 30, permissionCount: 40, featureList: [] },
      { id: 3, level: 2, name: '标准版', price: 199, maxStaff: 50, maxStores: 10, maxServices: 100, permissionCount: 60, featureList: [] },
      { id: 4, level: 3, name: '商务版', price: 399, maxStaff: 200, maxStores: 50, maxServices: 200, permissionCount: 80, featureList: [] },
      { id: 5, level: 4, name: '企业版', price: 599, maxStaff: 99999, maxStores: 99999, maxServices: 99999, permissionCount: 100, featureList: [] }
    ])
  } finally {
    loading.value = false
  }
}

function goRegister(level) {
  const planNames = ['free', 'basic', 'standard', 'business', 'enterprise']
  const plan = planNames[level] || 'free'
  router.push(plan === 'free' ? '/register' : `/register?plan=${plan}`)
}

function toggleFaq(i) {
  activeFaq.value = activeFaq.value === i ? null : i
}

function scrollTo(id) {
  document.getElementById(id)?.scrollIntoView({ behavior: 'smooth' })
}

function handleScroll() {
  scrolled.value = window.scrollY > 40
}

onMounted(() => {
  fetchPackages()
  window.addEventListener('scroll', handleScroll)
})
</script>

<style scoped>
/* ===== Reset & Base ===== */
.home-page {
  background: #0a0a1a;
  color: #e2e8f0;
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
  overflow-x: hidden;
}

.container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 24px;
}

.section {
  padding: 100px 0;
}

.section-header {
  text-align: center;
  margin-bottom: 60px;
}

.section-title {
  font-size: 36px;
  font-weight: 800;
  color: #fff;
  margin: 0 0 12px;
}

.section-desc {
  font-size: 16px;
  color: #94a3b8;
  margin: 0;
}

/* ===== Navbar ===== */
.navbar {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  z-index: 1000;
  height: 64px;
  display: flex;
  align-items: center;
  transition: background 0.3s, box-shadow 0.3s;
  background: transparent;
}

.navbar.scrolled {
  background: rgba(10, 10, 26, 0.92);
  backdrop-filter: blur(12px);
  box-shadow: 0 1px 20px rgba(0, 0, 0, 0.3);
}

.nav-inner {
  display: flex;
  align-items: center;
  justify-content: space-between;
  width: 100%;
  height: 100%;
}

.logo {
  font-size: 22px;
  font-weight: 800;
  background: linear-gradient(135deg, #a78bfa, #6366f1);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.nav-links {
  display: flex;
  gap: 32px;
}

.nav-link {
  color: #94a3b8;
  text-decoration: none;
  font-size: 14px;
  transition: color 0.2s;
}

.nav-link:hover {
  color: #a78bfa;
}

.nav-actions {
  display: flex;
  gap: 12px;
}

.nav-actions :deep(.btn-login) {
  background: transparent !important;
  border-color: #334155 !important;
  color: #e2e8f0 !important;
  font-weight: 600;
  border-radius: 8px;
}

.nav-actions :deep(.btn-login:hover) {
  border-color: #6366f1 !important;
  color: #a78bfa !important;
}

.nav-actions :deep(.btn-register) {
  background: linear-gradient(135deg, #6366f1, #8b5cf6) !important;
  border: none !important;
  color: #fff !important;
  font-weight: 600;
  border-radius: 8px;
}

.nav-actions :deep(.btn-register:hover) {
  background: linear-gradient(135deg, #4f46e5, #7c3aed) !important;
}

/* ===== Hero ===== */
.hero {
  position: relative;
  min-height: 100vh;
  display: flex;
  align-items: center;
  padding: 120px 0 80px;
  overflow: hidden;
  background: linear-gradient(180deg, #0a0a1a 0%, #1a0a2e 40%, #0f0a2a 70%, #0a0a1a 100%);
}

.hero-bg-shapes {
  position: absolute;
  inset: 0;
  overflow: hidden;
  pointer-events: none;
}

.shape {
  position: absolute;
  border-radius: 50%;
  filter: blur(80px);
  opacity: 0.15;
}

.shape-1 {
  width: 600px;
  height: 600px;
  background: #6366f1;
  top: -200px;
  right: -200px;
  animation: float 8s ease-in-out infinite;
}

.shape-2 {
  width: 400px;
  height: 400px;
  background: #8b5cf6;
  bottom: -100px;
  left: -100px;
  animation: float 10s ease-in-out infinite reverse;
}

.shape-3 {
  width: 300px;
  height: 300px;
  background: #ec4899;
  top: 40%;
  left: 50%;
  animation: float 12s ease-in-out infinite;
}

@keyframes float {
  0%, 100% { transform: translateY(0) scale(1); }
  50% { transform: translateY(-40px) scale(1.05); }
}

.hero-content {
  position: relative;
  z-index: 1;
  text-align: center;
}

.hero-badge {
  display: inline-block;
  padding: 8px 20px;
  background: rgba(99, 102, 241, 0.15);
  border: 1px solid rgba(99, 102, 241, 0.3);
  color: #a78bfa;
  border-radius: 20px;
  font-size: 14px;
  font-weight: 500;
  margin-bottom: 32px;
}

.hero-title {
  font-size: 52px;
  font-weight: 800;
  line-height: 1.15;
  margin: 0 0 24px;
}

.title-line {
  display: block;
  color: #fff;
}

.title-gradient {
  display: block;
  background: linear-gradient(135deg, #a78bfa, #6366f1, #ec4899);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.hero-desc {
  font-size: 18px;
  color: #94a3b8;
  max-width: 600px;
  margin: 0 auto 32px;
  line-height: 1.7;
}

.hero-social {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 10px;
  margin-bottom: 40px;
}

.social-stars {
  font-size: 18px;
  letter-spacing: 3px;
}

.social-text {
  font-size: 15px;
  color: #94a3b8;
}

.social-text strong {
  color: #a78bfa;
}

.hero-actions {
  display: flex;
  justify-content: center;
  gap: 16px;
  margin-bottom: 60px;
}

.hero-actions :deep(.btn-cta) {
  background: linear-gradient(135deg, #6366f1, #8b5cf6) !important;
  border: none !important;
  color: #fff !important;
  font-weight: 600;
  padding: 14px 32px;
  font-size: 16px;
  border-radius: 12px;
  transition: transform 0.2s, box-shadow 0.2s !important;
}

.hero-actions :deep(.btn-cta:hover) {
  transform: translateY(-2px);
  box-shadow: 0 8px 30px rgba(99, 102, 241, 0.35) !important;
}

.btn-arrow {
  display: inline-block;
  margin-left: 8px;
  transition: transform 0.2s;
}

.hero-actions :deep(.btn-cta:hover) .btn-arrow {
  transform: translateX(4px);
}

.hero-actions :deep(.btn-ghost) {
  background: transparent !important;
  border-color: #334155 !important;
  color: #e2e8f0 !important;
  font-weight: 600;
  padding: 14px 28px;
  font-size: 16px;
  border-radius: 12px;
}

.hero-actions :deep(.btn-ghost:hover) {
  border-color: #6366f1 !important;
  color: #a78bfa !important;
}

.hero-stats {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 40px;
}

.hero-stat {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.hero-stat-num {
  font-size: 28px;
  font-weight: 800;
  color: #fff;
}

.hero-stat-label {
  font-size: 13px;
  color: #64748b;
}

.hero-stat-dot {
  width: 4px;
  height: 4px;
  border-radius: 50%;
  background: #334155;
}

/* ===== Pricing Cards ===== */
.packages-section {
  background: #0a0a1a;
}

.loading-state {
  text-align: center;
  padding: 60px 0;
}

.loading-text {
  color: #6366f1;
  font-size: 16px;
}

.card-row {
  display: flex;
  gap: 20px;
  justify-content: center;
  flex-wrap: wrap;
}

.price-card {
  flex: 1;
  min-width: 200px;
  max-width: 224px;
  padding: 36px 24px;
  border-radius: 20px;
  background: rgba(255, 255, 255, 0.04);
  border: 1px solid rgba(255, 255, 255, 0.08);
  position: relative;
  display: flex;
  flex-direction: column;
  transition: transform 0.3s, border-color 0.3s, box-shadow 0.3s;
  backdrop-filter: blur(12px);
}

.price-card:hover {
  transform: translateY(-6px);
  border-color: rgba(99, 102, 241, 0.3);
  box-shadow: 0 12px 40px rgba(99, 102, 241, 0.1);
}

.price-card-rec {
  border-color: rgba(99, 102, 241, 0.4);
  background: rgba(99, 102, 241, 0.08);
  box-shadow: 0 0 30px rgba(99, 102, 241, 0.08);
}

.card-badge {
  position: absolute;
  top: -12px;
  left: 50%;
  transform: translateX(-50%);
  background: linear-gradient(135deg, #6366f1, #8b5cf6);
  color: #fff;
  font-size: 12px;
  font-weight: 600;
  padding: 4px 16px;
  border-radius: 20px;
  white-space: nowrap;
}

.card-header {
  margin-bottom: 24px;
}

.card-title {
  font-size: 20px;
  font-weight: 700;
  color: #fff;
  margin: 0 0 4px;
}

.card-subtitle {
  font-size: 13px;
  color: #64748b;
  margin: 0;
}

.card-price {
  margin-bottom: 4px;
}

.price-symbol {
  font-size: 18px;
  font-weight: 600;
  color: #a78bfa;
  vertical-align: top;
}

.price-num {
  font-size: 40px;
  font-weight: 800;
  color: #fff;
  line-height: 1;
}

.price-period {
  font-size: 14px;
  color: #64748b;
}

.card-price-note {
  font-size: 13px;
  color: #64748b;
  margin: 0 0 24px;
}

.card-btn {
  width: 100%;
  margin-bottom: 24px;
  font-weight: 600;
  border-radius: 10px;
  font-size: 14px;
}

.card-btn-ghost {
  background: transparent !important;
  border-color: rgba(255, 255, 255, 0.15) !important;
  color: #e2e8f0 !important;
}

.card-btn-ghost:hover {
  border-color: #6366f1 !important;
  color: #a78bfa !important;
}

.card-features {
  list-style: none;
  padding: 0;
  margin: 0;
  flex: 1;
}

.card-features li {
  padding: 8px 0;
  font-size: 13px;
  color: #94a3b8;
  border-bottom: 1px solid rgba(255, 255, 255, 0.05);
}

.card-features li:last-child {
  border-bottom: none;
}

.card-features li::before {
  content: '✓ ';
  color: #22c55e;
  font-weight: 700;
}

.card-permission-info {
  margin-top: 16px;
  padding-top: 12px;
  border-top: 1px solid rgba(255, 255, 255, 0.05);
  text-align: center;
}

.perm-count {
  font-size: 12px;
  color: #6366f1;
  font-weight: 500;
}

/* ===== Features ===== */
.features-section {
  background: linear-gradient(180deg, #0a0a1a 0%, #0d0d22 100%);
}

.feature-grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 24px;
}

.feature-card {
  padding: 40px 32px;
  border-radius: 20px;
  background: rgba(255, 255, 255, 0.03);
  border: 1px solid rgba(255, 255, 255, 0.06);
  transition: transform 0.3s, border-color 0.3s;
}

.feature-card:hover {
  transform: translateY(-4px);
  border-color: rgba(99, 102, 241, 0.2);
}

.feature-icon {
  width: 56px;
  height: 56px;
  border-radius: 16px;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 20px;
}

.feature-emoji {
  font-size: 24px;
}

.feature-title {
  font-size: 20px;
  font-weight: 700;
  color: #fff;
  margin: 0 0 12px;
}

.feature-desc {
  font-size: 14px;
  color: #94a3b8;
  line-height: 1.7;
  margin: 0 0 20px;
}

.feature-points {
  list-style: none;
  padding: 0;
  margin: 0;
}

.feature-points li {
  padding: 6px 0;
  font-size: 13px;
  color: #64748b;
  position: relative;
  padding-left: 18px;
}

.feature-points li::before {
  content: '→';
  position: absolute;
  left: 0;
  color: #6366f1;
}

/* ===== Reviews ===== */
.reviews-section {
  background: #0a0a1a;
}

.review-grid {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  gap: 20px;
}

.review-card {
  padding: 28px 24px;
  border-radius: 16px;
  background: rgba(255, 255, 255, 0.03);
  border: 1px solid rgba(255, 255, 255, 0.06);
  display: flex;
  flex-direction: column;
  transition: transform 0.3s, border-color 0.3s;
}

.review-card:hover {
  transform: translateY(-4px);
  border-color: rgba(99, 102, 241, 0.2);
}

.review-stars {
  font-size: 14px;
  letter-spacing: 2px;
  margin-bottom: 16px;
}

.review-text {
  font-size: 14px;
  color: #cbd5e1;
  line-height: 1.7;
  margin: 0 0 20px;
  flex: 1;
}

.review-author {
  display: flex;
  align-items: center;
  gap: 12px;
  padding-top: 16px;
  border-top: 1px solid rgba(255, 255, 255, 0.06);
}

.review-avatar {
  width: 38px;
  height: 38px;
  border-radius: 50%;
  background: linear-gradient(135deg, #6366f1, #8b5cf6);
  color: #fff;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 14px;
  font-weight: 600;
  flex-shrink: 0;
}

.review-info {
  min-width: 0;
}

.review-name {
  font-size: 14px;
  font-weight: 600;
  color: #fff;
}

.review-role {
  font-size: 12px;
  color: #64748b;
}

/* ===== FAQ ===== */
.faq-section {
  background: linear-gradient(180deg, #0d0d22 0%, #0a0a1a 100%);
}

.faq-list {
  max-width: 700px;
  margin: 0 auto;
}

.faq-item {
  padding: 20px 24px;
  border-radius: 12px;
  background: rgba(255, 255, 255, 0.03);
  border: 1px solid rgba(255, 255, 255, 0.06);
  margin-bottom: 12px;
  cursor: pointer;
  transition: border-color 0.3s, background 0.3s;
}

.faq-item:hover {
  border-color: rgba(99, 102, 241, 0.2);
}

.faq-item.active {
  border-color: rgba(99, 102, 241, 0.3);
  background: rgba(99, 102, 241, 0.05);
}

.faq-question {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 15px;
  font-weight: 500;
  color: #e2e8f0;
}

.faq-icon {
  font-size: 20px;
  color: #6366f1;
  font-weight: 300;
  transition: transform 0.3s;
}

.faq-answer {
  overflow: hidden;
  max-height: 0;
  transition: max-height 0.3s ease, padding 0.3s ease;
}

.faq-answer.open {
  max-height: 300px;
  padding-top: 16px;
}

.faq-answer p {
  font-size: 14px;
  color: #64748b;
  line-height: 1.8;
  margin: 0;
}

/* ===== CTA ===== */
.cta-section {
  padding: 100px 0;
  background: linear-gradient(135deg, #0a0a1a, #1a0a2e);
  position: relative;
  overflow: hidden;
}

.cta-section::before {
  content: '';
  position: absolute;
  inset: 0;
  background: radial-gradient(ellipse at center, rgba(99, 102, 241, 0.08) 0%, transparent 70%);
}

.cta-content {
  position: relative;
  text-align: center;
}

.cta-title {
  font-size: 40px;
  font-weight: 800;
  color: #fff;
  margin: 0 0 12px;
}

.cta-desc {
  font-size: 18px;
  color: #94a3b8;
  margin: 0 0 36px;
}

.cta-section :deep(.btn-cta-lg) {
  font-size: 18px !important;
  padding: 16px 40px !important;
  border-radius: 14px !important;
}

/* ===== Footer ===== */
.footer {
  padding: 60px 0 24px;
  background: #06060f;
  border-top: 1px solid rgba(255, 255, 255, 0.05);
}

.footer-inner {
  display: flex;
  justify-content: space-between;
  gap: 60px;
  margin-bottom: 40px;
}

.footer-logo {
  font-size: 20px;
  font-weight: 800;
  background: linear-gradient(135deg, #a78bfa, #6366f1);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.footer-desc {
  font-size: 14px;
  color: #64748b;
  margin: 8px 0 0;
  max-width: 240px;
  line-height: 1.6;
}

.footer-links {
  display: flex;
  gap: 60px;
}

.footer-col h4 {
  font-size: 14px;
  font-weight: 600;
  color: #e2e8f0;
  margin: 0 0 16px;
}

.footer-col a {
  display: block;
  font-size: 13px;
  color: #64748b;
  text-decoration: none;
  margin-bottom: 10px;
  transition: color 0.2s;
}

.footer-col a:hover {
  color: #a78bfa;
}

.footer-bottom {
  padding-top: 24px;
  border-top: 1px solid rgba(255, 255, 255, 0.05);
  text-align: center;
  font-size: 13px;
  color: #475569;
}

/* ===== Responsive ===== */
@media (max-width: 768px) {
  .hero-title { font-size: 32px; }
  .nav-links { display: none; }
  .card-row { flex-direction: column; align-items: center; }
  .price-card { max-width: 360px; width: 100%; }
  .feature-grid { grid-template-columns: 1fr; }
  .review-grid { grid-template-columns: 1fr; }
  .hero-stats { flex-wrap: wrap; gap: 20px; }
  .hero-stat-dot { display: none; }
  .footer-inner { flex-direction: column; gap: 32px; }
  .footer-links { gap: 32px; }
  .nav-actions .btn-register { display: none; }
  .section-title { font-size: 28px; }
}
</style>