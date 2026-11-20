// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Bom
// 文件名称：ITaktRoutingHeaderService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：工艺路线主应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Manufacturing.Bom;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Bom;

/// <summary>
/// 工艺路线主应用服务接口
/// </summary>
public interface ITaktRoutingHeaderService
{
    /// <summary>
    /// 获取工艺路线主列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktRoutingHeaderDto>> GetRoutingHeaderListAsync(TaktRoutingHeaderQueryDto queryDto);

    /// <summary>
    /// 根据ID获取工艺路线主
    /// </summary>
    /// <param name="id">工艺路线主ID</param>
    /// <returns>DTO</returns>
    Task<TaktRoutingHeaderDto?> GetRoutingHeaderByIdAsync(long id);

    /// <summary>
    /// 获取工艺路线主选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetRoutingHeaderOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建工艺路线主
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktRoutingHeaderDto> CreateRoutingHeaderAsync(TaktRoutingHeaderCreateDto dto);

    /// <summary>
    /// 更新工艺路线主
    /// </summary>
    /// <param name="id">工艺路线主ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktRoutingHeaderDto> UpdateRoutingHeaderAsync(long id, TaktRoutingHeaderUpdateDto dto);

    /// <summary>
    /// 删除工艺路线主
    /// </summary>
    /// <param name="id">工艺路线主ID</param>
    /// <returns>任务</returns>
    Task DeleteRoutingHeaderByIdAsync(long id);

    /// <summary>
    /// 批量删除工艺路线主
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteRoutingHeaderBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 更新工艺路线主状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    Task<TaktRoutingHeaderDto> UpdateRoutingStatusAsync(TaktRoutingStatusDto dto);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetRoutingHeaderTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入工艺路线主
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportRoutingHeaderAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出工艺路线主
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportRoutingHeaderAsync(TaktRoutingHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null);

}
