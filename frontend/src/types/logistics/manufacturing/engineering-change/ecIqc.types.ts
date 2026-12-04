// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/engineering-change
// 文件名称：ecIqc.types.ts
// 创建时间：2026-09-08
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/engineering-change 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

  /**
   * 新品检验（字典 sys_yes_no；0=否 1=是；冗余：来自 TaktEcDetail.EcNewRequiresInspection）
   */
  ecNewRequiresInspection: number;

  /**
   * 部门编码（TaktDept.DeptCode；本表固定课别）
   */
  deptCode: string;

  /**
   * 部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）
   */
  deptName?: string;

  /**
   * 是否实施（0=否 1=是，字典 sys_yes_no）
   */
  isImplemented: number;

  /**
   * 执行内容（物料:检验单10位:序号4位:PASS; 多行；缺省 4300000000:0010）
   */
  execContent?: string;

  /**
   * 检验日期
   */
  inspectionDate?: string;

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

/**
 * EcIqcQuery
 * @description 对应后端 TaktEcIqcQueryDto
 */
export interface EcIqcQuery extends TaktPagedQuery {
  /**
   * /// 租户编码 ///
   */
  tenantCode?: string;

  /**
   * /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode） ///
   */
  companyCode?: string;

  /**
   * /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容） ///
   */
  cultureCode?: string;

  /**
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode） ///
   */
  plantCode?: string;

  /**
   * /// 行号（项号/序号，固定步长=10） ///
   */
  lineNumber?: number;

  /**
   * /// 停产状态（字典 logistics_discontinued_status）。同设变下任意成品未停产时为 Z0，全部停产时取保留明细状态。 ///
   */
  discontinuedStatus?: string;

  /**
   * /// 设变单号（冗余：来自 TaktEcDetail.EcCode） ///
   */
  ecCode?: string;

  /**
   * /// 机种编码组（同设变下需检验明细的机种编码，分号分隔；ntext） ///
   */
  ecModelCodeGroup?: string;

  /**
   * /// 根物料编码组（同设变下需检验明细的根物料编码，分号分隔；ntext） ///
   */
  ecRootMaterialCodeGroup?: string;

  /**
   * /// 新物料编码组（同设变下全部新品检验物料编码，分号分隔；ntext） ///
   */
  ecNewMaterialCodeGroup?: string;

  /**
   * /// 新品检验（检查；冗余：来自保留明细；落行为 1） ///
   */
  ecNewRequiresInspection?: number;

  /**
   * /// 是否实施（0=否 1=是，字典 sys_yes_no） ///
   */
  isImplemented?: number;

  /**
   * /// 检验日期（范围查询-开始） ///
   */
  inspectionDateStart?: string;

  /**
   * /// 检验日期（范围查询-结束） ///
   */
  inspectionDateEnd?: string;

  /**
   * /// 执行内容（按新物料编码组拆行：物料:检验单10位:序号4位:PASS; 多行组合；缺省 4300000000:0010；nvarchar(max)） ///
   */
  execContent?: string;

  /**
   * /// 部门编码（TaktDept.DeptCode；本表固定课别） ///
   */
  deptCode?: string;

  /**
   * /// 部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动） ///
   */
  deptName?: string;

  /**
   * /// 实施范围（冗余：来自 TaktEcDetail.EcImplScope） ///
   */
  ecImplScope?: number;

  /**
   * /// 控制范围（字典 logistics_manufacturing_ec_control_scope_category；受检固定按设变 DictValue=3） ///
   */
  ecControlScope?: number;

  /**
   * /// 执行行去重键（受检为设变单号；同一键的明细共用本行。ntext） ///
   */
  ecGrainKey?: string;

  /**
   * /// 是否作废（字典 sys_yes_no；0=否 1=是） ///
   */
  isObsolete?: number;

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
 * EcIqcCreate
 * @description 对应后端 TaktEcIqcCreateDto
 */
export interface EcIqcCreate {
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
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入） ///
   */
  plantCode: string;

  /**
   * /// 行号（项号/序号，固定步长=10） ///
   */
  lineNumber: number;

  /**
   * /// 停产状态（字典 logistics_discontinued_status）。同设变下任意成品未停产时为 Z0，全部停产时取保留明细状态。 ///
   */
  discontinuedStatus: string;

  /**
   * /// 设变单号（冗余：来自 TaktEcDetail.EcCode） ///
   */
  ecCode: string;

  /**
   * /// 机种编码组（同设变下需检验明细的机种编码，分号分隔；ntext） ///
   */
  ecModelCodeGroup: string;

  /**
   * /// 根物料编码组（同设变下需检验明细的根物料编码，分号分隔；ntext） ///
   */
  ecRootMaterialCodeGroup: string;

  /**
   * /// 新物料编码组（同设变下全部新品检验物料编码，分号分隔；ntext） ///
   */
  ecNewMaterialCodeGroup: string;

  /**
   * /// 新品检验（检查；冗余：来自保留明细；落行为 1） ///
   */
  ecNewRequiresInspection: number;

  /**
   * /// 是否实施（0=否 1=是，字典 sys_yes_no） ///
   */
  isImplemented: number;

  /**
   * /// 检验日期 ///
   */
  inspectionDate?: string;

  /**
   * /// 执行内容（按新物料编码组拆行：物料:检验单10位:序号4位:PASS; 多行组合；缺省 4300000000:0010；nvarchar(max)） ///
   */
  execContent?: string;

  /**
   * /// 部门编码（TaktDept.DeptCode；本表固定课别） ///
   */
  deptCode: string;

  /**
   * /// 部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动） ///
   */
  deptName: string;

  /**
   * /// 实施范围（冗余：来自 TaktEcDetail.EcImplScope） ///
   */
  ecImplScope: number;

  /**
   * /// 控制范围（字典 logistics_manufacturing_ec_control_scope_category；受检固定按设变 DictValue=3） ///
   */
  ecControlScope: number;

  /**
   * /// 执行行去重键（受检为设变单号；同一键的明细共用本行。ntext） ///
   */
  ecGrainKey: string;

  /**
   * /// 是否作废（字典 sys_yes_no；0=否 1=是） ///
   */
  isObsolete: number;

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
 * EcIqcUpdate
 * @description 对应后端 TaktEcIqcUpdateDto
 */
export interface EcIqcUpdate extends EcIqcCreate {
  /**
   * /// EcIqcID（标识要更新的实体） ///
   */
  ecIqcId: string;
}
