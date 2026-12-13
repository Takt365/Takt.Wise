// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpSupplyDemandTraceDtos.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：MrpSupplyDemandTrace 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktMrpSupplyDemandTrace 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Mrp;

// ========================================
// MrpSupplyDemandTrace 响应 DTO
// ========================================

/// <summary>
/// MRP 供需追溯行（运算产出只读快照）
/// 对应前端 TaktMrpSupplyDemandTraceDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktMrpSupplyDemandTraceDto : TaktCompanyDtoBase
{
    /// <summary>
    /// MrpSupplyDemandTraceID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MrpSupplyDemandTraceId { get; set; }

    /// <summary>
    /// 追溯编码（同次运算内可重复业务码；展示用）
    /// </summary>
    public string TraceCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 头表 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MaterialRequirementsPlanningHeaderId { get; set; }

    /// <summary>
    /// MRP 头表 名称（填充字段）
    /// </summary>
    public string? MaterialRequirementsPlanningHeaderName { get; set; }

    /// <summary>
    /// MRP 编码（冗余）
    /// </summary>
    public string MaterialRequirementsPlanningCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 明细行 ID（可空：汇总供应行）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningLineId { get; set; }

    /// <summary>
    /// MRP 明细行 名称（填充字段）
    /// </summary>
    public string? MaterialRequirementsPlanningLineName { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 父项物料编码
    /// </summary>
    public string? ParentMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// BOM 层级
    /// </summary>
    public int BomLevel { get; set; } = 0;

    /// <summary>
    /// 需求日期
    /// </summary>
    public DateTime RequirementDate { get; set; }

    /// <summary>
    /// 计划批次
    /// </summary>
    public string? PlannedBatch { get; set; } = string.Empty;

    /// <summary>
    /// 需求类型（0=MPS独立需求 1=BOM相关需求）
    /// </summary>
    public int DemandType { get; set; } = 0;

    /// <summary>
    /// 需求来源编码（MPS 编码或父项物料）
    /// </summary>
    public string? DemandSourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 需求数量
    /// </summary>
    public decimal DemandQuantity { get; set; }

    /// <summary>
    /// 供应类型（0=现有库存 1=计划接收 2=净需求待供应）
    /// </summary>
    public int SupplyType { get; set; } = 0;

    /// <summary>
    /// 供应来源编码（库存/PO/计划订单等标识）
    /// </summary>
    public string? SupplySourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应数量
    /// </summary>
    public decimal SupplyQuantity { get; set; }

    /// <summary>
    /// 对冲数量（pegging）
    /// </summary>
    public decimal PeggingQuantity { get; set; }

    /// <summary>
    /// 毛需求（快照）
    /// </summary>
    public decimal GrossRequirement { get; set; }

    /// <summary>
    /// 现有库存（快照）
    /// </summary>
    public decimal OnHandQuantity { get; set; }

    /// <summary>
    /// 计划接收（快照）
    /// </summary>
    public decimal ScheduledReceipts { get; set; }

    /// <summary>
    /// 净需求（快照）
    /// </summary>
    public decimal NetRequirement { get; set; }

    /// <summary>
    /// 供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）
    /// </summary>
    public int ProcurementType { get; set; } = 0;

}

// ========================================
// MrpSupplyDemandTrace 查询 DTO
// ========================================

/// <summary>
/// MrpSupplyDemandTrace 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktMrpSupplyDemandTraceQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 租户编码
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 追溯编码（同次运算内可重复业务码；展示用）
    /// </summary>
    public string? TraceCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 头表 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningHeaderId { get; set; }

    /// <summary>
    /// MRP 编码（冗余）
    /// </summary>
    public string? MaterialRequirementsPlanningCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 明细行 ID（可空：汇总供应行）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningLineId { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 父项物料编码
    /// </summary>
    public string? ParentMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// BOM 层级
    /// </summary>
    public int? BomLevel { get; set; }

    /// <summary>
    /// 需求日期（范围查询-开始）
    /// </summary>
    public DateTime? RequirementDateStart { get; set; }

    /// <summary>
    /// 需求日期（范围查询-结束）
    /// </summary>
    public DateTime? RequirementDateEnd { get; set; }

    /// <summary>
    /// 计划批次
    /// </summary>
    public string? PlannedBatch { get; set; } = string.Empty;

    /// <summary>
    /// 需求类型（0=MPS独立需求 1=BOM相关需求）
    /// </summary>
    public int? DemandType { get; set; }

    /// <summary>
    /// 需求来源编码（MPS 编码或父项物料）
    /// </summary>
    public string? DemandSourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 需求数量
    /// </summary>
    public decimal? DemandQuantity { get; set; }

    /// <summary>
    /// 供应类型（0=现有库存 1=计划接收 2=净需求待供应）
    /// </summary>
    public int? SupplyType { get; set; }

    /// <summary>
    /// 供应来源编码（库存/PO/计划订单等标识）
    /// </summary>
    public string? SupplySourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应数量
    /// </summary>
    public decimal? SupplyQuantity { get; set; }

    /// <summary>
    /// 对冲数量（pegging）
    /// </summary>
    public decimal? PeggingQuantity { get; set; }

    /// <summary>
    /// 毛需求（快照）
    /// </summary>
    public decimal? GrossRequirement { get; set; }

    /// <summary>
    /// 现有库存（快照）
    /// </summary>
    public decimal? OnHandQuantity { get; set; }

    /// <summary>
    /// 计划接收（快照）
    /// </summary>
    public decimal? ScheduledReceipts { get; set; }

    /// <summary>
    /// 净需求（快照）
    /// </summary>
    public decimal? NetRequirement { get; set; }

    /// <summary>
    /// 供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）
    /// </summary>
    public int? ProcurementType { get; set; }

    /// <summary>
    /// 创建时间（范围查询-开始）
    /// </summary>
    public DateTime? CreatedAtStart { get; set; }

    /// <summary>
    /// 创建时间（范围查询-结束）
    /// </summary>
    public DateTime? CreatedAtEnd { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注（模糊查询）
    /// </summary>
    public string? Remark { get; set; }
}

// ========================================
// 创建MrpSupplyDemandTrace DTO
// ========================================

/// <summary>
/// 创建MrpSupplyDemandTrace DTO
/// </summary>
public class TaktMrpSupplyDemandTraceCreateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 追溯编码（同次运算内可重复业务码；展示用）
    /// </summary>
    [Required(ErrorMessage = "追溯编码（同次运算内可重复业务码；展示用）不能为空")]
    public string TraceCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 头表 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MaterialRequirementsPlanningHeaderId { get; set; }

    /// <summary>
    /// MRP 编码（冗余）
    /// </summary>
    [Required(ErrorMessage = "MRP 编码（冗余）不能为空")]
    public string MaterialRequirementsPlanningCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 明细行 ID（可空：汇总供应行）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningLineId { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    [Required(ErrorMessage = "物料编码不能为空")]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余）
    /// </summary>
    [Required(ErrorMessage = "物料描述（冗余）不能为空")]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 父项物料编码
    /// </summary>
    public string? ParentMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// BOM 层级
    /// </summary>
    public int BomLevel { get; set; } = 0;

    /// <summary>
    /// 需求日期
    /// </summary>
    public DateTime RequirementDate { get; set; }

    /// <summary>
    /// 计划批次
    /// </summary>
    public string? PlannedBatch { get; set; } = string.Empty;

    /// <summary>
    /// 需求类型（0=MPS独立需求 1=BOM相关需求）
    /// </summary>
    public int DemandType { get; set; } = 0;

    /// <summary>
    /// 需求来源编码（MPS 编码或父项物料）
    /// </summary>
    public string? DemandSourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 需求数量
    /// </summary>
    public decimal DemandQuantity { get; set; }

    /// <summary>
    /// 供应类型（0=现有库存 1=计划接收 2=净需求待供应）
    /// </summary>
    public int SupplyType { get; set; } = 0;

    /// <summary>
    /// 供应来源编码（库存/PO/计划订单等标识）
    /// </summary>
    public string? SupplySourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应数量
    /// </summary>
    public decimal SupplyQuantity { get; set; }

    /// <summary>
    /// 对冲数量（pegging）
    /// </summary>
    public decimal PeggingQuantity { get; set; }

    /// <summary>
    /// 毛需求（快照）
    /// </summary>
    public decimal GrossRequirement { get; set; }

    /// <summary>
    /// 现有库存（快照）
    /// </summary>
    public decimal OnHandQuantity { get; set; }

    /// <summary>
    /// 计划接收（快照）
    /// </summary>
    public decimal ScheduledReceipts { get; set; }

    /// <summary>
    /// 净需求（快照）
    /// </summary>
    public decimal NetRequirement { get; set; }

    /// <summary>
    /// 供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）
    /// </summary>
    public int ProcurementType { get; set; } = 0;

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

}

// ========================================
// 更新MrpSupplyDemandTrace DTO
// ========================================

/// <summary>
/// 更新MrpSupplyDemandTrace DTO
/// 继承 TaktMrpSupplyDemandTraceCreateDto，添加 MrpSupplyDemandTraceId 字段
/// </summary>
public class TaktMrpSupplyDemandTraceUpdateDto : TaktMrpSupplyDemandTraceCreateDto
{
    /// <summary>
    /// MrpSupplyDemandTraceID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MrpSupplyDemandTraceId { get; set; }

}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// MrpSupplyDemandTrace 导入模板行 DTO
/// </summary>
public class TaktMrpSupplyDemandTraceTemplateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 追溯编码（同次运算内可重复业务码；展示用）
    /// </summary>
    public string? TraceCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 头表 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningHeaderId { get; set; }

    /// <summary>
    /// MRP 编码（冗余）
    /// </summary>
    public string? MaterialRequirementsPlanningCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 明细行 ID（可空：汇总供应行）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningLineId { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 父项物料编码
    /// </summary>
    public string? ParentMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// BOM 层级
    /// </summary>
    public int? BomLevel { get; set; }

    /// <summary>
    /// 需求日期
    /// </summary>
    public DateTime? RequirementDate { get; set; }

    /// <summary>
    /// 计划批次
    /// </summary>
    public string? PlannedBatch { get; set; } = string.Empty;

    /// <summary>
    /// 需求类型（0=MPS独立需求 1=BOM相关需求）
    /// </summary>
    public int? DemandType { get; set; }

    /// <summary>
    /// 需求来源编码（MPS 编码或父项物料）
    /// </summary>
    public string? DemandSourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 需求数量
    /// </summary>
    public decimal? DemandQuantity { get; set; }

    /// <summary>
    /// 供应类型（0=现有库存 1=计划接收 2=净需求待供应）
    /// </summary>
    public int? SupplyType { get; set; }

    /// <summary>
    /// 供应来源编码（库存/PO/计划订单等标识）
    /// </summary>
    public string? SupplySourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应数量
    /// </summary>
    public decimal? SupplyQuantity { get; set; }

    /// <summary>
    /// 对冲数量（pegging）
    /// </summary>
    public decimal? PeggingQuantity { get; set; }

    /// <summary>
    /// 毛需求（快照）
    /// </summary>
    public decimal? GrossRequirement { get; set; }

    /// <summary>
    /// 现有库存（快照）
    /// </summary>
    public decimal? OnHandQuantity { get; set; }

    /// <summary>
    /// 计划接收（快照）
    /// </summary>
    public decimal? ScheduledReceipts { get; set; }

    /// <summary>
    /// 净需求（快照）
    /// </summary>
    public decimal? NetRequirement { get; set; }

    /// <summary>
    /// 供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）
    /// </summary>
    public int? ProcurementType { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人ID(非空;无当前用户时仓储填 900001)
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? CreatedBy { get; set; }

    /// <summary>
    /// 创建时间(非空)
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}

/// <summary>
/// MrpSupplyDemandTrace 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktMrpSupplyDemandTraceImportDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
    /// </summary>
    public string? CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string? CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 追溯编码（同次运算内可重复业务码；展示用）
    /// </summary>
    public string? TraceCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 头表 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningHeaderId { get; set; }

    /// <summary>
    /// MRP 编码（冗余）
    /// </summary>
    public string? MaterialRequirementsPlanningCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 明细行 ID（可空：汇总供应行）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningLineId { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 父项物料编码
    /// </summary>
    public string? ParentMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// BOM 层级
    /// </summary>
    public int? BomLevel { get; set; }

    /// <summary>
    /// 需求日期
    /// </summary>
    public DateTime? RequirementDate { get; set; }

    /// <summary>
    /// 计划批次
    /// </summary>
    public string? PlannedBatch { get; set; } = string.Empty;

    /// <summary>
    /// 需求类型（0=MPS独立需求 1=BOM相关需求）
    /// </summary>
    public int? DemandType { get; set; }

    /// <summary>
    /// 需求来源编码（MPS 编码或父项物料）
    /// </summary>
    public string? DemandSourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 需求数量
    /// </summary>
    public decimal? DemandQuantity { get; set; }

    /// <summary>
    /// 供应类型（0=现有库存 1=计划接收 2=净需求待供应）
    /// </summary>
    public int? SupplyType { get; set; }

    /// <summary>
    /// 供应来源编码（库存/PO/计划订单等标识）
    /// </summary>
    public string? SupplySourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应数量
    /// </summary>
    public decimal? SupplyQuantity { get; set; }

    /// <summary>
    /// 对冲数量（pegging）
    /// </summary>
    public decimal? PeggingQuantity { get; set; }

    /// <summary>
    /// 毛需求（快照）
    /// </summary>
    public decimal? GrossRequirement { get; set; }

    /// <summary>
    /// 现有库存（快照）
    /// </summary>
    public decimal? OnHandQuantity { get; set; }

    /// <summary>
    /// 计划接收（快照）
    /// </summary>
    public decimal? ScheduledReceipts { get; set; }

    /// <summary>
    /// 净需求（快照）
    /// </summary>
    public decimal? NetRequirement { get; set; }

    /// <summary>
    /// 供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）
    /// </summary>
    public int? ProcurementType { get; set; }

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人ID(非空;无当前用户时仓储填 900001)
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? CreatedBy { get; set; }

    /// <summary>
    /// 创建时间(非空)
    /// </summary>
    public DateTime? CreatedAt { get; set; }
}

// ========================================
// 导出 DTO
// ========================================

/// <summary>
/// MrpSupplyDemandTrace 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktMrpSupplyDemandTraceExportDto
{
    /// <summary>
    /// MrpSupplyDemandTraceID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MrpSupplyDemandTraceId { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
    /// </summary>
    public string PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
    /// </summary>
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 追溯编码（同次运算内可重复业务码；展示用）
    /// </summary>
    public string TraceCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 头表 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MaterialRequirementsPlanningHeaderId { get; set; }

    /// <summary>
    /// MRP 编码（冗余）
    /// </summary>
    public string MaterialRequirementsPlanningCode { get; set; } = string.Empty;

    /// <summary>
    /// MRP 明细行 ID（可空：汇总供应行）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? MaterialRequirementsPlanningLineId { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 父项物料编码
    /// </summary>
    public string? ParentMaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// BOM 层级
    /// </summary>
    public int BomLevel { get; set; } = 0;

    /// <summary>
    /// 需求日期
    /// </summary>
    public DateTime RequirementDate { get; set; }

    /// <summary>
    /// 计划批次
    /// </summary>
    public string? PlannedBatch { get; set; } = string.Empty;

    /// <summary>
    /// 需求类型（0=MPS独立需求 1=BOM相关需求）
    /// </summary>
    public int DemandType { get; set; } = 0;

    /// <summary>
    /// 需求来源编码（MPS 编码或父项物料）
    /// </summary>
    public string? DemandSourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 需求数量
    /// </summary>
    public decimal DemandQuantity { get; set; }

    /// <summary>
    /// 供应类型（0=现有库存 1=计划接收 2=净需求待供应）
    /// </summary>
    public int SupplyType { get; set; } = 0;

    /// <summary>
    /// 供应来源编码（库存/PO/计划订单等标识）
    /// </summary>
    public string? SupplySourceCode { get; set; } = string.Empty;

    /// <summary>
    /// 供应数量
    /// </summary>
    public decimal SupplyQuantity { get; set; }

    /// <summary>
    /// 对冲数量（pegging）
    /// </summary>
    public decimal PeggingQuantity { get; set; }

    /// <summary>
    /// 毛需求（快照）
    /// </summary>
    public decimal GrossRequirement { get; set; }

    /// <summary>
    /// 现有库存（快照）
    /// </summary>
    public decimal OnHandQuantity { get; set; }

    /// <summary>
    /// 计划接收（快照）
    /// </summary>
    public decimal ScheduledReceipts { get; set; }

    /// <summary>
    /// 净需求（快照）
    /// </summary>
    public decimal NetRequirement { get; set; }

    /// <summary>
    /// 供应类型（字典 logistics_procurement_type；0=自制 1=外购 2=委外）
    /// </summary>
    public int ProcurementType { get; set; } = 0;

    /// <summary>
    /// 扩展字段JSON
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
