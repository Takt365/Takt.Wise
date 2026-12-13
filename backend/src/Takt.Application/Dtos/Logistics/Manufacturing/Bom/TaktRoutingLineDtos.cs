// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Bom
// 文件名称：TaktRoutingLineDtos.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Auto Generated)
// 功能描述：RoutingLine 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktRoutingLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Bom;

// ========================================
// RoutingLine 响应 DTO
// ========================================

/// <summary>
/// 工艺路线明细表实体（工序序列）
/// 对应前端 TaktRoutingLineDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktRoutingLineDto : TaktCompanyDtoBase
{
    /// <summary>
    /// RoutingLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long RoutingLineId { get; set; }

    /// <summary>
    /// 工艺路线主表ID（主子表关系，序列化为string以避免Javascript精度问题）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long RoutingHeaderId { get; set; }

    /// <summary>
    /// 工艺路线主表名称（填充字段）
    /// </summary>
    public string? RoutingName { get; set; }

    /// <summary>
    /// 工艺路线编码（冗余字段，便于查询）
    /// </summary>
    public string RoutingCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 作业/工序计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 基本数量
    /// </summary>
    public decimal BaseQuantity { get; set; }

    /// <summary>
    /// 标准工时（分钟）
    /// </summary>
    public decimal StandardMinutes { get; set; }

    /// <summary>
    /// 工时单位（字典 logistics_manufacturing_time_unit；DictValue=MIN/H/S；MIN=分钟，H=小时，S=秒；默认 MIN）
    /// </summary>
    public string TimeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 标准点数
    /// </summary>
    public int StandardShorts { get; set; } = 0;

    /// <summary>
    /// 点数单位（字典 logistics_manufacturing_points_unit；DictValue=SHORT；SHORT=点数；默认 SHORT）
    /// </summary>
    public string PointsUnit { get; set; } = string.Empty;

    /// <summary>
    /// 点数转分钟汇率（字典 logistics_manufacturing_points_to_minutes_rate；DictValue=1/0.028/0.045；普通=1，AI=0.028，SMT=0.045；ConvertedMinutes = StandardShorts × rate ÷ BaseQuantity）
    /// </summary>
    public string PointsToMinutesRate { get; set; } = string.Empty;

    /// <summary>
    /// 转换后标准工时（分钟）
    /// </summary>
    public decimal ConvertedMinutes { get; set; }

    /// <summary>
    /// 准备时间（分钟），如换模、调试等
    /// </summary>
    public decimal SetupMinutes { get; set; }

    /// <summary>
    /// 清理时间（分钟），如清洁、整理等
    /// </summary>
    public decimal TeardownMinutes { get; set; }

    /// <summary>
    /// 检验（字典 sys_yes_no：0=否，1=是）
    /// </summary>
    public int IsInspection { get; set; } = 0;

    /// <summary>
    /// 排序号（回填）
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 工序说明
    /// </summary>
    public string? ProcessDescription { get; set; } = string.Empty;

    /// <summary>
    /// 工艺段类型（字典 logistics_manufacturing_process_segment_type：1=SMT，2=自插，3=手插，4=修正，5=总装）
    /// </summary>
    public int ProcessSegmentType { get; set; } = 0;

    /// <summary>
    /// 工序扩展 JSON（五段工艺差异化参数，如钢网/Feeder/扭矩/烙铁温度）
    /// </summary>
    public string? ExtJson { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 工艺路线主表（主表）
    /// （主表：TaktRoutingHeader）
    /// </summary>
    public TaktRoutingHeaderDto? RoutingHeader { get; set; }

    /// <summary>
    /// 工序参数定义
    /// （子表：TaktRoutingLineArgument）
    /// </summary>
    public List<TaktRoutingLineArgumentDto>? Arguments { get; set; }

}

// ========================================
// RoutingLine 查询 DTO
// ========================================

/// <summary>
/// RoutingLine 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktRoutingLineQueryDto : TaktPagedQuery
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
    /// 工艺路线主表ID（主子表关系，序列化为string以避免Javascript精度问题）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? RoutingHeaderId { get; set; }

    /// <summary>
    /// 工艺路线编码（冗余字段，便于查询）
    /// </summary>
    public string? RoutingCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 作业/工序计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 基本数量
    /// </summary>
    public decimal? BaseQuantity { get; set; }

    /// <summary>
    /// 标准工时（分钟）
    /// </summary>
    public decimal? StandardMinutes { get; set; }

    /// <summary>
    /// 工时单位（字典 logistics_manufacturing_time_unit；DictValue=MIN/H/S；MIN=分钟，H=小时，S=秒；默认 MIN）
    /// </summary>
    public string? TimeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 标准点数
    /// </summary>
    public int? StandardShorts { get; set; }

    /// <summary>
    /// 点数单位（字典 logistics_manufacturing_points_unit；DictValue=SHORT；SHORT=点数；默认 SHORT）
    /// </summary>
    public string? PointsUnit { get; set; } = string.Empty;

    /// <summary>
    /// 点数转分钟汇率（字典 logistics_manufacturing_points_to_minutes_rate；DictValue=1/0.028/0.045；普通=1，AI=0.028，SMT=0.045；ConvertedMinutes = StandardShorts × rate ÷ BaseQuantity）
    /// </summary>
    public string? PointsToMinutesRate { get; set; } = string.Empty;

    /// <summary>
    /// 转换后标准工时（分钟）
    /// </summary>
    public decimal? ConvertedMinutes { get; set; }

    /// <summary>
    /// 准备时间（分钟），如换模、调试等
    /// </summary>
    public decimal? SetupMinutes { get; set; }

    /// <summary>
    /// 清理时间（分钟），如清洁、整理等
    /// </summary>
    public decimal? TeardownMinutes { get; set; }

    /// <summary>
    /// 检验（字典 sys_yes_no：0=否，1=是）
    /// </summary>
    public int? IsInspection { get; set; }

    /// <summary>
    /// 排序号（回填）
    /// </summary>
    public int? SortOrder { get; set; }

    /// <summary>
    /// 工序说明
    /// </summary>
    public string? ProcessDescription { get; set; } = string.Empty;

    /// <summary>
    /// 工艺段类型（字典 logistics_manufacturing_process_segment_type：1=SMT，2=自插，3=手插，4=修正，5=总装）
    /// </summary>
    public int? ProcessSegmentType { get; set; }

    /// <summary>
    /// 工序扩展 JSON（五段工艺差异化参数，如钢网/Feeder/扭矩/烙铁温度）
    /// </summary>
    public string? ExtJson { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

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
// 创建RoutingLine DTO
// ========================================

/// <summary>
/// 创建RoutingLine DTO
/// </summary>
public class TaktRoutingLineCreateDto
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
    /// 工艺路线主表ID（主子表关系，序列化为string以避免Javascript精度问题）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long RoutingHeaderId { get; set; }

    /// <summary>
    /// 工艺路线编码（冗余字段，便于查询）
    /// </summary>
    public string RoutingCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 作业/工序计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    [Required(ErrorMessage = "作业/工序计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）不能为空")]
    public string BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 基本数量
    /// </summary>
    public decimal BaseQuantity { get; set; }

    /// <summary>
    /// 标准工时（分钟）
    /// </summary>
    public decimal StandardMinutes { get; set; }

    /// <summary>
    /// 工时单位（字典 logistics_manufacturing_time_unit；DictValue=MIN/H/S；MIN=分钟，H=小时，S=秒；默认 MIN）
    /// </summary>
    [Required(ErrorMessage = "工时单位（字典 logistics_manufacturing_time_unit；DictValue=MIN/H/S；MIN=分钟，H=小时，S=秒；默认 MIN）不能为空")]
    public string TimeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 标准点数
    /// </summary>
    public int StandardShorts { get; set; } = 0;

    /// <summary>
    /// 点数单位（字典 logistics_manufacturing_points_unit；DictValue=SHORT；SHORT=点数；默认 SHORT）
    /// </summary>
    [Required(ErrorMessage = "点数单位（字典 logistics_manufacturing_points_unit；DictValue=SHORT；SHORT=点数；默认 SHORT）不能为空")]
    public string PointsUnit { get; set; } = string.Empty;

    /// <summary>
    /// 点数转分钟汇率（字典 logistics_manufacturing_points_to_minutes_rate；DictValue=1/0.028/0.045；普通=1，AI=0.028，SMT=0.045；ConvertedMinutes = StandardShorts × rate ÷ BaseQuantity）
    /// </summary>
    [Required(ErrorMessage = "点数转分钟汇率（字典 logistics_manufacturing_points_to_minutes_rate；DictValue=1/0.028/0.045；普通=1，AI=0.028，SMT=0.045；ConvertedMinutes = StandardShorts × rate ÷ BaseQuantity）不能为空")]
    public string PointsToMinutesRate { get; set; } = string.Empty;

    /// <summary>
    /// 转换后标准工时（分钟）
    /// </summary>
    public decimal ConvertedMinutes { get; set; }

    /// <summary>
    /// 准备时间（分钟），如换模、调试等
    /// </summary>
    public decimal SetupMinutes { get; set; }

    /// <summary>
    /// 清理时间（分钟），如清洁、整理等
    /// </summary>
    public decimal TeardownMinutes { get; set; }

    /// <summary>
    /// 检验（字典 sys_yes_no：0=否，1=是）
    /// </summary>
    public int IsInspection { get; set; } = 0;

    /// <summary>
    /// 工序说明
    /// </summary>
    public string? ProcessDescription { get; set; } = string.Empty;

    /// <summary>
    /// 工艺段类型（字典 logistics_manufacturing_process_segment_type：1=SMT，2=自插，3=手插，4=修正，5=总装）
    /// </summary>
    public int ProcessSegmentType { get; set; } = 0;

    /// <summary>
    /// 工序扩展 JSON（五段工艺差异化参数，如钢网/Feeder/扭矩/烙铁温度）
    /// </summary>
    public string? ExtJson { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 工序参数定义（子表，级联保存）
    /// </summary>
    public List<TaktRoutingLineArgumentCreateDto>? Arguments { get; set; }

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
// 更新RoutingLine DTO
// ========================================

/// <summary>
/// 更新RoutingLine DTO
/// 继承 TaktRoutingLineCreateDto，添加 RoutingLineId 字段
/// </summary>
public class TaktRoutingLineUpdateDto : TaktRoutingLineCreateDto
{
    /// <summary>
    /// RoutingLineID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long RoutingLineId { get; set; }

    /// <summary>
    /// 工序参数定义（子表，级联保存）
    /// </summary>
    public new List<TaktRoutingLineArgumentUpdateDto>? Arguments { get; set; }

}

// ========================================
// RoutingLine 排序 DTO
// ========================================

/// <summary>
/// RoutingLine 排序更新 DTO
/// </summary>
public class TaktRoutingLineSortDto
{
    /// <summary>
    /// RoutingLineID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long RoutingLineId { get; set; }

    /// <summary>
    /// 排序号（回填）
    /// </summary>
    [Required(ErrorMessage = "排序号（回填）不能为空")]
    public int SortOrder { get; set; } = 0;
}

// ========================================
// RoutingLine 作废 DTO
// ========================================

/// <summary>
/// RoutingLine 作废/撤销作废 DTO
/// </summary>
public class TaktRoutingLineObsoleteDto
{
    /// <summary>
    /// RoutingLineID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long RoutingLineId { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; }
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// RoutingLine 导入模板行 DTO
/// </summary>
public class TaktRoutingLineTemplateDto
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
    /// 工艺路线主表ID（主子表关系，序列化为string以避免Javascript精度问题）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? RoutingHeaderId { get; set; }

    /// <summary>
    /// 工艺路线编码（冗余字段，便于查询）
    /// </summary>
    public string? RoutingCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 作业/工序计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 基本数量
    /// </summary>
    public decimal? BaseQuantity { get; set; }

    /// <summary>
    /// 标准工时（分钟）
    /// </summary>
    public decimal? StandardMinutes { get; set; }

    /// <summary>
    /// 工时单位（字典 logistics_manufacturing_time_unit；DictValue=MIN/H/S；MIN=分钟，H=小时，S=秒；默认 MIN）
    /// </summary>
    public string? TimeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 标准点数
    /// </summary>
    public int? StandardShorts { get; set; }

    /// <summary>
    /// 点数单位（字典 logistics_manufacturing_points_unit；DictValue=SHORT；SHORT=点数；默认 SHORT）
    /// </summary>
    public string? PointsUnit { get; set; } = string.Empty;

    /// <summary>
    /// 点数转分钟汇率（字典 logistics_manufacturing_points_to_minutes_rate；DictValue=1/0.028/0.045；普通=1，AI=0.028，SMT=0.045；ConvertedMinutes = StandardShorts × rate ÷ BaseQuantity）
    /// </summary>
    public string? PointsToMinutesRate { get; set; } = string.Empty;

    /// <summary>
    /// 转换后标准工时（分钟）
    /// </summary>
    public decimal? ConvertedMinutes { get; set; }

    /// <summary>
    /// 准备时间（分钟），如换模、调试等
    /// </summary>
    public decimal? SetupMinutes { get; set; }

    /// <summary>
    /// 清理时间（分钟），如清洁、整理等
    /// </summary>
    public decimal? TeardownMinutes { get; set; }

    /// <summary>
    /// 检验（字典 sys_yes_no：0=否，1=是）
    /// </summary>
    public int? IsInspection { get; set; }

    /// <summary>
    /// 工序说明
    /// </summary>
    public string? ProcessDescription { get; set; } = string.Empty;

    /// <summary>
    /// 工艺段类型（字典 logistics_manufacturing_process_segment_type：1=SMT，2=自插，3=手插，4=修正，5=总装）
    /// </summary>
    public int? ProcessSegmentType { get; set; }

    /// <summary>
    /// 工序扩展 JSON（五段工艺差异化参数，如钢网/Feeder/扭矩/烙铁温度）
    /// </summary>
    public string? ExtJson { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

    /// <summary>
    /// 工序参数定义（子表，级联保存）
    /// </summary>
    public List<TaktRoutingLineArgumentCreateDto>? Arguments { get; set; }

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
/// RoutingLine 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktRoutingLineImportDto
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
    /// 工艺路线主表ID（主子表关系，序列化为string以避免Javascript精度问题）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? RoutingHeaderId { get; set; }

    /// <summary>
    /// 工艺路线编码（冗余字段，便于查询）
    /// </summary>
    public string? RoutingCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 作业/工序计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 基本数量
    /// </summary>
    public decimal? BaseQuantity { get; set; }

    /// <summary>
    /// 标准工时（分钟）
    /// </summary>
    public decimal? StandardMinutes { get; set; }

    /// <summary>
    /// 工时单位（字典 logistics_manufacturing_time_unit；DictValue=MIN/H/S；MIN=分钟，H=小时，S=秒；默认 MIN）
    /// </summary>
    public string? TimeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 标准点数
    /// </summary>
    public int? StandardShorts { get; set; }

    /// <summary>
    /// 点数单位（字典 logistics_manufacturing_points_unit；DictValue=SHORT；SHORT=点数；默认 SHORT）
    /// </summary>
    public string? PointsUnit { get; set; } = string.Empty;

    /// <summary>
    /// 点数转分钟汇率（字典 logistics_manufacturing_points_to_minutes_rate；DictValue=1/0.028/0.045；普通=1，AI=0.028，SMT=0.045；ConvertedMinutes = StandardShorts × rate ÷ BaseQuantity）
    /// </summary>
    public string? PointsToMinutesRate { get; set; } = string.Empty;

    /// <summary>
    /// 转换后标准工时（分钟）
    /// </summary>
    public decimal? ConvertedMinutes { get; set; }

    /// <summary>
    /// 准备时间（分钟），如换模、调试等
    /// </summary>
    public decimal? SetupMinutes { get; set; }

    /// <summary>
    /// 清理时间（分钟），如清洁、整理等
    /// </summary>
    public decimal? TeardownMinutes { get; set; }

    /// <summary>
    /// 检验（字典 sys_yes_no：0=否，1=是）
    /// </summary>
    public int? IsInspection { get; set; }

    /// <summary>
    /// 工序说明
    /// </summary>
    public string? ProcessDescription { get; set; } = string.Empty;

    /// <summary>
    /// 工艺段类型（字典 logistics_manufacturing_process_segment_type：1=SMT，2=自插，3=手插，4=修正，5=总装）
    /// </summary>
    public int? ProcessSegmentType { get; set; }

    /// <summary>
    /// 工序扩展 JSON（五段工艺差异化参数，如钢网/Feeder/扭矩/烙铁温度）
    /// </summary>
    public string? ExtJson { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

    /// <summary>
    /// 工序参数定义（子表，级联保存）
    /// </summary>
    public List<TaktRoutingLineArgumentCreateDto>? Arguments { get; set; }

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
/// RoutingLine 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktRoutingLineExportDto
{
    /// <summary>
    /// RoutingLineID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long RoutingLineId { get; set; }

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
    /// 工艺路线主表ID（主子表关系，序列化为string以避免Javascript精度问题）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long RoutingHeaderId { get; set; }

    /// <summary>
    /// 工艺路线编码（冗余字段，便于查询）
    /// </summary>
    public string RoutingCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 作业/工序计量单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string BaseUnit { get; set; } = string.Empty;

    /// <summary>
    /// 基本数量
    /// </summary>
    public decimal BaseQuantity { get; set; }

    /// <summary>
    /// 标准工时（分钟）
    /// </summary>
    public decimal StandardMinutes { get; set; }

    /// <summary>
    /// 工时单位（字典 logistics_manufacturing_time_unit；DictValue=MIN/H/S；MIN=分钟，H=小时，S=秒；默认 MIN）
    /// </summary>
    public string TimeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 标准点数
    /// </summary>
    public int StandardShorts { get; set; } = 0;

    /// <summary>
    /// 点数单位（字典 logistics_manufacturing_points_unit；DictValue=SHORT；SHORT=点数；默认 SHORT）
    /// </summary>
    public string PointsUnit { get; set; } = string.Empty;

    /// <summary>
    /// 点数转分钟汇率（字典 logistics_manufacturing_points_to_minutes_rate；DictValue=1/0.028/0.045；普通=1，AI=0.028，SMT=0.045；ConvertedMinutes = StandardShorts × rate ÷ BaseQuantity）
    /// </summary>
    public string PointsToMinutesRate { get; set; } = string.Empty;

    /// <summary>
    /// 转换后标准工时（分钟）
    /// </summary>
    public decimal ConvertedMinutes { get; set; }

    /// <summary>
    /// 准备时间（分钟），如换模、调试等
    /// </summary>
    public decimal SetupMinutes { get; set; }

    /// <summary>
    /// 清理时间（分钟），如清洁、整理等
    /// </summary>
    public decimal TeardownMinutes { get; set; }

    /// <summary>
    /// 检验（字典 sys_yes_no：0=否，1=是）
    /// </summary>
    public int IsInspection { get; set; } = 0;

    /// <summary>
    /// 排序号（回填）
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 工序说明
    /// </summary>
    public string? ProcessDescription { get; set; } = string.Empty;

    /// <summary>
    /// 工艺段类型（字典 logistics_manufacturing_process_segment_type：1=SMT，2=自插，3=手插，4=修正，5=总装）
    /// </summary>
    public int ProcessSegmentType { get; set; } = 0;

    /// <summary>
    /// 工序扩展 JSON（五段工艺差异化参数，如钢网/Feeder/扭矩/烙铁温度）
    /// </summary>
    public string? ExtJson { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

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
