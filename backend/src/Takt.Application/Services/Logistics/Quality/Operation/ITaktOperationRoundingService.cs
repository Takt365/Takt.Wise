// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Quality.Operation
// 文件名称：ITaktOperationRoundingService.cs
// 创建时间：2026-12-02
// 创建人：Takt365(Cursor AI)
// 功能描述：品质作业舍入服务接口。合并进货检验、制程检验、出货检验的数量计算与表头回填
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Domain.Entities.Logistics.Quality.Operation;

namespace Takt.Application.Services.Logistics.Quality.Operation;

/// <summary>
/// 品质作业舍入服务。进货检验、制程检验、出货检验共用数量计算与表头回填。
/// </summary>
public interface ITaktOperationRoundingService
{
    /// <summary>
    /// 计算进货检验进货总数、总抽样数量、总合格数量、总不合格数量、总验退数量，以及明细不合格数量、验退数量。
    /// </summary>
    /// <param name="dto">明细进货数量、抽样数量、合格数量</param>
    /// <returns>计算结果</returns>
    TaktIqcOrderRoundingResultDto CalculateIqcOrderRounding(TaktIqcOrderRoundingRequestDto dto);

    /// <summary>
    /// 计算制程检验生产总数、总抽样数量、总合格数量、总不合格数量、总验退数量，以及明细不合格数量、验退数量。
    /// </summary>
    /// <param name="dto">明细生产数量、抽样数量、合格数量</param>
    /// <returns>计算结果</returns>
    TaktIpqcOrderRoundingResultDto CalculateIpqcOrderRounding(TaktIpqcOrderRoundingRequestDto dto);

    /// <summary>
    /// 计算出货检验总入库数、总抽样数量、总合格数量、总不合格数量、总验退数量，以及明细不合格数量、验退数量。
    /// </summary>
    /// <param name="dto">明细入库数量、抽样数量、合格数量</param>
    /// <returns>计算结果</returns>
    TaktFqcOrderRoundingResultDto CalculateFqcOrderRounding(TaktFqcOrderRoundingRequestDto dto);

    /// <summary>
    /// 按抽样数量与合格数量回填进货检验行的不合格数量、验退数量。不合格数量 = 抽样数量 - 合格数量；验退数量 = 不合格数量。
    /// </summary>
    /// <param name="line">进货检验行</param>
    void ApplyIqcOrderLine(TaktIqcOrderLine line);

    /// <summary>
    /// 按未作废明细回填进货总数、总抽样数量、总合格数量、总不合格数量、总验退数量。
    /// </summary>
    /// <param name="header">进货检验单</param>
    /// <param name="lines">明细，含已作废行</param>
    void ApplyIqcOrderHeader(TaktIqcOrderHeader header, IEnumerable<TaktIqcOrderLine>? lines);

    /// <summary>
    /// 按抽样数量与合格数量回填制程检验行的不合格数量、验退数量。不合格数量 = 抽样数量 - 合格数量；验退数量 = 不合格数量。
    /// </summary>
    /// <param name="line">制程检验行</param>
    void ApplyIpqcOrderLine(TaktIpqcOrderLine line);

    /// <summary>
    /// 按未作废明细回填生产总数、总抽样数量、总合格数量、总不合格数量、总验退数量。
    /// </summary>
    /// <param name="header">制程检验单</param>
    /// <param name="lines">明细，含已作废行</param>
    void ApplyIpqcOrderHeader(TaktIpqcOrderHeader header, IEnumerable<TaktIpqcOrderLine>? lines);

    /// <summary>
    /// 按抽样数量与合格数量回填出货检验行的不合格数量、验退数量。不合格数量 = 抽样数量 - 合格数量；验退数量 = 不合格数量。
    /// </summary>
    /// <param name="line">出货检验行</param>
    void ApplyFqcOrderLine(TaktFqcOrderLine line);

    /// <summary>
    /// 按未作废明细回填总入库数、总抽样数量、总合格数量、总不合格数量、总验退数量。
    /// </summary>
    /// <param name="header">出货检验单</param>
    /// <param name="lines">明细，含已作废行</param>
    void ApplyFqcOrderHeader(TaktFqcOrderHeader header, IEnumerable<TaktFqcOrderLine>? lines);
}
