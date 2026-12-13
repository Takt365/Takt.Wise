// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Financial
// 文件名称：TaktPurchaseSalesInventoryService.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：进销存应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Accounting.Financial;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Accounting.Financial;

/// <summary>
/// 进销存应用服务
/// </summary>
public class TaktPurchaseSalesInventoryService : TaktServiceBase, ITaktPurchaseSalesInventoryService
{
    private readonly ITaktCompanyRepository<TaktPurchaseSalesInventory> _purchaseSalesInventoryRepository;
    private readonly ITaktSortOrderGenerator _sortOrderGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="purchaseSalesInventoryRepository">进销存仓储</param>
    /// <param name="sortOrderGenerator">排序号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktPurchaseSalesInventoryService(
        ITaktCompanyRepository<TaktPurchaseSalesInventory> purchaseSalesInventoryRepository,
        ITaktSortOrderGenerator sortOrderGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _purchaseSalesInventoryRepository = purchaseSalesInventoryRepository;
        _sortOrderGenerator = sortOrderGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取进销存列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktPurchaseSalesInventoryDto>> GetPurchaseSalesInventoryListAsync(TaktPurchaseSalesInventoryQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktPurchaseSalesInventoryDto>.Create(
                new List<TaktPurchaseSalesInventoryDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _purchaseSalesInventoryRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktPurchaseSalesInventoryDto>.Create(
            data.Adapt<List<TaktPurchaseSalesInventoryDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取进销存
    /// </summary>
    /// <param name="id">进销存ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseSalesInventoryDto?> GetPurchaseSalesInventoryByIdAsync(long id)
    {
        var entity = await _purchaseSalesInventoryRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktPurchaseSalesInventoryDto>();
    }

    /// <summary>
    /// 获取进销存选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetPurchaseSalesInventoryOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktPurchaseSalesInventory>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.PsiStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.PeriodCode != null && x.PeriodCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _purchaseSalesInventoryRepository.GetListAsync(
            predicate,
            x => x.PeriodCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.PeriodCode,
            DictLabel = e.PeriodCode,
        }).ToList();
    }

    /// <summary>
    /// 创建进销存
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseSalesInventoryDto> CreatePurchaseSalesInventoryAsync(TaktPurchaseSalesInventoryCreateDto dto)
    {
        var entity = dto.Adapt<TaktPurchaseSalesInventory>();
        var isUnique_ix_takt_accounting_financial_psi_unique = await _uniqueValidator.IsUniqueAsync(
            _purchaseSalesInventoryRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PeriodCode == entity.PeriodCode
                && x.MaterialCode == entity.MaterialCode
                && x.Valuation == entity.Valuation
                && x.WarehouseCode == entity.WarehouseCode);
        if (!isUnique_ix_takt_accounting_financial_psi_unique)
        {
            throw new TaktBusinessException("进销存的PlantCode、PeriodCode、MaterialCode、Valuation、WarehouseCode已存在");
        }
        if (entity.SortOrder <= 0)
        {
            var maxSort = await _purchaseSalesInventoryRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
                x => x.SortOrder);
            entity.SortOrder = _sortOrderGenerator.GenerateNext(maxSort);
        }
        entity = await _purchaseSalesInventoryRepository.CreateAsync(entity);
        return await GetPurchaseSalesInventoryByIdAsync(entity.Id) ?? entity.Adapt<TaktPurchaseSalesInventoryDto>();
    }

    /// <summary>
    /// 更新进销存
    /// </summary>
    /// <param name="id">进销存ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseSalesInventoryDto> UpdatePurchaseSalesInventoryAsync(long id, TaktPurchaseSalesInventoryUpdateDto dto)
    {
        var entity = await _purchaseSalesInventoryRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("进销存不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_accounting_financial_psi_unique = await _uniqueValidator.IsUniqueAsync(
            _purchaseSalesInventoryRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PeriodCode == entity.PeriodCode
                && x.MaterialCode == entity.MaterialCode
                && x.Valuation == entity.Valuation
                && x.WarehouseCode == entity.WarehouseCode,
            id);
        if (!isUnique_ix_takt_accounting_financial_psi_unique)
        {
            throw new TaktBusinessException("进销存的PlantCode、PeriodCode、MaterialCode、Valuation、WarehouseCode已存在");
        }
        await _purchaseSalesInventoryRepository.UpdateAsync(entity);
        return await GetPurchaseSalesInventoryByIdAsync(id) ?? throw new TaktBusinessException("进销存不存在");
    }

    /// <summary>
    /// 删除进销存
    /// </summary>
    /// <param name="id">进销存ID</param>
    /// <returns>任务</returns>
    public async Task DeletePurchaseSalesInventoryByIdAsync(long id)
    {
        var deleted = await _purchaseSalesInventoryRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("进销存不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除进销存
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeletePurchaseSalesInventoryBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeletePurchaseSalesInventoryByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新进销存状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseSalesInventoryDto> UpdatePurchaseSalesInventoryStatusAsync(TaktPurchaseSalesInventoryStatusDto dto)
    {
        var entity = await _purchaseSalesInventoryRepository.GetByIdAsync(dto.PurchaseSalesInventoryId);
        if (entity == null)
        {
            throw new TaktBusinessException("进销存不存在");
        }
        entity.PsiStatus = dto.PsiStatus;
        await _purchaseSalesInventoryRepository.UpdateAsync(entity);
        return await GetPurchaseSalesInventoryByIdAsync(dto.PurchaseSalesInventoryId) ?? throw new TaktBusinessException("进销存不存在");
    }

    /// <summary>
    /// 更新进销存排序
    /// </summary>
    /// <param name="dto">排序DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseSalesInventoryDto> UpdatePurchaseSalesInventorySortAsync(TaktPurchaseSalesInventorySortDto dto)
    {
        var entity = await _purchaseSalesInventoryRepository.GetByIdAsync(dto.PurchaseSalesInventoryId);
        if (entity == null)
        {
            throw new TaktBusinessException("进销存不存在");
        }
        entity.SortOrder = dto.SortOrder;
        await _purchaseSalesInventoryRepository.UpdateAsync(entity);
        return await GetPurchaseSalesInventoryByIdAsync(dto.PurchaseSalesInventoryId) ?? throw new TaktBusinessException("进销存不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetPurchaseSalesInventoryTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktPurchaseSalesInventoryTemplateDto>(
            sheetName ?? "PurchaseSalesInventoryTpl",
            fileName ?? "进销存导入模板.xlsx");
    }

    /// <summary>
    /// 导入进销存
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportPurchaseSalesInventoryAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktPurchaseSalesInventoryImportDto>(fileStream, sheetName ?? "PurchaseSalesInventoryTpl");
        if (rows == null || rows.Count == 0)
        {
            errors.Add("Excel文件中没有数据");
            return (0, 0, errors);
        }
        var importSeenKeys = new HashSet<string>(StringComparer.Ordinal);
        var importSortMax = await _purchaseSalesInventoryRepository.GetMaxIntAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
            x => x.SortOrder);
        for (var i = 0; i < rows.Count; i++)
        {
            try
            {
                var entity = rows[i].Adapt<TaktPurchaseSalesInventory>();
                var importKey = $"{entity.PlantCode}|{entity.PeriodCode}|{entity.MaterialCode}|{entity.Valuation}|{entity.WarehouseCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、PeriodCode、MaterialCode、Valuation、WarehouseCode）");
                }
                var isUnique_ix_takt_accounting_financial_psi_unique = await _uniqueValidator.IsUniqueAsync(
                    _purchaseSalesInventoryRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.PeriodCode == entity.PeriodCode
                        && x.MaterialCode == entity.MaterialCode
                        && x.Valuation == entity.Valuation
                        && x.WarehouseCode == entity.WarehouseCode);
                if (!isUnique_ix_takt_accounting_financial_psi_unique)
                {
                    throw new TaktBusinessException("进销存的PlantCode、PeriodCode、MaterialCode、Valuation、WarehouseCode已存在");
                }
                if (entity.SortOrder <= 0)
                {
                    entity.SortOrder = _sortOrderGenerator.GenerateNext(importSortMax);
                    importSortMax = entity.SortOrder;
                }
                await _purchaseSalesInventoryRepository.CreateAsync(entity);
                success += 1;
            }
            catch (Exception ex)
            {
                fail += 1;
                errors.Add($"第{i + 2}行: {ex.Message}");
            }
        }
        return (success, fail, errors);
    }

    /// <summary>
    /// 导出进销存
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportPurchaseSalesInventoryAsync(TaktPurchaseSalesInventoryQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktPurchaseSalesInventoryQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktPurchaseSalesInventoryExportDto>(),
                sheetName ?? "PurchaseSalesInventory",
                fileName ?? "进销存导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _purchaseSalesInventoryRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktPurchaseSalesInventoryExportDto>(),
                sheetName ?? "PurchaseSalesInventory",
                fileName ?? "进销存导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktPurchaseSalesInventoryExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "PurchaseSalesInventory",
            fileName ?? "进销存导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建进销存查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktPurchaseSalesInventory, bool>> QueryExpression(TaktPurchaseSalesInventoryQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktPurchaseSalesInventory>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.PeriodCode != null && x.PeriodCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.MaterialDescription != null && x.MaterialDescription.Contains(keywords))
                || (x.UnitCode != null && x.UnitCode.Contains(keywords))
                || (x.WarehouseCode != null && x.WarehouseCode.Contains(keywords))
                || (x.WarehouseDescription != null && x.WarehouseDescription.Contains(keywords))
                || (x.BinLocation != null && x.BinLocation.Contains(keywords))
                || (x.ProfitCenter != null && x.ProfitCenter.Contains(keywords))
                || (x.Valuation != null && x.Valuation.Contains(keywords))
                || (x.ValuationDescription != null && x.ValuationDescription.Contains(keywords))
                || (x.CurrencyCode != null && x.CurrencyCode.Contains(keywords))
                || (x.ExtField != null && x.ExtField.Contains(keywords))
                || (x.Remark != null && x.Remark.Contains(keywords))
            );
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CultureCode))
        {
            var cultureCode = queryDto.CultureCode;
            exp = exp.And(x => x.CultureCode != null && x.CultureCode.Contains(cultureCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PlantCode))
        {
            var plantCode = queryDto.PlantCode;
            exp = exp.And(x => x.PlantCode != null && x.PlantCode.Contains(plantCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PeriodCode))
        {
            var periodCode = queryDto.PeriodCode;
            exp = exp.And(x => x.PeriodCode != null && x.PeriodCode.Contains(periodCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialCode))
        {
            var materialCode = queryDto.MaterialCode;
            exp = exp.And(x => x.MaterialCode != null && x.MaterialCode.Contains(materialCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialDescription))
        {
            var materialDescription = queryDto.MaterialDescription;
            exp = exp.And(x => x.MaterialDescription != null && x.MaterialDescription.Contains(materialDescription));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.UnitCode))
        {
            var unitCode = queryDto.UnitCode;
            exp = exp.And(x => x.UnitCode != null && x.UnitCode.Contains(unitCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.WarehouseCode))
        {
            var warehouseCode = queryDto.WarehouseCode;
            exp = exp.And(x => x.WarehouseCode != null && x.WarehouseCode.Contains(warehouseCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.WarehouseDescription))
        {
            var warehouseDescription = queryDto.WarehouseDescription;
            exp = exp.And(x => x.WarehouseDescription != null && x.WarehouseDescription.Contains(warehouseDescription));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.BinLocation))
        {
            var binLocation = queryDto.BinLocation;
            exp = exp.And(x => x.BinLocation != null && x.BinLocation.Contains(binLocation));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ProfitCenter))
        {
            var profitCenter = queryDto.ProfitCenter;
            exp = exp.And(x => x.ProfitCenter != null && x.ProfitCenter.Contains(profitCenter));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Valuation))
        {
            var valuation = queryDto.Valuation;
            exp = exp.And(x => x.Valuation != null && x.Valuation.Contains(valuation));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ValuationDescription))
        {
            var valuationDescription = queryDto.ValuationDescription;
            exp = exp.And(x => x.ValuationDescription != null && x.ValuationDescription.Contains(valuationDescription));
        }

        if (queryDto?.OpeningQty.HasValue == true)
        {
            var openingQty = queryDto.OpeningQty.Value;
            exp = exp.And(x => x.OpeningQty == openingQty);
        }

        if (queryDto?.OpeningAmount.HasValue == true)
        {
            var openingAmount = queryDto.OpeningAmount.Value;
            exp = exp.And(x => x.OpeningAmount == openingAmount);
        }

        if (queryDto?.InboundQty.HasValue == true)
        {
            var inboundQty = queryDto.InboundQty.Value;
            exp = exp.And(x => x.InboundQty == inboundQty);
        }

        if (queryDto?.InboundAmount.HasValue == true)
        {
            var inboundAmount = queryDto.InboundAmount.Value;
            exp = exp.And(x => x.InboundAmount == inboundAmount);
        }

        if (queryDto?.OutboundQty.HasValue == true)
        {
            var outboundQty = queryDto.OutboundQty.Value;
            exp = exp.And(x => x.OutboundQty == outboundQty);
        }

        if (queryDto?.OutboundAmount.HasValue == true)
        {
            var outboundAmount = queryDto.OutboundAmount.Value;
            exp = exp.And(x => x.OutboundAmount == outboundAmount);
        }

        if (queryDto?.SalesQty.HasValue == true)
        {
            var salesQty = queryDto.SalesQty.Value;
            exp = exp.And(x => x.SalesQty == salesQty);
        }

        if (queryDto?.SalesAmount.HasValue == true)
        {
            var salesAmount = queryDto.SalesAmount.Value;
            exp = exp.And(x => x.SalesAmount == salesAmount);
        }

        if (queryDto?.SalesReturnQty.HasValue == true)
        {
            var salesReturnQty = queryDto.SalesReturnQty.Value;
            exp = exp.And(x => x.SalesReturnQty == salesReturnQty);
        }

        if (queryDto?.SalesReturnAmount.HasValue == true)
        {
            var salesReturnAmount = queryDto.SalesReturnAmount.Value;
            exp = exp.And(x => x.SalesReturnAmount == salesReturnAmount);
        }

        if (queryDto?.IssueQty.HasValue == true)
        {
            var issueQty = queryDto.IssueQty.Value;
            exp = exp.And(x => x.IssueQty == issueQty);
        }

        if (queryDto?.IssueAmount.HasValue == true)
        {
            var issueAmount = queryDto.IssueAmount.Value;
            exp = exp.And(x => x.IssueAmount == issueAmount);
        }

        if (queryDto?.IssueReturnQty.HasValue == true)
        {
            var issueReturnQty = queryDto.IssueReturnQty.Value;
            exp = exp.And(x => x.IssueReturnQty == issueReturnQty);
        }

        if (queryDto?.IssueReturnAmount.HasValue == true)
        {
            var issueReturnAmount = queryDto.IssueReturnAmount.Value;
            exp = exp.And(x => x.IssueReturnAmount == issueReturnAmount);
        }

        if (queryDto?.TransferInQty.HasValue == true)
        {
            var transferInQty = queryDto.TransferInQty.Value;
            exp = exp.And(x => x.TransferInQty == transferInQty);
        }

        if (queryDto?.TransferInAmount.HasValue == true)
        {
            var transferInAmount = queryDto.TransferInAmount.Value;
            exp = exp.And(x => x.TransferInAmount == transferInAmount);
        }

        if (queryDto?.TransferOutQty.HasValue == true)
        {
            var transferOutQty = queryDto.TransferOutQty.Value;
            exp = exp.And(x => x.TransferOutQty == transferOutQty);
        }

        if (queryDto?.TransferOutAmount.HasValue == true)
        {
            var transferOutAmount = queryDto.TransferOutAmount.Value;
            exp = exp.And(x => x.TransferOutAmount == transferOutAmount);
        }

        if (queryDto?.AdjustInQty.HasValue == true)
        {
            var adjustInQty = queryDto.AdjustInQty.Value;
            exp = exp.And(x => x.AdjustInQty == adjustInQty);
        }

        if (queryDto?.AdjustInAmount.HasValue == true)
        {
            var adjustInAmount = queryDto.AdjustInAmount.Value;
            exp = exp.And(x => x.AdjustInAmount == adjustInAmount);
        }

        if (queryDto?.AdjustOutQty.HasValue == true)
        {
            var adjustOutQty = queryDto.AdjustOutQty.Value;
            exp = exp.And(x => x.AdjustOutQty == adjustOutQty);
        }

        if (queryDto?.AdjustOutAmount.HasValue == true)
        {
            var adjustOutAmount = queryDto.AdjustOutAmount.Value;
            exp = exp.And(x => x.AdjustOutAmount == adjustOutAmount);
        }

        if (queryDto?.ClosingQty.HasValue == true)
        {
            var closingQty = queryDto.ClosingQty.Value;
            exp = exp.And(x => x.ClosingQty == closingQty);
        }

        if (queryDto?.ClosingAmount.HasValue == true)
        {
            var closingAmount = queryDto.ClosingAmount.Value;
            exp = exp.And(x => x.ClosingAmount == closingAmount);
        }

        if (queryDto?.NetInboundQty.HasValue == true)
        {
            var netInboundQty = queryDto.NetInboundQty.Value;
            exp = exp.And(x => x.NetInboundQty == netInboundQty);
        }

        if (queryDto?.NetInboundAmount.HasValue == true)
        {
            var netInboundAmount = queryDto.NetInboundAmount.Value;
            exp = exp.And(x => x.NetInboundAmount == netInboundAmount);
        }

        if (queryDto?.NetSalesQty.HasValue == true)
        {
            var netSalesQty = queryDto.NetSalesQty.Value;
            exp = exp.And(x => x.NetSalesQty == netSalesQty);
        }

        if (queryDto?.NetSalesAmount.HasValue == true)
        {
            var netSalesAmount = queryDto.NetSalesAmount.Value;
            exp = exp.And(x => x.NetSalesAmount == netSalesAmount);
        }

        if (queryDto?.NetIssueQty.HasValue == true)
        {
            var netIssueQty = queryDto.NetIssueQty.Value;
            exp = exp.And(x => x.NetIssueQty == netIssueQty);
        }

        if (queryDto?.NetIssueAmount.HasValue == true)
        {
            var netIssueAmount = queryDto.NetIssueAmount.Value;
            exp = exp.And(x => x.NetIssueAmount == netIssueAmount);
        }

        if (queryDto?.NetTransferQty.HasValue == true)
        {
            var netTransferQty = queryDto.NetTransferQty.Value;
            exp = exp.And(x => x.NetTransferQty == netTransferQty);
        }

        if (queryDto?.NetTransferAmount.HasValue == true)
        {
            var netTransferAmount = queryDto.NetTransferAmount.Value;
            exp = exp.And(x => x.NetTransferAmount == netTransferAmount);
        }

        if (queryDto?.NetAdjustQty.HasValue == true)
        {
            var netAdjustQty = queryDto.NetAdjustQty.Value;
            exp = exp.And(x => x.NetAdjustQty == netAdjustQty);
        }

        if (queryDto?.NetAdjustAmount.HasValue == true)
        {
            var netAdjustAmount = queryDto.NetAdjustAmount.Value;
            exp = exp.And(x => x.NetAdjustAmount == netAdjustAmount);
        }

        if (queryDto?.NetInventoryQty.HasValue == true)
        {
            var netInventoryQty = queryDto.NetInventoryQty.Value;
            exp = exp.And(x => x.NetInventoryQty == netInventoryQty);
        }

        if (queryDto?.NetInventoryAmount.HasValue == true)
        {
            var netInventoryAmount = queryDto.NetInventoryAmount.Value;
            exp = exp.And(x => x.NetInventoryAmount == netInventoryAmount);
        }

        if (queryDto?.NetPurchaseQty.HasValue == true)
        {
            var netPurchaseQty = queryDto.NetPurchaseQty.Value;
            exp = exp.And(x => x.NetPurchaseQty == netPurchaseQty);
        }

        if (queryDto?.NetPurchaseAmount.HasValue == true)
        {
            var netPurchaseAmount = queryDto.NetPurchaseAmount.Value;
            exp = exp.And(x => x.NetPurchaseAmount == netPurchaseAmount);
        }

        if (queryDto?.PurchaseInboundQty.HasValue == true)
        {
            var purchaseInboundQty = queryDto.PurchaseInboundQty.Value;
            exp = exp.And(x => x.PurchaseInboundQty == purchaseInboundQty);
        }

        if (queryDto?.PurchaseInboundAmount.HasValue == true)
        {
            var purchaseInboundAmount = queryDto.PurchaseInboundAmount.Value;
            exp = exp.And(x => x.PurchaseInboundAmount == purchaseInboundAmount);
        }

        if (queryDto?.ProductionInboundQty.HasValue == true)
        {
            var productionInboundQty = queryDto.ProductionInboundQty.Value;
            exp = exp.And(x => x.ProductionInboundQty == productionInboundQty);
        }

        if (queryDto?.ProductionInboundAmount.HasValue == true)
        {
            var productionInboundAmount = queryDto.ProductionInboundAmount.Value;
            exp = exp.And(x => x.ProductionInboundAmount == productionInboundAmount);
        }

        if (queryDto?.StockIssueQty.HasValue == true)
        {
            var stockIssueQty = queryDto.StockIssueQty.Value;
            exp = exp.And(x => x.StockIssueQty == stockIssueQty);
        }

        if (queryDto?.StockIssueAmount.HasValue == true)
        {
            var stockIssueAmount = queryDto.StockIssueAmount.Value;
            exp = exp.And(x => x.StockIssueAmount == stockIssueAmount);
        }

        if (queryDto?.ProductionIssueQty.HasValue == true)
        {
            var productionIssueQty = queryDto.ProductionIssueQty.Value;
            exp = exp.And(x => x.ProductionIssueQty == productionIssueQty);
        }

        if (queryDto?.ProductionIssueAmount.HasValue == true)
        {
            var productionIssueAmount = queryDto.ProductionIssueAmount.Value;
            exp = exp.And(x => x.ProductionIssueAmount == productionIssueAmount);
        }

        if (queryDto?.PurchaseVariance.HasValue == true)
        {
            var purchaseVariance = queryDto.PurchaseVariance.Value;
            exp = exp.And(x => x.PurchaseVariance == purchaseVariance);
        }

        if (queryDto?.ProductionVariance.HasValue == true)
        {
            var productionVariance = queryDto.ProductionVariance.Value;
            exp = exp.And(x => x.ProductionVariance == productionVariance);
        }

        if (queryDto?.SalesVariance.HasValue == true)
        {
            var salesVariance = queryDto.SalesVariance.Value;
            exp = exp.And(x => x.SalesVariance == salesVariance);
        }

        if (queryDto?.OtherVariance.HasValue == true)
        {
            var otherVariance = queryDto.OtherVariance.Value;
            exp = exp.And(x => x.OtherVariance == otherVariance);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CurrencyCode))
        {
            var currencyCode = queryDto.CurrencyCode;
            exp = exp.And(x => x.CurrencyCode != null && x.CurrencyCode.Contains(currencyCode));
        }

        if (queryDto?.SortOrder.HasValue == true)
        {
            var sortOrder = queryDto.SortOrder.Value;
            exp = exp.And(x => x.SortOrder == sortOrder);
        }

        if (queryDto?.PsiStatus.HasValue == true)
        {
            var psiStatus = queryDto.PsiStatus.Value;
            exp = exp.And(x => x.PsiStatus == psiStatus);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ExtField))
        {
            var extField = queryDto.ExtField;
            exp = exp.And(x => x.ExtField != null && x.ExtField.Contains(extField));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Remark))
        {
            var remark = queryDto.Remark;
            exp = exp.And(x => x.Remark != null && x.Remark.Contains(remark));
        }

        if (queryDto?.CreatedAtStart.HasValue == true)
        {
            var createdAtStart = queryDto.CreatedAtStart.Value;
            exp = exp.And(x => x.CreatedAt >= createdAtStart);
        }

        if (queryDto?.CreatedAtEnd.HasValue == true)
        {
            var createdAtEnd = queryDto.CreatedAtEnd.Value;
            exp = exp.And(x => x.CreatedAt <= createdAtEnd);
        }

        return exp.ToExpression();
    }

    /// <summary>
    /// 是否存在任一业务查询条件（KeyWords / 字段 / 日期范围）；无参时列表与导出返回空，避免全表扫描
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>有条件为 true</returns>
    private static bool HasAnyListQueryFilter(TaktPurchaseSalesInventoryQueryDto? queryDto)
    {
        if (queryDto == null)
        {
            return false;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.KeyWords))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CultureCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PlantCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PeriodCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialDescription))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.UnitCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.WarehouseCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.WarehouseDescription))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.BinLocation))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProfitCenter))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Valuation))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ValuationDescription))
        {
            return true;
        }
        if (queryDto.OpeningQty.HasValue)
        {
            return true;
        }
        if (queryDto.OpeningAmount.HasValue)
        {
            return true;
        }
        if (queryDto.InboundQty.HasValue)
        {
            return true;
        }
        if (queryDto.InboundAmount.HasValue)
        {
            return true;
        }
        if (queryDto.OutboundQty.HasValue)
        {
            return true;
        }
        if (queryDto.OutboundAmount.HasValue)
        {
            return true;
        }
        if (queryDto.SalesQty.HasValue)
        {
            return true;
        }
        if (queryDto.SalesAmount.HasValue)
        {
            return true;
        }
        if (queryDto.SalesReturnQty.HasValue)
        {
            return true;
        }
        if (queryDto.SalesReturnAmount.HasValue)
        {
            return true;
        }
        if (queryDto.IssueQty.HasValue)
        {
            return true;
        }
        if (queryDto.IssueAmount.HasValue)
        {
            return true;
        }
        if (queryDto.IssueReturnQty.HasValue)
        {
            return true;
        }
        if (queryDto.IssueReturnAmount.HasValue)
        {
            return true;
        }
        if (queryDto.TransferInQty.HasValue)
        {
            return true;
        }
        if (queryDto.TransferInAmount.HasValue)
        {
            return true;
        }
        if (queryDto.TransferOutQty.HasValue)
        {
            return true;
        }
        if (queryDto.TransferOutAmount.HasValue)
        {
            return true;
        }
        if (queryDto.AdjustInQty.HasValue)
        {
            return true;
        }
        if (queryDto.AdjustInAmount.HasValue)
        {
            return true;
        }
        if (queryDto.AdjustOutQty.HasValue)
        {
            return true;
        }
        if (queryDto.AdjustOutAmount.HasValue)
        {
            return true;
        }
        if (queryDto.ClosingQty.HasValue)
        {
            return true;
        }
        if (queryDto.ClosingAmount.HasValue)
        {
            return true;
        }
        if (queryDto.NetInboundQty.HasValue)
        {
            return true;
        }
        if (queryDto.NetInboundAmount.HasValue)
        {
            return true;
        }
        if (queryDto.NetSalesQty.HasValue)
        {
            return true;
        }
        if (queryDto.NetSalesAmount.HasValue)
        {
            return true;
        }
        if (queryDto.NetIssueQty.HasValue)
        {
            return true;
        }
        if (queryDto.NetIssueAmount.HasValue)
        {
            return true;
        }
        if (queryDto.NetTransferQty.HasValue)
        {
            return true;
        }
        if (queryDto.NetTransferAmount.HasValue)
        {
            return true;
        }
        if (queryDto.NetAdjustQty.HasValue)
        {
            return true;
        }
        if (queryDto.NetAdjustAmount.HasValue)
        {
            return true;
        }
        if (queryDto.NetInventoryQty.HasValue)
        {
            return true;
        }
        if (queryDto.NetInventoryAmount.HasValue)
        {
            return true;
        }
        if (queryDto.NetPurchaseQty.HasValue)
        {
            return true;
        }
        if (queryDto.NetPurchaseAmount.HasValue)
        {
            return true;
        }
        if (queryDto.PurchaseInboundQty.HasValue)
        {
            return true;
        }
        if (queryDto.PurchaseInboundAmount.HasValue)
        {
            return true;
        }
        if (queryDto.ProductionInboundQty.HasValue)
        {
            return true;
        }
        if (queryDto.ProductionInboundAmount.HasValue)
        {
            return true;
        }
        if (queryDto.StockIssueQty.HasValue)
        {
            return true;
        }
        if (queryDto.StockIssueAmount.HasValue)
        {
            return true;
        }
        if (queryDto.ProductionIssueQty.HasValue)
        {
            return true;
        }
        if (queryDto.ProductionIssueAmount.HasValue)
        {
            return true;
        }
        if (queryDto.PurchaseVariance.HasValue)
        {
            return true;
        }
        if (queryDto.ProductionVariance.HasValue)
        {
            return true;
        }
        if (queryDto.SalesVariance.HasValue)
        {
            return true;
        }
        if (queryDto.OtherVariance.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CurrencyCode))
        {
            return true;
        }
        if (queryDto.SortOrder.HasValue)
        {
            return true;
        }
        if (queryDto.PsiStatus.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ExtField))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Remark))
        {
            return true;
        }
        if (queryDto.CreatedAtStart.HasValue || queryDto.CreatedAtEnd.HasValue)
        {
            return true;
        }
        return false;
    }
}
