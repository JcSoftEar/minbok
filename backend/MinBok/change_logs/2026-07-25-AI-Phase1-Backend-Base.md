# AI 功能 Phase 1 后端基础

## 日期
2026-07-25

## 新增模型（Models/）
- AiKnowledge.cs — 知识库，表名 `tenant_ai_knowledge`
- AiChatLog.cs — 客服对话记录，表名 `tenant_ai_chat_log`
- AiAssistantLog.cs — 助手调用记录，表名 `tenant_ai_assistant_log`
- AiUsage.cs — 额度使用统计，表名 `tenant_ai_usage`

## 数据库变更
- AppDbContext 新增 4 个 DbSet 属性
- 生成 EF Core 迁移 `AddAiTables`

## 新增 AI 提供商抽象层（AI/）
- IAiProvider.cs — 接口 + 数据模型（ChatMessage, ChatCompletionResponse, AiProviderConfig）
- OpenAiProvider.cs — OpenAI 兼容 API 实现
- AiProviderFactory.cs — 工厂类，按名称获取提供商

## 新增服务
- Services/Biz/AiUsageService.cs — 额度统计和配额检查服务

## 功能模块种子数据
- ai_chat_bot — AI智能客服
- ai_assistant — AI经营助手
- wechat_official_account — 公众号对接

## 服务注册
- AiUsageService（Scoped）
- AiProviderFactory（Scoped）
- OpenAiProvider（Singleton）
- HttpClient（默认注册）