// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Procurement
// 文件名称：ITaktPurchaseInquiryHeaderService.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：采购询价应用服务接口
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Procurement;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Procurement;

/// <summary>
/// 采购询价应用服务接口
/// </summary>
public interface ITaktPurchaseInquiryHeaderService
{
    /// <summary>
    /// 获取采购询价列表（分页）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    Task<TaktPagedResult<TaktPurchaseInquiryHeaderDto>> GetPurchaseInquiryHeaderListAsync(TaktPurchaseInquiryHeaderQueryDto queryDto);

    /// <summary>
    /// 根据ID获取采购询价
    /// </summary>
    /// <param name="id">采购询价ID</param>
    /// <returns>DTO</returns>
    Task<TaktPurchaseInquiryHeaderDto?> GetPurchaseInquiryHeaderByIdAsync(long id);

    /// <summary>
    /// 获取采购询价选项列表（DictValue=Id，ExtValue=PurchaseInquiryCode）
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    Task<List<TaktSelectOption>> GetPurchaseInquiryHeaderOptionsAsync(string? plantCode = null, string? keyword = null);

    /// <summary>
    /// 创建采购询价
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    Task<TaktPurchaseInquiryHeaderDto> CreatePurchaseInquiryHeaderAsync(TaktPurchaseInquiryHeaderCreateDto dto);

    /// <summary>
    /// 更新采购询价
    /// </summary>
    /// <param name="id">采购询价ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    Task<TaktPurchaseInquiryHeaderDto> UpdatePurchaseInquiryHeaderAsync(long id, TaktPurchaseInquiryHeaderUpdateDto dto);

    /// <summary>
    /// 删除采购询价
    /// </summary>
    /// <param name="id">采购询价ID</param>
    /// <returns>任务</returns>
    Task DeletePurchaseInquiryHeaderByIdAsync(long id);

    /// <summary>
    /// 批量删除采购询价
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    Task DeletePurchaseInquiryHeaderBatchAsync(IEnumerable<long> ids);

    /// <summary>
    /// 更新采购询价状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    Task<TaktPurchaseInquiryHeaderDto> UpdatePurchaseInquiryHeaderStatusAsync(TaktPurchaseInquiryHeaderStatusDto dto);

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] content)> GetPurchaseInquiryHeaderTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入采购询价
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    Task<(int success, int fail, List<string> errors)> ImportPurchaseInquiryHeaderAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出采购询价
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    Task<(string fileName, byte[] fileContent)> ExportPurchaseInquiryHeaderAsync(TaktPurchaseInquiryHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null);

}
