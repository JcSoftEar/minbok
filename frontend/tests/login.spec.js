import { test, expect } from '@playwright/test'

test.describe('商户平台 - 登录', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/login')
  })

  test('登录页正常显示', async ({ page }) => {
    await expect(page.locator('.brand-title')).toBeVisible()
    await expect(page.locator('input[placeholder="用户名"]')).toBeVisible()
    await expect(page.locator('input[placeholder="密码"]')).toBeVisible()
    await expect(page.locator('button:has-text("登 录")')).toBeVisible()
  })

  test('空用户名提示', async ({ page }) => {
    await page.click('button:has-text("登 录")')
    await expect(page.locator('.el-form-item__error:has-text("请输入用户名")')).toBeVisible()
  })

  test('空密码提示', async ({ page }) => {
    await page.fill('input[placeholder="用户名"]', 'admin')
    await page.click('button:has-text("登 录")')
    await expect(page.locator('.el-form-item__error:has-text("请输入密码")')).toBeVisible()
  })

  test('错误密码提示', async ({ page }) => {
    await page.fill('input[placeholder="用户名"]', 'admin')
    await page.fill('input[placeholder="密码"]', 'wrongpassword')
    await page.click('button:has-text("登 录")')
    await expect(page.locator('.el-message')).toBeVisible()
  })

  test('成功登录并跳转首页', async ({ page }) => {
    await page.fill('input[placeholder="用户名"]', 'admin')
    await page.fill('input[placeholder="密码"]', 'admin123')
    await page.click('button:has-text("登 录")')
    await expect(page).toHaveURL(/dashboard/, { timeout: 10000 })
  })
})