// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/views/routine/help-desk/mail-ticket/retrieve/locales
// 文件名称：zh-CN.ts
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件密码获取公开页·简体中文文案（禁止裸 @）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MailTicketRetrieveMessages } from './types'

/** zh-CN */
const zhCN: MailTicketRetrieveMessages = {
  title: '请根据提示显示并保管您的邮件密码。',
  tip: '请输入您本人要显示密码的邮件地址。',
  tipOnce: '温馨提示：该密码链接已使用完毕，请妥善保管您的密码。',
  emailPlaceholder: '请输入邮箱地址',
  emailRequired: '请填写邮箱地址',
  button: '显示密码',
  success: '密码已就绪',
  passwordLabel: '新密码',
  onceWarning: '温馨提示：进入本页后密码将自动复制到剪贴板，并须强制保存到本地文件；保存成功后本页关闭。',
  copySuccess: '密码已复制，请妥善保管！',
  copyFailed: '自动复制失败，请点击密码旁的复制按钮手动复制。',
  saveFileSuccess: '密码已保存到本地文本文件。',
  saveFileRequired: '请将密码保存到本地文件（不可取消），保存成功后本页将关闭。',
  closeFallback: '密码已复制。请手动关闭此标签页，并妥善保管密码。',
  failed: '无法获取密码，请核对邮箱后重试。',
  missingToken: '链接无效或不完整，请打开邮件中的完整链接。',
  stepEmail: '输入邮箱',
  stepPassword: '显示密码',
  langEn: 'English',
  langZh: '中文',
  langJa: '日本語',
}

export default zhCN
