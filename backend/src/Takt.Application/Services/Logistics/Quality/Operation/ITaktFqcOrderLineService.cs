// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Quality.Operation
// 文件名称：ITaktFqcOrderLineService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：出货检验单明细应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Quality.Operation;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Quality.Operation;

/// <summary>
/// 出货检验单明细应用服务接口
/// </summary>
public interface ITaktFqcOrderLineService
{
    /// <summary>
    /// 获取出货检验单明细列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktFqcOrderLineDto>> GetFqcOrderLineListAsync(TaktFqcOrderLineQueryDto queryDto);

    /// <summary>
    /// 根据ID获取出货检验单明细
    /// </summary>
    /// <param name="id">出货检验单明细ID</param>
    /// <returns>DTO</returns>
    Task<TaktFqcOrderLineDto?> GetFqcOrderLineByIdAsync(long id);

    /// <summary>
    /// 获取出货检验单明细选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetFqcOrderLineOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建出货检验单明细
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktFqcOrderLineDto> CreateFqcOrderLineAsync(TaktFqcOrderLineCreateDto dto);

    /// <summary>
    /// 更新出货检验单明细
    /// </summary>
    /// <param name="id">出货检验单明细ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktFqcOrderLineDto> UpdateFqcOrderLineAsync(long id, TaktFqcOrderLineUpdateDto dto);

    /// <summary>
    /// 删除出货检验单明细
    /// </summary>
    /// <param name="id">出货检验单明细ID</param>
    /// <returns>任务</returns>
    Task DeleteFqcOrderLineByIdAsync(long id);

    /// <summary>
    /// 批量删除出货检验单明细
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteFqcOrderLineBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 更新出货检验单明细状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    Task<TaktFqcOrderLineDto> UpdateFqcOrderLineStatusAsync(TaktFqcOrderLineStatusDto dto);

    /// <summary>
    /// 更新出货检验单明细作废状态
    /// </summary>
    /// <param name="dto">作废DTO</param>
    /// <returns>DTO</returns>
    Task<TaktFqcOrderLineDto> UpdateFqcOrderLineObsoleteAsync(TaktFqcOrderLineObsoleteDto dto);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetFqcOrderLineTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入出货检验单明细
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportFqcOrderLineAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出出货检验单明细
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportFqcOrderLineAsync(TaktFqcOrderLineQueryDto? query = null, string? sheetName = null, string? fileName = null);

}
