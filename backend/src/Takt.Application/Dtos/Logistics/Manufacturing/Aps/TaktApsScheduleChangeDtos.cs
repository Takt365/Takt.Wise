// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Aps
// 文件名称：TaktApsScheduleChangeDtos.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：APS排程变更履历 DTO（调整、插单、移除与分页查询）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Aps;

/// <summary>
/// 调整已有排程明细（不直接改数量、时间和优先级；审批通过后回写并升版本）
/// </summary>
public class TaktApsScheduleChangeCreateDto
{
    /// <summary>
    /// APS 排程明细 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsScheduleLineId { get; set; }

    /// <summary>
    /// 变更后数量
    /// </summary>
    public decimal PlanQuantity { get; set; }

    /// <summary>
    /// 变更后计划开始时间
    /// </summary>
    public DateTime PlanStartTime { get; set; }

    /// <summary>
    /// 变更后计划结束时间
    /// </summary>
    public DateTime PlanEndTime { get; set; }

    /// <summary>
    /// 变更后优先级（0=普通 1=紧急 2=特急）
    /// </summary>
    public int Priority { get; set; }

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
/// 排程插单（含紧急插单；审批通过后才新增明细并升版本）
/// </summary>
public class TaktApsScheduleInsertCreateDto
{
    /// <summary>
    /// APS 排程 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsScheduleHeaderId { get; set; }

    /// <summary>
    /// 生产工单编码
    /// </summary>
    [Required(ErrorMessage = "生产工单编码不能为空")]
    public string WorkOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品编码
    /// </summary>
    [Required(ErrorMessage = "产品编码不能为空")]
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称
    /// </summary>
    [Required(ErrorMessage = "产品名称不能为空")]
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// 工序编码
    /// </summary>
    [Required(ErrorMessage = "工序编码不能为空")]
    public string ProcessCode { get; set; } = string.Empty;

    /// <summary>
    /// 工序名称
    /// </summary>
    [Required(ErrorMessage = "工序名称不能为空")]
    public string ProcessName { get; set; } = string.Empty;

    /// <summary>
    /// 计划数量
    /// </summary>
    public decimal PlanQuantity { get; set; }

    /// <summary>
    /// 计划开始时间
    /// </summary>
    public DateTime PlanStartTime { get; set; }

    /// <summary>
    /// 计划结束时间
    /// </summary>
    public DateTime PlanEndTime { get; set; }

    /// <summary>
    /// 优先级（0=普通 1=紧急 2=特急）
    /// </summary>
    public int Priority { get; set; }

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
/// 移除排程明细（审批通过后才作废并升版本）
/// </summary>
public class TaktApsScheduleRemoveCreateDto
{
    /// <summary>
    /// APS 排程明细 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsScheduleLineId { get; set; }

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
/// APS 排程变更履历
/// </summary>
public class TaktApsScheduleChangeDto
{
    /// <summary>
    /// 主键
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long Id { get; set; }

    /// <summary>
    /// APS 排程 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsScheduleHeaderId { get; set; }

    /// <summary>
    /// APS 排程明细 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long ApsScheduleLineId { get; set; }

    /// <summary>
    /// 排程编码
    /// </summary>
    public string ApsScheduleCode { get; set; } = string.Empty;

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
    public int ScheduleVersionNo { get; set; }

    /// <summary>
    /// 生产工单编码
    /// </summary>
    public string WorkOrderCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品编码
    /// </summary>
    public string ProductCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称
    /// </summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// 工序编码
    /// </summary>
    public string ProcessCode { get; set; } = string.Empty;

    /// <summary>
    /// 工序名称
    /// </summary>
    public string ProcessName { get; set; } = string.Empty;

    /// <summary>
    /// 变更前数量
    /// </summary>
    public decimal PreviousQuantity { get; set; }

    /// <summary>
    /// 变更后数量
    /// </summary>
    public decimal PlanQuantity { get; set; }

    /// <summary>
    /// 变更后计划开始时间
    /// </summary>
    public DateTime? PlanStartTime { get; set; }

    /// <summary>
    /// 变更后计划结束时间
    /// </summary>
    public DateTime? PlanEndTime { get; set; }

    /// <summary>
    /// 变更后优先级
    /// </summary>
    public int Priority { get; set; }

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
/// APS 排程变更履历查询
/// </summary>
public class TaktApsScheduleChangeQueryDto : TaktPagedQuery
{
    /// <summary>
    /// APS 排程 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ApsScheduleHeaderId { get; set; }

    /// <summary>
    /// APS 排程明细 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? ApsScheduleLineId { get; set; }

    /// <summary>
    /// 生产工单编码
    /// </summary>
    public string? WorkOrderCode { get; set; }
}
