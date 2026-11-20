// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Materials
// 文件名称：ITaktWarehouseBinLocationService.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：仓库库位应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Materials;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Materials;

/// <summary>
/// 仓库库位应用服务接口
/// </summary>
public interface ITaktWarehouseBinLocationService
{
    /// <summary>
    /// 获取仓库库位列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktWarehouseBinLocationDto>> GetWarehouseBinLocationListAsync(TaktWarehouseBinLocationQueryDto queryDto);

    /// <summary>
    /// 根据ID获取仓库库位
    /// </summary>
    /// <param name="id">仓库库位ID</param>
    /// <returns>DTO</returns>
    Task<TaktWarehouseBinLocationDto?> GetWarehouseBinLocationByIdAsync(long id);

    /// <summary>
    /// 获取仓库库位选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetWarehouseBinLocationOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建仓库库位
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktWarehouseBinLocationDto> CreateWarehouseBinLocationAsync(TaktWarehouseBinLocationCreateDto dto);

    /// <summary>
    /// 更新仓库库位
    /// </summary>
    /// <param name="id">仓库库位ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktWarehouseBinLocationDto> UpdateWarehouseBinLocationAsync(long id, TaktWarehouseBinLocationUpdateDto dto);

    /// <summary>
    /// 删除仓库库位
    /// </summary>
    /// <param name="id">仓库库位ID</param>
    /// <returns>任务</returns>
    Task DeleteWarehouseBinLocationByIdAsync(long id);

    /// <summary>
    /// 批量删除仓库库位
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteWarehouseBinLocationBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 更新仓库库位内置
    /// </summary>
    /// <param name="dto">内置 DTO</param>
    /// <returns>DTO</returns>
    Task<TaktWarehouseBinLocationDto> UpdateWarehouseBinLocationBuiltInAsync(TaktWarehouseBinLocationBuiltInDto dto);

    /// <summary>
    /// 更新仓库库位作废状态
    /// </summary>
    /// <param name="dto">作废DTO</param>
    /// <returns>DTO</returns>
    Task<TaktWarehouseBinLocationDto> UpdateWarehouseBinLocationObsoleteAsync(TaktWarehouseBinLocationObsoleteDto dto);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetWarehouseBinLocationTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入仓库库位
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportWarehouseBinLocationAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出仓库库位
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportWarehouseBinLocationAsync(TaktWarehouseBinLocationQueryDto? query = null, string? sheetName = null, string? fileName = null);

}
