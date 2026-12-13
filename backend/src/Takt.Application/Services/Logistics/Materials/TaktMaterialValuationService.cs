// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Materials
// 文件名称：TaktMaterialValuationService.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Cursor AI)
// 功能描述：物料评估应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Materials;
using Takt.Domain.Entities.Logistics.Materials;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Materials;

/// <summary>
/// 物料评估应用服务
/// </summary>
public class TaktMaterialValuationService : TaktServiceBase, ITaktMaterialValuationService
{
    private readonly ITaktCompanyRepository<TaktMaterialValuation> _materialValuationRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="materialValuationRepository">物料评估仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMaterialValuationService(
        ITaktCompanyRepository<TaktMaterialValuation> materialValuationRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _materialValuationRepository = materialValuationRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取物料评估列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMaterialValuationDto>> GetMaterialValuationListAsync(TaktMaterialValuationQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMaterialValuationDto>.Create(
                new List<TaktMaterialValuationDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _materialValuationRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMaterialValuationDto>.Create(
            data.Adapt<List<TaktMaterialValuationDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取物料评估
    /// </summary>
    /// <param name="id">物料评估ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaterialValuationDto?> GetMaterialValuationByIdAsync(long id)
    {
        var entity = await _materialValuationRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktMaterialValuationDto>();
    }

    /// <summary>
    /// 获取物料评估选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMaterialValuationOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktMaterialValuation>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.PeriodCode != null && x.PeriodCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _materialValuationRepository.GetListAsync(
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
    /// 创建物料评估
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaterialValuationDto> CreateMaterialValuationAsync(TaktMaterialValuationCreateDto dto)
    {
        var entity = dto.Adapt<TaktMaterialValuation>();
        var isUnique_ix_material_valuation_unique = await _uniqueValidator.IsUniqueAsync(
            _materialValuationRepository,
            x => x.PlantCode == entity.PlantCode
                && x.MaterialCode == entity.MaterialCode
                && x.PeriodCode == entity.PeriodCode);
        if (!isUnique_ix_material_valuation_unique)
        {
            throw new TaktBusinessException("物料评估的PlantCode、MaterialCode、PeriodCode已存在");
        }
        entity = await _materialValuationRepository.CreateAsync(entity);
        return await GetMaterialValuationByIdAsync(entity.Id) ?? entity.Adapt<TaktMaterialValuationDto>();
    }

    /// <summary>
    /// 更新物料评估
    /// </summary>
    /// <param name="id">物料评估ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaterialValuationDto> UpdateMaterialValuationAsync(long id, TaktMaterialValuationUpdateDto dto)
    {
        var entity = await _materialValuationRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("物料评估不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_material_valuation_unique = await _uniqueValidator.IsUniqueAsync(
            _materialValuationRepository,
            x => x.PlantCode == entity.PlantCode
                && x.MaterialCode == entity.MaterialCode
                && x.PeriodCode == entity.PeriodCode,
            id);
        if (!isUnique_ix_material_valuation_unique)
        {
            throw new TaktBusinessException("物料评估的PlantCode、MaterialCode、PeriodCode已存在");
        }
        await _materialValuationRepository.UpdateAsync(entity);
        return await GetMaterialValuationByIdAsync(id) ?? throw new TaktBusinessException("物料评估不存在");
    }

    /// <summary>
    /// 删除物料评估
    /// </summary>
    /// <param name="id">物料评估ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMaterialValuationByIdAsync(long id)
    {
        var deleted = await _materialValuationRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("物料评估不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除物料评估
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMaterialValuationBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMaterialValuationByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMaterialValuationTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMaterialValuationTemplateDto>(
            sheetName ?? "MaterialValuationTpl",
            fileName ?? "物料评估导入模板.xlsx");
    }

    /// <summary>
    /// 导入物料评估
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMaterialValuationAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMaterialValuationImportDto>(fileStream, sheetName ?? "MaterialValuationTpl");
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
                var entity = rows[i].Adapt<TaktMaterialValuation>();
                var importKey = $"{entity.PlantCode}|{entity.MaterialCode}|{entity.PeriodCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、MaterialCode、PeriodCode）");
                }
                var isUnique_ix_material_valuation_unique = await _uniqueValidator.IsUniqueAsync(
                    _materialValuationRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.MaterialCode == entity.MaterialCode
                        && x.PeriodCode == entity.PeriodCode);
                if (!isUnique_ix_material_valuation_unique)
                {
                    throw new TaktBusinessException("物料评估的PlantCode、MaterialCode、PeriodCode已存在");
                }
                await _materialValuationRepository.CreateAsync(entity);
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
    /// 导出物料评估
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMaterialValuationAsync(TaktMaterialValuationQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktMaterialValuationQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMaterialValuationExportDto>(),
                sheetName ?? "MaterialValuation",
                fileName ?? "物料评估导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _materialValuationRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMaterialValuationExportDto>(),
                sheetName ?? "MaterialValuation",
                fileName ?? "物料评估导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktMaterialValuationExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "MaterialValuation",
            fileName ?? "物料评估导出.xlsx");
    }

    // ========================================
    // 扩展方法（保留）
    // ========================================

    /// <summary>
    /// 获取在库金额统计（数据看板；按会计期间汇总总价值，并按评估类别分项）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>在库金额统计</returns>
    public async Task<TaktMaterialMovingPriceStatDto> GetMaterialValuationStatAsync(TaktMaterialMovingPriceStatQueryDto queryDto)
    {
        ArgumentNullException.ThrowIfNull(queryDto);
        EnsureThreeLayerContext();
        var period = (queryDto.PeriodCode ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(period))
        {
            period = DateTime.Today.AddMonths(-1).ToString("yyyy-MM");
        }
        var tenantCode = CurrentTenantCode;
        var companyCode = CurrentCompanyCode;
        Expression<Func<TaktMaterialValuation, bool>> periodPredicate = x =>
            x.TenantCode == tenantCode
            && x.CompanyCode == companyCode
            && x.PeriodCode == period;
        var monthRowCount = await _materialValuationRepository.CountAsync(periodPredicate);
        var monthStockAmount = await _materialValuationRepository.SumAsync(x => x.TotalValue, periodPredicate);
        var valuationCodes = new[] { "Z792", "Z790", "Z300" };
        var byValuation = new List<TaktMaterialMovingPriceValuationAmountDto>(valuationCodes.Length);
        decimal classifiedSum = 0;
        foreach (var code in valuationCodes)
        {
            var codeLocal = code;
            Expression<Func<TaktMaterialValuation, bool>> codePredicate = x =>
                x.TenantCode == tenantCode
                && x.CompanyCode == companyCode
                && x.PeriodCode == period
                && x.ValuationCategory == codeLocal;
            var amount = await _materialValuationRepository.SumAsync(x => x.TotalValue, codePredicate);
            classifiedSum += amount;
            byValuation.Add(new TaktMaterialMovingPriceValuationAmountDto
            {
                Valuation = codeLocal,
                StockAmount = amount,
            });
        }
        var otherAmount = monthStockAmount - classifiedSum;
        if (otherAmount != 0)
        {
            byValuation.Add(new TaktMaterialMovingPriceValuationAmountDto
            {
                Valuation = "OTHER",
                StockAmount = otherAmount,
            });
        }
        return new TaktMaterialMovingPriceStatDto
        {
            StatMonth = period,
            MonthStockAmount = monthStockAmount,
            MonthRowCount = monthRowCount,
            ByValuation = byValuation,
        };
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建物料评估查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMaterialValuation, bool>> QueryExpression(TaktMaterialValuationQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMaterialValuation>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.PeriodCode != null && x.PeriodCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.MaterialDescription != null && x.MaterialDescription.Contains(keywords))
                || (x.PriceControl != null && x.PriceControl.Contains(keywords))
                || (x.CurrencyCode != null && x.CurrencyCode.Contains(keywords))
                || (x.ValuationCategory != null && x.ValuationCategory.Contains(keywords))
                || (x.PriorPeriodPriceControl != null && x.PriorPeriodPriceControl.Contains(keywords))
                || (x.PriorPeriodValuationCategory != null && x.PriorPeriodValuationCategory.Contains(keywords))
                || (x.PriorYearPriceControl != null && x.PriorYearPriceControl.Contains(keywords))
                || (x.PriorYearValuationCategory != null && x.PriorYearValuationCategory.Contains(keywords))
                || (x.ProductCostingCode != null && x.ProductCostingCode.Contains(keywords))
                || (x.CostEstimateCode != null && x.CostEstimateCode.Contains(keywords))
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

        if (queryDto?.TotalStock.HasValue == true)
        {
            var totalStock = queryDto.TotalStock.Value;
            exp = exp.And(x => x.TotalStock == totalStock);
        }

        if (queryDto?.TotalValue.HasValue == true)
        {
            var totalValue = queryDto.TotalValue.Value;
            exp = exp.And(x => x.TotalValue == totalValue);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PriceControl))
        {
            var priceControl = queryDto.PriceControl;
            exp = exp.And(x => x.PriceControl != null && x.PriceControl.Contains(priceControl));
        }

        if (queryDto?.MovingAveragePrice.HasValue == true)
        {
            var movingAveragePrice = queryDto.MovingAveragePrice.Value;
            exp = exp.And(x => x.MovingAveragePrice == movingAveragePrice);
        }

        if (queryDto?.StandardPrice.HasValue == true)
        {
            var standardPrice = queryDto.StandardPrice.Value;
            exp = exp.And(x => x.StandardPrice == standardPrice);
        }

        if (queryDto?.PriceUnit.HasValue == true)
        {
            var priceUnit = queryDto.PriceUnit.Value;
            exp = exp.And(x => x.PriceUnit == priceUnit);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CurrencyCode))
        {
            var currencyCode = queryDto.CurrencyCode;
            exp = exp.And(x => x.CurrencyCode != null && x.CurrencyCode.Contains(currencyCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ValuationCategory))
        {
            var valuationCategory = queryDto.ValuationCategory;
            exp = exp.And(x => x.ValuationCategory != null && x.ValuationCategory.Contains(valuationCategory));
        }

        if (queryDto?.PriorPeriodTotalStock.HasValue == true)
        {
            var priorPeriodTotalStock = queryDto.PriorPeriodTotalStock.Value;
            exp = exp.And(x => x.PriorPeriodTotalStock == priorPeriodTotalStock);
        }

        if (queryDto?.PriorPeriodTotalValue.HasValue == true)
        {
            var priorPeriodTotalValue = queryDto.PriorPeriodTotalValue.Value;
            exp = exp.And(x => x.PriorPeriodTotalValue == priorPeriodTotalValue);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PriorPeriodPriceControl))
        {
            var priorPeriodPriceControl = queryDto.PriorPeriodPriceControl;
            exp = exp.And(x => x.PriorPeriodPriceControl != null && x.PriorPeriodPriceControl.Contains(priorPeriodPriceControl));
        }

        if (queryDto?.PriorPeriodMovingAveragePrice.HasValue == true)
        {
            var priorPeriodMovingAveragePrice = queryDto.PriorPeriodMovingAveragePrice.Value;
            exp = exp.And(x => x.PriorPeriodMovingAveragePrice == priorPeriodMovingAveragePrice);
        }

        if (queryDto?.PriorPeriodStandardPrice.HasValue == true)
        {
            var priorPeriodStandardPrice = queryDto.PriorPeriodStandardPrice.Value;
            exp = exp.And(x => x.PriorPeriodStandardPrice == priorPeriodStandardPrice);
        }

        if (queryDto?.PriorPeriodPriceUnit.HasValue == true)
        {
            var priorPeriodPriceUnit = queryDto.PriorPeriodPriceUnit.Value;
            exp = exp.And(x => x.PriorPeriodPriceUnit == priorPeriodPriceUnit);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PriorPeriodValuationCategory))
        {
            var priorPeriodValuationCategory = queryDto.PriorPeriodValuationCategory;
            exp = exp.And(x => x.PriorPeriodValuationCategory != null && x.PriorPeriodValuationCategory.Contains(priorPeriodValuationCategory));
        }

        if (queryDto?.PriorYearTotalStock.HasValue == true)
        {
            var priorYearTotalStock = queryDto.PriorYearTotalStock.Value;
            exp = exp.And(x => x.PriorYearTotalStock == priorYearTotalStock);
        }

        if (queryDto?.PriorYearTotalValue.HasValue == true)
        {
            var priorYearTotalValue = queryDto.PriorYearTotalValue.Value;
            exp = exp.And(x => x.PriorYearTotalValue == priorYearTotalValue);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PriorYearPriceControl))
        {
            var priorYearPriceControl = queryDto.PriorYearPriceControl;
            exp = exp.And(x => x.PriorYearPriceControl != null && x.PriorYearPriceControl.Contains(priorYearPriceControl));
        }

        if (queryDto?.PriorYearMovingAveragePrice.HasValue == true)
        {
            var priorYearMovingAveragePrice = queryDto.PriorYearMovingAveragePrice.Value;
            exp = exp.And(x => x.PriorYearMovingAveragePrice == priorYearMovingAveragePrice);
        }

        if (queryDto?.PriorYearStandardPrice.HasValue == true)
        {
            var priorYearStandardPrice = queryDto.PriorYearStandardPrice.Value;
            exp = exp.And(x => x.PriorYearStandardPrice == priorYearStandardPrice);
        }

        if (queryDto?.PriorYearPriceUnit.HasValue == true)
        {
            var priorYearPriceUnit = queryDto.PriorYearPriceUnit.Value;
            exp = exp.And(x => x.PriorYearPriceUnit == priorYearPriceUnit);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PriorYearValuationCategory))
        {
            var priorYearValuationCategory = queryDto.PriorYearValuationCategory;
            exp = exp.And(x => x.PriorYearValuationCategory != null && x.PriorYearValuationCategory.Contains(priorYearValuationCategory));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ProductCostingCode))
        {
            var productCostingCode = queryDto.ProductCostingCode;
            exp = exp.And(x => x.ProductCostingCode != null && x.ProductCostingCode.Contains(productCostingCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CostEstimateCode))
        {
            var costEstimateCode = queryDto.CostEstimateCode;
            exp = exp.And(x => x.CostEstimateCode != null && x.CostEstimateCode.Contains(costEstimateCode));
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

        if (queryDto?.LastPriceChangeDateStart.HasValue == true)
        {
            var lastPriceChangeDateStart = queryDto.LastPriceChangeDateStart.Value;
            exp = exp.And(x => x.LastPriceChangeDate >= lastPriceChangeDateStart);
        }

        if (queryDto?.LastPriceChangeDateEnd.HasValue == true)
        {
            var lastPriceChangeDateEnd = queryDto.LastPriceChangeDateEnd.Value;
            exp = exp.And(x => x.LastPriceChangeDate <= lastPriceChangeDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktMaterialValuationQueryDto? queryDto)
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
        if (queryDto.TotalStock.HasValue)
        {
            return true;
        }
        if (queryDto.TotalValue.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PriceControl))
        {
            return true;
        }
        if (queryDto.MovingAveragePrice.HasValue)
        {
            return true;
        }
        if (queryDto.StandardPrice.HasValue)
        {
            return true;
        }
        if (queryDto.PriceUnit.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CurrencyCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ValuationCategory))
        {
            return true;
        }
        if (queryDto.PriorPeriodTotalStock.HasValue)
        {
            return true;
        }
        if (queryDto.PriorPeriodTotalValue.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PriorPeriodPriceControl))
        {
            return true;
        }
        if (queryDto.PriorPeriodMovingAveragePrice.HasValue)
        {
            return true;
        }
        if (queryDto.PriorPeriodStandardPrice.HasValue)
        {
            return true;
        }
        if (queryDto.PriorPeriodPriceUnit.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PriorPeriodValuationCategory))
        {
            return true;
        }
        if (queryDto.PriorYearTotalStock.HasValue)
        {
            return true;
        }
        if (queryDto.PriorYearTotalValue.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PriorYearPriceControl))
        {
            return true;
        }
        if (queryDto.PriorYearMovingAveragePrice.HasValue)
        {
            return true;
        }
        if (queryDto.PriorYearStandardPrice.HasValue)
        {
            return true;
        }
        if (queryDto.PriorYearPriceUnit.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PriorYearValuationCategory))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProductCostingCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CostEstimateCode))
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
        if (queryDto.LastPriceChangeDateStart.HasValue || queryDto.LastPriceChangeDateEnd.HasValue)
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
