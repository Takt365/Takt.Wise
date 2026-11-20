// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/serial
// 文件名称：inbound.types.ts
// 创建时间：2026-07-02
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/serial 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 序列号入库主表实体
 * 对应前端 TaktSerialInboundHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 SerialInboundHeader
 * @description 对应后端 TaktSerialInboundHeaderDto
 */
export interface SerialInboundHeader extends CompanyDtoBase {
  /**
   * SerialInboundHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  serialInboundHeaderId: string;

  /**
   * 工厂代码（选项 TaktPlants/options，DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 入库单号（租户+公司+工厂内唯一）
   */
  inboundCode: string;

  /**
   * 入库日期
   */
  inboundDate: string;

  /**
   * 入库类型（字典 logistics_materials_inbound_type；0=采购入库 1=生产入库 2=退货入库 3=调拨入库 4=序列号入库 5=其他）
   */
  inboundType: number;

  /**
   * 仓库编码（关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options）
   */
  warehouseCode: string;

  /**
   * 库位编码（关联 TaktWarehouseBinLocation.LocationCode，选项 TaktWarehouseBinLocations/options）
   */
  locationCode: string;

  /**
   * 总数量
   */
  totalQuantity: number;

  /**
   * 序列号入库明细列表（主子表关系） （子表：TaktSerialInboundLine）
   */
  items?: SerialInboundLine[];

}


/**
 * SerialInboundHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 SerialInboundHeaderQuery
 * @description 对应后端 TaktSerialInboundHeaderQueryDto
 */
export interface SerialInboundHeaderQuery extends TaktPagedQuery {
  /**
   * 租户编码
   */
  tenantCode?: string;

  /**
   * 公司代码
   */
  companyCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options，DictValue=PlantCode）
   */
  plantCode?: string;

  /**
   * 入库单号（租户+公司+工厂内唯一）
   */
  inboundCode?: string;

  /**
   * 入库日期（范围查询-开始）
   */
  inboundDateStart?: string;

  /**
   * 入库日期（范围查询-结束）
   */
  inboundDateEnd?: string;

  /**
   * 入库类型（字典 logistics_materials_inbound_type；0=采购入库 1=生产入库 2=退货入库 3=调拨入库 4=序列号入库 5=其他）
   */
  inboundType?: number;

  /**
   * 仓库编码（关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options）
   */
  warehouseCode?: string;

  /**
   * 库位编码（关联 TaktWarehouseBinLocation.LocationCode，选项 TaktWarehouseBinLocations/options）
   */
  locationCode?: string;

  /**
   * 总数量
   */
  totalQuantity?: number;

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
 * 创建SerialInboundHeader DTO
 * 对应前端 SerialInboundHeaderCreate
 * @description 对应后端 TaktSerialInboundHeaderCreateDto
 */
export interface SerialInboundHeaderCreate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode: string;

  /**
   * 当前公司区域文化 BCP47（登录或公司切换注入，须与 takt_company.default_culture 一致，用于写入校验）
   */
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 工厂代码（选项 TaktPlants/options，DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 入库单号（租户+公司+工厂内唯一）
   */
  inboundCode: string;

  /**
   * 入库日期
   */
  inboundDate: string;

  /**
   * 入库类型（字典 logistics_materials_inbound_type；0=采购入库 1=生产入库 2=退货入库 3=调拨入库 4=序列号入库 5=其他）
   */
  inboundType: number;

  /**
   * 仓库编码（关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options）
   */
  warehouseCode: string;

  /**
   * 库位编码（关联 TaktWarehouseBinLocation.LocationCode，选项 TaktWarehouseBinLocations/options）
   */
  locationCode: string;

  /**
   * 总数量
   */
  totalQuantity: number;

  /**
   * 序列号入库明细列表（主子表关系）（子表，级联保存）
   */
  items?: SerialInboundLineCreate[];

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
 * 更新SerialInboundHeader DTO
 * 继承 TaktSerialInboundHeaderCreateDto，添加 SerialInboundHeaderId 字段
 * 对应前端 SerialInboundHeaderUpdate
 * @description 对应后端 TaktSerialInboundHeaderUpdateDto
 */
export interface SerialInboundHeaderUpdate extends SerialInboundHeaderCreate {
  /**
   * SerialInboundHeaderID（标识要更新的实体）
   */
  serialInboundHeaderId: string;

}


/**
 * SerialInboundHeader 导入模板行 DTO
 * 对应前端 SerialInboundHeaderTemplate
 * @description 对应后端 TaktSerialInboundHeaderTemplateDto
 */
export interface SerialInboundHeaderTemplate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options，DictValue=PlantCode）
   */
  plantCode?: string;

  /**
   * 入库单号（租户+公司+工厂内唯一）
   */
  inboundCode?: string;

  /**
   * 入库日期
   */
  inboundDate?: string;

  /**
   * 入库类型（字典 logistics_materials_inbound_type；0=采购入库 1=生产入库 2=退货入库 3=调拨入库 4=序列号入库 5=其他）
   */
  inboundType?: number;

  /**
   * 仓库编码（关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options）
   */
  warehouseCode?: string;

  /**
   * 库位编码（关联 TaktWarehouseBinLocation.LocationCode，选项 TaktWarehouseBinLocations/options）
   */
  locationCode?: string;

  /**
   * 总数量
   */
  totalQuantity?: number;

  /**
   * 序列号入库明细列表（主子表关系）（子表，级联保存）
   */
  items?: SerialInboundLineCreate[];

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
 * SerialInboundHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 SerialInboundHeaderImport
 * @description 对应后端 TaktSerialInboundHeaderImportDto
 */
export interface SerialInboundHeaderImport {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 当前公司区域文化 BCP47（登录或公司切换注入，须与 takt_company.default_culture 一致，用于写入校验）
   */
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string

  /**
   * 工厂代码（选项 TaktPlants/options，DictValue=PlantCode）
   */
  plantCode?: string;

  /**
   * 入库单号（租户+公司+工厂内唯一）
   */
  inboundCode?: string;

  /**
   * 入库日期
   */
  inboundDate?: string;

  /**
   * 入库类型（字典 logistics_materials_inbound_type；0=采购入库 1=生产入库 2=退货入库 3=调拨入库 4=序列号入库 5=其他）
   */
  inboundType?: number;

  /**
   * 仓库编码（关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options）
   */
  warehouseCode?: string;

  /**
   * 库位编码（关联 TaktWarehouseBinLocation.LocationCode，选项 TaktWarehouseBinLocations/options）
   */
  locationCode?: string;

  /**
   * 总数量
   */
  totalQuantity?: number;

  /**
   * 序列号入库明细列表（主子表关系）（子表，级联保存）
   */
  items?: SerialInboundLineCreate[];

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
 * SerialInboundHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 SerialInboundHeaderExport
 * @description 对应后端 TaktSerialInboundHeaderExportDto
 */
export interface SerialInboundHeaderExport {
  /**
   * SerialInboundHeaderID
   */
  serialInboundHeaderId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options，DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 入库单号（租户+公司+工厂内唯一）
   */
  inboundCode: string;

  /**
   * 入库日期
   */
  inboundDate: string;

  /**
   * 入库类型（字典 logistics_materials_inbound_type；0=采购入库 1=生产入库 2=退货入库 3=调拨入库 4=序列号入库 5=其他）
   */
  inboundType: number;

  /**
   * 仓库编码（关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options）
   */
  warehouseCode: string;

  /**
   * 库位编码（关联 TaktWarehouseBinLocation.LocationCode，选项 TaktWarehouseBinLocations/options）
   */
  locationCode: string;

  /**
   * 总数量
   */
  totalQuantity: number;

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

