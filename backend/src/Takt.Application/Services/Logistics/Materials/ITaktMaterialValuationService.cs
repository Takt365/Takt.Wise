// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Materials
// 文件名称：ITaktMaterialValuationService.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Cursor AI)
// 功能描述：物料评估应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Materials;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Materials;

/// <summary>
/// 物料评估应用服务接口
/// </summary>
public interface ITaktMaterialValuationService
{
    /// <summary>
    /// 获取物料评估列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktMaterialValuationDto>> GetMaterialValuationListAsync(TaktMaterialValuationQueryDto queryDto);

    /// <summary>
    /// 根据ID获取物料评估
    /// </summary>
    /// <param name="id">物料评估ID</param>
    /// <returns>DTO</returns>
    Task<TaktMaterialValuationDto?> GetMaterialValuationByIdAsync(long id);

    /// <summary>
    /// 获取物料评估选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetMaterialValuationOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建物料评估
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktMaterialValuationDto> CreateMaterialValuationAsync(TaktMaterialValuationCreateDto dto);

    /// <summary>
    /// 更新物料评估
    /// </summary>
    /// <param name="id">物料评估ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktMaterialValuationDto> UpdateMaterialValuationAsync(long id, TaktMaterialValuationUpdateDto dto);

    /// <summary>
    /// 删除物料评估
    /// </summary>
    /// <param name="id">物料评估ID</param>
    /// <returns>任务</returns>
    Task DeleteMaterialValuationByIdAsync(long id);

    /// <summary>
    /// 批量删除物料评估
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteMaterialValuationBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetMaterialValuationTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入物料评估
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportMaterialValuationAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出物料评估
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportMaterialValuationAsync(TaktMaterialValuationQueryDto? query = null, string? sheetName = null, string? fileName = null);

    // ========================================
    // 扩展方法（保留）
    // ========================================

    /// <summary>
    /// 获取在库金额统计（数据看板；按会计期间汇总总价值，并按评估类别分项）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>在库金额统计</returns>
    Task<TaktMaterialMovingPriceStatDto> GetMaterialValuationStatAsync(TaktMaterialMovingPriceStatQueryDto queryDto);

}
