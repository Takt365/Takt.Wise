// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/foundation
// 文件名称：numbering.types.ts
// 创建时间：2026-06-24
// 创建人：Takt365(Auto Generated)
// 功能描述：foundation 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

  /**
   * 起始编码（新增时必填；完整业务编码样例，末段为当前流水号） 如：SO-20250120-000001；生成编码后会更新为最近一次产出编码
   */
  startingNumber: string;

  /**
   * 分隔符（空=段直接拼接；-=连字符分隔，默认 -）
   */
  separator?: string;

  /**
   * 内置（字典 sys_yes_no；0=否 1=是）
   */
  isBuiltIn: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用 0=禁用）
   */
  numberingStatus: number;

  /**
   * 描述说明；可选配置编码段顺序，格式：segments:CompanyCode,DeptCode,PrefixCode,DateSequence（段名为实体属性名）
   */
  numberingDescription?: string;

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

/**
 * NumberingQuery
 * @description 对应后端 TaktNumberingQueryDto
 */
export interface NumberingQuery extends TaktPagedQuery {
  /**
   * /// 租户编码 ///
   */
  tenantCode?: string;

  /**
   * /// 公司代码 ///
   */
  companyCode?: string;

  /**
   * /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容） ///
   */
  cultureCode?: string;

  /**
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码） ///
   */
  plantCode?: string;

  /**
   * /// 规则编码（唯一索引：租户+公司内唯一，见 ix_numbering_code_unique；如 SO, PO, CONTRACT） ///
   */
  ruleCode?: string;

  /**
   * /// 规则名称（如：销售订单号、采购订单号） ///
   */
  ruleName?: string;

  /**
   * /// 单据类型（关联 TaktMenu.MenuName，选项 TaktMenus/tree-options?valueBy=name） ///
   */
  documentType?: string;

  /**
   * /// 部门编码（关联 TaktDept.IsoCode，选项 TaktDepts/iso-tree-options） ///
   */
  deptCode?: string;

  /**
   * /// 前缀编码（如：PUR、SORD、ANN） ///
   */
  prefixCode?: string;

  /**
   * /// 日期格式（字典 sys_numbering_date_format；none/空=不使用日期；yyyy、yyyyMM、yyyyMMdd、yyyyMMddHH；须与 reset_period 粒度匹配） ///
   */
  dateFormat?: string;

  /**
   * /// 流水位数（3=001, 4=0001, 5=00001, 6=000001） ///
   */
  sequenceLength?: number;

  /**
   * /// 流水步长（每次递增的数值，默认1） ///
   */
  sequenceStep?: number;

  /**
   * /// 后缀编码（可选，最多 4 位） ///
   */
  suffixCode?: string;

  /**
   * /// 重置周期（字典 sys_reset_period；DictValue=None|Annually|Monthly|Daily；须与 date_format 粒度匹配） ///
   */
  resetPeriod?: string;

  /**
   * /// 起始编码（新建时为首次应发样例如 2300-CLT-000001；取号后更新为最近一次产出编码） ///
   */
  startingNumber?: string;

  /**
   * /// 分隔符（空=段直接拼接；-=连字符分隔，默认 -） ///
   */
  separator?: string;

  /**
   * /// 内置（字典 sys_yes_no；0=否 1=是） ///
   */
  isBuiltIn?: number;

  /**
   * /// 描述说明；可选配置编码段顺序，格式：segments:CompanyCode,DeptCode,PrefixCode,DateSequence（段名为实体属性名） ///
   */
  numberingDescription?: string;

  /**
   * /// 状态（字典 sys_normal_disable；1=启用 0=禁用） ///
   */
  numberingStatus?: number;

  /**
   * /// 创建时间（范围查询-开始） ///
   */
  createdAtStart?: string;

  /**
   * /// 创建时间（范围查询-结束） ///
   */
  createdAtEnd?: string;

  /**
   * /// 扩展字段JSON ///
   */
  extField?: string;

  /**
   * /// 备注（模糊查询） ///
   */
  remark?: string;
}

/**
 * NumberingCreate
 * @description 对应后端 TaktNumberingCreateDto
 */
export interface NumberingCreate {
  /**
   * /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code） ///
   */
  tenantCode: string;

  /**
   * /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode） ///
   */
  companyCode: string;

  /**
   * /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容） ///
   */
  cultureCode: string;

  /**
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码） ///
   */
  plantCode: string;

  /**
   * /// 规则编码（唯一索引：租户+公司内唯一，见 ix_numbering_code_unique；如 SO, PO, CONTRACT） ///
   */
  ruleCode: string;

  /**
   * /// 规则名称（如：销售订单号、采购订单号） ///
   */
  ruleName: string;

  /**
   * /// 单据类型（关联 TaktMenu.MenuName，选项 TaktMenus/tree-options?valueBy=name） ///
   */
  documentType: string;

  /**
   * /// 部门编码（关联 TaktDept.IsoCode，选项 TaktDepts/iso-tree-options） ///
   */
  deptCode: string;

  /**
   * /// 前缀编码（如：PUR、SORD、ANN） ///
   */
  prefixCode?: string;

  /**
   * /// 日期格式（字典 sys_numbering_date_format；none/空=不使用日期；yyyy、yyyyMM、yyyyMMdd、yyyyMMddHH；须与 reset_period 粒度匹配） ///
   */
  dateFormat?: string;

  /**
   * /// 流水位数（3=001, 4=0001, 5=00001, 6=000001） ///
   */
  sequenceLength: number;

  /**
   * /// 流水步长（每次递增的数值，默认1） ///
   */
  sequenceStep: number;

  /**
   * /// 后缀编码（可选，最多 4 位） ///
   */
  suffixCode?: string;

  /**
   * /// 重置周期（字典 sys_reset_period；DictValue=None|Annually|Monthly|Daily；须与 date_format 粒度匹配） ///
   */
  resetPeriod: string;

  /**
   * /// 起始编码（新建时为首次应发样例如 2300-CLT-000001；取号后更新为最近一次产出编码） ///
   */
  startingNumber: string;

  /**
   * /// 分隔符（空=段直接拼接；-=连字符分隔，默认 -） ///
   */
  separator?: string;

  /**
   * /// 内置（字典 sys_yes_no；0=否 1=是） ///
   */
  isBuiltIn: number;

  /**
   * /// 描述说明；可选配置编码段顺序，格式：segments:CompanyCode,DeptCode,PrefixCode,DateSequence（段名为实体属性名） ///
   */
  numberingDescription?: string;

  /**
   * /// 状态（字典 sys_normal_disable；1=启用 0=禁用） ///
   */
  numberingStatus: number;

  /**
   * /// 扩展字段JSON ///
   */
  extField?: string;

  /**
   * /// 备注 ///
   */
  remark?: string;
}

/**
 * NumberingUpdate
 * @description 对应后端 TaktNumberingUpdateDto
 */
export interface NumberingUpdate extends NumberingCreate {
  /**
   * /// NumberingID（标识要更新的实体） ///
   */
  numberingId: string;
}

/**
 * NumberingPreviewQuery
 * @description 对应后端 TaktNumberingPreviewQueryDto
 */
export interface NumberingPreviewQuery {
  /**
   * /// 规则编码（TaktNumbering.RuleCode） ///
   */
  ruleCode: string;
}
