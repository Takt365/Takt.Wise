// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Routine.DocumentCenter
// 文件名称：ITaktDocumentHeaderService.cs
// 创建时间：2026-08-24
// 创建人：Takt365(Cursor AI)
// 功能描述：文管中心应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Routine.DocumentCenter;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Routine.DocumentCenter;

/// <summary>
/// 文管中心应用服务接口
/// </summary>
public interface ITaktDocumentHeaderService
{
    /// <summary>
    /// 获取文管中心列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktDocumentHeaderDto>> GetDocumentListAsync(TaktDocumentHeaderQueryDto queryDto);

    /// <summary>
    /// 根据ID获取文管中心
    /// </summary>
    /// <param name="id">文管中心ID</param>
    /// <returns>DTO</returns>
    Task<TaktDocumentHeaderDto?> GetDocumentByIdAsync(long id);

    /// <summary>
    /// 获取文管中心主选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetDocumentOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建文管中心
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktDocumentHeaderDto> CreateDocumentAsync(TaktDocumentHeaderCreateDto dto);

    /// <summary>
    /// 更新文管中心
    /// </summary>
    /// <param name="id">文管中心ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktDocumentHeaderDto> UpdateDocumentAsync(long id, TaktDocumentHeaderUpdateDto dto);

    /// <summary>
    /// 删除文管中心
    /// </summary>
    /// <param name="id">文管中心ID</param>
    /// <returns>任务</returns>
    Task DeleteDocumentByIdAsync(long id);

    /// <summary>
    /// 批量删除文管中心
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteDocumentBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 更新文管中心状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    Task<TaktDocumentHeaderDto> UpdateDocumentStatusAsync(TaktDocumentHeaderStatusDto dto);

    /// <summary>
    /// 更新文管中心排序
    /// </summary>
    /// <param name="dto">排序DTO</param>
    /// <returns>DTO</returns>
    Task<TaktDocumentHeaderDto> UpdateDocumentSortAsync(TaktDocumentHeaderSortDto dto);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetDocumentTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入文管中心
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportDocumentAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出文管中心
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportDocumentAsync(TaktDocumentHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null);

}
