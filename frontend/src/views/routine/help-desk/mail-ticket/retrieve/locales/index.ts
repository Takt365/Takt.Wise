// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/views/routine/help-desk/mail-ticket/retrieve/locales
// 文件名称：index.ts
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件密码获取公开页·自带多语言入口（与全局 vue-i18n 无关）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import enUS from './en-US'
import jaJP from './ja-JP'
import zhCN from './zh-CN'
import type {
  MailTicketRetrieveLocale,
  MailTicketRetrieveMessages,
} from './types'

export type {
  MailTicketRetrieveLocale,
  MailTicketRetrieveMessages,
} from './types'

/** 本页语言列表（切换器用） */
export const MAIL_TICKET_RETRIEVE_LOCALES: readonly MailTicketRetrieveLocale[] = [
  'en-US',
  'zh-CN',
  'ja-JP',
] as const

/** 三语文案表 */
export const MAIL_TICKET_RETRIEVE_MESSAGES: Record<
  MailTicketRetrieveLocale,
  MailTicketRetrieveMessages
> = {
  'en-US': enUS,
  'zh-CN': zhCN,
  'ja-JP': jaJP,
}

/**
 * 将 BCP 47 语言标签映射为本页 locale
 * @param {string} tag 如 zh-CN / ja / en-US
 * @returns {MailTicketRetrieveLocale | null}
 */
function mapBrowserTagToRetrieveLocale(tag: string): MailTicketRetrieveLocale | null {
  const raw = tag.trim().toLowerCase()
  if (!raw) {
    return null
  }
  if (raw.startsWith('ja')) {
    return 'ja-JP'
  }
  if (raw.startsWith('zh')) {
    return 'zh-CN'
  }
  if (raw.startsWith('en')) {
    return 'en-US'
  }
  return null
}

/**
 * 按浏览器语言偏好解析本页 locale（优先 navigator.languages；不读项目偏好 / vue-i18n）
 * @param {string | readonly string[] | undefined} browserLanguages 可注入测试；默认读 navigator
 * @returns {MailTicketRetrieveLocale}
 */
export function resolveMailTicketRetrieveLocale(
  browserLanguages?: string | readonly string[]
): MailTicketRetrieveLocale {
  const tags: string[] = []
  if (typeof browserLanguages === 'string' && browserLanguages.trim()) {
    tags.push(browserLanguages)
  } else if (Array.isArray(browserLanguages) && browserLanguages.length > 0) {
    tags.push(...browserLanguages.map((item) => String(item)))
  } else if (typeof navigator !== 'undefined') {
    if (Array.isArray(navigator.languages) && navigator.languages.length > 0) {
      tags.push(...navigator.languages)
    }
    if (navigator.language) {
      tags.push(navigator.language)
    }
  }

  for (const tag of tags) {
    const mapped = mapBrowserTagToRetrieveLocale(tag)
    if (mapped) {
      return mapped
    }
  }
  return 'en-US'
}

/**
 * 取本页文案
 * @param {MailTicketRetrieveLocale} locale 页内语言
 * @param {keyof MailTicketRetrieveMessages} key 键
 * @returns {string}
 */
export function mailTicketRetrieveText(
  locale: MailTicketRetrieveLocale,
  key: keyof MailTicketRetrieveMessages
): string {
  const pack = MAIL_TICKET_RETRIEVE_MESSAGES[locale] ?? MAIL_TICKET_RETRIEVE_MESSAGES['en-US']
  return pack[key] ?? MAIL_TICKET_RETRIEVE_MESSAGES['en-US'][key]
}
