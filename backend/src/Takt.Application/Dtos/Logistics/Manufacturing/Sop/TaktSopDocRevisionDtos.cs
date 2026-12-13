// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Sop
// 文件名称：TaktSopDocRevisionDtos.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Auto Generated)
// 功能描述：SopDocRevision 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktSopDocRevision 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Sop;

// ========================================
// SopDocRevision 响应 DTO
// ========================================

/// <summary>
/// SOP 版本实体
/// 对应前端 TaktSopDocRevisionDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktSopDocRevisionDto : TaktCompanyDtoBase
{
    /// <summary>
    /// SopRevisionID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocRevisionId { get; set; }

    /// <summary>
    /// SOP 文档头 ID（选项 TaktSopDocHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocHeaderId { get; set; }

    /// <summary>
    /// SOP 文档头 名称（填充字段）
    /// </summary>
    public string? SopName { get; set; }

    /// <summary>
    /// 版本号（主版本.次版本，如 1.0、A.01）
    /// </summary>
    public string Revision { get; set; } = string.Empty;

    /// <summary>
    /// 受控 PDF URL
    /// </summary>
    public string? FileUrl { get; set; } = string.Empty;

    /// <summary>
    /// 变更说明
    /// </summary>
    public string? ChangeDesc { get; set; } = string.Empty;

    /// <summary>
    /// 关联 ECN 主表 ID（选项 TaktEcs/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? EcnId { get; set; }

    /// <summary>
    /// 关联 ECN 主表 名称（填充字段）
    /// </summary>
    public string? EcnName { get; set; }

    /// <summary>
    /// 是否锁定（字典 sys_yes_no；0=否，1=是）
    /// </summary>
    public int IsLocked { get; set; } = 0;

    /// <summary>
    /// 是否强制班组长确认（字典 sys_yes_no；0=否，1=是）
    /// </summary>
    public int ForceLeaderAck { get; set; } = 0;

    /// <summary>
    /// 版本状态（字典 sys_lifecycle_status；1=编制中，2=审核中，3=已生效，4=已废止）
    /// </summary>
    public int RevisionStatus { get; set; } = 0;

    /// <summary>
    /// 生效规则（字典 logistics_sop_effective_rule；1=立即生效，2=按工单生效）
    /// </summary>
    public int EffectiveRule { get; set; } = 0;

    /// <summary>
    /// SOP 文档头
    /// （主表：TaktSopDocHeader）
    /// </summary>
    public TaktSopDocHeaderDto? SopDocHeader { get; set; }

    /// <summary>
    /// 多语言正文
    /// （子表：TaktSopDocContent）
    /// </summary>
    public List<TaktSopDocContentDto>? Contents { get; set; }

}

// ========================================
// SopDocRevision 查询 DTO
// ========================================

/// <summary>
/// SopDocRevision 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktSopDocRevisionQueryDto : TaktPagedQuery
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
    /// SOP 文档头 ID（选项 TaktSopDocHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SopDocHeaderId { get; set; }

    /// <summary>
    /// 版本号（主版本.次版本，如 1.0、A.01）
    /// </summary>
    public string? Revision { get; set; } = string.Empty;

    /// <summary>
    /// 受控 PDF URL
    /// </summary>
    public string? FileUrl { get; set; } = string.Empty;

    /// <summary>
    /// 变更说明
    /// </summary>
    public string? ChangeDesc { get; set; } = string.Empty;

    /// <summary>
    /// 关联 ECN 主表 ID（选项 TaktEcs/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? EcnId { get; set; }

    /// <summary>
    /// 是否锁定（字典 sys_yes_no；0=否，1=是）
    /// </summary>
    public int? IsLocked { get; set; }

    /// <summary>
    /// 是否强制班组长确认（字典 sys_yes_no；0=否，1=是）
    /// </summary>
    public int? ForceLeaderAck { get; set; }

    /// <summary>
    /// 版本状态（字典 sys_lifecycle_status；1=编制中，2=审核中，3=已生效，4=已废止）
    /// </summary>
    public int? RevisionStatus { get; set; }

    /// <summary>
    /// 生效规则（字典 logistics_sop_effective_rule；1=立即生效，2=按工单生效）
    /// </summary>
    public int? EffectiveRule { get; set; }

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
// 创建SopDocRevision DTO
// ========================================

/// <summary>
/// 创建SopDocRevision DTO
/// </summary>
public class TaktSopDocRevisionCreateDto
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
    /// SOP 文档头 ID（选项 TaktSopDocHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocHeaderId { get; set; }

    /// <summary>
    /// 版本号（主版本.次版本，如 1.0、A.01）
    /// </summary>
    [Required(ErrorMessage = "版本号（主版本.次版本，如 1.0、A.01）不能为空")]
    public string Revision { get; set; } = string.Empty;

    /// <summary>
    /// 受控 PDF URL
    /// </summary>
    public string? FileUrl { get; set; } = string.Empty;

    /// <summary>
    /// 变更说明
    /// </summary>
    public string? ChangeDesc { get; set; } = string.Empty;

    /// <summary>
    /// 关联 ECN 主表 ID（选项 TaktEcs/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? EcnId { get; set; }

    /// <summary>
    /// 是否锁定（字典 sys_yes_no；0=否，1=是）
    /// </summary>
    public int IsLocked { get; set; } = 0;

    /// <summary>
    /// 是否强制班组长确认（字典 sys_yes_no；0=否，1=是）
    /// </summary>
    public int ForceLeaderAck { get; set; } = 0;

    /// <summary>
    /// 版本状态（字典 sys_lifecycle_status；1=编制中，2=审核中，3=已生效，4=已废止）
    /// </summary>
    public int RevisionStatus { get; set; } = 0;

    /// <summary>
    /// 生效规则（字典 logistics_sop_effective_rule；1=立即生效，2=按工单生效）
    /// </summary>
    public int EffectiveRule { get; set; } = 0;

    /// <summary>
    /// 多语言正文（子表，级联保存）
    /// </summary>
    public List<TaktSopDocContentCreateDto>? Contents { get; set; }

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
// 更新SopDocRevision DTO
// ========================================

/// <summary>
/// 更新SopDocRevision DTO
/// 继承 TaktSopDocRevisionCreateDto，添加 SopDocRevisionId 字段
/// </summary>
public class TaktSopDocRevisionUpdateDto : TaktSopDocRevisionCreateDto
{
    /// <summary>
    /// SopRevisionID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocRevisionId { get; set; }

    /// <summary>
    /// 多语言正文（子表，级联保存）
    /// </summary>
    public new List<TaktSopDocContentUpdateDto>? Contents { get; set; }

}

// ========================================
// SopDocRevision 状态 DTO
// ========================================

/// <summary>
/// SopDocRevision 状态更新 DTO
/// </summary>
public class TaktSopRevisionStatusDto
{
    /// <summary>
    /// SopRevisionID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocRevisionId { get; set; }

    /// <summary>
    /// 版本状态（字典 sys_lifecycle_status；1=编制中，2=审核中，3=已生效，4=已废止）
    /// </summary>
    [Required(ErrorMessage = "版本状态（字典 sys_lifecycle_status；1=编制中，2=审核中，3=已生效，4=已废止）不能为空")]
    public int RevisionStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// SopDocRevision 导入模板行 DTO
/// </summary>
public class TaktSopDocRevisionTemplateDto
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
    /// SOP 文档头 ID（选项 TaktSopDocHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SopDocHeaderId { get; set; }

    /// <summary>
    /// 版本号（主版本.次版本，如 1.0、A.01）
    /// </summary>
    public string? Revision { get; set; } = string.Empty;

    /// <summary>
    /// 受控 PDF URL
    /// </summary>
    public string? FileUrl { get; set; } = string.Empty;

    /// <summary>
    /// 变更说明
    /// </summary>
    public string? ChangeDesc { get; set; } = string.Empty;

    /// <summary>
    /// 关联 ECN 主表 ID（选项 TaktEcs/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? EcnId { get; set; }

    /// <summary>
    /// 是否锁定（字典 sys_yes_no；0=否，1=是）
    /// </summary>
    public int? IsLocked { get; set; }

    /// <summary>
    /// 是否强制班组长确认（字典 sys_yes_no；0=否，1=是）
    /// </summary>
    public int? ForceLeaderAck { get; set; }

    /// <summary>
    /// 版本状态（字典 sys_lifecycle_status；1=编制中，2=审核中，3=已生效，4=已废止）
    /// </summary>
    public int? RevisionStatus { get; set; }

    /// <summary>
    /// 生效规则（字典 logistics_sop_effective_rule；1=立即生效，2=按工单生效）
    /// </summary>
    public int? EffectiveRule { get; set; }

    /// <summary>
    /// 多语言正文（子表，级联保存）
    /// </summary>
    public List<TaktSopDocContentCreateDto>? Contents { get; set; }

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
/// SopDocRevision 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktSopDocRevisionImportDto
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
    /// SOP 文档头 ID（选项 TaktSopDocHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SopDocHeaderId { get; set; }

    /// <summary>
    /// 版本号（主版本.次版本，如 1.0、A.01）
    /// </summary>
    public string? Revision { get; set; } = string.Empty;

    /// <summary>
    /// 受控 PDF URL
    /// </summary>
    public string? FileUrl { get; set; } = string.Empty;

    /// <summary>
    /// 变更说明
    /// </summary>
    public string? ChangeDesc { get; set; } = string.Empty;

    /// <summary>
    /// 关联 ECN 主表 ID（选项 TaktEcs/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? EcnId { get; set; }

    /// <summary>
    /// 是否锁定（字典 sys_yes_no；0=否，1=是）
    /// </summary>
    public int? IsLocked { get; set; }

    /// <summary>
    /// 是否强制班组长确认（字典 sys_yes_no；0=否，1=是）
    /// </summary>
    public int? ForceLeaderAck { get; set; }

    /// <summary>
    /// 版本状态（字典 sys_lifecycle_status；1=编制中，2=审核中，3=已生效，4=已废止）
    /// </summary>
    public int? RevisionStatus { get; set; }

    /// <summary>
    /// 生效规则（字典 logistics_sop_effective_rule；1=立即生效，2=按工单生效）
    /// </summary>
    public int? EffectiveRule { get; set; }

    /// <summary>
    /// 多语言正文（子表，级联保存）
    /// </summary>
    public List<TaktSopDocContentCreateDto>? Contents { get; set; }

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
/// SopDocRevision 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktSopDocRevisionExportDto
{
    /// <summary>
    /// SopRevisionID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocRevisionId { get; set; }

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
    /// SOP 文档头 ID（选项 TaktSopDocHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SopDocHeaderId { get; set; }

    /// <summary>
    /// 版本号（主版本.次版本，如 1.0、A.01）
    /// </summary>
    public string Revision { get; set; } = string.Empty;

    /// <summary>
    /// 受控 PDF URL
    /// </summary>
    public string? FileUrl { get; set; } = string.Empty;

    /// <summary>
    /// 变更说明
    /// </summary>
    public string? ChangeDesc { get; set; } = string.Empty;

    /// <summary>
    /// 关联 ECN 主表 ID（选项 TaktEcs/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? EcnId { get; set; }

    /// <summary>
    /// 是否锁定（字典 sys_yes_no；0=否，1=是）
    /// </summary>
    public int IsLocked { get; set; } = 0;

    /// <summary>
    /// 是否强制班组长确认（字典 sys_yes_no；0=否，1=是）
    /// </summary>
    public int ForceLeaderAck { get; set; } = 0;

    /// <summary>
    /// 版本状态（字典 sys_lifecycle_status；1=编制中，2=审核中，3=已生效，4=已废止）
    /// </summary>
    public int RevisionStatus { get; set; } = 0;

    /// <summary>
    /// 生效规则（字典 logistics_sop_effective_rule；1=立即生效，2=按工单生效）
    /// </summary>
    public int EffectiveRule { get; set; } = 0;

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
