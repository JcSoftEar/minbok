# Minbok 门店预约SaaS 完整版数据库设计
本设计完全适配 **多租户+多门店** 架构、「标准五档套餐+单租户个性化配置覆写」的运营规则，贴合现有 MinBok 技术栈（**.NET 8 + EF Core 8**），采用「共享数据库共享表 + tenant_id 全局隔离」方案，按MVP迭代优先级分模块设计，可直接用于建表开发。

---

## 一、设计总原则
### 1. 双层配置规则（核心定制需求）
采用「**标准套餐模板为底座 + 单租户独立配置覆写**」的架构，规则如下：

+ 优先级：**租户个性化配置 > 所属套餐模板配置**
+ 租户未单独调整的字段，自动继承对应标准套餐的默认值，无需重复配置
+ 运营手动调整租户配置后，标记为自定义状态，后续套餐模板升级不会覆盖其个性化设置
+ 完美适配大客户定制、活动赠送、增值服务单独开通等灵活运营场景

### 2. 多租户&多门店隔离规范
+ 所有**业务表**强制携带 `tenant_id`（租户ID），通过 **EF Core Global Query Filter** 自动拼接查询条件，从框架层面杜绝数据串号
+ 所有门店关联业务表携带 `store_id`（门店ID），配合数据范围权限实现「总部看全量、门店仅看本店」的隔离逻辑
+ 平台级系统表（套餐模板、平台管理员、现有 MinBok RBAC 表）无 `tenant_id`，属于SaaS平台全局配置

### 3. 通用字段规范
所有**业务表**均包含以下审计字段，现有平台系统表沿用各自现有结构：

| 字段名 | 数据类型 | 说明 |
| :--- | :--- | :--- |
| `id` | bigint | 主键，采用雪花ID，适配后续分库分表 |
| `create_time` | datetime | 创建时间 |
| `update_time` | datetime | 更新时间 |
| `create_user_id` | bigint | 创建人ID |
| `update_user_id` | bigint | 更新人ID |
| `is_deleted` | bit | 软删除标记，默认0=未删除，全局过滤不物理删除 |

> 现有 MinBok 底座表暂不添加 `create_user_id` / `update_user_id` 字段，保持向后兼容。新建 SaaS 业务表按此规范完整实现。

### 4. 索引设计原则
+ 所有业务表默认建立 `tenant_id + is_deleted` 联合索引，作为多租户查询的基础索引
+ 高频查询场景单独建联合索引，核心防冲突场景用条件唯一索引兜底
+ 避免过度建索引，兼顾查询性能与写入效率

### 5. 现有平台底座表示意
以下为 MinBok 现有平台系统表，**直接复用**，本设计不重复定义：

| 表名 | 说明 | 是否新增字段 |
| :--- | :--- | :--- |
| `sys_user` | 平台管理员账号（RBAC用户） | 否，保持现有结构 |
| `sys_role` | 平台角色 | 否 |
| `sys_permission` | 平台权限标识 | 否 |
| `sys_user_role` | 用户角色关联 | 否 |
| `sys_role_permission` | 角色权限关联 | 否 |
| `sys_operation_log` | 操作日志 | 否 |
| `sys_exception_log` | 异常日志 | 否 |
| `sys_config` | 系统全局配置 | 否 |

### 6. 表前缀约定
| 前缀 | 范围 | 说明 |
| :--- | :--- | :--- |
| `sys_` | 平台基础 + SaaS 系统表 | 现有平台底座 + 新增的租户/套餐/门店等系统表 |
| `biz_` | SaaS 业务表 | 预约、服务、会员、卡项等业务相关表 |

---

## 二、分模块完整表结构

### 模块1：系统基础底座（P0 · 上线必备）
SaaS平台核心底层，支撑租户、套餐、账号、门店的基础管理，包含租户个性化配置能力。

#### 1.1 租户套餐模板表 `sys_tenant_package`（平台级，无tenant_id）
五档标准套餐的配置模板，所有规则配置化，无需硬编码。

| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `package_name` | varchar(50) | 是 | 套餐名称：免费版/入门版/通用版/经营版/旗舰版 |
| `price_year` | decimal(10,2) | 是 | 年费价格，单位元 |
| `month_order_limit` | int | 是 | 月预约单上限，0=无限制（免费版设为80） |
| `staff_limit` | int | 是 | 员工账号上限，0=无限制（免费版3，99元档8） |
| `store_limit` | int | 是 | 门店数量上限（免费/99/199/399=1，599元档=5） |
| `has_schedule` | bit | 是 | 是否支持高级排班 |
| `has_member` | bit | 是 | 是否支持会员管理 |
| `has_card` | bit | 是 | 是否支持次卡/储值卡 |
| `has_marketing` | bit | 是 | 是否支持营销工具 |
| `has_report` | bit | 是 | 是否支持高级报表 |
| `has_multi_store` | bit | 是 | 是否支持多门店连锁 |
| `sms_gift_count` | int | 是 | 开通赠送短信条数 |
| `sort` | int | 否 | 排序号 |
| `status` | bit | 是 | 状态：1启用 0停用 |
| 通用审计字段 | - | - | 同上 |


#### 1.2 租户信息表 `sys_tenant_info`
入驻商家核心信息，包含独立配置覆写字段，是所有业务数据的顶层隔离依据。

| 字段名 | 数据类型 | 必填 | 默认值 | 说明 |
| :--- | :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | - | 租户ID（主键，所有业务表关联） |
| `tenant_name` | varchar(100) | 是 | - | 商家/企业名称 |
| `contact_name` | varchar(50) | 是 | - | 联系人 |
| `contact_phone` | varchar(20) | 是 | - | 联系手机号 |
| `package_id` | bigint | 是 | - | 所属基础套餐ID（默认配置模板） |
| `package_expire_time` | datetime | 是 | - | 套餐到期时间 |
| `industry_type` | tinyint | 是 | - | 行业类型：1美业 2健身瑜伽 3教培 4理疗 5场馆 6家政 |
| `is_custom_config` | bit | 是 | 0 | 是否为自定义配置：0=继承套餐模板 1=已单独调整 |
| `month_order_limit` | int | 是 | 0 | 月预约单上限，0=继承套餐配置，非0为自定义值 |
| `staff_limit` | int | 是 | 0 | 员工账号上限，0=继承套餐配置，非0为自定义值 |
| `store_limit` | int | 是 | 0 | 门店数量上限，0=继承套餐配置，非0为自定义值 |
| `sms_balance` | int | 是 | 0 | 短信剩余条数，独立账户可单独充值/赠送 |
| `has_schedule` | bit | 是 | 0 | 排班功能：0=继承套餐 1=强制开启 |
| `has_member` | bit | 是 | 0 | 会员功能：0=继承套餐 1=强制开启 |
| `has_card` | bit | 是 | 0 | 卡项功能：0=继承套餐 1=强制开启 |
| `has_marketing` | bit | 是 | 0 | 营销工具：0=继承套餐 1=强制开启 |
| `has_report` | bit | 是 | 0 | 高级报表：0=继承套餐 1=强制开启 |
| `has_multi_store` | bit | 是 | 0 | 多门店功能：0=继承套餐 1=强制开启 |
| `status` | tinyint | 是 | 1 | 状态：1正常 2过期 3停用 |
| 通用审计字段 | - | - | - | 同上 |
| _索引：_`contact_phone`_ 唯一索引，_`status`_ 普通索引_ |  |  |  |  |


#### 1.3 租户配置变更日志表 `sys_tenant_package_log`
所有租户套餐、配额、功能调整全程留痕，支持运营追溯、财务对账。

| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 对应租户ID |
| `operator_id` | bigint | 是 | 操作人ID（平台管理员） |
| `operator_name` | varchar(50) | 是 | 操作人姓名（冗余方便查询） |
| `change_type` | tinyint | 是 | 变更类型：1套餐升降级 2配额调整 3功能开关调整 4套餐延期 5短信充值 |
| `before_content` | text | 是 | 变更前配置快照（JSON格式） |
| `after_content` | text | 是 | 变更后配置快照（JSON格式） |
| `change_reason` | varchar(255) | 否 | 变更原因 |
| `create_time` | datetime | 是 | 操作时间 |


#### 1.4 平台管理员用户表 `sys_user`（现有 MinBok 表，结构不变）
SaaS 平台管理员账号体系，维持现有 RBAC 结构不变，不参与多租户隔离。

| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键（雪花ID，现有数据迁移） |
| `username` | varchar(50) | 是 | 登录用户名（唯一） |
| `password` | varchar(100) | 是 | 密码（BCrypt 加密） |
| `nickname` | varchar(50) | 是 | 昵称 |
| `email` | varchar(100) | 否 | 邮箱 |
| `phone` | varchar(20) | 否 | 手机号 |
| `status` | tinyint | 是 | 状态：0禁用 1正常 |
| `is_deleted` | tinyint | 是 | 软删除：0否 1是 |
| `login_fail_count` | int | 是 | 登录失败次数 |
| `lockout_end_time` | datetime | 否 | 锁定结束时间 |
| `create_time` | datetime | 是 | 创建时间 |
| `update_time` | datetime | 否 | 更新时间 |

关联表 `sys_role`、`sys_permission`、`sys_user_role`、`sys_role_permission` 结构均不变。


#### 1.5 商家员工账号表 `sys_tenant_user`（新增）
SaaS 商家侧员工统一账号，与平台管理员 `sys_user` 分开，按租户隔离。所有商家管理员、门店员工通过此表登录。

| 字段名 | 数据类型 | 必填 | 默认值 | 说明 |
| :--- | :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | - | 主键 |
| `tenant_id` | bigint | 是 | - | 所属租户ID |
| `store_id` | bigint | 否 | - | 所属门店ID，总部管理员为空 |
| `username` | varchar(50) | 是 | - | 登录账号（租户内唯一） |
| `password_hash` | varchar(255) | 是 | - | 密码哈希（BCrypt） |
| `real_name` | varchar(50) | 是 | - | 真实姓名 |
| `phone` | varchar(20) | 否 | - | 手机号 |
| `user_type` | tinyint | 是 | - | 角色类型：1商家总部管理员 2门店店长 3普通员工 |
| `data_scope` | tinyint | 是 | 2 | 数据范围：1全部 2仅本店 3仅个人 |
| `status` | bit | 是 | 1 | 状态：1正常 0禁用 |
| 通用审计字段 | - | - | - | 同上 |
| _索引：_`tenant_id + username`_ 唯一索引_ |  |  |  |  |

> `sys_tenant_user` 与员工/技师资料 `biz_staff_info` 通过 `sys_user_id` 字段关联，各自独立管理。


#### 1.6 门店信息表 `sys_store_info`
单租户下的多门店数据，所有业务资源、订单均归属到具体门店。

| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 门店ID |
| `tenant_id` | bigint | 是 | 所属租户ID |
| `store_name` | varchar(100) | 是 | 门店名称 |
| `address` | varchar(255) | 是 | 门店地址 |
| `phone` | varchar(20) | 否 | 门店电话 |
| `business_start_time` | time | 是 | 每日营业开始时间 |
| `business_end_time` | time | 是 | 每日营业结束时间 |
| `rest_start_time` | time | 否 | 午休开始时间 |
| `rest_end_time` | time | 否 | 午休结束时间 |
| `holiday_close` | bit | 是 | 节假日是否休业，默认0 |
| `longitude` | decimal(10,6) | 否 | 经度（上门服务场景用） |
| `latitude` | decimal(10,6) | 否 | 纬度 |
| `status` | bit | 是 | 状态：1营业 0停业 |
| 通用审计字段 | - | - | 同上 |
| _索引：_`tenant_id + status`_ 联合索引_ |  |  |  |


---

### 模块2：预约资源配置模块（P0 · 预约引擎前置）
服务项目、员工、场地、排班等预约资源配置，是预约引擎的计算依据。

#### 2.1 服务分类表 `biz_service_category`
| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `store_id` | bigint | 是 | 门店ID |
| `category_name` | varchar(50) | 是 | 分类名称 |
| `sort` | int | 否 | 排序号 |
| `status` | bit | 是 | 状态：1启用 0停用 |
| 通用审计字段 | - | - | 同上 |


#### 2.2 服务项目表 `biz_service_item`
预约的核心标的，定义服务时长、价格、可预约人数等核心参数。

| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `store_id` | bigint | 是 | 门店ID |
| `category_id` | bigint | 是 | 所属分类ID |
| `service_name` | varchar(100) | 是 | 服务名称 |
| `service_desc` | varchar(500) | 否 | 服务介绍 |
| `cover_img` | varchar(255) | 否 | 服务封面图 |
| `duration` | int | 是 | 服务时长，单位分钟 |
| `buffer_time` | int | 是 | 服务后缓冲时间，单位分钟（打扫/准备，默认0） |
| `price` | decimal(10,2) | 是 | 服务价格 |
| `deposit_amount` | decimal(10,2) | 否 | 预约定金金额，0=无需定金 |
| `max_people` | int | 是 | 单时段最大可预约人数（1=1对1服务，>1=团课/多人服务） |
| `need_staff` | bit | 是 | 是否需要绑定员工/技师 |
| `need_venue` | bit | 是 | 是否需要绑定场地 |
| `cancel_limit_hour` | int | 是 | 最晚取消时限，单位小时 |
| `sort` | int | 否 | 排序号 |
| `status` | bit | 是 | 状态：1上架 0下架 |
| 通用审计字段 | - | - | 同上 |
| _索引：_`tenant_id + store_id + status`_ 联合索引_ |  |  |  |


#### 2.3 员工/技师资料表 `biz_staff_info`
单人服务核心资源，支持绑定可服务项目。与 `sys_tenant_user` 通过 `sys_user_id` 关联。

| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `store_id` | bigint | 是 | 门店ID |
| `sys_user_id` | bigint | 否 | 关联商家员工账号ID（用于登录核销） |
| `staff_name` | varchar(50) | 是 | 员工/技师姓名 |
| `avatar` | varchar(255) | 否 | 头像 |
| `phone` | varchar(20) | 否 | 手机号 |
| `position` | varchar(50) | 否 | 职位/职称 |
| `commission_rate` | decimal(5,2) | 否 | 提成比例，%（599档用） |
| `sort` | int | 否 | 排序号 |
| `status` | bit | 是 | 状态：1在职 0离职 |
| 通用审计字段 | - | - | 同上 |


#### 2.4 服务-资源关联表 `biz_service_resource_relation`
服务与员工、场地的多对多绑定关系，预约时自动匹配可用资源。

| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `service_id` | bigint | 是 | 服务项目ID |
| `resource_type` | tinyint | 是 | 资源类型：1员工/技师 2场地 |
| `resource_id` | bigint | 是 | 资源ID（员工ID/场地ID） |
| 通用审计字段 | - | - | 同上 |
| _索引：_`tenant_id + service_id + resource_type`_ 联合索引_ |  |  |  |


#### 2.5 员工排班表 `biz_staff_schedule`（199元档及以上）
员工每日排班数据，是计算可用时段的核心依据。

| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `store_id` | bigint | 是 | 门店ID |
| `staff_id` | bigint | 是 | 员工ID |
| `schedule_date` | date | 是 | 排班日期 |
| `work_start_time` | time | 是 | 上班时间 |
| `work_end_time` | time | 是 | 下班时间 |
| `is_rest` | bit | 是 | 是否休息：0上班 1休息 |
| `remark` | varchar(255) | 否 | 排班备注 |
| 通用审计字段 | - | - | 同上 |
| _索引：_`tenant_id + staff_id + schedule_date`_ 唯一索引_ |  |  |  |


---

### 模块3：C端客户模块（P0 · 上线必备）
#### 3.1 客户信息表 `biz_customer`
到店预约的C端用户，微信授权登录，关联会员、预约、卡项数据。

| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `store_id` | bigint | 是 | 归属门店ID |
| `openid` | varchar(100) | 是 | 微信小程序openid |
| `unionid` | varchar(100) | 否 | 微信unionid |
| `nickname` | varchar(100) | 否 | 微信昵称 |
| `avatar` | varchar(255) | 否 | 头像 |
| `phone` | varchar(20) | 否 | 手机号（授权后填充） |
| `real_name` | varchar(50) | 否 | 真实姓名 |
| `is_member` | bit | 是 | 是否会员，默认0 |
| `member_level_id` | bigint | 否 | 会员等级ID |
| `points` | int | 是 | 积分余额，默认0 |
| `absent_count` | int | 是 | 累计爽约次数，默认0 |
| `in_blacklist` | bit | 是 | 是否在预约黑名单，默认0 |
| `last_reserve_time` | datetime | 否 | 最近预约时间 |
| 通用审计字段 | - | - | 同上 |
| _索引：_`tenant_id + openid`_ 唯一索引_ |  |  |  |


---

### 模块4：核心预约引擎模块（P0 · 系统灵魂）
#### 4.1 预约订单主表 `biz_reservation_order`
预约全生命周期的核心载体，所有状态流转、资源占用均围绕该表。

| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `store_id` | bigint | 是 | 门店ID |
| `order_no` | varchar(32) | 是 | 预约订单号，全局唯一 |
| `customer_id` | bigint | 是 | 客户ID |
| `service_id` | bigint | 是 | 服务项目ID |
| `service_name` | varchar(100) | 是 | 服务名称快照 |
| `service_duration` | int | 是 | 服务时长快照，单位分钟 |
| `reserve_start_time` | datetime | 是 | 预约开始时间 |
| `reserve_end_time` | datetime | 是 | 预约结束时间 |
| `staff_id` | bigint | 否 | 指定服务的员工ID |
| `total_amount` | decimal(10,2) | 是 | 订单总金额 |
| `deposit_amount` | decimal(10,2) | 是 | 定金金额 |
| `discount_amount` | decimal(10,2) | 是 | 优惠金额 |
| `pay_amount` | decimal(10,2) | 是 | 实付金额 |
| `pay_status` | tinyint | 是 | 支付状态：0未支付 1已支付 2已退款 |
| `order_status` | tinyint | 是 | 订单状态：1待支付 2已确认 3已核销 4已取消 5已爽约 6已退款 |
| `remark` | varchar(500) | 否 | 客户预约备注 |
| `verify_user_id` | bigint | 否 | 核销人ID |
| `verify_time` | datetime | 否 | 核销时间 |
| `cancel_user_id` | bigint | 否 | 取消操作人ID |
| `cancel_time` | datetime | 否 | 取消时间 |
| `cancel_reason` | varchar(255) | 否 | 取消原因 |
| `coupon_id` | bigint | 否 | 使用的优惠券ID |
| `card_id` | bigint | 否 | 抵扣的用户卡ID |
| 通用审计字段 | - | - | 同上 |
| _核心索引：_   _1. _`order_no`_ 全局唯一索引_   _2. _`tenant_id + store_id + reserve_start_time + order_status`_ 联合索引（高频查询）_ |  |  |  |


#### 4.2 预约资源占用表 `biz_reservation_resource`
预约订单占用的资源明细，支持单订单占用多资源（如技师+理疗室），是防超卖的核心校验表。

| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `order_id` | bigint | 是 | 预约订单ID |
| `resource_type` | tinyint | 是 | 资源类型：1员工/技师 2场地 |
| `resource_id` | bigint | 是 | 资源ID |
| `occupy_start_time` | datetime | 是 | 占用开始时间（含缓冲时间） |
| `occupy_end_time` | datetime | 是 | 占用结束时间 |
| 通用审计字段 | - | - | 同上 |
| _防超卖兜底：_  _针对1对1/场地资源，建立条件唯一索引_`uk_resource_slot`_：_`tenant_id + resource_type + resource_id + occupy_start_time + occupy_end_time`_，过滤条件 _`is_deleted = 0`_，未删除的同时段资源不可重复插入，从数据库层杜绝超卖_ |  |  |  |


---

### 模块5：支付流水模块（P0 · 上线必备）
#### 5.1 支付记录表 `biz_payment_log`
微信支付全链路记录，回调更新订单状态。

| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `order_id` | bigint | 是 | 关联订单ID |
| `pay_no` | varchar(32) | 是 | 平台支付单号 |
| `transaction_id` | varchar(64) | 否 | 微信支付交易号 |
| `pay_amount` | decimal(10,2) | 是 | 支付金额 |
| `pay_type` | tinyint | 是 | 支付方式：1微信支付 2余额支付 3卡次抵扣 |
| `pay_status` | tinyint | 是 | 状态：1待支付 2支付成功 3支付失败 4已关闭 |
| `pay_time` | datetime | 否 | 支付完成时间 |
| `callback_data` | text | 否 | 支付回调原始数据 |
| 通用审计字段 | - | - | 同上 |
| _索引：_`pay_no`_ 唯一索引_ |  |  |  |


#### 5.2 退款记录表 `biz_refund_log`
| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `order_id` | bigint | 是 | 关联订单ID |
| `payment_id` | bigint | 是 | 原支付记录ID |
| `refund_no` | varchar(32) | 是 | 退款单号 |
| `refund_transaction_id` | varchar(64) | 否 | 微信退款单号 |
| `refund_amount` | decimal(10,2) | 是 | 退款金额 |
| `refund_reason` | varchar(255) | 否 | 退款原因 |
| `refund_status` | tinyint | 是 | 状态：1申请中 2退款成功 3退款失败 |
| `refund_time` | datetime | 否 | 退款完成时间 |
| 通用审计字段 | - | - | 同上 |
| _索引：_`refund_no`_ 唯一索引_ |  |  |  |


---

### 模块6：会员卡项模块（P1 · 399元经营版）
#### 6.1 会员等级表 `biz_member_level`
| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `level_name` | varchar(50) | 是 | 等级名称 |
| `level_value` | int | 是 | 等级权重，数值越高等级越高 |
| `discount` | decimal(5,2) | 否 | 消费折扣，% |
| `upgrade_condition` | decimal(10,2) | 否 | 升级条件（累计消费金额） |
| `sort` | int | 否 | 排序号 |
| 通用审计字段 | - | - | 同上 |


#### 6.2 卡项类型表 `biz_card_type`
| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `store_id` | bigint | 是 | 门店ID |
| `card_name` | varchar(100) | 是 | 卡项名称 |
| `card_type` | tinyint | 是 | 卡类型：1次卡 2储值卡 3疗程卡 |
| `total_times` | int | 否 | 总次数（次卡/疗程卡用） |
| `total_amount` | decimal(10,2) | 是 | 卡面金额/售价 |
| `valid_days` | int | 是 | 有效期天数，0=永久有效 |
| `applicable_service_ids` | varchar(500) | 否 | 适用服务ID集合，空=全服务通用 |
| `status` | bit | 是 | 状态：1启用 0停用 |
| 通用审计字段 | - | - | 同上 |


#### 6.3 用户卡实例表 `biz_user_card`
| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `customer_id` | bigint | 是 | 客户ID |
| `card_type_id` | bigint | 是 | 卡类型ID |
| `card_no` | varchar(32) | 是 | 卡号，全局唯一 |
| `remain_times` | int | 否 | 剩余次数 |
| `remain_amount` | decimal(10,2) | 否 | 剩余余额 |
| `activate_time` | datetime | 是 | 激活时间 |
| `expire_time` | datetime | 否 | 到期时间 |
| `card_status` | tinyint | 是 | 状态：1正常 2已过期 3已用完 4已冻结 |
| 通用审计字段 | - | - | 同上 |
| _索引：_`card_no`_ 唯一索引_ |  |  |  |


#### 6.4 卡核销记录表 `biz_card_consume_log`
| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `user_card_id` | bigint | 是 | 用户卡ID |
| `order_id` | bigint | 是 | 关联预约订单ID |
| `consume_type` | tinyint | 是 | 消费类型：1扣次数 2扣余额 |
| `consume_value` | decimal(10,2) | 是 | 消费数值（次数/金额） |
| `remain_after` | decimal(10,2) | 是 | 消费后剩余值 |
| 通用审计字段 | - | - | 同上 |


---

### 模块7：营销工具模块（P1 · 399元经营版）
#### 7.1 优惠券模板表 `biz_coupon_template`
| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `store_id` | bigint | 是 | 门店ID |
| `coupon_name` | varchar(100) | 是 | 优惠券名称 |
| `coupon_type` | tinyint | 是 | 类型：1满减券 2立减券 3折扣券 |
| `discount_value` | decimal(10,2) | 是 | 优惠值（金额/折扣比例） |
| `min_amount` | decimal(10,2) | 是 | 最低使用门槛金额 |
| `valid_days` | int | 是 | 领取后有效天数 |
| `total_count` | int | 是 | 发放总量，0=不限 |
| `receive_count` | int | 是 | 已领取数量 |
| `status` | bit | 是 | 状态：1启用 0停用 |
| 通用审计字段 | - | - | 同上 |


#### 7.2 用户优惠券表 `biz_customer_coupon`
| 字段名 | 数据类型 | 必填 | 说明 |
| :--- | :--- | :--- | :--- |
| `id` | bigint | 是 | 主键 |
| `tenant_id` | bigint | 是 | 租户ID |
| `template_id` | bigint | 是 | 优惠券模板ID |
| `customer_id` | bigint | 是 | 客户ID |
| `receive_time` | datetime | 是 | 领取时间 |
| `expire_time` | datetime | 是 | 到期时间 |
| `use_status` | tinyint | 是 | 状态：1未使用 2已使用 3已过期 |
| `use_order_id` | bigint | 否 | 使用的订单ID |
| `use_time` | datetime | 否 | 使用时间 |
| 通用审计字段 | - | - | 同上 |


---

## 三、核心设计说明
1. **标准套餐+个性化覆写机制**  
  既保留五档标准套餐的批量管理效率，又支持单商家单独调整配额、功能开关，覆盖大客户定制、活动赠送、增值服务开通等运营场景。权限校验逻辑封装统一取值方法即可实现。
2. **双层数据隔离机制**  
  租户级+门店级双重数据范围控制，既满足SaaS多租户数据安全隔离要求，又适配单租户多门店的连锁场景，总部/门店/员工三级权限天然适配。
3. **预约防超卖双保险**  
  业务层采用Redis分布式锁做并发控制，数据库层用条件唯一索引做兜底，极端并发场景下也不会出现同一时段重复预约、资源冲突的问题。
4. **全行业适配能力**  
  独立的资源占用表支持员工、场地、团课三类资源统一计算，无需为不同行业单独开发，仅通过配置即可适配美业、健身、教培、场馆、家政等全场景。
5. **平台+租户双账号体系**  
  平台管理员使用现有 `sys_user`（RBAC 权限体系），商家员工使用新增 `sys_tenant_user`（租户隔离），两套账号体系物理隔离，互不干扰。`biz_staff_info` 通过 `sys_user_id` 关联员工账号，支持员工登录核销。
6. **雪花ID适配**  
  新建表主键采用雪花ID。现有 `sys_user` 等平台底座表的主键需在数据迁移时改造为雪花ID，或保留自增ID与新建表并存。建议统一迁移，避免后续分表时主键冲突。
7. **分阶段落地适配**  
  P0模块即可支撑免费/99/199元三档上线验证市场，P1模块对应399元经营版，后续多门店连锁、提成核算等P2功能可直接平滑扩展表结构，无需重构底层。
