// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Controlling
// 文件名称：TaktMaterialCostService.cs
// 创建时间：2026-12-03
// 创建人：Takt365(Cursor AI)
// 功能描述：材料费应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Accounting.Controlling;
using Takt.Domain.Entities.Accounting.Controlling;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Accounting.Controlling;

/// <summary>
/// 材料费应用服务
/// </summary>
public class TaktMaterialCostService : TaktServiceBase, ITaktMaterialCostService
{
    private readonly ITaktCompanyRepository<TaktMaterialCost> _materialCostRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="materialCostRepository">材料费仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMaterialCostService(
        ITaktCompanyRepository<TaktMaterialCost> materialCostRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _materialCostRepository = materialCostRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取材料费列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMaterialCostDto>> GetMaterialCostListAsync(TaktMaterialCostQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMaterialCostDto>.Create(
                new List<TaktMaterialCostDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _materialCostRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMaterialCostDto>.Create(
            data.Adapt<List<TaktMaterialCostDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取材料费
    /// </summary>
    /// <param name="id">材料费ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaterialCostDto?> GetMaterialCostByIdAsync(long id)
    {
        var entity = await _materialCostRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktMaterialCostDto>();
    }

    /// <summary>
    /// 获取材料费选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMaterialCostOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktMaterialCost>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.PeriodCode != null && x.PeriodCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _materialCostRepository.GetListAsync(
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
    /// 创建材料费
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaterialCostDto> CreateMaterialCostAsync(TaktMaterialCostCreateDto dto)
    {
        var entity = dto.Adapt<TaktMaterialCost>();
        var isUnique_ix_takt_accounting_controlling_material_cost_unique = await _uniqueValidator.IsUniqueAsync(
            _materialCostRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PeriodCode == entity.PeriodCode
                && x.CustomerCode == entity.CustomerCode
                && x.ProfitCenterCode == entity.ProfitCenterCode
                && x.ModelCode == entity.ModelCode
                && x.MaterialCode == entity.MaterialCode);
        if (!isUnique_ix_takt_accounting_controlling_material_cost_unique)
        {
            throw new TaktBusinessException("材料费的PlantCode、PeriodCode、CustomerCode、ProfitCenterCode、ModelCode、MaterialCode已存在");
        }
        entity = await _materialCostRepository.CreateAsync(entity);
        return await GetMaterialCostByIdAsync(entity.Id) ?? entity.Adapt<TaktMaterialCostDto>();
    }

    /// <summary>
    /// 更新材料费
    /// </summary>
    /// <param name="id">材料费ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMaterialCostDto> UpdateMaterialCostAsync(long id, TaktMaterialCostUpdateDto dto)
    {
        var entity = await _materialCostRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("材料费不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_accounting_controlling_material_cost_unique = await _uniqueValidator.IsUniqueAsync(
            _materialCostRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PeriodCode == entity.PeriodCode
                && x.CustomerCode == entity.CustomerCode
                && x.ProfitCenterCode == entity.ProfitCenterCode
                && x.ModelCode == entity.ModelCode
                && x.MaterialCode == entity.MaterialCode,
            id);
        if (!isUnique_ix_takt_accounting_controlling_material_cost_unique)
        {
            throw new TaktBusinessException("材料费的PlantCode、PeriodCode、CustomerCode、ProfitCenterCode、ModelCode、MaterialCode已存在");
        }
        await _materialCostRepository.UpdateAsync(entity);
        return await GetMaterialCostByIdAsync(id) ?? throw new TaktBusinessException("材料费不存在");
    }

    /// <summary>
    /// 删除材料费
    /// </summary>
    /// <param name="id">材料费ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMaterialCostByIdAsync(long id)
    {
        var deleted = await _materialCostRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("材料费不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除材料费
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMaterialCostBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMaterialCostByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMaterialCostTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMaterialCostTemplateDto>(
            sheetName ?? "MaterialCostTpl",
            fileName ?? "材料费导入模板.xlsx");
    }

    /// <summary>
    /// 导入材料费
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMaterialCostAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMaterialCostImportDto>(fileStream, sheetName ?? "MaterialCostTpl");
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
                var entity = rows[i].Adapt<TaktMaterialCost>();
                var importKey = $"{entity.PlantCode}|{entity.PeriodCode}|{entity.CustomerCode}|{entity.ProfitCenterCode}|{entity.ModelCode}|{entity.MaterialCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、PeriodCode、CustomerCode、ProfitCenterCode、ModelCode、MaterialCode）");
                }
                var isUnique_ix_takt_accounting_controlling_material_cost_unique = await _uniqueValidator.IsUniqueAsync(
                    _materialCostRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.PeriodCode == entity.PeriodCode
                        && x.CustomerCode == entity.CustomerCode
                        && x.ProfitCenterCode == entity.ProfitCenterCode
                        && x.ModelCode == entity.ModelCode
                        && x.MaterialCode == entity.MaterialCode);
                if (!isUnique_ix_takt_accounting_controlling_material_cost_unique)
                {
                    throw new TaktBusinessException("材料费的PlantCode、PeriodCode、CustomerCode、ProfitCenterCode、ModelCode、MaterialCode已存在");
                }
                await _materialCostRepository.CreateAsync(entity);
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
    /// 导出材料费。同一工作簿三张表：客户+利润中心+机种、再加物料编码、总表明细。
    /// 汇总按工厂与会计期间分开，数量与金额求和，比率按汇总后的总材料费 ÷ 交易金额重算。
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">保留参数；工作表名固定</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMaterialCostAsync(TaktMaterialCostQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        _ = sheetName;
        var queryDto = query ?? new TaktMaterialCostQueryDto();
        var rows = new List<TaktMaterialCost>();
        if (HasAnyListQueryFilter(queryDto))
        {
            rows = await _materialCostRepository.GetListAsync(QueryExpression(queryDto)) ?? new List<TaktMaterialCost>();
        }
        var ordered = rows
            .OrderBy(x => x.PeriodCode)
            .ThenBy(x => x.PlantCode)
            .ThenBy(x => x.CustomerCode)
            .ThenBy(x => x.ProfitCenterCode)
            .ThenBy(x => x.ModelCode)
            .ThenBy(x => x.MaterialCode)
            .ToList();
        var sheets = new List<TaktExcelDictionarySheet>
        {
            BuildModelSummarySheet(ordered),
            BuildMaterialSummarySheet(ordered),
            BuildFullSheet(ordered),
        };
        return await TaktExcelHelper.ExportDictionarySheetsAsync(sheets, fileName ?? "材料费导出");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建材料费查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMaterialCost, bool>> QueryExpression(TaktMaterialCostQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMaterialCost>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.PeriodCode != null && x.PeriodCode.Contains(keywords))
                || (x.CustomerCode != null && x.CustomerCode.Contains(keywords))
                || (x.ProfitCenterCode != null && x.ProfitCenterCode.Contains(keywords))
                || (x.ModelCode != null && x.ModelCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.MaterialDescription != null && x.MaterialDescription.Contains(keywords))
                || (x.MaterialType != null && x.MaterialType.Contains(keywords))
                || (x.DiscontinuedStatus != null && x.DiscontinuedStatus.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.CustomerCode))
        {
            var customerCode = queryDto.CustomerCode;
            exp = exp.And(x => x.CustomerCode != null && x.CustomerCode.Contains(customerCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ProfitCenterCode))
        {
            var profitCenterCode = queryDto.ProfitCenterCode;
            exp = exp.And(x => x.ProfitCenterCode != null && x.ProfitCenterCode.Contains(profitCenterCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ModelCode))
        {
            var modelCode = queryDto.ModelCode;
            exp = exp.And(x => x.ModelCode != null && x.ModelCode.Contains(modelCode));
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

        if (queryDto?.TransactionQuantity.HasValue == true)
        {
            var transactionQuantity = queryDto.TransactionQuantity.Value;
            exp = exp.And(x => x.TransactionQuantity == transactionQuantity);
        }

        if (queryDto?.TransactionAmount.HasValue == true)
        {
            var transactionAmount = queryDto.TransactionAmount.Value;
            exp = exp.And(x => x.TransactionAmount == transactionAmount);
        }

        if (queryDto?.UnitBomCost.HasValue == true)
        {
            var unitBomCost = queryDto.UnitBomCost.Value;
            exp = exp.And(x => x.UnitBomCost == unitBomCost);
        }

        if (queryDto?.TotalMaterialCost.HasValue == true)
        {
            var totalMaterialCost = queryDto.TotalMaterialCost.Value;
            exp = exp.And(x => x.TotalMaterialCost == totalMaterialCost);
        }

        if (queryDto?.MaterialCostRate.HasValue == true)
        {
            var materialCostRate = queryDto.MaterialCostRate.Value;
            exp = exp.And(x => x.MaterialCostRate == materialCostRate);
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
    private static bool HasAnyListQueryFilter(TaktMaterialCostQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.CustomerCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProfitCenterCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ModelCode))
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
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DiscontinuedStatus))
        {
            return true;
        }
        if (queryDto.TransactionQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.TransactionAmount.HasValue)
        {
            return true;
        }
        if (queryDto.UnitBomCost.HasValue)
        {
            return true;
        }
        if (queryDto.TotalMaterialCost.HasValue)
        {
            return true;
        }
        if (queryDto.MaterialCostRate.HasValue)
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

    /// <summary>
    /// 客户、利润中心、机种汇总表
    /// </summary>
    /// <param name="rows">已按维度排序的材料费行</param>
    /// <returns>工作表</returns>
    private static TaktExcelDictionarySheet BuildModelSummarySheet(IReadOnlyList<TaktMaterialCost> rows)
    {
        var data = rows
            .GroupBy(x => (
                Period: x.PeriodCode ?? string.Empty,
                Plant: x.PlantCode ?? string.Empty,
                Customer: x.CustomerCode ?? string.Empty,
                Profit: x.ProfitCenterCode ?? string.Empty,
                Model: x.ModelCode ?? string.Empty))
            .OrderBy(g => g.Key.Period)
            .ThenBy(g => g.Key.Plant)
            .ThenBy(g => g.Key.Customer)
            .ThenBy(g => g.Key.Profit)
            .ThenBy(g => g.Key.Model)
            .Select(g =>
            {
                var measures = Summarize(g);
                return (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["accountingPeriod"] = g.Key.Period,
                    ["plantCode"] = g.Key.Plant,
                    ["customerCode"] = g.Key.Customer,
                    ["profitCenterCode"] = g.Key.Profit,
                    ["modelCode"] = g.Key.Model,
                    ["transactionQuantity"] = measures.Quantity,
                    ["transactionAmount"] = measures.Amount,
                    ["unitBomCost"] = measures.UnitBomCost,
                    ["totalMaterialCost"] = measures.TotalMaterialCost,
                    ["materialCostRate"] = measures.Rate,
                };
            })
            .ToList();
        return CreateSheet(
            "客户利润中心机种",
            ["accountingPeriod", "plantCode", "customerCode", "profitCenterCode", "modelCode", "transactionQuantity", "transactionAmount", "unitBomCost", "totalMaterialCost", "materialCostRate"],
            ["会计期间", "工厂代码", "客户编码", "利润中心", "机种编码", "交易数量", "交易金额", "单位BOM成本", "总材料费", "材料费比率"],
            data);
    }

    /// <summary>
    /// 客户、利润中心、机种、物料编码汇总表
    /// </summary>
    /// <param name="rows">已按维度排序的材料费行</param>
    /// <returns>工作表</returns>
    private static TaktExcelDictionarySheet BuildMaterialSummarySheet(IReadOnlyList<TaktMaterialCost> rows)
    {
        var data = rows
            .GroupBy(x => (
                Period: x.PeriodCode ?? string.Empty,
                Plant: x.PlantCode ?? string.Empty,
                Customer: x.CustomerCode ?? string.Empty,
                Profit: x.ProfitCenterCode ?? string.Empty,
                Model: x.ModelCode ?? string.Empty,
                Material: x.MaterialCode ?? string.Empty))
            .OrderBy(g => g.Key.Period)
            .ThenBy(g => g.Key.Plant)
            .ThenBy(g => g.Key.Customer)
            .ThenBy(g => g.Key.Profit)
            .ThenBy(g => g.Key.Model)
            .ThenBy(g => g.Key.Material)
            .Select(g =>
            {
                var measures = Summarize(g);
                return (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["accountingPeriod"] = g.Key.Period,
                    ["plantCode"] = g.Key.Plant,
                    ["customerCode"] = g.Key.Customer,
                    ["profitCenterCode"] = g.Key.Profit,
                    ["modelCode"] = g.Key.Model,
                    ["materialCode"] = g.Key.Material,
                    ["materialDescription"] = FirstText(g, x => x.MaterialDescription),
                    ["materialType"] = FirstText(g, x => x.MaterialType),
                    ["discontinuedStatus"] = FirstText(g, x => x.DiscontinuedStatus),
                    ["transactionQuantity"] = measures.Quantity,
                    ["transactionAmount"] = measures.Amount,
                    ["unitBomCost"] = measures.UnitBomCost,
                    ["totalMaterialCost"] = measures.TotalMaterialCost,
                    ["materialCostRate"] = measures.Rate,
                };
            })
            .ToList();
        return CreateSheet(
            "客户利润中心机种物料",
            [
                "accountingPeriod", "plantCode", "customerCode", "profitCenterCode", "modelCode",
                "materialCode", "materialDescription", "materialType", "discontinuedStatus",
                "transactionQuantity", "transactionAmount", "unitBomCost", "totalMaterialCost", "materialCostRate",
            ],
            [
                "会计期间", "工厂代码", "客户编码", "利润中心", "机种编码",
                "物料编码", "物料描述", "物料类型", "停产状态",
                "交易数量", "交易金额", "单位BOM成本", "总材料费", "材料费比率",
            ],
            data);
    }

    /// <summary>
    /// 材料费总表（明细行，不汇总）
    /// </summary>
    /// <param name="rows">已排序的材料费行</param>
    /// <returns>工作表</returns>
    private static TaktExcelDictionarySheet BuildFullSheet(IReadOnlyList<TaktMaterialCost> rows)
    {
        var data = rows.Select(x => (IReadOnlyDictionary<string, object?>)new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["materialCostId"] = x.Id.ToString(),
            ["companyCode"] = x.CompanyCode,
            ["plantCode"] = x.PlantCode,
            ["cultureCode"] = x.CultureCode,
            ["accountingPeriod"] = x.PeriodCode,
            ["customerCode"] = x.CustomerCode,
            ["profitCenterCode"] = x.ProfitCenterCode,
            ["modelCode"] = x.ModelCode,
            ["materialCode"] = x.MaterialCode,
            ["materialDescription"] = x.MaterialDescription,
            ["materialType"] = x.MaterialType,
            ["discontinuedStatus"] = x.DiscontinuedStatus,
            ["transactionQuantity"] = x.TransactionQuantity,
            ["transactionAmount"] = x.TransactionAmount,
            ["unitBomCost"] = x.UnitBomCost,
            ["totalMaterialCost"] = x.TotalMaterialCost,
            ["materialCostRate"] = x.MaterialCostRate,
            ["extField"] = x.ExtField,
            ["remark"] = x.Remark,
            ["createdAt"] = x.CreatedAt,
        }).ToList();
        return CreateSheet(
            "总表",
            [
                "materialCostId", "companyCode", "plantCode", "cultureCode", "accountingPeriod",
                "customerCode", "profitCenterCode", "modelCode", "materialCode", "materialDescription",
                "materialType", "discontinuedStatus", "transactionQuantity", "transactionAmount",
                "unitBomCost", "totalMaterialCost", "materialCostRate", "extField", "remark", "createdAt",
            ],
            [
                "主键", "公司代码", "工厂代码", "区域文化", "会计期间",
                "客户编码", "利润中心", "机种编码", "物料编码", "物料描述",
                "物料类型", "停产状态", "交易数量", "交易金额",
                "单位BOM成本", "总材料费", "材料费比率", "扩展字段", "备注", "创建时间",
            ],
            data);
    }

    /// <summary>
    /// 组装一张字典工作表
    /// </summary>
    /// <param name="sheetName">工作表名</param>
    /// <param name="keys">列键</param>
    /// <param name="labels">列标题</param>
    /// <param name="rows">数据行</param>
    /// <returns>工作表</returns>
    private static TaktExcelDictionarySheet CreateSheet(
        string sheetName,
        string[] keys,
        string[] labels,
        List<IReadOnlyDictionary<string, object?>> rows)
    {
        return new TaktExcelDictionarySheet
        {
            SheetName = sheetName,
            ColumnKeys = keys,
            ColumnLabels = labels,
            Rows = rows,
        };
    }

    /// <summary>
    /// 汇总数量、金额与总材料费，并重算单位 BOM 成本与比率
    /// </summary>
    /// <param name="rows">同一分组的材料费行</param>
    /// <returns>五位小数的汇总值</returns>
    private static (decimal Quantity, decimal Amount, decimal TotalMaterialCost, decimal UnitBomCost, decimal Rate) Summarize(
        IEnumerable<TaktMaterialCost> rows)
    {
        var list = rows as IList<TaktMaterialCost> ?? rows.ToList();
        var quantity = Round5(list.Sum(x => x.TransactionQuantity));
        var amount = Round5(list.Sum(x => x.TransactionAmount));
        var total = Round5(list.Sum(x => x.TotalMaterialCost));
        var distinctUnits = list.Select(x => x.UnitBomCost).Distinct().Take(2).ToList();
        var unit = distinctUnits.Count == 1
            ? Round5(distinctUnits[0])
            : quantity == 0m ? 0m : Round5(total / quantity);
        var rate = amount == 0m ? 0m : Round5(total / amount * 100m);
        return (quantity, amount, total, unit, rate);
    }

    /// <summary>
    /// 取分组内第一个非空文本
    /// </summary>
    /// <param name="rows">分组行</param>
    /// <param name="pick">取值</param>
    /// <returns>文本；全空时为空字符串</returns>
    private static string FirstText(IEnumerable<TaktMaterialCost> rows, Func<TaktMaterialCost, string?> pick)
    {
        foreach (var row in rows)
        {
            var text = pick(row)?.Trim();
            if (!string.IsNullOrEmpty(text))
            {
                return text;
            }
        }
        return string.Empty;
    }

    /// <summary>
    /// 保留 5 位小数
    /// </summary>
    /// <param name="value">原值</param>
    /// <returns>五位小数</returns>
    private static decimal Round5(decimal value)
    {
        return Math.Round(value, 5, MidpointRounding.AwayFromZero);
    }
}
