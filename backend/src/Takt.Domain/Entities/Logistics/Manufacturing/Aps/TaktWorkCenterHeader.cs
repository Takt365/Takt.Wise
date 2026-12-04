// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Domain.Entities.Logistics.Manufacturing.Aps
// 文件名称：TaktWorkCenterHeader.cs
// 创建时间：2026-06-22
// 创建人：Takt365(Cursor AI)
// 功能描述：工作中心主数据，APS 排程资源组织单元；产能日历复用 HR TaktCalendar（RelatedPlant）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Domain.Entities;

namespace Takt.Domain.Entities.Logistics.Manufacturing.Aps;

/// <summary>
/// 工作中心（WC；PlantCode 对齐 TaktCalendar.RelatedPlant）
/// </summary>
[SugarTable("takt_logistics_manufacturing_aps_work_center_header", "工作中心表")]
[SugarIndex("ix_work_center_header_tenant", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, false)]
[SugarIndex("ix_work_center_header_is_deleted", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(IsDeleted), OrderByType.Asc, false)]
[SugarIndex("ix_takt_logistics_manufacturing_aps_work_center_header_unique", nameof(TenantCode), OrderByType.Asc, nameof(CompanyCode), OrderByType.Asc, nameof(PlantCode), OrderByType.Asc, nameof(WorkCenterCode), OrderByType.Asc, true)]
public class TaktWorkCenterHeader : TaktCompanyEntityBase
{
    /// <summary>
    /// 工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）
    /// </summary>
    [SugarColumn(ColumnName = "work_center_code", ColumnDescription = "工作中心编码", ColumnDataType = "nvarchar", Length = 10, IsNullable = false)]
    public string WorkCenterCode { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心描述
    /// </summary>
    [SugarColumn(ColumnName = "work_center_description", ColumnDescription = "工作中心描述", ColumnDataType = "nvarchar", Length = 70, IsNullable = false)]
    public string WorkCenterDescription { get; set; } = string.Empty;

    /// <summary>
    /// 工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；默认 0003=工时；0001=机器 0002=机器组 0003=工时 0004=工时组 0005=工厂维护 0006=项目管理 0007=生产线 0008=加工单位 0009=人员资源 0010=生产线 0011=地区 0012=站 0014=存储资源 0015=处理单位/存储资源）
    /// </summary>
    [SugarColumn(ColumnName = "work_center_category", ColumnDescription = "工作中心类别", ColumnDataType = "varchar", Length = 4, IsNullable = false, DefaultValue = "0003")]
    public string WorkCenterCategory { get; set; } = "0003";

    /// <summary>
    /// 用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）
    /// </summary>
    [SugarColumn(ColumnName = "usage_category", ColumnDescription = "用途类别", ColumnDataType = "varchar", Length = 3, IsNullable = false, DefaultValue = "009")]
    public string UsageCategory { get; set; } = "009";

    /// <summary>
    /// 有效起始日
    /// </summary>
    [SugarColumn(ColumnName = "valid_from", ColumnDescription = "有效起始日", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime ValidFrom { get; set; } = DateTime.Today;

    /// <summary>
    /// 有效截止日
    /// </summary>
    [SugarColumn(ColumnName = "valid_to", ColumnDescription = "有效截止日", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime ValidTo { get; set; } = new DateTime(9999, 12, 31, 23, 59, 59);

    /// <summary>
    /// 状态（字典 sys_normal_disable；1=启用，0=禁用）
    /// </summary>
    [SugarColumn(ColumnName = "work_center_status", ColumnDescription = "工作中心状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int WorkCenterStatus { get; set; } = 1;

    /// <summary>
    /// 工作中心明细列表
    /// </summary>
    [Navigate(NavigateType.OneToMany, nameof(TaktWorkCenterLine.WorkCenterHeaderId))]
    public List<TaktWorkCenterLine>? Lines { get; set; }
}
