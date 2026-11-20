const fs = require('fs')
const path = require('path')
const root = path.resolve(__dirname, '..')

function read(rel) {
  return fs.readFileSync(path.join(root, rel), 'utf8')
}
function write(rel, text) {
  fs.writeFileSync(path.join(root, rel), text)
}

function dropSmashed(source, marker) {
  let text = source
  while (text.includes(marker)) {
    const at = text.indexOf(marker)
    const header = text.lastIndexOf('// ========================================', at)
    const close = text.indexOf('\n}\n', at)
    if (header < 0 || close < 0) {
      throw new Error('cannot locate smashed region')
    }
    text = text.slice(0, header) + text.slice(close + 3)
  }
  return text
}

function dropSmashedTs(source) {
  const marker = '*/  /**'
  let text = source
  while (text.includes(marker)) {
    const at = text.indexOf(marker)
    const header = text.lastIndexOf('/**', at - 1)
    const close = text.indexOf('\n}\n', at)
    if (header < 0 || close < 0) {
      throw new Error('cannot locate smashed ts region')
    }
    text = text.slice(0, header) + text.slice(close + 3)
  }
  return text
}

const csharpFull = `
    /// <summary>
    /// 来源采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? PurchaseRequestHeaderId { get; set; }

    /// <summary>
    /// 来源采购申请行号（对应 TaktPurchaseRequestLine.LineNumber）
    /// </summary>
    public int? PurchaseRequestLineNumber { get; set; }

    /// <summary>
    /// 来源采购申请编码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.PurchaseRequestCode 联动）
    /// </summary>
    public string? PurchaseRequestCode { get; set; } = string.Empty;

    /// <summary>
    /// 要求到货日期
    /// </summary>
    public DateTime? RequiredArrivalDate { get; set; }

    /// <summary>
    /// 实际到货日期
    /// </summary>
    public DateTime? ActualArrivalDate { get; set; }

    /// <summary>
    /// 计划交货时间（天数，整数；默认 30）
    /// </summary>
    public int PlannedDeliveryTime { get; set; } = 30;

    /// <summary>
    /// 最小批量（基本单位数量）
    /// </summary>
    public decimal MinimumLotSize { get; set; } = 0;
`

const csharpNullable = `
    /// <summary>
    /// 来源采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? PurchaseRequestHeaderId { get; set; }

    /// <summary>
    /// 来源采购申请行号（对应 TaktPurchaseRequestLine.LineNumber）
    /// </summary>
    public int? PurchaseRequestLineNumber { get; set; }

    /// <summary>
    /// 来源采购申请编码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.PurchaseRequestCode 联动）
    /// </summary>
    public string? PurchaseRequestCode { get; set; } = string.Empty;

    /// <summary>
    /// 要求到货日期
    /// </summary>
    public DateTime? RequiredArrivalDate { get; set; }

    /// <summary>
    /// 实际到货日期
    /// </summary>
    public DateTime? ActualArrivalDate { get; set; }

    /// <summary>
    /// 计划交货时间（天数，整数；默认 30）
    /// </summary>
    public int? PlannedDeliveryTime { get; set; }

    /// <summary>
    /// 最小批量（基本单位数量）
    /// </summary>
    public decimal? MinimumLotSize { get; set; }
`

const csharpQuery = `
    /// <summary>
    /// 来源采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? PurchaseRequestHeaderId { get; set; }

    /// <summary>
    /// 来源采购申请行号（对应 TaktPurchaseRequestLine.LineNumber）
    /// </summary>
    public int? PurchaseRequestLineNumber { get; set; }

    /// <summary>
    /// 来源采购申请编码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.PurchaseRequestCode 联动）
    /// </summary>
    public string? PurchaseRequestCode { get; set; } = string.Empty;

    /// <summary>
    /// 要求到货日期（范围查询-开始）
    /// </summary>
    public DateTime? RequiredArrivalDateStart { get; set; }

    /// <summary>
    /// 要求到货日期（范围查询-结束）
    /// </summary>
    public DateTime? RequiredArrivalDateEnd { get; set; }

    /// <summary>
    /// 实际到货日期（范围查询-开始）
    /// </summary>
    public DateTime? ActualArrivalDateStart { get; set; }

    /// <summary>
    /// 实际到货日期（范围查询-结束）
    /// </summary>
    public DateTime? ActualArrivalDateEnd { get; set; }

    /// <summary>
    /// 计划交货时间（天数，整数；默认 30）
    /// </summary>
    public int? PlannedDeliveryTime { get; set; }

    /// <summary>
    /// 最小批量（基本单位数量）
    /// </summary>
    public decimal? MinimumLotSize { get; set; }
`

function insertCsharp(source) {
  return source.replace(/public decimal\?? OrderQuantity \{ get; set; \}[^\r\n]*\r?\n/g, (hit, offset) => {
    const head = source.slice(0, offset)
    const classAt = head.lastIndexOf('public class ')
    const classLine = head.slice(classAt, head.indexOf('\n', classAt))
    if (classLine.includes('QueryDto')) return hit + csharpQuery
    if (hit.includes('decimal?')) return hit + csharpNullable
    return hit + csharpFull
  })
}

const tsFull = `
  /**
   * 来源采购申请 ID
   */
  purchaseRequestHeaderId?: string;

  /**
   * 来源采购申请行号
   */
  purchaseRequestLineNumber?: number;

  /**
   * 来源采购申请编码
   */
  purchaseRequestCode?: string;

  /**
   * 要求到货日期
   */
  requiredArrivalDate?: string;

  /**
   * 实际到货日期
   */
  actualArrivalDate?: string;

  /**
   * 计划交货时间（天数）
   */
  plannedDeliveryTime?: number;

  /**
   * 最小批量
   */
  minimumLotSize?: number;
`

const tsQuery = `
  /**
   * 来源采购申请 ID
   */
  purchaseRequestHeaderId?: string;

  /**
   * 来源采购申请行号
   */
  purchaseRequestLineNumber?: number;

  /**
   * 来源采购申请编码
   */
  purchaseRequestCode?: string;

  /**
   * 要求到货日期（范围查询-开始）
   */
  requiredArrivalDateStart?: string;

  /**
   * 要求到货日期（范围查询-结束）
   */
  requiredArrivalDateEnd?: string;

  /**
   * 实际到货日期（范围查询-开始）
   */
  actualArrivalDateStart?: string;

  /**
   * 实际到货日期（范围查询-结束）
   */
  actualArrivalDateEnd?: string;

  /**
   * 计划交货时间（天数）
   */
  plannedDeliveryTime?: number;

  /**
   * 最小批量
   */
  minimumLotSize?: number;
`

function insertTs(source) {
  return source.replace(/orderQuantity\??: number;\r?\n/g, (hit, offset) => {
    const head = source.slice(0, offset)
    const ifaceAt = head.lastIndexOf('export interface ')
    const ifaceLine = head.slice(ifaceAt, head.indexOf('\n', ifaceAt))
    if (ifaceLine.includes('Query')) return hit + tsQuery
    return hit + tsFull
  })
}

const dtoRel = 'backend/src/Takt.Application/Dtos/Logistics/Procurement/TaktPurchaseOrderLineDtos.cs'
let dto = dropSmashed(read(dtoRel), '/// </summary>    /// <summary>')
if (dto.includes('PurchaseRequestHeaderId')) throw new Error('dto still has request fields before insert')
dto = insertCsharp(dto)
write(dtoRel, dto)

const typeRel = 'frontend/src/types/logistics/procurement/purchaseOrderLine.types.ts'
let types = dropSmashedTs(read(typeRel))
if (types.includes('purchaseRequestHeaderId')) throw new Error('types still have request fields before insert')
types = insertTs(types)
write(typeRel, types)

console.log('dto classes', (dto.match(/public class /g) || []).length)
console.log('dto request ids', (dto.match(/PurchaseRequestHeaderId/g) || []).length)
console.log('type ifaces', (types.match(/export interface /g) || []).length)
console.log('type request ids', (types.match(/purchaseRequestHeaderId/g) || []).length)
console.log('smashed dto', dto.includes('</summary>    ///'))
console.log('smashed ts', types.includes('*/  /**'))
