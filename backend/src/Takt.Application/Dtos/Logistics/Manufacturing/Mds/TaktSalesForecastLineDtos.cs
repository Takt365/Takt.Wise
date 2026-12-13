// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastLineDtos.cs
// 创建时间：2026-12-09
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesForecastLine 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktSalesForecastLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;
using Mapster;
using Takt.Shared.Helpers;
using Takt.Shared.Models;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Mds;

// ========================================
// SalesForecastLine 响应 DTO
// ========================================

/// <summary>
/// 销售预测明细。一行一个物料的预测数量。财年、计划月份与计划版本在主表。
/// 对应前端 TaktSalesForecastLineDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktSalesForecastLineDto : TaktCompanyDtoBase
{
    /// <summary>
    /// SalesForecastLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastLineId { get; set; }

    /// <summary>
    /// 销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastHeaderId { get; set; }

    /// <summary>
    /// 销售预测名称（填充字段）
    /// </summary>
    public string? SalesForecastHeaderName { get; set; }

    /// <summary>
    /// 销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）
    /// </summary>
    public string SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）
    /// </summary>
    public string ProductCategoryCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 预测数量（本主表财年、计划月份下的销售数量）
    /// </summary>
    public decimal PlanQuantity { get; set; }

    /// <summary>
    /// 预测增减（本版本数量减上一版本同物料数量）
    /// </summary>
    public decimal PlanQuantityDelta { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

}

// ========================================
// SalesForecastLine 查询 DTO
// ========================================

/// <summary>
/// SalesForecastLine 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktSalesForecastLineQueryDto : TaktPagedQuery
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
    /// 销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SalesForecastHeaderId { get; set; }

    /// <summary>
    /// 销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）
    /// </summary>
    public string? SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）
    /// </summary>
    public string? ProductCategoryCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 预测数量（本主表财年、计划月份下的销售数量）
    /// </summary>
    public decimal? PlanQuantity { get; set; }

    /// <summary>
    /// 预测增减（本版本数量减上一版本同物料数量）
    /// </summary>
    public decimal? PlanQuantityDelta { get; set; }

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
// 创建SalesForecastLine DTO
// ========================================

/// <summary>
/// 创建SalesForecastLine DTO
/// </summary>
public class TaktSalesForecastLineCreateDto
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
    /// 销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastHeaderId { get; set; }

    /// <summary>
    /// 销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）
    /// </summary>
    [Required(ErrorMessage = "销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）不能为空")]
    public string SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）
    /// </summary>
    [Required(ErrorMessage = "产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）不能为空")]
    public string ProductCategoryCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    [Required(ErrorMessage = "利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）不能为空")]
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    [Required(ErrorMessage = "机种编码不能为空")]
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
    /// </summary>
    [Required(ErrorMessage = "物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）不能为空")]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    [Required(ErrorMessage = "物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）不能为空")]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 预测数量（本主表财年、计划月份下的销售数量）
    /// </summary>
    public decimal PlanQuantity { get; set; }

    /// <summary>
    /// 预测增减（本版本数量减上一版本同物料数量）
    /// </summary>
    public decimal PlanQuantityDelta { get; set; }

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
// 更新SalesForecastLine DTO
// ========================================

/// <summary>
/// 更新SalesForecastLine DTO
/// 继承 TaktSalesForecastLineCreateDto，添加 SalesForecastLineId 字段
/// </summary>
public class TaktSalesForecastLineUpdateDto : TaktSalesForecastLineCreateDto
{
    /// <summary>
    /// SalesForecastLineID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastLineId { get; set; }

}

// ========================================
// SalesForecastLine 作废 DTO
// ========================================

/// <summary>
/// SalesForecastLine 作废/撤销作废 DTO
/// </summary>
public class TaktSalesForecastLineObsoleteDto
{
    /// <summary>
    /// SalesForecastLineID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastLineId { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; }
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// SalesForecastLine 导入模板行 DTO
/// </summary>
public class TaktSalesForecastLineTemplateDto
{
    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SalesForecastHeaderId { get; set; }

    /// <summary>
    /// 销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）
    /// </summary>
    public string? SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）
    /// </summary>
    public string? ProductCategoryCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 预测数量（本主表财年、计划月份下的销售数量）
    /// </summary>
    public decimal? PlanQuantity { get; set; }

    /// <summary>
    /// 预测增减（本版本数量减上一版本同物料数量）
    /// </summary>
    public decimal? PlanQuantityDelta { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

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
/// SalesForecastLine 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktSalesForecastLineImportDto
{
    /// <summary>
    /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
    /// </summary>
    public string? PlantCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SalesForecastHeaderId { get; set; }

    /// <summary>
    /// 销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）
    /// </summary>
    public string? SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）
    /// </summary>
    public string? ProductCategoryCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string? ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 预测数量（本主表财年、计划月份下的销售数量）
    /// </summary>
    public decimal? PlanQuantity { get; set; }

    /// <summary>
    /// 预测增减（本版本数量减上一版本同物料数量）
    /// </summary>
    public decimal? PlanQuantityDelta { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int? IsObsolete { get; set; }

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
/// SalesForecastLine 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktSalesForecastLineExportDto
{
    /// <summary>
    /// SalesForecastLineID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastLineId { get; set; }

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
    /// 销售预测ID（主子表关系，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastHeaderId { get; set; }

    /// <summary>
    /// 销售预测编码（冗余：按 SalesForecastHeaderId 取主表 SalesForecastCode）
    /// </summary>
    public string SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 行号（固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 产品类别（字典 logistics_manufacturing_mds_product_category；DictValue=CAD/ISD/PAD/EMS；ExtLabel=利润中心名称，ExtValue=利润中心编码：CAD=高级音响/2U20，ISD=信息设备/4U30，PAD=专业音响设备/3U10，EMS=EMS）
    /// </summary>
    public string ProductCategoryCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 预测数量（本主表财年、计划月份下的销售数量）
    /// </summary>
    public decimal PlanQuantity { get; set; }

    /// <summary>
    /// 预测增减（本版本数量减上一版本同物料数量）
    /// </summary>
    public decimal PlanQuantityDelta { get; set; }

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
