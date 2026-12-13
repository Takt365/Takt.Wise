// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Sales
// 文件名称：TaktSalesGrossProfitService.cs
// 创建时间：2026-12-03
// 创建人：Takt365(Cursor AI)
// 功能描述：销售毛利应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Sales;
using Takt.Domain.Entities.Logistics.Sales;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Sales;

/// <summary>
/// 销售毛利应用服务
/// </summary>
public class TaktSalesGrossProfitService : TaktServiceBase, ITaktSalesGrossProfitService
{
    private readonly ITaktCompanyRepository<TaktSalesGrossProfit> _salesGrossProfitRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="salesGrossProfitRepository">销售毛利仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktSalesGrossProfitService(
        ITaktCompanyRepository<TaktSalesGrossProfit> salesGrossProfitRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _salesGrossProfitRepository = salesGrossProfitRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取销售毛利列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktSalesGrossProfitDto>> GetSalesGrossProfitListAsync(TaktSalesGrossProfitQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktSalesGrossProfitDto>.Create(
                new List<TaktSalesGrossProfitDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _salesGrossProfitRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktSalesGrossProfitDto>.Create(
            data.Adapt<List<TaktSalesGrossProfitDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取销售毛利
    /// </summary>
    /// <param name="id">销售毛利ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesGrossProfitDto?> GetSalesGrossProfitByIdAsync(long id)
    {
        var entity = await _salesGrossProfitRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktSalesGrossProfitDto>();
    }

    /// <summary>
    /// 获取销售毛利选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetSalesGrossProfitOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktSalesGrossProfit>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.PeriodCode != null && x.PeriodCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _salesGrossProfitRepository.GetListAsync(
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
    /// 创建销售毛利
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesGrossProfitDto> CreateSalesGrossProfitAsync(TaktSalesGrossProfitCreateDto dto)
    {
        var entity = dto.Adapt<TaktSalesGrossProfit>();
        var isUnique_ix_takt_logistics_sales_gross_profit_unique = await _uniqueValidator.IsUniqueAsync(
            _salesGrossProfitRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PeriodCode == entity.PeriodCode
                && x.MaterialCode == entity.MaterialCode);
        if (!isUnique_ix_takt_logistics_sales_gross_profit_unique)
        {
            throw new TaktBusinessException("销售毛利的PlantCode、PeriodCode、MaterialCode已存在");
        }
        entity = await _salesGrossProfitRepository.CreateAsync(entity);
        return await GetSalesGrossProfitByIdAsync(entity.Id) ?? entity.Adapt<TaktSalesGrossProfitDto>();
    }

    /// <summary>
    /// 更新销售毛利
    /// </summary>
    /// <param name="id">销售毛利ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesGrossProfitDto> UpdateSalesGrossProfitAsync(long id, TaktSalesGrossProfitUpdateDto dto)
    {
        var entity = await _salesGrossProfitRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("销售毛利不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_sales_gross_profit_unique = await _uniqueValidator.IsUniqueAsync(
            _salesGrossProfitRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PeriodCode == entity.PeriodCode
                && x.MaterialCode == entity.MaterialCode,
            id);
        if (!isUnique_ix_takt_logistics_sales_gross_profit_unique)
        {
            throw new TaktBusinessException("销售毛利的PlantCode、PeriodCode、MaterialCode已存在");
        }
        await _salesGrossProfitRepository.UpdateAsync(entity);
        return await GetSalesGrossProfitByIdAsync(id) ?? throw new TaktBusinessException("销售毛利不存在");
    }

    /// <summary>
    /// 删除销售毛利
    /// </summary>
    /// <param name="id">销售毛利ID</param>
    /// <returns>任务</returns>
    public async Task DeleteSalesGrossProfitByIdAsync(long id)
    {
        var deleted = await _salesGrossProfitRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("销售毛利不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除销售毛利
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteSalesGrossProfitBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteSalesGrossProfitByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新销售毛利状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesGrossProfitDto> UpdateSalesGrossProfitStatusAsync(TaktSalesGrossProfitStatusDto dto)
    {
        var entity = await _salesGrossProfitRepository.GetByIdAsync(dto.SalesGrossProfitId);
        if (entity == null)
        {
            throw new TaktBusinessException("销售毛利不存在");
        }
        entity.DiscontinuedStatus = dto.DiscontinuedStatus;
        await _salesGrossProfitRepository.UpdateAsync(entity);
        return await GetSalesGrossProfitByIdAsync(dto.SalesGrossProfitId) ?? throw new TaktBusinessException("销售毛利不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetSalesGrossProfitTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktSalesGrossProfitTemplateDto>(
            sheetName ?? "SalesGrossProfitTpl",
            fileName ?? "销售毛利导入模板.xlsx");
    }

    /// <summary>
    /// 导入销售毛利
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportSalesGrossProfitAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktSalesGrossProfitImportDto>(fileStream, sheetName ?? "SalesGrossProfitTpl");
        if (rows == null || rows.Count == 0)
        {
            errors.Add("Excel文件中没有数据");
            return (0, 0, errors);
        }
        var importSeenKeys = new HashSet<string>(StringComparer.Ordinal);
        for (var i = 0; i < rows.Count; i++)
        {
            try
            {
                var entity = rows[i].Adapt<TaktSalesGrossProfit>();
                var importKey = $"{entity.PlantCode}|{entity.PeriodCode}|{entity.MaterialCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、PeriodCode、MaterialCode）");
                }
                var isUnique_ix_takt_logistics_sales_gross_profit_unique = await _uniqueValidator.IsUniqueAsync(
                    _salesGrossProfitRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.PeriodCode == entity.PeriodCode
                        && x.MaterialCode == entity.MaterialCode);
                if (!isUnique_ix_takt_logistics_sales_gross_profit_unique)
                {
                    throw new TaktBusinessException("销售毛利的PlantCode、PeriodCode、MaterialCode已存在");
                }
                await _salesGrossProfitRepository.CreateAsync(entity);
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
    /// 导出销售毛利
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportSalesGrossProfitAsync(TaktSalesGrossProfitQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktSalesGrossProfitQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSalesGrossProfitExportDto>(),
                sheetName ?? "SalesGrossProfit",
                fileName ?? "销售毛利导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _salesGrossProfitRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSalesGrossProfitExportDto>(),
                sheetName ?? "SalesGrossProfit",
                fileName ?? "销售毛利导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktSalesGrossProfitExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "SalesGrossProfit",
            fileName ?? "销售毛利导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建销售毛利查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktSalesGrossProfit, bool>> QueryExpression(TaktSalesGrossProfitQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktSalesGrossProfit>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.PeriodCode != null && x.PeriodCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.MaterialDescription != null && x.MaterialDescription.Contains(keywords))
                || (x.ModelCode != null && x.ModelCode.Contains(keywords))
                || (x.MaterialType != null && x.MaterialType.Contains(keywords))
                || (x.DiscontinuedStatus != null && x.DiscontinuedStatus.Contains(keywords))
                || (x.OriginalCurrencyCode != null && x.OriginalCurrencyCode.Contains(keywords))
                || (x.LocalCurrencyCode != null && x.LocalCurrencyCode.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ModelCode))
        {
            var modelCode = queryDto.ModelCode;
            exp = exp.And(x => x.ModelCode != null && x.ModelCode.Contains(modelCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialType))
        {
            var materialType = queryDto.MaterialType;
            exp = exp.And(x => x.MaterialType != null && x.MaterialType.Contains(materialType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DiscontinuedStatus))
        {
            var discontinuedStatus = queryDto.DiscontinuedStatus;
            exp = exp.And(x => x.DiscontinuedStatus != null && x.DiscontinuedStatus.Contains(discontinuedStatus));
        }

        if (queryDto?.OriginalFobAmount.HasValue == true)
        {
            var originalFobAmount = queryDto.OriginalFobAmount.Value;
            exp = exp.And(x => x.OriginalFobAmount == originalFobAmount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.OriginalCurrencyCode))
        {
            var originalCurrencyCode = queryDto.OriginalCurrencyCode;
            exp = exp.And(x => x.OriginalCurrencyCode != null && x.OriginalCurrencyCode.Contains(originalCurrencyCode));
        }

        if (queryDto?.LocalFobAmount.HasValue == true)
        {
            var localFobAmount = queryDto.LocalFobAmount.Value;
            exp = exp.And(x => x.LocalFobAmount == localFobAmount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.LocalCurrencyCode))
        {
            var localCurrencyCode = queryDto.LocalCurrencyCode;
            exp = exp.And(x => x.LocalCurrencyCode != null && x.LocalCurrencyCode.Contains(localCurrencyCode));
        }

        if (queryDto?.LocalMovingPrice.HasValue == true)
        {
            var localMovingPrice = queryDto.LocalMovingPrice.Value;
            exp = exp.And(x => x.LocalMovingPrice == localMovingPrice);
        }

        if (queryDto?.PriceUnit.HasValue == true)
        {
            var priceUnit = queryDto.PriceUnit.Value;
            exp = exp.And(x => x.PriceUnit == priceUnit);
        }

        if (queryDto?.ExchangeRate.HasValue == true)
        {
            var exchangeRate = queryDto.ExchangeRate.Value;
            exp = exp.And(x => x.ExchangeRate == exchangeRate);
        }

        if (queryDto?.LocalGrossProfitAmount.HasValue == true)
        {
            var localGrossProfitAmount = queryDto.LocalGrossProfitAmount.Value;
            exp = exp.And(x => x.LocalGrossProfitAmount == localGrossProfitAmount);
        }

        if (queryDto?.LocalGrossProfitRate.HasValue == true)
        {
            var localGrossProfitRate = queryDto.LocalGrossProfitRate.Value;
            exp = exp.And(x => x.LocalGrossProfitRate == localGrossProfitRate);
        }

        if (queryDto?.OriginalFobLocalAmount.HasValue == true)
        {
            var originalFobLocalAmount = queryDto.OriginalFobLocalAmount.Value;
            exp = exp.And(x => x.OriginalFobLocalAmount == originalFobLocalAmount);
        }

        if (queryDto?.OriginalGrossProfitAmount.HasValue == true)
        {
            var originalGrossProfitAmount = queryDto.OriginalGrossProfitAmount.Value;
            exp = exp.And(x => x.OriginalGrossProfitAmount == originalGrossProfitAmount);
        }

        if (queryDto?.OriginalGrossProfitRate.HasValue == true)
        {
            var originalGrossProfitRate = queryDto.OriginalGrossProfitRate.Value;
            exp = exp.And(x => x.OriginalGrossProfitRate == originalGrossProfitRate);
        }

        if (queryDto?.CombinedGrossProfitAmount.HasValue == true)
        {
            var combinedGrossProfitAmount = queryDto.CombinedGrossProfitAmount.Value;
            exp = exp.And(x => x.CombinedGrossProfitAmount == combinedGrossProfitAmount);
        }

        if (queryDto?.CombinedGrossProfitRate.HasValue == true)
        {
            var combinedGrossProfitRate = queryDto.CombinedGrossProfitRate.Value;
            exp = exp.And(x => x.CombinedGrossProfitRate == combinedGrossProfitRate);
        }

        if (queryDto?.PreviousGrossProfitAmount.HasValue == true)
        {
            var previousGrossProfitAmount = queryDto.PreviousGrossProfitAmount.Value;
            exp = exp.And(x => x.PreviousGrossProfitAmount == previousGrossProfitAmount);
        }

        if (queryDto?.PeriodChangeAmount.HasValue == true)
        {
            var periodChangeAmount = queryDto.PeriodChangeAmount.Value;
            exp = exp.And(x => x.PeriodChangeAmount == periodChangeAmount);
        }

        if (queryDto?.BomCost.HasValue == true)
        {
            var bomCost = queryDto.BomCost.Value;
            exp = exp.And(x => x.BomCost == bomCost);
        }

        if (queryDto?.CurrentMonthFcQuantity.HasValue == true)
        {
            var currentMonthFcQuantity = queryDto.CurrentMonthFcQuantity.Value;
            exp = exp.And(x => x.CurrentMonthFcQuantity == currentMonthFcQuantity);
        }

        if (queryDto?.RemainingFcQuantity.HasValue == true)
        {
            var remainingFcQuantity = queryDto.RemainingFcQuantity.Value;
            exp = exp.And(x => x.RemainingFcQuantity == remainingFcQuantity);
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
    private static bool HasAnyListQueryFilter(TaktSalesGrossProfitQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.ModelCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DiscontinuedStatus))
        {
            return true;
        }
        if (queryDto.OriginalFobAmount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.OriginalCurrencyCode))
        {
            return true;
        }
        if (queryDto.LocalFobAmount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.LocalCurrencyCode))
        {
            return true;
        }
        if (queryDto.LocalMovingPrice.HasValue)
        {
            return true;
        }
        if (queryDto.PriceUnit.HasValue)
        {
            return true;
        }
        if (queryDto.ExchangeRate.HasValue)
        {
            return true;
        }
        if (queryDto.LocalGrossProfitAmount.HasValue)
        {
            return true;
        }
        if (queryDto.LocalGrossProfitRate.HasValue)
        {
            return true;
        }
        if (queryDto.OriginalFobLocalAmount.HasValue)
        {
            return true;
        }
        if (queryDto.OriginalGrossProfitAmount.HasValue)
        {
            return true;
        }
        if (queryDto.OriginalGrossProfitRate.HasValue)
        {
            return true;
        }
        if (queryDto.CombinedGrossProfitAmount.HasValue)
        {
            return true;
        }
        if (queryDto.CombinedGrossProfitRate.HasValue)
        {
            return true;
        }
        if (queryDto.PreviousGrossProfitAmount.HasValue)
        {
            return true;
        }
        if (queryDto.PeriodChangeAmount.HasValue)
        {
            return true;
        }
        if (queryDto.BomCost.HasValue)
        {
            return true;
        }
        if (queryDto.CurrentMonthFcQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.RemainingFcQuantity.HasValue)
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
