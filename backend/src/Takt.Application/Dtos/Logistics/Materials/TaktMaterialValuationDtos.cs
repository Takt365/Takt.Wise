// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Materials
// 文件名称：TaktMaterialValuationDtos.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：MaterialValuation 模块 DTO（由 generate-dtos-from-entity.cjs 根据 TaktMaterialValuation 生成，请按需审阅）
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
// MaterialValuation 响应 DTO
// ========================================

/// <summary>
/// 物料评估实体 <para>业务唯一键（新增/更新匹配）：TenantCode+CompanyCode+PlantCode+MaterialCode+PeriodCode；评估类别为业务字段，不参与唯一匹配。</para>
/// 对应前端 TaktMaterialValuationDto
/// 继承 TaktCompanyDtoBase
/// </summary>
public class TaktMaterialValuationDto : TaktCompanyDtoBase
{
    /// <summary>
    /// MaterialValuationID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MaterialValuationId { get; set; }

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（Length=40）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 总库存（基本单位，4 位小数）
    /// </summary>
    public decimal TotalStock { get; set; }

    /// <summary>
    /// 总价值（2 位小数）
    /// </summary>
    public decimal TotalValue { get; set; }

    /// <summary>
    /// 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
    /// </summary>
    public string PriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 移动平均价（decimal，5 位小数；相对价格单位）
    /// </summary>
    public decimal MovingAveragePrice { get; set; }

    /// <summary>
    /// 标准价格（decimal，5 位小数；相对价格单位）
    /// </summary>
    public decimal StandardPrice { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int PriceUnit { get; set; } = 0;

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string ValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 前期总库存（基本单位，4 位小数）
    /// </summary>
    public decimal PriorPeriodTotalStock { get; set; }

    /// <summary>
    /// 前期总值（2 位小数）
    /// </summary>
    public decimal PriorPeriodTotalValue { get; set; }

    /// <summary>
    /// 前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
    /// </summary>
    public string? PriorPeriodPriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 前期移动平均价（decimal，5 位小数；相对前期价格单位）
    /// </summary>
    public decimal PriorPeriodMovingAveragePrice { get; set; }

    /// <summary>
    /// 前期标准价格（decimal，5 位小数；相对前期价格单位）
    /// </summary>
    public decimal PriorPeriodStandardPrice { get; set; }

    /// <summary>
    /// 前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
    /// </summary>
    public int PriorPeriodPriceUnit { get; set; } = 0;

    /// <summary>
    /// 前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? PriorPeriodValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 上年总库存（基本单位，4 位小数）
    /// </summary>
    public decimal PriorYearTotalStock { get; set; }

    /// <summary>
    /// 上年总值（2 位小数）
    /// </summary>
    public decimal PriorYearTotalValue { get; set; }

    /// <summary>
    /// 上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
    /// </summary>
    public string? PriorYearPriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 上年移动平均价（decimal，5 位小数；相对上年价格单位）
    /// </summary>
    public decimal PriorYearMovingAveragePrice { get; set; }

    /// <summary>
    /// 上年标准价格（decimal，5 位小数；相对上年价格单位）
    /// </summary>
    public decimal PriorYearStandardPrice { get; set; }

    /// <summary>
    /// 上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
    /// </summary>
    public int PriorYearPriceUnit { get; set; } = 0;

    /// <summary>
    /// 上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? PriorYearValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 最近价格更改日期
    /// </summary>
    public DateTime? LastPriceChangeDate { get; set; }

    /// <summary>
    /// 产品成本核算号（Length=40）
    /// </summary>
    public string? ProductCostingCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本估算编号（Length=40）
    /// </summary>
    public string? CostEstimateCode { get; set; } = string.Empty;

}

// ========================================
// MaterialValuation 查询 DTO
// ========================================

/// <summary>
/// MaterialValuation 分页查询 DTO
/// 继承 TaktPagedQuery
/// </summary>
public class TaktMaterialValuationQueryDto : TaktPagedQuery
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
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（Length=40）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 总库存（基本单位，4 位小数）
    /// </summary>
    public decimal? TotalStock { get; set; }

    /// <summary>
    /// 总价值（2 位小数）
    /// </summary>
    public decimal? TotalValue { get; set; }

    /// <summary>
    /// 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
    /// </summary>
    public string? PriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 移动平均价（decimal，5 位小数；相对价格单位）
    /// </summary>
    public decimal? MovingAveragePrice { get; set; }

    /// <summary>
    /// 标准价格（decimal，5 位小数；相对价格单位）
    /// </summary>
    public decimal? StandardPrice { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int? PriceUnit { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? ValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 前期总库存（基本单位，4 位小数）
    /// </summary>
    public decimal? PriorPeriodTotalStock { get; set; }

    /// <summary>
    /// 前期总值（2 位小数）
    /// </summary>
    public decimal? PriorPeriodTotalValue { get; set; }

    /// <summary>
    /// 前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
    /// </summary>
    public string? PriorPeriodPriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 前期移动平均价（decimal，5 位小数；相对前期价格单位）
    /// </summary>
    public decimal? PriorPeriodMovingAveragePrice { get; set; }

    /// <summary>
    /// 前期标准价格（decimal，5 位小数；相对前期价格单位）
    /// </summary>
    public decimal? PriorPeriodStandardPrice { get; set; }

    /// <summary>
    /// 前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
    /// </summary>
    public int? PriorPeriodPriceUnit { get; set; }

    /// <summary>
    /// 前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? PriorPeriodValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 上年总库存（基本单位，4 位小数）
    /// </summary>
    public decimal? PriorYearTotalStock { get; set; }

    /// <summary>
    /// 上年总值（2 位小数）
    /// </summary>
    public decimal? PriorYearTotalValue { get; set; }

    /// <summary>
    /// 上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
    /// </summary>
    public string? PriorYearPriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 上年移动平均价（decimal，5 位小数；相对上年价格单位）
    /// </summary>
    public decimal? PriorYearMovingAveragePrice { get; set; }

    /// <summary>
    /// 上年标准价格（decimal，5 位小数；相对上年价格单位）
    /// </summary>
    public decimal? PriorYearStandardPrice { get; set; }

    /// <summary>
    /// 上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
    /// </summary>
    public int? PriorYearPriceUnit { get; set; }

    /// <summary>
    /// 上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? PriorYearValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 最近价格更改日期（范围查询-开始）
    /// </summary>
    public DateTime? LastPriceChangeDateStart { get; set; }

    /// <summary>
    /// 最近价格更改日期（范围查询-结束）
    /// </summary>
    public DateTime? LastPriceChangeDateEnd { get; set; }

    /// <summary>
    /// 产品成本核算号（Length=40）
    /// </summary>
    public string? ProductCostingCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本估算编号（Length=40）
    /// </summary>
    public string? CostEstimateCode { get; set; } = string.Empty;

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
// 创建MaterialValuation DTO
// ========================================

/// <summary>
/// 创建MaterialValuation DTO
/// </summary>
public class TaktMaterialValuationCreateDto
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
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    [Required(ErrorMessage = "会计期间（YYYY-MM；Length=7）不能为空")]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    [Required(ErrorMessage = "物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）不能为空")]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（Length=40）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 总库存（基本单位，4 位小数）
    /// </summary>
    public decimal TotalStock { get; set; }

    /// <summary>
    /// 总价值（2 位小数）
    /// </summary>
    public decimal TotalValue { get; set; }

    /// <summary>
    /// 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
    /// </summary>
    [Required(ErrorMessage = "价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）不能为空")]
    public string PriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 移动平均价（decimal，5 位小数；相对价格单位）
    /// </summary>
    public decimal MovingAveragePrice { get; set; }

    /// <summary>
    /// 标准价格（decimal，5 位小数；相对价格单位）
    /// </summary>
    public decimal StandardPrice { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int PriceUnit { get; set; } = 0;

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    [Required(ErrorMessage = "币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）不能为空")]
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    [Required(ErrorMessage = "评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）不能为空")]
    public string ValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 前期总库存（基本单位，4 位小数）
    /// </summary>
    public decimal PriorPeriodTotalStock { get; set; }

    /// <summary>
    /// 前期总值（2 位小数）
    /// </summary>
    public decimal PriorPeriodTotalValue { get; set; }

    /// <summary>
    /// 前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
    /// </summary>
    public string? PriorPeriodPriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 前期移动平均价（decimal，5 位小数；相对前期价格单位）
    /// </summary>
    public decimal PriorPeriodMovingAveragePrice { get; set; }

    /// <summary>
    /// 前期标准价格（decimal，5 位小数；相对前期价格单位）
    /// </summary>
    public decimal PriorPeriodStandardPrice { get; set; }

    /// <summary>
    /// 前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
    /// </summary>
    public int PriorPeriodPriceUnit { get; set; } = 0;

    /// <summary>
    /// 前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? PriorPeriodValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 上年总库存（基本单位，4 位小数）
    /// </summary>
    public decimal PriorYearTotalStock { get; set; }

    /// <summary>
    /// 上年总值（2 位小数）
    /// </summary>
    public decimal PriorYearTotalValue { get; set; }

    /// <summary>
    /// 上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
    /// </summary>
    public string? PriorYearPriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 上年移动平均价（decimal，5 位小数；相对上年价格单位）
    /// </summary>
    public decimal PriorYearMovingAveragePrice { get; set; }

    /// <summary>
    /// 上年标准价格（decimal，5 位小数；相对上年价格单位）
    /// </summary>
    public decimal PriorYearStandardPrice { get; set; }

    /// <summary>
    /// 上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
    /// </summary>
    public int PriorYearPriceUnit { get; set; } = 0;

    /// <summary>
    /// 上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? PriorYearValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 最近价格更改日期
    /// </summary>
    public DateTime? LastPriceChangeDate { get; set; }

    /// <summary>
    /// 产品成本核算号（Length=40）
    /// </summary>
    public string? ProductCostingCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本估算编号（Length=40）
    /// </summary>
    public string? CostEstimateCode { get; set; } = string.Empty;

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
// 更新MaterialValuation DTO
// ========================================

/// <summary>
/// 更新MaterialValuation DTO
/// 继承 TaktMaterialValuationCreateDto，添加 MaterialValuationId 字段
/// </summary>
public class TaktMaterialValuationUpdateDto : TaktMaterialValuationCreateDto
{
    /// <summary>
    /// MaterialValuationID（标识要更新的实体）
    /// </summary>
    [Required(ErrorMessage = "ID不能为空")]
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MaterialValuationId { get; set; }

}

// ========================================
// 导入 DTO
// ========================================

/// <summary>
/// MaterialValuation 导入模板行 DTO
/// </summary>
public class TaktMaterialValuationTemplateDto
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
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（Length=40）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 总库存（基本单位，4 位小数）
    /// </summary>
    public decimal? TotalStock { get; set; }

    /// <summary>
    /// 总价值（2 位小数）
    /// </summary>
    public decimal? TotalValue { get; set; }

    /// <summary>
    /// 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
    /// </summary>
    public string? PriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 移动平均价（decimal，5 位小数；相对价格单位）
    /// </summary>
    public decimal? MovingAveragePrice { get; set; }

    /// <summary>
    /// 标准价格（decimal，5 位小数；相对价格单位）
    /// </summary>
    public decimal? StandardPrice { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int? PriceUnit { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? ValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 前期总库存（基本单位，4 位小数）
    /// </summary>
    public decimal? PriorPeriodTotalStock { get; set; }

    /// <summary>
    /// 前期总值（2 位小数）
    /// </summary>
    public decimal? PriorPeriodTotalValue { get; set; }

    /// <summary>
    /// 前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
    /// </summary>
    public string? PriorPeriodPriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 前期移动平均价（decimal，5 位小数；相对前期价格单位）
    /// </summary>
    public decimal? PriorPeriodMovingAveragePrice { get; set; }

    /// <summary>
    /// 前期标准价格（decimal，5 位小数；相对前期价格单位）
    /// </summary>
    public decimal? PriorPeriodStandardPrice { get; set; }

    /// <summary>
    /// 前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
    /// </summary>
    public int? PriorPeriodPriceUnit { get; set; }

    /// <summary>
    /// 前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? PriorPeriodValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 上年总库存（基本单位，4 位小数）
    /// </summary>
    public decimal? PriorYearTotalStock { get; set; }

    /// <summary>
    /// 上年总值（2 位小数）
    /// </summary>
    public decimal? PriorYearTotalValue { get; set; }

    /// <summary>
    /// 上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
    /// </summary>
    public string? PriorYearPriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 上年移动平均价（decimal，5 位小数；相对上年价格单位）
    /// </summary>
    public decimal? PriorYearMovingAveragePrice { get; set; }

    /// <summary>
    /// 上年标准价格（decimal，5 位小数；相对上年价格单位）
    /// </summary>
    public decimal? PriorYearStandardPrice { get; set; }

    /// <summary>
    /// 上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
    /// </summary>
    public int? PriorYearPriceUnit { get; set; }

    /// <summary>
    /// 上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? PriorYearValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 最近价格更改日期
    /// </summary>
    public DateTime? LastPriceChangeDate { get; set; }

    /// <summary>
    /// 产品成本核算号（Length=40）
    /// </summary>
    public string? ProductCostingCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本估算编号（Length=40）
    /// </summary>
    public string? CostEstimateCode { get; set; } = string.Empty;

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
/// MaterialValuation 导入 DTO（独立实现，不继承 TemplateDto）
/// </summary>
public class TaktMaterialValuationImportDto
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
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string? PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string? MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（Length=40）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 总库存（基本单位，4 位小数）
    /// </summary>
    public decimal? TotalStock { get; set; }

    /// <summary>
    /// 总价值（2 位小数）
    /// </summary>
    public decimal? TotalValue { get; set; }

    /// <summary>
    /// 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
    /// </summary>
    public string? PriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 移动平均价（decimal，5 位小数；相对价格单位）
    /// </summary>
    public decimal? MovingAveragePrice { get; set; }

    /// <summary>
    /// 标准价格（decimal，5 位小数；相对价格单位）
    /// </summary>
    public decimal? StandardPrice { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int? PriceUnit { get; set; }

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string? CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? ValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 前期总库存（基本单位，4 位小数）
    /// </summary>
    public decimal? PriorPeriodTotalStock { get; set; }

    /// <summary>
    /// 前期总值（2 位小数）
    /// </summary>
    public decimal? PriorPeriodTotalValue { get; set; }

    /// <summary>
    /// 前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
    /// </summary>
    public string? PriorPeriodPriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 前期移动平均价（decimal，5 位小数；相对前期价格单位）
    /// </summary>
    public decimal? PriorPeriodMovingAveragePrice { get; set; }

    /// <summary>
    /// 前期标准价格（decimal，5 位小数；相对前期价格单位）
    /// </summary>
    public decimal? PriorPeriodStandardPrice { get; set; }

    /// <summary>
    /// 前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
    /// </summary>
    public int? PriorPeriodPriceUnit { get; set; }

    /// <summary>
    /// 前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? PriorPeriodValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 上年总库存（基本单位，4 位小数）
    /// </summary>
    public decimal? PriorYearTotalStock { get; set; }

    /// <summary>
    /// 上年总值（2 位小数）
    /// </summary>
    public decimal? PriorYearTotalValue { get; set; }

    /// <summary>
    /// 上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
    /// </summary>
    public string? PriorYearPriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 上年移动平均价（decimal，5 位小数；相对上年价格单位）
    /// </summary>
    public decimal? PriorYearMovingAveragePrice { get; set; }

    /// <summary>
    /// 上年标准价格（decimal，5 位小数；相对上年价格单位）
    /// </summary>
    public decimal? PriorYearStandardPrice { get; set; }

    /// <summary>
    /// 上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
    /// </summary>
    public int? PriorYearPriceUnit { get; set; }

    /// <summary>
    /// 上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? PriorYearValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 最近价格更改日期
    /// </summary>
    public DateTime? LastPriceChangeDate { get; set; }

    /// <summary>
    /// 产品成本核算号（Length=40）
    /// </summary>
    public string? ProductCostingCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本估算编号（Length=40）
    /// </summary>
    public string? CostEstimateCode { get; set; } = string.Empty;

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
/// MaterialValuation 导出 DTO（独立实现，不继承响应 Dto）
/// </summary>
public class TaktMaterialValuationExportDto
{
    /// <summary>
    /// MaterialValuationID
    /// </summary>
    [AdaptMember("Id")]
    [JsonConverter(typeof(ValueToStringConverter))]
    public long MaterialValuationId { get; set; }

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
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（Length=40）
    /// </summary>
    public string? MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 总库存（基本单位，4 位小数）
    /// </summary>
    public decimal TotalStock { get; set; }

    /// <summary>
    /// 总价值（2 位小数）
    /// </summary>
    public decimal TotalValue { get; set; }

    /// <summary>
    /// 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
    /// </summary>
    public string PriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 移动平均价（decimal，5 位小数；相对价格单位）
    /// </summary>
    public decimal MovingAveragePrice { get; set; }

    /// <summary>
    /// 标准价格（decimal，5 位小数；相对价格单位）
    /// </summary>
    public decimal StandardPrice { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    public int PriceUnit { get; set; } = 0;

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string ValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 前期总库存（基本单位，4 位小数）
    /// </summary>
    public decimal PriorPeriodTotalStock { get; set; }

    /// <summary>
    /// 前期总值（2 位小数）
    /// </summary>
    public decimal PriorPeriodTotalValue { get; set; }

    /// <summary>
    /// 前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
    /// </summary>
    public string? PriorPeriodPriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 前期移动平均价（decimal，5 位小数；相对前期价格单位）
    /// </summary>
    public decimal PriorPeriodMovingAveragePrice { get; set; }

    /// <summary>
    /// 前期标准价格（decimal，5 位小数；相对前期价格单位）
    /// </summary>
    public decimal PriorPeriodStandardPrice { get; set; }

    /// <summary>
    /// 前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
    /// </summary>
    public int PriorPeriodPriceUnit { get; set; } = 0;

    /// <summary>
    /// 前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? PriorPeriodValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 上年总库存（基本单位，4 位小数）
    /// </summary>
    public decimal PriorYearTotalStock { get; set; }

    /// <summary>
    /// 上年总值（2 位小数）
    /// </summary>
    public decimal PriorYearTotalValue { get; set; }

    /// <summary>
    /// 上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
    /// </summary>
    public string? PriorYearPriceControl { get; set; } = string.Empty;

    /// <summary>
    /// 上年移动平均价（decimal，5 位小数；相对上年价格单位）
    /// </summary>
    public decimal PriorYearMovingAveragePrice { get; set; }

    /// <summary>
    /// 上年标准价格（decimal，5 位小数；相对上年价格单位）
    /// </summary>
    public decimal PriorYearStandardPrice { get; set; }

    /// <summary>
    /// 上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
    /// </summary>
    public int PriorYearPriceUnit { get; set; } = 0;

    /// <summary>
    /// 上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    public string? PriorYearValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 最近价格更改日期
    /// </summary>
    public DateTime? LastPriceChangeDate { get; set; }

    /// <summary>
    /// 产品成本核算号（Length=40）
    /// </summary>
    public string? ProductCostingCode { get; set; } = string.Empty;

    /// <summary>
    /// 成本估算编号（Length=40）
    /// </summary>
    public string? CostEstimateCode { get; set; } = string.Empty;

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
