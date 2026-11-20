// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Sop
// 文件名称：ITaktSopDocContentService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：SOP多语言正文应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Manufacturing.Sop;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Sop;

/// <summary>
/// SOP多语言正文应用服务接口
/// </summary>
public interface ITaktSopDocContentService
{
    /// <summary>
    /// 获取SOP多语言正文列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktSopDocContentDto>> GetSopContentListAsync(TaktSopDocContentQueryDto queryDto);

    /// <summary>
    /// 根据ID获取SOP多语言正文
    /// </summary>
    /// <param name="id">SOP多语言正文ID</param>
    /// <returns>DTO</returns>
    Task<TaktSopDocContentDto?> GetSopContentByIdAsync(long id);

    /// <summary>
    /// 获取SOP多语言正文选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetSopContentOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建SOP多语言正文
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktSopDocContentDto> CreateSopContentAsync(TaktSopDocContentCreateDto dto);

    /// <summary>
    /// 更新SOP多语言正文
    /// </summary>
    /// <param name="id">SOP多语言正文ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktSopDocContentDto> UpdateSopContentAsync(long id, TaktSopDocContentUpdateDto dto);

    /// <summary>
    /// 删除SOP多语言正文
    /// </summary>
    /// <param name="id">SOP多语言正文ID</param>
    /// <returns>任务</returns>
    Task DeleteSopContentByIdAsync(long id);

    /// <summary>
    /// 批量删除SOP多语言正文
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteSopContentBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetSopContentTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入SOP多语言正文
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportSopContentAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出SOP多语言正文
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportSopContentAsync(TaktSopDocContentQueryDto? query = null, string? sheetName = null, string? fileName = null);

}
