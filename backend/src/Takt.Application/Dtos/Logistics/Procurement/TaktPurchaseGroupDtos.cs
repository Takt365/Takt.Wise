// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Procurement
// 文件名称：TaktPurchaseGroupDtos.cs
// 创建时间：2026-12-09
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseGroup 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktPurchaseGroup 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Procurement;

// ========================================
// PurchaseGroup 响应 DTO
// ========================================

/// <summary>
/// Takt采购组主数据实体（公司级；采购业务组织分组）
/// 对应前端 TaktPurchaseGroupDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktPurchaseGroupDto : TaktCompanyDtoBase
{
    /// <summary>
    /// PurchaseGroupID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseGroupId { get; set; }

    /// <summary>
    /// 采购组编码（与员工编码同长 6；前端表单选择编码规则后自动通过 TaktNumbering 采购组编码规则生成并展示，非手输；单据类型菜单：采购组）
    /// </summary>
    public string PurchaseGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购组名称
    /// </summary>
    public string PurchaseGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 采购组描述
    /// </summary>
    public string? PurchaseGroupDescription { get; set; } = string.Empty;

    /// <summary>
    /// 采购组类别（字典 logistics_procurement_purchase_group_category；1=通用）
    /// </summary>
    public int PurchaseGroupCategory { get; set; } = 0;

    /// <summary>
    /// 联系电话
    /// </summary>
    public string? ContactPhone { get; set; } = string.Empty;

    /// <summary>
    /// 联系邮箱
    /// </summary>
    public string? ContactEmail { get; set; } = string.Empty;

    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
    /// </summary>
    public int IsBuiltIn { get; set; } = 0;

    /// <summary>
    /// 排序号（回填）（越小越靠前）
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 采购组状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int GroupStatus { get; set; } = 0;

}

// ========================================
// PurchaseGroup 查询 DTO
// ========================================

/// <summary>
/// PurchaseGroup 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktPurchaseGroupQueryDto : TaktPagedQuery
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
    /// 采购组编码（与员工编码同长 6；前端表单选择编码规则后自动通过 TaktNumbering 采购组编码规则生成并展示，非手输；单据类型菜单：采购组）
    /// </summary>
    public string? PurchaseGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购组名称
    /// </summary>
    public string? PurchaseGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 采购组描述
    /// </summary>
    public string? PurchaseGroupDescription { get; set; } = string.Empty;

    /// <summary>
    /// 采购组类别（字典 logistics_procurement_purchase_group_category；1=通用）
    /// </summary>
    public int? PurchaseGroupCategory { get; set; }

    /// <summary>
    /// 联系电话
    /// </summary>
    public string? ContactPhone { get; set; } = string.Empty;

    /// <summary>
    /// 联系邮箱
    /// </summary>
    public string? ContactEmail { get; set; } = string.Empty;

    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
    /// </summary>
    public int? IsBuiltIn { get; set; }

    /// <summary>
    /// 排序号（回填）（越小越靠前）
    /// </summary>
    public int? SortOrder { get; set; }

    /// <summary>
    /// 采购组状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int? GroupStatus { get; set; }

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
// 创建PurchaseGroup DTO
// ========================================

/// <summary>
/// 创建PurchaseGroup DTO
/// </summary>
public class TaktPurchaseGroupCreateDto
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
    /// 采购组编码（与员工编码同长 6；前端表单选择编码规则后自动通过 TaktNumbering 采购组编码规则生成并展示，非手输；单据类型菜单：采购组）
    /// </summary>
    [Required(ErrorMessage = "采购组编码（与员工编码同长 6；前端表单选择编码规则后自动通过 TaktNumbering 采购组编码规则生成并展示，非手输；单据类型菜单：采购组）不能为空")]
    public string PurchaseGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
    /// </summary>
    public string? NumberingRuleCode { get; set; }

    /// <summary>
    /// 采购组名称
    /// </summary>
    [Required(ErrorMessage = "采购组名称不能为空")]
    public string PurchaseGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 采购组描述
    /// </summary>
    public string? PurchaseGroupDescription { get; set; } = string.Empty;

    /// <summary>
    /// 采购组类别（字典 logistics_procurement_purchase_group_category；1=通用）
    /// </summary>
    public int PurchaseGroupCategory { get; set; } = 0;

    /// <summary>
    /// 联系电话
    /// </summary>
    public string? ContactPhone { get; set; } = string.Empty;

    /// <summary>
    /// 联系邮箱
    /// </summary>
    public string? ContactEmail { get; set; } = string.Empty;

    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
    /// </summary>
    public int IsBuiltIn { get; set; } = 0;

    /// <summary>
    /// 采购组状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int GroupStatus { get; set; } = 0;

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
// 更新PurchaseGroup DTO
// ========================================

/// <summary>
/// 更新PurchaseGroup DTO
/// 继承 TaktPurchaseGroupCreateDto，添加 PurchaseGroupId 字段
/// </summary>
public class TaktPurchaseGroupUpdateDto : TaktPurchaseGroupCreateDto
{
    /// <summary>
    /// PurchaseGroupID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseGroupId { get; set; }

}

// ========================================
// PurchaseGroup 状态 DTO
// ========================================

/// <summary>
/// PurchaseGroup 状态更新 DTO
/// </summary>
public class TaktPurchaseGroupStatusDto
{
    /// <summary>
    /// PurchaseGroupID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseGroupId { get; set; }

    /// <summary>
    /// 采购组状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    [Required(ErrorMessage = "采购组状态（字典 sys_normal_disable；1=启用，0=禁用）不能为空")]
    public int GroupStatus { get; set; } = 0;
}

// ========================================
// PurchaseGroup 排序 DTO
// ========================================

/// <summary>
/// PurchaseGroup 排序更新 DTO
/// </summary>
public class TaktPurchaseGroupSortDto
{
    /// <summary>
    /// PurchaseGroupID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseGroupId { get; set; }

    /// <summary>
    /// 排序号（回填）（越小越靠前）
    /// </summary>
    [Required(ErrorMessage = "排序号（回填）（越小越靠前）不能为空")]
    public int SortOrder { get; set; } = 0;
}

// ========================================
// PurchaseGroup 内置 DTO
// ========================================

/// <summary>
/// PurchaseGroup 内置更新 DTO
/// </summary>
public class TaktPurchaseGroupBuiltInDto
{
    /// <summary>
    /// PurchaseGroupID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseGroupId { get; set; }

    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否）
    /// </summary>
    [Required(ErrorMessage = "内置不能为空")]
    public int IsBuiltIn { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// PurchaseGroup 导入模板行 DTO
/// </summary>
public class TaktPurchaseGroupTemplateDto
{
    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购组编码（与员工编码同长 6；前端表单选择编码规则后自动通过 TaktNumbering 采购组编码规则生成并展示，非手输；单据类型菜单：采购组）
    /// </summary>
    public string? PurchaseGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购组名称
    /// </summary>
    public string? PurchaseGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 采购组描述
    /// </summary>
    public string? PurchaseGroupDescription { get; set; } = string.Empty;

    /// <summary>
    /// 采购组类别（字典 logistics_procurement_purchase_group_category；1=通用）
    /// </summary>
    public int? PurchaseGroupCategory { get; set; }

    /// <summary>
    /// 联系电话
    /// </summary>
    public string? ContactPhone { get; set; } = string.Empty;

    /// <summary>
    /// 联系邮箱
    /// </summary>
    public string? ContactEmail { get; set; } = string.Empty;

    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
    /// </summary>
    public int? IsBuiltIn { get; set; }

    /// <summary>
    /// 采购组状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int? GroupStatus { get; set; }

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
/// PurchaseGroup 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktPurchaseGroupImportDto
{
    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购组编码（与员工编码同长 6；前端表单选择编码规则后自动通过 TaktNumbering 采购组编码规则生成并展示，非手输；单据类型菜单：采购组）
    /// </summary>
    public string? PurchaseGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购组名称
    /// </summary>
    public string? PurchaseGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 采购组描述
    /// </summary>
    public string? PurchaseGroupDescription { get; set; } = string.Empty;

    /// <summary>
    /// 采购组类别（字典 logistics_procurement_purchase_group_category；1=通用）
    /// </summary>
    public int? PurchaseGroupCategory { get; set; }

    /// <summary>
    /// 联系电话
    /// </summary>
    public string? ContactPhone { get; set; } = string.Empty;

    /// <summary>
    /// 联系邮箱
    /// </summary>
    public string? ContactEmail { get; set; } = string.Empty;

    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
    /// </summary>
    public int? IsBuiltIn { get; set; }

    /// <summary>
    /// 采购组状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int? GroupStatus { get; set; }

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
/// PurchaseGroup 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktPurchaseGroupExportDto
{
    /// <summary>
    /// PurchaseGroupID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseGroupId { get; set; }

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
    /// 采购组编码（与员工编码同长 6；前端表单选择编码规则后自动通过 TaktNumbering 采购组编码规则生成并展示，非手输；单据类型菜单：采购组）
    /// </summary>
    public string PurchaseGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 采购组名称
    /// </summary>
    public string PurchaseGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 采购组描述
    /// </summary>
    public string? PurchaseGroupDescription { get; set; } = string.Empty;

    /// <summary>
    /// 采购组类别（字典 logistics_procurement_purchase_group_category；1=通用）
    /// </summary>
    public int PurchaseGroupCategory { get; set; } = 0;

    /// <summary>
    /// 联系电话
    /// </summary>
    public string? ContactPhone { get; set; } = string.Empty;

    /// <summary>
    /// 联系邮箱
    /// </summary>
    public string? ContactEmail { get; set; } = string.Empty;

    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
    /// </summary>
    public int IsBuiltIn { get; set; } = 0;

    /// <summary>
    /// 排序号（回填）（越小越靠前）
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 采购组状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    public int GroupStatus { get; set; } = 0;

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
