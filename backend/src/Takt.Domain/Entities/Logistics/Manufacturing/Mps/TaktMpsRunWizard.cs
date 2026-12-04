// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsRunWizard.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS 运算向导会话（来源 MDS、参数/周期方案、运算结果与耗时）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Mps;

/// <summary>
/// MPS 运算向导会话（公司+工厂级；一次 MDS→MPS 运算的参数与结果快照）
/// </summary>
[SugarTable("takt_logistics_manufacturing_mps_run_wizard", "MPS运算向导表")]
[SugarIndex("ix_mps_run_wizard_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_mps_run_wizard_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mps_run_wizard_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(RunWizardCode), OrderByType.Asc, true)]
[SugarIndex("ix_takt_logistics_manufacturing_mps_run_wizard_run_at", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(RunAt), OrderByType.Desc, false)]
public class TaktMpsRunWizard : TaktCompanyEntityBase
{
    /// <summary>
    /// 运算会话编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [SugarColumn(ColumnName = "run_wizard_code", ColumnDescription = "运算会话编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string RunWizardCode { get; set; } = string.Empty;

    /// <summary>
    /// 来源 MDS 编码（选项可后续接 MasterDemandSchedule；可空草稿）
    /// </summary>
    [SugarColumn(ColumnName = "mds_code", ColumnDescription = "来源MDS编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? MdsCode { get; set; }

    /// <summary>
    /// 生成/目标 MPS 编码
    /// </summary>
    [SugarColumn(ColumnName = "mps_code", ColumnDescription = "目标MPS编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? MpsCode { get; set; }

    /// <summary>
    /// 参数编码（选项 TaktMpsParameters/options；DictValue=ParameterCode）
    /// </summary>
    [SugarColumn(ColumnName = "parameter_code", ColumnDescription = "参数编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? ParameterCode { get; set; }

    /// <summary>
    /// 周期方案编码（选项 TaktMpsPeriodSchemes/options；DictValue=PeriodSchemeCode）
    /// </summary>
    [SugarColumn(ColumnName = "period_scheme_code", ColumnDescription = "周期方案编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = true)]
    public string? PeriodSchemeCode { get; set; }

    /// <summary>
    /// 计划周期开始
    /// </summary>
    [SugarColumn(ColumnName = "plan_period_start", ColumnDescription = "计划周期开始", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? PlanPeriodStart { get; set; }

    /// <summary>
    /// 计划周期结束
    /// </summary>
    [SugarColumn(ColumnName = "plan_period_end", ColumnDescription = "计划周期结束", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? PlanPeriodEnd { get; set; }

    /// <summary>
    /// 运算时间
    /// </summary>
    [SugarColumn(ColumnName = "run_at", ColumnDescription = "运算时间", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime RunAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 耗时毫秒
    /// </summary>
    [SugarColumn(ColumnName = "elapsed_ms", ColumnDescription = "耗时毫秒", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 结果状态（0=草稿 1=运算中 2=成功 3=失败）
    /// </summary>
    [SugarColumn(ColumnName = "result_status", ColumnDescription = "结果状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ResultStatus { get; set; } = 0;

    /// <summary>
    /// 明细行数
    /// </summary>
    [SugarColumn(ColumnName = "line_count", ColumnDescription = "明细行数", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LineCount { get; set; } = 0;

    /// <summary>
    /// 错误信息（失败时）
    /// </summary>
    [SugarColumn(ColumnName = "error_message", ColumnDescription = "错误信息", ColumnDataType = "nvarchar", Length = 500, IsNullable = true)]
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// 结果说明
    /// </summary>
    [SugarColumn(ColumnName = "result_message", ColumnDescription = "结果说明", ColumnDataType = "nvarchar", Length = 200, IsNullable = true)]
    public string? ResultMessage { get; set; }

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    [SugarColumn(ColumnName = "run_wizard_status", ColumnDescription = "状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int RunWizardStatus { get; set; } = 1;
}
