// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.HumanResource.Talent
// 文件名称：ITaktStaffingRequisitionService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：用人需求应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.HumanResource.Talent;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.HumanResource.Talent;

/// <summary>
/// 用人需求应用服务接口
/// </summary>
public interface ITaktStaffingRequisitionService
{
    /// <summary>
    /// 获取用人需求列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktStaffingRequisitionDto>> GetStaffingRequisitionListAsync(TaktStaffingRequisitionQueryDto queryDto);

    /// <summary>
    /// 根据ID获取用人需求
    /// </summary>
    /// <param name="id">用人需求ID</param>
    /// <returns>DTO</returns>
    Task<TaktStaffingRequisitionDto?> GetStaffingRequisitionByIdAsync(long id);

    /// <summary>
    /// 获取用人需求选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetStaffingRequisitionOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建用人需求
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktStaffingRequisitionDto> CreateStaffingRequisitionAsync(TaktStaffingRequisitionCreateDto dto);

    /// <summary>
    /// 更新用人需求
    /// </summary>
    /// <param name="id">用人需求ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktStaffingRequisitionDto> UpdateStaffingRequisitionAsync(long id, TaktStaffingRequisitionUpdateDto dto);

    /// <summary>
    /// 删除用人需求
    /// </summary>
    /// <param name="id">用人需求ID</param>
    /// <returns>任务</returns>
    Task DeleteStaffingRequisitionByIdAsync(long id);

    /// <summary>
    /// 批量删除用人需求
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteStaffingRequisitionBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetStaffingRequisitionTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入用人需求
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportStaffingRequisitionAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出用人需求
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportStaffingRequisitionAsync(TaktStaffingRequisitionQueryDto? query = null, string? sheetName = null, string? fileName = null);

}
