// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Foundation
// 文件名称：TaktCultureHeaderDtos.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Auto Generated)
// 功能描述：CultureHeader 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktCultureHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Foundation;

// ========================================
// CultureHeader 响应 DTO
// ========================================

/// <summary>
/// 区域文化实体 定义系统支持的多语言区域文化，如：zh-CN（简体中文）、en-US（美式英文）、ja-JP（日文）等 租户级实体：区域文化定义在租户内共享，不需要公司隔离 特例：继承组合 4：无关联工厂、无语言（TaktTenantCoreEntityBase）
/// 对应前端 TaktCultureHeaderDto
/// 继承 TaktTenantCoreDtoBase
/// </summary>
public class TaktCultureHeaderDto : TaktTenantCoreDtoBase
{
    /// <summary>
    /// CultureID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long CultureHeaderId { get; set; }

    /// <summary>
    /// 本地化名称（用该语言显示的自身名称，如：中文、English）
    /// </summary>
    public string NativeName { get; set; } = string.Empty;

    /// <summary>
    /// 语言图标（flag-icons：fi-cn / fi-us / fi-jp，前端解析为 fi fi-xx）
    /// </summary>
    public string? Icon { get; set; } = string.Empty;

    /// <summary>
    /// 默认语言（字典 sys_yes_no；1=是 0=否）
    /// </summary>
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 排序号（回填）
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 翻译列表（一对多关联）
    /// （子表：TaktCultureLine）
    /// </summary>
    public List<TaktCultureLineDto>? Lines { get; set; }

}

// ========================================
// CultureHeader 查询 DTO
// ========================================

/// <summary>
/// CultureHeader 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktCultureHeaderQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 租户编码
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 本地化名称（用该语言显示的自身名称，如：中文、English）
    /// </summary>
    public string? NativeName { get; set; } = string.Empty;

    /// <summary>
    /// 语言图标（flag-icons：fi-cn / fi-us / fi-jp，前端解析为 fi fi-xx）
    /// </summary>
    public string? Icon { get; set; } = string.Empty;

    /// <summary>
    /// 默认语言（字典 sys_yes_no；1=是 0=否）
    /// </summary>
    public int? IsDefault { get; set; }

    /// <summary>
    /// 排序号（回填）
    /// </summary>
    public int? SortOrder { get; set; }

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
// 创建CultureHeader DTO
// ========================================

/// <summary>
/// 创建CultureHeader DTO
/// </summary>
public class TaktCultureHeaderCreateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 本地化名称（用该语言显示的自身名称，如：中文、English）
    /// </summary>
    [Required(ErrorMessage = "本地化名称（用该语言显示的自身名称，如：中文、English）不能为空")]
    public string NativeName { get; set; } = string.Empty;

    /// <summary>
    /// 语言图标（flag-icons：fi-cn / fi-us / fi-jp，前端解析为 fi fi-xx）
    /// </summary>
    public string? Icon { get; set; } = string.Empty;

    /// <summary>
    /// 默认语言（字典 sys_yes_no；1=是 0=否）
    /// </summary>
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 翻译列表（一对多关联）（子表，级联保存）
    /// </summary>
    public List<TaktCultureLineCreateDto>? Lines { get; set; }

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
// 更新CultureHeader DTO
// ========================================

/// <summary>
/// 更新CultureHeader DTO
/// 继承 TaktCultureHeaderCreateDto，添加 CultureHeaderId 字段
/// </summary>
public class TaktCultureHeaderUpdateDto : TaktCultureHeaderCreateDto
{
    /// <summary>
    /// CultureID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long CultureHeaderId { get; set; }

    /// <summary>
    /// 翻译列表（一对多关联）（子表，级联保存）
    /// </summary>
    public new List<TaktCultureLineUpdateDto>? Lines { get; set; }

}

// ========================================
// CultureHeader 排序 DTO
// ========================================

/// <summary>
/// CultureHeader 排序更新 DTO
/// </summary>
public class TaktCultureSortDto
{
    /// <summary>
    /// CultureID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long CultureHeaderId { get; set; }

    /// <summary>
    /// 排序号（回填）
    /// </summary>
    [Required(ErrorMessage = "排序号（回填）不能为空")]
    public int SortOrder { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// CultureHeader 导入模板行 DTO
/// </summary>
public class TaktCultureHeaderTemplateDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 本地化名称（用该语言显示的自身名称，如：中文、English）
    /// </summary>
    public string? NativeName { get; set; } = string.Empty;

    /// <summary>
    /// 语言图标（flag-icons：fi-cn / fi-us / fi-jp，前端解析为 fi fi-xx）
    /// </summary>
    public string? Icon { get; set; } = string.Empty;

    /// <summary>
    /// 默认语言（字典 sys_yes_no；1=是 0=否）
    /// </summary>
    public int? IsDefault { get; set; }

    /// <summary>
    /// 翻译列表（一对多关联）（子表，级联保存）
    /// </summary>
    public List<TaktCultureLineCreateDto>? Lines { get; set; }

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
/// CultureHeader 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktCultureHeaderImportDto
{
    /// <summary>
    /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
    /// </summary>
    public string? TenantCode { get; set; } = string.Empty;

    /// <summary>
    /// 本地化名称（用该语言显示的自身名称，如：中文、English）
    /// </summary>
    public string? NativeName { get; set; } = string.Empty;

    /// <summary>
    /// 语言图标（flag-icons：fi-cn / fi-us / fi-jp，前端解析为 fi fi-xx）
    /// </summary>
    public string? Icon { get; set; } = string.Empty;

    /// <summary>
    /// 默认语言（字典 sys_yes_no；1=是 0=否）
    /// </summary>
    public int? IsDefault { get; set; }

    /// <summary>
    /// 翻译列表（一对多关联）（子表，级联保存）
    /// </summary>
    public List<TaktCultureLineCreateDto>? Lines { get; set; }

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
/// CultureHeader 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktCultureHeaderExportDto
{
    /// <summary>
    /// CultureID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long CultureHeaderId { get; set; }

    /// <summary>
    /// 本地化名称（用该语言显示的自身名称，如：中文、English）
    /// </summary>
    public string NativeName { get; set; } = string.Empty;

    /// <summary>
    /// 语言图标（flag-icons：fi-cn / fi-us / fi-jp，前端解析为 fi fi-xx）
    /// </summary>
    public string? Icon { get; set; } = string.Empty;

    /// <summary>
    /// 默认语言（字典 sys_yes_no；1=是 0=否）
    /// </summary>
    public int IsDefault { get; set; } = 0;

    /// <summary>
    /// 排序号（回填）
    /// </summary>
    public int SortOrder { get; set; } = 0;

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
