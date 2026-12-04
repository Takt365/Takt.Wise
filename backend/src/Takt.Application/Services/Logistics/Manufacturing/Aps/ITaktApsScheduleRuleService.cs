// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Aps
// 文件名称：ITaktApsScheduleRuleService.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：APS排程规则应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Manufacturing.Aps;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Aps;

/// <summary>
/// APS排程规则应用服务接口
/// </summary>
public interface ITaktApsScheduleRuleService
{
    /// <summary>
    /// 获取APS排程规则列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktApsScheduleRuleDto>> GetApsScheduleRuleListAsync(TaktApsScheduleRuleQueryDto queryDto);

    /// <summary>
    /// 根据ID获取APS排程规则
    /// </summary>
    /// <param name="id">APS排程规则ID</param>
    /// <returns>DTO</returns>
    Task<TaktApsScheduleRuleDto?> GetApsScheduleRuleByIdAsync(long id);

    /// <summary>
    /// 获取APS排程规则选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetApsScheduleRuleOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建APS排程规则
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktApsScheduleRuleDto> CreateApsScheduleRuleAsync(TaktApsScheduleRuleCreateDto dto);

    /// <summary>
    /// 更新APS排程规则
    /// </summary>
    /// <param name="id">APS排程规则ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktApsScheduleRuleDto> UpdateApsScheduleRuleAsync(long id, TaktApsScheduleRuleUpdateDto dto);

    /// <summary>
    /// 删除APS排程规则
    /// </summary>
    /// <param name="id">APS排程规则ID</param>
    /// <returns>任务</returns>
    Task DeleteApsScheduleRuleByIdAsync(long id);

    /// <summary>
    /// 批量删除APS排程规则
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteApsScheduleRuleBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 更新APS排程规则状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    Task<TaktApsScheduleRuleDto> UpdateApsScheduleRuleStatusAsync(TaktApsScheduleRuleStatusDto dto);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetApsScheduleRuleTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入APS排程规则
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportApsScheduleRuleAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出APS排程规则
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportApsScheduleRuleAsync(TaktApsScheduleRuleQueryDto? query = null, string? sheetName = null, string? fileName = null);

}
