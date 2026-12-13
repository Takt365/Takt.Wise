// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/procurement
// 文件名称：purchaseForecastHeader.types.ts
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/procurement 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  ApprovalDtoBase,
  TaktPagedQuery
} from '@/types/common.types';
import type { PurchaseForecastLineUpdate } from '@/types/logistics/procurement/purchaseForecastLine.types';

/**
 * Takt采购预测实体（公司级；我方发给供应商的需求预测，结构对齐 TaktSalesForecastHeader；同编码多版靠发出版本号；不进入我方 MDS/MRP 采购计划）
 * 对应前端 TaktPurchaseForecastHeaderDto
 * 继承 TaktApprovalDtoBase
 * 对应前端 PurchaseForecastHeader
 * @description 对应后端 TaktPurchaseForecastHeaderDto
 */
export interface PurchaseForecastHeader extends ApprovalDtoBase {
  /**
   * PurchaseForecastHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  purchaseForecastHeaderId: string;

  /**
   * 采购预测编码（租户+公司+工厂内与发出版本号组合业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购预测编码规则生成并展示，非手输；单据类型菜单：采购预测）
   */
  purchaseForecastCode: string;

  /**
   * 计划编制日期（业务计划日；与发出日期分离）
   */
  planDate: string;

  /**
   * 发出日期（我方将该版采购预测发给供应商的日期；对应销售预测的接收日期）
   */
  sendDate: string;

  /**
   * 发出版本号（同工厂+预测编码下递增；从 1 起；对应销售预测的接收版本号）
   */
  sendVersionNo: number;

  /**
   * 产品（四阶第 1 层；仅允许固定字面量 Product，长度固定 7；服务层写入强制覆盖）
   */
  salesProduct: string;

  /**
   * 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS；四阶第 2 层）
   */
  productCategoryCode: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；四阶第 3 层）
   */
  profitCenterCode?: string;

  /**
   * 机种编码（关联 TaktModelDestination.ModelCode；四阶第 4 层）
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；具体 SKU）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；汇总计划时可为空，DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1?: string;

  /**
   * 计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）
   */
  plannerGroupCode?: string;

  /**
   * 计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）
   */
  plannerGroupName?: string;

  /**
   * 计划总数量（基本单位数量；通常汇总版本 002）
   */
  totalQuantity: number;

  /**
   * 计划总金额
   */
  totalAmount: number;

  /**
   * 已转采购数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 已转采购金额
   */
  convertedAmount: number;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  planStatus: number;

  /**
   * 转换状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus: number;

  /**
   * 计划说明
   */
  planDescription?: string;

  /**
   * 采购预测明细列表（主子表；一行=财年×月计划量 001/002/增减；维度在主表） （子表：TaktPurchaseForecastLine）
   */
  lines?: PurchaseForecastLine[];

}

/**
 * PurchaseForecastHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 PurchaseForecastHeaderQuery
 * @description 对应后端 TaktPurchaseForecastHeaderQueryDto
 */
export interface PurchaseForecastHeaderQuery extends TaktPagedQuery {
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
   * 采购预测编码（租户+公司+工厂内与发出版本号组合业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购预测编码规则生成并展示，非手输；单据类型菜单：采购预测）
   */
  purchaseForecastCode?: string;

  /**
   * 计划编制日期（业务计划日；与发出日期分离）（范围查询-开始）
   */
  planDateStart?: string;

  /**
   * 计划编制日期（业务计划日；与发出日期分离）（范围查询-结束）
   */
  planDateEnd?: string;

  /**
   * 发出日期（我方将该版采购预测发给供应商的日期；对应销售预测的接收日期）（范围查询-开始）
   */
  sendDateStart?: string;

  /**
   * 发出日期（我方将该版采购预测发给供应商的日期；对应销售预测的接收日期）（范围查询-结束）
   */
  sendDateEnd?: string;

  /**
   * 发出版本号（同工厂+预测编码下递增；从 1 起；对应销售预测的接收版本号）
   */
  sendVersionNo?: number;

  /**
   * 产品（四阶第 1 层；仅允许固定字面量 Product，长度固定 7；服务层写入强制覆盖）
   */
  salesProduct?: string;

  /**
   * 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS；四阶第 2 层）
   */
  productCategoryCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；四阶第 3 层）
   */
  profitCenterCode?: string;

  /**
   * 机种编码（关联 TaktModelDestination.ModelCode；四阶第 4 层）
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；具体 SKU）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；汇总计划时可为空，DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1?: string;

  /**
   * 计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）
   */
  plannerGroupCode?: string;

  /**
   * 计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）
   */
  plannerGroupName?: string;

  /**
   * 计划总数量（基本单位数量；通常汇总版本 002）
   */
  totalQuantity?: number;

  /**
   * 计划总金额
   */
  totalAmount?: number;

  /**
   * 已转采购数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 已转采购金额
   */
  convertedAmount?: number;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;
  planStatus?: number;

  /**
   * 转换状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus?: number;

  /**
   * 计划说明
   */
  planDescription?: string;

  /**
   * 审批状态（字典 sys_approval_status；与 TaktApprovalEntityBase.ApprovalStatus 一致）
   */
  approvalStatus?: number;

  /**
   * 发起人ID
   */
  initiatorId?: string;

  /**
   * 发起时间（范围查询-开始）
   */
  initiatedAtStart?: string;

  /**
   * 发起时间（范围查询-结束）
   */
  initiatedAtEnd?: string;

  /**
   * 最终审批人ID
   */
  approvedBy?: string;

  /**
   * 最终审批时间（范围查询-开始）
   */
  approvedAtStart?: string;

  /**
   * 最终审批时间（范围查询-结束）
   */
  approvedAtEnd?: string;

  /**
   * 流程实例 ID
   */
  flowInstanceId?: string;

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
 * 创建PurchaseForecastHeader DTO
 * 对应前端 PurchaseForecastHeaderCreate
 * @description 对应后端 TaktPurchaseForecastHeaderCreateDto
 */
export interface PurchaseForecastHeaderCreate {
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
   * 采购预测编码（租户+公司+工厂内与发出版本号组合业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购预测编码规则生成并展示，非手输；单据类型菜单：采购预测）
   */
  purchaseForecastCode: string;

  /**
   * 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 计划编制日期（业务计划日；与发出日期分离）
   */
  planDate: string;

  /**
   * 发出日期（我方将该版采购预测发给供应商的日期；对应销售预测的接收日期）
   */
  sendDate: string;

  /**
   * 发出版本号（同工厂+预测编码下递增；从 1 起；对应销售预测的接收版本号）
   */
  sendVersionNo: number;

  /**
   * 产品（四阶第 1 层；仅允许固定字面量 Product，长度固定 7；服务层写入强制覆盖）
   */
  salesProduct: string;

  /**
   * 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS；四阶第 2 层）
   */
  productCategoryCode: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；四阶第 3 层）
   */
  profitCenterCode?: string;

  /**
   * 机种编码（关联 TaktModelDestination.ModelCode；四阶第 4 层）
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；具体 SKU）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；汇总计划时可为空，DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1?: string;

  /**
   * 计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）
   */
  plannerGroupCode?: string;

  /**
   * 计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）
   */
  plannerGroupName?: string;

  /**
   * 计划总数量（基本单位数量；通常汇总版本 002）
   */
  totalQuantity: number;

  /**
   * 计划总金额
   */
  totalAmount: number;

  /**
   * 已转采购数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 已转采购金额
   */
  convertedAmount: number;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  planStatus: number;

  /**
   * 转换状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus: number;

  /**
   * 计划说明
   */
  planDescription?: string;

  /**
   * 采购预测明细列表（主子表；一行=财年×月计划量 001/002/增减；维度在主表）（子表，级联保存）
   */
  lines?: PurchaseForecastLineCreate[];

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
 * 更新PurchaseForecastHeader DTO
 * 继承 TaktPurchaseForecastHeaderCreateDto，添加 PurchaseForecastHeaderId 字段
 * 对应前端 PurchaseForecastHeaderUpdate
 * @description 对应后端 TaktPurchaseForecastHeaderUpdateDto
 */
export interface PurchaseForecastHeaderUpdate extends PurchaseForecastHeaderCreate {
  /**
   * PurchaseForecastHeaderID（标识要更新的实体）
   */
  purchaseForecastHeaderId: string;

  /**
   * 采购预测明细列表（主子表；一行=财年×月计划量 001/002/增减；维度在主表）（子表，级联保存）
   */
  lines?: PurchaseForecastLineUpdate[];

}

/**
 * PurchaseForecastHeader 状态更新 DTO
 * 对应前端 PurchaseForecastHeaderStatus
 * @description 对应后端 TaktPurchaseForecastHeaderStatusDto
 */
export interface PurchaseForecastHeaderStatus {
  /**
   * PurchaseForecastHeaderID
   */
  purchaseForecastHeaderId: string;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  planStatus: number;

}

/**
 * PurchaseForecastHeader 导入模板行 DTO
 * 对应前端 PurchaseForecastHeaderTemplate
 * @description 对应后端 TaktPurchaseForecastHeaderTemplateDto
 */
export interface PurchaseForecastHeaderTemplate {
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
   * 采购预测编码（租户+公司+工厂内与发出版本号组合业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购预测编码规则生成并展示，非手输；单据类型菜单：采购预测）
   */
  purchaseForecastCode?: string;

  /**
   * 计划编制日期（业务计划日；与发出日期分离）
   */
  planDate?: string;

  /**
   * 发出日期（我方将该版采购预测发给供应商的日期；对应销售预测的接收日期）
   */
  sendDate?: string;

  /**
   * 发出版本号（同工厂+预测编码下递增；从 1 起；对应销售预测的接收版本号）
   */
  sendVersionNo?: number;

  /**
   * 产品（四阶第 1 层；仅允许固定字面量 Product，长度固定 7；服务层写入强制覆盖）
   */
  salesProduct?: string;

  /**
   * 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS；四阶第 2 层）
   */
  productCategoryCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；四阶第 3 层）
   */
  profitCenterCode?: string;

  /**
   * 机种编码（关联 TaktModelDestination.ModelCode；四阶第 4 层）
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；具体 SKU）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；汇总计划时可为空，DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1?: string;

  /**
   * 计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）
   */
  plannerGroupCode?: string;

  /**
   * 计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）
   */
  plannerGroupName?: string;

  /**
   * 计划总数量（基本单位数量；通常汇总版本 002）
   */
  totalQuantity?: number;

  /**
   * 计划总金额
   */
  totalAmount?: number;

  /**
   * 已转采购数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 已转采购金额
   */
  convertedAmount?: number;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;
  planStatus?: number;

  /**
   * 转换状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus?: number;

  /**
   * 计划说明
   */
  planDescription?: string;

  /**
   * 采购预测明细列表（主子表；一行=财年×月计划量 001/002/增减；维度在主表）（子表，级联保存）
   */
  lines?: PurchaseForecastLineCreate[];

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
 * PurchaseForecastHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 PurchaseForecastHeaderImport
 * @description 对应后端 TaktPurchaseForecastHeaderImportDto
 */
export interface PurchaseForecastHeaderImport {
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
   * 采购预测编码（租户+公司+工厂内与发出版本号组合业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购预测编码规则生成并展示，非手输；单据类型菜单：采购预测）
   */
  purchaseForecastCode?: string;

  /**
   * 计划编制日期（业务计划日；与发出日期分离）
   */
  planDate?: string;

  /**
   * 发出日期（我方将该版采购预测发给供应商的日期；对应销售预测的接收日期）
   */
  sendDate?: string;

  /**
   * 发出版本号（同工厂+预测编码下递增；从 1 起；对应销售预测的接收版本号）
   */
  sendVersionNo?: number;

  /**
   * 产品（四阶第 1 层；仅允许固定字面量 Product，长度固定 7；服务层写入强制覆盖）
   */
  salesProduct?: string;

  /**
   * 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS；四阶第 2 层）
   */
  productCategoryCode?: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；四阶第 3 层）
   */
  profitCenterCode?: string;

  /**
   * 机种编码（关联 TaktModelDestination.ModelCode；四阶第 4 层）
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；具体 SKU）
   */
  materialCode?: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription?: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；汇总计划时可为空，DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1?: string;

  /**
   * 计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）
   */
  plannerGroupCode?: string;

  /**
   * 计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）
   */
  plannerGroupName?: string;

  /**
   * 计划总数量（基本单位数量；通常汇总版本 002）
   */
  totalQuantity?: number;

  /**
   * 计划总金额
   */
  totalAmount?: number;

  /**
   * 已转采购数量（基本单位数量）
   */
  convertedQuantity?: number;

  /**
   * 已转采购金额
   */
  convertedAmount?: number;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  plannedDeliveryTime?: number;
  minOrderQuantity?: number;
  planStatus?: number;

  /**
   * 转换状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus?: number;

  /**
   * 计划说明
   */
  planDescription?: string;

  /**
   * 采购预测明细列表（主子表；一行=财年×月计划量 001/002/增减；维度在主表）（子表，级联保存）
   */
  lines?: PurchaseForecastLineCreate[];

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
 * PurchaseForecastHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PurchaseForecastHeaderExport
 * @description 对应后端 TaktPurchaseForecastHeaderExportDto
 */
export interface PurchaseForecastHeaderExport {
  /**
   * PurchaseForecastHeaderID
   */
  purchaseForecastHeaderId: string;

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
   * 采购预测编码（租户+公司+工厂内与发出版本号组合业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 采购预测编码规则生成并展示，非手输；单据类型菜单：采购预测）
   */
  purchaseForecastCode: string;

  /**
   * 计划编制日期（业务计划日；与发出日期分离）
   */
  planDate: string;

  /**
   * 发出日期（我方将该版采购预测发给供应商的日期；对应销售预测的接收日期）
   */
  sendDate: string;

  /**
   * 发出版本号（同工厂+预测编码下递增；从 1 起；对应销售预测的接收版本号）
   */
  sendVersionNo: number;

  /**
   * 产品（四阶第 1 层；仅允许固定字面量 Product，长度固定 7；服务层写入强制覆盖）
   */
  salesProduct: string;

  /**
   * 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS；四阶第 2 层）
   */
  productCategoryCode: string;

  /**
   * 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode；四阶第 3 层）
   */
  profitCenterCode?: string;

  /**
   * 机种编码（关联 TaktModelDestination.ModelCode；四阶第 4 层）
   */
  modelCode?: string;

  /**
   * 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode；具体 SKU）
   */
  materialCode: string;

  /**
   * 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
   */
  materialDescription: string;

  /**
   * 供应商编码（选项 TaktSuppliers/options；汇总计划时可为空，DictValue=SupplierCode）
   */
  supplierCode?: string;

  /**
   * 供应商名称1（冗余，与 TaktSupplier.SupplierName1 对齐）
   */
  supplierName1?: string;

  /**
   * 计划组编码（选项 TaktApsGroups/options?apsGroupCategory=1；DictValue=ApsGroupCode）
   */
  plannerGroupCode?: string;

  /**
   * 计划组名称（冗余：按 PlannerGroupCode 取 TaktApsGroups.ApsGroupName 联动）
   */
  plannerGroupName?: string;

  /**
   * 计划总数量（基本单位数量；通常汇总版本 002）
   */
  totalQuantity: number;

  /**
   * 计划总金额
   */
  totalAmount: number;

  /**
   * 已转采购数量（基本单位数量）
   */
  convertedQuantity: number;

  /**
   * 已转采购金额
   */
  convertedAmount: number;

  /**
   * 计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）
   */
  planStatus: number;

  /**
   * 转换状态（字典 sys_convert_status；0=未转换，1=部分转换，2=全部转换）
   */
  convertedStatus: number;

  /**
   * 计划说明
   */
  planDescription?: string;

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

