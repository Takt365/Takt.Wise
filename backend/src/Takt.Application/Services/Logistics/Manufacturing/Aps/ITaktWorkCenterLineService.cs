// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Aps
// 文件名称：ITaktWorkCenterLineService.cs
// 创建时间：2026-11-26
// 创建人：Takt365(Cursor AI)
// 功能描述：工作中心明细应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Manufacturing.Aps;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Aps;

/// <summary>
/// 工作中心明细应用服务接口
/// </summary>
public interface ITaktWorkCenterLineService
{
    /// <summary>
    /// 获取工作中心明细列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktWorkCenterLineDto>> GetWorkCenterLineListAsync(TaktWorkCenterLineQueryDto queryDto);

    /// <summary>
    /// 根据ID获取工作中心明细
    /// </summary>
    /// <param name="id">工作中心明细ID</param>
    /// <returns>DTO</returns>
    Task<TaktWorkCenterLineDto?> GetWorkCenterLineByIdAsync(long id);

    /// <summary>
    /// 获取工作中心资源选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetWorkCenterLineOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建工作中心明细
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktWorkCenterLineDto> CreateWorkCenterLineAsync(TaktWorkCenterLineCreateDto dto);

    /// <summary>
    /// 更新工作中心明细
    /// </summary>
    /// <param name="id">工作中心明细ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktWorkCenterLineDto> UpdateWorkCenterLineAsync(long id, TaktWorkCenterLineUpdateDto dto);

    /// <summary>
    /// 删除工作中心明细
    /// </summary>
    /// <param name="id">工作中心明细ID</param>
    /// <returns>任务</returns>
    Task DeleteWorkCenterLineByIdAsync(long id);

    /// <summary>
    /// 批量删除工作中心明细
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteWorkCenterLineBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 更新工作中心明细状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    Task<TaktWorkCenterLineDto> UpdateWorkCenterLineStatusAsync(TaktWorkCenterLineStatusDto dto);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetWorkCenterLineTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入工作中心明细
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportWorkCenterLineAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出工作中心明细
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportWorkCenterLineAsync(TaktWorkCenterLineQueryDto? query = null, string? sheetName = null, string? fileName = null);

}
