// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Controlling
// 文件名称：ITaktMaterialCostService.cs
// 创建时间：2026-12-03
// 创建人：Takt365(Cursor AI)
// 功能描述：材料费应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Accounting.Controlling;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Accounting.Controlling;

/// <summary>
/// 材料费应用服务接口
/// </summary>
public interface ITaktMaterialCostService
{
    /// <summary>
    /// 获取材料费列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktMaterialCostDto>> GetMaterialCostListAsync(TaktMaterialCostQueryDto queryDto);

    /// <summary>
    /// 根据ID获取材料费
    /// </summary>
    /// <param name="id">材料费ID</param>
    /// <returns>DTO</returns>
    Task<TaktMaterialCostDto?> GetMaterialCostByIdAsync(long id);

    /// <summary>
    /// 获取材料费选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetMaterialCostOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建材料费
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktMaterialCostDto> CreateMaterialCostAsync(TaktMaterialCostCreateDto dto);

    /// <summary>
    /// 更新材料费
    /// </summary>
    /// <param name="id">材料费ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktMaterialCostDto> UpdateMaterialCostAsync(long id, TaktMaterialCostUpdateDto dto);

    /// <summary>
    /// 删除材料费
    /// </summary>
    /// <param name="id">材料费ID</param>
    /// <returns>任务</returns>
    Task DeleteMaterialCostByIdAsync(long id);

    /// <summary>
    /// 批量删除材料费
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteMaterialCostBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetMaterialCostTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入材料费
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportMaterialCostAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出材料费（客户利润中心机种、客户利润中心机种物料、总表）
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">保留参数；工作表名固定为三张汇总表</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportMaterialCostAsync(TaktMaterialCostQueryDto? query = null, string? sheetName = null, string? fileName = null);

}
