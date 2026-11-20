// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/sales
// 文件名称：conditionScaleQuantity.types.ts
// 创建时间：2026-09-21
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/sales 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * Takt销售阶梯数量实体（主子表：TaktSalesConditionLine → ScaleQuantities；与价值等级仅差 ScaleQuantity↔ScaleValue）
 * 对应前端 TaktSalesConditionScaleQuantityDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SalesConditionScaleQuantity
 * @description 对应后端 TaktSalesConditionScaleQuantityDto
 */
export interface SalesConditionScaleQuantity extends CompanyDtoBase {
  /**
   * SalesConditionScaleQuantityID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  salesConditionScaleQuantityId: string;

  /**
   * 销售条件行 ID（主子表关系；选项 TaktSalesConditionLines/options，DictValue=Id）
   */
  salesConditionLineId: string;

  /**
   * 销售条件行 名称（填充字段）
   */
  salesConditionLineName?: string;

  /**
   * 定价条件编码（冗余：与明细 SalesConditionCode 一致）
   */
  salesConditionCode: string;

  /**
   * 定价序号（冗余：与明细 SalesConditionSeq 一致，固定步长=10）
   */
  salesConditionSeq: number;

  /**
   * 等级序号（回填：同一明细内阶梯序号，固定步长=10）
   */
  salesScaleSeq: number;

  /**
   * 等级数量（数量等级门槛；对应价值等级表的 ScaleValue）
   */
  scaleQuantity: number;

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
 * SalesConditionScaleQuantity 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 SalesConditionScaleQuantityQuery
 * @description 对应后端 TaktSalesConditionScaleQuantityQueryDto
 */
export interface SalesConditionScaleQuantityQuery extends TaktPagedQuery {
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
   * 销售条件行 ID（主子表关系；选项 TaktSalesConditionLines/options，DictValue=Id）
   */
  salesConditionLineId?: string;

  /**
   * 定价条件编码（冗余：与明细 SalesConditionCode 一致）
   */
  salesConditionCode?: string;

  /**
   * 定价序号（冗余：与明细 SalesConditionSeq 一致，固定步长=10）
   */
  salesConditionSeq?: number;

  /**
   * 等级序号（回填：同一明细内阶梯序号，固定步长=10）
   */
  salesScaleSeq?: number;

  /**
   * 等级数量（数量等级门槛；对应价值等级表的 ScaleValue）
   */
  scaleQuantity?: number;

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
 * 创建SalesConditionScaleQuantity DTO
 * 对应前端 SalesConditionScaleQuantityCreate
 * @description 对应后端 TaktSalesConditionScaleQuantityCreateDto
 */
export interface SalesConditionScaleQuantityCreate {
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
   * 销售条件行 ID（主子表关系；选项 TaktSalesConditionLines/options，DictValue=Id）
   */
  salesConditionLineId: string;

  /**
   * 定价条件编码（冗余：与明细 SalesConditionCode 一致）
   */
  salesConditionCode: string;

  /**
   * 定价序号（冗余：与明细 SalesConditionSeq 一致，固定步长=10）
   */
  salesConditionSeq: number;

  /**
   * 等级序号（回填：同一明细内阶梯序号，固定步长=10）
   */
  salesScaleSeq: number;

  /**
   * 等级数量（数量等级门槛；对应价值等级表的 ScaleValue）
   */
  scaleQuantity: number;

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
 * 更新SalesConditionScaleQuantity DTO
 * 继承 TaktSalesConditionScaleQuantityCreateDto，添加 SalesConditionScaleQuantityId 字段
 * 对应前端 SalesConditionScaleQuantityUpdate
 * @description 对应后端 TaktSalesConditionScaleQuantityUpdateDto
 */
export interface SalesConditionScaleQuantityUpdate extends SalesConditionScaleQuantityCreate {
  /**
   * SalesConditionScaleQuantityID（标识要更新的实体）
   */
  salesConditionScaleQuantityId: string;

}


/**
 * SalesConditionScaleQuantity 作废/撤销作废 DTO
 * 对应前端 SalesConditionScaleQuantityObsolete
 * @description 对应后端 TaktSalesConditionScaleQuantityObsoleteDto
 */
export interface SalesConditionScaleQuantityObsolete {
  /**
   * SalesConditionScaleQuantityID
   */
  salesConditionScaleQuantityId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * SalesConditionScaleQuantity 导入模板行 DTO
 * 对应前端 SalesConditionScaleQuantityTemplate
 * @description 对应后端 TaktSalesConditionScaleQuantityTemplateDto
 */
export interface SalesConditionScaleQuantityTemplate {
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
   * 销售条件行 ID（主子表关系；选项 TaktSalesConditionLines/options，DictValue=Id）
   */
  salesConditionLineId?: string;

  /**
   * 定价条件编码（冗余：与明细 SalesConditionCode 一致）
   */
  salesConditionCode?: string;

  /**
   * 定价序号（冗余：与明细 SalesConditionSeq 一致，固定步长=10）
   */
  salesConditionSeq?: number;

  /**
   * 等级序号（回填：同一明细内阶梯序号，固定步长=10）
   */
  salesScaleSeq?: number;

  /**
   * 等级数量（数量等级门槛；对应价值等级表的 ScaleValue）
   */
  scaleQuantity?: number;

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
 * SalesConditionScaleQuantity 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 SalesConditionScaleQuantityImport
 * @description 对应后端 TaktSalesConditionScaleQuantityImportDto
 */
export interface SalesConditionScaleQuantityImport {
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
   * 销售条件行 ID（主子表关系；选项 TaktSalesConditionLines/options，DictValue=Id）
   */
  salesConditionLineId?: string;

  /**
   * 定价条件编码（冗余：与明细 SalesConditionCode 一致）
   */
  salesConditionCode?: string;

  /**
   * 定价序号（冗余：与明细 SalesConditionSeq 一致，固定步长=10）
   */
  salesConditionSeq?: number;

  /**
   * 等级序号（回填：同一明细内阶梯序号，固定步长=10）
   */
  salesScaleSeq?: number;

  /**
   * 等级数量（数量等级门槛；对应价值等级表的 ScaleValue）
   */
  scaleQuantity?: number;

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
 * SalesConditionScaleQuantity 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SalesConditionScaleQuantityExport
 * @description 对应后端 TaktSalesConditionScaleQuantityExportDto
 */
export interface SalesConditionScaleQuantityExport {
  /**
   * SalesConditionScaleQuantityID
   */
  salesConditionScaleQuantityId: string;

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
   * 销售条件行 ID（主子表关系；选项 TaktSalesConditionLines/options，DictValue=Id）
   */
  salesConditionLineId: string;

  /**
   * 定价条件编码（冗余：与明细 SalesConditionCode 一致）
   */
  salesConditionCode: string;

  /**
   * 定价序号（冗余：与明细 SalesConditionSeq 一致，固定步长=10）
   */
  salesConditionSeq: number;

  /**
   * 等级序号（回填：同一明细内阶梯序号，固定步长=10）
   */
  salesScaleSeq: number;

  /**
   * 等级数量（数量等级门槛；对应价值等级表的 ScaleValue）
   */
  scaleQuantity: number;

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

