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

/** 创建一个测试租户，返回租户名称 */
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

  // 选择免费版套餐
  await dialog.locator('.el-select').click()
  await page.locator('.el-select-dropdown:visible .el-select-dropdown__item:has-text("免费版")').click()
  await page.waitForTimeout(300)

  // 提交
  await dialog.locator('button:has-text("确认")').click()

  // 等待凭证弹窗出现，然后按 Escape 关闭
  await expect(page.locator('.el-dialog:has-text("账号密码")')).toBeVisible({ timeout: 10000 })
  await page.keyboard.press('Escape')
  await page.waitForTimeout(500)
  // 确保弹窗已关闭
  await expect(page.locator('.el-dialog:has-text("账号密码")')).not.toBeVisible({ timeout: 3000 }).catch(() => {})
  await page.waitForTimeout(500)

  return name
}

test.describe('商户平台 - 租户管理', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/login')
    await page.fill('input[placeholder="用户名"]', 'admin')
    await page.fill('input[placeholder="密码"]', 'admin123')
    await page.click('button:has-text("登 录")')
    await page.waitForURL(/dashboard/, { timeout: 10000 })
    await page.waitForTimeout(1500)
  })

  test('左侧菜单导航到租户管理', async ({ page }) => {
    await navigateTo(page, '租户系统', '租户管理')
    await expect(page).toHaveURL(/tenants/, { timeout: 10000 })
    await expect(page.locator('button:has-text("新增租户")')).toBeVisible()
  })

  test('打开新增租户对话框', async ({ page }) => {
    await navigateTo(page, '租户系统', '租户管理')
    await page.waitForTimeout(1000)
    await page.click('button:has-text("新增租户")')
    const dialog = page.locator('.el-dialog')
    await expect(dialog).toBeVisible({ timeout: 5000 })
    await expect(dialog.locator('.el-tabs__item:has-text("基本信息")')).toBeVisible()
    await expect(dialog.locator('.el-tabs__item:has-text("功能配置")')).toBeVisible()
  })

  test('新增免费租户', async ({ page }) => {
    await navigateTo(page, '租户系统', '租户管理')
    await page.waitForTimeout(500)
    await page.click('button:has-text("新增租户")')
    const dialog = page.locator('.el-dialog')
    await expect(dialog).toBeVisible({ timeout: 5000 })

    // 填写基本信息
    const name = `测试租户_${Date.now()}`
    await dialog.locator('.el-form-item:has-text("租户名称") input').fill(name)
    await dialog.locator('.el-form-item:has-text("联系人") input').fill('测试')
    await dialog.locator('.el-form-item:has-text("联系电话") input').fill('13800138000')

    // 选择免费版套餐
    await dialog.locator('.el-select').click()
    await page.locator('.el-select-dropdown:visible .el-select-dropdown__item:has-text("免费版")').click()
    await page.waitForTimeout(300)

    // 提交（按钮文字为"确认"）
    await dialog.locator('button:has-text("确认")').click()

    // 验证创建成功弹窗含账号密码
    await expect(page.locator('.el-dialog:has-text("账号密码")')).toBeVisible({ timeout: 10000 })
    await expect(page.locator('.el-dialog button:has-text("复制")')).toBeVisible()
  })

  test('编辑租户功能配置', async ({ page }) => {
    // 先创建一个租户，确保表格有数据
    await createTestTenant(page)

    // 点击编辑按钮
    const editBtn = page.locator('button:has-text("编辑")').first()
    await expect(editBtn).toBeVisible({ timeout: 10000 })
    await editBtn.click()
    await page.waitForTimeout(500)
    // 找到编辑弹窗（排除凭证弹窗）
    const dialog = page.locator('.el-dialog:has-text("编辑租户")')
    await expect(dialog).toBeVisible({ timeout: 5000 })

    // 切换到功能配置 tab
    await dialog.locator('.el-tabs__item:has-text("功能配置")').click()
    await page.waitForTimeout(300)

    // 检查功能配置字段可见
    await expect(dialog.locator('text=排班')).toBeVisible()
    await expect(dialog.locator('text=报表')).toBeVisible()
    await expect(dialog.locator('text=员工上限')).toBeVisible()
    await expect(dialog.locator('text=门店上限')).toBeVisible()
  })
})