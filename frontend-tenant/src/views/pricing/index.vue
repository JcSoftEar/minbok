<template>
  <div class="pricing-page">
    <!-- Header -->
    <header class="site-header">
      <div class="container header-inner">
        <span class="site-logo">敏约</span>
        <div class="header-nav">
          <a href="#price-cards" class="header-link">套餐</a>
          <a href="#features" class="header-link">功能</a>
          <a href="#faq" class="header-link">常见问题</a>
        </div>
        <el-button type="primary" class="btn-login" @click="$router.push('/login')">
          登录
        </el-button>
      </div>
    </header>

    <!-- Hero -->
    <section class="hero">
      <div class="container">
        <div class="hero-badge">个体服务者的私域经营工具</div>
        <h1 class="hero-title">高效经营你的生意，从 敏约 开始</h1>
        <p class="hero-desc">从免费到企业级，找到适合你规模的套餐</p>
        <div class="hero-social-proof">
          <span class="social-proof-stars">⭐⭐⭐⭐⭐</span>
          <span class="social-proof-text">已有 1000+ 美业个体户选择 敏约</span>
        </div>
        <div class="hero-actions">
          <el-button type="primary" size="large" class="btn-primary" @click="$router.push('/register')">
            免费使用 · 无需信用卡
          </el-button>
          <el-button size="large" class="btn-outline" @click="scrollToCards">
            查看套餐详情
          </el-button>
        </div>
      </div>
    </section>

    <!-- Price Cards -->
    <section id="price-cards" class="price-section" ref="cardsSection">
      <div class="container">
        <h2 class="section-title">选择适合你的套餐</h2>
        <p class="section-desc">所有套餐均为年付，随时升级</p>
        <div class="card-row">
          <div
            v-for="p in pricingPlans"
            :key="p.id"
            class="price-card"
            :class="{ recommended: p.recommended }"
          >
            <div v-if="p.badge" class="card-badge">{{ p.badge }}</div>
            <h3 class="card-title">{{ p.title }}</h3>
            <p class="card-subtitle">{{ p.subtitle }}</p>
            <div class="card-price">
              <span class="price-symbol">¥</span>
              <span class="price-number">{{ p.price }}</span>
              <span class="price-period">/年</span>
            </div>
            <p class="card-price-note">{{ p.priceNote }}</p>
            <el-button
              :type="p.recommended ? 'primary' : 'default'"
              size="large"
              class="card-btn"
              @click="$router.push(p.cta.route)"
            >
              {{ p.cta.text }}
            </el-button>
            <ul class="card-features">
              <li v-for="f in p.features" :key="f.name" :class="{ disabled: f.value === '❌' }">
                <span class="feature-name">{{ f.name }}</span>
                <span class="feature-value">{{ f.value }}</span>
              </li>
            </ul>
          </div>
        </div>
      </div>
    </section>

    <!-- Customer Reviews -->
    <section class="review-section">
      <div class="container">
        <h2 class="section-title">他们都在用 敏约</h2>
        <p class="section-desc">听听真实用户怎么说</p>
        <div class="review-row">
          <div v-for="(r, i) in reviews" :key="i" class="review-card">
            <div class="review-stars">⭐⭐⭐⭐⭐</div>
            <p class="review-text">{{ r.text }}</p>
            <div class="review-author">
              <span class="review-avatar">{{ r.avatar }}</span>
              <div>
                <div class="review-name">{{ r.name }}</div>
                <div class="review-role">{{ r.role }}</div>
              </div>
            </div>
          </div>
        </div>
        <div class="stats-row">
          <div class="stat-item">
            <span class="stat-icon">🏆</span>
            <span class="stat-number">50,000+</span>
            <span class="stat-label">累计预约</span>
          </div>
          <div class="stat-divider"></div>
          <div class="stat-item">
            <span class="stat-icon">⭐</span>
            <span class="stat-number">98%</span>
            <span class="stat-label">客户满意度</span>
          </div>
          <div class="stat-divider"></div>
          <div class="stat-item">
            <span class="stat-icon">🏪</span>
            <span class="stat-number">300+</span>
            <span class="stat-label">覆盖城市</span>
          </div>
        </div>
      </div>
    </section>

    <!-- Feature Table -->
    <section id="features" class="feature-section">
      <div class="container">
        <h2 class="section-title">功能对比</h2>
        <p class="section-desc">详细了解各套餐的功能差异</p>
        <div class="table-wrapper">
          <table class="feature-table">
            <thead>
              <tr>
                <th class="col-name">功能模块</th>
                <th class="col-plan">免费版</th>
                <th class="col-plan">基础版</th>
                <th class="col-plan col-rec">标准版</th>
                <th class="col-plan">商务版</th>
                <th class="col-plan">企业版</th>
              </tr>
            </thead>
            <tbody>
              <template v-for="group in featureRows" :key="group.category">
                <tr class="group-header">
                  <td colspan="6">{{ group.category }}</td>
                </tr>
                <tr
                  v-for="item in group.items"
                  :key="item.name"
                >
                  <td class="col-name">{{ item.name }}</td>
                  <td class="col-plan" :class="{ disabled: isDisabled(item.free) }">{{ item.free }}</td>
                  <td class="col-plan" :class="{ disabled: isDisabled(item.basic) }">{{ item.basic }}</td>
                  <td class="col-plan col-rec" :class="{ disabled: isDisabled(item.standard) }">{{ item.standard }}</td>
                  <td class="col-plan" :class="{ disabled: isDisabled(item.business) }">{{ item.business }}</td>
                  <td class="col-plan" :class="{ disabled: isDisabled(item.enterprise) }">{{ item.enterprise }}</td>
                </tr>
              </template>
            </tbody>
          </table>
        </div>
      </div>
    </section>

    <!-- FAQ -->
    <section id="faq" class="faq-section">
      <div class="container">
        <h2 class="section-title">常见问题</h2>
        <el-collapse v-model="activeFaq" accordion>
          <el-collapse-item v-for="(item, i) in faqItems" :key="i" :name="i">
            <template #title>
              <span class="faq-q">{{ item.q }}</span>
            </template>
            <p class="faq-a">{{ item.a }}</p>
          </el-collapse-item>
        </el-collapse>
      </div>
    </section>

    <!-- CTA -->
    <section class="cta-section">
      <div class="container">
        <h2 class="cta-title">还在犹豫？先免费试用</h2>
        <p class="cta-desc">无需信用卡 · 无隐藏费用 · 随时取消</p>
        <el-button type="primary" size="large" class="btn-primary btn-lg" @click="$router.push('/register')">
          立即免费使用
        </el-button>
      </div>
    </section>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import { pricingPlans, featureRows, faqItems } from '../../config/pricing'

const reviews = [
  {
    text: '从美团转到 敏约，客户终于归我自己了！现在每次剪完发都能约下次。',
    name: '张师傅',
    role: '美发师',
    avatar: '张',
  },
  {
    text: '一年省下 ¥12,000，功能该有的都有，私教排课太方便了。',
    name: '李教练',
    role: '健身私教',
    avatar: '李',
  },
  {
    text: '以前用微信接单乱七八糟的，现在客户自己约，省心多了。',
    name: '小王',
    role: '美甲师',
    avatar: '王',
  },
  {
    text: '次卡功能太实用了，家长直接在线买课时包，不用再手动记账。',
    name: '陈老师',
    role: '钢琴家教',
    avatar: '陈',
  },
]

const plan = ref('annual')
const activeFaq = ref(0)
const cardsSection = ref(null)

function scrollToCards() {
  document.getElementById('price-cards')?.scrollIntoView({ behavior: 'smooth' })
}

function isDisabled(val) {
  return val === '❌' || val?.startsWith('❌')
}
</script>

<style scoped>
.pricing-page {
  background: #fff;
  color: #1E293B;
}
.container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 24px;
}

/* Header */
.site-header {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  z-index: 100;
  height: 64px;
  background: rgba(255,255,255,0.95);
  backdrop-filter: blur(8px);
  border-bottom: 1px solid #F1F5F9;
  display: flex;
  align-items: center;
}
.header-inner {
  display: flex;
  align-items: center;
  justify-content: space-between;
  width: 100%;
  height: 100%;
}
.site-logo {
  font-size: 20px;
  font-weight: 700;
  color: #6366F1;
}
.header-nav {
  display: flex;
  gap: 32px;
}
.header-link {
  font-size: 14px;
  color: #64748B;
  text-decoration: none;
  transition: color 0.2s;
}
.header-link:hover {
  color: #6366F1;
}
.btn-login {
  background: #6366F1 !important;
  border-color: #6366F1 !important;
  font-weight: 600;
  border-radius: 8px;
}

/* Hero */
.hero {
  text-align: center;
  padding: 140px 0 60px;
  background: linear-gradient(180deg, #F8F9FF 0%, #fff 100%);
}
.hero-badge {
  display: inline-block;
  padding: 6px 16px;
  background: #EEF2FF;
  color: #6366F1;
  border-radius: 20px;
  font-size: 14px;
  font-weight: 500;
  margin-bottom: 24px;
}
.hero-title {
  font-size: 42px;
  font-weight: 800;
  line-height: 1.2;
  margin: 0 0 16px;
  color: #0F172A;
}
.hero-desc {
  font-size: 18px;
  color: #64748B;
  margin: 0 0 40px;
}
.hero-actions {
  display: flex;
  justify-content: center;
  gap: 16px;
}
.btn-primary {
  background: #6366F1 !important;
  border-color: #6366F1 !important;
  font-weight: 600;
  padding: 12px 28px;
  font-size: 16px;
  border-radius: 10px;
}
.btn-primary:hover {
  background: #4F46E5 !important;
  border-color: #4F46E5 !important;
}
.btn-outline {
  border-color: #E2E8F0 !important;
  color: #475569 !important;
  font-weight: 600;
  padding: 12px 28px;
  font-size: 16px;
  border-radius: 10px;
}
.btn-outline:hover {
  border-color: #6366F1 !important;
  color: #6366F1 !important;
}

/* Price Cards */
.price-section {
  padding: 60px 0;
}
.section-title {
  text-align: center;
  font-size: 28px;
  font-weight: 700;
  margin: 0 0 8px;
}
.section-desc {
  text-align: center;
  color: #94A3B8;
  margin: 0 0 40px;
}
.card-row {
  display: flex;
  gap: 16px;
  justify-content: center;
  align-items: stretch;
  flex-wrap: wrap;
}
.price-card {
  flex: 1;
  min-width: 180px;
  max-width: 220px;
  padding: 32px 20px;
  border-radius: 16px;
  border: 1px solid #E2E8F0;
  background: #fff;
  position: relative;
  display: flex;
  flex-direction: column;
  transition: transform 0.2s, box-shadow 0.2s;
}
.price-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 8px 24px rgba(0,0,0,0.06);
}
.price-card.recommended {
  border-color: #6366F1;
  box-shadow: 0 4px 24px rgba(99, 102, 241, 0.12);
}
.card-badge {
  position: absolute;
  top: -12px;
  left: 50%;
  transform: translateX(-50%);
  background: #6366F1;
  color: #fff;
  font-size: 12px;
  font-weight: 600;
  padding: 4px 14px;
  border-radius: 20px;
  white-space: nowrap;
}
.card-title {
  font-size: 18px;
  font-weight: 700;
  margin: 0 0 2px;
}
.card-subtitle {
  font-size: 12px;
  color: #94A3B8;
  margin: 0 0 20px;
}
.card-price {
  margin-bottom: 4px;
}
.price-symbol {
  font-size: 16px;
  font-weight: 600;
  vertical-align: top;
}
.price-number {
  font-size: 36px;
  font-weight: 800;
  line-height: 1;
}
.price-period {
  font-size: 14px;
  color: #94A3B8;
}
.card-price-note {
  font-size: 12px;
  color: #94A3B8;
  margin: 0 0 20px;
}
.card-btn {
  width: 100%;
  margin-bottom: 20px;
  font-weight: 600;
  border-radius: 10px;
  font-size: 14px;
}
.card-features {
  list-style: none;
  padding: 0;
  margin: 20px 0 0;
  text-align: left;
  border-top: 1px solid #F1F5F9;
  padding-top: 16px;
}
.card-features li {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 8px 0;
  font-size: 13px;
  color: #334155;
  border-bottom: 1px solid #F8FAFC;
}
.card-features li:last-child {
  border-bottom: none;
}
.card-features li.disabled {
  color: #CBD5E1;
}
.feature-name {
  font-weight: 500;
}
.feature-value {
  font-size: 12px;
  color: #6366F1;
  font-weight: 600;
  white-space: nowrap;
  flex-shrink: 0;
  margin-left: 8px;
}
.card-features li.disabled .feature-value {
  color: #CBD5E1;
}
/* Feature Table */
.feature-section {
  padding: 60px 0;
  background: #F8F9FF;
}
.table-wrapper {
  overflow-x: auto;
  border-radius: 12px;
  border: 1px solid #E2E8F0;
  background: #fff;
}
.feature-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 13px;
  min-width: 700px;
}
.feature-table th {
  padding: 12px 16px;
  text-align: left;
  font-weight: 600;
  background: #F8FAFC;
  border-bottom: 1px solid #E2E8F0;
  white-space: nowrap;
}
.feature-table th.col-name { width: 22%; }
.feature-table th.col-plan { width: 15.6%; }
.feature-table th.col-rec {
  background: #EEF2FF;
  color: #6366F1;
}
.feature-table td {
  padding: 10px 16px;
  border-bottom: 1px solid #F1F5F9;
}
.feature-table .group-header td {
  background: #F1F5F9;
  font-weight: 700;
  font-size: 12px;
  color: #475569;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}
.feature-table .col-plan.disabled {
  color: #CBD5E1;
}
.feature-table td.col-rec {
  background: #FAFBFF;
}
.feature-table tbody tr:hover td {
  background: #FAFBFC;
}
.feature-table tbody tr:hover td.col-rec {
  background: #F4F6FF;
}

/* FAQ */
.faq-section {
  padding: 60px 0;
}
.faq-section :deep(.el-collapse) {
  border: none;
  max-width: 700px;
  margin: 0 auto;
}
.faq-section :deep(.el-collapse-item__header) {
  font-size: 15px;
  font-weight: 500;
  padding: 16px 0;
  border-bottom: 1px solid #F1F5F9;
}
.faq-section :deep(.el-collapse-item__content) {
  padding-bottom: 20px;
}
.faq-q {
  color: #0F172A;
}
.faq-a {
  font-size: 14px;
  color: #64748B;
  line-height: 1.8;
  margin: 0;
}

/* CTA */
.cta-section {
  padding: 80px 0;
  text-align: center;
  background: linear-gradient(135deg, #6366F1, #4F46E5);
  color: #fff;
}
.cta-title {
  font-size: 32px;
  font-weight: 700;
  margin: 0 0 12px;
}
.cta-desc {
  font-size: 16px;
  opacity: 0.85;
  margin: 0 0 32px;
}
.cta-section .btn-primary {
  background: #fff !important;
  border-color: #fff !important;
  color: #6366F1 !important;
  font-size: 18px;
  padding: 16px 40px;
}
.cta-section .btn-primary:hover {
  background: #F8F9FF !important;
}

/* Hero Social Proof */
.hero-social-proof {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  margin-bottom: 36px;
}
.social-proof-stars {
  font-size: 16px;
  letter-spacing: 2px;
}
.social-proof-text {
  font-size: 14px;
  color: #6366F1;
  font-weight: 600;
}

/* Reviews */
.review-section {
  padding: 60px 0;
  background: #fff;
}
.review-row {
  display: flex;
  gap: 20px;
  justify-content: center;
  flex-wrap: wrap;
  margin-bottom: 48px;
}
.review-card {
  flex: 1;
  min-width: 240px;
  max-width: 280px;
  padding: 28px 24px;
  border-radius: 14px;
  border: 1px solid #E2E8F0;
  background: #FAFBFF;
  display: flex;
  flex-direction: column;
  transition: transform 0.2s, box-shadow 0.2s;
}
.review-card:hover {
  transform: translateY(-3px);
  box-shadow: 0 6px 20px rgba(0,0,0,0.05);
}
.review-stars {
  font-size: 14px;
  letter-spacing: 2px;
  margin-bottom: 14px;
}
.review-text {
  font-size: 14px;
  color: #475569;
  line-height: 1.7;
  margin: 0 0 20px;
  flex: 1;
}
.review-author {
  display: flex;
  align-items: center;
  gap: 10px;
  padding-top: 16px;
  border-top: 1px solid #E2E8F0;
}
.review-avatar {
  width: 38px;
  height: 38px;
  border-radius: 50%;
  background: #6366F1;
  color: #fff;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 14px;
  font-weight: 600;
  flex-shrink: 0;
}
.review-name {
  font-size: 14px;
  font-weight: 600;
  color: #0F172A;
}
.review-role {
  font-size: 12px;
  color: #94A3B8;
}

/* Stats */
.stats-row {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 24px;
  padding: 32px 40px;
  background: linear-gradient(135deg, #EEF2FF, #F8F9FF);
  border-radius: 16px;
  border: 1px solid #E0E7FF;
}
.stat-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 4px;
}
.stat-icon {
  font-size: 28px;
}
.stat-number {
  font-size: 24px;
  font-weight: 800;
  color: #0F172A;
}
.stat-label {
  font-size: 13px;
  color: #64748B;
}
.stat-divider {
  width: 1px;
  height: 48px;
  background: #CBD5E1;
}
</style>