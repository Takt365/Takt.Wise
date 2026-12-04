// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/maintenance
// 文件名称：equipment.types.ts
// 创建时间：2026-06-23
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/maintenance 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * Takt工厂设备实体
 * 对应前端 TaktEquipmentDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 Equipment
 * @description 对应后端 TaktEquipmentDto
 */
export interface Equipment extends CompanyDtoBase {

  /**
   * 设备编码（唯一索引：租户+公司+工厂内唯一，见 ix_equipment_code_unique）
   */
  EquipCode?: string;

  /**
   * 设备名称
   */
  equipmentName?: string;

  /**
   * 是否固定资产（字典 sys_yes_no；0=否 1=是）
   */
  isFixedAsset?: number;

  /**
   * 固定资产 ID（选项 TaktAssets/options；DictValue=Id）
   */
  assetId?: string;

  /**
   * 资产代码（冗余）
   */
  assetCode?: string;

  /**
   * 资产名称（冗余）
   */
  assetName?: string;

  /**
   * 登录设备（0=生产设备，1=检测设备，2=辅助设备，3=办公设备，4=其他设备）
   */
  equipmentType?: number;

  /**
   * 设备型号
   */
  equipmentModel?: string;

  /**
   * 设备规格
   */
  EquipSpecification?: string;

  /**
   * 设备品牌
   */
  EquipBrand?: string;

  /**
   * 制造商
   */
  manufacturer?: string;

  /**
   * 经销商
   */
  dealerBy?: string;

  /**
   * 序列号/出厂编码
   */
  serialNumber?: string;

  /**
   * 所属车间
   */
  workshopBy?: string;

  /**
   * 所属产线
   */
  productionLineBy?: string;

  /**
   * 所属工位
   */
  workstationBy?: string;

  /**
   * 所属部门
   */
  deptBy?: string;

  /**
   * 安置位置（物理场所 Placement Location；详细位置描述；≠ 物料库位 BinLocation）
   */
  placementLocation?: string;

  /**
   * 负责人
   */
  responsibleUserBy?: string;

  /**
   * 操作人
   */
  operatorBy?: string;

  /**
   * 购买日期
   */
  purchaseDate?: string;

  /**
   * 安装日期
   */
  installationDate?: string;

  /**
   * 启用日期
   */
  startDate?: string;

  /**
   * 保修开始日期
   */
  warrantyStartDate?: string;

  /**
   * 保修结束日期
   */
  warrantyEndDate?: string;

  /**
   * 保修类型（字典 sys_warranty_type）
   */
  warrantyType?: number;

  /**
   * 保修服务商/厂商
   */
  warrantyProvider?: string;

  /**
   * 保修合同编码
   */
  warrantyContractCode?: string;

  /**
   * 服务电话
   */
  serviceHotline?: string;

  /**
   * 服务邮箱
   */
  serviceEmail?: string;

  /**
   * 维保到期日
   */
  maintenanceValidTo?: string;

  /**
   * 上次维保日期
   */
  lastMaintenanceDate?: string;

  /**
   * 下次维保日期
   */
  nextMaintenanceDate?: string;

  /**
   * 保修/维保说明
   */
  warrantyRemark?: string;

  /**
   * 设备原值（精确到分，存储为整数，单位为分）
   */
  equipmentOriginalValue?: number;

  /**
   * 设备技术参数（JSON格式，存储设备技术参数配置）
   */
  technicalParameters?: string;

  /**
   * 设备图片（JSON格式，存储设备图片URL列表）
   */
  equipmentImages?: string;

  /**
   * 设备文档（JSON格式，存储设备文档ID列表）
   */
  equipmentDocuments?: string;

  /**
   * 是否关键设备（0=否，1=是）
   */
  isCritical?: number;

  /**
   * 保修状态（0=无保修，1=保修期内，2=保修期外，3=延保中）
   */
  warrantyStatus?: number;

  /**
   * 设备状态（字典 sys_equipment_status）
   */
  equipmentStatus?: number;

  /**
   * 维护通知单列表（子表，级联保存）
   */
  maintenanceNotifications?: MaintenanceNotificationCreate[];

  /**
   * 维护工单列表（子表，级联保存）
   */
  maintenanceTicketHeaders?: MaintenanceTicketHeaderCreate[];

  /**
   * 维护履历列表（由维护工单完工归档生成，只读）（子表，级联保存）
   */
  maintenanceHistories?: MaintenanceHistoryCreate[];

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
 * Equipment 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 EquipmentExport
 * @description 对应后端 TaktEquipmentExportDto
 */
export interface EquipmentExport {
  /**
   * EquipmentID
   */
  equipmentId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（不可空）
   */
  plantCode: string;

  /**
   * 设备编码（唯一索引：租户+公司+工厂内唯一，见 ix_equipment_code_unique）
   */
  EquipCode: string;

  /**
   * 设备名称
   */
  equipmentName: string;

  /**
   * 是否固定资产（字典 sys_yes_no；0=否 1=是）
   */
  isFixedAsset?: number;

  /**
   * 固定资产 ID（选项 TaktAssets/options；DictValue=Id）
   */
  assetId?: string;

  /**
   * 资产代码（冗余）
   */
  assetCode?: string;

  /**
   * 资产名称（冗余）
   */
  assetName?: string;

  /**
   * 登录设备（0=生产设备，1=检测设备，2=辅助设备，3=办公设备，4=其他设备）
   */
  equipmentType: number;

  /**
   * 设备型号
   */
  equipmentModel?: string;

  /**
   * 设备规格
   */
  EquipSpecification?: string;

  /**
   * 设备品牌
   */
  EquipBrand?: string;

  /**
   * 制造商
   */
  manufacturer?: string;

  /**
   * 经销商
   */
  dealerBy?: string;

  /**
   * 序列号/出厂编码
   */
  serialNumber?: string;

  /**
   * 所属车间
   */
  workshopBy?: string;

  /**
   * 所属产线
   */
  productionLineBy?: string;

  /**
   * 所属工位
   */
  workstationBy?: string;

  /**
   * 所属部门
   */
  deptBy?: string;

  /**
   * 安置位置（物理场所 Placement Location；详细位置描述；≠ 物料库位 BinLocation）
   */
  placementLocation?: string;

  /**
   * 负责人
   */
  responsibleUserBy?: string;

  /**
   * 操作人
   */
  operatorBy?: string;

  /**
   * 购买日期
   */
  purchaseDate?: string;

  /**
   * 安装日期
   */
  installationDate?: string;

  /**
   * 启用日期
   */
  startDate?: string;

  /**
   * 保修开始日期
   */
  warrantyStartDate?: string;

  /**
   * 保修结束日期
   */
  warrantyEndDate?: string;

  /**
   * 保修类型（字典 sys_warranty_type）
   */
  warrantyType?: number;

  /**
   * 保修服务商/厂商
   */
  warrantyProvider?: string;

  /**
   * 保修合同编码
   */
  warrantyContractCode?: string;

  /**
   * 服务电话
   */
  serviceHotline?: string;

  /**
   * 服务邮箱
   */
  serviceEmail?: string;

  /**
   * 维保到期日
   */
  maintenanceValidTo?: string;

  /**
   * 上次维保日期
   */
  lastMaintenanceDate?: string;

  /**
   * 下次维保日期
   */
  nextMaintenanceDate?: string;

  /**
   * 保修/维保说明
   */
  warrantyRemark?: string;

  /**
   * 设备原值（精确到分，存储为整数，单位为分）
   */
  equipmentOriginalValue: number;

  /**
   * 设备技术参数（JSON格式，存储设备技术参数配置）
   */
  technicalParameters?: string;

  /**
   * 设备图片（JSON格式，存储设备图片URL列表）
   */
  equipmentImages?: string;

  /**
   * 设备文档（JSON格式，存储设备文档ID列表）
   */
  equipmentDocuments?: string;

  /**
   * 是否关键设备（0=否，1=是）
   */
  isCritical: number;

  /**
   * 保修状态（0=无保修，1=保修期内，2=保修期外，3=延保中）
   */
  warrantyStatus: number;

  /**
   * 设备状态（字典 sys_equipment_status）
   */
  equipmentStatus: number;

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
 * EquipmentQuery
 * @description 对应后端 TaktEquipmentQueryDto
 */
export interface EquipmentQuery extends TaktPagedQuery {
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
   * /// 设备编码（唯一索引：租户+公司+工厂内唯一，见 ix_equipment_code_unique） ///
   */
  equipCode?: string;

  /**
   * /// 设备名称 ///
   */
  equipmentName?: string;

  /**
   * /// 是否固定资产（字典 sys_yes_no；0=否 1=是） ///
   */
  isFixedAsset?: number;

  /**
   * /// 固定资产 ID（选项 TaktAssets/options；DictValue=Id） ///
   */
  assetId?: string;

  /**
   * /// 资产代码（冗余：按 AssetId 取 TaktAsset.AssetCode 联动） ///
   */
  assetCode?: string;

  /**
   * /// 资产名称（冗余：按 AssetId 取 TaktAsset.AssetName 联动） ///
   */
  assetName?: string;

  /**
   * /// 登录设备（0=生产设备，1=检测设备，2=辅助设备，3=办公设备，4=其他设备） ///
   */
  equipmentType?: number;

  /**
   * /// 设备型号 ///
   */
  equipmentModel?: string;

  /**
   * /// 设备规格 ///
   */
  equipSpecification?: string;

  /**
   * /// 设备品牌 ///
   */
  equipBrand?: string;

  /**
   * /// 制造商 ///
   */
  manufacturer?: string;

  /**
   * /// 经销商 ///
   */
  dealerBy?: string;

  /**
   * /// 序列号/出厂编码 ///
   */
  serialNumber?: string;

  /**
   * /// 所属车间 ///
   */
  workshopBy?: string;

  /**
   * /// 所属产线 ///
   */
  productionLineBy?: string;

  /**
   * /// 所属工位 ///
   */
  workstationBy?: string;

  /**
   * /// 所属部门 ///
   */
  deptName?: string;

  /**
   * /// 安置位置（物理场所 Placement Location；详细位置描述；≠ 物料库位 BinLocation） ///
   */
  placementLocation?: string;

  /**
   * /// 负责人 ///
   */
  responsibleUserName?: string;

  /**
   * /// 操作人 ///
   */
  operatorEmployeeName?: string;

  /**
   * /// 购买日期（范围查询-开始） ///
   */
  purchaseDateStart?: string;

  /**
   * /// 购买日期（范围查询-结束） ///
   */
  purchaseDateEnd?: string;

  /**
   * /// 安装日期（范围查询-开始） ///
   */
  installationDateStart?: string;

  /**
   * /// 安装日期（范围查询-结束） ///
   */
  installationDateEnd?: string;

  /**
   * /// 启用日期（范围查询-开始） ///
   */
  startDateStart?: string;

  /**
   * /// 启用日期（范围查询-结束） ///
   */
  startDateEnd?: string;

  /**
   * /// 保修开始日期（范围查询-开始） ///
   */
  warrantyStartDateStart?: string;

  /**
   * /// 保修开始日期（范围查询-结束） ///
   */
  warrantyStartDateEnd?: string;

  /**
   * /// 保修结束日期（范围查询-开始） ///
   */
  warrantyEndDateStart?: string;

  /**
   * /// 保修结束日期（范围查询-结束） ///
   */
  warrantyEndDateEnd?: string;

  /**
   * /// 设备原值（精确到分，存储为整数，单位为分） ///
   */
  equipmentOriginalValue?: number;

  /**
   * /// 设备技术参数（JSON格式，存储设备技术参数配置） ///
   */
  technicalParameters?: string;

  /**
   * /// 设备图片（JSON格式，存储设备图片URL列表） ///
   */
  equipmentImages?: string;

  /**
   * /// 设备文档（JSON格式，存储设备文档ID列表） ///
   */
  equipmentDocuments?: string;

  /**
   * /// 是否关键设备（0=否，1=是） ///
   */
  isCritical?: number;

  /**
   * /// 保修状态（0=无保修，1=保修期内，2=保修期外，3=延保中） ///
   */
  warrantyStatus?: number;

  /**
   * /// 设备状态（字典 sys_equipment_status） ///
   */
  equipmentStatus?: number;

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
 * EquipmentCreate
 * @description 对应后端 TaktEquipmentCreateDto
 */
export interface EquipmentCreate {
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
   * /// 设备编码（唯一索引：租户+公司+工厂内唯一，见 ix_equipment_code_unique） ///
   */
  equipCode: string;

  /**
   * /// 设备名称 ///
   */
  equipmentName: string;

  /**
   * /// 是否固定资产（字典 sys_yes_no；0=否 1=是） ///
   */
  isFixedAsset: number;

  /**
   * /// 固定资产 ID（选项 TaktAssets/options；DictValue=Id） ///
   */
  assetId?: string;

  /**
   * /// 资产代码（冗余：按 AssetId 取 TaktAsset.AssetCode 联动） ///
   */
  assetCode?: string;

  /**
   * /// 资产名称（冗余：按 AssetId 取 TaktAsset.AssetName 联动） ///
   */
  assetName?: string;

  /**
   * /// 登录设备（0=生产设备，1=检测设备，2=辅助设备，3=办公设备，4=其他设备） ///
   */
  equipmentType: number;

  /**
   * /// 设备型号 ///
   */
  equipmentModel?: string;

  /**
   * /// 设备规格 ///
   */
  equipSpecification?: string;

  /**
   * /// 设备品牌 ///
   */
  equipBrand?: string;

  /**
   * /// 制造商 ///
   */
  manufacturer?: string;

  /**
   * /// 经销商 ///
   */
  dealerBy?: string;

  /**
   * /// 序列号/出厂编码 ///
   */
  serialNumber?: string;

  /**
   * /// 所属车间 ///
   */
  workshopBy?: string;

  /**
   * /// 所属产线 ///
   */
  productionLineBy?: string;

  /**
   * /// 所属工位 ///
   */
  workstationBy?: string;

  /**
   * /// 所属部门 ///
   */
  deptName?: string;

  /**
   * /// 安置位置（物理场所 Placement Location；详细位置描述；≠ 物料库位 BinLocation） ///
   */
  placementLocation?: string;

  /**
   * /// 负责人 ///
   */
  responsibleUserName?: string;

  /**
   * /// 操作人 ///
   */
  operatorEmployeeName?: string;

  /**
   * /// 购买日期 ///
   */
  purchaseDate?: string;

  /**
   * /// 安装日期 ///
   */
  installationDate?: string;

  /**
   * /// 启用日期 ///
   */
  startDate?: string;

  /**
   * /// 保修开始日期 ///
   */
  warrantyStartDate?: string;

  /**
   * /// 保修结束日期 ///
   */
  warrantyEndDate?: string;

  /**
   * /// 保修类型（字典 sys_warranty_type） ///
   */
  warrantyType: number;

  /**
   * /// 保修服务商/厂商 ///
   */
  warrantyProvider?: string;

  /**
   * /// 保修合同编码 ///
   */
  warrantyContractCode?: string;

  /**
   * /// 服务电话 ///
   */
  serviceHotline?: string;

  /**
   * /// 服务邮箱 ///
   */
  serviceEmail?: string;

  /**
   * /// 维保到期日 ///
   */
  maintenanceValidTo?: string;

  /**
   * /// 上次维保日期 ///
   */
  lastMaintenanceDate?: string;

  /**
   * /// 下次维保日期 ///
   */
  nextMaintenanceDate?: string;

  /**
   * /// 保修/维保说明 ///
   */
  warrantyRemark?: string;

  /**
   * /// 设备原值（精确到分，存储为整数，单位为分） ///
   */
  equipmentOriginalValue: number;

  /**
   * /// 设备技术参数（JSON格式，存储设备技术参数配置） ///
   */
  technicalParameters?: string;

  /**
   * /// 设备图片（JSON格式，存储设备图片URL列表） ///
   */
  equipmentImages?: string;

  /**
   * /// 设备文档（JSON格式，存储设备文档ID列表） ///
   */
  equipmentDocuments?: string;

  /**
   * /// 是否关键设备（0=否，1=是） ///
   */
  isCritical: number;

  /**
   * /// 保修状态（0=无保修，1=保修期内，2=保修期外，3=延保中） ///
   */
  warrantyStatus: number;

  /**
   * /// 设备状态（字典 sys_equipment_status） ///
   */
  equipmentStatus: number;

  /**
   * /// 维护通知单列表（子表，级联保存） ///
   */
  maintenanceNotifications?: MaintenanceNotificationCreate[];

  /**
   * /// 维护工单列表（子表，级联保存） ///
   */
  maintenanceTicketHeaders?: MaintenanceTicketHeaderCreate[];

  /**
   * /// 维护履历列表（由维护工单完工归档生成，只读）（子表，级联保存） ///
   */
  maintenanceHistories?: MaintenanceHistoryCreate[];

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
 * EquipmentUpdate
 * @description 对应后端 TaktEquipmentUpdateDto
 */
export interface EquipmentUpdate extends EquipmentCreate {
  /**
   * /// EquipmentID（标识要更新的实体） ///
   */
  equipmentId: string;

  /**
   * /// 维护通知单列表（子表，级联保存） ///
   */
  maintenanceNotifications?: MaintenanceNotificationUpdate[];

  /**
   * /// 维护工单列表（子表，级联保存） ///
   */
  maintenanceTicketHeaders?: MaintenanceTicketHeaderUpdate[];

  /**
   * /// 维护履历列表（由维护工单完工归档生成，只读）（子表，级联保存） ///
   */
  maintenanceHistories?: MaintenanceHistoryUpdate[];
}
