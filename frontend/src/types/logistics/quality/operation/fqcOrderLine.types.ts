// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/quality/operation
// 文件名称：fqcOrderLine.types.ts
// 创建时间：2026-07-23
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/quality/operation 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * FQC出货检验单明细实体
 * 对应前端 TaktFqcOrderLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 FqcOrderLine
 * @description 对应后端 TaktFqcOrderLineDto
 */
export interface FqcOrderLine extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * FQC检验单 ID（选项 TaktFqcOrderHeaders/options，DictValue=Id）
   */
  fqcOrderHeaderId?: string;

  /**
   * FQC检验单编码（冗余字段，便于查询）
   */
  fqcOrderCode?: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber?: number;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode?: string;

  /**
   * 物料描述（回填：随物料）
   */
  materialDescription?: string;

  /**
   * 批次号
   */
  prodBatch?: string;

  /**
   * 入库数量
   */
  warehouseQuantity?: number;

  /**
   * 检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode）
   */
  standardCode?: string;

  /**
   * 抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）
   */
  samplingSchemeCode?: string;

  /**
   * 检验方式（字典 logistics_quality_inspection_method）
   */
  inspectionMethod?: number;

  /**
   * 抽样数量
   */
  sampleQuantity?: number;

  /**
   * 合格数量
   */
  qualifiedQuantity?: number;

  /**
   * 不合格数量
   */
  unqualifiedQuantity?: number;

  /**
   * 验退数量
   */
  inspectionReturnQuantity?: number;

  /**
   * 抽检序列号
   */
  sampleSerialCode?: string;

  /**
   * 检验说明
   */
  inspectionDescription?: string;

  /**
   * 检验员（选项 TaktEmployeeHeaders/options；DictValue=EmployeeCode）
   */
  inspectorBy?: string;

  /**
   * 检验日期
   */
  inspectionDate?: string;

  /**
   * 判定状态（字典 logistics_quality_judge_status）
   */
  judgeStatus?: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete?: number;

  /**
   * 不良处理记录列表（主子表关系）（子表，级联保存）
   */
  defectHandlings?: FqcDefectHandlingCreate[];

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
 * FqcOrderLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 FqcOrderLineExport
 * @description 对应后端 TaktFqcOrderLineExportDto
 */
export interface FqcOrderLineExport {
  /**
   * FqcOrderLineID
   */
  fqcOrderLineId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * FQC检验单 ID（选项 TaktFqcOrderHeaders/options，DictValue=Id）
   */
  fqcOrderHeaderId: string;

  /**
   * FQC检验单编码（冗余字段，便于查询）
   */
  fqcOrderCode: string;

  /**
   * 行号（项号/序号，固定步长=10）
   */
  lineNumber: number;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
   */
  materialCode: string;

  /**
   * 物料描述（回填：随物料）
   */
  materialDescription: string;

  /**
   * 批次号
   */
  prodBatch?: string;

  /**
   * 入库数量
   */
  warehouseQuantity: number;

  /**
   * 检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode）
   */
  standardCode: string;

  /**
   * 抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode）
   */
  samplingSchemeCode: string;

  /**
   * 检验方式（字典 logistics_quality_inspection_method）
   */
  inspectionMethod: number;

  /**
   * 抽样数量
   */
  sampleQuantity: number;

  /**
   * 合格数量
   */
  qualifiedQuantity: number;

  /**
   * 不合格数量
   */
  unqualifiedQuantity: number;

  /**
   * 验退数量
   */
  inspectionReturnQuantity: number;

  /**
   * 抽检序列号
   */
  sampleSerialCode?: string;

  /**
   * 检验说明
   */
  inspectionDescription?: string;

  /**
   * 检验员（选项 TaktEmployeeHeaders/options；DictValue=EmployeeCode）
   */
  inspectorBy: string;

  /**
   * 检验日期
   */
  inspectionDate: string;

  /**
   * 判定状态（字典 logistics_quality_judge_status）
   */
  judgeStatus: number;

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
 * FqcOrderLineQuery
 * @description 对应后端 TaktFqcOrderLineQueryDto
 */
export interface FqcOrderLineQuery extends TaktPagedQuery {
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
   * /// FQC检验单 ID（选项 TaktFqcOrderHeaders/options，DictValue=Id） ///
   */
  fqcOrderHeaderId?: string;

  /**
   * /// FQC检验单编码（冗余字段，便于查询） ///
   */
  fqcOrderCode?: string;

  /**
   * /// 行号（项号/序号，固定步长=10） ///
   */
  lineNumber?: number;

  /**
   * /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  materialCode?: string;

  /**
   * /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动） ///
   */
  materialDescription?: string;

  /**
   * /// 批次号 ///
   */
  prodBatch?: string;

  /**
   * /// 入库数量 ///
   */
  warehouseQuantity?: number;

  /**
   * /// 检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode） ///
   */
  standardCode?: string;

  /**
   * /// 抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode） ///
   */
  samplingSchemeCode?: string;

  /**
   * /// 检验方式（字典 logistics_quality_inspection_method） ///
   */
  inspectionMethod?: number;

  /**
   * /// 抽样数量 ///
   */
  sampleQuantity?: number;

  /**
   * /// 合格数量 ///
   */
  qualifiedQuantity?: number;

  /**
   * /// 不合格数量 ///
   */
  unqualifiedQuantity?: number;

  /**
   * /// 验退数量 ///
   */
  inspectionReturnQuantity?: number;

  /**
   * /// 抽检序列号 ///
   */
  sampleSerialCode?: string;

  /**
   * /// 检验说明 ///
   */
  inspectionDescription?: string;

  /**
   * /// 检验员（选项 TaktEmployeeHeaders/options；DictValue=EmployeeCode） ///
   */
  inspectorName?: string;

  /**
   * /// 检验日期（范围查询-开始） ///
   */
  inspectionDateStart?: string;

  /**
   * /// 检验日期（范围查询-结束） ///
   */
  inspectionDateEnd?: string;

  /**
   * /// 判定状态（字典 logistics_quality_judge_status） ///
   */
  judgeStatus?: number;

  /**
   * /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废） ///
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
 * FqcOrderLineCreate
 * @description 对应后端 TaktFqcOrderLineCreateDto
 */
export interface FqcOrderLineCreate {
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
   * /// FQC检验单 ID（选项 TaktFqcOrderHeaders/options，DictValue=Id） ///
   */
  fqcOrderHeaderId: string;

  /**
   * /// FQC检验单编码（冗余字段，便于查询） ///
   */
  fqcOrderCode: string;

  /**
   * /// 行号（项号/序号，固定步长=10） ///
   */
  lineNumber: number;

  /**
   * /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode） ///
   */
  materialCode: string;

  /**
   * /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动） ///
   */
  materialDescription: string;

  /**
   * /// 批次号 ///
   */
  prodBatch?: string;

  /**
   * /// 入库数量 ///
   */
  warehouseQuantity: number;

  /**
   * /// 检验标准编码（选项 TaktInspectionStandardHeaders/options；DictValue=StandardCode） ///
   */
  standardCode: string;

  /**
   * /// 抽样方案编码（选项 TaktSamplingSchemes/options；DictValue=SamplingSchemeCode） ///
   */
  samplingSchemeCode: string;

  /**
   * /// 检验方式（字典 logistics_quality_inspection_method） ///
   */
  inspectionMethod: number;

  /**
   * /// 抽样数量 ///
   */
  sampleQuantity: number;

  /**
   * /// 合格数量 ///
   */
  qualifiedQuantity: number;

  /**
   * /// 不合格数量 ///
   */
  unqualifiedQuantity: number;

  /**
   * /// 验退数量 ///
   */
  inspectionReturnQuantity: number;

  /**
   * /// 抽检序列号 ///
   */
  sampleSerialCode?: string;

  /**
   * /// 检验说明 ///
   */
  inspectionDescription?: string;

  /**
   * /// 检验员（选项 TaktEmployeeHeaders/options；DictValue=EmployeeCode） ///
   */
  inspectorName: string;

  /**
   * /// 检验日期 ///
   */
  inspectionDate: string;

  /**
   * /// 判定状态（字典 logistics_quality_judge_status） ///
   */
  judgeStatus: number;

  /**
   * /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废） ///
   */
  isObsolete: number;

  /**
   * /// 不良处理记录列表（主子表关系）（子表，级联保存） ///
   */
  defectHandlings?: FqcDefectHandlingCreate[];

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
 * FqcOrderLineUpdate
 * @description 对应后端 TaktFqcOrderLineUpdateDto
 */
export interface FqcOrderLineUpdate extends FqcOrderLineCreate {
  /**
   * /// FqcOrderLineID（标识要更新的实体） ///
   */
  fqcOrderLineId: string;

  /**
   * /// 不良处理记录列表（主子表关系）（子表，级联保存） ///
   */
  defectHandlings?: FqcDefectHandlingUpdate[];
}
