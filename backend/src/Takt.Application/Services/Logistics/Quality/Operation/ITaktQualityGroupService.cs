// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Quality.Operation
// 文件名称：ITaktQualityGroupService.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Cursor AI)
// 功能描述：质量组主数据应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Quality.Operation;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Quality.Operation;

/// <summary>
/// 质量组主数据应用服务接口
/// </summary>
public interface ITaktQualityGroupService
{
    /// <summary>
    /// 获取质量组主数据列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktQualityGroupDto>> GetQualityGroupListAsync(TaktQualityGroupQueryDto queryDto);

    /// <summary>
    /// 根据ID获取质量组主数据
    /// </summary>
    /// <param name="id">质量组主数据ID</param>
    /// <returns>DTO</returns>
    Task<TaktQualityGroupDto?> GetQualityGroupByIdAsync(long id);

    /// <summary>
    /// 获取质量组主数据选项列表
    /// </summary>
    /// <param name="qualityGroupCategory">质量组类别（字典 logistics_quality_group_category；为空则返回全部启用组）</param>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetQualityGroupOptionsAsync(string? plantCode = null, string? keyword = null, int? qualityGroupCategory = null);

    /// <summary>
    /// 创建质量组主数据
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktQualityGroupDto> CreateQualityGroupAsync(TaktQualityGroupCreateDto dto);

    /// <summary>
    /// 更新质量组主数据
    /// </summary>
    /// <param name="id">质量组主数据ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktQualityGroupDto> UpdateQualityGroupAsync(long id, TaktQualityGroupUpdateDto dto);

    /// <summary>
    /// 删除质量组主数据
    /// </summary>
    /// <param name="id">质量组主数据ID</param>
    /// <returns>任务</returns>
    Task DeleteQualityGroupByIdAsync(long id);

    /// <summary>
    /// 批量删除质量组主数据
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteQualityGroupBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 更新质量组主数据状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    Task<TaktQualityGroupDto> UpdateQualityGroupStatusAsync(TaktQualityGroupStatusDto dto);

    /// <summary>
    /// 更新质量组主数据内置
    /// </summary>
    /// <param name="dto">内置 DTO</param>
    /// <returns>DTO</returns>
    Task<TaktQualityGroupDto> UpdateQualityGroupBuiltInAsync(TaktQualityGroupBuiltInDto dto);

    /// <summary>
    /// 更新质量组主数据排序
    /// </summary>
    /// <param name="dto">排序DTO</param>
    /// <returns>DTO</returns>
    Task<TaktQualityGroupDto> UpdateQualityGroupSortAsync(TaktQualityGroupSortDto dto);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetQualityGroupTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入质量组主数据
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportQualityGroupAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出质量组主数据
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportQualityGroupAsync(TaktQualityGroupQueryDto? query = null, string? sheetName = null, string? fileName = null);

}
