// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/output
// 文件名称：pcbaOutputLine.types.ts
// 创建时间：2026-11-13
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/output 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * PCBA明细实体（按 PCBA日报ID + 生产班组 + 班次 + PCB板别 + 面板别 + 行号唯一）
 * 对应前端 TaktPcbaOutputLineDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 PcbaOutputLine
 * @description 对应后端 TaktPcbaOutputLineDto
 */
export interface PcbaOutputLine extends CompanyDtoBase {
  /**
   * PcbaOutputLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  pcbaOutputLineId: string;

  /**
   * PCBA日报ID（主表主键；与租户、TeamCode、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键；序列化为 string 以避免 Javascript 精度问题）
   */
  pcbaOutputHeaderId: string;

  /**
   * PCBA日报名称（填充字段）
   */
  pcbaOutputHeaderName?: string;

  /**
   * 工单号（冗余字段,便于查询）
   */
  prodOrderCode: string;

  /**
   * 行号（项号/序号，固定步长=10；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、PanelSide 组成唯一键）
   */
  lineNumber: number;

  /**
   * 生产时段（PCBA 存工作中心 WorkCenter，新增时按物料查 TaktStandardOperationTime 自动生成）
   */
  timePeriod: string;

  /**
   * 生产班组（选项 TaktProductionTeams/options?teamCategory=P；DictValue=TeamCode，ExtValue=PlantCode；与租户、PcbaOutputHeaderId、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键）
   */
  teamCode: string;

  /**
   * 生产设备编码（选项 TaktProductionEquipments/options；DictValue=Id）
   */
  prodEquipCode: string;

  /**
   * 直接人员
   */
  directLabor: number;

  /**
   * 间接人员
   */
  indirectLabor: number;

  /**
   * 班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班；与租户、PcbaOutputHeaderId、TeamCode、PcbBoardType、PanelSide、LineNumber 组成唯一键）
   */
  shiftNo: number;

  /**
   * 标准工时(分钟)（回填：按工作中心查询 TaktStandardOperationTime 转换工时）
   */
  stdMinutes: number;

  /**
   * 人员标准产能（计算结果：DirectLabor×60÷StdMinutes×标准生产稼动率）
   */
  stdLaborCapacity: number;

  /**
   * 标准点数（PCBA 专用，按工作中心回填）
   */
  stdShorts: number;

  /**
   * 设备标准产能（计算结果：60÷StdMinutes×设备时间稼动率）
   */
  stdEquipmentCapacity: number;

  /**
   * PCB板别（字典 logistics_manufacturing_pcba_function；存 DictLabel；UI 提交由前端 dict-type 转换；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PanelSide、LineNumber 组成唯一键）
   */
  pcbBoardType: string;

  /**
   * 面板别（字典 logistics_manufacturing_pcba_side_category；存 DictValue：b= B面 t= T面；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、LineNumber 组成唯一键）
   */
  panelSide: string;

  /**
   * 批次数量
   */
  batchQty: number;

  /**
   * 当日完成数
   */
  dailyCompletedQty: number;

  /**
   * 累计完成数（计算结果：同工单号+班次+PCB板别+面板别桶内全部明细当日完成数合计）
   */
  totalCompletedQty: number;

  /**
   * 完成状态（计算结果：字典 logistics_manufacturing_pcba_completed_status；0=未完成 1=部分完成 2=已完成；按累计完成数与批次数量比较）
   */
  completedStatus: number;

  /**
   * 序列号（明细级）
   */
  serialCode: string;

  /**
   * 不良台数
   */
  defectCount: number;

  /**
   * 报废台数
   */
  scrapCount: number;

  /**
   * 报废原因（自由文本；Length=500，与同表停线原因、未达成原因同长）
   */
  scrapReason?: string;

  /**
   * 停线时间(分钟)
   */
  downtimeMinutes: number;

  /**
   * 停线原因（字典 logistics_manufacturing_stop_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填停线说明）
   */
  downtimeReason?: string;

  /**
   * 停线说明（停线原因选定后的补充详细说明）
   */
  downtimeDescription?: string;

  /**
   * 投入工数(分钟)（计算结果：明细 DirectLabor×60）
   */
  inputMinutes: number;

  /**
   * 实际工时(分钟)（计算结果：MixedProd=0 时投入工时-停线时间；MixedProd≠0 时报工工时-停线时间）
   */
  actualMinutes: number;

  /**
   * 修工数(分钟)
   */
  repairMinutes: number;

  /**
   * 手插仕损(分钟)
   */
  handInsertLossMinutes: number;

  /**
   * 修正仕损(分钟)
   */
  correctionLossMinutes: number;

  /**
   * 切换次数
   */
  switchCount: number;

  /**
   * 切换时间(分钟)
   */
  switchTime: number;

  /**
   * 切停机时间(分钟)
   */
  stopTime: number;

  /**
   * 总工数(分钟)
   */
  totalMinutes: number;

  /**
   * 未达成原因（字典 logistics_manufacturing_nonachievement_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填未达成说明）
   */
  unachievedReason?: string;

  /**
   * 未达成说明（未达成原因选定后的补充详细说明）
   */
  unachievedDescription?: string;

  /**
   * 报工工时(分钟)
   */
  confirmMinutes: number;

  /**
   * 混合生产（0=非混合；N=此生产时段内另有N笔报工）
   */
  mixedProd: number;

  /**
   * 达成率(%)（计算结果：当日完成数÷明细人员标准产能×100%；标准产能为0时取0）
   */
  achievementRate: number;

  /**
   * 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

  /**
   * PCBA日报（主表） （主表：TaktPcbaOutputHeader）
   */
  pcbaOutputHeader?: PcbaOutputHeader;

}


/**
 * PcbaOutputLine 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 PcbaOutputLineQuery
 * @description 对应后端 TaktPcbaOutputLineQueryDto
 */
export interface PcbaOutputLineQuery extends TaktPagedQuery {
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
   * PCBA日报ID（主表主键；与租户、TeamCode、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键；序列化为 string 以避免 Javascript 精度问题）
   */
  pcbaOutputHeaderId?: string;

  /**
   * 工单号（冗余字段,便于查询）
   */
  prodOrderCode?: string;

  /**
   * 行号（项号/序号，固定步长=10；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、PanelSide 组成唯一键）
   */
  lineNumber?: number;

  /**
   * 生产时段（PCBA 存工作中心 WorkCenter，新增时按物料查 TaktStandardOperationTime 自动生成）
   */
  timePeriod?: string;

  /**
   * 生产班组（选项 TaktProductionTeams/options?teamCategory=P；DictValue=TeamCode，ExtValue=PlantCode；与租户、PcbaOutputHeaderId、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键）
   */
  teamCode?: string;

  /**
   * 生产设备编码（选项 TaktProductionEquipments/options；DictValue=Id）
   */
  prodEquipCode?: string;

  /**
   * 直接人员
   */
  directLabor?: number;

  /**
   * 间接人员
   */
  indirectLabor?: number;

  /**
   * 班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班；与租户、PcbaOutputHeaderId、TeamCode、PcbBoardType、PanelSide、LineNumber 组成唯一键）
   */
  shiftNo?: number;

  /**
   * 标准工时(分钟)（回填：按工作中心查询 TaktStandardOperationTime 转换工时）
   */
  stdMinutes?: number;

  /**
   * 人员标准产能（计算结果：DirectLabor×60÷StdMinutes×标准生产稼动率）
   */
  stdLaborCapacity?: number;

  /**
   * 标准点数（PCBA 专用，按工作中心回填）
   */
  stdShorts?: number;

  /**
   * 设备标准产能（计算结果：60÷StdMinutes×设备时间稼动率）
   */
  stdEquipmentCapacity?: number;

  /**
   * PCB板别（字典 logistics_manufacturing_pcba_function；存 DictLabel；UI 提交由前端 dict-type 转换；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PanelSide、LineNumber 组成唯一键）
   */
  pcbBoardType?: string;

  /**
   * 面板别（字典 logistics_manufacturing_pcba_side_category；存 DictValue：b= B面 t= T面；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、LineNumber 组成唯一键）
   */
  panelSide?: string;

  /**
   * 批次数量
   */
  batchQty?: number;

  /**
   * 当日完成数
   */
  dailyCompletedQty?: number;

  /**
   * 累计完成数（计算结果：同工单号+班次+PCB板别+面板别桶内全部明细当日完成数合计）
   */
  totalCompletedQty?: number;

  /**
   * 完成状态（计算结果：字典 logistics_manufacturing_pcba_completed_status；0=未完成 1=部分完成 2=已完成；按累计完成数与批次数量比较）
   */
  completedStatus?: number;

  /**
   * 序列号（明细级）
   */
  serialCode?: string;

  /**
   * 不良台数
   */
  defectCount?: number;

  /**
   * 报废台数
   */
  scrapCount?: number;

  /**
   * 报废原因（自由文本；Length=500，与同表停线原因、未达成原因同长）
   */
  scrapReason?: string;

  /**
   * 停线时间(分钟)
   */
  downtimeMinutes?: number;

  /**
   * 停线原因（字典 logistics_manufacturing_stop_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填停线说明）
   */
  downtimeReason?: string;

  /**
   * 停线说明（停线原因选定后的补充详细说明）
   */
  downtimeDescription?: string;

  /**
   * 投入工数(分钟)（计算结果：明细 DirectLabor×60）
   */
  inputMinutes?: number;

  /**
   * 实际工时(分钟)（计算结果：MixedProd=0 时投入工时-停线时间；MixedProd≠0 时报工工时-停线时间）
   */
  actualMinutes?: number;

  /**
   * 修工数(分钟)
   */
  repairMinutes?: number;

  /**
   * 手插仕损(分钟)
   */
  handInsertLossMinutes?: number;

  /**
   * 修正仕损(分钟)
   */
  correctionLossMinutes?: number;

  /**
   * 切换次数
   */
  switchCount?: number;

  /**
   * 切换时间(分钟)
   */
  switchTime?: number;

  /**
   * 切停机时间(分钟)
   */
  stopTime?: number;

  /**
   * 总工数(分钟)
   */
  totalMinutes?: number;

  /**
   * 未达成原因（字典 logistics_manufacturing_nonachievement_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填未达成说明）
   */
  unachievedReason?: string;

  /**
   * 未达成说明（未达成原因选定后的补充详细说明）
   */
  unachievedDescription?: string;

  /**
   * 报工工时(分钟)
   */
  confirmMinutes?: number;

  /**
   * 混合生产（0=非混合；N=此生产时段内另有N笔报工）
   */
  mixedProd?: number;

  /**
   * 达成率(%)（计算结果：当日完成数÷明细人员标准产能×100%；标准产能为0时取0）
   */
  achievementRate?: number;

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
 * 创建PcbaOutputLine DTO
 * 对应前端 PcbaOutputLineCreate
 * @description 对应后端 TaktPcbaOutputLineCreateDto
 */
export interface PcbaOutputLineCreate {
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
   * PCBA日报ID（主表主键；与租户、TeamCode、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键；序列化为 string 以避免 Javascript 精度问题）
   */
  pcbaOutputHeaderId: string;

  /**
   * 工单号（冗余字段,便于查询）
   */
  prodOrderCode: string;

  /**
   * 行号（项号/序号，固定步长=10；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、PanelSide 组成唯一键）
   */
  lineNumber: number;

  /**
   * 生产时段（PCBA 存工作中心 WorkCenter，新增时按物料查 TaktStandardOperationTime 自动生成）
   */
  timePeriod: string;

  /**
   * 生产班组（选项 TaktProductionTeams/options?teamCategory=P；DictValue=TeamCode，ExtValue=PlantCode；与租户、PcbaOutputHeaderId、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键）
   */
  teamCode: string;

  /**
   * 生产设备编码（选项 TaktProductionEquipments/options；DictValue=Id）
   */
  prodEquipCode: string;

  /**
   * 直接人员
   */
  directLabor: number;

  /**
   * 间接人员
   */
  indirectLabor: number;

  /**
   * 班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班；与租户、PcbaOutputHeaderId、TeamCode、PcbBoardType、PanelSide、LineNumber 组成唯一键）
   */
  shiftNo: number;

  /**
   * 标准工时(分钟)（回填：按工作中心查询 TaktStandardOperationTime 转换工时）
   */
  stdMinutes: number;

  /**
   * 人员标准产能（计算结果：DirectLabor×60÷StdMinutes×标准生产稼动率）
   */
  stdLaborCapacity: number;

  /**
   * 标准点数（PCBA 专用，按工作中心回填）
   */
  stdShorts: number;

  /**
   * 设备标准产能（计算结果：60÷StdMinutes×设备时间稼动率）
   */
  stdEquipmentCapacity: number;

  /**
   * PCB板别（字典 logistics_manufacturing_pcba_function；存 DictLabel；UI 提交由前端 dict-type 转换；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PanelSide、LineNumber 组成唯一键）
   */
  pcbBoardType: string;

  /**
   * 面板别（字典 logistics_manufacturing_pcba_side_category；存 DictValue：b= B面 t= T面；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、LineNumber 组成唯一键）
   */
  panelSide: string;

  /**
   * 批次数量
   */
  batchQty: number;

  /**
   * 当日完成数
   */
  dailyCompletedQty: number;

  /**
   * 累计完成数（计算结果：同工单号+班次+PCB板别+面板别桶内全部明细当日完成数合计）
   */
  totalCompletedQty: number;

  /**
   * 完成状态（计算结果：字典 logistics_manufacturing_pcba_completed_status；0=未完成 1=部分完成 2=已完成；按累计完成数与批次数量比较）
   */
  completedStatus: number;

  /**
   * 序列号（明细级）
   */
  serialCode: string;

  /**
   * 不良台数
   */
  defectCount: number;

  /**
   * 报废台数
   */
  scrapCount: number;

  /**
   * 报废原因（自由文本；Length=500，与同表停线原因、未达成原因同长）
   */
  scrapReason?: string;

  /**
   * 停线时间(分钟)
   */
  downtimeMinutes: number;

  /**
   * 停线原因（字典 logistics_manufacturing_stop_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填停线说明）
   */
  downtimeReason?: string;

  /**
   * 停线说明（停线原因选定后的补充详细说明）
   */
  downtimeDescription?: string;

  /**
   * 投入工数(分钟)（计算结果：明细 DirectLabor×60）
   */
  inputMinutes: number;

  /**
   * 实际工时(分钟)（计算结果：MixedProd=0 时投入工时-停线时间；MixedProd≠0 时报工工时-停线时间）
   */
  actualMinutes: number;

  /**
   * 修工数(分钟)
   */
  repairMinutes: number;

  /**
   * 手插仕损(分钟)
   */
  handInsertLossMinutes: number;

  /**
   * 修正仕损(分钟)
   */
  correctionLossMinutes: number;

  /**
   * 切换次数
   */
  switchCount: number;

  /**
   * 切换时间(分钟)
   */
  switchTime: number;

  /**
   * 切停机时间(分钟)
   */
  stopTime: number;

  /**
   * 总工数(分钟)
   */
  totalMinutes: number;

  /**
   * 未达成原因（字典 logistics_manufacturing_nonachievement_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填未达成说明）
   */
  unachievedReason?: string;

  /**
   * 未达成说明（未达成原因选定后的补充详细说明）
   */
  unachievedDescription?: string;

  /**
   * 报工工时(分钟)
   */
  confirmMinutes: number;

  /**
   * 混合生产（0=非混合；N=此生产时段内另有N笔报工）
   */
  mixedProd: number;

  /**
   * 达成率(%)（计算结果：当日完成数÷明细人员标准产能×100%；标准产能为0时取0）
   */
  achievementRate: number;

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
 * 更新PcbaOutputLine DTO
 * 继承 TaktPcbaOutputLineCreateDto，添加 PcbaOutputLineId 字段
 * 对应前端 PcbaOutputLineUpdate
 * @description 对应后端 TaktPcbaOutputLineUpdateDto
 */
export interface PcbaOutputLineUpdate extends PcbaOutputLineCreate {
  /**
   * PcbaOutputLineID（标识要更新的实体）
   */
  pcbaOutputLineId: string;

}


/**
 * PcbaOutputLine 状态更新 DTO
 * 对应前端 PcbaOutputLineStatus
 * @description 对应后端 TaktPcbaOutputLineStatusDto
 */
export interface PcbaOutputLineStatus {
  /**
   * PcbaOutputLineID
   */
  pcbaOutputLineId: string;

  /**
   * 完成状态（计算结果：字典 logistics_manufacturing_pcba_completed_status；0=未完成 1=部分完成 2=已完成；按累计完成数与批次数量比较）
   */
  completedStatus: number;

}


/**
 * PcbaOutputLine 作废/撤销作废 DTO
 * 对应前端 PcbaOutputLineObsolete
 * @description 对应后端 TaktPcbaOutputLineObsoleteDto
 */
export interface PcbaOutputLineObsolete {
  /**
   * PcbaOutputLineID
   */
  pcbaOutputLineId: string;

  /**
   * 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
   */
  isObsolete: number;

}


/**
 * PcbaOutputLine 导入模板行 DTO
 * 对应前端 PcbaOutputLineTemplate
 * @description 对应后端 TaktPcbaOutputLineTemplateDto
 */
export interface PcbaOutputLineTemplate {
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
   * PCBA日报ID（主表主键；与租户、TeamCode、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键；序列化为 string 以避免 Javascript 精度问题）
   */
  pcbaOutputHeaderId?: string;

  /**
   * 工单号（冗余字段,便于查询）
   */
  prodOrderCode?: string;

  /**
   * 行号（项号/序号，固定步长=10；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、PanelSide 组成唯一键）
   */
  lineNumber?: number;

  /**
   * 生产时段（PCBA 存工作中心 WorkCenter，新增时按物料查 TaktStandardOperationTime 自动生成）
   */
  timePeriod?: string;

  /**
   * 生产班组（选项 TaktProductionTeams/options?teamCategory=P；DictValue=TeamCode，ExtValue=PlantCode；与租户、PcbaOutputHeaderId、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键）
   */
  teamCode?: string;

  /**
   * 生产设备编码（选项 TaktProductionEquipments/options；DictValue=Id）
   */
  prodEquipCode?: string;

  /**
   * 直接人员
   */
  directLabor?: number;

  /**
   * 间接人员
   */
  indirectLabor?: number;

  /**
   * 班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班；与租户、PcbaOutputHeaderId、TeamCode、PcbBoardType、PanelSide、LineNumber 组成唯一键）
   */
  shiftNo?: number;

  /**
   * 标准工时(分钟)（回填：按工作中心查询 TaktStandardOperationTime 转换工时）
   */
  stdMinutes?: number;

  /**
   * 人员标准产能（计算结果：DirectLabor×60÷StdMinutes×标准生产稼动率）
   */
  stdLaborCapacity?: number;

  /**
   * 标准点数（PCBA 专用，按工作中心回填）
   */
  stdShorts?: number;

  /**
   * 设备标准产能（计算结果：60÷StdMinutes×设备时间稼动率）
   */
  stdEquipmentCapacity?: number;

  /**
   * PCB板别（字典 logistics_manufacturing_pcba_function；存 DictLabel；UI 提交由前端 dict-type 转换；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PanelSide、LineNumber 组成唯一键）
   */
  pcbBoardType?: string;

  /**
   * 面板别（字典 logistics_manufacturing_pcba_side_category；存 DictValue：b= B面 t= T面；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、LineNumber 组成唯一键）
   */
  panelSide?: string;

  /**
   * 批次数量
   */
  batchQty?: number;

  /**
   * 当日完成数
   */
  dailyCompletedQty?: number;

  /**
   * 累计完成数（计算结果：同工单号+班次+PCB板别+面板别桶内全部明细当日完成数合计）
   */
  totalCompletedQty?: number;

  /**
   * 完成状态（计算结果：字典 logistics_manufacturing_pcba_completed_status；0=未完成 1=部分完成 2=已完成；按累计完成数与批次数量比较）
   */
  completedStatus?: number;

  /**
   * 序列号（明细级）
   */
  serialCode?: string;

  /**
   * 不良台数
   */
  defectCount?: number;

  /**
   * 报废台数
   */
  scrapCount?: number;

  /**
   * 报废原因（自由文本；Length=500，与同表停线原因、未达成原因同长）
   */
  scrapReason?: string;

  /**
   * 停线时间(分钟)
   */
  downtimeMinutes?: number;

  /**
   * 停线原因（字典 logistics_manufacturing_stop_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填停线说明）
   */
  downtimeReason?: string;

  /**
   * 停线说明（停线原因选定后的补充详细说明）
   */
  downtimeDescription?: string;

  /**
   * 投入工数(分钟)（计算结果：明细 DirectLabor×60）
   */
  inputMinutes?: number;

  /**
   * 实际工时(分钟)（计算结果：MixedProd=0 时投入工时-停线时间；MixedProd≠0 时报工工时-停线时间）
   */
  actualMinutes?: number;

  /**
   * 修工数(分钟)
   */
  repairMinutes?: number;

  /**
   * 手插仕损(分钟)
   */
  handInsertLossMinutes?: number;

  /**
   * 修正仕损(分钟)
   */
  correctionLossMinutes?: number;

  /**
   * 切换次数
   */
  switchCount?: number;

  /**
   * 切换时间(分钟)
   */
  switchTime?: number;

  /**
   * 切停机时间(分钟)
   */
  stopTime?: number;

  /**
   * 总工数(分钟)
   */
  totalMinutes?: number;

  /**
   * 未达成原因（字典 logistics_manufacturing_nonachievement_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填未达成说明）
   */
  unachievedReason?: string;

  /**
   * 未达成说明（未达成原因选定后的补充详细说明）
   */
  unachievedDescription?: string;

  /**
   * 报工工时(分钟)
   */
  confirmMinutes?: number;

  /**
   * 混合生产（0=非混合；N=此生产时段内另有N笔报工）
   */
  mixedProd?: number;

  /**
   * 达成率(%)（计算结果：当日完成数÷明细人员标准产能×100%；标准产能为0时取0）
   */
  achievementRate?: number;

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
 * PcbaOutputLine 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 PcbaOutputLineImport
 * @description 对应后端 TaktPcbaOutputLineImportDto
 */
export interface PcbaOutputLineImport {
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
   * PCBA日报ID（主表主键；与租户、TeamCode、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键；序列化为 string 以避免 Javascript 精度问题）
   */
  pcbaOutputHeaderId?: string;

  /**
   * 工单号（冗余字段,便于查询）
   */
  prodOrderCode?: string;

  /**
   * 行号（项号/序号，固定步长=10；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、PanelSide 组成唯一键）
   */
  lineNumber?: number;

  /**
   * 生产时段（PCBA 存工作中心 WorkCenter，新增时按物料查 TaktStandardOperationTime 自动生成）
   */
  timePeriod?: string;

  /**
   * 生产班组（选项 TaktProductionTeams/options?teamCategory=P；DictValue=TeamCode，ExtValue=PlantCode；与租户、PcbaOutputHeaderId、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键）
   */
  teamCode?: string;

  /**
   * 生产设备编码（选项 TaktProductionEquipments/options；DictValue=Id）
   */
  prodEquipCode?: string;

  /**
   * 直接人员
   */
  directLabor?: number;

  /**
   * 间接人员
   */
  indirectLabor?: number;

  /**
   * 班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班；与租户、PcbaOutputHeaderId、TeamCode、PcbBoardType、PanelSide、LineNumber 组成唯一键）
   */
  shiftNo?: number;

  /**
   * 标准工时(分钟)（回填：按工作中心查询 TaktStandardOperationTime 转换工时）
   */
  stdMinutes?: number;

  /**
   * 人员标准产能（计算结果：DirectLabor×60÷StdMinutes×标准生产稼动率）
   */
  stdLaborCapacity?: number;

  /**
   * 标准点数（PCBA 专用，按工作中心回填）
   */
  stdShorts?: number;

  /**
   * 设备标准产能（计算结果：60÷StdMinutes×设备时间稼动率）
   */
  stdEquipmentCapacity?: number;

  /**
   * PCB板别（字典 logistics_manufacturing_pcba_function；存 DictLabel；UI 提交由前端 dict-type 转换；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PanelSide、LineNumber 组成唯一键）
   */
  pcbBoardType?: string;

  /**
   * 面板别（字典 logistics_manufacturing_pcba_side_category；存 DictValue：b= B面 t= T面；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、LineNumber 组成唯一键）
   */
  panelSide?: string;

  /**
   * 批次数量
   */
  batchQty?: number;

  /**
   * 当日完成数
   */
  dailyCompletedQty?: number;

  /**
   * 累计完成数（计算结果：同工单号+班次+PCB板别+面板别桶内全部明细当日完成数合计）
   */
  totalCompletedQty?: number;

  /**
   * 完成状态（计算结果：字典 logistics_manufacturing_pcba_completed_status；0=未完成 1=部分完成 2=已完成；按累计完成数与批次数量比较）
   */
  completedStatus?: number;

  /**
   * 序列号（明细级）
   */
  serialCode?: string;

  /**
   * 不良台数
   */
  defectCount?: number;

  /**
   * 报废台数
   */
  scrapCount?: number;

  /**
   * 报废原因（自由文本；Length=500，与同表停线原因、未达成原因同长）
   */
  scrapReason?: string;

  /**
   * 停线时间(分钟)
   */
  downtimeMinutes?: number;

  /**
   * 停线原因（字典 logistics_manufacturing_stop_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填停线说明）
   */
  downtimeReason?: string;

  /**
   * 停线说明（停线原因选定后的补充详细说明）
   */
  downtimeDescription?: string;

  /**
   * 投入工数(分钟)（计算结果：明细 DirectLabor×60）
   */
  inputMinutes?: number;

  /**
   * 实际工时(分钟)（计算结果：MixedProd=0 时投入工时-停线时间；MixedProd≠0 时报工工时-停线时间）
   */
  actualMinutes?: number;

  /**
   * 修工数(分钟)
   */
  repairMinutes?: number;

  /**
   * 手插仕损(分钟)
   */
  handInsertLossMinutes?: number;

  /**
   * 修正仕损(分钟)
   */
  correctionLossMinutes?: number;

  /**
   * 切换次数
   */
  switchCount?: number;

  /**
   * 切换时间(分钟)
   */
  switchTime?: number;

  /**
   * 切停机时间(分钟)
   */
  stopTime?: number;

  /**
   * 总工数(分钟)
   */
  totalMinutes?: number;

  /**
   * 未达成原因（字典 logistics_manufacturing_nonachievement_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填未达成说明）
   */
  unachievedReason?: string;

  /**
   * 未达成说明（未达成原因选定后的补充详细说明）
   */
  unachievedDescription?: string;

  /**
   * 报工工时(分钟)
   */
  confirmMinutes?: number;

  /**
   * 混合生产（0=非混合；N=此生产时段内另有N笔报工）
   */
  mixedProd?: number;

  /**
   * 达成率(%)（计算结果：当日完成数÷明细人员标准产能×100%；标准产能为0时取0）
   */
  achievementRate?: number;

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
 * PcbaOutputLine 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 PcbaOutputLineExport
 * @description 对应后端 TaktPcbaOutputLineExportDto
 */
export interface PcbaOutputLineExport {
  /**
   * PcbaOutputLineID
   */
  pcbaOutputLineId: string;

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
   * PCBA日报ID（主表主键；与租户、TeamCode、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键；序列化为 string 以避免 Javascript 精度问题）
   */
  pcbaOutputHeaderId: string;

  /**
   * 工单号（冗余字段,便于查询）
   */
  prodOrderCode: string;

  /**
   * 行号（项号/序号，固定步长=10；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、PanelSide 组成唯一键）
   */
  lineNumber: number;

  /**
   * 生产时段（PCBA 存工作中心 WorkCenter，新增时按物料查 TaktStandardOperationTime 自动生成）
   */
  timePeriod: string;

  /**
   * 生产班组（选项 TaktProductionTeams/options?teamCategory=P；DictValue=TeamCode，ExtValue=PlantCode；与租户、PcbaOutputHeaderId、ShiftNo、PcbBoardType、PanelSide、LineNumber 组成唯一键）
   */
  teamCode: string;

  /**
   * 生产设备编码（选项 TaktProductionEquipments/options；DictValue=Id）
   */
  prodEquipCode: string;

  /**
   * 直接人员
   */
  directLabor: number;

  /**
   * 间接人员
   */
  indirectLabor: number;

  /**
   * 班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班；与租户、PcbaOutputHeaderId、TeamCode、PcbBoardType、PanelSide、LineNumber 组成唯一键）
   */
  shiftNo: number;

  /**
   * 标准工时(分钟)（回填：按工作中心查询 TaktStandardOperationTime 转换工时）
   */
  stdMinutes: number;

  /**
   * 人员标准产能（计算结果：DirectLabor×60÷StdMinutes×标准生产稼动率）
   */
  stdLaborCapacity: number;

  /**
   * 标准点数（PCBA 专用，按工作中心回填）
   */
  stdShorts: number;

  /**
   * 设备标准产能（计算结果：60÷StdMinutes×设备时间稼动率）
   */
  stdEquipmentCapacity: number;

  /**
   * PCB板别（字典 logistics_manufacturing_pcba_function；存 DictLabel；UI 提交由前端 dict-type 转换；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PanelSide、LineNumber 组成唯一键）
   */
  pcbBoardType: string;

  /**
   * 面板别（字典 logistics_manufacturing_pcba_side_category；存 DictValue：b= B面 t= T面；与租户、PcbaOutputHeaderId、TeamCode、ShiftNo、PcbBoardType、LineNumber 组成唯一键）
   */
  panelSide: string;

  /**
   * 批次数量
   */
  batchQty: number;

  /**
   * 当日完成数
   */
  dailyCompletedQty: number;

  /**
   * 累计完成数（计算结果：同工单号+班次+PCB板别+面板别桶内全部明细当日完成数合计）
   */
  totalCompletedQty: number;

  /**
   * 完成状态（计算结果：字典 logistics_manufacturing_pcba_completed_status；0=未完成 1=部分完成 2=已完成；按累计完成数与批次数量比较）
   */
  completedStatus: number;

  /**
   * 序列号（明细级）
   */
  serialCode: string;

  /**
   * 不良台数
   */
  defectCount: number;

  /**
   * 报废台数
   */
  scrapCount: number;

  /**
   * 报废原因（自由文本；Length=500，与同表停线原因、未达成原因同长）
   */
  scrapReason?: string;

  /**
   * 停线时间(分钟)
   */
  downtimeMinutes: number;

  /**
   * 停线原因（字典 logistics_manufacturing_stop_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填停线说明）
   */
  downtimeReason?: string;

  /**
   * 停线说明（停线原因选定后的补充详细说明）
   */
  downtimeDescription?: string;

  /**
   * 投入工数(分钟)（计算结果：明细 DirectLabor×60）
   */
  inputMinutes: number;

  /**
   * 实际工时(分钟)（计算结果：MixedProd=0 时投入工时-停线时间；MixedProd≠0 时报工工时-停线时间）
   */
  actualMinutes: number;

  /**
   * 修工数(分钟)
   */
  repairMinutes: number;

  /**
   * 手插仕损(分钟)
   */
  handInsertLossMinutes: number;

  /**
   * 修正仕损(分钟)
   */
  correctionLossMinutes: number;

  /**
   * 切换次数
   */
  switchCount: number;

  /**
   * 切换时间(分钟)
   */
  switchTime: number;

  /**
   * 切停机时间(分钟)
   */
  stopTime: number;

  /**
   * 总工数(分钟)
   */
  totalMinutes: number;

  /**
   * 未达成原因（字典 logistics_manufacturing_nonachievement_reason；多选存 DictLabel 逗号分隔；先选字典原因，再填未达成说明）
   */
  unachievedReason?: string;

  /**
   * 未达成说明（未达成原因选定后的补充详细说明）
   */
  unachievedDescription?: string;

  /**
   * 报工工时(分钟)
   */
  confirmMinutes: number;

  /**
   * 混合生产（0=非混合；N=此生产时段内另有N笔报工）
   */
  mixedProd: number;

  /**
   * 达成率(%)（计算结果：当日完成数÷明细人员标准产能×100%；标准产能为0时取0）
   */
  achievementRate: number;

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

