// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Quality.Complaint
// 文件名称：TaktSupplierEvaluationLineDtos.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Auto Generated)
// 功能描述：SupplierEvaluationLine 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktSupplierEvaluationLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Quality.Complaint;

// ========================================
// SupplierEvaluationLine 响应 DTO
// ========================================

/// <summary>
/// 供应商评价考核项目明细实体
/// 对应前端 TaktSupplierEvaluationLineDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktSupplierEvaluationLineDto : TaktCompanyDtoBase
{
    /// <summary>
    /// SupplierEvaluationLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SupplierEvaluationLineId { get; set; }

    /// <summary>
    /// 评价表 ID（选项 TaktSupplierEvaluationHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SupplierEvaluationHeaderId { get; set; }

    /// <summary>
    /// 评价表 名称（填充字段）
    /// </summary>
    public string? EvaluationName { get; set; }

    /// <summary>
    /// 评价表编码（冗余字段，便于查询）
    /// </summary>
    public string SupplierEvaluationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 评价类别类型（字典 logistics_quality_evaluation_category）
    /// </summary>
    public int CategoryType { get; set; } = 0;

    /// <summary>
    /// 评价项目名称
    /// </summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>
    /// 评价项目说明
    /// </summary>
    public string? ItemDescription { get; set; } = string.Empty;

    /// <summary>
    /// 权重（%）
    /// </summary>
    public int Weight { get; set; } = 0;

    /// <summary>
    /// 评分标准
    /// </summary>
    public string? ScoringStandard { get; set; } = string.Empty;

    /// <summary>
    /// 评分（0-100分）
    /// </summary>
    public int? Score { get; set; }

    /// <summary>
    /// 评级（字典 logistics_quality_supplier_rating）
    /// </summary>
    public int? RatingLevel { get; set; }

    /// <summary>
    /// 评价说明/事实依据
    /// </summary>
    public string? EvaluationComment { get; set; } = string.Empty;

    /// <summary>
    /// 存在问题
    /// </summary>
    public string? ExistingIssues { get; set; } = string.Empty;

    /// <summary>
    /// 改进要求
    /// </summary>
    public string? ImprovementRequirement { get; set; } = string.Empty;

    /// <summary>
    /// 整改要求（0=无需整改，1=限期整改，2=重点整改）
    /// </summary>
    public int RectificationRequired { get; set; } = 0;

    /// <summary>
    /// 整改期限
    /// </summary>
    public DateTime? RectificationDeadline { get; set; }

    /// <summary>
    /// 整改状态（字典 logistics_quality_rectification_status）
    /// </summary>
    public int RectificationStatus { get; set; } = 0;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 评价表主表
    /// （主表：TaktSupplierEvaluationHeader）
    /// </summary>
    public TaktSupplierEvaluationHeaderDto? Evaluation { get; set; }

}

// ========================================
// SupplierEvaluationLine 查询 DTO
// ========================================

/// <summary>
/// SupplierEvaluationLine 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktSupplierEvaluationLineQueryDto : TaktPagedQuery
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
    /// 评价表 ID（选项 TaktSupplierEvaluationHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SupplierEvaluationHeaderId { get; set; }

    /// <summary>
    /// 评价表编码（冗余字段，便于查询）
    /// </summary>
    public string? SupplierEvaluationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 评价类别类型（字典 logistics_quality_evaluation_category）
    /// </summary>
    public int? CategoryType { get; set; }

    /// <summary>
    /// 评价项目名称
    /// </summary>
    public string? ItemName { get; set; } = string.Empty;

    /// <summary>
    /// 评价项目说明
    /// </summary>
    public string? ItemDescription { get; set; } = string.Empty;

    /// <summary>
    /// 权重（%）
    /// </summary>
    public int? Weight { get; set; }

    /// <summary>
    /// 评分标准
    /// </summary>
    public string? ScoringStandard { get; set; } = string.Empty;

    /// <summary>
    /// 评分（0-100分）
    /// </summary>
    public int? Score { get; set; }

    /// <summary>
    /// 评级（字典 logistics_quality_supplier_rating）
    /// </summary>
    public int? RatingLevel { get; set; }

    /// <summary>
    /// 评价说明/事实依据
    /// </summary>
    public string? EvaluationComment { get; set; } = string.Empty;

    /// <summary>
    /// 存在问题
    /// </summary>
    public string? ExistingIssues { get; set; } = string.Empty;

    /// <summary>
    /// 改进要求
    /// </summary>
    public string? ImprovementRequirement { get; set; } = string.Empty;

    /// <summary>
    /// 整改要求（0=无需整改，1=限期整改，2=重点整改）
    /// </summary>
    public int? RectificationRequired { get; set; }

    /// <summary>
    /// 整改期限（范围查询-开始）
    /// </summary>
    public DateTime? RectificationDeadlineStart { get; set; }

    /// <summary>
    /// 整改期限（范围查询-结束）
    /// </summary>
    public DateTime? RectificationDeadlineEnd { get; set; }

    /// <summary>
    /// 整改状态（字典 logistics_quality_rectification_status）
    /// </summary>
    public int? RectificationStatus { get; set; }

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
// 创建SupplierEvaluationLine DTO
// ========================================

/// <summary>
/// 创建SupplierEvaluationLine DTO
/// </summary>
public class TaktSupplierEvaluationLineCreateDto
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
    /// 评价表 ID（选项 TaktSupplierEvaluationHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SupplierEvaluationHeaderId { get; set; }

    /// <summary>
    /// 评价表编码（冗余字段，便于查询）
    /// </summary>
    [Required(ErrorMessage = "评价表编码（冗余字段，便于查询）不能为空")]
    public string SupplierEvaluationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 评价类别类型（字典 logistics_quality_evaluation_category）
    /// </summary>
    public int CategoryType { get; set; } = 0;

    /// <summary>
    /// 评价项目名称
    /// </summary>
    [Required(ErrorMessage = "评价项目名称不能为空")]
    public string ItemName { get; set; } = string.Empty;

    /// <summary>
    /// 评价项目说明
    /// </summary>
    public string? ItemDescription { get; set; } = string.Empty;

    /// <summary>
    /// 权重（%）
    /// </summary>
    public int Weight { get; set; } = 0;

    /// <summary>
    /// 评分标准
    /// </summary>
    public string? ScoringStandard { get; set; } = string.Empty;

    /// <summary>
    /// 评分（0-100分）
    /// </summary>
    public int? Score { get; set; }

    /// <summary>
    /// 评级（字典 logistics_quality_supplier_rating）
    /// </summary>
    public int? RatingLevel { get; set; }

    /// <summary>
    /// 评价说明/事实依据
    /// </summary>
    public string? EvaluationComment { get; set; } = string.Empty;

    /// <summary>
    /// 存在问题
    /// </summary>
    public string? ExistingIssues { get; set; } = string.Empty;

    /// <summary>
    /// 改进要求
    /// </summary>
    public string? ImprovementRequirement { get; set; } = string.Empty;

    /// <summary>
    /// 整改要求（0=无需整改，1=限期整改，2=重点整改）
    /// </summary>
    public int RectificationRequired { get; set; } = 0;

    /// <summary>
    /// 整改期限
    /// </summary>
    public DateTime? RectificationDeadline { get; set; }

    /// <summary>
    /// 整改状态（字典 logistics_quality_rectification_status）
    /// </summary>
    public int RectificationStatus { get; set; } = 0;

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

}

// ========================================
// 更新SupplierEvaluationLine DTO
// ========================================

/// <summary>
/// 更新SupplierEvaluationLine DTO
/// 继承 TaktSupplierEvaluationLineCreateDto，添加 SupplierEvaluationLineId 字段
/// </summary>
public class TaktSupplierEvaluationLineUpdateDto : TaktSupplierEvaluationLineCreateDto
{
    /// <summary>
    /// SupplierEvaluationLineID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SupplierEvaluationLineId { get; set; }

}

// ========================================
// SupplierEvaluationLine 状态 DTO
// ========================================

/// <summary>
/// SupplierEvaluationLine 状态更新 DTO
/// </summary>
public class TaktSupplierEvaluationLineStatusDto
{
    /// <summary>
    /// SupplierEvaluationLineID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SupplierEvaluationLineId { get; set; }

    /// <summary>
    /// 整改状态（字典 logistics_quality_rectification_status）
    /// </summary>
    [Required(ErrorMessage = "整改状态（字典 logistics_quality_rectification_status）不能为空")]
    public int RectificationStatus { get; set; } = 0;
}

// ========================================
// SupplierEvaluationLine 作废 DTO
// ========================================

/// <summary>
/// SupplierEvaluationLine 作废/撤销作废 DTO
/// </summary>
public class TaktSupplierEvaluationLineObsoleteDto
{
    /// <summary>
    /// SupplierEvaluationLineID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SupplierEvaluationLineId { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; }
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// SupplierEvaluationLine 导入模板行 DTO
/// </summary>
public class TaktSupplierEvaluationLineTemplateDto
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
    /// 评价表 ID（选项 TaktSupplierEvaluationHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SupplierEvaluationHeaderId { get; set; }

    /// <summary>
    /// 评价表编码（冗余字段，便于查询）
    /// </summary>
    public string? SupplierEvaluationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 评价类别类型（字典 logistics_quality_evaluation_category）
    /// </summary>
    public int? CategoryType { get; set; }

    /// <summary>
    /// 评价项目名称
    /// </summary>
    public string? ItemName { get; set; } = string.Empty;

    /// <summary>
    /// 评价项目说明
    /// </summary>
    public string? ItemDescription { get; set; } = string.Empty;

    /// <summary>
    /// 权重（%）
    /// </summary>
    public int? Weight { get; set; }

    /// <summary>
    /// 评分标准
    /// </summary>
    public string? ScoringStandard { get; set; } = string.Empty;

    /// <summary>
    /// 评分（0-100分）
    /// </summary>
    public int? Score { get; set; }

    /// <summary>
    /// 评级（字典 logistics_quality_supplier_rating）
    /// </summary>
    public int? RatingLevel { get; set; }

    /// <summary>
    /// 评价说明/事实依据
    /// </summary>
    public string? EvaluationComment { get; set; } = string.Empty;

    /// <summary>
    /// 存在问题
    /// </summary>
    public string? ExistingIssues { get; set; } = string.Empty;

    /// <summary>
    /// 改进要求
    /// </summary>
    public string? ImprovementRequirement { get; set; } = string.Empty;

    /// <summary>
    /// 整改要求（0=无需整改，1=限期整改，2=重点整改）
    /// </summary>
    public int? RectificationRequired { get; set; }

    /// <summary>
    /// 整改期限
    /// </summary>
    public DateTime? RectificationDeadline { get; set; }

    /// <summary>
    /// 整改状态（字典 logistics_quality_rectification_status）
    /// </summary>
    public int? RectificationStatus { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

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
/// SupplierEvaluationLine 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktSupplierEvaluationLineImportDto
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
    /// 评价表 ID（选项 TaktSupplierEvaluationHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SupplierEvaluationHeaderId { get; set; }

    /// <summary>
    /// 评价表编码（冗余字段，便于查询）
    /// </summary>
    public string? SupplierEvaluationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 评价类别类型（字典 logistics_quality_evaluation_category）
    /// </summary>
    public int? CategoryType { get; set; }

    /// <summary>
    /// 评价项目名称
    /// </summary>
    public string? ItemName { get; set; } = string.Empty;

    /// <summary>
    /// 评价项目说明
    /// </summary>
    public string? ItemDescription { get; set; } = string.Empty;

    /// <summary>
    /// 权重（%）
    /// </summary>
    public int? Weight { get; set; }

    /// <summary>
    /// 评分标准
    /// </summary>
    public string? ScoringStandard { get; set; } = string.Empty;

    /// <summary>
    /// 评分（0-100分）
    /// </summary>
    public int? Score { get; set; }

    /// <summary>
    /// 评级（字典 logistics_quality_supplier_rating）
    /// </summary>
    public int? RatingLevel { get; set; }

    /// <summary>
    /// 评价说明/事实依据
    /// </summary>
    public string? EvaluationComment { get; set; } = string.Empty;

    /// <summary>
    /// 存在问题
    /// </summary>
    public string? ExistingIssues { get; set; } = string.Empty;

    /// <summary>
    /// 改进要求
    /// </summary>
    public string? ImprovementRequirement { get; set; } = string.Empty;

    /// <summary>
    /// 整改要求（0=无需整改，1=限期整改，2=重点整改）
    /// </summary>
    public int? RectificationRequired { get; set; }

    /// <summary>
    /// 整改期限
    /// </summary>
    public DateTime? RectificationDeadline { get; set; }

    /// <summary>
    /// 整改状态（字典 logistics_quality_rectification_status）
    /// </summary>
    public int? RectificationStatus { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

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
/// SupplierEvaluationLine 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktSupplierEvaluationLineExportDto
{
    /// <summary>
    /// SupplierEvaluationLineID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SupplierEvaluationLineId { get; set; }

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
    /// 评价表 ID（选项 TaktSupplierEvaluationHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SupplierEvaluationHeaderId { get; set; }

    /// <summary>
    /// 评价表编码（冗余字段，便于查询）
    /// </summary>
    public string SupplierEvaluationCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 评价类别类型（字典 logistics_quality_evaluation_category）
    /// </summary>
    public int CategoryType { get; set; } = 0;

    /// <summary>
    /// 评价项目名称
    /// </summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>
    /// 评价项目说明
    /// </summary>
    public string? ItemDescription { get; set; } = string.Empty;

    /// <summary>
    /// 权重（%）
    /// </summary>
    public int Weight { get; set; } = 0;

    /// <summary>
    /// 评分标准
    /// </summary>
    public string? ScoringStandard { get; set; } = string.Empty;

    /// <summary>
    /// 评分（0-100分）
    /// </summary>
    public int? Score { get; set; }

    /// <summary>
    /// 评级（字典 logistics_quality_supplier_rating）
    /// </summary>
    public int? RatingLevel { get; set; }

    /// <summary>
    /// 评价说明/事实依据
    /// </summary>
    public string? EvaluationComment { get; set; } = string.Empty;

    /// <summary>
    /// 存在问题
    /// </summary>
    public string? ExistingIssues { get; set; } = string.Empty;

    /// <summary>
    /// 改进要求
    /// </summary>
    public string? ImprovementRequirement { get; set; } = string.Empty;

    /// <summary>
    /// 整改要求（0=无需整改，1=限期整改，2=重点整改）
    /// </summary>
    public int RectificationRequired { get; set; } = 0;

    /// <summary>
    /// 整改期限
    /// </summary>
    public DateTime? RectificationDeadline { get; set; }

    /// <summary>
    /// 整改状态（字典 logistics_quality_rectification_status）
    /// </summary>
    public int RectificationStatus { get; set; } = 0;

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
