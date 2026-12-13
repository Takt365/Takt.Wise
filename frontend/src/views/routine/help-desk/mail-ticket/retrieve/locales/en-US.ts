// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/views/routine/help-desk/mail-ticket/retrieve/locales
// 文件名称：en-US.ts
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件密码获取公开页·英文文案（禁止裸 @）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type { MailTicketRetrieveMessages } from './types'

/** en-US */
const enUS: MailTicketRetrieveMessages = {
  title: 'Follow the on-screen prompts to display and keep your email password.',
  tip: 'Enter the mailbox address whose password you want to show.',
  tipOnce: 'Notice: This password link has already been used. Please keep your password safe.',
  emailPlaceholder: 'Enter email address',
  emailRequired: 'Enter your email address',
  button: 'Show password',
  success: 'Password ready',
  passwordLabel: 'New password',
  onceWarning:
    'Notice: The password is copied to the clipboard automatically and must be saved to a local file. This page closes after a successful save.',
  copySuccess: 'Password copied. Please keep it safe!',
  copyFailed: 'Auto-copy failed. Click the copy button next to the password to copy manually.',
  saveFileSuccess: 'Password saved to a local text file.',
  saveFileRequired: 'Please save the password to a local file (required). This page will close after a successful save.',
  closeFallback: 'Password copied. Please close this tab manually and keep the password safe.',
  failed: 'Could not get the password. Check the email and try again.',
  missingToken: 'This link is invalid or incomplete. Open the full link from your email.',
  stepEmail: 'Enter email',
  stepPassword: 'Show password',
  langEn: 'English',
  langZh: '中文',
  langJa: '日本語',
}

export default enUS
