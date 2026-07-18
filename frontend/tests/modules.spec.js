import { test, expect } from '@playwright/test'

/** 展开侧边栏菜单并点击子项 */
async function navigateTo(page, parentText, childText) {
  const parent = page.locator(`.el-sub-menu:has(.el-sub-menu__title:has-text("${parentText}"))`)
  const expanded = await parent.locator('.el-sub-menu__title').getAttribute('aria-expanded')
  if (expanded !== 'true') {
    await parent.locator('.el-sub-menu__title').click()
    await page.waitForTimeout(500)
  }
  const child = page.locator(`text=${childText}`)
  const visible = await child.isVisible().catch(() => false)
  if (!visible) {
    // 子项不可见时重试展开父菜单
    await parent.locator('.el-sub-menu__title').click()
    await page.waitForTimeout(500)
    await parent.locator('.el-sub-menu__title').click()
    await page.waitForTimeout(500)
  }
  await child.click()
  await page.waitForTimeout(1000)
}

/** 创建一个测试租户（在 租户管理 页面操作，返回租户名称） */
async function createTestTenant(page) {
  await navigateTo(page, '租户系统', '租户管理')
  await page.waitForTimeout(500)
  await page.click('button:has-text("新增租户")')
  const dialog = page.locator('.el-dialog')
  await expect(dialog).toBeVisible({ timeout: 5000 })

  const name = `测试租户_${Date.now()}`
  await dialog.locator('.el-form-item:has-text("租户名称") input').fill(name)
  await dialog.locator('.el-form-item:has-text("联系人") input').fill('测试')
  await dialog.locator('.el-form-item:has-text("联系电话") input').fill('13800138000')

  await dialog.locator('.el-select').click()
  await page.locator('.el-select-dropdown:visible .el-select-dropdown__item:has-text("免费版")').click()
  await page.waitForTimeout(300)

  await dialog.locator('button:has-text("确认")').click()

  // 等待凭证弹窗出现，然后按 Escape 关闭
  await expect(page.locator('.el-dialog:has-text("账号密码")')).toBeVisible({ timeout: 10000 })
  await page.keyboard.press('Escape')
  await page.waitForTimeout(500)
  await expect(page.locator('.el-dialog:has-text("账号密码")')).not.toBeVisible({ timeout: 3000 }).catch(() => {})
  await page.waitForTimeout(500)

  return name
}

test.describe('商户平台 - 套餐管理', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/login')
    await page.fill('input[placeholder="用户名"]', 'admin')
    await page.fill('input[placeholder="密码"]', 'admin123')
    await page.click('button:has-text("登 录")')
    await page.waitForURL(/dashboard/, { timeout: 10000 })
    await page.waitForTimeout(1500)
  })

  test('套餐列表显示', async ({ page }) => {
    await navigateTo(page, '租户系统', '套餐管理')
    await page.waitForSelector('button:has-text("编辑")', { timeout: 10000 })
    const count = await page.locator('button:has-text("编辑")').count()
    expect(count).toBeGreaterThan(0)
  })
})

test.describe('商户平台 - 系统设置', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/login')
    await page.fill('input[placeholder="用户名"]', 'admin')
    await page.fill('input[placeholder="密码"]', 'admin123')
    await page.click('button:has-text("登 录")')
    await page.waitForURL(/dashboard/, { timeout: 10000 })
    await page.waitForTimeout(1500)
  })

  test('系统设置显示客服联系方式', async ({ page }) => {
    await navigateTo(page, '系统管理', '系统设置')
    await page.waitForTimeout(1000)
    await expect(page.locator('text=客服电话')).toBeVisible()
    await expect(page.locator('text=客服微信')).toBeVisible()
  })
})

test.describe('商户平台 - 门店管理', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/login')
    await page.fill('input[placeholder="用户名"]', 'admin')
    await page.fill('input[placeholder="密码"]', 'admin123')
    await page.click('button:has-text("登 录")')
    await page.waitForURL(/dashboard/, { timeout: 10000 })
    await page.waitForTimeout(1500)
  })

  test('门店列表显示', async ({ page }) => {
    await navigateTo(page, '租户系统', '门店管理')
    await page.waitForSelector('button:has-text("新增门店")', { timeout: 10000 })
    const count = await page.locator('button:has-text("新增门店")').count()
    expect(count).toBeGreaterThan(0)
  })
})

test.describe('商户平台 - 租户用户管理', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/login')
    await page.fill('input[placeholder="用户名"]', 'admin')
    await page.fill('input[placeholder="密码"]', 'admin123')
    await page.click('button:has-text("登 录")')
    await page.waitForURL(/dashboard/, { timeout: 10000 })
    await page.waitForTimeout(1500)
  })

  test('租户用户列表显示', async ({ page }) => {
    await navigateTo(page, '租户系统', '租户用户管理')
    await page.waitForSelector('button:has-text("新增用户")', { timeout: 10000 })
    const count = await page.locator('button:has-text("新增用户")').count()
    expect(count).toBeGreaterThan(0)
  })

  test('重置密码功能', async ({ page }) => {
    // 先创建租户，确保有数据可操作
    await createTestTenant(page)

    // 导航到租户用户管理 - go directly to URL instead of menu for reliability
    await page.goto('/system/tenant-users')
    await page.waitForSelector('button:has-text("新增用户")', { timeout: 10000 })

    // 新增一个用户，使表格有数据行
    await page.click('button:has-text("新增用户")')
    const createDialog = page.locator('.el-dialog')
    await expect(createDialog).toBeVisible({ timeout: 5000 })

    // 选择所属租户（第一个）
    await createDialog.locator('.el-form-item:has-text("所属租户") .el-select').click()
    await page.locator('.el-select-dropdown:visible .el-select-dropdown__item').first().click()
    await page.waitForTimeout(300)

    // 填写表单
    const username = `testuser_${Date.now()}`
    await createDialog.locator('.el-form-item:has-text("用户名") input').fill(username)
    await createDialog.locator('.el-form-item:has-text("密码") input').fill('123456')
    await createDialog.locator('.el-form-item:has-text("姓名") input').fill('测试用户')

    // 提交创建
    await createDialog.locator('button:has-text("确认")').click()
    await page.waitForTimeout(1500)

    // 点击重置密码按钮（第一个）
    const resetBtn = page.locator('button:has-text("重置密码")').first()
    await expect(resetBtn).toBeVisible({ timeout: 5000 })
    await resetBtn.click()
    // 验证重置密码对话框打开
    await expect(page.locator('.el-dialog:has-text("重置密码")')).toBeVisible({ timeout: 5000 })
  })
})