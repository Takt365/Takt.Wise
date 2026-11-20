<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/sales/quotation/components -->
<!-- 文件名称：QuotationComponentTree.vue -->
<!-- 功能描述：组件明细详情。最上为共通主表并排；其下按成品标签页显示专用子表。层级前导点表示 BOM 树。 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <TaktModal
    v-model:open="openModel"
    :title="t('logistics.sales.quotation.page.tabComponents')"
    :hide-footer="true"
    width="96vw"
  >
    <div
      v-if="products.length === 0"
      class="py-8 text-center text-sm text-text-secondary"
    >
      {{ t('logistics.sales.quotation.page.componentsEmpty') }}
    </div>
    <div
      v-else
      class="flex flex-col gap-4"
    >
      <div class="flex justify-end">
        <a-button @click="handleExport">
          {{ t('common.page.button.export') }}
        </a-button>
      </div>
      <section>
        <div class="mb-2 text-sm font-medium text-text">
          {{ t('logistics.sales.quotation.page.componentShareCommon') }}
        </div>
        <a-table
          size="small"
          bordered
          :pagination="false"
          :columns="columns"
          :data-source="commonRows"
          :scroll="tableScroll"
          :locale="{ emptyText: t('logistics.sales.quotation.page.componentsEmpty') }"
        />
      </section>
      <section>
        <div class="mb-2 text-sm font-medium text-text">
          {{ t('logistics.sales.quotation.page.componentShareDedicated') }}
        </div>
        <a-tabs
          v-model:active-key="dedicatedTabKey"
          destroy-inactive-tab-pane
        >
          <a-tab-pane
            v-for="tab in dedicatedTabs"
            :key="tab.key"
            :tab="tab.title"
          >
            <a-table
              size="small"
              bordered
              :pagination="false"
              :columns="tab.columns"
              :data-source="tab.rows"
              :scroll="dedicatedScroll"
              :locale="{ emptyText: t('logistics.sales.quotation.page.componentsEmpty') }"
            />
          </a-tab-pane>
        </a-tabs>
      </section>
    </div>
  </TaktModal>
</template>

<script setup lang="ts">
/**
 * 组件明细详情：共通主表在上，各成品专用子表用标签页显示
 */
import { message } from 'ant-design-vue'
import { useI18n } from 'vue-i18n'
import type { TableColumnsType } from 'ant-design-vue'
import type { SalesQuotationComponent } from '@/types/logistics/sales/quotationComponent.types'
import {
  TAKT_BOM_LEVEL_UNKNOWN_DEPTH,
  taktBuildBomTree,
  taktCompareBomLineAndLevel,
  taktFlattenBomTree,
} from '@/utils/taktBomTree'

/** 成品列组 */
interface ComponentTreeProduct {
  /** 归属键 */
  ownerKey: string
  /** 成品行号 */
  lineNumber: number
  /** 成品物料 */
  materialCode: string
  /** 成品描述 */
  materialDescription: string
}

/** 对照行 */
interface AlignedRow {
  /** 行键 */
  key: string
  /** 单元格文本 */
  [field: string]: string
}

const props = defineProps<{
  /** 是否打开 */
  open: boolean
  /** 成品列，有几行成品就几组列 */
  products: ComponentTreeProduct[]
  /** 全部组件行 */
  components: SalesQuotationComponent[]
}>()

const emit = defineEmits<{
  'update:open': [value: boolean]
}>()

/** i18n */
const { t } = useI18n()

/** 弹窗开关 */
const openModel = computed({
  get: () => props.open,
  set: (value: boolean) => emit('update:open', value),
})

/** 一组成品列宽合计 */
const GROUP_WIDTH = 1692

/**
 * 成品列键
 * @param product 成品
 * @returns 列键
 */
function productKey(product: ComponentTreeProduct): string {
  return product.ownerKey || `line-${product.lineNumber}`
}

/**
 * 单元格字段名
 * @param owner 成品列键
 * @param field 字段
 * @returns 扁平字段名
 */
function cellKey(owner: string, field: string): string {
  return `${owner}__${field}`
}

/**
 * 数量文本
 * @param value 数量
 * @returns 三位小数
 */
function formatQty(value: number | undefined): string {
  const number = Number(value ?? 0)
  if (!Number.isFinite(number)) {
    return ''
  }
  return number.toFixed(3)
}

/**
 * 单价文本
 * @param value 单价
 * @returns 五位小数
 */
function formatPrice(value: number | undefined): string {
  const number = Number(value ?? 0)
  if (!Number.isFinite(number)) {
    return ''
  }
  return number.toFixed(5)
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
 * 组件是否属于该成品列
 * @param row 组件行
 * @param product 成品列
 * @returns 是否归属
 */
function belongsToProduct(row: SalesQuotationComponent, product: ComponentTreeProduct): boolean {
  const owner = String(row.salesQuotationProductId ?? '').trim()
  if (owner && owner === product.ownerKey) {
    return true
  }
  const line = Number(row.productLineNumber ?? 0)
  return line > 0 && line === product.lineNumber
}

/**
 * 界面缩进深度。空层级不缩进。
 * @param depth 树深度
 * @returns 缩进层数
 */
function displayDepth(depth: number): number {
  return depth === TAKT_BOM_LEVEL_UNKNOWN_DEPTH ? 0 : depth
}

/**
 * 按层级 + 行号组树后先序展开，再按同一节点键对齐各成品。
 * @param shareType 1=共通，其它=专用
 * @param products 参与对齐的成品；缺省为全部成品
 * @returns 对照行
 */
function alignRows(shareType: number, products: readonly ComponentTreeProduct[] = props.products): AlignedRow[] {
  const lookups = products.map((product) => {
    const source = props.components.filter((row) => belongsToProduct(row, product) && (
      shareType === 1 ? Number(row.componentShareType) === 1 : Number(row.componentShareType) !== 1
    ))
    const flat = taktFlattenBomTree(taktBuildBomTree(
      source,
      (row) => row.bomLevel,
      (row) => Number(row.lineNumber ?? 0),
    ))
    const map = new Map<string, (typeof flat)[number]>()
    flat.forEach((node) => {
      if (!map.has(node.nodeKey)) {
        map.set(node.nodeKey, node)
      }
    })
    return map
  })
  const nodes = lookups.flatMap((map) => [...map.values()])
  const orderedKeys: string[] = []
  const seen = new Set<string>()
  ;[...nodes].sort((left, right) => taktCompareBomLineAndLevel(
    left.lineNumber,
    left.bomLevel,
    right.lineNumber,
    right.bomLevel,
  )).forEach((node) => {
    if (!seen.has(node.nodeKey)) {
      seen.add(node.nodeKey)
      orderedKeys.push(node.nodeKey)
    }
  })
  return orderedKeys.map((nodeKey) => {
    const record: AlignedRow = { key: `${shareType}-${nodeKey}` }
    products.forEach((product, productIndex) => {
      const node = lookups[productIndex].get(nodeKey)
      const row = node?.item
      const owner = productKey(product)
      record[cellKey(owner, 'level')] = row ? String(row.bomLevel ?? '').trim() : ''
      record[cellKey(owner, 'depth')] = node ? String(displayDepth(node.depth)) : ''
      record[cellKey(owner, 'item')] = row ? formatLineItem(row.lineNumber) : ''
      record[cellKey(owner, 'productCode')] = row ? product.materialCode.trim() : ''
      record[cellKey(owner, 'productDesc')] = row ? product.materialDescription.trim() : ''
      record[cellKey(owner, 'code')] = row ? String(row.componentCode ?? '').trim() : ''
      record[cellKey(owner, 'desc')] = row ? String(row.componentDescription ?? '').trim() : ''
      record[cellKey(owner, 'qty')] = row ? formatQty(row.componentQuantity) : ''
      record[cellKey(owner, 'batch')] = row ? String(row.batchIndicator ?? '').trim() : ''
      record[cellKey(owner, 'production')] = row ? String(row.productionRelated ?? '').trim() : ''
      record[cellKey(owner, 'pcb')] = row ? String(row.pcbSectIndicator ?? '').trim() : ''
      record[cellKey(owner, 'purchaseType')] = row ? String(row.purchaseType ?? '').trim() : ''
      record[cellKey(owner, 'special')] = row ? String(row.specialProcurementType ?? '').trim() : ''
      record[cellKey(owner, 'moving')] = row ? formatPrice(row.movingAveragePrice) : ''
      record[cellKey(owner, 'standard')] = row ? formatPrice(row.standardPrice) : ''
      record[cellKey(owner, 'purchase')] = row ? formatPrice(row.netPurchasePrice) : ''
    })
    return record
  })
}

/**
 * 成品列组。一组成品一组列。
 * @param products 成品
 * @returns 表头
 */
function buildColumns(products: readonly ComponentTreeProduct[]): TableColumnsType {
  return products.map((product, index) => {
  const owner = productKey(product)
  const title = [product.materialCode, product.materialDescription].filter((part) => part.trim().length > 0).join(' ')
  const split = index > 0 ? 'border-l border-border' : undefined
  /**
   * 一组内的单列
   * @param field 字段
   * @param titleKey 标题键
   * @param width 列宽
   * @param className 单元格类
   * @returns 列定义
   */
  function column(field: string, titleKey: string, width: number, className?: string) {
    const base = {
      title: t(titleKey),
      dataIndex: cellKey(owner, field),
      key: cellKey(owner, field),
      width,
      ellipsis: true,
      className,
    }
    if (field !== 'code') {
      return base
    }
    return {
      ...base,
      customRender: ({ record }: { record: AlignedRow }) => {
        const depth = Number(record[cellKey(owner, 'depth')] ?? 0)
        const pad = Number.isFinite(depth) && depth > 0 ? depth : 0
        return h('span', {
          class: 'inline-block max-w-full truncate align-middle',
          style: { paddingLeft: `${pad * 16}px` },
        }, String(record[cellKey(owner, 'code')] ?? ''))
      },
    }
  }
  return {
    title: title || String(product.lineNumber),
    key: owner,
    children: [
      column('level', 'logistics.sales.quotation.page.bomLevel', 72, split),
      column('item', 'logistics.sales.quotation.page.lineItem', 80),
      column('productCode', 'logistics.sales.quotation.page.productCode', 140),
      column('productDesc', 'logistics.sales.quotation.page.productDescription', 180),
      column('code', 'logistics.sales.quotation.page.componentCode', 140),
      column('desc', 'logistics.sales.quotation.page.componentDescription', 180),
      column('qty', 'logistics.sales.quotation.page.componentQuantity', 90),
      column('batch', 'logistics.sales.quotation.page.batchIndicator', 90),
      column('production', 'logistics.sales.quotation.page.productionRelated', 90),
      column('pcb', 'logistics.sales.quotation.page.pcbSectIndicator', 120),
      column('purchaseType', 'logistics.sales.quotation.page.purchaseType', 90),
      column('special', 'logistics.sales.quotation.page.specialProcurementType', 120),
      column('moving', 'logistics.sales.quotation.page.movingAveragePrice', 100),
      column('standard', 'logistics.sales.quotation.page.standardPrice', 100),
      column('purchase', 'logistics.sales.quotation.page.netPurchasePrice', 100),
    ],
  }
  })
}

/** 共通主表列组 */
const columns = computed<TableColumnsType>(() => buildColumns(props.products))

/** 共通主表横向滚动 */
const tableScroll = computed(() => ({
  x: Math.max(props.products.length, 1) * GROUP_WIDTH,
  y: 280,
}))

/** 单成品专用子表横向滚动 */
const dedicatedScroll = {
  x: GROUP_WIDTH,
  y: 280,
}

/** 共通对照行 */
const commonRows = computed(() => alignRows(1))

/** 当前专用标签 */
const dedicatedTabKey = ref('')

/** 各成品专用子表，顺序与成品行一致 */
const dedicatedTabs = computed(() => props.products.map((product) => {
  const title = [product.materialCode, product.materialDescription].filter((part) => part.trim().length > 0).join(' ')
  return {
    key: productKey(product),
    title: title || String(product.lineNumber),
    columns: buildColumns([product]),
    rows: alignRows(2, [product]),
  }
}))

watch(dedicatedTabs, (tabs) => {
  if (!tabs.some((tab) => tab.key === dedicatedTabKey.value)) {
    dedicatedTabKey.value = tabs[0]?.key ?? ''
  }
}, { immediate: true })

/** 一组对照列的字段顺序 */
const EXPORT_FIELDS = ['level', 'item', 'productCode', 'productDesc', 'code', 'desc', 'qty', 'batch', 'production', 'pcb', 'purchaseType', 'special', 'moving', 'standard', 'purchase'] as const

/** CRC32 表 */
const CRC32_TABLE = new Uint32Array(256).map((_, index) => {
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
 * 无压缩 ZIP（Excel 可直接打开）
 * @param files 包内文件
 * @returns xlsx 字节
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

/** Excel 单元格缩进上限 */
const EXCEL_INDENT_MAX = 15

/** Excel 行大纲层级上限 */
const EXCEL_OUTLINE_MAX = 7

/**
 * 单元格 XML。styleIndex 对应 styles.xml 中的缩进样式，0 为不缩进。
 * @param ref 单元格地址
 * @param value 文本
 * @param styleIndex 样式序号
 * @returns 单元格
 */
function cellXml(ref: string, value: string, styleIndex = 0): string {
  const style = styleIndex > 0 ? ` s="${styleIndex}"` : ''
  if (!value) {
    return `<c r="${ref}"${style}/>`
  }
  return `<c r="${ref}"${style} t="inlineStr"><is><t xml:space="preserve">${xmlEscape(value)}</t></is></c>`
}

/**
 * 缩进样式。序号 0 不缩进，1～15 对应 BOM 层级深度。
 * @returns 样式表 XML
 */
function buildStylesXml(): string {
  const defaultXf = '<xf numFmtId="0" fontId="0" fillId="0" borderId="0" xfId="0"/>'
  const indented = Array.from({ length: EXCEL_INDENT_MAX }, (_, index) => (
    `<xf numFmtId="0" fontId="0" fillId="0" borderId="0" xfId="0" applyAlignment="1"><alignment horizontal="left" indent="${index + 1}"/></xf>`
  )).join('')
  return `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>`
    + `<styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">`
    + `<fonts count="1"><font><sz val="11"/><name val="Calibri"/></font></fonts>`
    + `<fills count="2"><fill><patternFill patternType="none"/></fill><fill><patternFill patternType="gray125"/></fill></fills>`
    + `<borders count="1"><border><left/><right/><top/><bottom/><diagonal/></border></borders>`
    + `<cellStyleXfs count="1">${defaultXf}</cellStyleXfs>`
    + `<cellXfs count="${EXCEL_INDENT_MAX + 1}">${defaultXf}${indented}</cellXfs>`
    + `</styleSheet>`
}

/**
 * 一张对照表工作表
 * @param products 本表成品列
 * @param rows 对照行
 * @param outline 单成品表按层级写出 Excel 行大纲
 * @returns 工作表 XML
 */
function buildSheetXml(products: readonly ComponentTreeProduct[], rows: AlignedRow[], outline: boolean): string {
  const headers = [
    t('logistics.sales.quotation.page.bomLevel'),
    t('logistics.sales.quotation.page.lineItem'),
    t('logistics.sales.quotation.page.productCode'),
    t('logistics.sales.quotation.page.productDescription'),
    t('logistics.sales.quotation.page.componentCode'),
    t('logistics.sales.quotation.page.componentDescription'),
    t('logistics.sales.quotation.page.componentQuantity'),
    t('logistics.sales.quotation.page.batchIndicator'),
    t('logistics.sales.quotation.page.productionRelated'),
    t('logistics.sales.quotation.page.pcbSectIndicator'),
    t('logistics.sales.quotation.page.purchaseType'),
    t('logistics.sales.quotation.page.specialProcurementType'),
    t('logistics.sales.quotation.page.movingAveragePrice'),
    t('logistics.sales.quotation.page.standardPrice'),
    t('logistics.sales.quotation.page.netPurchasePrice'),
  ]
  const merges: string[] = []
  const titleCells: string[] = []
  const headerCells: string[] = []
  products.forEach((product, productIndex) => {
    const start = productIndex * EXPORT_FIELDS.length
    const title = [product.materialCode, product.materialDescription].filter((part) => part.trim().length > 0).join(' ')
    titleCells.push(cellXml(`${columnName(start)}1`, title || String(product.lineNumber)))
    merges.push(`${columnName(start)}1:${columnName(start + EXPORT_FIELDS.length - 1)}1`)
    headers.forEach((header, headerIndex) => {
      headerCells.push(cellXml(`${columnName(start + headerIndex)}2`, header))
    })
  })
  let maxOutline = 0
  const body = rows.map((row, rowIndex) => {
    const excelRow = rowIndex + 3
    let rowDepth = 0
    const cells = products.flatMap((product, productIndex) => {
      const owner = productKey(product)
      return EXPORT_FIELDS.map((field, fieldIndex) => {
        const text = row[cellKey(owner, field)] ?? ''
        const depth = Number(row[cellKey(owner, 'depth')] ?? 0)
        const level = Number.isFinite(depth) && depth > 0 ? Math.min(Math.floor(depth), EXCEL_INDENT_MAX) : 0
        if (level > rowDepth) {
          rowDepth = level
        }
        return cellXml(
          `${columnName(productIndex * EXPORT_FIELDS.length + fieldIndex)}${excelRow}`,
          text,
          field === 'code' ? level : 0,
        )
      })
    })
    const outlineLevel = outline ? Math.min(rowDepth, EXCEL_OUTLINE_MAX) : 0
    if (outlineLevel > maxOutline) {
      maxOutline = outlineLevel
    }
    const outlineAttr = outlineLevel > 0 ? ` outlineLevel="${outlineLevel}"` : ''
    return `<row r="${excelRow}"${outlineAttr}>${cells.join('')}</row>`
  })
  const mergeXml = `<mergeCells count="${merges.length}">${merges.map((ref) => `<mergeCell ref="${ref}"/>`).join('')}</mergeCells>`
  const outlineXml = outline
    ? `<sheetPr><outlinePr summaryBelow="0"/></sheetPr><sheetFormatPr outlineLevelRow="${maxOutline}"/>`
    : ''
  return `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>`
    + `<worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">`
    + `${outlineXml}<sheetData><row r="1">${titleCells.join('')}</row><row r="2">${headerCells.join('')}</row>${body.join('')}</sheetData>`
    + `${mergeXml}</worksheet>`
}

/**
 * 工作表名去掉 Excel 非法字符
 * @param name 原名
 * @returns 工作表名
 */
function sheetName(name: string): string {
  const cleaned = name.replace(/[\\/?*[\]:]/g, ' ').trim()
  return (cleaned || 'Sheet').slice(0, 31)
}

/**
 * 分配不重复的工作表名
 * @param raw 原名
 * @param used 已占用的小写名
 * @returns 工作表名
 */
function takeSheetName(raw: string, used: Set<string>): string {
  const base = sheetName(raw)
  let candidate = base
  let serial = 2
  while (used.has(candidate.toLowerCase())) {
    const suffix = `-${serial}`
    candidate = `${base.slice(0, 31 - suffix.length)}${suffix}`
    serial += 1
  }
  used.add(candidate.toLowerCase())
  return candidate
}

/**
 * 导出当前详情为 xlsx。第一张为共通并排；之后每个成品一张专用表。
 */
function handleExport(): void {
  try {
    const encoder = new TextEncoder()
    const usedNames = new Set<string>()
    const dedicatedLabel = t('logistics.sales.quotation.page.componentShareDedicated')
    const sheets = [
      {
        name: takeSheetName(t('logistics.sales.quotation.page.componentShareCommon'), usedNames),
        xml: buildSheetXml(props.products, commonRows.value, false),
      },
      ...props.products.map((product) => {
        const title = product.materialCode.trim() || String(product.lineNumber)
        return {
          name: takeSheetName(`${dedicatedLabel}-${title}`, usedNames),
          xml: buildSheetXml([product], alignRows(2, [product]), true),
        }
      }),
    ]
    const sheetOverrides = sheets.map((_, index) => (
      `<Override PartName="/xl/worksheets/sheet${index + 1}.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>`
    )).join('')
    const contentTypes = `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>`
      + `<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">`
      + `<Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>`
      + `<Default Extension="xml" ContentType="application/xml"/>`
      + `<Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>`
      + `<Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>`
      + `${sheetOverrides}</Types>`
    const rootRels = `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>`
      + `<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">`
      + `<Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>`
      + `</Relationships>`
    const workbookSheets = sheets.map((sheet, index) => (
      `<sheet name="${xmlEscape(sheet.name)}" sheetId="${index + 1}" r:id="rId${index + 1}"/>`
    )).join('')
    const workbook = `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>`
      + `<workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">`
      + `<sheets>${workbookSheets}</sheets></workbook>`
    const workbookRelsBody = sheets.map((_, index) => (
      `<Relationship Id="rId${index + 1}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet${index + 1}.xml"/>`
    )).join('')
    const workbookRels = `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>`
      + `<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">${workbookRelsBody}`
      + `<Relationship Id="rIdStyle" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>`
      + `</Relationships>`
    const bytes = buildStoredZip([
      { name: '[Content_Types].xml', data: encoder.encode(contentTypes) },
      { name: '_rels/.rels', data: encoder.encode(rootRels) },
      { name: 'xl/workbook.xml', data: encoder.encode(workbook) },
      { name: 'xl/_rels/workbook.xml.rels', data: encoder.encode(workbookRels) },
      { name: 'xl/styles.xml', data: encoder.encode(buildStylesXml()) },
      ...sheets.map((sheet, index) => ({
        name: `xl/worksheets/sheet${index + 1}.xml`,
        data: encoder.encode(sheet.xml),
      })),
    ])
    const blob = new Blob([bytes.buffer], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' })
    const url = window.URL.createObjectURL(blob)
    const link = document.createElement('a')
    const base = t('logistics.sales.quotation.page.tabComponents').replace(/[\\/:*?"<>|]/g, '_')
    link.href = url
    link.download = `${base}.xlsx`
    link.style.display = 'none'
    document.body.appendChild(link)
    link.click()
    document.body.removeChild(link)
    window.setTimeout(() => window.URL.revokeObjectURL(url), 100)
    message.success(t('logistics.sales.quotation.page.componentExportSuccess'))
  } catch {
    message.error(t('logistics.sales.quotation.page.componentExportFailed'))
  }
}
</script>
