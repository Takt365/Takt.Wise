// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/utils
// 文件名称：taktFonts.ts
// 创建时间：2026-12-01
// 创建人：Takt365(Cursor AI)
// 功能描述：开源字体栈（OFL-1.1）；英文 Inter、简体 Noto Sans SC、繁体/日文 Source Han Sans
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

/**
 * 英文 / Latin：Inter Variable（OFL-1.1）
 * 简体：Noto Sans SC Variable（OFL-1.1）
 */
export const TAKT_FONT_SANS_SC =
  "'Inter Variable', Inter, 'Noto Sans SC Variable', 'Noto Sans SC', sans-serif";

/**
 * 英文 / Latin：Inter Variable（OFL-1.1）
 * 繁体：Source Han Sans TC（思源黑体繁体；npm 名 Noto Sans TC Variable，同源 OFL-1.1）
 */
export const TAKT_FONT_SANS_TC =
  "'Inter Variable', Inter, 'Noto Sans TC Variable', 'Noto Sans TC', 'Source Han Sans TC', sans-serif";

/**
 * 英文 / Latin：Inter Variable（OFL-1.1）
 * 日文：Source Han Sans JP（思源黑体日文；npm 名 Noto Sans JP Variable，同源 OFL-1.1）
 */
export const TAKT_FONT_SANS_JP =
  "'Inter Variable', Inter, 'Noto Sans JP Variable', 'Noto Sans JP', 'Source Han Sans JP', 'Source Han Sans', sans-serif";

/**
 * 等宽：JetBrains Mono（OFL-1.1）
 */
export const TAKT_FONT_MONO = "'JetBrains Mono', monospace";

/**
 * 是否为繁体区域（香港 / 台湾等）
 * @param cultureCode 区域文化编码
 * @returns 繁体为 true
 */
export function isTraditionalChineseLocale(cultureCode: string | null | undefined): boolean {
  const code = String(cultureCode ?? '').trim().toLowerCase();
  return code === 'zh-hk' || code === 'zh-tw' || code.startsWith('zh-hant');
}

/**
 * 是否为日文区域
 * @param cultureCode 区域文化编码
 * @returns 日文为 true
 */
export function isJapaneseLocale(cultureCode: string | null | undefined): boolean {
  const code = String(cultureCode ?? '').trim().toLowerCase();
  return code === 'ja-jp' || code === 'ja' || code.startsWith('ja-');
}

/**
 * 是否为简体中文区域
 * @param cultureCode 区域文化编码
 * @returns 简体为 true
 */
export function isSimplifiedChineseLocale(cultureCode: string | null | undefined): boolean {
  const code = String(cultureCode ?? '').trim().toLowerCase();
  return code === 'zh-cn' || code === 'zh-sg' || code.startsWith('zh-hans');
}

/**
 * 读取当前区域码（参数优先，否则 html[data-locale]）
 * @param cultureCode 区域文化编码
 * @returns 区域码或空串
 */
function resolveCultureCodeOrDom(cultureCode?: string | null): string {
  if (cultureCode != null && String(cultureCode).trim()) {
    return String(cultureCode).trim();
  }
  if (typeof document !== 'undefined') {
    return document.documentElement.getAttribute('data-locale')?.trim() ?? '';
  }
  return '';
}

/**
 * 按区域解析正文字体栈（图表 / Ant Design token / 水印共用）
 * @param cultureCode 区域文化编码；省略时读 html[data-locale]
 * @returns CSS font-family
 */
export function resolveTaktSansFontFamily(cultureCode?: string | null): string {
  const code = resolveCultureCodeOrDom(cultureCode);
  if (isTraditionalChineseLocale(code)) {
    return TAKT_FONT_SANS_TC;
  }
  if (isJapaneseLocale(code)) {
    return TAKT_FONT_SANS_JP;
  }
  return TAKT_FONT_SANS_SC;
}
