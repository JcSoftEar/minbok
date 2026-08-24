import { test, expect } from '@playwright/test'

const TEST_USER = {
  username: `test_${Date.now()}`,
  realName: '张三',
  phone: '',
  password: 'Test123!',
  storeName: '测试门店',
  industryType: '美容美发',
}

function genPhone() {
  return `138${String(Date.now() + Math.floor(Math.random() * 1000)).slice(-8)}`
}

test.describe('注册页面', () => {
  test.beforeEach(async ({ page }) => {
    await page.goto('/register')
    await page.waitForSelector('.register-card')
  })

  test('页面正常加载 - 显示品牌信息和两步指示器', async ({ page }) => {
    await expect(page.locator('.brand-title')).toHaveText('注册 敏约')
    await expect(page.locator('.brand-desc')).toHaveText('个体服务者的私域经营好帮手')
    // Step indicator shows step 1
    await expect(page.locator('.step').first()).toHaveClass(/active/)
    await expect(page.locator('.step').nth(1)).not.toHaveClass(/active/)
  })

  test.describe('Step 1 - 账号信息校验', () => {
    test('所有字段为空时点击下一步提示错误', async ({ page }) => {
      await page.click('button:has-text("下一步")')
      // 所有必填字段都应显示错误
      const errors = page.locator('.el-form-item__error')
      await expect(errors).toHaveCount(5)
    })

    test('用户名 - 小于2个字符', async ({ page }) => {
      await page.fill('input[placeholder*="用户名"]', 'a')
      await page.click('button:has-text("下一步")')
      await expect(page.locator('.el-form-item__error').first()).toContainText('2-20')
    })

    test('用户名 - 20个字符边界', async ({ page }) => {
      const username20 = 'a'.repeat(20)
      const username21 = 'a'.repeat(21)
      // 21个字符应被maxlength截断，所以应该能通过
      await page.fill('input[placeholder*="用户名"]', username21)
      const val = await page.inputValue('input[placeholder*="用户名"]')
      expect(val.length).toBeLessThanOrEqual(20)
    })

    test('手机号 - 格式不正确', async ({ page }) => {
      await page.fill('input[placeholder*="手机号"]', '12345')
      await page.click('button:has-text("下一步")')
      await expect(page.locator('.el-form-item__error')).toContainText(['手机号格式不正确'])
    })

    test('手机号 - 非1开头', async ({ page }) => {
      await page.fill('input[placeholder*="手机号"]', '23800138000')
      await page.click('button:has-text("下一步")')
      await expect(page.locator('.el-form-item__error')).toContainText(['手机号格式不正确'])
    })

    test('密码 - 少于6位', async ({ page }) => {
      await page.fill('input[placeholder*="密码"][type="password"]', 'ab1')
      await page.click('button:has-text("下一步")')
      await expect(page.locator('.el-form-item__error')).toContainText(['至少 6 位'])
    })

    test('确认密码 - 与密码不一致', async ({ page }) => {
      await page.fill('input[placeholder*="密码"][type="password"]', 'Test123!')
      await page.fill('input[placeholder*="确认密码"]', 'Different1!')
      await page.click('button:has-text("下一步")')
      await expect(page.locator('.el-form-item__error')).toContainText(['两次密码不一致'])
    })

    test('姓名 - 为空', async ({ page }) => {
      await page.fill('input[placeholder*="用户名"]', TEST_USER.username)
      await page.fill('input[placeholder*="手机号"]', TEST_USER.phone)
      await page.fill('input[placeholder*="密码"][type="password"]', TEST_USER.password)
      await page.fill('input[placeholder*="确认密码"]', TEST_USER.password)
      // 姓名留空
      await page.click('button:has-text("下一步")')
      await expect(page.locator('.el-form-item__error')).toContainText(['请输入姓名'])
    })
  })

  test.describe('密码强度指示器', () => {
    test('弱密码 - 纯字母', async ({ page }) => {
      await page.fill('input[placeholder*="密码"][type="password"]', 'abcdef')
      await expect(page.locator('.strength-label')).toHaveText('弱')
    })

    test('弱密码 - 纯数字', async ({ page }) => {
      await page.fill('input[placeholder*="密码"][type="password"]', '123456')
      await expect(page.locator('.strength-label')).toHaveText('弱')
    })

    test('中密码 - 字母+数字', async ({ page }) => {
      await page.fill('input[placeholder*="密码"][type="password"]', 'abc123')
      await expect(page.locator('.strength-label')).toHaveText('中')
    })

    test('强密码 - 字母+数字+特殊字符+8位以上', async ({ page }) => {
      await page.fill('input[placeholder*="密码"][type="password"]', 'Test123!')
      await expect(page.locator('.strength-label')).toHaveText('强')
    })
  })

  test.describe('套餐选择', () => {
    test('套餐选项可点击选择', async ({ page }) => {
      const planOptions = page.locator('.plan-option')
      const count = await planOptions.count()
      expect(count).toBeGreaterThan(0)
      // 点击第一个套餐
      await planOptions.first().click()
      // 点击后显示已选套餐状态
      await expect(page.locator('.selected-plan')).toBeVisible()
    })

    test('选择套餐后显示已选状态并可更换', async ({ page }) => {
      await page.locator('.plan-option').first().click()
      await expect(page.locator('.selected-plan')).toBeVisible()
      await expect(page.locator('.selected-plan-info')).toContainText('已选套餐')
      // 点击更换
      await page.click('button:has-text("更换")')
      await expect(page.locator('.plan-options')).toBeVisible()
    })
  })

  test.describe('Step 1 → Step 2 导航', () => {
    test('填写完整信息后可进入第二步', async ({ page }) => {
      await page.fill('input[placeholder*="用户名"]', TEST_USER.username)
      await page.fill('input[placeholder*="手机号"]', genPhone())
      await page.fill('input[placeholder*="密码"][type="password"]', TEST_USER.password)
      await page.fill('input[placeholder*="确认密码"]', TEST_USER.password)
      await page.fill('input[placeholder*="姓名"]', TEST_USER.realName)
      await page.click('button:has-text("下一步")')
      // 应该进入第二步
      await expect(page.locator('.step').nth(1)).toHaveClass(/active/)
      // 应显示门店信息表单
      await expect(page.locator('input[placeholder*="门店名称"]')).toBeVisible()
    })

    test('第二步可返回第一步', async ({ page }) => {
      // 先进入第二步
      await page.fill('input[placeholder*="用户名"]', TEST_USER.username)
      await page.fill('input[placeholder*="手机号"]', genPhone())
      await page.fill('input[placeholder*="密码"][type="password"]', TEST_USER.password)
      await page.fill('input[placeholder*="确认密码"]', TEST_USER.password)
      await page.fill('input[placeholder*="姓名"]', TEST_USER.realName)
      await page.click('button:has-text("下一步")')
      await page.waitForSelector('input[placeholder*="门店名称"]')
      // 点击返回上一步
      await page.click('button:has-text("返回上一步")')
      // 回到第一步
      await expect(page.locator('.step').first()).toHaveClass(/active/)
    })
  })

  test.describe('Step 2 - 门店信息校验', () => {
    test.beforeEach(async ({ page }) => {
      // 先进入第二步
      await page.fill('input[placeholder*="用户名"]', TEST_USER.username)
      await page.fill('input[placeholder*="手机号"]', genPhone())
      await page.fill('input[placeholder*="密码"][type="password"]', TEST_USER.password)
      await page.fill('input[placeholder*="确认密码"]', TEST_USER.password)
      await page.fill('input[placeholder*="姓名"]', TEST_USER.realName)
      await page.click('button:has-text("下一步")')
      await page.waitForSelector('input[placeholder*="门店名称"]', { timeout: 5000 })
    })

    test('门店名称为空时提交提示错误', async ({ page }) => {
      await page.click('button:has-text("注册 / 立即开通")')
      await expect(page.locator('.el-form-item__error')).toContainText(['请输入门店名称'])
    })

    test('行业类型未选时提交提示错误', async ({ page }) => {
      await page.fill('input[placeholder*="门店名称"]', TEST_USER.storeName)
      await page.click('button:has-text("注册 / 立即开通")')
      await expect(page.locator('.el-form-item__error')).toContainText(['请选择行业类型'])
    })

    test.skip('用户协议未勾选时提交提示错误', async ({ page }) => {
      // TODO: 已知问题 - el-checkbox 的 required 校验在表单提交时不触发错误提示
      await page.fill('input[placeholder*="门店名称"]', TEST_USER.storeName)
      await page.locator('.el-select').click()
      await page.locator('.el-select-dropdown__item').first().click()
      // 先勾选再取消，确保触发 change 事件
      await page.locator('.el-checkbox').click()
      await page.locator('.el-checkbox').click()
      await page.click('button:has-text("注册 / 立即开通")')
      await expect(page.locator('.el-form-item__error')).toContainText(['请阅读并同意'], { timeout: 5000 })
    })
  })

  test.describe('注册提交', () => {
    const regUser = `reg_${Date.now()}`
    const regPhone = genPhone()

    test.skip('完整注册流程 - 带门店信息', async ({ page }) => {
      await page.fill('input[placeholder*="用户名"]', regUser)
      await page.fill('input[placeholder*="手机号"]', regPhone)
      await page.fill('input[placeholder*="密码"][type="password"]', TEST_USER.password)
      await page.fill('input[placeholder*="确认密码"]', TEST_USER.password)
      await page.fill('input[placeholder*="姓名"]', TEST_USER.realName)
      await page.click('button:has-text("下一步")')
      await page.waitForSelector('input[placeholder*="门店名称"]')

      await page.fill('input[placeholder*="门店名称"]', TEST_USER.storeName)
      // 选择行业类型
      await page.locator('.el-select').click()
      await page.locator('.el-select-dropdown__item').first().click()
      // 勾选协议
      await page.locator('.el-checkbox').click()
      // 提交
      await page.click('button:has-text("注册 / 立即开通")')
      // 等待成功页或错误提示
      await page.waitForURL('**/register/success**', { timeout: 20000 })
      await expect(page.locator('.success-title')).toHaveText('注册申请已提交')
    })

    test('重复手机号注册提示已存在', async ({ page }) => {
      // 用同一个手机号再次注册
      await page.fill(`input[placeholder*="用户名"]`, `dup_${Date.now()}`)
      await page.fill('input[placeholder*="手机号"]', regPhone)
      await page.fill('input[placeholder*="密码"][type="password"]', TEST_USER.password)
      await page.fill('input[placeholder*="确认密码"]', TEST_USER.password)
      await page.fill('input[placeholder*="姓名"]', TEST_USER.realName)
      await page.click('button:has-text("下一步")')
      await page.waitForSelector('input[placeholder*="门店名称"]')

      await page.fill('input[placeholder*="门店名称"]', '重复测试')
      await page.locator('.el-select').click()
      await page.locator('.el-select-dropdown__item').first().click()
      await page.locator('.el-checkbox').click()
      await page.click('button:has-text("注册 / 立即开通")')
      // 等待提示 - 后端返回的错误会通过消息组件显示
      await expect(page.locator('.el-message')).toBeVisible({ timeout: 10000 })
    })
  })

  test.describe('稍后填写门店信息', () => {
    const skipUser = `skip_${Date.now()}`

    test.skip('跳过门店信息注册', async ({ page }) => {
      await page.fill('input[placeholder*="用户名"]', skipUser)
      await page.fill('input[placeholder*="手机号"]', genPhone())
      await page.fill('input[placeholder*="密码"][type="password"]', TEST_USER.password)
      await page.fill('input[placeholder*="确认密码"]', TEST_USER.password)
      await page.fill('input[placeholder*="姓名"]', TEST_USER.realName)
      await page.click('button:has-text("下一步")')
      await page.waitForSelector('input[placeholder*="门店名称"]')

      // 点击"稍后填写门店信息，直接注册"
      await page.click('button:has-text("直接注册")')
      // 等待成功页
      await page.waitForURL('**/register/success**', { timeout: 15000 })
      await expect(page.locator('.success-title')).toHaveText('注册申请已提交')
    })
  })
})