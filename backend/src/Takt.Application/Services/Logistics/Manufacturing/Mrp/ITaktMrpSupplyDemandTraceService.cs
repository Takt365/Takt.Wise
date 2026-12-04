// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mrp
// 文件名称：ITaktMrpSupplyDemandTraceService.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MRP供需追溯应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Manufacturing.Mrp;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Mrp;

/// <summary>
/// MRP供需追溯应用服务接口
/// </summary>
public interface ITaktMrpSupplyDemandTraceService
{
    /// <summary>
    /// 获取MRP供需追溯列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktMrpSupplyDemandTraceDto>> GetMrpSupplyDemandTraceListAsync(TaktMrpSupplyDemandTraceQueryDto queryDto);

    /// <summary>
    /// 根据ID获取MRP供需追溯
    /// </summary>
    /// <param name="id">MRP供需追溯ID</param>
    /// <returns>DTO</returns>
    Task<TaktMrpSupplyDemandTraceDto?> GetMrpSupplyDemandTraceByIdAsync(long id);

    /// <summary>
    /// 获取MRP供需追溯选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetMrpSupplyDemandTraceOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建MRP供需追溯
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktMrpSupplyDemandTraceDto> CreateMrpSupplyDemandTraceAsync(TaktMrpSupplyDemandTraceCreateDto dto);

    /// <summary>
    /// 更新MRP供需追溯
    /// </summary>
    /// <param name="id">MRP供需追溯ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktMrpSupplyDemandTraceDto> UpdateMrpSupplyDemandTraceAsync(long id, TaktMrpSupplyDemandTraceUpdateDto dto);

    /// <summary>
    /// 删除MRP供需追溯
    /// </summary>
    /// <param name="id">MRP供需追溯ID</param>
    /// <returns>任务</returns>
    Task DeleteMrpSupplyDemandTraceByIdAsync(long id);

    /// <summary>
    /// 批量删除MRP供需追溯
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteMrpSupplyDemandTraceBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetMrpSupplyDemandTraceTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入MRP供需追溯
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportMrpSupplyDemandTraceAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出MRP供需追溯
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportMrpSupplyDemandTraceAsync(TaktMrpSupplyDemandTraceQueryDto? query = null, string? sheetName = null, string? fileName = null);

}
