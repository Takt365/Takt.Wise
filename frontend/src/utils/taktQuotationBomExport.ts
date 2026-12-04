// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/utils
// 文件名称：taktQuotationBomExport.ts
// 创建时间：2026-11-20
// 创建人：Takt365(Cursor AI)
// 功能描述：销售报价组件明细当前页导出为 xlsx（本地 stored ZIP，无 jszip 依赖）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

/** 导出行最小字段 */
export type TaktQuotationBomExportRow = {
  productMaterialCode?: string
  lineNumber?: number
  bomLevel?: string
  bomItemCode?: string
  componentCode?: string
  componentShareType?: number
  componentDescription?: string
  componentQuantity?: number
  scrapRate?: number
  actualComponentQuantity?: number
  movingAveragePrice?: number
  standardPrice?: number
  netPurchasePrice?: number
}

/** 导出列标题（由调用方 i18n 传入） */
export type TaktQuotationBomExportLabels = {
  productMaterialCode: string
  lineNumber: string
  bomLevel: string
  bomItemCode: string
  componentCode: string
  componentShare: string
  componentShareCommon: string
  componentShareDedicated: string
  componentDescription: string
  componentQuantity: string
  scrapRate: string
  actualComponentQuantity: string
  movingAveragePrice: string
  standardPrice: string
  netPurchasePrice: string
}

/** Excel 用量数值样式 */
const STYLE_QTY = 1
/** Excel 价格数值样式 */
const STYLE_PRICE = 2

/** CRC32 表 */
const CRC32_TABLE = Uint32Array.from({ length: 256 }, (_, index) => {
  let value = index
  for (let bit = 0; bit < 8; bit += 1) {
    value = (value & 1) !== 0 ? (0xedb88320 ^ (value >>> 1)) : (value >>> 1)
  }
  return value >>> 0
})

/**
 * 计算 CRC32
 * @param data 字节
 * @returns CRC32
 */
function crc32(data: Uint8Array): number {
  let value = 0xffffffff
  for (let index = 0; index < data.length; index += 1) {
    value = CRC32_TABLE[(value ^ data[index]) & 0xff] ^ (value >>> 8)
  }
  return (value ^ 0xffffffff) >>> 0
}

/**
 * 无压缩 ZIP
 * @param files 包内文件
 * @returns 字节
 */
function buildStoredZip(files: ReadonlyArray<{ name: string; data: Uint8Array }>): Uint8Array {
  const encoder = new TextEncoder()
  const locals: Uint8Array[] = []
  const centrals: Uint8Array[] = []
  let offset = 0
  files.forEach((file) => {
    const nameBytes = encoder.encode(file.name)
    const crc = crc32(file.data)
    const local = new Uint8Array(30 + nameBytes.length)
    const localView = new DataView(local.buffer)
    localView.setUint32(0, 0x04034b50, true)
    localView.setUint16(4, 20, true)
    localView.setUint16(8, 0, true)
    localView.setUint16(12, 0x21, true)
    localView.setUint32(14, crc, true)
    localView.setUint32(18, file.data.length, true)
    localView.setUint32(22, file.data.length, true)
    localView.setUint16(26, nameBytes.length, true)
    local.set(nameBytes, 30)
    locals.push(local, file.data)
    const central = new Uint8Array(46 + nameBytes.length)
    const centralView = new DataView(central.buffer)
    centralView.setUint32(0, 0x02014b50, true)
    centralView.setUint16(4, 20, true)
    centralView.setUint16(6, 20, true)
    centralView.setUint16(14, 0x21, true)
    centralView.setUint32(16, crc, true)
    centralView.setUint32(20, file.data.length, true)
    centralView.setUint32(24, file.data.length, true)
    centralView.setUint16(28, nameBytes.length, true)
    centralView.setUint32(42, offset, true)
    central.set(nameBytes, 46)
    centrals.push(central)
    offset += local.length + file.data.length
  })
  const centralSize = centrals.reduce((total, part) => total + part.length, 0)
  const end = new Uint8Array(22)
  const endView = new DataView(end.buffer)
  endView.setUint32(0, 0x06054b50, true)
  endView.setUint16(8, files.length, true)
  endView.setUint16(10, files.length, true)
  endView.setUint32(12, centralSize, true)
  endView.setUint32(16, offset, true)
  const parts = [...locals, ...centrals, end]
  const output = new Uint8Array(parts.reduce((total, part) => total + part.length, 0))
  let cursor = 0
  parts.forEach((part) => {
    output.set(part, cursor)
    cursor += part.length
  })
  return output
}

/**
 * XML 文本转义
 * @param value 原文
 * @returns 转义后文本
 */
function xmlEscape(value: string): string {
  return value
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;')
}

/**
 * 列序号转 Excel 列名
 * @param index 从 0 开始
 * @returns 列名
 */
function columnName(index: number): string {
  let number = index + 1
  let name = ''
  while (number > 0) {
    const remainder = (number - 1) % 26
    name = String.fromCharCode(65 + remainder) + name
    number = Math.floor((number - 1) / 26)
  }
  return name
}

/**
 * 行项目号（10 → 0010）
 * @param lineNumber 行号
 * @returns 四位行项目
 */
function formatLineItem(lineNumber: number | undefined): string {
  const line = Number(lineNumber ?? 0)
  if (!Number.isFinite(line) || line <= 0) {
    return ''
  }
  return String(line).padStart(4, '0')
}

/**
 * 文本单元格
 * @param ref 单元格引用
 * @param value 文本
 * @returns XML
 */
function cellTextXml(ref: string, value: string): string {
  return `<c r="${ref}" t="inlineStr"><is><t>${xmlEscape(value)}</t></is></c>`
}

/**
 * 数值单元格
 * @param ref 单元格引用
 * @param value 数值
 * @param style 样式索引
 * @returns XML
 */
function cellNumberXml(ref: string, value: number, style: number): string {
  if (!Number.isFinite(value)) {
    return cellTextXml(ref, '')
  }
  return `<c r="${ref}" s="${style}"><v>${value}</v></c>`
}

/**
 * styles.xml
 * @returns XML
 */
function buildStylesXml(): string {
  return (
    `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>`
    + `<styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">`
    + `<numFmts count="2">`
    + `<numFmt numFmtId="164" formatCode="0.000"/>`
    + `<numFmt numFmtId="165" formatCode="0.00000"/>`
    + `</numFmts>`
    + `<fonts count="1"><font><sz val="11"/><name val="Calibri"/></font></fonts>`
    + `<fills count="1"><fill><patternFill patternType="none"/></fill></fills>`
    + `<borders count="1"><border/></borders>`
    + `<cellStyleXfs count="1"><xf/></cellStyleXfs>`
    + `<cellXfs count="3">`
    + `<xf numFmtId="0" fontId="0" fillId="0" borderId="0" xfId="0"/>`
    + `<xf numFmtId="164" fontId="0" fillId="0" borderId="0" xfId="0" applyNumberFormat="1"/>`
    + `<xf numFmtId="165" fontId="0" fillId="0" borderId="0" xfId="0" applyNumberFormat="1"/>`
    + `</cellXfs>`
    + `</styleSheet>`
  )
}

/**
 * 触发浏览器下载
 * @param bytes 文件字节
 * @param fileName 文件名
 */
function triggerDownload(bytes: Uint8Array, fileName: string): void {
  const blob = new Blob([bytes.buffer as ArrayBuffer], {
    type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
  })
  const url = window.URL.createObjectURL(blob)
  const link = document.createElement('a')
  link.href = url
  link.download = fileName
  link.style.display = 'none'
  document.body.appendChild(link)
  link.click()
  document.body.removeChild(link)
  window.setTimeout(() => window.URL.revokeObjectURL(url), 100)
}

/**
 * 导出报价组件明细当前页为 `{model}_BOM_ITEM_{timestamp}.xlsx`
 * @param modelCode 机种编码
 * @param rows 当前页行
 * @param labels 列标题
 * @returns 无返回；空行抛 Error
 */
export function exportQuotationBomPageXlsx(
  modelCode: string,
  rows: ReadonlyArray<TaktQuotationBomExportRow>,
  labels: TaktQuotationBomExportLabels,
): void {
  if (!rows?.length) {
    throw new Error('empty')
  }
  const headers = [
    labels.productMaterialCode,
    labels.lineNumber,
    labels.bomLevel,
    labels.bomItemCode,
    labels.componentCode,
    labels.componentShare,
    labels.componentDescription,
    labels.componentQuantity,
    labels.scrapRate,
    labels.actualComponentQuantity,
    labels.movingAveragePrice,
    labels.standardPrice,
    labels.netPurchasePrice,
  ]
  const sheetRows: string[] = []
  sheetRows.push(
    `<row r="1">${headers.map((title, index) => cellTextXml(`${columnName(index)}1`, title)).join('')}</row>`,
  )
  rows.forEach((row, rowIndex) => {
    const r = rowIndex + 2
    const share =
      Number(row.componentShareType) === 1
        ? labels.componentShareCommon
        : Number(row.componentShareType) === 2
          ? labels.componentShareDedicated
          : ''
    const cells = [
      cellTextXml(`${columnName(0)}${r}`, String(row.productMaterialCode ?? '')),
      cellTextXml(`${columnName(1)}${r}`, formatLineItem(row.lineNumber)),
      cellTextXml(`${columnName(2)}${r}`, String(row.bomLevel ?? '')),
      cellTextXml(`${columnName(3)}${r}`, String(row.bomItemCode ?? '')),
      cellTextXml(`${columnName(4)}${r}`, String(row.componentCode ?? '')),
      cellTextXml(`${columnName(5)}${r}`, share),
      cellTextXml(`${columnName(6)}${r}`, String(row.componentDescription ?? '')),
      cellNumberXml(`${columnName(7)}${r}`, Number(row.componentQuantity ?? 0), STYLE_QTY),
      cellNumberXml(`${columnName(8)}${r}`, Number(row.scrapRate ?? 0), STYLE_QTY),
      cellNumberXml(`${columnName(9)}${r}`, Number(row.actualComponentQuantity ?? 0), STYLE_QTY),
      cellNumberXml(`${columnName(10)}${r}`, Number(row.movingAveragePrice ?? 0), STYLE_PRICE),
      cellNumberXml(`${columnName(11)}${r}`, Number(row.standardPrice ?? 0), STYLE_PRICE),
      cellNumberXml(`${columnName(12)}${r}`, Number(row.netPurchasePrice ?? 0), STYLE_PRICE),
    ]
    sheetRows.push(`<row r="${r}">${cells.join('')}</row>`)
  })
  const sheetXml =
    `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>`
    + `<worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">`
    + `<sheetData>${sheetRows.join('')}</sheetData></worksheet>`
  const encoder = new TextEncoder()
  const contentTypes =
    `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>`
    + `<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">`
    + `<Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>`
    + `<Default Extension="xml" ContentType="application/xml"/>`
    + `<Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>`
    + `<Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>`
    + `<Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>`
    + `</Types>`
  const rootRels =
    `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>`
    + `<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">`
    + `<Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>`
    + `</Relationships>`
  const workbook =
    `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>`
    + `<workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">`
    + `<sheets><sheet name="BOM" sheetId="1" r:id="rId1"/></sheets></workbook>`
  const workbookRels =
    `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>`
    + `<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">`
    + `<Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>`
    + `<Relationship Id="rIdStyle" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>`
    + `</Relationships>`
  const bytes = buildStoredZip([
    { name: '[Content_Types].xml', data: encoder.encode(contentTypes) },
    { name: '_rels/.rels', data: encoder.encode(rootRels) },
    { name: 'xl/workbook.xml', data: encoder.encode(workbook) },
    { name: 'xl/_rels/workbook.xml.rels', data: encoder.encode(workbookRels) },
    { name: 'xl/styles.xml', data: encoder.encode(buildStylesXml()) },
    { name: 'xl/worksheets/sheet1.xml', data: encoder.encode(sheetXml) },
  ])
  const stamp = new Date()
    .toISOString()
    .replace(/[-:TZ.]/g, '')
    .slice(0, 14)
  const model = String(modelCode || 'MODEL').trim() || 'MODEL'
  triggerDownload(bytes, `${model}_BOM_ITEM_${stamp}.xlsx`)
}
