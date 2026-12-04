// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Sales
// 文件名称：TaktSalesGrossProfit.cs
// 创建时间：2026-12-03
// 创建人：Takt365(Cursor AI)
// 功能描述：销售毛利表（按工厂、会计期间、成品物料保存 FOB、移动价格、BOM 成本与毛利）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Sales;

/// <summary>
/// 销售毛利表
/// 一行对应一个工厂、一个会计期间、一个成品物料。金额由业务计算后写入。
/// </summary>
[SugarTable("takt_logistics_sales_gross_profit", "销售毛利表")]
[SugarIndex("ix_takt_logistics_sales_gross_profit_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_sales_gross_profit_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_sales_gross_profit_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(PeriodCode), OrderByType.Asc, nameof(MaterialCode), OrderByType.Asc, true)]
[SugarIndex("ix_takt_logistics_sales_gross_profit_model", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PeriodCode), OrderByType.Asc, nameof(ModelCode), OrderByType.Asc, false)]
public class TaktSalesGrossProfit : TaktCompanyEntityBase
{
    /// <summary>
    /// 会计期间（YYYY-MM；本月 FC 与前回毛利额按此期间）
    /// </summary>
    [SugarColumn(ColumnName = "period_code", ColumnDescription = "会计期间", ColumnDataType = "varchar", Length = 7, IsNullable = false)]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 成品物料（本厂物料编码）
    /// </summary>
    [SugarColumn(ColumnName = "material_code", ColumnDescription = "成品物料", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述
    /// </summary>
    [SugarColumn(ColumnName = "material_description", ColumnDescription = "物料描述", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    [SugarColumn(ColumnName = "model_code", ColumnDescription = "机种编码", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=FERT 等）
    /// </summary>
    [SugarColumn(ColumnName = "material_type", ColumnDescription = "物料类型", ColumnDataType = "nvarchar", Length = 4, IsNullable = false, DefaultValue = "FERT")]
    public string MaterialType { get; set; } = "FERT";

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    [SugarColumn(ColumnName = "discontinued_status", ColumnDescription = "停产状态", ColumnDataType = "nvarchar", Length = 4, IsNullable = false, DefaultValue = "Z0")]
    public string DiscontinuedStatus { get; set; } = "Z0";

    /// <summary>
    /// 原币 FOB
    /// </summary>
    [SugarColumn(ColumnName = "original_fob_amount", ColumnDescription = "原币FOB", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal OriginalFobAmount { get; set; }

    /// <summary>
    /// 原币（字典 accounting_financial_currency_code；DictValue=USD 等）
    /// </summary>
    [SugarColumn(ColumnName = "original_currency_code", ColumnDescription = "原币", ColumnDataType = "nvarchar", Length = 3, IsNullable = false)]
    public string OriginalCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本位 FOB
    /// </summary>
    [SugarColumn(ColumnName = "local_fob_amount", ColumnDescription = "本位FOB", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal LocalFobAmount { get; set; }

    /// <summary>
    /// 本币（字典 accounting_financial_currency_code；DictValue=CNY 等）
    /// </summary>
    [SugarColumn(ColumnName = "local_currency_code", ColumnDescription = "本币", ColumnDataType = "nvarchar", Length = 3, IsNullable = false)]
    public string LocalCurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 本位移动价格
    /// </summary>
    [SugarColumn(ColumnName = "local_moving_price", ColumnDescription = "本位移动价格", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal LocalMovingPrice { get; set; }

    /// <summary>
    /// 价格单位（字典 logistics_materials_price_unit_param；1/10/100/1000；默认 1000）
    /// </summary>
    [SugarColumn(ColumnName = "price_unit", ColumnDescription = "价格单位", ColumnDataType = "int", IsNullable = false, DefaultValue = "1000")]
    public int PriceUnit { get; set; } = 1000;

    /// <summary>
    /// 汇率（1 单位原币 = ExchangeRate 单位本币）
    /// </summary>
    [SugarColumn(ColumnName = "exchange_rate", ColumnDescription = "汇率", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "1")]
    public decimal ExchangeRate { get; set; } = 1m;

    /// <summary>
    /// 本币毛利额
    /// </summary>
    [SugarColumn(ColumnName = "local_gross_profit_amount", ColumnDescription = "本币毛利额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal LocalGrossProfitAmount { get; set; }

    /// <summary>
    /// 本币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    [SugarColumn(ColumnName = "local_gross_profit_rate", ColumnDescription = "本币毛利率", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal LocalGrossProfitRate { get; set; }

    /// <summary>
    /// 原币 FOB 折本币
    /// </summary>
    [SugarColumn(ColumnName = "original_fob_local_amount", ColumnDescription = "原币FOB(本币)", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal OriginalFobLocalAmount { get; set; }

    /// <summary>
    /// 原币毛利额
    /// </summary>
    [SugarColumn(ColumnName = "original_gross_profit_amount", ColumnDescription = "原币毛利额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal OriginalGrossProfitAmount { get; set; }

    /// <summary>
    /// 原币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    [SugarColumn(ColumnName = "original_gross_profit_rate", ColumnDescription = "原币毛利率", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal OriginalGrossProfitRate { get; set; }

    /// <summary>
    /// 本币与原币毛利额合计
    /// </summary>
    [SugarColumn(ColumnName = "combined_gross_profit_amount", ColumnDescription = "本币+原币毛利额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal CombinedGrossProfitAmount { get; set; }

    /// <summary>
    /// 本币与原币毛利率（百分数；12.50000 表示 12.5%）
    /// </summary>
    [SugarColumn(ColumnName = "combined_gross_profit_rate", ColumnDescription = "本币+原币毛利率", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal CombinedGrossProfitRate { get; set; }

    /// <summary>
    /// 前回毛利额
    /// </summary>
    [SugarColumn(ColumnName = "previous_gross_profit_amount", ColumnDescription = "前回毛利额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal PreviousGrossProfitAmount { get; set; }

    /// <summary>
    /// 环比增减（本币+原币毛利额相对前回毛利额）
    /// </summary>
    [SugarColumn(ColumnName = "period_change_amount", ColumnDescription = "环比增减", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal PeriodChangeAmount { get; set; }

    /// <summary>
    /// BOM 成本
    /// </summary>
    [SugarColumn(ColumnName = "bom_cost", ColumnDescription = "BOM成本", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal BomCost { get; set; }

    /// <summary>
    /// 本月 FC 台数（预测台数）
    /// </summary>
    [SugarColumn(ColumnName = "current_month_fc_quantity", ColumnDescription = "本月FC台数", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal CurrentMonthFcQuantity { get; set; }

    /// <summary>
    /// 剩余 FC 台数（预测台数）
    /// </summary>
    [SugarColumn(ColumnName = "remaining_fc_quantity", ColumnDescription = "剩余FC台数", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal RemainingFcQuantity { get; set; }
}
