// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsDetailDtos.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Auto Generated)
// 功能描述：MpsDetail 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktMpsDetail 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Mps;

// ========================================
// MpsDetail 响应 DTO
// ========================================

/// <summary>
/// MPS 明细（公司+工厂级；计划维护行的查询/导出平铺视图数据）
/// 对应前端 TaktMpsDetailDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktMpsDetailDto : TaktCompanyDtoBase
{
    /// <summary>
    /// MpsDetailID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsDetailId { get; set; }

    /// <summary>
    /// 明细编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string DetailCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码
    /// </summary>
    public string MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划批次
    /// </summary>
    public string? PlannedBatch { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶开始
    /// </summary>
    public DateTime BucketStart { get; set; }

    /// <summary>
    /// 时间桶结束
    /// </summary>
    public DateTime BucketEnd { get; set; }

    /// <summary>
    /// 毛需求数量
    /// </summary>
    public decimal GrossRequirement { get; set; }

    /// <summary>
    /// 净需求数量
    /// </summary>
    public decimal NetRequirement { get; set; }

    /// <summary>
    /// 计划订单数量
    /// </summary>
    public decimal PlannedOrderQuantity { get; set; }

    /// <summary>
    /// 可承诺量 ATP
    /// </summary>
    public decimal AtpQuantity { get; set; }

    /// <summary>
    /// 计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）
    /// </summary>
    public string UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int DetailStatus { get; set; } = 0;

}

// ========================================
// MpsDetail 查询 DTO
// ========================================

/// <summary>
/// MpsDetail 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktMpsDetailQueryDto : TaktPagedQuery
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
    /// 明细编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? DetailCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划批次
    /// </summary>
    public string? PlannedBatch { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶开始（范围查询-开始）
    /// </summary>
    public DateTime? BucketStartStart { get; set; }

    /// <summary>
    /// 时间桶开始（范围查询-结束）
    /// </summary>
    public DateTime? BucketStartEnd { get; set; }

    /// <summary>
    /// 时间桶结束（范围查询-开始）
    /// </summary>
    public DateTime? BucketEndStart { get; set; }

    /// <summary>
    /// 时间桶结束（范围查询-结束）
    /// </summary>
    public DateTime? BucketEndEnd { get; set; }

    /// <summary>
    /// 毛需求数量
    /// </summary>
    public decimal? GrossRequirement { get; set; }

    /// <summary>
    /// 净需求数量
    /// </summary>
    public decimal? NetRequirement { get; set; }

    /// <summary>
    /// 计划订单数量
    /// </summary>
    public decimal? PlannedOrderQuantity { get; set; }

    /// <summary>
    /// 可承诺量 ATP
    /// </summary>
    public decimal? AtpQuantity { get; set; }

    /// <summary>
    /// 计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）
    /// </summary>
    public string? UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? DetailStatus { get; set; }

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
// 创建MpsDetail DTO
// ========================================

/// <summary>
/// 创建MpsDetail DTO
/// </summary>
public class TaktMpsDetailCreateDto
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
    /// 明细编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [Required(ErrorMessage = "明细编码（租户+公司+工厂内业务唯一）不能为空")]
    public string DetailCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码
    /// </summary>
    [Required(ErrorMessage = "MPS 编码不能为空")]
    public string MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    [Required(ErrorMessage = "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）不能为空")]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划批次
    /// </summary>
    public string? PlannedBatch { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶开始
    /// </summary>
    public DateTime BucketStart { get; set; }

    /// <summary>
    /// 时间桶结束
    /// </summary>
    public DateTime BucketEnd { get; set; }

    /// <summary>
    /// 毛需求数量
    /// </summary>
    public decimal GrossRequirement { get; set; }

    /// <summary>
    /// 净需求数量
    /// </summary>
    public decimal NetRequirement { get; set; }

    /// <summary>
    /// 计划订单数量
    /// </summary>
    public decimal PlannedOrderQuantity { get; set; }

    /// <summary>
    /// 可承诺量 ATP
    /// </summary>
    public decimal AtpQuantity { get; set; }

    /// <summary>
    /// 计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）
    /// </summary>
    [Required(ErrorMessage = "计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）不能为空")]
    public string UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int DetailStatus { get; set; } = 0;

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
// 更新MpsDetail DTO
// ========================================

/// <summary>
/// 更新MpsDetail DTO
/// 继承 TaktMpsDetailCreateDto，添加 MpsDetailId 字段
/// </summary>
public class TaktMpsDetailUpdateDto : TaktMpsDetailCreateDto
{
    /// <summary>
    /// MpsDetailID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsDetailId { get; set; }

}

// ========================================
// MpsDetail 状态 DTO
// ========================================

/// <summary>
/// MpsDetail 状态更新 DTO
/// </summary>
public class TaktMpsDetailStatusDto
{
    /// <summary>
    /// MpsDetailID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsDetailId { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    [Required(ErrorMessage = "状态（字典 sys_normal_disable；0=禁用 1=启用）不能为空")]
    public int DetailStatus { get; set; } = 0;
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// MpsDetail 导入模板行 DTO
/// </summary>
public class TaktMpsDetailTemplateDto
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
    /// 明细编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? DetailCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划批次
    /// </summary>
    public string? PlannedBatch { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶开始
    /// </summary>
    public DateTime? BucketStart { get; set; }

    /// <summary>
    /// 时间桶结束
    /// </summary>
    public DateTime? BucketEnd { get; set; }

    /// <summary>
    /// 毛需求数量
    /// </summary>
    public decimal? GrossRequirement { get; set; }

    /// <summary>
    /// 净需求数量
    /// </summary>
    public decimal? NetRequirement { get; set; }

    /// <summary>
    /// 计划订单数量
    /// </summary>
    public decimal? PlannedOrderQuantity { get; set; }

    /// <summary>
    /// 可承诺量 ATP
    /// </summary>
    public decimal? AtpQuantity { get; set; }

    /// <summary>
    /// 计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）
    /// </summary>
    public string? UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? DetailStatus { get; set; }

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
/// MpsDetail 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktMpsDetailImportDto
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
    /// 明细编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string? DetailCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码
    /// </summary>
    public string? MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划批次
    /// </summary>
    public string? PlannedBatch { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶开始
    /// </summary>
    public DateTime? BucketStart { get; set; }

    /// <summary>
    /// 时间桶结束
    /// </summary>
    public DateTime? BucketEnd { get; set; }

    /// <summary>
    /// 毛需求数量
    /// </summary>
    public decimal? GrossRequirement { get; set; }

    /// <summary>
    /// 净需求数量
    /// </summary>
    public decimal? NetRequirement { get; set; }

    /// <summary>
    /// 计划订单数量
    /// </summary>
    public decimal? PlannedOrderQuantity { get; set; }

    /// <summary>
    /// 可承诺量 ATP
    /// </summary>
    public decimal? AtpQuantity { get; set; }

    /// <summary>
    /// 计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）
    /// </summary>
    public string? UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int? DetailStatus { get; set; }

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
/// MpsDetail 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktMpsDetailExportDto
{
    /// <summary>
    /// MpsDetailID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MpsDetailId { get; set; }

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
    /// 明细编码（租户+公司+工厂内业务唯一）
    /// </summary>
    public string DetailCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码
    /// </summary>
    public string MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 计划批次
    /// </summary>
    public string? PlannedBatch { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶开始
    /// </summary>
    public DateTime BucketStart { get; set; }

    /// <summary>
    /// 时间桶结束
    /// </summary>
    public DateTime BucketEnd { get; set; }

    /// <summary>
    /// 毛需求数量
    /// </summary>
    public decimal GrossRequirement { get; set; }

    /// <summary>
    /// 净需求数量
    /// </summary>
    public decimal NetRequirement { get; set; }

    /// <summary>
    /// 计划订单数量
    /// </summary>
    public decimal PlannedOrderQuantity { get; set; }

    /// <summary>
    /// 可承诺量 ATP
    /// </summary>
    public decimal AtpQuantity { get; set; }

    /// <summary>
    /// 计量单位（字典 logistics_materials_unit_of_measure_code；默认 PC）
    /// </summary>
    public string UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    public int DetailStatus { get; set; } = 0;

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
