// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Quality.Cost
// 文件名称：ITaktQualityIncidentHeaderService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：品质事故主应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Quality.Cost;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Quality.Cost;

/// <summary>
/// 品质事故主应用服务接口
/// </summary>
public interface ITaktQualityIncidentHeaderService
{
    /// <summary>
    /// 获取品质事故主列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktQualityIncidentHeaderDto>> GetQualityIncidentHeaderListAsync(TaktQualityIncidentHeaderQueryDto queryDto);

    /// <summary>
    /// 根据ID获取品质事故主
    /// </summary>
    /// <param name="id">品质事故主ID</param>
    /// <returns>DTO</returns>
    Task<TaktQualityIncidentHeaderDto?> GetQualityIncidentHeaderByIdAsync(long id);

    /// <summary>
    /// 获取品质事故主选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetQualityIncidentHeaderOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建品质事故主
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktQualityIncidentHeaderDto> CreateQualityIncidentHeaderAsync(TaktQualityIncidentHeaderCreateDto dto);

    /// <summary>
    /// 更新品质事故主
    /// </summary>
    /// <param name="id">品质事故主ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktQualityIncidentHeaderDto> UpdateQualityIncidentHeaderAsync(long id, TaktQualityIncidentHeaderUpdateDto dto);

    /// <summary>
    /// 删除品质事故主
    /// </summary>
    /// <param name="id">品质事故主ID</param>
    /// <returns>任务</returns>
    Task DeleteQualityIncidentHeaderByIdAsync(long id);

    /// <summary>
    /// 批量删除品质事故主
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteQualityIncidentHeaderBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetQualityIncidentHeaderTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入品质事故主
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportQualityIncidentHeaderAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出品质事故主
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportQualityIncidentHeaderAsync(TaktQualityIncidentHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 获取品质事故金额统计（数据看板；按 IncidentDate 汇总 TotalScrapCost）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>品质事故金额统计</returns>
    Task<TaktQualityCostStatDto> GetQualityIncidentHeaderCostStatAsync(TaktQualityCostStatQueryDto queryDto);
}
