// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Accounting.Financial
// 文件名称：TaktInventoryProvisionHeader.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：存货跌价准备计提单据主表（A/B/C+库龄/NRV 准备汇总；IAS 2 计量基础；含明细 Lines）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Accounting.Financial;

/// <summary>
/// 存货跌价准备计提单据主表（国际通用 IAS 2 Inventories / 中国 CAS《企业会计准则第1号——存货》：
/// 资产负债表日按成本与可变现净值孰低计量；成本高于可变现净值时计提跌价准备；
/// IFRS/CAS 允许在原计提范围内转回；审批态与 ApprovalStatus 对齐）
/// </summary>
[SugarTable("takt_accounting_financial_inventory_provision_header", "存货跌价准备表")]
[SugarIndex("ix_inventory_provision_header_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_inventory_provision_header_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_inventory_provision_header_code_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(InventoryProvisionCode), OrderByType.Asc, true)]
[SugarIndex("ix_inventory_provision_header_period", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PeriodCode), OrderByType.Desc, false)]
[SugarIndex("ix_inventory_provision_header_status", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(InventoryProvisionStatus), OrderByType.Asc, false)]
[SugarIndex("ix_inventory_provision_header_flow_instance", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(FlowInstanceId), OrderByType.Asc, false)]
public class TaktInventoryProvisionHeader : TaktApprovalEntityBase
{
    /// <summary>
    /// 跌价准备编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 生成并展示，非手输；单据类型菜单：存货跌价准备）
    /// </summary>
    [SugarColumn(ColumnName = "inventory_provision_code", ColumnDescription = "跌价准备编码", ColumnDataType = "varchar", Length = 40, IsNullable = false)]
    public string InventoryProvisionCode { get; set; } = string.Empty;

    /// <summary>
    /// 跌价准备标题
    /// </summary>
    [SugarColumn(ColumnName = "inventory_provision_title", ColumnDescription = "跌价准备标题", ColumnDataType = "nvarchar", Length = 200, IsNullable = false)]
    public string InventoryProvisionTitle { get; set; } = string.Empty;

    /// <summary>
    /// 会计期间（YYYY-MM；Length=7；资产负债表日所属期间）
    /// </summary>
    [SugarColumn(ColumnName = "period_code", ColumnDescription = "会计期间", ColumnDataType = "varchar", Length = 7, IsNullable = false)]
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>
    /// 计提日期（资产负债表日 / 跌价准备确认日）
    /// </summary>
    [SugarColumn(ColumnName = "provision_date", ColumnDescription = "计提日期", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime ProvisionDate { get; set; }

    /// <summary>
    /// 计量基础（字典 accounting_financial_inventory_provision_basis；1=成本与可变现净值孰低 IAS2/CAS）
    /// </summary>
    [SugarColumn(ColumnName = "measurement_basis", ColumnDescription = "计量基础", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int MeasurementBasis { get; set; } = 1;

    /// <summary>
    /// 计提范围（字典 logistics_materials_inventory_reserve_scope；1=按单个存货项目 2=按存货类别；IAS 2 优先单个项目）
    /// </summary>
    [SugarColumn(ColumnName = "provision_scope", ColumnDescription = "计提范围", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int ProvisionScope { get; set; } = 1;

    /// <summary>
    /// 币种（字典 accounting_financial_currency_code；ISO 4217）
    /// </summary>
    [SugarColumn(ColumnName = "currency_code", ColumnDescription = "币种", ColumnDataType = "varchar", Length = 3, IsNullable = false, DefaultValue = "CNY")]
    public string CurrencyCode { get; set; } = "CNY";

    /// <summary>
    /// 存货成本金额合计（明细 ExtendedCost 汇总）
    /// </summary>
    [SugarColumn(ColumnName = "total_extended_cost", ColumnDescription = "存货成本金额合计", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalExtendedCost { get; set; } = 0m;

    /// <summary>
    /// 库龄跌价准备合计（明细 AgingReserve 汇总）
    /// </summary>
    [SugarColumn(ColumnName = "total_aging_reserve", ColumnDescription = "库龄跌价准备合计", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalAgingReserve { get; set; } = 0m;

    /// <summary>
    /// 可变现净值跌价准备合计（明细 NrvReserve 汇总）
    /// </summary>
    [SugarColumn(ColumnName = "total_nrv_reserve", ColumnDescription = "可变现净值跌价准备合计", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalNrvReserve { get; set; } = 0m;

    /// <summary>
    /// 最终跌价准备合计（明细 FinalReserve 汇总）
    /// </summary>
    [SugarColumn(ColumnName = "total_final_reserve", ColumnDescription = "最终跌价准备合计", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalFinalReserve { get; set; } = 0m;

    /// <summary>
    /// 调整跌价准备合计（明细 AdjustmentsReserve 汇总）
    /// </summary>
    [SugarColumn(ColumnName = "total_adjustments_reserve", ColumnDescription = "调整跌价准备合计", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalAdjustmentsReserve { get; set; } = 0m;

    /// <summary>
    /// B类跌价准备合计（明细 BStockReserve 汇总）
    /// </summary>
    [SugarColumn(ColumnName = "total_b_stock_reserve", ColumnDescription = "B类跌价准备合计", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalBStockReserve { get; set; } = 0m;

    /// <summary>
    /// C类跌价准备合计（明细 CStockReserve 汇总）
    /// </summary>
    [SugarColumn(ColumnName = "total_c_stock_reserve", ColumnDescription = "C类跌价准备合计", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalCStockReserve { get; set; } = 0m;

    /// <summary>
    /// 跌价准备合计（明细 TotalReserve 汇总）
    /// </summary>
    [SugarColumn(ColumnName = "total_reserve", ColumnDescription = "跌价准备合计", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalReserve { get; set; } = 0m;

    /// <summary>
    /// 现有跌价准备合计（明细 CurrentReserve 汇总）
    /// </summary>
    [SugarColumn(ColumnName = "total_current_reserve", ColumnDescription = "现有跌价准备合计", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalCurrentReserve { get; set; } = 0m;

    /// <summary>
    /// 应补提跌价准备合计（明细 AddReserveRequired 汇总）
    /// </summary>
    [SugarColumn(ColumnName = "total_add_reserve_required", ColumnDescription = "应补提跌价准备合计", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal TotalAddReserveRequired { get; set; } = 0m;

    /// <summary>
    /// 跌价准备状态（字典 sys_approval_status；与 ApprovalStatus 取值一致）
    /// </summary>
    [SugarColumn(ColumnName = "inventory_provision_status", ColumnDescription = "跌价准备状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int InventoryProvisionStatus { get; set; } = 0;

    // ========================================
    // 导航属性区域
    // ========================================

    /// <summary>
    /// 存货跌价准备明细列表（主子表关系）
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktInventoryProvisionLine.InventoryProvisionHeaderId))]
    public List<TaktInventoryProvisionLine>? Lines { get; set; }
}
