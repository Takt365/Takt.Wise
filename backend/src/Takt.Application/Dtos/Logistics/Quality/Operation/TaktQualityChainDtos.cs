// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Dtos.Logistics.Quality.Operation
// 文件名称：TaktQualityChainDtos.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：品质编排 DTO（生产工单→IPQC、销售订单→FQC；最小增量）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel.DataAnnotations;

namespace Takt.Application.Dtos.Logistics.Quality.Operation;

/// <summary>
/// 生产工单生成 IPQC 请求
/// </summary>
public class TaktIpqcFromProductionOrderRequestDto
{
    /// <summary>
    /// 生产工单主键
    /// </summary>
    [JsonConverter(typeof(ValueToStringConverter))]
    [Required]
    public long ProductionOrderId { get; set; }

    /// <summary>
    /// 工序编码（可选；空则默认 0001）
    /// </summary>
    public string? ProcessCode { get; set; }

    /// <summary>
    /// 工序名称（可选；空则用工单工作中心或「制程检验」）
    /// </summary>
    public string? ProcessName { get; set; }
}

/// <summary>
/// 生产工单生成 IPQC 结果
/// </summary>
public class TaktIpqcFromProductionOrderResultDto
{
    /// <summary>
    /// IPQC 头
    /// </summary>
    public TaktIpqcOrderHeaderDto IpqcOrder { get; set; } = new();
}

/// <summary>
/// 销售订单生成 FQC 结果
/// </summary>
public class TaktFqcFromSalesOrderResultDto
{
    /// <summary>
    /// FQC 头
    /// </summary>
    public TaktFqcOrderHeaderDto FqcOrder { get; set; } = new();
}
