// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Accounting.Controlling
// 文件名称：TaktMaterialCostDtos.cs
// 创建时间：2026-12-03
// 创建人：Takt365(Auto Generated)
// 功能描述：MaterialCost 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktMaterialCost 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Accounting.Controlling;

// ========================================
// MaterialCost 响应 DTO
// ========================================

/// <summary>
/// 材料费表 一行对应一个工厂、一个会计期间、一个客户、一个利润中心、一个机种、一个物料。金额由业务计算后写入。 材料费比率 = 总材料费 ÷ 交易金额（交易金额为 0 时取 0）。
/// 对应前端 TaktMaterialCostDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktMaterialCostDto : TaktCompanyDtoBase
{
    /// <summary>
    /// MaterialCostID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MaterialCostId { get; set; }

    /// <summary>
    /// 会计期间（YYYY-MM）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码
    /// </summary>
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心编码
    /// </summary>
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（本厂物料编码）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
    /// </summary>
    public string MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    public string DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 交易数量
    /// </summary>
    public decimal TransactionQuantity { get; set; }

    /// <summary>
    /// 交易金额
    /// </summary>
    public decimal TransactionAmount { get; set; }

    /// <summary>
    /// 单位BOM成本
    /// </summary>
    public decimal UnitBomCost { get; set; }

    /// <summary>
    /// 总材料费
    /// </summary>
    public decimal TotalMaterialCost { get; set; }

    /// <summary>
    /// 材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）
    /// </summary>
    public decimal MaterialCostRate { get; set; }

}

// ========================================
// MaterialCost 查询 DTO
// ========================================

/// <summary>
/// MaterialCost 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktMaterialCostQueryDto : TaktPagedQuery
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
    /// 会计期间（YYYY-MM）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心编码
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（本厂物料编码）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
    /// </summary>
    public string? MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    public string? DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 交易数量
    /// </summary>
    public decimal? TransactionQuantity { get; set; }

    /// <summary>
    /// 交易金额
    /// </summary>
    public decimal? TransactionAmount { get; set; }

    /// <summary>
    /// 单位BOM成本
    /// </summary>
    public decimal? UnitBomCost { get; set; }

    /// <summary>
    /// 总材料费
    /// </summary>
    public decimal? TotalMaterialCost { get; set; }

    /// <summary>
    /// 材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）
    /// </summary>
    public decimal? MaterialCostRate { get; set; }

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
// 创建MaterialCost DTO
// ========================================

/// <summary>
/// 创建MaterialCost DTO
/// </summary>
public class TaktMaterialCostCreateDto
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
    /// 会计期间（YYYY-MM）
    /// </summary>
    [Required(ErrorMessage = "会计期间（YYYY-MM）不能为空")]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码
    /// </summary>
    [Required(ErrorMessage = "客户编码不能为空")]
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心编码
    /// </summary>
    [Required(ErrorMessage = "利润中心编码不能为空")]
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    [Required(ErrorMessage = "机种编码不能为空")]
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（本厂物料编码）
    /// </summary>
    [Required(ErrorMessage = "物料编码（本厂物料编码）不能为空")]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
    /// </summary>
    [Required(ErrorMessage = "物料类型不能为空")]
    public string MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    [Required(ErrorMessage = "停产状态不能为空")]
    public string DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 交易数量
    /// </summary>
    public decimal TransactionQuantity { get; set; }

    /// <summary>
    /// 交易金额
    /// </summary>
    public decimal TransactionAmount { get; set; }

    /// <summary>
    /// 单位BOM成本
    /// </summary>
    public decimal UnitBomCost { get; set; }

    /// <summary>
    /// 总材料费
    /// </summary>
    public decimal TotalMaterialCost { get; set; }

    /// <summary>
    /// 材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）
    /// </summary>
    public decimal MaterialCostRate { get; set; }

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
// 更新MaterialCost DTO
// ========================================

/// <summary>
/// 更新MaterialCost DTO
/// 继承 TaktMaterialCostCreateDto，添加 MaterialCostId 字段
/// </summary>
public class TaktMaterialCostUpdateDto : TaktMaterialCostCreateDto
{
    /// <summary>
    /// MaterialCostID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MaterialCostId { get; set; }

}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// MaterialCost 导入模板行 DTO
/// </summary>
public class TaktMaterialCostTemplateDto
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
    /// 会计期间（YYYY-MM）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心编码
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（本厂物料编码）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
    /// </summary>
    public string? MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    public string? DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 交易数量
    /// </summary>
    public decimal? TransactionQuantity { get; set; }

    /// <summary>
    /// 交易金额
    /// </summary>
    public decimal? TransactionAmount { get; set; }

    /// <summary>
    /// 单位BOM成本
    /// </summary>
    public decimal? UnitBomCost { get; set; }

    /// <summary>
    /// 总材料费
    /// </summary>
    public decimal? TotalMaterialCost { get; set; }

    /// <summary>
    /// 材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）
    /// </summary>
    public decimal? MaterialCostRate { get; set; }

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
/// MaterialCost 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktMaterialCostImportDto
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
    /// 会计期间（YYYY-MM）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码
    /// </summary>
    public string? CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心编码
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（本厂物料编码）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
    /// </summary>
    public string? MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    public string? DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 交易数量
    /// </summary>
    public decimal? TransactionQuantity { get; set; }

    /// <summary>
    /// 交易金额
    /// </summary>
    public decimal? TransactionAmount { get; set; }

    /// <summary>
    /// 单位BOM成本
    /// </summary>
    public decimal? UnitBomCost { get; set; }

    /// <summary>
    /// 总材料费
    /// </summary>
    public decimal? TotalMaterialCost { get; set; }

    /// <summary>
    /// 材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）
    /// </summary>
    public decimal? MaterialCostRate { get; set; }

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
/// MaterialCost 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktMaterialCostExportDto
{
    /// <summary>
    /// MaterialCostID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MaterialCostId { get; set; }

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
    /// 会计期间（YYYY-MM）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码
    /// </summary>
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心编码
    /// </summary>
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（本厂物料编码）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
    /// </summary>
    public string MaterialType { get; set; } = string.Empty;

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    public string DiscontinuedStatus { get; set; } = string.Empty;

    /// <summary>
    /// 交易数量
    /// </summary>
    public decimal TransactionQuantity { get; set; }

    /// <summary>
    /// 交易金额
    /// </summary>
    public decimal TransactionAmount { get; set; }

    /// <summary>
    /// 单位BOM成本
    /// </summary>
    public decimal UnitBomCost { get; set; }

    /// <summary>
    /// 总材料费
    /// </summary>
    public decimal TotalMaterialCost { get; set; }

    /// <summary>
    /// 材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）
    /// </summary>
    public decimal MaterialCostRate { get; set; }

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
