<template>
  <view class="home">
    <!-- 顶部状态栏占位（custom 导航模式） -->
    <view class="status-bar" :style="{ paddingTop: safeTop + 'px' }">
      <view class="top-nav">
        <view class="nav-left" @click="goStorePicker">
          <Icon name="pin" :size="18" color="var(--brand)" />
          <text class="nav-store">{{ selectedStore?.storeName || tenantName || '选择门店' }}</text>
          <text class="nav-arrow">▾</text>
        </view>
        <view class="nav-right">
          <view class="nav-icon" @click="goSearch">
            <Icon name="search" :size="22" color="var(--ink)" />
          </view>
          <view class="nav-icon msg-icon" @click="goMessages">
            <Icon name="bell" :size="22" color="var(--ink)" />
            <view v-if="unreadCount > 0" class="badge">{{ unreadCount > 99 ? '99+' : unreadCount }}</view>
          </view>
        </view>
      </view>
    </view>

    <scroll-view scroll-y class="scroll-wrap" refresher-enabled @refresherrefresh="onRefresh" :refresher-triggered="refreshing">
      <!-- Banner 轮播 -->
      <view v-if="banners.length > 0" class="banner-wrap">
        <swiper
          class="banner-swiper"
          :indicator-dots="true"
          :autoplay="true"
          :interval="4000"
          :duration="300"
          indicator-active-color="#fff"
          indicator-color="rgba(255,255,255,0.4)"
          circular
        >
          <swiper-item v-for="(b, i) in banners" :key="i" @click="goBanner(b)">
            <view v-if="b.type === 1 && b.imageUrl" class="banner-slide">
              <image class="banner-img" :src="b.imageUrl" mode="aspectFill" />
            </view>
            <view v-else class="banner-slide" :style="{ background: 'linear-gradient(135deg, var(--brand), var(--brand-2))' }">
              <text class="banner-title">{{ b.title }}</text>
              <text v-if="b.subtitle" class="banner-sub">{{ b.subtitle }}</text>
            </view>
          </swiper-item>
        </swiper>
      </view>

      <!-- 金刚区 5 入口 -->
      <view class="knight-grid">
        <view class="knight-item" @click="goBooking">
          <view class="knight-icon" :style="{ background: 'var(--brand-soft)' }">
            <Icon name="book" :size="26" color="var(--brand)" />
          </view>
          <text class="knight-label">立即预约</text>
        </view>
        <view class="knight-item" @click="goCardPkg">
          <view class="knight-icon" :style="{ background: 'var(--brand-soft)' }">
            <Icon name="card" :size="26" color="var(--brand)" />
          </view>
          <text class="knight-label">我的卡包</text>
        </view>
        <view class="knight-item" @click="goCoupons">
          <view class="knight-icon" :style="{ background: 'var(--brand-soft)' }">
            <Icon name="ticket" :size="26" color="var(--brand)" />
          </view>
          <text class="knight-label">优惠券</text>
        </view>
                <view class="knight-item" @click="goMember">
          <view class="knight-icon" :style="{ background: 'var(--brand-soft)' }">
            <Icon name="crown" :size="26" color="var(--brand)" />
          </view>
          <text class="knight-label">会员中心</text>
        </view>
      </view>

      <!-- 推荐技师横滑 -->
      <view v-if="staffList.length > 0" class="section">
        <view class="section-header">
          <text class="section-title">推荐技师</text>
          <view class="section-more" @click="goAllStaff">
            <text>查看全部</text>
            <Icon name="chevron-right" :size="16" color="var(--ink-3)" />
          </view>
        </view>
        <scroll-view class="staff-scroll" scroll-x show-scrollbar="false">
          <view
            v-for="st in staffList"
            :key="st.id"
            class="staff-card"
            @click="goStaffDetail(st)"
          >
            <view class="staff-avatar">
              <u-avatar :src="st.avatar || ''" size="120rpx" />
            </view>
            <text class="staff-name">{{ st.name }}</text>
            <text class="staff-role">{{ st.title || '高级技师' }}</text>
            <view class="staff-tags">
              <text v-for="tag in (st.tags || ['经验丰富'])" :key="tag" class="tag-sm">{{ tag }}</text>
            </view>
            <view class="staff-rating">
              <Icon name="star" :size="14" color="var(--star)" />
              <text>{{ st.rating || '5.0' }}</text>
            </view>
            <view class="staff-book-btn" @click.stop="goBookStaff(st)">预约</view>
          </view>
        </scroll-view>
      </view>

      <!-- 服务分类 chips -->
      <view class="section">
        <view class="section-header">
          <text class="section-title">服务项目</text>
        </view>
        <scroll-view class="chip-scroll" scroll-x show-scrollbar="false">
          <view class="chip-list">
            <view
              v-for="cat in categories"
              :key="cat.id"
              :class="['chip', { active: activeCategory === cat.id }]"
              @click="onCategoryClick(cat.id)"
            >
              {{ cat.name }}
            </view>
          </view>
        </scroll-view>
      </view>

      <!-- 服务列表 -->
      <view class="section">
        <view class="section-header">
          <text class="section-title">{{ activeCategoryName }}</text>
          <view class="section-more" @click="goAllServices">
            <text>查看全部</text>
            <Icon name="chevron-right" :size="16" color="var(--ink-3)" />
          </view>
        </view>
        <view v-if="filteredServices.length === 0" class="empty-state">暂无服务项目</view>
        <view v-else class="svc-list">
          <view
            v-for="svc in filteredServices"
            :key="svc.id"
            class="svc-row"
            @click="goServiceDetail(svc)"
          >
            <view class="svc-row-img" :style="{ background: 'var(--brand-soft)' }">
              <Icon name="cut" :size="32" color="var(--brand)" />
            </view>
            <view class="svc-row-body">
              <text class="svc-row-name">{{ svc.name }}</text>
              <text class="svc-row-desc">{{ svc.description || svc.duration + '分钟' }}</text>
              <view class="svc-row-footer">
                <text class="svc-row-price">¥{{ svc.price }}</text>
                <text class="svc-row-book">立即预约</text>
              </view>
            </view>
          </view>
        </view>
      </view>

      <!-- 底部安全区 -->
      <view style="height: 120rpx" />
    </scroll-view>
    <!-- 自定义 TabBar -->
    <TabBar :current="0" />
  </view>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { useTenantStore } from '@/store/tenant'
import { getStores } from '@/api/store'
import { getCategories, getItems } from '@/api/service'
import { getStaff } from '@/api/staff'
import { getBanners } from '@/api/banner'
import type { BannerItem } from '@/api/banner'
import Icon from '@/components/Icon.vue'
import TabBar from '@/components/TabBar.vue'
import type { Store, ServiceCategory, ServiceItem, Staff } from '@/types/models'

const tenantStore = useTenantStore()
const tenantName = computed(() => tenantStore.info?.name || '')

// 安全区域
const safeTop = ref(0)

// 门店
const stores = ref<Store[]>([])
const selectedStore = ref<Store | null>(null)

// Banner
const banners = ref<BannerItem[]>([])

// 分类
const categories = ref<ServiceCategory[]>([])
const activeCategory = ref('')

// 服务
const allServices = ref<ServiceItem[]>([])
const staffList = ref<any[]>([])

// 未读消息数
const unreadCount = ref(0)

// 刷新
const refreshing = ref(false)

const activeCategoryName = computed(() => {
  const cat = categories.value.find(c => c.id === activeCategory.value)
  return cat ? cat.name : '全部服务'
})

const filteredServices = computed(() => {
  if (!activeCategory.value || activeCategory.value === 'all') return allServices.value
  return allServices.value.filter(s => s.categoryId === activeCategory.value)
})

async function loadData() {
  try {
    stores.value = await getStores()
    if (stores.value.length > 0 && !selectedStore.value) {
      selectedStore.value = stores.value[0]
    }
  } catch {}
  try {
    const cats = await getCategories()
    categories.value = [{ id: 'all', name: '全部', sort: 0 }, ...cats]
    if (!activeCategory.value) activeCategory.value = 'all'
  } catch {}
  try {
    const items = await getItems()
    allServices.value = items || []
  } catch {}
  try {
    const staff = await getStaff()
    staffList.value = (staff || []).slice(0, 6).map((s: any) => ({
      ...s,
      rating: '5.0',
      tags: ['经验丰富', '好评如潮']
    }))
  } catch {}
  try {
    banners.value = await getBanners(selectedStore.value?.id?.toString())
  } catch {}
}

function onCategoryClick(id: string) {
  activeCategory.value = id
}

async function onRefresh() {
  refreshing.value = true
  await loadData()
  refreshing.value = false
}

// 页面跳转
function goStorePicker() {}
function goSearch() { uni.navigateTo({ url: '/pages/service/list' }) }
function goMessages() {}
function goBanner(b: any) { if (b.link) { uni.navigateTo({ url: b.link }) } }
function goBooking() { uni.navigateTo({ url: '/pages/booking/create' }) }
function goCardPkg() {}
function goCoupons() {}
function goMember() {}
function goAllServices() { uni.navigateTo({ url: '/pages/service/list' }) }
function goServiceDetail(svc: any) { uni.navigateTo({ url: `/pages/booking/create?serviceItemId=${svc.id}` }) }
function goAllStaff() {}
function goStaffDetail(st: any) {}
function goBookStaff(st: any) {}
onMounted(() => {
  // #ifdef H5
  const sys = uni.getSystemInfoSync()
  safeTop.value = sys.statusBarHeight || 0
  // #endif
  loadData()
})

onShow(() => {
  if (allServices.value.length === 0) loadData()
})
</script>

<style lang="scss" scoped>
.home {
  min-height: 100vh;
  background: var(--bg);
}

/* 顶部状态栏 */
.status-bar {
  background: var(--card);
  position: sticky;
  top: 0;
  z-index: 100;
}

.top-nav {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 16rpx 32rpx;
}

.nav-left {
  display: flex;
  align-items: center;
  gap: 8rpx;
}

.nav-store {
  font-size: 32rpx;
  font-weight: 700;
  color: var(--ink);
}

.nav-arrow {
  font-size: 20rpx;
  color: var(--ink-3);
}

.nav-right {
  display: flex;
  align-items: center;
  gap: 24rpx;
}

.nav-icon {
  position: relative;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 64rpx;
  height: 64rpx;
  border-radius: 50%;
  background: var(--brand-soft);
}

.msg-icon {
  position: relative;
}

.badge {
  position: absolute;
  top: -4rpx;
  right: -4rpx;
  min-width: 28rpx;
  height: 28rpx;
  background: var(--danger);
  color: #fff;
  font-size: 18rpx;
  border-radius: 14rpx;
  text-align: center;
  line-height: 28rpx;
  padding: 0 6rpx;
}

/* 滚动区 */
.scroll-wrap {
  height: calc(100vh - 100rpx);
}

/* Banner */
.banner-wrap {
  padding: 16rpx 32rpx;
}

.banner-swiper {
  height: 320rpx;
  border-radius: var(--radius);
  overflow: hidden;
}

.banner-slide {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 100%;
  color: #fff;
}

.banner-title {
  font-size: 40rpx;
  font-weight: 700;
  margin-bottom: 12rpx;
}

.banner-sub {
  font-size: 26rpx;
  opacity: 0.9;
}

.banner-img {
  width: 100%;
  height: 100%;
}

/* 金刚区 */
.knight-grid {
  display: flex;
  justify-content: space-around;
  padding: 24rpx 32rpx;
  background: var(--card);
  margin: 0 32rpx;
  border-radius: var(--radius);
  box-shadow: var(--shadow);
}

.knight-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8rpx;
}

.knight-icon {
  width: 96rpx;
  height: 96rpx;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
}

.knight-label {
  font-size: 24rpx;
  color: var(--ink-2);
}

/* 区块通用 */
.section {
  padding: 32rpx 32rpx 0;
}

.section-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 20rpx;
}

.section-title {
  font-size: 32rpx;
  font-weight: 700;
  color: var(--ink);
}

.section-more {
  display: flex;
  align-items: center;
  gap: 4rpx;
  font-size: 26rpx;
  color: var(--ink-3);
}

/* 分类 chips */
.chip-scroll {
  white-space: nowrap;
}

.chip-list {
  display: inline-flex;
  gap: 16rpx;
  padding-bottom: 8rpx;
}

.chip {
  display: inline-block;
  padding: 12rpx 32rpx;
  background: var(--card);
  border: 1.5px solid var(--line);
  border-radius: var(--chip);
  font-size: 26rpx;
  color: var(--ink-2);
  transition: all 0.2s;
}

.chip.active {
  background: var(--brand);
  color: #fff;
  border-color: var(--brand);
}


/* 推荐技师 */
.staff-scroll {
  white-space: nowrap;
}

.staff-card {
  display: inline-flex;
  flex-direction: column;
  align-items: center;
  width: 220rpx;
  background: var(--card);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
  padding: 24rpx 16rpx;
  margin-right: 20rpx;
  vertical-align: top;
}

.staff-avatar {
  margin-bottom: 12rpx;
}

.staff-name {
  font-size: 28rpx;
  font-weight: 600;
  color: var(--ink);
}

.staff-role {
  font-size: 22rpx;
  color: var(--ink-3);
  margin: 4rpx 0 8rpx;
}

.staff-tags {
  display: flex;
  flex-wrap: wrap;
  gap: 4rpx;
  justify-content: center;
  margin-bottom: 8rpx;
}

.tag-sm {
  font-size: 20rpx;
  padding: 2rpx 12rpx;
  background: var(--brand-soft);
  color: var(--brand);
  border-radius: var(--chip);
}

.staff-rating {
  font-size: 22rpx;
  color: var(--ink-2);
  display: flex;
  align-items: center;
  gap: 4rpx;
  margin-bottom: 12rpx;
}

.staff-book-btn {
  width: 100%;
  text-align: center;
  padding: 10rpx 0;
  background: var(--brand);
  color: #fff;
  border-radius: var(--radius-sm);
  font-size: 24rpx;
}

/* 团课 */
.class-list {
  display: flex;
  flex-direction: column;
  gap: 16rpx;
}

.class-card {
  display: flex;
  background: var(--card);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
  padding: 24rpx;
  gap: 20rpx;
}

.class-date {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  min-width: 80rpx;
}

.class-date-day {
  font-size: 40rpx;
  font-weight: 700;
  color: var(--brand);
}

/* 服务列表 */
.svc-list {
  display: flex;
  flex-direction: column;
  gap: 20rpx;
}

.svc-row {
  display: flex;
  background: var(--card);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
  padding: 24rpx;
  gap: 20rpx;
}

.svc-row-img {
  width: 140rpx;
  height: 140rpx;
  border-radius: var(--radius-sm);
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.svc-row-body {
  flex: 1;
  min-width: 0;
}

.svc-row-name {
  font-size: 28rpx;
  font-weight: 600;
  color: var(--ink);
  display: block;
  margin-bottom: 6rpx;
}

.svc-row-desc {
  font-size: 24rpx;
  color: var(--ink-3);
  display: block;
  margin-bottom: 12rpx;
}

.svc-row-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.svc-row-price {
  font-size: 32rpx;
  font-weight: 700;
  color: var(--brand);
}

.svc-row-book {
  font-size: 24rpx;
  padding: 8rpx 24rpx;
  background: var(--brand);
  color: #fff;
  border-radius: var(--chip);
}

/* 空状态 */
.empty-state {
  text-align: center;
  padding: 60rpx 0;
  font-size: 28rpx;
  color: var(--ink-3);
}
</style>