// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Procurement
// 文件名称：TaktPurchaseRequestLineDtos.cs
// 创建时间：2026-09-04
// 创建人：Takt365(Auto Generated)
// 功能描述：PurchaseRequestLine 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktPurchaseRequestLine 生成，请按需审阅）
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
// PurchaseRequestLine 响应 DTO
// ========================================

/// <summary>
/// Takt采购申请明细实体
/// 对应前端 TaktPurchaseRequestLineDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktPurchaseRequestLineDto : TaktCompanyDtoBase
{
    /// <summary>
    /// PurchaseRequestLineID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseRequestLineId { get; set; }

    /// <summary>
    /// 采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseRequestHeaderId { get; set; }

    /// <summary>
    /// 采购申请 名称（填充字段）
    /// </summary>
    public string? PurchaseRequestHeaderName { get; set; }

    /// <summary>
    /// 采购申请编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string PurchaseRequestCode { get; set; } = string.Empty;



    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）
    /// </summary>
    public string AllocationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料规格（回填：随物料）
    /// </summary>
    public string? MaterialSpecification { get; set; } = string.Empty;

    /// <summary>
    /// 申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string RequestUnit { get; set; } = string.Empty;

    /// <summary>
    /// 申请数量（基本单位数量）
    /// </summary>
    public decimal RequestQuantity { get; set; }

    /// <summary>
    /// 来源采购询价编码（选项 TaktPurchaseInquiryHeaders/options；DictValue=PurchaseInquiryCode）
    /// </summary>
    public string? PurchaseInquiryCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购询价行号（对应 TaktPurchaseInquiryLine.LineNumber）
    /// </summary>
    public int? PurchaseInquiryLineNumber { get; set; }

    /// <summary>
    /// 来源采购条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）
    /// </summary>
    public string? PurchaseConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）
    /// </summary>
    public int? PurchaseConditionLineNumber { get; set; }

    /// <summary>
    /// 来源采购计划编码（选项 TaktPurchasePlanHeaders/options；DictValue=PurchasePlanCode）
    /// </summary>
    public string? PurchasePlanCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购计划行号（对应 TaktPurchasePlanLine.LineNumber）
    /// </summary>
    public int? PurchasePlanLineNumber { get; set; }

    /// <summary>
    /// 已转订单数量（基本单位数量）
    /// </summary>
    public decimal ConvertedQuantity { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
    /// </summary>
    public int PurchasePerUnit { get; set; } = 0;

    /// <summary>
    /// 请购单价
    /// </summary>
    public decimal PurchaseRequestUnitPrice { get; set; }

    /// <summary>
    /// 税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 含税金额
    /// </summary>
    public decimal TaxIncludedAmount { get; set; }

    /// <summary>
    /// 未税金额
    /// </summary>
    public decimal UntaxedAmount { get; set; }

    /// <summary>
    /// 税费
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 请购金额
    /// </summary>
    public decimal RequestAmount { get; set; }

    /// <summary>
    /// 价格日期
    /// </summary>
    public DateTime? PricingDate { get; set; }

    /// <summary>
    /// 毛重
    /// </summary>
    public decimal? GrossWeight { get; set; }

    /// <summary>
    /// 净重
    /// </summary>
    public decimal? NetWeight { get; set; }

    /// <summary>
    /// 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
    /// </summary>
    public string? WeightUnit { get; set; } = string.Empty;

    /// <summary>
    /// 体积
    /// </summary>
    public decimal? Volume { get; set; }

    /// <summary>
    /// 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
    /// </summary>
    public string? VolumeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; } = 0;

}

// ========================================
// PurchaseRequestLine 查询 DTO
// ========================================

/// <summary>
/// PurchaseRequestLine 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktPurchaseRequestLineQueryDto : TaktPagedQuery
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
    /// 采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? PurchaseRequestHeaderId { get; set; }

    /// <summary>
    /// 采购申请编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string? PurchaseRequestCode { get; set; } = string.Empty;


    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）
    /// </summary>
    public string? AllocationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料规格（回填：随物料）
    /// </summary>
    public string? MaterialSpecification { get; set; } = string.Empty;

    /// <summary>
    /// 申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? RequestUnit { get; set; } = string.Empty;

    /// <summary>
    /// 申请数量（基本单位数量）
    /// </summary>
    public decimal? RequestQuantity { get; set; }

    /// <summary>
    /// 来源采购询价编码（选项 TaktPurchaseInquiryHeaders/options；DictValue=PurchaseInquiryCode）
    /// </summary>
    public string? PurchaseInquiryCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购询价行号（对应 TaktPurchaseInquiryLine.LineNumber）
    /// </summary>
    public int? PurchaseInquiryLineNumber { get; set; }

    /// <summary>
    /// 来源采购条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）
    /// </summary>
    public string? PurchaseConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）
    /// </summary>
    public int? PurchaseConditionLineNumber { get; set; }

    /// <summary>
    /// 来源采购计划编码（选项 TaktPurchasePlanHeaders/options；DictValue=PurchasePlanCode）
    /// </summary>
    public string? PurchasePlanCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购计划行号（对应 TaktPurchasePlanLine.LineNumber）
    /// </summary>
    public int? PurchasePlanLineNumber { get; set; }

    /// <summary>
    /// 已转订单数量（基本单位数量）
    /// </summary>
    public decimal? ConvertedQuantity { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
    /// </summary>
    public int? PurchasePerUnit { get; set; }

    /// <summary>
    /// 请购单价
    /// </summary>
    public decimal? PurchaseRequestUnitPrice { get; set; }

    /// <summary>
    /// 税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 含税金额
    /// </summary>
    public decimal? TaxIncludedAmount { get; set; }

    /// <summary>
    /// 未税金额
    /// </summary>
    public decimal? UntaxedAmount { get; set; }

    /// <summary>
    /// 税费
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 请购金额
    /// </summary>
    public decimal? RequestAmount { get; set; }

    /// <summary>
    /// 价格日期（范围查询-开始）
    /// </summary>
    public DateTime? PricingDateStart { get; set; }

    /// <summary>
    /// 价格日期（范围查询-结束）
    /// </summary>
    public DateTime? PricingDateEnd { get; set; }

    /// <summary>
    /// 毛重
    /// </summary>
    public decimal? GrossWeight { get; set; }

    /// <summary>
    /// 净重
    /// </summary>
    public decimal? NetWeight { get; set; }

    /// <summary>
    /// 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
    /// </summary>
    public string? WeightUnit { get; set; } = string.Empty;

    /// <summary>
    /// 体积
    /// </summary>
    public decimal? Volume { get; set; }

    /// <summary>
    /// 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
    /// </summary>
    public string? VolumeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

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
// 创建PurchaseRequestLine DTO
// ========================================

/// <summary>
/// 创建PurchaseRequestLine DTO
/// </summary>
public class TaktPurchaseRequestLineCreateDto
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
    /// 采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseRequestHeaderId { get; set; }

    /// <summary>
    /// 采购申请编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string PurchaseRequestCode { get; set; } = string.Empty;


    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）
    /// </summary>
    [Required(ErrorMessage = "分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）不能为空")]
    public string AllocationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
    /// </summary>
    [Required(ErrorMessage = "物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）不能为空")]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料规格（回填：随物料）
    /// </summary>
    public string? MaterialSpecification { get; set; } = string.Empty;

    /// <summary>
    /// 申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    [Required(ErrorMessage = "申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）不能为空")]
    public string RequestUnit { get; set; } = string.Empty;

    /// <summary>
    /// 申请数量（基本单位数量）
    /// </summary>
    public decimal RequestQuantity { get; set; }

    /// <summary>
    /// 来源采购询价编码（选项 TaktPurchaseInquiryHeaders/options；DictValue=PurchaseInquiryCode）
    /// </summary>
    public string? PurchaseInquiryCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购询价行号（对应 TaktPurchaseInquiryLine.LineNumber）
    /// </summary>
    public int? PurchaseInquiryLineNumber { get; set; }

    /// <summary>
    /// 来源采购条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）
    /// </summary>
    public string? PurchaseConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）
    /// </summary>
    public int? PurchaseConditionLineNumber { get; set; }

    /// <summary>
    /// 来源采购计划编码（选项 TaktPurchasePlanHeaders/options；DictValue=PurchasePlanCode）
    /// </summary>
    public string? PurchasePlanCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购计划行号（对应 TaktPurchasePlanLine.LineNumber）
    /// </summary>
    public int? PurchasePlanLineNumber { get; set; }

    /// <summary>
    /// 已转订单数量（基本单位数量）
    /// </summary>
    public decimal ConvertedQuantity { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
    /// </summary>
    public int PurchasePerUnit { get; set; } = 0;

    /// <summary>
    /// 请购单价
    /// </summary>
    public decimal PurchaseRequestUnitPrice { get; set; }

    /// <summary>
    /// 税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 含税金额
    /// </summary>
    public decimal TaxIncludedAmount { get; set; }

    /// <summary>
    /// 未税金额
    /// </summary>
    public decimal UntaxedAmount { get; set; }

    /// <summary>
    /// 税费
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 请购金额
    /// </summary>
    public decimal RequestAmount { get; set; }

    /// <summary>
    /// 价格日期
    /// </summary>
    public DateTime? PricingDate { get; set; }

    /// <summary>
    /// 毛重
    /// </summary>
    public decimal? GrossWeight { get; set; }

    /// <summary>
    /// 净重
    /// </summary>
    public decimal? NetWeight { get; set; }

    /// <summary>
    /// 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
    /// </summary>
    public string? WeightUnit { get; set; } = string.Empty;

    /// <summary>
    /// 体积
    /// </summary>
    public decimal? Volume { get; set; }

    /// <summary>
    /// 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
    /// </summary>
    public string? VolumeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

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
// 更新PurchaseRequestLine DTO
// ========================================

/// <summary>
/// 更新PurchaseRequestLine DTO
/// 继承 TaktPurchaseRequestLineCreateDto，添加 PurchaseRequestLineId 字段
/// </summary>
public class TaktPurchaseRequestLineUpdateDto : TaktPurchaseRequestLineCreateDto
{
    /// <summary>
    /// PurchaseRequestLineID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseRequestLineId { get; set; }

}

// ========================================
// PurchaseRequestLine 作废 DTO
// ========================================

/// <summary>
/// PurchaseRequestLine 作废/撤销作废 DTO
/// </summary>
public class TaktPurchaseRequestLineObsoleteDto
{
    /// <summary>
    /// PurchaseRequestLineID
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseRequestLineId { get; set; }

    /// <summary>
    /// 是否作废（字典 sys_yes_no，0=否 1=是；编辑移除子行时标记作废）
    /// </summary>
    public int IsObsolete { get; set; }
}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// PurchaseRequestLine 导入模板行 DTO
/// </summary>
public class TaktPurchaseRequestLineTemplateDto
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
    /// 采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? PurchaseRequestHeaderId { get; set; }

    /// <summary>
    /// 采购申请编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string? PurchaseRequestCode { get; set; } = string.Empty;


    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）
    /// </summary>
    public string? AllocationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料规格（回填：随物料）
    /// </summary>
    public string? MaterialSpecification { get; set; } = string.Empty;

    /// <summary>
    /// 申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? RequestUnit { get; set; } = string.Empty;

    /// <summary>
    /// 申请数量（基本单位数量）
    /// </summary>
    public decimal? RequestQuantity { get; set; }

    /// <summary>
    /// 来源采购询价编码（选项 TaktPurchaseInquiryHeaders/options；DictValue=PurchaseInquiryCode）
    /// </summary>
    public string? PurchaseInquiryCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购询价行号（对应 TaktPurchaseInquiryLine.LineNumber）
    /// </summary>
    public int? PurchaseInquiryLineNumber { get; set; }

    /// <summary>
    /// 来源采购条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）
    /// </summary>
    public string? PurchaseConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）
    /// </summary>
    public int? PurchaseConditionLineNumber { get; set; }

    /// <summary>
    /// 来源采购计划编码（选项 TaktPurchasePlanHeaders/options；DictValue=PurchasePlanCode）
    /// </summary>
    public string? PurchasePlanCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购计划行号（对应 TaktPurchasePlanLine.LineNumber）
    /// </summary>
    public int? PurchasePlanLineNumber { get; set; }

    /// <summary>
    /// 已转订单数量（基本单位数量）
    /// </summary>
    public decimal? ConvertedQuantity { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
    /// </summary>
    public int? PurchasePerUnit { get; set; }

    /// <summary>
    /// 请购单价
    /// </summary>
    public decimal? PurchaseRequestUnitPrice { get; set; }

    /// <summary>
    /// 税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 含税金额
    /// </summary>
    public decimal? TaxIncludedAmount { get; set; }

    /// <summary>
    /// 未税金额
    /// </summary>
    public decimal? UntaxedAmount { get; set; }

    /// <summary>
    /// 税费
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 请购金额
    /// </summary>
    public decimal? RequestAmount { get; set; }

    /// <summary>
    /// 价格日期
    /// </summary>
    public DateTime? PricingDate { get; set; }

    /// <summary>
    /// 毛重
    /// </summary>
    public decimal? GrossWeight { get; set; }

    /// <summary>
    /// 净重
    /// </summary>
    public decimal? NetWeight { get; set; }

    /// <summary>
    /// 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
    /// </summary>
    public string? WeightUnit { get; set; } = string.Empty;

    /// <summary>
    /// 体积
    /// </summary>
    public decimal? Volume { get; set; }

    /// <summary>
    /// 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
    /// </summary>
    public string? VolumeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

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
/// PurchaseRequestLine 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktPurchaseRequestLineImportDto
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
    /// 采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? PurchaseRequestHeaderId { get; set; }

    /// <summary>
    /// 采购申请编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string? PurchaseRequestCode { get; set; } = string.Empty;


    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int? LineNumber { get; set; }

    /// <summary>
    /// 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）
    /// </summary>
    public string? AllocationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料规格（回填：随物料）
    /// </summary>
    public string? MaterialSpecification { get; set; } = string.Empty;

    /// <summary>
    /// 申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string? RequestUnit { get; set; } = string.Empty;

    /// <summary>
    /// 申请数量（基本单位数量）
    /// </summary>
    public decimal? RequestQuantity { get; set; }

    /// <summary>
    /// 来源采购询价编码（选项 TaktPurchaseInquiryHeaders/options；DictValue=PurchaseInquiryCode）
    /// </summary>
    public string? PurchaseInquiryCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购询价行号（对应 TaktPurchaseInquiryLine.LineNumber）
    /// </summary>
    public int? PurchaseInquiryLineNumber { get; set; }

    /// <summary>
    /// 来源采购条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）
    /// </summary>
    public string? PurchaseConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）
    /// </summary>
    public int? PurchaseConditionLineNumber { get; set; }

    /// <summary>
    /// 来源采购计划编码（选项 TaktPurchasePlanHeaders/options；DictValue=PurchasePlanCode）
    /// </summary>
    public string? PurchasePlanCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购计划行号（对应 TaktPurchasePlanLine.LineNumber）
    /// </summary>
    public int? PurchasePlanLineNumber { get; set; }

    /// <summary>
    /// 已转订单数量（基本单位数量）
    /// </summary>
    public decimal? ConvertedQuantity { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
    /// </summary>
    public int? PurchasePerUnit { get; set; }

    /// <summary>
    /// 请购单价
    /// </summary>
    public decimal? PurchaseRequestUnitPrice { get; set; }

    /// <summary>
    /// 税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 含税金额
    /// </summary>
    public decimal? TaxIncludedAmount { get; set; }

    /// <summary>
    /// 未税金额
    /// </summary>
    public decimal? UntaxedAmount { get; set; }

    /// <summary>
    /// 税费
    /// </summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>
    /// 请购金额
    /// </summary>
    public decimal? RequestAmount { get; set; }

    /// <summary>
    /// 价格日期
    /// </summary>
    public DateTime? PricingDate { get; set; }

    /// <summary>
    /// 毛重
    /// </summary>
    public decimal? GrossWeight { get; set; }

    /// <summary>
    /// 净重
    /// </summary>
    public decimal? NetWeight { get; set; }

    /// <summary>
    /// 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
    /// </summary>
    public string? WeightUnit { get; set; } = string.Empty;

    /// <summary>
    /// 体积
    /// </summary>
    public decimal? Volume { get; set; }

    /// <summary>
    /// 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
    /// </summary>
    public string? VolumeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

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
/// PurchaseRequestLine 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktPurchaseRequestLineExportDto
{
    /// <summary>
    /// PurchaseRequestLineID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseRequestLineId { get; set; }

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
    /// 采购申请 ID（选项 TaktPurchaseRequestHeaders/options；DictValue=Id）
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long PurchaseRequestHeaderId { get; set; }

    /// <summary>
    /// 采购申请编码（冗余：按对应 Id 取主数据名称联动）
    /// </summary>
    public string PurchaseRequestCode { get; set; } = string.Empty;


    /// <summary>
    /// 行号（项号/序号，固定步长=10）
    /// </summary>
    public int LineNumber { get; set; } = 0;

    /// <summary>
    /// 分配类别（字典 logistics_sales_allocation_category：A=资产，K=成本中心，F=订单；会签明细、采购申请明细、费用单明细共用）
    /// </summary>
    public string AllocationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode 取 TaktMaterialPlant.MaterialDescription联动）
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料规格（回填：随物料）
    /// </summary>
    public string? MaterialSpecification { get; set; } = string.Empty;

    /// <summary>
    /// 申请单位（字典 logistics_materials_unit_of_measure_code；DictValue=PC/EA 等；默认 PC）
    /// </summary>
    public string RequestUnit { get; set; } = string.Empty;

    /// <summary>
    /// 申请数量（基本单位数量）
    /// </summary>
    public decimal RequestQuantity { get; set; }

    /// <summary>
    /// 来源采购询价编码（选项 TaktPurchaseInquiryHeaders/options；DictValue=PurchaseInquiryCode）
    /// </summary>
    public string? PurchaseInquiryCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购询价行号（对应 TaktPurchaseInquiryLine.LineNumber）
    /// </summary>
    public int? PurchaseInquiryLineNumber { get; set; }

    /// <summary>
    /// 来源采购条件编码（选项 TaktPurchaseConditionHeaders/options；DictValue=PurchaseConditionCode）
    /// </summary>
    public string? PurchaseConditionCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购条件行号（对应 TaktPurchaseConditionLine.PurchaseConditionSeq）
    /// </summary>
    public int? PurchaseConditionLineNumber { get; set; }

    /// <summary>
    /// 来源采购计划编码（选项 TaktPurchasePlanHeaders/options；DictValue=PurchasePlanCode）
    /// </summary>
    public string? PurchasePlanCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源采购计划行号（对应 TaktPurchasePlanLine.LineNumber）
    /// </summary>
    public int? PurchasePlanLineNumber { get; set; }

    /// <summary>
    /// 已转订单数量（基本单位数量）
    /// </summary>
    public decimal ConvertedQuantity { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param：1/100/1000/10000；默认 1000）
    /// </summary>
    public int PurchasePerUnit { get; set; } = 0;

    /// <summary>
    /// 请购单价
    /// </summary>
    public decimal PurchaseRequestUnitPrice { get; set; }

    /// <summary>
    /// 税码（冗余：按 PurchaseRequestHeaderId 取 TaktPurchaseRequestHeader.TaxCode 联动；选项 TaktTaxCodes/options；DictValue=TaxCode）
    /// </summary>
    public string? TaxCode { get; set; } = string.Empty;

    /// <summary>
    /// 含税金额
    /// </summary>
    public decimal TaxIncludedAmount { get; set; }

    /// <summary>
    /// 未税金额
    /// </summary>
    public decimal UntaxedAmount { get; set; }

    /// <summary>
    /// 税费
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// 请购金额
    /// </summary>
    public decimal RequestAmount { get; set; }

    /// <summary>
    /// 价格日期
    /// </summary>
    public DateTime? PricingDate { get; set; }

    /// <summary>
    /// 毛重
    /// </summary>
    public decimal? GrossWeight { get; set; }

    /// <summary>
    /// 净重
    /// </summary>
    public decimal? NetWeight { get; set; }

    /// <summary>
    /// 重量单位（字典 logistics_materials_unit_of_measure_code；DictValue=KG/G/T 等）
    /// </summary>
    public string? WeightUnit { get; set; } = string.Empty;

    /// <summary>
    /// 体积
    /// </summary>
    public decimal? Volume { get; set; }

    /// <summary>
    /// 体积单位（字典 logistics_materials_unit_of_measure_code；DictValue=M3/L/ML 等）
    /// </summary>
    public string? VolumeUnit { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心（选项 TaktProfitCenters/options；DictValue=ProfitCenterCode）
    /// </summary>
    public string? ProfitCenterCode { get; set; } = string.Empty;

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
