// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/procurement
// 文件名称：purchaseConditionScaleValue.types.ts
// 创建时间：2026-10-30
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/procurement 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * Takt采购阶梯价格实体（主子表：TaktPurchaseConditionLine → ScaleValues；与数量等级仅差 ScaleValue↔ScaleQuantity）
 * 对应前端 TaktPurchaseConditionScaleValueDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 PurchaseConditionScaleValue
 * @description 对应后端 TaktPurchaseConditionScaleValueDto
 */
export interface PurchaseConditionScaleValue extends CompanyDtoBase {
  /**
   * PurchaseConditionScaleValueID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseConditionScaleValueId: string;

  /**
   * 采购条件行 ID（主子表关系；选项 TaktPurchaseConditionLines/options，DictValue=Id）
   */
  purchaseConditionLineId: string;

  /**
   * 采购条件行 名称（填充字段）
   */
  purchaseConditionLineName?: string;

  /**
   * 定价条件编码（冗余：与明细 PurchaseConditionCode 一致）
   */
  purchaseConditionCode: string;

  /**
   * 定价序号（冗余：与明细 PurchaseConditionSeq 一致，固定步长=10）
   */
  purchaseConditionSeq: number;

  /**
   * 等级序号（回填：同一明细内阶梯序号，固定步长=10）
   */
  purchaseScaleSeq: number;

  /**
   * 等级值（价值等级门槛；对应数量等级表的 ScaleQuantity）
   */
  scaleValue: number;

  /**
   * 价格
   */
  price: number;

  /**
   * 未税价格（冗余；可由 Price 与税码推算后回写）
   */
  untaxedPrice: number;

  /**
   * 含税价格（冗余；可由 Price 与税码推算后回写）
   */
  taxIncludedPrice: number;

  /**
   * 税费（冗余；含税−未税，打印用）
   */
  taxAmount: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * PurchaseConditionScaleValue 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 PurchaseConditionScaleValueQuery
 * @description 对应后端 TaktPurchaseConditionScaleValueQueryDto
 */
export interface PurchaseConditionScaleValueQuery extends TaktPagedQuery {
  /**
   * 租户编码
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
   */
  plantCode?: string;

  /**
   * 采购条件行 ID（主子表关系；选项 TaktPurchaseConditionLines/options，DictValue=Id）
   */
  purchaseConditionLineId?: string;

  /**
   * 定价条件编码（冗余：与明细 PurchaseConditionCode 一致）
   */
  purchaseConditionCode?: string;

  /**
   * 定价序号（冗余：与明细 PurchaseConditionSeq 一致，固定步长=10）
   */
  purchaseConditionSeq?: number;

  /**
   * 等级序号（回填：同一明细内阶梯序号，固定步长=10）
   */
  purchaseScaleSeq?: number;

  /**
   * 等级值（价值等级门槛；对应数量等级表的 ScaleQuantity）
   */
  scaleValue?: number;

  /**
   * 价格
   */
  price?: number;

  /**
   * 未税价格（冗余；可由 Price 与税码推算后回写）
   */
  untaxedPrice?: number;

  /**
   * 含税价格（冗余；可由 Price 与税码推算后回写）
   */
  taxIncludedPrice?: number;

  /**
   * 税费（冗余；含税−未税，打印用）
   */
  taxAmount?: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

  /**
   * 创建时间（范围查询-开始）
   */
  createdAtStart?: string;

  /**
   * 创建时间（范围查询-结束）
   */
  createdAtEnd?: string;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注（模糊查询）
   */
  remark?: string;

}


/**
 * 创建PurchaseConditionScaleValue DTO
 * 对应前端 PurchaseConditionScaleValueCreate
 * @description 对应后端 TaktPurchaseConditionScaleValueCreateDto
 */
export interface PurchaseConditionScaleValueCreate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode: string;

  /**
   * 采购条件行 ID（主子表关系；选项 TaktPurchaseConditionLines/options，DictValue=Id）
   */
  purchaseConditionLineId: string;

  /**
   * 定价条件编码（冗余：与明细 PurchaseConditionCode 一致）
   */
  purchaseConditionCode: string;

  /**
   * 定价序号（冗余：与明细 PurchaseConditionSeq 一致，固定步长=10）
   */
  purchaseConditionSeq: number;

  /**
   * 等级序号（回填：同一明细内阶梯序号，固定步长=10）
   */
  purchaseScaleSeq: number;

  /**
   * 等级值（价值等级门槛；对应数量等级表的 ScaleQuantity）
   */
  scaleValue: number;

  /**
   * 价格
   */
  price: number;

  /**
   * 未税价格（冗余；可由 Price 与税码推算后回写）
   */
  untaxedPrice: number;

  /**
   * 含税价格（冗余；可由 Price 与税码推算后回写）
   */
  taxIncludedPrice: number;

  /**
   * 税费（冗余；含税−未税，打印用）
   */
  taxAmount: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}


/**
 * 更新PurchaseConditionScaleValue DTO
 * 继承 TaktPurchaseConditionScaleValueCreateDto，添加 PurchaseConditionScaleValueId 字段
 * 对应前端 PurchaseConditionScaleValueUpdate
 * @description 对应后端 TaktPurchaseConditionScaleValueUpdateDto
 */
export interface PurchaseConditionScaleValueUpdate extends PurchaseConditionScaleValueCreate {
  /**
   * PurchaseConditionScaleValueID（标识要更新的实体）
   */
  purchaseConditionScaleValueId: string;

}


/**
 * PurchaseConditionScaleValue 作废/撤销作废 DTO
 * 对应前端 PurchaseConditionScaleValueObsolete
 * @description 对应后端 TaktPurchaseConditionScaleValueObsoleteDto
 */
export interface PurchaseConditionScaleValueObsolete {
  /**
   * PurchaseConditionScaleValueID
   */
  purchaseConditionScaleValueId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * PurchaseConditionScaleValue 导入模板行 DTO
 * 对应前端 PurchaseConditionScaleValueTemplate
 * @description 对应后端 TaktPurchaseConditionScaleValueTemplateDto
 */
export interface PurchaseConditionScaleValueTemplate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 采购条件行 ID（主子表关系；选项 TaktPurchaseConditionLines/options，DictValue=Id）
   */
  purchaseConditionLineId?: string;

  /**
   * 定价条件编码（冗余：与明细 PurchaseConditionCode 一致）
   */
  purchaseConditionCode?: string;

  /**
   * 定价序号（冗余：与明细 PurchaseConditionSeq 一致，固定步长=10）
   */
  purchaseConditionSeq?: number;

  /**
   * 等级序号（回填：同一明细内阶梯序号，固定步长=10）
   */
  purchaseScaleSeq?: number;

  /**
   * 等级值（价值等级门槛；对应数量等级表的 ScaleQuantity）
   */
  scaleValue?: number;

  /**
   * 价格
   */
  price?: number;

  /**
   * 未税价格（冗余；可由 Price 与税码推算后回写）
   */
  untaxedPrice?: number;

  /**
   * 含税价格（冗余；可由 Price 与税码推算后回写）
   */
  taxIncludedPrice?: number;

  /**
   * 税费（冗余；含税−未税，打印用）
   */
  taxAmount?: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}


/**
 * PurchaseConditionScaleValue 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 PurchaseConditionScaleValueImport
 * @description 对应后端 TaktPurchaseConditionScaleValueImportDto
 */
export interface PurchaseConditionScaleValueImport {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 采购条件行 ID（主子表关系；选项 TaktPurchaseConditionLines/options，DictValue=Id）
   */
  purchaseConditionLineId?: string;

  /**
   * 定价条件编码（冗余：与明细 PurchaseConditionCode 一致）
   */
  purchaseConditionCode?: string;

  /**
   * 定价序号（冗余：与明细 PurchaseConditionSeq 一致，固定步长=10）
   */
  purchaseConditionSeq?: number;

  /**
   * 等级序号（回填：同一明细内阶梯序号，固定步长=10）
   */
  purchaseScaleSeq?: number;

  /**
   * 等级值（价值等级门槛；对应数量等级表的 ScaleQuantity）
   */
  scaleValue?: number;

  /**
   * 价格
   */
  price?: number;

  /**
   * 未税价格（冗余；可由 Price 与税码推算后回写）
   */
  untaxedPrice?: number;

  /**
   * 含税价格（冗余；可由 Price 与税码推算后回写）
   */
  taxIncludedPrice?: number;

  /**
   * 税费（冗余；含税−未税，打印用）
   */
  taxAmount?: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}


/**
 * PurchaseConditionScaleValue 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PurchaseConditionScaleValueExport
 * @description 对应后端 TaktPurchaseConditionScaleValueExportDto
 */
export interface PurchaseConditionScaleValueExport {
  /**
   * PurchaseConditionScaleValueID
   */
  purchaseConditionScaleValueId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string;

  /**
   * 采购条件行 ID（主子表关系；选项 TaktPurchaseConditionLines/options，DictValue=Id）
   */
  purchaseConditionLineId: string;

  /**
   * 定价条件编码（冗余：与明细 PurchaseConditionCode 一致）
   */
  purchaseConditionCode: string;

  /**
   * 定价序号（冗余：与明细 PurchaseConditionSeq 一致，固定步长=10）
   */
  purchaseConditionSeq: number;

  /**
   * 等级序号（回填：同一明细内阶梯序号，固定步长=10）
   */
  purchaseScaleSeq: number;

  /**
   * 等级值（价值等级门槛；对应数量等级表的 ScaleQuantity）
   */
  scaleValue: number;

  /**
   * 价格
   */
  price: number;

  /**
   * 未税价格（冗余；可由 Price 与税码推算后回写）
   */
  untaxedPrice: number;

  /**
   * 含税价格（冗余；可由 Price 与税码推算后回写）
   */
  taxIncludedPrice: number;

  /**
   * 税费（冗余；含税−未税，打印用）
   */
  taxAmount: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

  /**
   * 创建时间
   */
  createdAt: string;

}

