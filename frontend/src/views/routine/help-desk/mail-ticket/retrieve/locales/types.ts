// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/views/routine/help-desk/mail-ticket/retrieve/locales
// 文件名称：types.ts
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件密码获取公开页·自带多语言类型（与全局 vue-i18n 无关）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

/** 本页支持的语言 */
export type MailTicketRetrieveLocale = 'en-US' | 'zh-CN' | 'ja-JP'

/** 单语文案键 */
export type MailTicketRetrieveMessages = {
  title: string
  tip: string
  tipOnce: string
  emailPlaceholder: string
  emailRequired: string
  button: string
  success: string
  passwordLabel: string
  onceWarning: string
  copySuccess: string
  copyFailed: string
  saveFileSuccess: string
  saveFileRequired: string
  closeFallback: string
  failed: string
  missingToken: string
  stepEmail: string
  stepPassword: string
  langEn: string
  langZh: string
  langJa: string
}
