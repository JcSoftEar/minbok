/**
 * 微信订阅消息工具
 * 封装 uni.requestSubscribeMessage，返回用户是否接受订阅
 */

/**
 * 订阅预约成功通知
 * @param tmplId 模板 ID
 * @returns Promise<boolean> 用户是否接受
 */
export function subscribeBookingSuccess(tmplId: string): Promise<boolean> {
  return subscribeMessage(tmplId)
}

/**
 * 订阅预约提醒通知
 * @param tmplId 模板 ID
 * @returns Promise<boolean> 用户是否接受
 */
export function subscribeBookingRemind(tmplId: string): Promise<boolean> {
  return subscribeMessage(tmplId)
}

function subscribeMessage(tmplId: string): Promise<boolean> {
  return new Promise((resolve) => {
    // #ifdef MP-WEIXIN
    uni.requestSubscribeMessage({
      tmplIds: [tmplId],
      success(res) {
        const result = res[tmplId]
        resolve(result === 'accept')
      },
      fail() {
        resolve(false)
      }
    })
    // #endif

    // #ifndef MP-WEIXIN
    // 非微信环境直接返回 true（H5 调试用）
    resolve(true)
    // #endif
  })
}