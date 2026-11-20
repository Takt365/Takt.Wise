// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Materials
// 文件名称：TaktMaterialValuation.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Cursor AI)
// 功能描述：物料评估实体（按工厂/物料/会计期间维护库存、价格控制与前期/上年评估）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Materials;

/// <summary>
/// 物料评估实体
/// <para>业务唯一键（新增/更新匹配）：TenantCode+CompanyCode+PlantCode+MaterialCode+PeriodCode；评估类别为业务字段，不参与唯一匹配。</para>
/// </summary>
[SugarTable("takt_logistics_materials_material_valuation", "物料评估表")]
[SugarIndex("ix_material_valuation_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_material_valuation_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_material_valuation_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(MaterialCode), OrderByType.Asc, nameof(PeriodCode), OrderByType.Asc, true)]
[SugarIndex("ix_material_valuation_plant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, false)]
[SugarIndex("ix_material_valuation_period_code", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PeriodCode), OrderByType.Asc, false)]
public class TaktMaterialValuation : TaktCompanyEntityBase
{
    /// <summary>
    /// 会计期间（YYYY-MM；Length=7）
    /// </summary>
    [SugarColumn(ColumnName = "period_code", ColumnDescription = "会计期间", ColumnDataType = "varchar", Length = 7, IsNullable = false)]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）
    /// </summary>
    [SugarColumn(ColumnName = "material_code", ColumnDescription = "物料", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "material_description", ColumnDescription = "物料描述", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? MaterialDescription { get; set; }

    /// <summary>
    /// 总库存（基本单位，4 位小数）
    /// </summary>
    [SugarColumn(ColumnName = "total_stock", ColumnDescription = "总库存", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal TotalStock { get; set; } = 0;

    /// <summary>
    /// 总价值（2 位小数）
    /// </summary>
    [SugarColumn(ColumnName = "total_value", ColumnDescription = "总价值", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalValue { get; set; } = 0;

    /// <summary>
    /// 价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价；默认 V）
    /// </summary>
    [SugarColumn(ColumnName = "price_control", ColumnDescription = "价格控制", ColumnDataType = "nvarchar", Length = 1, IsNullable = false, DefaultValue = "V")]
    public string PriceControl { get; set; } = "V";

    /// <summary>
    /// 移动平均价（decimal，5 位小数；相对价格单位）
    /// </summary>
    [SugarColumn(ColumnName = "moving_average_price", ColumnDescription = "移动平均价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal MovingAveragePrice { get; set; } = 0;

    /// <summary>
    /// 标准价格（decimal，5 位小数；相对价格单位）
    /// </summary>
    [SugarColumn(ColumnName = "standard_price", ColumnDescription = "标准价格", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal StandardPrice { get; set; } = 0;

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    [SugarColumn(ColumnName = "price_unit", ColumnDescription = "价格单位", ColumnDataType = "int", IsNullable = false, DefaultValue = "1000")]
    public int PriceUnit { get; set; } = 1000;

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217；Length=3）
    /// </summary>
    [SugarColumn(ColumnName = "currency_code", ColumnDescription = "币种", ColumnDataType = "nvarchar", Length = 3, IsNullable = false, DefaultValue = "CNY")]
    public string CurrencyCode { get; set; } = "CNY";

    /// <summary>
    /// 评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    [SugarColumn(ColumnName = "valuation_category", ColumnDescription = "评估类别", ColumnDataType = "nvarchar", Length = 4, IsNullable = false)]
    public string ValuationCategory { get; set; } = string.Empty;

    /// <summary>
    /// 前期总库存（基本单位，4 位小数）
    /// </summary>
    [SugarColumn(ColumnName = "prior_period_total_stock", ColumnDescription = "前期总库存", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal PriorPeriodTotalStock { get; set; } = 0;

    /// <summary>
    /// 前期总值（2 位小数）
    /// </summary>
    [SugarColumn(ColumnName = "prior_period_total_value", ColumnDescription = "前期总值", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal PriorPeriodTotalValue { get; set; } = 0;

    /// <summary>
    /// 前期间价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
    /// </summary>
    [SugarColumn(ColumnName = "prior_period_price_control", ColumnDescription = "前期间价格控制", ColumnDataType = "nvarchar", Length = 1, IsNullable = true)]
    public string? PriorPeriodPriceControl { get; set; }

    /// <summary>
    /// 前期移动平均价（decimal，5 位小数；相对前期价格单位）
    /// </summary>
    [SugarColumn(ColumnName = "prior_period_moving_average_price", ColumnDescription = "前期移动平均价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal PriorPeriodMovingAveragePrice { get; set; } = 0;

    /// <summary>
    /// 前期标准价格（decimal，5 位小数；相对前期价格单位）
    /// </summary>
    [SugarColumn(ColumnName = "prior_period_standard_price", ColumnDescription = "前期标准价格", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal PriorPeriodStandardPrice { get; set; } = 0;

    /// <summary>
    /// 前期价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
    /// </summary>
    [SugarColumn(ColumnName = "prior_period_price_unit", ColumnDescription = "前期价格单位", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int PriorPeriodPriceUnit { get; set; } = 0;

    /// <summary>
    /// 前期评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    [SugarColumn(ColumnName = "prior_period_valuation_category", ColumnDescription = "前期评估类别", ColumnDataType = "nvarchar", Length = 4, IsNullable = true)]
    public string? PriorPeriodValuationCategory { get; set; }

    /// <summary>
    /// 上年总库存（基本单位，4 位小数）
    /// </summary>
    [SugarColumn(ColumnName = "prior_year_total_stock", ColumnDescription = "上年总库存", ColumnDataType = "decimal", Length = 18, DecimalDigits = 4, IsNullable = false, DefaultValue = "0")]
    public decimal PriorYearTotalStock { get; set; } = 0;

    /// <summary>
    /// 上年总值（2 位小数）
    /// </summary>
    [SugarColumn(ColumnName = "prior_year_total_value", ColumnDescription = "上年总值", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal PriorYearTotalValue { get; set; } = 0;

    /// <summary>
    /// 上年价格控制（字典 logistics_materials_price_control；S=标准价格，V=移动平均价格/周期单价）
    /// </summary>
    [SugarColumn(ColumnName = "prior_year_price_control", ColumnDescription = "上年价格控制", ColumnDataType = "nvarchar", Length = 1, IsNullable = true)]
    public string? PriorYearPriceControl { get; set; }

    /// <summary>
    /// 上年移动平均价（decimal，5 位小数；相对上年价格单位）
    /// </summary>
    [SugarColumn(ColumnName = "prior_year_moving_average_price", ColumnDescription = "上年移动平均价", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal PriorYearMovingAveragePrice { get; set; } = 0;

    /// <summary>
    /// 上年标准价格（decimal，5 位小数；相对上年价格单位）
    /// </summary>
    [SugarColumn(ColumnName = "prior_year_standard_price", ColumnDescription = "上年标准价格", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal PriorYearStandardPrice { get; set; } = 0;

    /// <summary>
    /// 上年价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000）
    /// </summary>
    [SugarColumn(ColumnName = "prior_year_price_unit", ColumnDescription = "上年价格单位", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int PriorYearPriceUnit { get; set; } = 0;

    /// <summary>
    /// 上年评估类别（字典 logistics_materials_valuation_class；Z792=成品，Z790=半成品，Z300=原材料）
    /// </summary>
    [SugarColumn(ColumnName = "prior_year_valuation_category", ColumnDescription = "上年评估类别", ColumnDataType = "nvarchar", Length = 4, IsNullable = true)]
    public string? PriorYearValuationCategory { get; set; }

    /// <summary>
    /// 最近价格更改日期
    /// </summary>
    [SugarColumn(ColumnName = "last_price_change_date", ColumnDescription = "最近价格更改日期", IsNullable = true)]
    public DateTime? LastPriceChangeDate { get; set; }

    /// <summary>
    /// 产品成本核算号（Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "product_costing_code", ColumnDescription = "产品成本核算号", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? ProductCostingCode { get; set; }

    /// <summary>
    /// 成本估算编号（Length=40）
    /// </summary>
    [SugarColumn(ColumnName = "cost_estimate_code", ColumnDescription = "成本估算编号", ColumnDataType = "nvarchar", Length = 40, IsNullable = true)]
    public string? CostEstimateCode { get; set; }
}
