// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/utils
// 文件名称：taktExternalNormalize.ts
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：生成页外部输入的唯一归一化入口（表单/API/导出/树响应）。入参 unknown，出参精确类型
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

/** 导出下载元数据（blob 与响应头） */
export interface TaktExportDownload {
  /** 文件内容 */
  blob: Blob
  /** Content-Disposition，没有则为 null */
  contentDisposition: string | null
  /** Content-Type，没有则为 null */
  contentType: string | null
}

/**
 * 判断值是否为普通对象（排除 null 与数组）
 * @param raw 外部输入
 * @returns 是否为记录
 */
export function isUnknownRecord(raw: unknown): raw is Record<string, unknown> {
  return raw != null && typeof raw === 'object' && !Array.isArray(raw)
}

/**
 * 复制为普通记录。非对象返回空对象（表单展开用，不回写原对象）
 * @param raw 外部输入或表单模型
 * @returns 浅拷贝
 */
export function copyUnknownRecord(raw: unknown): Record<string, unknown> {
  if (!isUnknownRecord(raw)) {
    return {}
  }
  return { ...raw }
}

/**
 * 读取对象字段。不是对象时返回 undefined
 * @param record 行或响应
 * @param field 字段名
 * @returns 字段值
 */
export function readRecordField(record: unknown, field: string): unknown {
  if (!field.trim()) {
    return undefined
  }
  if (!isUnknownRecord(record)) {
    return undefined
  }
  return record[field]
}

/**
 * 读取主键/业务 id。只接受非空字符串或有限数字
 * @param record 行数据
 * @param field 主键字段名
 * @returns 字符串 id；缺失时为空串
 */
export function readRecordId(record: unknown, field: string): string {
  const id = readRecordField(record, field)
  if (typeof id === 'string') {
    return id.trim()
  }
  if (typeof id === 'number' && Number.isFinite(id)) {
    return String(id)
  }
  return ''
}

/**
 * 批量读取 id，丢掉空值
 * @param rows 行列表
 * @param field 主键字段名
 * @returns id 列表
 */
export function readRecordIdList(rows: readonly unknown[], field: string): string[] {
  if (!Array.isArray(rows)) {
    return []
  }
  const ids: string[] = []
  for (const row of rows) {
    const id = readRecordId(row, field)
    if (id) {
      ids.push(id)
    }
  }
  return ids
}

/**
 * 把数组收成记录列表。非数组或非对象元素丢弃
 * @param raw 子表字段或列表
 * @returns 记录数组
 */
export function readUnknownRecordList(raw: unknown): Record<string, unknown>[] {
  if (!Array.isArray(raw)) {
    return []
  }
  return raw.filter(isUnknownRecord)
}

/**
 * 从异常取出用户可见消息。没有 message 时用 fallback
 * @param error catch 到的 unknown
 * @param fallback 兜底文案
 * @returns 非空消息或 fallback
 */
export function readErrorMessage(error: unknown, fallback = ''): string {
  if (error instanceof Error && error.message.trim()) {
    return error.message
  }
  if (isUnknownRecord(error)) {
    const message = error.message
    if (typeof message === 'string' && message.trim()) {
      return message
    }
  }
  return fallback
}

/**
 * 归一化导出响应。支持直接 Blob，或 { blob, contentDisposition, contentType }
 * @param raw 导出 API 返回
 * @returns 下载元数据
 * @throws 不是 Blob 且没有 blob 字段时抛错
 */
export function readExportDownload(raw: unknown): TaktExportDownload {
  if (raw instanceof Blob) {
    return {
      blob: raw,
      contentDisposition: null,
      contentType: raw.type ? raw.type : null,
    }
  }
  if (!isUnknownRecord(raw) || !(raw.blob instanceof Blob)) {
    throw new Error('export response is not a blob')
  }
  const disposition = raw.contentDisposition
  const contentType = raw.contentType
  return {
    blob: raw.blob,
    contentDisposition: typeof disposition === 'string' ? disposition : null,
    contentType: typeof contentType === 'string' ? contentType : null,
  }
}

/**
 * 归一化模板/文件响应。支持 Blob，或 { data: Blob }
 * @param raw 模板 API 返回
 * @returns Blob
 * @throws 找不到 Blob 时抛错
 */
export function readTemplateBlob(raw: unknown): Blob {
  if (raw instanceof Blob) {
    return raw
  }
  if (isUnknownRecord(raw) && raw.data instanceof Blob) {
    return raw.data
  }
  throw new Error('template response is not a blob')
}

/**
 * 从树/列表 API 响应取出一层对象数组（数组本身，或 data / Data）
 * 断言只发生在本文件：元素已用 isUnknownRecord 收窄，DTO 接口没有索引签名
 * @param raw 接口响应
 * @returns 对象列表
 */
export function readObjectList<T>(raw: unknown): T[] {
  const source = Array.isArray(raw)
    ? raw
    : (isUnknownRecord(raw) ? (raw.data ?? raw.Data) : undefined)
  if (!Array.isArray(source)) {
    return []
  }
  return source.filter(isUnknownRecord) as T[]
}

/**
 * 去掉 null / undefined，供 filter 做类型收窄
 * @param value 可能为空的元素
 * @returns 是否保留
 */
export function keepPresent<T>(value: T | null | undefined): value is T {
  return value != null
}

/**
 * 生成页表单载荷 → API DTO。唯一适配点
 * 原因：表单模型是 Record，Create/Update 接口没有索引签名，调用 API 前必须在这里收口
 * @param raw 表单 getValues 或行对象
 * @returns 调用方上下文中的 DTO
 * @throws 不是对象时抛错
 */
export function adaptGeneratedRecord<T>(raw: unknown): T {
  if (!isUnknownRecord(raw)) {
    throw new Error('generated payload is not an object')
  }
  return raw as T
}
