// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/bootstrap
// 文件名称：taktAppProperty.ts
// 创建时间：2026-12-09
// 创建人：Takt365(Cursor AI)
// 功能描述：把系统属性中的应用文案合并进 vue-i18n（common.page.app.*）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import { getAppSystemProperties } from '@/api/foundation/systemProperty.api'
import { mergeDynamicLocaleMessages } from '@/locales'
import { useTenantStore } from '@/stores/identity/useTenantStore'

/**
 * 从系统属性加载应用文案，按 JSON 中的语言写入 vue-i18n。
 * 静态 locales/common 仅作请求完成前的兜底。
 * @returns {Promise<void>}
 */
export async function loadAppSystemPropertiesAsync(): Promise<void> {
  const tenantCode = useTenantStore().tenantCode?.trim()
  const companyCode = useTenantStore().companyCode?.trim()
  if (!tenantCode || !companyCode) {
    return
  }
  const rows = await getAppSystemProperties()
  const byLocale: Record<string, Record<string, string>> = {}
  for (const row of rows ?? []) {
    const key = row.systemPropertyKey?.trim()
    if (!key) {
      continue
    }
    let localized: Record<string, unknown>
    try {
      const parsed = JSON.parse(row.systemPropertyValue ?? '') as unknown
      if (!parsed || typeof parsed !== 'object' || Array.isArray(parsed)) {
        continue
      }
      localized = parsed as Record<string, unknown>
    } catch {
      continue
    }
    for (const [locale, text] of Object.entries(localized)) {
      if (!locale.trim() || typeof text !== 'string') {
        continue
      }
      if (!byLocale[locale]) {
        byLocale[locale] = {}
      }
      byLocale[locale][key] = text
    }
  }
  for (const [locale, messages] of Object.entries(byLocale)) {
    mergeDynamicLocaleMessages(locale, messages)
  }
}
