// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/locales/logistics/sales/order
// 文件名称：en-US.ts
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：Sales order page; keys logistics.sales.order.page.*
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

export default {
  page: {
    delivery: 'Ship',
    deliveryConfirmTitle: 'Confirm shipment?',
    deliveryConfirmContent: 'Create a material document (movement type 601) for open SO quantities and ensure FQC.',
    deliverySuccess: 'Shipped',
    proofOfDelivery: 'POD',
    podConfirmTitle: 'Confirm proof of delivery?',
    podConfirmContent: 'Set sales order delivery status to fully delivered.',
    podSuccess: 'POD confirmed',
    createBilling: 'Create Billing',
    billingConfirmTitle: 'Create billing?',
    billingConfirmContent: 'Create a sales billing document from this sales order.',
    billingSuccess: 'Billing created',
    createFqcSuccess: 'FQC ensured',
  },
}
