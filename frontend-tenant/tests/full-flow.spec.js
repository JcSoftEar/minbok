import { test, expect } from '@playwright/test'

let testTenant = null

// 步骤 1：通过商户平台创建测试租户并获取账号密码
test.describe.serial('完整流程测试', () => {
  test('1. 通过商户平台创建测试租户并获取账号密码', async ({ browser }) => {
    const merchantPage = await browser.newPage({ baseURL: 'http://localhost:7100' })

    // 商户平台登录
    await merchantPage.goto('/login')
    await merchantPage.fill('input[placeholder="用户名"]', 'admin')
    await merchantPage.fill('input[placeholder="密码"]', 'admin123')
    await merchantPage.click('button:has-text("登 录")')
    await merchantPage.waitForURL(/dashboard/)
    await merchantPage.waitForTimeout(1500)

    // 导航到租户管理
    const parentMenu = merchantPage.locator('.el-sub-menu:has(.el-sub-menu__title:has-text("租户系统"))')
    const expanded = await parentMenu.locator('.el-sub-menu__title').getAttribute('aria-expanded')
    if (expanded !== 'true') {
      await parentMenu.locator('.el-sub-menu__title').click()
      await merchantPage.waitForTimeout(500)
    }
    await merchantPage.locator('text=租户管理').click()
    await merchantPage.waitForTimeout(1000)

    // 点击新增租户
    await merchantPage.click('button:has-text("新增租户")')
    const dialog = merchantPage.locator('.el-dialog')
    await expect(dialog).toBeVisible({ timeout: 5000 })

    // 填写表单
    const name = `E2E完整测试_${Date.now()}`
    await dialog.locator('.el-form-item:has-text("租户名称") input').fill(name)
    await dialog.locator('.el-form-item:has-text("联系人") input').fill('测试人员')
    await dialog.locator('.el-form-item:has-text("联系电话") input').fill('13800138000')

    // 选择免费套餐
    await dialog.locator('.el-select').click()
    await merchantPage.locator('.el-select-dropdown:visible .el-select-dropdown__item:has-text("免费版")').click()
    await merchantPage.waitForTimeout(300)

    // 提交
    await dialog.locator('button:has-text("确认")').click()

    // 等待凭证对话框
    await expect(merchantPage.locator('.el-dialog:has-text("账号密码")')).toBeVisible({ timeout: 15000 })
    const credDialog = merchantPage.locator('.el-dialog:has-text("账号密码")')

    // 截图保存凭证
    await merchantPage.screenshot({ path: 'test-results/tenant-created.png' })

    // 提取账号密码 - 使用正则表达式
    await merchantPage.waitForTimeout(1000)
    const allText = await credDialog.textContent()
    console.log('Dialog content:', allText.substring(0, 500))

    // 使用正则表达式提取 - 更可靠
    const tenantCodeMatch = allText.match(/租户编码\s*[:：]?\s*(\w+)/)
    const usernameMatch = allText.match(/管理员账号\s*[:：]?\s*([\w@]+)/)
    const passwordMatch = allText.match(/管理员密码\s*[:：]?\s*([\w]+)/)

    const tenantCode = tenantCodeMatch ? tenantCodeMatch[1] : null
    const username = usernameMatch ? usernameMatch[1] : null
    const password = passwordMatch ? passwordMatch[1] : null

    testTenant = { name, username, password, tenantCode }
    console.log('===== Test tenant info =====')
    console.log('Name:', name)
    console.log('Tenant code:', tenantCode)
    console.log('Username:', username)
    console.log('Password:', password)
    console.log('============================')

    // 关闭对话框
    await merchantPage.keyboard.press('Escape')
    await merchantPage.waitForTimeout(500)

    await merchantPage.close()

    // 验证我们拿到了账号密码
    expect(username).toBeTruthy()
    expect(password).toBeTruthy()
  })

  test('2. 租户平台 - 登录并查看首页', async ({ page }) => {
    test.skip(!testTenant?.username || !testTenant?.password, 'No test tenant credentials')

    // 租户平台登录
    await page.goto('/login')
    await page.fill('input[placeholder="用户名"]', testTenant.username)
    await page.fill('input[placeholder="密码"]', testTenant.password)
    await page.click('button:has-text("登 录")')
    await page.waitForURL(/dashboard/, { timeout: 15000 })
    await page.waitForTimeout(1500)

    await expect(page.locator('text=首页')).toBeVisible()
    await expect(page).toHaveURL(/dashboard/)
  })

  test('3. 租户平台 - 门店管理 - 新增门店', async ({ page }) => {
    test.skip(!testTenant?.username || !testTenant?.password, 'No test tenant credentials')

    // 登录
    await page.goto('/login')
    await page.fill('input[placeholder="用户名"]', testTenant.username)
    await page.fill('input[placeholder="密码"]', testTenant.password)
    await page.click('button:has-text("登 录")')
    await page.waitForURL(/dashboard/, { timeout: 15000 })
    await page.waitForTimeout(1500)

    // 直接导航到门店管理
    await page.goto('/tenant/stores')
    await page.waitForTimeout(1000)

    // 检查页面
    await expect(page.locator('button:has-text("新增门店")')).toBeVisible()

    // 新增门店
    await page.click('button:has-text("新增门店")')
    const dialog = page.locator('.el-dialog')
    await expect(dialog).toBeVisible()

    // 填写表单
    await dialog.locator('.el-form-item:has-text("门店名称") input').fill('主门店')
    await dialog.locator('.el-form-item:has-text("联系人") input').fill('店长')
    await dialog.locator('.el-form-item:has-text("联系电话") input').fill('13800138001')
    await dialog.locator('.el-form-item:has-text("地址") textarea').fill('测试街道1号')
    await dialog.locator('.el-form-item:has-text("营业时间") input').fill('09:00-21:00')

    // 提交
    await dialog.locator('button:has-text("确认")').click()
    await page.waitForTimeout(1000)

    // 检查成功提示
    await expect(page.locator('.el-message:has-text("新增成功")')).toBeVisible()
  })

  test('4. 租户平台 - 服务分类管理 - 新增分类', async ({ page }) => {
    test.skip(!testTenant?.username || !testTenant?.password, 'No test tenant credentials')

    // 登录
    await page.goto('/login')
    await page.fill('input[placeholder="用户名"]', testTenant.username)
    await page.fill('input[placeholder="密码"]', testTenant.password)
    await page.click('button:has-text("登 录")')
    await page.waitForURL(/dashboard/, { timeout: 15000 })
    await page.waitForTimeout(1500)

    // 直接导航到服务分类
    await page.goto('/tenant/services/categories')
    await page.waitForTimeout(1000)

    // 检查页面
    await expect(page.locator('button:has-text("新增分类")')).toBeVisible()

    // 新增分类
    await page.click('button:has-text("新增分类")')
    const dialog = page.locator('.el-dialog')
    await expect(dialog).toBeVisible()

    // 填写表单
    await dialog.locator('.el-form-item:has-text("分类名称") input').fill('剪发服务')
    await dialog.locator('.el-form-item:has-text("排序") input').fill('1')

    // 提交
    await dialog.locator('button:has-text("确认")').click()
    await page.waitForTimeout(1000)

    // 检查成功提示
    await expect(page.locator('.el-message:has-text("新增成功")')).toBeVisible()
  })

  test('5. 租户平台 - 角色管理 - 检查系统角色', async ({ page }) => {
    test.skip(!testTenant?.username || !testTenant?.password, 'No test tenant credentials')

    // 登录
    await page.goto('/login')
    await page.fill('input[placeholder="用户名"]', testTenant.username)
    await page.fill('input[placeholder="密码"]', testTenant.password)
    await page.click('button:has-text("登 录")')
    await page.waitForURL(/dashboard/, { timeout: 15000 })
    await page.waitForTimeout(1500)

    // 直接导航到角色管理
    await page.goto('/tenant/roles')
    await page.waitForTimeout(1000)

    // 检查店长角色存在
    await expect(page.locator('text=店长').first()).toBeVisible()
    await expect(page.locator('.el-tag:has-text("系统")').first()).toBeVisible()
  })

  test('6. 租户平台 - 预约管理 - 查看页面', async ({ page }) => {
    test.skip(!testTenant?.username || !testTenant?.password, 'No test tenant credentials')

    // 登录
    await page.goto('/login')
    await page.fill('input[placeholder="用户名"]', testTenant.username)
    await page.fill('input[placeholder="密码"]', testTenant.password)
    await page.click('button:has-text("登 录")')
    await page.waitForURL(/dashboard/, { timeout: 15000 })
    await page.waitForTimeout(1500)

    // 直接导航到预约管理
    await page.goto('/tenant/reservations')
    await page.waitForTimeout(1000)

    // 检查页面
    await expect(page.locator('button:has-text("新增预约")')).toBeVisible()
  })

  test('7. 租户平台 - 客户管理 - 查看页面', async ({ page }) => {
    test.skip(!testTenant?.username || !testTenant?.password, 'No test tenant credentials')

    // 登录
    await page.goto('/login')
    await page.fill('input[placeholder="用户名"]', testTenant.username)
    await page.fill('input[placeholder="密码"]', testTenant.password)
    await page.click('button:has-text("登 录")')
    await page.waitForURL(/dashboard/, { timeout: 15000 })
    await page.waitForTimeout(1500)

    // 直接导航到客户管理
    await page.goto('/tenant/customers')
    await page.waitForTimeout(1000)

    // 检查页面
    await expect(page.locator('text=客户')).toBeVisible()
  })

  test('8. 租户平台 - 租户设置 - 查看页面', async ({ page }) => {
    test.skip(!testTenant?.username || !testTenant?.password, 'No test tenant credentials')

    // 登录
    await page.goto('/login')
    await page.fill('input[placeholder="用户名"]', testTenant.username)
    await page.fill('input[placeholder="密码"]', testTenant.password)
    await page.click('button:has-text("登 录")')
    await page.waitForURL(/dashboard/, { timeout: 15000 })
    await page.waitForTimeout(1500)

    // 直接导航到租户设置
    await page.goto('/tenant/settings')
    await page.waitForTimeout(1000)

    // 检查页面
    await expect(page.locator('button:has-text("保存")')).toBeVisible()
  })
})

test.describe('租户平台基本验证（不依赖新创建的租户）', () => {
  test('租户平台登录页正常显示', async ({ page }) => {
    await page.goto('/login')
    await expect(page.locator('.brand-title')).toBeVisible()
    await expect(page.locator('input[placeholder="用户名"]')).toBeVisible()
    await expect(page.locator('input[placeholder="密码"]')).toBeVisible()
    await expect(page.locator('button:has-text("登 录")')).toBeVisible()
  })
})
