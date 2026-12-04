// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Aps
// 文件名称：ITaktApsScheduleChangeService.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：APS排程变更履历应用服务接口
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Manufacturing.Aps;
using Takt.Domain.Entities.Logistics.Manufacturing.Aps;
using Takt.Shared.Models;

namespace Takt.Application.Services.Logistics.Manufacturing.Aps;

/// <summary>
/// APS 排程变更履历
/// </summary>
public interface ITaktApsScheduleChangeService
{
    /// <summary>
    /// 分页查询变更履历
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktApsScheduleChangeDto>> GetApsScheduleChangeListAsync(TaktApsScheduleChangeQueryDto queryDto);

    /// <summary>
    /// 提交数量、时间或优先级调整并发起审批
    /// </summary>
    /// <param name="dto">变更内容</param>
    /// <returns>履历</returns>
    Task<TaktApsScheduleChangeDto> CreateApsScheduleChangeAsync(TaktApsScheduleChangeCreateDto dto);

    /// <summary>
    /// 提交插单并发起审批。紧急插单同样走本接口。通过前不新增明细。
    /// </summary>
    /// <param name="dto">插单内容</param>
    /// <returns>履历</returns>
    Task<TaktApsScheduleChangeDto> CreateApsScheduleInsertAsync(TaktApsScheduleInsertCreateDto dto);

    /// <summary>
    /// 提交移除并发起审批。通过前不作废明细。
    /// </summary>
    /// <param name="dto">移除内容</param>
    /// <returns>履历</returns>
    Task<TaktApsScheduleChangeDto> CreateApsScheduleRemoveAsync(TaktApsScheduleRemoveCreateDto dto);

    /// <summary>
    /// 明细第一次保存时写入已通过的基准履历。紧急插单不写基准。
    /// </summary>
    /// <param name="line">已持久化的明细</param>
    /// <returns>任务</returns>
    Task RecordApsScheduleBaselineAsync(TaktApsScheduleLine line);
}
