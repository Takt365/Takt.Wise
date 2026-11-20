#!/usr/bin/env node
// ========================================
// 项目名称：节拍智控·TaktWise
// 文件名称：fix-quartz-sync-header-line.cjs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：将 Quartz sync_*.sql 中旧主子表名/外键列对齐 Domain Header/Line 实体
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// ========================================

'use strict';

const fs = require('fs');
const path = require('path');

const ROOT = path.resolve(__dirname, '../../backend/src/Takt.WebApi/wwwroot/Quartz');

/** 表名替换（先 item→line / invoice→billing，再父表→header，避免二次污染） */
const TABLE_REPLACEMENTS = [
  ['takt_logistics_sales_condition_item', 'takt_logistics_sales_condition_line'],
  ['takt_logistics_procurement_purchase_condition_item', 'takt_logistics_procurement_purchase_condition_line'],
  ['takt_logistics_sales_invoice_item', 'takt_logistics_sales_billing_line'],
  ['takt_logistics_procurement_purchase_invoice_item', 'takt_logistics_procurement_purchase_invoice_line'],
  ['takt_logistics_procurement_purchase_order_item', 'takt_logistics_procurement_purchase_order_line'],
  ['takt_logistics_sales_order_item', 'takt_logistics_sales_order_line'],
  ['takt_logistics_materials_material_document_item', 'takt_logistics_materials_material_document_line'],
  ['takt_logistics_manufacturing_bom_material_cost_item', 'takt_logistics_manufacturing_bom_material_cost_line'],
  ['takt_logistics_quality_iqc_order_item', 'takt_logistics_quality_iqc_order_line'],
  ['takt_logistics_quality_ipqc_order_item', 'takt_logistics_quality_ipqc_order_line'],
  ['takt_logistics_quality_fqc_order_item', 'takt_logistics_quality_fqc_order_line'],
  ['takt_logistics_quality_customer_complaint_item', 'takt_logistics_quality_customer_complaint_line'],
  ['takt_logistics_sales_invoice', 'takt_logistics_sales_billing_header'],
  ['takt_logistics_procurement_purchase_invoice', 'takt_logistics_procurement_purchase_invoice_header'],
  ['takt_logistics_procurement_purchase_order', 'takt_logistics_procurement_purchase_order_header'],
  ['takt_logistics_sales_order', 'takt_logistics_sales_order_header'],
  ['takt_logistics_materials_material_document', 'takt_logistics_materials_material_document_header'],
  ['takt_logistics_sales_condition', 'takt_logistics_sales_condition_header'],
  ['takt_logistics_procurement_purchase_condition', 'takt_logistics_procurement_purchase_condition_header'],
  ['takt_logistics_manufacturing_bom_material_cost', 'takt_logistics_manufacturing_bom_material_cost_header'],
  ['takt_logistics_quality_iqc_order', 'takt_logistics_quality_iqc_order_header'],
  ['takt_logistics_quality_ipqc_order', 'takt_logistics_quality_ipqc_order_header'],
  ['takt_logistics_quality_fqc_order', 'takt_logistics_quality_fqc_order_header'],
  ['takt_logistics_quality_customer_complaint', 'takt_logistics_quality_customer_complaint_header'],
];

/**
 * 列名替换：仅匹配独立标识符（前后非 [a-z0-9_]）
 * 顺序：先 *_item_id / 更长键，再短 *_id
 */
const COLUMN_REPLACEMENTS = [
  ['sales_condition_item_id', 'sales_condition_line_id'],
  ['purchase_condition_item_id', 'purchase_condition_line_id'],
  ['sales_invoice_id', 'sales_billing_header_id'],
  ['purchase_invoice_id', 'purchase_invoice_header_id'],
  ['material_document_id', 'material_document_header_id'],
  ['purchase_order_id', 'purchase_order_header_id'],
  ['sales_order_id', 'sales_order_header_id'],
  ['sales_condition_id', 'sales_condition_header_id'],
  ['purchase_condition_id', 'purchase_condition_header_id'],
  ['source_ec_id', 'source_ec_header_id'],
];

/** 注释/文案中的语义替换（非 SQL 标识时仍统一） */
const TEXT_REPLACEMENTS = [
  ['SalesInvoice → Item', 'SalesBillingHeader → Line'],
  ['PurchaseCondition → Item', 'PurchaseConditionHeader → Line'],
  ['SalesCondition → Item', 'SalesConditionHeader → Line'],
  ['PurchaseInvoice → Item', 'PurchaseInvoiceHeader → Line'],
  ['PurchaseOrder → Item', 'PurchaseOrderHeader → Line'],
  ['SalesOrder → Item', 'SalesOrderHeader → Line'],
  ['MaterialDocument → Item', 'MaterialDocumentHeader → Line'],
  ['sales_condition_item.', 'sales_condition_line.'],
  ['purchase_condition_item.', 'purchase_condition_line.'],
  ['SourceEcId', 'SourceEcHeaderId'],
];

/**
 * 替换表名（整词；已含 _header/_line/_scale 的不再被父表规则误伤）
 * @param {string} sql
 * @returns {string}
 */
function replaceTables(sql) {
  let out = sql;
  for (const [from, to] of TABLE_REPLACEMENTS) {
    const re = new RegExp(`\\b${escapeRegExp(from)}\\b`, 'g');
    out = out.replace(re, (match, offset, whole) => {
      const after = whole.slice(offset + match.length, offset + match.length + 16);
      // 父表规则：若后面已是 _header/_line/_item/_scale 则跳过（item 已先处理）
      if (
        from.endsWith('_condition') ||
        from.endsWith('_invoice') ||
        from.endsWith('_order') ||
        from.endsWith('_document') ||
        from.endsWith('_material_cost') ||
        from.endsWith('_complaint')
      ) {
        if (/^_(header|line|item|scale|handling)/.test(after)) {
          return match;
        }
      }
      return to;
    });
  }
  return out;
}

/**
 * 替换列名
 * @param {string} sql
 * @returns {string}
 */
function replaceColumns(sql) {
  let out = sql;
  for (const [from, to] of COLUMN_REPLACEMENTS) {
    const re = new RegExp(`\\b${escapeRegExp(from)}\\b`, 'g');
    out = out.replace(re, to);
  }
  return out;
}

/**
 * @param {string} s
 * @returns {string}
 */
function escapeRegExp(s) {
  return s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}

/**
 * @param {string} filePath
 * @returns {{ changed: boolean, hits: string[] }}
 */
function processFile(filePath) {
  const original = fs.readFileSync(filePath, 'utf8');
  let next = original;
  const hits = [];

  const beforeTables = next;
  next = replaceTables(next);
  if (next !== beforeTables) hits.push('tables');

  const beforeCols = next;
  next = replaceColumns(next);
  if (next !== beforeCols) hits.push('columns');

  for (const [from, to] of TEXT_REPLACEMENTS) {
    if (next.includes(from)) {
      next = next.split(from).join(to);
      hits.push(`text:${from}`);
    }
  }

  if (next !== original) {
    fs.writeFileSync(filePath, next, 'utf8');
    return { changed: true, hits: [...new Set(hits)] };
  }
  return { changed: false, hits: [] };
}

function main() {
  const files = fs
    .readdirSync(ROOT)
    .filter((f) => f.endsWith('.sql'))
    .map((f) => path.join(ROOT, f));

  let changedCount = 0;
  for (const file of files) {
    const { changed, hits } = processFile(file);
    if (changed) {
      changedCount += 1;
      console.log(`✅ ${path.basename(file)} ← ${hits.join(', ')}`);
    }
  }
  console.log(`\n完成：修改 ${changedCount} / ${files.length} 个 SQL 文件`);
}

main();
