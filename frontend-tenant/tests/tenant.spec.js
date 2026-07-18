import { test, expect } from '@playwright/test'

// 辅助函数：展开菜单并点击
async function navigateTo(page, parentText, childText) {
  if (parentText) {
    const parent = page.locator(`.el-sub-menu:has(.el-sub-menu__title:has-text("${parentText}"))`)
    // 先检查是否有可见的子菜单
    let visible = await page.locator(`.el-menu-item:has-text("${childText}")`).isVisible().catch(() => false)
    if (!visible) {
      const expanded = await parent.locator('.el-sub-menu__title').getAttribute('aria-expanded')
      if (expanded !== 'true') {
        await parent.locator('.el-sub-menu__title').click()
        await page.waitForTimeout(500)
      }
    }
  }
  await page.locator(`.el-menu-item:has-text("${childText}")`).click()
  await page.waitForTimeout(1000)
}

// 让用户手动配置测试租户信息，或者使用已有租户
const testTenant = {
  username: '10002',
  password: '123456'
}

test.describe.skip('租户平台完整流程测试（需配置租户账号）', () => {
  test.beforeEach(async ({ page }) => {
    // 租户平台登录
    await page.goto('/login')
    await page.fill('input[placeholder="用户名"]', testTenant.username)
    await page.fill('input[placeholder="密码"]', testTenant.password)
    await page.click('button:has-text("登 录")')
    await page.waitForURL(/dashboard/)
    await page.waitForTimeout(1500)
  })

  test('登录并查看首页', async ({ page }) => {
    await expect(page.locator('text=首页')).toBeVisible()
    await expect(page).toHaveURL(/dashboard/)
  })

  test('门店管理 - 查看页面', async ({ page }) => {
    await navigateTo(page, '服务管理', '门店管理')
    await expect(page.locator('button:has-text("新增门店")')).toBeVisible()
  })

  test('服务分类管理 - 查看页面', async ({ page }) => {
    await navigateTo(page, '服务管理', '服务分类')
    await expect(page.locator('button:has-text("新增分类")')).toBeVisible()
  })

  test('服务项目管理 - 查看页面', async ({ page }) => {
    await navigateTo(page, '服务管理', '服务项目')
    await expect(page.locator('button:has-text("新增项目")')).toBeVisible()
  })

  test('角色管理 - 查看系统角色', async ({ page }) => {
    await navigateTo(page, '系统管理', '角色管理')
    await expect(page.locator('text=店长').first()).toBeVisible()
  })

  test('预约管理 - 查看页面', async ({ page }) => {
    await navigateTo(page, '预约管理', '预约管理')
    await expect(page.locator('button:has-text("新增预约")')).toBeVisible()
  })
})

test.describe('租户平台基本页面测试', () => {
  test('租户平台登录页正常显示', async ({ page }) => {
    await page.goto('/login')
    await expect(page.locator('.brand-title')).toBeVisible()
    await expect(page.locator('input[placeholder="用户名"]')).toBeVisible()
    await expect(page.locator('input[placeholder="密码"]')).toBeVisible()
    await expect(page.locator('button:has-text("登 录")')).toBeVisible()
  })

  test('检查品牌相关元素', async ({ page }) => {
    await page.goto('/login')
    const brandTitle = await page.locator('.brand-title').innerText().catch(() => '')
    console.log('Brand title:', brandTitle || 'Not set')
  })
})
