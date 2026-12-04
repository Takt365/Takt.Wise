// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Accounting.Controlling
// 文件名称：TaktMaterialCost.cs
// 创建时间：2026-12-03
// 创建人：Takt365(Cursor AI)
// 功能描述：材料费表（按工厂、会计期间、客户、利润中心、机种、物料保存交易数量、交易金额、单位BOM成本与总材料费）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Accounting.Controlling;

/// <summary>
/// 材料费表
/// 一行对应一个工厂、一个会计期间、一个客户、一个利润中心、一个机种、一个物料。金额由业务计算后写入。
/// 材料费比率 = 总材料费 ÷ 交易金额（交易金额为 0 时取 0）。
/// </summary>
[SugarTable("takt_accounting_controlling_material_cost", "材料费表")]
[SugarIndex("ix_takt_accounting_controlling_material_cost_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_takt_accounting_controlling_material_cost_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_accounting_controlling_material_cost_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(PeriodCode), OrderByType.Asc, nameof(CustomerCode), OrderByType.Asc, nameof(ProfitCenterCode), OrderByType.Asc, nameof(ModelCode), OrderByType.Asc, nameof(MaterialCode), OrderByType.Asc, true)]
[SugarIndex("ix_takt_accounting_controlling_material_cost_model", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PeriodCode), OrderByType.Asc, nameof(ModelCode), OrderByType.Asc, false)]
public class TaktMaterialCost : TaktCompanyEntityBase
{
    /// <summary>
    /// 会计期间（YYYY-MM）
    /// </summary>
    [SugarColumn(ColumnName = "period_code", ColumnDescription = "会计期间", ColumnDataType = "varchar", Length = 7, IsNullable = false)]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户编码
    /// </summary>
    [SugarColumn(ColumnName = "customer_code", ColumnDescription = "客户编码", ColumnDataType = "nvarchar", Length = 10, IsNullable = false)]
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 利润中心编码
    /// </summary>
    [SugarColumn(ColumnName = "profit_center_code", ColumnDescription = "利润中心", ColumnDataType = "nvarchar", Length = 10, IsNullable = false)]
    public string ProfitCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 机种编码
    /// </summary>
    [SugarColumn(ColumnName = "model_code", ColumnDescription = "机种编码", ColumnDataType = "nvarchar", Length = 40, IsNullable = false)]
    public string ModelCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码（本厂物料编码）
    /// </summary>
    [SugarColumn(ColumnName = "material_code", ColumnDescription = "物料编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述（冗余：按 MaterialCode、PlantCode 取 TaktMaterialPlant.MaterialDescription 联动）
    /// </summary>
    [SugarColumn(ColumnName = "material_description", ColumnDescription = "物料描述", ColumnDataType = "nvarchar", Length = 40, IsNullable = false, DefaultValue = "")]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 物料类型（字典 logistics_materials_material_type；DictValue=ROH/HALB 等；默认 ROH）
    /// </summary>
    [SugarColumn(ColumnName = "material_type", ColumnDescription = "物料类型", ColumnDataType = "nvarchar", Length = 4, IsNullable = false, DefaultValue = "ROH")]
    public string MaterialType { get; set; } = "ROH";

    /// <summary>
    /// 停产状态（字典 logistics_discontinued_status；DictValue=01/Z0 等；默认 Z0=计划物料）
    /// </summary>
    [SugarColumn(ColumnName = "discontinued_status", ColumnDescription = "停产状态", ColumnDataType = "nvarchar", Length = 4, IsNullable = false, DefaultValue = "Z0")]
    public string DiscontinuedStatus { get; set; } = "Z0";

    /// <summary>
    /// 交易数量
    /// </summary>
    [SugarColumn(ColumnName = "transaction_quantity", ColumnDescription = "交易数量", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal TransactionQuantity { get; set; }

    /// <summary>
    /// 交易金额
    /// </summary>
    [SugarColumn(ColumnName = "transaction_amount", ColumnDescription = "交易金额", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal TransactionAmount { get; set; }

    /// <summary>
    /// 单位BOM成本
    /// </summary>
    [SugarColumn(ColumnName = "unit_bom_cost", ColumnDescription = "单位BOM成本", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal UnitBomCost { get; set; }

    /// <summary>
    /// 总材料费
    /// </summary>
    [SugarColumn(ColumnName = "total_material_cost", ColumnDescription = "总材料费", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal TotalMaterialCost { get; set; }

    /// <summary>
    /// 材料费比率（百分数；总材料费 ÷ 交易金额；交易金额为 0 时取 0；12.50000 表示 12.5%）
    /// </summary>
    [SugarColumn(ColumnName = "material_cost_rate", ColumnDescription = "材料费比率", ColumnDataType = "decimal", Length = 18, DecimalDigits = 5, IsNullable = false, DefaultValue = "0")]
    public decimal MaterialCostRate { get; set; }
}
