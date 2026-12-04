// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsRoughCutCapacity.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS 粗能力计划（工作中心×时间桶的需求/可用分钟与负载）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Mps;

/// <summary>
/// MPS 粗能力计划（公司+工厂级；RCCP 结果行）
/// </summary>
[SugarTable("takt_logistics_manufacturing_mps_rough_cut_capacity", "MPS粗能力计划表")]
[SugarIndex("ix_mps_rough_cut_capacity_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_mps_rough_cut_capacity_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_mps_rough_cut_capacity_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(RoughCutCapacityCode), OrderByType.Asc, true)]
[SugarIndex("ix_takt_logistics_manufacturing_mps_rough_cut_capacity_mps_wc", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(MpsCode), OrderByType.Asc, nameof(WorkCenterCode), OrderByType.Asc, nameof(BucketStart), OrderByType.Asc, false)]
public class TaktMpsRoughCutCapacity : TaktCompanyEntityBase
{
    /// <summary>
    /// 粗能力编码（租户+公司+工厂内业务唯一）
    /// </summary>
    [SugarColumn(ColumnName = "rough_cut_capacity_code", ColumnDescription = "粗能力编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string RoughCutCapacityCode { get; set; } = string.Empty;

    /// <summary>
    /// MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）
    /// </summary>
    [SugarColumn(ColumnName = "mps_code", ColumnDescription = "MPS编码", ColumnDataType = "nvarchar", Length = 20, IsNullable = false)]
    public string MpsCode { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心编码（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）
    /// </summary>
    [SugarColumn(ColumnName = "work_center_code", ColumnDescription = "工作中心编码", ColumnDataType = "nvarchar", Length = 10, IsNullable = false)]
    public string WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 时间桶开始
    /// </summary>
    [SugarColumn(ColumnName = "bucket_start", ColumnDescription = "时间桶开始", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime BucketStart { get; set; }

    /// <summary>
    /// 时间桶结束
    /// </summary>
    [SugarColumn(ColumnName = "bucket_end", ColumnDescription = "时间桶结束", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime BucketEnd { get; set; }

    /// <summary>
    /// 需求分钟
    /// </summary>
    [SugarColumn(ColumnName = "required_minutes", ColumnDescription = "需求分钟", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal RequiredMinutes { get; set; } = 0;

    /// <summary>
    /// 可用分钟
    /// </summary>
    [SugarColumn(ColumnName = "available_minutes", ColumnDescription = "可用分钟", ColumnDataType = "decimal", Length = 18, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal AvailableMinutes { get; set; } = 0;

    /// <summary>
    /// 负载率百分比（需求/可用×100）
    /// </summary>
    [SugarColumn(ColumnName = "load_percent", ColumnDescription = "负载率百分比", ColumnDataType = "decimal", Length = 10, DecimalDigits = 2, IsNullable = false, DefaultValue = "0")]
    public decimal LoadPercent { get; set; } = 0;

    /// <summary>
    /// 是否过载（字典 sys_yes_no；0=否 1=是）
    /// </summary>
    [SugarColumn(ColumnName = "is_overload", ColumnDescription = "是否过载", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsOverload { get; set; } = 0;

    /// <summary>
    /// 状态（字典 sys_normal_disable；0=禁用 1=启用）
    /// </summary>
    [SugarColumn(ColumnName = "rough_cut_capacity_status", ColumnDescription = "状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int RoughCutCapacityStatus { get; set; } = 1;
}
