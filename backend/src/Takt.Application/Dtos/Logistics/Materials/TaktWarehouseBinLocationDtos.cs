// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Materials
// 文件名称：TaktWarehouseBinLocationDtos.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Auto Generated)
// 功能描述：WarehouseBinLocation 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktWarehouseBinLocation 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Materials;

// ========================================
// WarehouseBinLocation 响应 DTO
// ========================================

/// <summary>
/// Takt仓库库位子表实体（公司级；从属于 TaktWarehouseHeader）
/// 对应前端 TaktWarehouseBinLocationDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktWarehouseBinLocationDto : TaktCompanyDtoBase
{
    /// <summary>
    /// WarehouseBinLocationID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WarehouseBinLocationId { get; set; }

    /// <summary>
    /// 仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WarehouseHeaderId { get; set; }

    /// <summary>
    /// 仓库主表 名称（填充字段）
    /// </summary>
    public string? WarehouseHeaderName { get; set; }

    /// <summary>
    /// 仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）
    /// </summary>
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）
    /// </summary>
    public string LocationCode { get; set; } = string.Empty;

    /// <summary>
    /// 库位名称
    /// </summary>
    public string LocationName { get; set; } = string.Empty;

    /// <summary>
    /// 库位类型（字典 logistics_materials_bin_location_type）
    /// </summary>
    public int LocationType { get; set; } = 0;

    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
    /// </summary>
    public int IsBuiltIn { get; set; } = 0;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

    /// <summary>
    /// 所属仓库主表（主子表关系）
    /// （主表：TaktWarehouseHeader）
    /// </summary>
    public TaktWarehouseHeaderDto? WarehouseHeader { get; set; }

}

// ========================================
// WarehouseBinLocation 查询 DTO
// ========================================

/// <summary>
/// WarehouseBinLocation 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktWarehouseBinLocationQueryDto : TaktPagedQuery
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
    /// 仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? WarehouseHeaderId { get; set; }

    /// <summary>
    /// 仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）
    /// </summary>
    public string? WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）
    /// </summary>
    public string? LocationCode { get; set; } = string.Empty;

    /// <summary>
    /// 库位名称
    /// </summary>
    public string? LocationName { get; set; } = string.Empty;

    /// <summary>
    /// 库位类型（字典 logistics_materials_bin_location_type）
    /// </summary>
    public int? LocationType { get; set; }

    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
    /// </summary>
    public int? IsBuiltIn { get; set; }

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
// 创建WarehouseBinLocation DTO
// ========================================

/// <summary>
/// 创建WarehouseBinLocation DTO
/// </summary>
public class TaktWarehouseBinLocationCreateDto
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
    /// 仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WarehouseHeaderId { get; set; }

    /// <summary>
    /// 仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）
    /// </summary>
    [Required(ErrorMessage = "仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）不能为空")]
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）
    /// </summary>
    [Required(ErrorMessage = "库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）不能为空")]
    public string LocationCode { get; set; } = string.Empty;

    /// <summary>
    /// 编码规则编码（前端表单从 TaktNumberings/options 选择；对应 TaktNumbering.RuleCode；不落库）
    /// </summary>
    public string? NumberingRuleCode { get; set; }

    /// <summary>
    /// 库位名称
    /// </summary>
    [Required(ErrorMessage = "库位名称不能为空")]
    public string LocationName { get; set; } = string.Empty;

    /// <summary>
    /// 库位类型（字典 logistics_materials_bin_location_type）
    /// </summary>
    public int LocationType { get; set; } = 0;

    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
    /// </summary>
    public int IsBuiltIn { get; set; } = 0;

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
// 更新WarehouseBinLocation DTO
// ========================================

/// <summary>
/// 更新WarehouseBinLocation DTO
/// 继承 TaktWarehouseBinLocationCreateDto，添加 WarehouseBinLocationId 字段
/// </summary>
public class TaktWarehouseBinLocationUpdateDto : TaktWarehouseBinLocationCreateDto
{
    /// <summary>
    /// WarehouseBinLocationID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WarehouseBinLocationId { get; set; }

}

// ========================================
// WarehouseBinLocation 内置 DTO
// ========================================

/// <summary>
/// WarehouseBinLocation 内置更新 DTO
/// </summary>
public class TaktWarehouseBinLocationBuiltInDto
{
    /// <summary>
    /// WarehouseBinLocationID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WarehouseBinLocationId { get; set; }

    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否）
    /// </summary>
    [Required(ErrorMessage = "内置不能为空")]
    public int IsBuiltIn { get; set; } = 0;
}

// ========================================
// WarehouseBinLocation 作废 DTO
// ========================================

/// <summary>
/// WarehouseBinLocation 作废/撤销作废 DTO
/// </summary>
public class TaktWarehouseBinLocationObsoleteDto
{
    /// <summary>
    /// WarehouseBinLocationID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WarehouseBinLocationId { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; }
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// WarehouseBinLocation 导入模板行 DTO
/// </summary>
public class TaktWarehouseBinLocationTemplateDto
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
    /// 仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? WarehouseHeaderId { get; set; }

    /// <summary>
    /// 仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）
    /// </summary>
    public string? WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）
    /// </summary>
    public string? LocationCode { get; set; } = string.Empty;

    /// <summary>
    /// 库位名称
    /// </summary>
    public string? LocationName { get; set; } = string.Empty;

    /// <summary>
    /// 库位类型（字典 logistics_materials_bin_location_type）
    /// </summary>
    public int? LocationType { get; set; }

    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
    /// </summary>
    public int? IsBuiltIn { get; set; }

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
/// WarehouseBinLocation 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktWarehouseBinLocationImportDto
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
    /// 仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? WarehouseHeaderId { get; set; }

    /// <summary>
    /// 仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）
    /// </summary>
    public string? WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）
    /// </summary>
    public string? LocationCode { get; set; } = string.Empty;

    /// <summary>
    /// 库位名称
    /// </summary>
    public string? LocationName { get; set; } = string.Empty;

    /// <summary>
    /// 库位类型（字典 logistics_materials_bin_location_type）
    /// </summary>
    public int? LocationType { get; set; }

    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
    /// </summary>
    public int? IsBuiltIn { get; set; }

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
/// WarehouseBinLocation 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktWarehouseBinLocationExportDto
{
    /// <summary>
    /// WarehouseBinLocationID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WarehouseBinLocationId { get; set; }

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
    /// 仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long WarehouseHeaderId { get; set; }

    /// <summary>
    /// 仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）
    /// </summary>
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）
    /// </summary>
    public string LocationCode { get; set; } = string.Empty;

    /// <summary>
    /// 库位名称
    /// </summary>
    public string LocationName { get; set; } = string.Empty;

    /// <summary>
    /// 库位类型（字典 logistics_materials_bin_location_type）
    /// </summary>
    public int LocationType { get; set; } = 0;

    /// <summary>
    /// 内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）
    /// </summary>
    public int IsBuiltIn { get; set; } = 0;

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
