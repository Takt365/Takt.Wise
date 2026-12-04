// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/locales/logistics/sales/sales-price-deviation
// 文件名称：zh-CN.ts
// 创建时间：2026-09-20
// 创建人：Takt365(Cursor AI)
// 功能描述：销售价偏离页静态文案；引用键 logistics.sales.sales-price-deviation.page.*
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

export default {
  page: {
    title: '销售价偏离',
    tabs: {
      po: 'PO价偏离',
      billing: 'billing价偏离',
    },
    periodRange: '订单期间',
    periodRangeBilling: '开票期间',
    selectPlantRequired: '请选择工厂代码',
    selectPeriodRequired: '请选择期间',
    selectCustomerMaterialRequired: '期间超过一个月时，请选择客户和物料',
    filter: {
      all: '全部',
      changed: '有涨跌',
    },
    summary: '命中 {count} 行（无SCR {noScr} · 单价不在价目 {absent}；同生效周期含条件行/数量等级/价值等级）',
    export: '清单导出',
    exportSuccess: '清单导出成功',
    exportFailed: '清单导出失败',
    exportEmpty: '暂无数据可导出，请先查询',
    columns: {
      plantCode: '工厂',
      salesOrderCode: '销售订单',
      billingDocumentCode: '开票凭证',
      billingDate: '开票日期',
      quantity: '数量',
      billingUnitPrice: '开票单价',
      scrValidPeriod: 'SCR生效周期',
      deviationPercent: '价差比',
      lineNumber: '行号',
      orderDate: '订单日期',
      pricingDate: '价格日期',
      customerCode: '客户',
      materialCode: '物料编码',
      materialDescription: '物料描述',
      currencyCode: '币种',
      orderQuantity: '数量',
      soNormalizedUnitPrice: 'SO折算单价',
      matchReason: '原因',
      scrValidFrom: 'SCR有效起',
      scrValidTo: 'SCR有效止',
      scrSalesConditionCodes: 'SCR条件',
      scrPricesText: 'SCR价格',
      closestScrNormalizedUnitPrice: '最近SCR折算单价',
      deviationAmount: '偏离金额',
      deviationTrend: '方向',
    },
    reason: {
      noScr: '同周期无SCR',
      priceAbsent: '单价不在价目中',
    },
    trend: {
      up: '偏高',
      down: '偏低',
    },
  },
};
