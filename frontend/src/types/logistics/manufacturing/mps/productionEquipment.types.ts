// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/logistics/manufacturing/mps
// 文件名称：productionEquipment.types.ts
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：logistics/manufacturing/mps 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 生产设备主数据（排程资源；粗能力 StdEquipHourlyCapacity=(60÷StdMinutesPerUnit)×AvailabilityRate×PerformanceRate；多穴=(60÷StdMinutesPerCycle)×CavityCount×AvailabilityRate）
 * 对应前端 TaktProductionEquipmentDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 ProductionEquipment
 * @description 对应后端 TaktProductionEquipmentDto
 */
export interface ProductionEquipment extends CompanyDtoBase {
  /**
   * ProductionEquipmentID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  productionEquipmentId: string;

  /**
   * 设备类别（字典 logistics_maintenance_equip_category；Press/Injection/DieCasting/SMT/Assembly 等）
   */
  equipCategory: number;

  /**
   * 生产设备编码（同一工厂+安置位置内不可重复；EquipCode / 资产MES编码；前端表单选择编码规则后自动通过 TaktNumbering 生产设备编码规则生成并展示，非手输；单据类型菜单：生产设备）
   */
  prodEquipCode: string;

  /**
   * 生产设备名称（列表展示名）
   */
  prodEquipName: string;

  /**
   * 制造商
   */
  manufacturer?: string;

  /**
   * 设备品牌（铭牌 Brand）
   */
  equipBrand?: string;

  /**
   * 机型名称（铭牌 Machine Type，如 SP18P-L）
   */
  machineType: string;

  /**
   * 型号（铭牌 Model No，如 NM-EJP1A）
   */
  modelCode?: string;

  /**
   * 序列号（铭牌 Serial No，如 1P8V0336）
   */
  serialCode?: string;

  /**
   * 出厂日期（Manufacturing Date）
   */
  manufacturingDate?: string;

  /**
   * 设备规格
   */
  equipSpecification?: string;

  /**
   * 理论周期时间（秒/模次；StdCycleTime，SPM 倒数）
   */
  stdCycleTimeSeconds: number;

  /**
   * 标准分钟数/件（StdMinutesPerUnit；StdCycleTime÷60×件数/模次）
   */
  stdMinutesPerUnit: number;

  /**
   * 标准分钟/周期（StdMinutesPerCycle；多穴产能折算用）
   */
  stdMinutesPerCycle: number;

  /**
   * 理论模次/小时（TheoreticalSPM，冲压 Strokes Per Minute×60）
   */
  theoreticalSpm: number;

  /**
   * 理论射出/成型周期（秒；注塑注射+保压+冷却+开合模）
   */
  theoreticalCycleTimeSeconds: number;

  /**
   * 设备标准小时产能（件/小时；=(60÷StdMinutesPerUnit)×AvailabilityRate×PerformanceRate）
   */
  stdEquipHourlyCapacity: number;

  /**
   * 设备时间稼动率（AvailabilityRate，0–1）
   */
  availabilityRate: number;

  /**
   * 性能稼动率（PerformanceRate，0–1；实际可达产能乘数）
   */
  performanceRate: number;

  /**
   * 准备时间（分钟；通用调试）
   */
  setupMinutes: number;

  /**
   * 换模时间（分钟；SMED，冲压 10–30min，注塑 15–60min）
   */
  toolingChangeMinutes: number;

  /**
   * 换料时间（分钟；注塑料筒清洗等）
   */
  materialChangeMinutes: number;

  /**
   * 平均无故障时间 MTBF（小时）
   */
  mtbfHours: number;

  /**
   * 平均修复时间 MTTR（小时）
   */
  mttrHours: number;

  /**
   * 重复定位精度（mm；滑块/模板 ±0.01~0.05）
   */
  repeatabilityAccuracy?: number;

  /**
   * 闭合高度精度（mm；冲压）
   */
  shutHeightAccuracy?: number;

  /**
   * 注射精度（%；注塑计量 ±0.5%）
   */
  injectionAccuracy?: number;

  /**
   * 温控精度（℃；注塑 ±1℃）
   */
  temperatureControlAccuracy?: number;

  /**
   * 压力控制精度（%；冲压/注塑 ±1–2%）
   */
  pressureControlAccuracy?: number;

  /**
   * 工艺能力 Cpk（关键尺寸）
   */
  processCapabilityCpk?: number;

  /**
   * 最大成型公差（mm）
   */
  maxDimensionalTolerance?: number;

  /**
   * 最大模具装备尺寸（L×W×H）
   */
  maxToolingDimension?: string;

  /**
   * 最小模具装备尺寸（L×W×H）
   */
  minToolingDimension?: string;

  /**
   * 模具装备重量上限（ton）
   */
  maxToolingWeightTon?: number;

  /**
   * 模具装备厚度范围（冲压闭合高度/注塑模板间距）
   */
  toolingHeightRange?: string;

  /**
   * 顶出方式（字典 logistics_ejection_type；0=机械 1=液压 2=气动）
   */
  ejectionType?: number;

  /**
   * 顶出行程（mm）
   */
  ejectionStrokeMm?: number;

  /**
   * 工位数/穴数（CavityCount；一出几，产能折算关键）
   */
  cavityCount: number;

  /**
   * 快速换模（字典 sys_yes_no）
   */
  quickToolingChange: number;

  /**
   * 模具装备编码（模具装备主数据关联）
   */
  toolingCode?: string;

  /**
   * 额定吨位（ton；冲压）
   */
  ratedTonnage?: number;

  /**
   * 锁模力（kN；注塑）
   */
  clampingForceKn?: number;

  /**
   * 最大行程（mm）
   */
  maxStrokeMm?: number;

  /**
   * 开模行程（mm；注塑）
   */
  openStrokeMm?: number;

  /**
   * 模板尺寸（mm）
   */
  platenSize?: string;

  /**
   * 使用电压（V）
   */
  ratedVoltage?: number;

  /**
   * 额定功率（kW）
   */
  ratedPowerKw?: number;

  /**
   * 耗气量（L/min）
   */
  airConsumptionLpm?: number;

  /**
   * 冷却水流量（L/min）
   */
  coolingWaterFlowLpm?: number;

  /**
   * 操作人员数（标准配人）
   */
  operatorCount: number;

  /**
   * 是否关键设备（字典 sys_yes_no；RCCP/粗能力）
   */
  isCriticalResource: number;

  /**
   * 并行限制（MaxParallelJobs；可同时加工任务数，APS 有限产能）
   */
  parallelCapacity: number;

  /**
   * 是否允许插单（字典 sys_yes_no）
   */
  allowRushOrder: number;

  /**
   * 开机预热时间（分钟；注塑螺杆预热）
   */
  warmupMinutes: number;

  /**
   * 工作温度范围（℃）
   */
  operatingTempRange?: string;

  /**
   * 湿度范围（%RH）
   */
  operatingHumidityRange?: string;

  /**
   * 噪音水平（dB）
   */
  noiseLevelDb?: number;

  /**
   * 设备运行状态（字典 logistics_equipment_run_status；0=RUN 1=IDLE 2=DOWN 3=SETUP）
   */
  equipmentRunStatus: number;

  /**
   * 保养周期（小时）
   */
  maintenanceIntervalHours: number;

  /**
   * 累计运行时间（小时；寿命/PM）
   */
  cumulativeRunHours: number;

  /**
   * 车间集成接口（SMEMA/PLC 等）
   */
  interfaceType?: string;

  /**
   * 投产日期（Commissioning Date；设备正式投产日期）
   */
  commissioningDate?: string;

  /**
   * 停产日期（Decommissioning Date；设备停止生产日期）
   */
  decommissioningDate?: string;

  /**
   * 报废日期（资产注销 / Scrap Date）
   */
  scrapDate?: string;

  /**
   * 安置位置（车间/线体/工位等物理场所 Placement Location；与设备编码组合唯一；≠ 物料库位 BinLocation）
   */
  placementLocation: string;

  /**
   * 设备管理员（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  equipAdministratorId?: string;

  /**
   * 设备管理员名称（冗余：按 EquipAdministratorId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  equipAdministratorName?: string;

  /**
   * 排序号（回填）
   */
  sortOrder: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  prodEquipStatus: number;

}


/**
 * ProductionEquipment 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 ProductionEquipmentQuery
 * @description 对应后端 TaktProductionEquipmentQueryDto
 */
export interface ProductionEquipmentQuery extends TaktPagedQuery {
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
   * 设备类别（字典 logistics_maintenance_equip_category；Press/Injection/DieCasting/SMT/Assembly 等）
   */
  equipCategory?: number;

  /**
   * 生产设备编码（同一工厂+安置位置内不可重复；EquipCode / 资产MES编码；前端表单选择编码规则后自动通过 TaktNumbering 生产设备编码规则生成并展示，非手输；单据类型菜单：生产设备）
   */
  prodEquipCode?: string;

  /**
   * 生产设备名称（列表展示名）
   */
  prodEquipName?: string;

  /**
   * 制造商
   */
  manufacturer?: string;

  /**
   * 设备品牌（铭牌 Brand）
   */
  equipBrand?: string;

  /**
   * 机型名称（铭牌 Machine Type，如 SP18P-L）
   */
  machineType?: string;

  /**
   * 型号（铭牌 Model No，如 NM-EJP1A）
   */
  modelCode?: string;

  /**
   * 序列号（铭牌 Serial No，如 1P8V0336）
   */
  serialCode?: string;

  /**
   * 出厂日期（Manufacturing Date）（范围查询-开始）
   */
  manufacturingDateStart?: string;

  /**
   * 出厂日期（Manufacturing Date）（范围查询-结束）
   */
  manufacturingDateEnd?: string;

  /**
   * 设备规格
   */
  equipSpecification?: string;

  /**
   * 理论周期时间（秒/模次；StdCycleTime，SPM 倒数）
   */
  stdCycleTimeSeconds?: number;

  /**
   * 标准分钟数/件（StdMinutesPerUnit；StdCycleTime÷60×件数/模次）
   */
  stdMinutesPerUnit?: number;

  /**
   * 标准分钟/周期（StdMinutesPerCycle；多穴产能折算用）
   */
  stdMinutesPerCycle?: number;

  /**
   * 理论模次/小时（TheoreticalSPM，冲压 Strokes Per Minute×60）
   */
  theoreticalSpm?: number;

  /**
   * 理论射出/成型周期（秒；注塑注射+保压+冷却+开合模）
   */
  theoreticalCycleTimeSeconds?: number;

  /**
   * 设备标准小时产能（件/小时；=(60÷StdMinutesPerUnit)×AvailabilityRate×PerformanceRate）
   */
  stdEquipHourlyCapacity?: number;

  /**
   * 设备时间稼动率（AvailabilityRate，0–1）
   */
  availabilityRate?: number;

  /**
   * 性能稼动率（PerformanceRate，0–1；实际可达产能乘数）
   */
  performanceRate?: number;

  /**
   * 准备时间（分钟；通用调试）
   */
  setupMinutes?: number;

  /**
   * 换模时间（分钟；SMED，冲压 10–30min，注塑 15–60min）
   */
  toolingChangeMinutes?: number;

  /**
   * 换料时间（分钟；注塑料筒清洗等）
   */
  materialChangeMinutes?: number;

  /**
   * 平均无故障时间 MTBF（小时）
   */
  mtbfHours?: number;

  /**
   * 平均修复时间 MTTR（小时）
   */
  mttrHours?: number;

  /**
   * 重复定位精度（mm；滑块/模板 ±0.01~0.05）
   */
  repeatabilityAccuracy?: number;

  /**
   * 闭合高度精度（mm；冲压）
   */
  shutHeightAccuracy?: number;

  /**
   * 注射精度（%；注塑计量 ±0.5%）
   */
  injectionAccuracy?: number;

  /**
   * 温控精度（℃；注塑 ±1℃）
   */
  temperatureControlAccuracy?: number;

  /**
   * 压力控制精度（%；冲压/注塑 ±1–2%）
   */
  pressureControlAccuracy?: number;

  /**
   * 工艺能力 Cpk（关键尺寸）
   */
  processCapabilityCpk?: number;

  /**
   * 最大成型公差（mm）
   */
  maxDimensionalTolerance?: number;

  /**
   * 最大模具装备尺寸（L×W×H）
   */
  maxToolingDimension?: string;

  /**
   * 最小模具装备尺寸（L×W×H）
   */
  minToolingDimension?: string;

  /**
   * 模具装备重量上限（ton）
   */
  maxToolingWeightTon?: number;

  /**
   * 模具装备厚度范围（冲压闭合高度/注塑模板间距）
   */
  toolingHeightRange?: string;

  /**
   * 顶出方式（字典 logistics_ejection_type；0=机械 1=液压 2=气动）
   */
  ejectionType?: number;

  /**
   * 顶出行程（mm）
   */
  ejectionStrokeMm?: number;

  /**
   * 工位数/穴数（CavityCount；一出几，产能折算关键）
   */
  cavityCount?: number;

  /**
   * 快速换模（字典 sys_yes_no）
   */
  quickToolingChange?: number;

  /**
   * 模具装备编码（模具装备主数据关联）
   */
  toolingCode?: string;

  /**
   * 额定吨位（ton；冲压）
   */
  ratedTonnage?: number;

  /**
   * 锁模力（kN；注塑）
   */
  clampingForceKn?: number;

  /**
   * 最大行程（mm）
   */
  maxStrokeMm?: number;

  /**
   * 开模行程（mm；注塑）
   */
  openStrokeMm?: number;

  /**
   * 模板尺寸（mm）
   */
  platenSize?: string;

  /**
   * 使用电压（V）
   */
  ratedVoltage?: number;

  /**
   * 额定功率（kW）
   */
  ratedPowerKw?: number;

  /**
   * 耗气量（L/min）
   */
  airConsumptionLpm?: number;

  /**
   * 冷却水流量（L/min）
   */
  coolingWaterFlowLpm?: number;

  /**
   * 操作人员数（标准配人）
   */
  operatorCount?: number;

  /**
   * 是否关键设备（字典 sys_yes_no；RCCP/粗能力）
   */
  isCriticalResource?: number;

  /**
   * 并行限制（MaxParallelJobs；可同时加工任务数，APS 有限产能）
   */
  parallelCapacity?: number;

  /**
   * 是否允许插单（字典 sys_yes_no）
   */
  allowRushOrder?: number;

  /**
   * 开机预热时间（分钟；注塑螺杆预热）
   */
  warmupMinutes?: number;

  /**
   * 工作温度范围（℃）
   */
  operatingTempRange?: string;

  /**
   * 湿度范围（%RH）
   */
  operatingHumidityRange?: string;

  /**
   * 噪音水平（dB）
   */
  noiseLevelDb?: number;

  /**
   * 设备运行状态（字典 logistics_equipment_run_status；0=RUN 1=IDLE 2=DOWN 3=SETUP）
   */
  equipmentRunStatus?: number;

  /**
   * 保养周期（小时）
   */
  maintenanceIntervalHours?: number;

  /**
   * 累计运行时间（小时；寿命/PM）
   */
  cumulativeRunHours?: number;

  /**
   * 车间集成接口（SMEMA/PLC 等）
   */
  interfaceType?: string;

  /**
   * 投产日期（Commissioning Date；设备正式投产日期）（范围查询-开始）
   */
  commissioningDateStart?: string;

  /**
   * 投产日期（Commissioning Date；设备正式投产日期）（范围查询-结束）
   */
  commissioningDateEnd?: string;

  /**
   * 停产日期（Decommissioning Date；设备停止生产日期）（范围查询-开始）
   */
  decommissioningDateStart?: string;

  /**
   * 停产日期（Decommissioning Date；设备停止生产日期）（范围查询-结束）
   */
  decommissioningDateEnd?: string;

  /**
   * 报废日期（资产注销 / Scrap Date）（范围查询-开始）
   */
  scrapDateStart?: string;

  /**
   * 报废日期（资产注销 / Scrap Date）（范围查询-结束）
   */
  scrapDateEnd?: string;

  /**
   * 安置位置（车间/线体/工位等物理场所 Placement Location；与设备编码组合唯一；≠ 物料库位 BinLocation）
   */
  placementLocation?: string;

  /**
   * 设备管理员（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  equipAdministratorId?: string;

  /**
   * 设备管理员名称（冗余：按 EquipAdministratorId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  equipAdministratorName?: string;

  /**
   * 排序号（回填）
   */
  sortOrder?: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  prodEquipStatus?: number;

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
 * 创建ProductionEquipment DTO
 * 对应前端 ProductionEquipmentCreate
 * @description 对应后端 TaktProductionEquipmentCreateDto
 */
export interface ProductionEquipmentCreate {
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
   * 设备类别（字典 logistics_maintenance_equip_category；Press/Injection/DieCasting/SMT/Assembly 等）
   */
  equipCategory: number;

  /**
   * 生产设备编码（同一工厂+安置位置内不可重复；EquipCode / 资产MES编码；前端表单选择编码规则后自动通过 TaktNumbering 生产设备编码规则生成并展示，非手输；单据类型菜单：生产设备）
   */
  prodEquipCode: string;

  /**
   * 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
   */
  numberingRuleCode?: string;

  /**
   * 生产设备名称（列表展示名）
   */
  prodEquipName: string;

  /**
   * 制造商
   */
  manufacturer?: string;

  /**
   * 设备品牌（铭牌 Brand）
   */
  equipBrand?: string;

  /**
   * 机型名称（铭牌 Machine Type，如 SP18P-L）
   */
  machineType: string;

  /**
   * 型号（铭牌 Model No，如 NM-EJP1A）
   */
  modelCode?: string;

  /**
   * 序列号（铭牌 Serial No，如 1P8V0336）
   */
  serialCode?: string;

  /**
   * 出厂日期（Manufacturing Date）
   */
  manufacturingDate?: string;

  /**
   * 设备规格
   */
  equipSpecification?: string;

  /**
   * 理论周期时间（秒/模次；StdCycleTime，SPM 倒数）
   */
  stdCycleTimeSeconds: number;

  /**
   * 标准分钟数/件（StdMinutesPerUnit；StdCycleTime÷60×件数/模次）
   */
  stdMinutesPerUnit: number;

  /**
   * 标准分钟/周期（StdMinutesPerCycle；多穴产能折算用）
   */
  stdMinutesPerCycle: number;

  /**
   * 理论模次/小时（TheoreticalSPM，冲压 Strokes Per Minute×60）
   */
  theoreticalSpm: number;

  /**
   * 理论射出/成型周期（秒；注塑注射+保压+冷却+开合模）
   */
  theoreticalCycleTimeSeconds: number;

  /**
   * 设备标准小时产能（件/小时；=(60÷StdMinutesPerUnit)×AvailabilityRate×PerformanceRate）
   */
  stdEquipHourlyCapacity: number;

  /**
   * 设备时间稼动率（AvailabilityRate，0–1）
   */
  availabilityRate: number;

  /**
   * 性能稼动率（PerformanceRate，0–1；实际可达产能乘数）
   */
  performanceRate: number;

  /**
   * 准备时间（分钟；通用调试）
   */
  setupMinutes: number;

  /**
   * 换模时间（分钟；SMED，冲压 10–30min，注塑 15–60min）
   */
  toolingChangeMinutes: number;

  /**
   * 换料时间（分钟；注塑料筒清洗等）
   */
  materialChangeMinutes: number;

  /**
   * 平均无故障时间 MTBF（小时）
   */
  mtbfHours: number;

  /**
   * 平均修复时间 MTTR（小时）
   */
  mttrHours: number;

  /**
   * 重复定位精度（mm；滑块/模板 ±0.01~0.05）
   */
  repeatabilityAccuracy?: number;

  /**
   * 闭合高度精度（mm；冲压）
   */
  shutHeightAccuracy?: number;

  /**
   * 注射精度（%；注塑计量 ±0.5%）
   */
  injectionAccuracy?: number;

  /**
   * 温控精度（℃；注塑 ±1℃）
   */
  temperatureControlAccuracy?: number;

  /**
   * 压力控制精度（%；冲压/注塑 ±1–2%）
   */
  pressureControlAccuracy?: number;

  /**
   * 工艺能力 Cpk（关键尺寸）
   */
  processCapabilityCpk?: number;

  /**
   * 最大成型公差（mm）
   */
  maxDimensionalTolerance?: number;

  /**
   * 最大模具装备尺寸（L×W×H）
   */
  maxToolingDimension?: string;

  /**
   * 最小模具装备尺寸（L×W×H）
   */
  minToolingDimension?: string;

  /**
   * 模具装备重量上限（ton）
   */
  maxToolingWeightTon?: number;

  /**
   * 模具装备厚度范围（冲压闭合高度/注塑模板间距）
   */
  toolingHeightRange?: string;

  /**
   * 顶出方式（字典 logistics_ejection_type；0=机械 1=液压 2=气动）
   */
  ejectionType?: number;

  /**
   * 顶出行程（mm）
   */
  ejectionStrokeMm?: number;

  /**
   * 工位数/穴数（CavityCount；一出几，产能折算关键）
   */
  cavityCount: number;

  /**
   * 快速换模（字典 sys_yes_no）
   */
  quickToolingChange: number;

  /**
   * 模具装备编码（模具装备主数据关联）
   */
  toolingCode?: string;

  /**
   * 额定吨位（ton；冲压）
   */
  ratedTonnage?: number;

  /**
   * 锁模力（kN；注塑）
   */
  clampingForceKn?: number;

  /**
   * 最大行程（mm）
   */
  maxStrokeMm?: number;

  /**
   * 开模行程（mm；注塑）
   */
  openStrokeMm?: number;

  /**
   * 模板尺寸（mm）
   */
  platenSize?: string;

  /**
   * 使用电压（V）
   */
  ratedVoltage?: number;

  /**
   * 额定功率（kW）
   */
  ratedPowerKw?: number;

  /**
   * 耗气量（L/min）
   */
  airConsumptionLpm?: number;

  /**
   * 冷却水流量（L/min）
   */
  coolingWaterFlowLpm?: number;

  /**
   * 操作人员数（标准配人）
   */
  operatorCount: number;

  /**
   * 是否关键设备（字典 sys_yes_no；RCCP/粗能力）
   */
  isCriticalResource: number;

  /**
   * 并行限制（MaxParallelJobs；可同时加工任务数，APS 有限产能）
   */
  parallelCapacity: number;

  /**
   * 是否允许插单（字典 sys_yes_no）
   */
  allowRushOrder: number;

  /**
   * 开机预热时间（分钟；注塑螺杆预热）
   */
  warmupMinutes: number;

  /**
   * 工作温度范围（℃）
   */
  operatingTempRange?: string;

  /**
   * 湿度范围（%RH）
   */
  operatingHumidityRange?: string;

  /**
   * 噪音水平（dB）
   */
  noiseLevelDb?: number;

  /**
   * 设备运行状态（字典 logistics_equipment_run_status；0=RUN 1=IDLE 2=DOWN 3=SETUP）
   */
  equipmentRunStatus: number;

  /**
   * 保养周期（小时）
   */
  maintenanceIntervalHours: number;

  /**
   * 累计运行时间（小时；寿命/PM）
   */
  cumulativeRunHours: number;

  /**
   * 车间集成接口（SMEMA/PLC 等）
   */
  interfaceType?: string;

  /**
   * 投产日期（Commissioning Date；设备正式投产日期）
   */
  commissioningDate?: string;

  /**
   * 停产日期（Decommissioning Date；设备停止生产日期）
   */
  decommissioningDate?: string;

  /**
   * 报废日期（资产注销 / Scrap Date）
   */
  scrapDate?: string;

  /**
   * 安置位置（车间/线体/工位等物理场所 Placement Location；与设备编码组合唯一；≠ 物料库位 BinLocation）
   */
  placementLocation: string;

  /**
   * 设备管理员（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  equipAdministratorId?: string;

  /**
   * 设备管理员名称（冗余：按 EquipAdministratorId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  equipAdministratorName?: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  prodEquipStatus: number;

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
 * 更新ProductionEquipment DTO
 * 继承 TaktProductionEquipmentCreateDto，添加 ProductionEquipmentId 字段
 * 对应前端 ProductionEquipmentUpdate
 * @description 对应后端 TaktProductionEquipmentUpdateDto
 */
export interface ProductionEquipmentUpdate extends ProductionEquipmentCreate {
  /**
   * ProductionEquipmentID（标识要更新的实体）
   */
  productionEquipmentId: string;

}


/**
 * ProductionEquipment 状态更新 DTO
 * 对应前端 ProductionEquipmentStatus
 * @description 对应后端 TaktProductionEquipmentStatusDto
 */
export interface ProductionEquipmentStatus {
  /**
   * ProductionEquipmentID
   */
  productionEquipmentId: string;

  /**
   * 设备运行状态（字典 logistics_equipment_run_status；0=RUN 1=IDLE 2=DOWN 3=SETUP）
   */
  equipmentRunStatus: number;

}


/**
 * ProductionEquipment 排序更新 DTO
 * 对应前端 ProductionEquipmentSort
 * @description 对应后端 TaktProductionEquipmentSortDto
 */
export interface ProductionEquipmentSort {
  /**
   * ProductionEquipmentID
   */
  productionEquipmentId: string;

  /**
   * 排序号（回填）
   */
  sortOrder: number;

}


/**
 * ProductionEquipment 导入模板行 DTO
 * 对应前端 ProductionEquipmentTemplate
 * @description 对应后端 TaktProductionEquipmentTemplateDto
 */
export interface ProductionEquipmentTemplate {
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
   * 设备类别（字典 logistics_maintenance_equip_category；Press/Injection/DieCasting/SMT/Assembly 等）
   */
  equipCategory?: number;

  /**
   * 生产设备编码（同一工厂+安置位置内不可重复；EquipCode / 资产MES编码；前端表单选择编码规则后自动通过 TaktNumbering 生产设备编码规则生成并展示，非手输；单据类型菜单：生产设备）
   */
  prodEquipCode?: string;

  /**
   * 生产设备名称（列表展示名）
   */
  prodEquipName?: string;

  /**
   * 制造商
   */
  manufacturer?: string;

  /**
   * 设备品牌（铭牌 Brand）
   */
  equipBrand?: string;

  /**
   * 机型名称（铭牌 Machine Type，如 SP18P-L）
   */
  machineType?: string;

  /**
   * 型号（铭牌 Model No，如 NM-EJP1A）
   */
  modelCode?: string;

  /**
   * 序列号（铭牌 Serial No，如 1P8V0336）
   */
  serialCode?: string;

  /**
   * 出厂日期（Manufacturing Date）
   */
  manufacturingDate?: string;

  /**
   * 设备规格
   */
  equipSpecification?: string;

  /**
   * 理论周期时间（秒/模次；StdCycleTime，SPM 倒数）
   */
  stdCycleTimeSeconds?: number;

  /**
   * 标准分钟数/件（StdMinutesPerUnit；StdCycleTime÷60×件数/模次）
   */
  stdMinutesPerUnit?: number;

  /**
   * 标准分钟/周期（StdMinutesPerCycle；多穴产能折算用）
   */
  stdMinutesPerCycle?: number;

  /**
   * 理论模次/小时（TheoreticalSPM，冲压 Strokes Per Minute×60）
   */
  theoreticalSpm?: number;

  /**
   * 理论射出/成型周期（秒；注塑注射+保压+冷却+开合模）
   */
  theoreticalCycleTimeSeconds?: number;

  /**
   * 设备标准小时产能（件/小时；=(60÷StdMinutesPerUnit)×AvailabilityRate×PerformanceRate）
   */
  stdEquipHourlyCapacity?: number;

  /**
   * 设备时间稼动率（AvailabilityRate，0–1）
   */
  availabilityRate?: number;

  /**
   * 性能稼动率（PerformanceRate，0–1；实际可达产能乘数）
   */
  performanceRate?: number;

  /**
   * 准备时间（分钟；通用调试）
   */
  setupMinutes?: number;

  /**
   * 换模时间（分钟；SMED，冲压 10–30min，注塑 15–60min）
   */
  toolingChangeMinutes?: number;

  /**
   * 换料时间（分钟；注塑料筒清洗等）
   */
  materialChangeMinutes?: number;

  /**
   * 平均无故障时间 MTBF（小时）
   */
  mtbfHours?: number;

  /**
   * 平均修复时间 MTTR（小时）
   */
  mttrHours?: number;

  /**
   * 重复定位精度（mm；滑块/模板 ±0.01~0.05）
   */
  repeatabilityAccuracy?: number;

  /**
   * 闭合高度精度（mm；冲压）
   */
  shutHeightAccuracy?: number;

  /**
   * 注射精度（%；注塑计量 ±0.5%）
   */
  injectionAccuracy?: number;

  /**
   * 温控精度（℃；注塑 ±1℃）
   */
  temperatureControlAccuracy?: number;

  /**
   * 压力控制精度（%；冲压/注塑 ±1–2%）
   */
  pressureControlAccuracy?: number;

  /**
   * 工艺能力 Cpk（关键尺寸）
   */
  processCapabilityCpk?: number;

  /**
   * 最大成型公差（mm）
   */
  maxDimensionalTolerance?: number;

  /**
   * 最大模具装备尺寸（L×W×H）
   */
  maxToolingDimension?: string;

  /**
   * 最小模具装备尺寸（L×W×H）
   */
  minToolingDimension?: string;

  /**
   * 模具装备重量上限（ton）
   */
  maxToolingWeightTon?: number;

  /**
   * 模具装备厚度范围（冲压闭合高度/注塑模板间距）
   */
  toolingHeightRange?: string;

  /**
   * 顶出方式（字典 logistics_ejection_type；0=机械 1=液压 2=气动）
   */
  ejectionType?: number;

  /**
   * 顶出行程（mm）
   */
  ejectionStrokeMm?: number;

  /**
   * 工位数/穴数（CavityCount；一出几，产能折算关键）
   */
  cavityCount?: number;

  /**
   * 快速换模（字典 sys_yes_no）
   */
  quickToolingChange?: number;

  /**
   * 模具装备编码（模具装备主数据关联）
   */
  toolingCode?: string;

  /**
   * 额定吨位（ton；冲压）
   */
  ratedTonnage?: number;

  /**
   * 锁模力（kN；注塑）
   */
  clampingForceKn?: number;

  /**
   * 最大行程（mm）
   */
  maxStrokeMm?: number;

  /**
   * 开模行程（mm；注塑）
   */
  openStrokeMm?: number;

  /**
   * 模板尺寸（mm）
   */
  platenSize?: string;

  /**
   * 使用电压（V）
   */
  ratedVoltage?: number;

  /**
   * 额定功率（kW）
   */
  ratedPowerKw?: number;

  /**
   * 耗气量（L/min）
   */
  airConsumptionLpm?: number;

  /**
   * 冷却水流量（L/min）
   */
  coolingWaterFlowLpm?: number;

  /**
   * 操作人员数（标准配人）
   */
  operatorCount?: number;

  /**
   * 是否关键设备（字典 sys_yes_no；RCCP/粗能力）
   */
  isCriticalResource?: number;

  /**
   * 并行限制（MaxParallelJobs；可同时加工任务数，APS 有限产能）
   */
  parallelCapacity?: number;

  /**
   * 是否允许插单（字典 sys_yes_no）
   */
  allowRushOrder?: number;

  /**
   * 开机预热时间（分钟；注塑螺杆预热）
   */
  warmupMinutes?: number;

  /**
   * 工作温度范围（℃）
   */
  operatingTempRange?: string;

  /**
   * 湿度范围（%RH）
   */
  operatingHumidityRange?: string;

  /**
   * 噪音水平（dB）
   */
  noiseLevelDb?: number;

  /**
   * 设备运行状态（字典 logistics_equipment_run_status；0=RUN 1=IDLE 2=DOWN 3=SETUP）
   */
  equipmentRunStatus?: number;

  /**
   * 保养周期（小时）
   */
  maintenanceIntervalHours?: number;

  /**
   * 累计运行时间（小时；寿命/PM）
   */
  cumulativeRunHours?: number;

  /**
   * 车间集成接口（SMEMA/PLC 等）
   */
  interfaceType?: string;

  /**
   * 投产日期（Commissioning Date；设备正式投产日期）
   */
  commissioningDate?: string;

  /**
   * 停产日期（Decommissioning Date；设备停止生产日期）
   */
  decommissioningDate?: string;

  /**
   * 报废日期（资产注销 / Scrap Date）
   */
  scrapDate?: string;

  /**
   * 安置位置（车间/线体/工位等物理场所 Placement Location；与设备编码组合唯一；≠ 物料库位 BinLocation）
   */
  placementLocation?: string;

  /**
   * 设备管理员（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  equipAdministratorId?: string;

  /**
   * 设备管理员名称（冗余：按 EquipAdministratorId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  equipAdministratorName?: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  prodEquipStatus?: number;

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
 * ProductionEquipment 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 ProductionEquipmentImport
 * @description 对应后端 TaktProductionEquipmentImportDto
 */
export interface ProductionEquipmentImport {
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
   * 设备类别（字典 logistics_maintenance_equip_category；Press/Injection/DieCasting/SMT/Assembly 等）
   */
  equipCategory?: number;

  /**
   * 生产设备编码（同一工厂+安置位置内不可重复；EquipCode / 资产MES编码；前端表单选择编码规则后自动通过 TaktNumbering 生产设备编码规则生成并展示，非手输；单据类型菜单：生产设备）
   */
  prodEquipCode?: string;

  /**
   * 生产设备名称（列表展示名）
   */
  prodEquipName?: string;

  /**
   * 制造商
   */
  manufacturer?: string;

  /**
   * 设备品牌（铭牌 Brand）
   */
  equipBrand?: string;

  /**
   * 机型名称（铭牌 Machine Type，如 SP18P-L）
   */
  machineType?: string;

  /**
   * 型号（铭牌 Model No，如 NM-EJP1A）
   */
  modelCode?: string;

  /**
   * 序列号（铭牌 Serial No，如 1P8V0336）
   */
  serialCode?: string;

  /**
   * 出厂日期（Manufacturing Date）
   */
  manufacturingDate?: string;

  /**
   * 设备规格
   */
  equipSpecification?: string;

  /**
   * 理论周期时间（秒/模次；StdCycleTime，SPM 倒数）
   */
  stdCycleTimeSeconds?: number;

  /**
   * 标准分钟数/件（StdMinutesPerUnit；StdCycleTime÷60×件数/模次）
   */
  stdMinutesPerUnit?: number;

  /**
   * 标准分钟/周期（StdMinutesPerCycle；多穴产能折算用）
   */
  stdMinutesPerCycle?: number;

  /**
   * 理论模次/小时（TheoreticalSPM，冲压 Strokes Per Minute×60）
   */
  theoreticalSpm?: number;

  /**
   * 理论射出/成型周期（秒；注塑注射+保压+冷却+开合模）
   */
  theoreticalCycleTimeSeconds?: number;

  /**
   * 设备标准小时产能（件/小时；=(60÷StdMinutesPerUnit)×AvailabilityRate×PerformanceRate）
   */
  stdEquipHourlyCapacity?: number;

  /**
   * 设备时间稼动率（AvailabilityRate，0–1）
   */
  availabilityRate?: number;

  /**
   * 性能稼动率（PerformanceRate，0–1；实际可达产能乘数）
   */
  performanceRate?: number;

  /**
   * 准备时间（分钟；通用调试）
   */
  setupMinutes?: number;

  /**
   * 换模时间（分钟；SMED，冲压 10–30min，注塑 15–60min）
   */
  toolingChangeMinutes?: number;

  /**
   * 换料时间（分钟；注塑料筒清洗等）
   */
  materialChangeMinutes?: number;

  /**
   * 平均无故障时间 MTBF（小时）
   */
  mtbfHours?: number;

  /**
   * 平均修复时间 MTTR（小时）
   */
  mttrHours?: number;

  /**
   * 重复定位精度（mm；滑块/模板 ±0.01~0.05）
   */
  repeatabilityAccuracy?: number;

  /**
   * 闭合高度精度（mm；冲压）
   */
  shutHeightAccuracy?: number;

  /**
   * 注射精度（%；注塑计量 ±0.5%）
   */
  injectionAccuracy?: number;

  /**
   * 温控精度（℃；注塑 ±1℃）
   */
  temperatureControlAccuracy?: number;

  /**
   * 压力控制精度（%；冲压/注塑 ±1–2%）
   */
  pressureControlAccuracy?: number;

  /**
   * 工艺能力 Cpk（关键尺寸）
   */
  processCapabilityCpk?: number;

  /**
   * 最大成型公差（mm）
   */
  maxDimensionalTolerance?: number;

  /**
   * 最大模具装备尺寸（L×W×H）
   */
  maxToolingDimension?: string;

  /**
   * 最小模具装备尺寸（L×W×H）
   */
  minToolingDimension?: string;

  /**
   * 模具装备重量上限（ton）
   */
  maxToolingWeightTon?: number;

  /**
   * 模具装备厚度范围（冲压闭合高度/注塑模板间距）
   */
  toolingHeightRange?: string;

  /**
   * 顶出方式（字典 logistics_ejection_type；0=机械 1=液压 2=气动）
   */
  ejectionType?: number;

  /**
   * 顶出行程（mm）
   */
  ejectionStrokeMm?: number;

  /**
   * 工位数/穴数（CavityCount；一出几，产能折算关键）
   */
  cavityCount?: number;

  /**
   * 快速换模（字典 sys_yes_no）
   */
  quickToolingChange?: number;

  /**
   * 模具装备编码（模具装备主数据关联）
   */
  toolingCode?: string;

  /**
   * 额定吨位（ton；冲压）
   */
  ratedTonnage?: number;

  /**
   * 锁模力（kN；注塑）
   */
  clampingForceKn?: number;

  /**
   * 最大行程（mm）
   */
  maxStrokeMm?: number;

  /**
   * 开模行程（mm；注塑）
   */
  openStrokeMm?: number;

  /**
   * 模板尺寸（mm）
   */
  platenSize?: string;

  /**
   * 使用电压（V）
   */
  ratedVoltage?: number;

  /**
   * 额定功率（kW）
   */
  ratedPowerKw?: number;

  /**
   * 耗气量（L/min）
   */
  airConsumptionLpm?: number;

  /**
   * 冷却水流量（L/min）
   */
  coolingWaterFlowLpm?: number;

  /**
   * 操作人员数（标准配人）
   */
  operatorCount?: number;

  /**
   * 是否关键设备（字典 sys_yes_no；RCCP/粗能力）
   */
  isCriticalResource?: number;

  /**
   * 并行限制（MaxParallelJobs；可同时加工任务数，APS 有限产能）
   */
  parallelCapacity?: number;

  /**
   * 是否允许插单（字典 sys_yes_no）
   */
  allowRushOrder?: number;

  /**
   * 开机预热时间（分钟；注塑螺杆预热）
   */
  warmupMinutes?: number;

  /**
   * 工作温度范围（℃）
   */
  operatingTempRange?: string;

  /**
   * 湿度范围（%RH）
   */
  operatingHumidityRange?: string;

  /**
   * 噪音水平（dB）
   */
  noiseLevelDb?: number;

  /**
   * 设备运行状态（字典 logistics_equipment_run_status；0=RUN 1=IDLE 2=DOWN 3=SETUP）
   */
  equipmentRunStatus?: number;

  /**
   * 保养周期（小时）
   */
  maintenanceIntervalHours?: number;

  /**
   * 累计运行时间（小时；寿命/PM）
   */
  cumulativeRunHours?: number;

  /**
   * 车间集成接口（SMEMA/PLC 等）
   */
  interfaceType?: string;

  /**
   * 投产日期（Commissioning Date；设备正式投产日期）
   */
  commissioningDate?: string;

  /**
   * 停产日期（Decommissioning Date；设备停止生产日期）
   */
  decommissioningDate?: string;

  /**
   * 报废日期（资产注销 / Scrap Date）
   */
  scrapDate?: string;

  /**
   * 安置位置（车间/线体/工位等物理场所 Placement Location；与设备编码组合唯一；≠ 物料库位 BinLocation）
   */
  placementLocation?: string;

  /**
   * 设备管理员（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  equipAdministratorId?: string;

  /**
   * 设备管理员名称（冗余：按 EquipAdministratorId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  equipAdministratorName?: string;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  prodEquipStatus?: number;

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
 * ProductionEquipment 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 ProductionEquipmentExport
 * @description 对应后端 TaktProductionEquipmentExportDto
 */
export interface ProductionEquipmentExport {
  /**
   * ProductionEquipmentID
   */
  productionEquipmentId: string;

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
   * 设备类别（字典 logistics_maintenance_equip_category；Press/Injection/DieCasting/SMT/Assembly 等）
   */
  equipCategory: number;

  /**
   * 生产设备编码（同一工厂+安置位置内不可重复；EquipCode / 资产MES编码；前端表单选择编码规则后自动通过 TaktNumbering 生产设备编码规则生成并展示，非手输；单据类型菜单：生产设备）
   */
  prodEquipCode: string;

  /**
   * 生产设备名称（列表展示名）
   */
  prodEquipName: string;

  /**
   * 制造商
   */
  manufacturer?: string;

  /**
   * 设备品牌（铭牌 Brand）
   */
  equipBrand?: string;

  /**
   * 机型名称（铭牌 Machine Type，如 SP18P-L）
   */
  machineType: string;

  /**
   * 型号（铭牌 Model No，如 NM-EJP1A）
   */
  modelCode?: string;

  /**
   * 序列号（铭牌 Serial No，如 1P8V0336）
   */
  serialCode?: string;

  /**
   * 出厂日期（Manufacturing Date）
   */
  manufacturingDate?: string;

  /**
   * 设备规格
   */
  equipSpecification?: string;

  /**
   * 理论周期时间（秒/模次；StdCycleTime，SPM 倒数）
   */
  stdCycleTimeSeconds: number;

  /**
   * 标准分钟数/件（StdMinutesPerUnit；StdCycleTime÷60×件数/模次）
   */
  stdMinutesPerUnit: number;

  /**
   * 标准分钟/周期（StdMinutesPerCycle；多穴产能折算用）
   */
  stdMinutesPerCycle: number;

  /**
   * 理论模次/小时（TheoreticalSPM，冲压 Strokes Per Minute×60）
   */
  theoreticalSpm: number;

  /**
   * 理论射出/成型周期（秒；注塑注射+保压+冷却+开合模）
   */
  theoreticalCycleTimeSeconds: number;

  /**
   * 设备标准小时产能（件/小时；=(60÷StdMinutesPerUnit)×AvailabilityRate×PerformanceRate）
   */
  stdEquipHourlyCapacity: number;

  /**
   * 设备时间稼动率（AvailabilityRate，0–1）
   */
  availabilityRate: number;

  /**
   * 性能稼动率（PerformanceRate，0–1；实际可达产能乘数）
   */
  performanceRate: number;

  /**
   * 准备时间（分钟；通用调试）
   */
  setupMinutes: number;

  /**
   * 换模时间（分钟；SMED，冲压 10–30min，注塑 15–60min）
   */
  toolingChangeMinutes: number;

  /**
   * 换料时间（分钟；注塑料筒清洗等）
   */
  materialChangeMinutes: number;

  /**
   * 平均无故障时间 MTBF（小时）
   */
  mtbfHours: number;

  /**
   * 平均修复时间 MTTR（小时）
   */
  mttrHours: number;

  /**
   * 重复定位精度（mm；滑块/模板 ±0.01~0.05）
   */
  repeatabilityAccuracy?: number;

  /**
   * 闭合高度精度（mm；冲压）
   */
  shutHeightAccuracy?: number;

  /**
   * 注射精度（%；注塑计量 ±0.5%）
   */
  injectionAccuracy?: number;

  /**
   * 温控精度（℃；注塑 ±1℃）
   */
  temperatureControlAccuracy?: number;

  /**
   * 压力控制精度（%；冲压/注塑 ±1–2%）
   */
  pressureControlAccuracy?: number;

  /**
   * 工艺能力 Cpk（关键尺寸）
   */
  processCapabilityCpk?: number;

  /**
   * 最大成型公差（mm）
   */
  maxDimensionalTolerance?: number;

  /**
   * 最大模具装备尺寸（L×W×H）
   */
  maxToolingDimension?: string;

  /**
   * 最小模具装备尺寸（L×W×H）
   */
  minToolingDimension?: string;

  /**
   * 模具装备重量上限（ton）
   */
  maxToolingWeightTon?: number;

  /**
   * 模具装备厚度范围（冲压闭合高度/注塑模板间距）
   */
  toolingHeightRange?: string;

  /**
   * 顶出方式（字典 logistics_ejection_type；0=机械 1=液压 2=气动）
   */
  ejectionType?: number;

  /**
   * 顶出行程（mm）
   */
  ejectionStrokeMm?: number;

  /**
   * 工位数/穴数（CavityCount；一出几，产能折算关键）
   */
  cavityCount: number;

  /**
   * 快速换模（字典 sys_yes_no）
   */
  quickToolingChange: number;

  /**
   * 模具装备编码（模具装备主数据关联）
   */
  toolingCode?: string;

  /**
   * 额定吨位（ton；冲压）
   */
  ratedTonnage?: number;

  /**
   * 锁模力（kN；注塑）
   */
  clampingForceKn?: number;

  /**
   * 最大行程（mm）
   */
  maxStrokeMm?: number;

  /**
   * 开模行程（mm；注塑）
   */
  openStrokeMm?: number;

  /**
   * 模板尺寸（mm）
   */
  platenSize?: string;

  /**
   * 使用电压（V）
   */
  ratedVoltage?: number;

  /**
   * 额定功率（kW）
   */
  ratedPowerKw?: number;

  /**
   * 耗气量（L/min）
   */
  airConsumptionLpm?: number;

  /**
   * 冷却水流量（L/min）
   */
  coolingWaterFlowLpm?: number;

  /**
   * 操作人员数（标准配人）
   */
  operatorCount: number;

  /**
   * 是否关键设备（字典 sys_yes_no；RCCP/粗能力）
   */
  isCriticalResource: number;

  /**
   * 并行限制（MaxParallelJobs；可同时加工任务数，APS 有限产能）
   */
  parallelCapacity: number;

  /**
   * 是否允许插单（字典 sys_yes_no）
   */
  allowRushOrder: number;

  /**
   * 开机预热时间（分钟；注塑螺杆预热）
   */
  warmupMinutes: number;

  /**
   * 工作温度范围（℃）
   */
  operatingTempRange?: string;

  /**
   * 湿度范围（%RH）
   */
  operatingHumidityRange?: string;

  /**
   * 噪音水平（dB）
   */
  noiseLevelDb?: number;

  /**
   * 设备运行状态（字典 logistics_equipment_run_status；0=RUN 1=IDLE 2=DOWN 3=SETUP）
   */
  equipmentRunStatus: number;

  /**
   * 保养周期（小时）
   */
  maintenanceIntervalHours: number;

  /**
   * 累计运行时间（小时；寿命/PM）
   */
  cumulativeRunHours: number;

  /**
   * 车间集成接口（SMEMA/PLC 等）
   */
  interfaceType?: string;

  /**
   * 投产日期（Commissioning Date；设备正式投产日期）
   */
  commissioningDate?: string;

  /**
   * 停产日期（Decommissioning Date；设备停止生产日期）
   */
  decommissioningDate?: string;

  /**
   * 报废日期（资产注销 / Scrap Date）
   */
  scrapDate?: string;

  /**
   * 安置位置（车间/线体/工位等物理场所 Placement Location；与设备编码组合唯一；≠ 物料库位 BinLocation）
   */
  placementLocation: string;

  /**
   * 设备管理员（选项 TaktEmployeeHeaders/options；DictValue=Id）
   */
  equipAdministratorId?: string;

  /**
   * 设备管理员名称（冗余：按 EquipAdministratorId 取 TaktEmployeeHeader.EmployeeName 联动）
   */
  equipAdministratorName?: string;

  /**
   * 排序号（回填）
   */
  sortOrder: number;

  /**
   * 状态（字典 sys_normal_disable；1=启用，0=禁用）
   */
  prodEquipStatus: number;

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

