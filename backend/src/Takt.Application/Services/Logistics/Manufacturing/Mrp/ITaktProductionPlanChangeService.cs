// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mrp
// 文件名称：ITaktProductionPlanChangeService.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：生产计划变更履历应用服务接口
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Manufacturing.Mrp;
using Takt.Domain.Entities.Logistics.Manufacturing.Mrp;
using Takt.Shared.Models;

namespace Takt.Application.Services.Logistics.Manufacturing.Mrp;

/// <summary>
/// 生产计划变更履历
/// </summary>
public interface ITaktProductionPlanChangeService
{
    /// <summary>
    /// 分页查询变更履历
    /// </summary>
    /// <param name="queryDto">查询条件</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktProductionPlanChangeDto>> GetProductionPlanChangeListAsync(TaktProductionPlanChangeQueryDto queryDto);

    /// <summary>
    /// 提交数量或日期调整并发起审批
    /// </summary>
    /// <param name="dto">变更内容</param>
    /// <returns>履历</returns>
    Task<TaktProductionPlanChangeDto> CreateProductionPlanChangeAsync(TaktProductionPlanChangeCreateDto dto);

    /// <summary>
    /// 提交插单并发起审批。通过前不新增明细。
    /// </summary>
    /// <param name="dto">插单内容</param>
    /// <returns>履历</returns>
    Task<TaktProductionPlanChangeDto> CreateProductionPlanInsertAsync(TaktProductionPlanInsertCreateDto dto);

    /// <summary>
    /// 提交移除并发起审批。通过前不作废明细。
    /// </summary>
    /// <param name="dto">移除内容</param>
    /// <returns>履历</returns>
    Task<TaktProductionPlanChangeDto> CreateProductionPlanRemoveAsync(TaktProductionPlanRemoveCreateDto dto);

    /// <summary>
    /// 明细第一次保存时写入已通过的基准履历
    /// </summary>
    /// <param name="line">已持久化的明细</param>
    /// <returns>任务</returns>
    Task RecordProductionPlanBaselineAsync(TaktProductionPlanLine line);
}
