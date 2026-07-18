import { chromium } from '@playwright/test'
import * as fs from 'fs'
import * as path from 'path'

async function createTestTenant() {
  const browser = await chromium.launch()
  const page = await browser.newPage()

  try {
    // 商户平台登录
    await page.goto('http://localhost:7100/login')
    await page.fill('input[placeholder="用户名"]', 'admin')
    await page.fill('input[placeholder="密码"]', 'admin123')
    await page.click('button:has-text("登 录")')
    await page.waitForURL(/dashboard/)
    await page.waitForTimeout(1500)

    // 导航到租户管理
    const parentMenu = page.locator('.el-sub-menu:has(.el-sub-menu__title:has-text("租户系统"))')
    const expanded = await parentMenu.locator('.el-sub-menu__title').getAttribute('aria-expanded')
    if (expanded !== 'true') {
      await parentMenu.locator('.el-sub-menu__title').click()
      await page.waitForTimeout(500)
    }
    await page.locator('text=租户管理').click()
    await page.waitForTimeout(1000)

    // 点击新增租户
    await page.click('button:has-text("新增租户")')
    const dialog = page.locator('.el-dialog')
    await expect(dialog).toBeVisible({ timeout: 5000 })

    // 填写表单
    const name = `E2E测试_${Date.now()}`
    await dialog.locator('.el-form-item:has-text("租户名称") input').fill(name)
    await dialog.locator('.el-form-item:has-text("联系人") input').fill('测试人员')
    await dialog.locator('.el-form-item:has-text("联系电话") input').fill('13800138000')

    // 选择免费套餐
    await dialog.locator('.el-select').click()
    await page.locator('.el-select-dropdown:visible .el-select-dropdown__item:has-text("免费版")').click()
    await page.waitForTimeout(300)

    // 监听对话框事件以获取账号密码
    const credentialDialogVisible = Promise.race([
      page.waitForSelector('.el-dialog:has-text("账号密码")', { timeout: 15000 }),
      new Promise(resolve => setTimeout(resolve, 15000, null))
    ])

    // 提交
    await dialog.locator('button:has-text("确认")').click()

    // 等待凭证对话框
    const credDialog = await credentialDialogVisible
    if (credDialog) {
      // 获取账号密码
      const content = await credDialog.textContent()
      console.log('Tenant created!')

      // 截图保存
      await page.screenshot({ path: path.join(path.dirname(new URL(import.meta.url).pathname), 'tenant-created.png') })

      // 保存到文件
      const tenantInfo = {
        name,
        createdAt: new Date().toISOString()
      }

      // 尝试从对话框提取
      const text = await credDialog.textContent()
      const tenantCodeMatch = text.match(/租户编码[：:]\s*(\S+)/)
      const usernameMatch = text.match(/管理员账号[：:]\s*(\S+)/)
      const passwordMatch = text.match(/管理员密码[：:]\s*(\S+)/)

      if (usernameMatch && passwordMatch) {
        tenantInfo.tenantCode = tenantCodeMatch?.[1] || ''
        tenantInfo.username = usernameMatch[1]
        tenantInfo.password = passwordMatch[1]

        // 保存到文件
        fs.writeFileSync(
          path.join(path.dirname(new URL(import.meta.url).pathname), 'test-tenant.json'),
          JSON.stringify(tenantInfo, null, 2)
        )
        console.log('Test tenant credentials saved!', tenantInfo)
      }

      // 关闭对话框
      await page.keyboard.press('Escape')
    }

    await browser.close()
    return tenantInfo

  } catch (error) {
    await browser.close()
    console.error('Error creating tenant:', error)
    throw error
  }
}

createTestTenant()
