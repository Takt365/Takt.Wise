// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mds
// 文件名称：ITaktSalesForecastChangeService.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：销售预测变更履历应用服务接口
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Manufacturing.Mds;
using Takt.Domain.Entities.Logistics.Manufacturing.Mds;
using Takt.Shared.Models;

namespace Takt.Application.Services.Logistics.Manufacturing.Mds;

/// <summary>
/// 销售预测变更履历
/// </summary>
public interface ITaktSalesForecastChangeService
{
    /// <summary>
    /// 分页查询变更履历
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktSalesForecastChangeDto>> GetSalesForecastChangeListAsync(TaktSalesForecastChangeQueryDto queryDto);

    /// <summary>
    /// 提交数量变更并发起审批。通过前不改明细数量。
    /// </summary>
    /// <param name="dto">变更内容</param>
    /// <returns>履历</returns>
    Task<TaktSalesForecastChangeDto> CreateSalesForecastChangeAsync(TaktSalesForecastChangeCreateDto dto);

    /// <summary>
    /// 明细第一次保存时写入已通过的基准履历（数量即当时录入值）
    /// </summary>
    /// <param name="line">已持久化的明细</param>
    /// <returns>任务</returns>
    Task RecordSalesForecastBaselineAsync(TaktSalesForecastLine line);
}
