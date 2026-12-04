// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastChangeDtos.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：销售预测变更履历 DTO（提交审批与分页查询）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;

namespace Takt.Application.Dtos.Logistics.Manufacturing.Mds;

/// <summary>
/// 提交销售预测数量变更（不直接改明细；审批通过后回写）
/// </summary>
public class TaktSalesForecastChangeCreateDto
{
    /// <summary>
    /// 销售预测明细 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastLineId { get; set; }

    /// <summary>
    /// 变更后计划版本（三位以内，须与主表当前版本不同）
    /// </summary>
    [Required(ErrorMessage = "变更后计划版本不能为空")]
    public string PlanVersionCode { get; set; } = string.Empty;

    /// <summary>
    /// 变更后数量
    /// </summary>
    public decimal PlanQuantity { get; set; }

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
/// 销售预测变更履历
/// </summary>
public class TaktSalesForecastChangeDto
{
    /// <summary>
    /// 主键
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long Id { get; set; }

    /// <summary>
    /// 销售预测主表 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastHeaderId { get; set; }

    /// <summary>
    /// 销售预测明细 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long SalesForecastLineId { get; set; }

    /// <summary>
    /// 销售预测编码
    /// </summary>
    public string SalesForecastCode { get; set; } = string.Empty;

    /// <summary>
    /// 变更前计划版本
    /// </summary>
    public string PreviousPlanVersionCode { get; set; } = string.Empty;

    /// <summary>
    /// 变更后计划版本
    /// </summary>
    public string PlanVersionCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码
    /// </summary>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述
    /// </summary>
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 变更版本
    /// </summary>
    public int ChangeVersion { get; set; }

    /// <summary>
    /// 变更前数量
    /// </summary>
    public decimal PreviousQuantity { get; set; }

    /// <summary>
    /// 变更后数量
    /// </summary>
    public decimal PlanQuantity { get; set; }

    /// <summary>
    /// 预测增减
    /// </summary>
    public decimal PlanQuantityDelta { get; set; }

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
/// 销售预测变更履历查询
/// </summary>
public class TaktSalesForecastChangeQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 销售预测主表 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SalesForecastHeaderId { get; set; }

    /// <summary>
    /// 销售预测明细 ID
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    public long? SalesForecastLineId { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    public string? MaterialCode { get; set; }
}
