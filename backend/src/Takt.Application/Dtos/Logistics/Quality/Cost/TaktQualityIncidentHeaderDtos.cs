// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Quality.Cost
// 文件名称：TaktQualityIncidentHeaderDtos.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Auto Generated)
// 功能描述：QualityIncidentHeader 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktQualityIncidentHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Quality.Cost;

// ========================================
// QualityIncidentHeader 响应 DTO
// ========================================

/// <summary>
/// 品质事故主表,用于记录废弃单的基础信息(年月日、机种)及汇总数据
/// 对应前端 TaktQualityIncidentHeaderDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktQualityIncidentHeaderDto : TaktCompanyDtoBase
{
    /// <summary>
    /// QualityIncidentHeaderID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long QualityIncidentHeaderId { get; set; }

    /// <summary>
    /// 品质事故编码(唯一,如:QI-2026-0001)
    /// </summary>
    public string QualityIncidentCode { get; set; } = string.Empty;

    /// <summary>
    /// 事故日期
    /// </summary>
    public DateTime IncidentDate { get; set; }

    /// <summary>
    /// 间接人员费率(元/分钟)
    /// </summary>
    public decimal IndirectManpowerCostPerMinute { get; set; }

    /// <summary>
    /// 机种/产品型号
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// 事故内容(废弃原因)
    /// </summary>
    public string? IncidentReason { get; set; } = string.Empty;

    /// <summary>
    /// 废弃组编码（选项 TaktCostGroups/options?costGroupCategory=2；DictValue=CostGroupCode）
    /// </summary>
    public string? ScrapGroupCode { get; set; }

    /// <summary>
    /// 废弃组名称（冗余：按 ScrapGroupCode 取 TaktCostGroups.CostGroupName 联动）
    /// </summary>
    public string? ScrapGroupName { get; set; }

    /// <summary>
    /// 废弃总数(自动计算 = 各子表废弃数量合计)
    /// </summary>
    public decimal TotalScrapQuantity { get; set; }

    /// <summary>
    /// 总废弃费用(元,自动计算 = 各子表费用合计)
    /// </summary>
    public decimal TotalScrapCost { get; set; }

    /// <summary>
    /// 成本币种(CNY/USD/JPY等)
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 事故明细列表
    /// （子表：TaktQualityIncidentLine）
    /// </summary>
    public List<TaktQualityIncidentLineDto>? IncidentItems { get; set; }

}

// ========================================
// QualityIncidentHeader 查询 DTO
// ========================================

/// <summary>
/// QualityIncidentHeader 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktQualityIncidentHeaderQueryDto : TaktPagedQuery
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
    /// 品质事故编码(唯一,如:QI-2026-0001)
    /// </summary>
    public string? QualityIncidentCode { get; set; } = string.Empty;

    /// <summary>
    /// 事故日期（范围查询-开始）
    /// </summary>
    public DateTime? IncidentDateStart { get; set; }

    /// <summary>
    /// 事故日期（范围查询-结束）
    /// </summary>
    public DateTime? IncidentDateEnd { get; set; }

    /// <summary>
    /// 间接人员费率(元/分钟)
    /// </summary>
    public decimal? IndirectManpowerCostPerMinute { get; set; }

    /// <summary>
    /// 机种/产品型号
    /// </summary>
    public string? Model { get; set; } = string.Empty;

    /// <summary>
    /// 事故内容(废弃原因)
    /// </summary>
    public string? IncidentReason { get; set; } = string.Empty;

    /// <summary>
    /// 废弃组编码（选项 TaktCostGroups/options?costGroupCategory=2；DictValue=CostGroupCode）
    /// </summary>
    public string? ScrapGroupCode { get; set; }

    /// <summary>
    /// 废弃组名称（冗余：按 ScrapGroupCode 取 TaktCostGroups.CostGroupName 联动）
    /// </summary>
    public string? ScrapGroupName { get; set; }

    /// <summary>
    /// 废弃总数(自动计算 = 各子表废弃数量合计)
    /// </summary>
    public decimal? TotalScrapQuantity { get; set; }

    /// <summary>
    /// 总废弃费用(元,自动计算 = 各子表费用合计)
    /// </summary>
    public decimal? TotalScrapCost { get; set; }

    /// <summary>
    /// 成本币种(CNY/USD/JPY等)
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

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
// 创建QualityIncidentHeader DTO
// ========================================

/// <summary>
/// 创建QualityIncidentHeader DTO
/// </summary>
public class TaktQualityIncidentHeaderCreateDto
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
    /// 品质事故编码(唯一,如:QI-2026-0001)
    /// </summary>
    [Required(ErrorMessage = "品质事故编码(唯一,如:QI-2026-0001)不能为空")]
    public string QualityIncidentCode { get; set; } = string.Empty;

    /// <summary>
    /// 事故日期
    /// </summary>
    public DateTime IncidentDate { get; set; }

    /// <summary>
    /// 间接人员费率(元/分钟)
    /// </summary>
    public decimal IndirectManpowerCostPerMinute { get; set; }

    /// <summary>
    /// 机种/产品型号
    /// </summary>
    [Required(ErrorMessage = "机种/产品型号不能为空")]
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// 事故内容(废弃原因)
    /// </summary>
    public string? IncidentReason { get; set; } = string.Empty;

    /// <summary>
    /// 废弃组编码（选项 TaktCostGroups/options?costGroupCategory=2；DictValue=CostGroupCode）
    /// </summary>
    public string? ScrapGroupCode { get; set; }

    /// <summary>
    /// 废弃组名称（冗余：按 ScrapGroupCode 取 TaktCostGroups.CostGroupName 联动）
    /// </summary>
    public string? ScrapGroupName { get; set; }

    /// <summary>
    /// 废弃总数(自动计算 = 各子表废弃数量合计)
    /// </summary>
    public decimal TotalScrapQuantity { get; set; }

    /// <summary>
    /// 总废弃费用(元,自动计算 = 各子表费用合计)
    /// </summary>
    public decimal TotalScrapCost { get; set; }

    /// <summary>
    /// 成本币种(CNY/USD/JPY等)
    /// </summary>
    [Required(ErrorMessage = "成本币种(CNY/USD/JPY等)不能为空")]
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 事故明细列表（子表，级联保存）
    /// </summary>
    public List<TaktQualityIncidentLineCreateDto>? IncidentItems { get; set; }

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
// 更新QualityIncidentHeader DTO
// ========================================

/// <summary>
/// 更新QualityIncidentHeader DTO
/// 继承 TaktQualityIncidentHeaderCreateDto，添加 QualityIncidentHeaderId 字段
/// </summary>
public class TaktQualityIncidentHeaderUpdateDto : TaktQualityIncidentHeaderCreateDto
{
    /// <summary>
    /// QualityIncidentHeaderID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long QualityIncidentHeaderId { get; set; }

    /// <summary>
    /// 事故明细列表（子表，级联保存）
    /// </summary>
    public new List<TaktQualityIncidentLineUpdateDto>? IncidentItems { get; set; }

}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// QualityIncidentHeader 导入模板行 DTO
/// </summary>
public class TaktQualityIncidentHeaderTemplateDto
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
    /// 品质事故编码(唯一,如:QI-2026-0001)
    /// </summary>
    public string? QualityIncidentCode { get; set; } = string.Empty;

    /// <summary>
    /// 事故日期
    /// </summary>
    public DateTime? IncidentDate { get; set; }

    /// <summary>
    /// 间接人员费率(元/分钟)
    /// </summary>
    public decimal? IndirectManpowerCostPerMinute { get; set; }

    /// <summary>
    /// 机种/产品型号
    /// </summary>
    public string? Model { get; set; } = string.Empty;

    /// <summary>
    /// 事故内容(废弃原因)
    /// </summary>
    public string? IncidentReason { get; set; } = string.Empty;

    /// <summary>
    /// 废弃组编码（选项 TaktCostGroups/options?costGroupCategory=2；DictValue=CostGroupCode）
    /// </summary>
    public string? ScrapGroupCode { get; set; }

    /// <summary>
    /// 废弃组名称（冗余：按 ScrapGroupCode 取 TaktCostGroups.CostGroupName 联动）
    /// </summary>
    public string? ScrapGroupName { get; set; }

    /// <summary>
    /// 废弃总数(自动计算 = 各子表废弃数量合计)
    /// </summary>
    public decimal? TotalScrapQuantity { get; set; }

    /// <summary>
    /// 总废弃费用(元,自动计算 = 各子表费用合计)
    /// </summary>
    public decimal? TotalScrapCost { get; set; }

    /// <summary>
    /// 成本币种(CNY/USD/JPY等)
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 事故明细列表（子表，级联保存）
    /// </summary>
    public List<TaktQualityIncidentLineCreateDto>? IncidentItems { get; set; }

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
/// QualityIncidentHeader 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktQualityIncidentHeaderImportDto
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
    /// 品质事故编码(唯一,如:QI-2026-0001)
    /// </summary>
    public string? QualityIncidentCode { get; set; } = string.Empty;

    /// <summary>
    /// 事故日期
    /// </summary>
    public DateTime? IncidentDate { get; set; }

    /// <summary>
    /// 间接人员费率(元/分钟)
    /// </summary>
    public decimal? IndirectManpowerCostPerMinute { get; set; }

    /// <summary>
    /// 机种/产品型号
    /// </summary>
    public string? Model { get; set; } = string.Empty;

    /// <summary>
    /// 事故内容(废弃原因)
    /// </summary>
    public string? IncidentReason { get; set; } = string.Empty;

    /// <summary>
    /// 废弃组编码（选项 TaktCostGroups/options?costGroupCategory=2；DictValue=CostGroupCode）
    /// </summary>
    public string? ScrapGroupCode { get; set; }

    /// <summary>
    /// 废弃组名称（冗余：按 ScrapGroupCode 取 TaktCostGroups.CostGroupName 联动）
    /// </summary>
    public string? ScrapGroupName { get; set; }

    /// <summary>
    /// 废弃总数(自动计算 = 各子表废弃数量合计)
    /// </summary>
    public decimal? TotalScrapQuantity { get; set; }

    /// <summary>
    /// 总废弃费用(元,自动计算 = 各子表费用合计)
    /// </summary>
    public decimal? TotalScrapCost { get; set; }

    /// <summary>
    /// 成本币种(CNY/USD/JPY等)
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 事故明细列表（子表，级联保存）
    /// </summary>
    public List<TaktQualityIncidentLineCreateDto>? IncidentItems { get; set; }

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
/// QualityIncidentHeader 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktQualityIncidentHeaderExportDto
{
    /// <summary>
    /// QualityIncidentHeaderID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long QualityIncidentHeaderId { get; set; }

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
    /// 品质事故编码(唯一,如:QI-2026-0001)
    /// </summary>
    public string QualityIncidentCode { get; set; } = string.Empty;

    /// <summary>
    /// 事故日期
    /// </summary>
    public DateTime IncidentDate { get; set; }

    /// <summary>
    /// 间接人员费率(元/分钟)
    /// </summary>
    public decimal IndirectManpowerCostPerMinute { get; set; }

    /// <summary>
    /// 机种/产品型号
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// 事故内容(废弃原因)
    /// </summary>
    public string? IncidentReason { get; set; } = string.Empty;

    /// <summary>
    /// 废弃组编码（选项 TaktCostGroups/options?costGroupCategory=2；DictValue=CostGroupCode）
    /// </summary>
    public string? ScrapGroupCode { get; set; }

    /// <summary>
    /// 废弃组名称（冗余：按 ScrapGroupCode 取 TaktCostGroups.CostGroupName 联动）
    /// </summary>
    public string? ScrapGroupName { get; set; }

    /// <summary>
    /// 废弃总数(自动计算 = 各子表废弃数量合计)
    /// </summary>
    public decimal TotalScrapQuantity { get; set; }

    /// <summary>
    /// 总废弃费用(元,自动计算 = 各子表费用合计)
    /// </summary>
    public decimal TotalScrapCost { get; set; }

    /// <summary>
    /// 成本币种(CNY/USD/JPY等)
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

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
