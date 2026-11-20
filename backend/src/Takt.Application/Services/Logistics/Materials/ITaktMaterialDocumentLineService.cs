// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Materials
// 文件名称：ITaktMaterialDocumentLineService.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：物料凭证行项目应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Materials;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Materials;

/// <summary>
/// 物料凭证行项目应用服务接口
/// </summary>
public interface ITaktMaterialDocumentLineService
{
    /// <summary>
    /// 获取物料凭证行项目列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktMaterialDocumentLineDto>> GetMaterialDocumentLineListAsync(TaktMaterialDocumentLineQueryDto queryDto);

    /// <summary>
    /// 根据ID获取物料凭证行项目
    /// </summary>
    /// <param name="id">物料凭证行项目ID</param>
    /// <returns>DTO</returns>
    Task<TaktMaterialDocumentLineDto?> GetMaterialDocumentLineByIdAsync(long id);

    /// <summary>
    /// 获取物料凭证明细选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetMaterialDocumentLineOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建物料凭证行项目
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktMaterialDocumentLineDto> CreateMaterialDocumentLineAsync(TaktMaterialDocumentLineCreateDto dto);

    /// <summary>
    /// 更新物料凭证行项目
    /// </summary>
    /// <param name="id">物料凭证行项目ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktMaterialDocumentLineDto> UpdateMaterialDocumentLineAsync(long id, TaktMaterialDocumentLineUpdateDto dto);

    /// <summary>
    /// 删除物料凭证行项目
    /// </summary>
    /// <param name="id">物料凭证行项目ID</param>
    /// <returns>任务</returns>
    Task DeleteMaterialDocumentLineByIdAsync(long id);

    /// <summary>
    /// 批量删除物料凭证行项目
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeleteMaterialDocumentLineBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 更新物料凭证行项目作废状态
    /// </summary>
    /// <param name="dto">作废DTO</param>
    /// <returns>DTO</returns>
    Task<TaktMaterialDocumentLineDto> UpdateMaterialDocumentLineObsoleteAsync(TaktMaterialDocumentLineObsoleteDto dto);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetMaterialDocumentLineTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入物料凭证行项目
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportMaterialDocumentLineAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出物料凭证行项目
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportMaterialDocumentLineAsync(TaktMaterialDocumentLineQueryDto? query = null, string? sheetName = null, string? fileName = null);

}
