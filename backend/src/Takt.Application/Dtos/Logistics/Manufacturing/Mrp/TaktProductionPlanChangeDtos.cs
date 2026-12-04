// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Mrp
// 文件名称：TaktProductionPlanChangeDtos.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：生产计划变更履历 DTO（调整、插单、移除与分页查询）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Mrp;

/// <summary>
/// 调整已有生产计划明细（不直接改数量和日期；审批通过后回写并升版本）
/// </summary>
public class TaktProductionPlanChangeCreateDto
{
    /// <summary>
    /// 生产计划明细 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ProductionPlanLineId { get; set; }

    /// <summary>
    /// 变更后数量
    /// </summary>
    public decimal PlanQuantity { get; set; }

    /// <summary>
    /// 变更后计划开工日期
    /// </summary>
    public DateTime? PlannedStartDate { get; set; }

    /// <summary>
    /// 变更后计划完工日期
    /// </summary>
    public DateTime? PlannedEndDate { get; set; }

    /// <summary>
    /// 变更理由
    /// </summary>
    [Required(ErrorMessage = "变更理由不能为空")]
    public string ChangeReason { get; set; } = string.Empty;

    /// <summary>
    /// 可能影响
    /// </summary>
    [Required(ErrorMessage = "可能影响不能为空")]
    public string ImpactDescription { get; set; } = string.Empty;
}

/// <summary>
/// 生产计划插单（审批通过后才新增明细并升版本）
/// </summary>
public class TaktProductionPlanInsertCreateDto
{
    /// <summary>
    /// 生产计划 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ProductionPlanHeaderId { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    [Required(ErrorMessage = "物料编码不能为空")]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述
    /// </summary>
    [Required(ErrorMessage = "物料描述不能为空")]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 计划数量
    /// </summary>
    public decimal PlanQuantity { get; set; }

    /// <summary>
    /// 计划开工日期
    /// </summary>
    public DateTime? PlannedStartDate { get; set; }

    /// <summary>
    /// 计划完工日期
    /// </summary>
    public DateTime? PlannedEndDate { get; set; }

    /// <summary>
    /// 变更理由
    /// </summary>
    [Required(ErrorMessage = "变更理由不能为空")]
    public string ChangeReason { get; set; } = string.Empty;

    /// <summary>
    /// 可能影响
    /// </summary>
    [Required(ErrorMessage = "可能影响不能为空")]
    public string ImpactDescription { get; set; } = string.Empty;
}

/// <summary>
/// 移除生产计划明细（审批通过后才作废并升版本）
/// </summary>
public class TaktProductionPlanRemoveCreateDto
{
    /// <summary>
    /// 生产计划明细 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ProductionPlanLineId { get; set; }

    /// <summary>
    /// 变更理由
    /// </summary>
    [Required(ErrorMessage = "变更理由不能为空")]
    public string ChangeReason { get; set; } = string.Empty;

    /// <summary>
    /// 可能影响
    /// </summary>
    [Required(ErrorMessage = "可能影响不能为空")]
    public string ImpactDescription { get; set; } = string.Empty;
}

/// <summary>
/// 生产计划变更履历
/// </summary>
public class TaktProductionPlanChangeDto
{
    /// <summary>
    /// 主键
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long Id { get; set; }

    /// <summary>
    /// 生产计划 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ProductionPlanHeaderId { get; set; }

    /// <summary>
    /// 生产计划明细 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ProductionPlanLineId { get; set; }

    /// <summary>
    /// 生产计划编码
    /// </summary>
    public string ProductionPlanCode { get; set; } = string.Empty;

    /// <summary>
    /// 变更类型（1=调整 2=插单 3=移除）
    /// </summary>
    public int ChangeKind { get; set; }

    /// <summary>
    /// 变更前版本号
    /// </summary>
    public int PreviousVersionNo { get; set; }

    /// <summary>
    /// 变更后版本号
    /// </summary>
    public int PlanVersionNo { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 变更前数量
    /// </summary>
    public decimal PreviousQuantity { get; set; }

    /// <summary>
    /// 变更后数量
    /// </summary>
    public decimal PlanQuantity { get; set; }

    /// <summary>
    /// 数量增减
    /// </summary>
    public decimal PlanQuantityDelta { get; set; }

    /// <summary>
    /// 变更后计划开工日期
    /// </summary>
    public DateTime? PlannedStartDate { get; set; }

    /// <summary>
    /// 变更后计划完工日期
    /// </summary>
    public DateTime? PlannedEndDate { get; set; }

    /// <summary>
    /// 变更理由
    /// </summary>
    public string ChangeReason { get; set; } = string.Empty;

    /// <summary>
    /// 可能影响
    /// </summary>
    public string ImpactDescription { get; set; } = string.Empty;

    /// <summary>
    /// 变更人 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ChangedBy { get; set; }

    /// <summary>
    /// 变更人姓名
    /// </summary>
    public string ChangedByName { get; set; } = string.Empty;

    /// <summary>
    /// 审批状态（字典 sys_approval_status；0=待审批 1=审批中 2=已通过 3=已驳回 4=已撤回 5=已终止）
    /// </summary>
    public int ApprovalStatus { get; set; }

    /// <summary>
    /// 流程实例 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? FlowInstanceId { get; set; }
}

/// <summary>
/// 生产计划变更履历查询
/// </summary>
public class TaktProductionPlanChangeQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 生产计划 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ProductionPlanHeaderId { get; set; }

    /// <summary>
    /// 生产计划明细 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ProductionPlanLineId { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    public string? MaterialCode { get; set; }
}
