// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Controlling
// 文件名称：TaktStandardWageRateService.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：标准工资率应用服务实现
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
/// 标准工资率应用服务
/// </summary>
public class TaktStandardWageRateService : TaktServiceBase, ITaktStandardWageRateService
{
    private readonly ITaktCompanyRepository<TaktStandardWageRate> _standardWageRateRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="standardWageRateRepository">标准工资率仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktStandardWageRateService(
        ITaktCompanyRepository<TaktStandardWageRate> standardWageRateRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _standardWageRateRepository = standardWageRateRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取标准工资率列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktStandardWageRateDto>> GetStandardWageRateListAsync(TaktStandardWageRateQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktStandardWageRateDto>.Create(
                new List<TaktStandardWageRateDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _standardWageRateRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktStandardWageRateDto>.Create(
            data.Adapt<List<TaktStandardWageRateDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取标准工资率
    /// </summary>
    /// <param name="id">标准工资率ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktStandardWageRateDto?> GetStandardWageRateByIdAsync(long id)
    {
        var entity = await _standardWageRateRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktStandardWageRateDto>();
    }

    /// <summary>
    /// 获取标准工资率选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetStandardWageRateOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktStandardWageRate>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.YearMonth != null && x.YearMonth.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _standardWageRateRepository.GetListAsync(
            predicate,
            x => x.YearMonth ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.YearMonth,
            DictLabel = e.YearMonth,
        }).ToList();
    }

    /// <summary>
    /// 创建标准工资率
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktStandardWageRateDto> CreateStandardWageRateAsync(TaktStandardWageRateCreateDto dto)
    {
        var entity = dto.Adapt<TaktStandardWageRate>();
        ApplyStandardWageRateFormulas(entity);
        var isUnique_ix_standard_wage_rate_unique = await _uniqueValidator.IsUniqueAsync(
            _standardWageRateRepository,
            x => x.PlantCode == entity.PlantCode
                && x.YearMonth == entity.YearMonth);
        if (!isUnique_ix_standard_wage_rate_unique)
        {
            throw new TaktBusinessException("标准工资率的PlantCode、YearMonth已存在");
        }
        entity = await _standardWageRateRepository.CreateAsync(entity);
        return await GetStandardWageRateByIdAsync(entity.Id) ?? entity.Adapt<TaktStandardWageRateDto>();
    }

    /// <summary>
    /// 更新标准工资率
    /// </summary>
    /// <param name="id">标准工资率ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktStandardWageRateDto> UpdateStandardWageRateAsync(long id, TaktStandardWageRateUpdateDto dto)
    {
        var entity = await _standardWageRateRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("标准工资率不存在");
        }
        dto.Adapt(entity);
        ApplyStandardWageRateFormulas(entity);
        var isUnique_ix_standard_wage_rate_unique = await _uniqueValidator.IsUniqueAsync(
            _standardWageRateRepository,
            x => x.PlantCode == entity.PlantCode
                && x.YearMonth == entity.YearMonth,
            id);
        if (!isUnique_ix_standard_wage_rate_unique)
        {
            throw new TaktBusinessException("标准工资率的PlantCode、YearMonth已存在");
        }
        await _standardWageRateRepository.UpdateAsync(entity);
        return await GetStandardWageRateByIdAsync(id) ?? throw new TaktBusinessException("标准工资率不存在");
    }

    /// <summary>
    /// 删除标准工资率
    /// </summary>
    /// <param name="id">标准工资率ID</param>
    /// <returns>任务</returns>
    public async Task DeleteStandardWageRateByIdAsync(long id)
    {
        var deleted = await _standardWageRateRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("标准工资率不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除标准工资率
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteStandardWageRateBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteStandardWageRateByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetStandardWageRateTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktStandardWageRateTemplateDto>(
            sheetName ?? "StandardWageRateTpl",
            fileName ?? "标准工资率导入模板.xlsx");
    }

    /// <summary>
    /// 导入标准工资率
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportStandardWageRateAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktStandardWageRateImportDto>(fileStream, sheetName ?? "StandardWageRateTpl");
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
                var entity = rows[i].Adapt<TaktStandardWageRate>();
                ApplyStandardWageRateFormulas(entity);
                var importKey = $"{entity.PlantCode}|{entity.YearMonth}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、YearMonth）");
                }
                var isUnique_ix_standard_wage_rate_unique = await _uniqueValidator.IsUniqueAsync(
                    _standardWageRateRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.YearMonth == entity.YearMonth);
                if (!isUnique_ix_standard_wage_rate_unique)
                {
                    throw new TaktBusinessException("标准工资率的PlantCode、YearMonth已存在");
                }
                await _standardWageRateRepository.CreateAsync(entity);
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
    /// 导出标准工资率
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportStandardWageRateAsync(TaktStandardWageRateQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktStandardWageRateQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktStandardWageRateExportDto>(),
                sheetName ?? "StandardWageRate",
                fileName ?? "标准工资率导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _standardWageRateRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktStandardWageRateExportDto>(),
                sheetName ?? "StandardWageRate",
                fileName ?? "标准工资率导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktStandardWageRateExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "StandardWageRate",
            fileName ?? "标准工资率导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建标准工资率查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktStandardWageRate, bool>> QueryExpression(TaktStandardWageRateQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktStandardWageRate>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.YearMonth != null && x.YearMonth.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.YearMonth))
        {
            var yearMonth = queryDto.YearMonth;
            exp = exp.And(x => x.YearMonth != null && x.YearMonth.Contains(yearMonth));
        }

        if (queryDto?.WorkingDays.HasValue == true)
        {
            var workingDays = queryDto.WorkingDays.Value;
            exp = exp.And(x => x.WorkingDays == workingDays);
        }

        if (queryDto?.SalesAmount.HasValue == true)
        {
            var salesAmount = queryDto.SalesAmount.Value;
            exp = exp.And(x => x.SalesAmount == salesAmount);
        }

        if (queryDto?.DirectLaborCount.HasValue == true)
        {
            var directLaborCount = queryDto.DirectLaborCount.Value;
            exp = exp.And(x => x.DirectLaborCount == directLaborCount);
        }

        if (queryDto?.DirectLaborWage.HasValue == true)
        {
            var directLaborWage = queryDto.DirectLaborWage.Value;
            exp = exp.And(x => x.DirectLaborWage == directLaborWage);
        }

        if (queryDto?.DirectOvertimeHours.HasValue == true)
        {
            var directOvertimeHours = queryDto.DirectOvertimeHours.Value;
            exp = exp.And(x => x.DirectOvertimeHours == directOvertimeHours);
        }

        if (queryDto?.DirectOvertimeTotal.HasValue == true)
        {
            var directOvertimeTotal = queryDto.DirectOvertimeTotal.Value;
            exp = exp.And(x => x.DirectOvertimeTotal == directOvertimeTotal);
        }

        if (queryDto?.DirectLaborCost.HasValue == true)
        {
            var directLaborCost = queryDto.DirectLaborCost.Value;
            exp = exp.And(x => x.DirectLaborCost == directLaborCost);
        }

        if (queryDto?.DirectWageRate.HasValue == true)
        {
            var directWageRate = queryDto.DirectWageRate.Value;
            exp = exp.And(x => x.DirectWageRate == directWageRate);
        }

        if (queryDto?.IndirectLaborCount.HasValue == true)
        {
            var indirectLaborCount = queryDto.IndirectLaborCount.Value;
            exp = exp.And(x => x.IndirectLaborCount == indirectLaborCount);
        }

        if (queryDto?.IndirectLaborWage.HasValue == true)
        {
            var indirectLaborWage = queryDto.IndirectLaborWage.Value;
            exp = exp.And(x => x.IndirectLaborWage == indirectLaborWage);
        }

        if (queryDto?.IndirectOvertimeHours.HasValue == true)
        {
            var indirectOvertimeHours = queryDto.IndirectOvertimeHours.Value;
            exp = exp.And(x => x.IndirectOvertimeHours == indirectOvertimeHours);
        }

        if (queryDto?.IndirectOvertimeTotal.HasValue == true)
        {
            var indirectOvertimeTotal = queryDto.IndirectOvertimeTotal.Value;
            exp = exp.And(x => x.IndirectOvertimeTotal == indirectOvertimeTotal);
        }

        if (queryDto?.IndirectLaborCost.HasValue == true)
        {
            var indirectLaborCost = queryDto.IndirectLaborCost.Value;
            exp = exp.And(x => x.IndirectLaborCost == indirectLaborCost);
        }

        if (queryDto?.IndirectWageRate.HasValue == true)
        {
            var indirectWageRate = queryDto.IndirectWageRate.Value;
            exp = exp.And(x => x.IndirectWageRate == indirectWageRate);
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
    private static bool HasAnyListQueryFilter(TaktStandardWageRateQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.YearMonth))
        {
            return true;
        }
        if (queryDto.WorkingDays.HasValue)
        {
            return true;
        }
        if (queryDto.SalesAmount.HasValue)
        {
            return true;
        }
        if (queryDto.DirectLaborCount.HasValue)
        {
            return true;
        }
        if (queryDto.DirectLaborWage.HasValue)
        {
            return true;
        }
        if (queryDto.DirectOvertimeHours.HasValue)
        {
            return true;
        }
        if (queryDto.DirectOvertimeTotal.HasValue)
        {
            return true;
        }
        if (queryDto.DirectLaborCost.HasValue)
        {
            return true;
        }
        if (queryDto.DirectWageRate.HasValue)
        {
            return true;
        }
        if (queryDto.IndirectLaborCount.HasValue)
        {
            return true;
        }
        if (queryDto.IndirectLaborWage.HasValue)
        {
            return true;
        }
        if (queryDto.IndirectOvertimeHours.HasValue)
        {
            return true;
        }
        if (queryDto.IndirectOvertimeTotal.HasValue)
        {
            return true;
        }
        if (queryDto.IndirectLaborCost.HasValue)
        {
            return true;
        }
        if (queryDto.IndirectWageRate.HasValue)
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
    /// 按公式回填直接/间接人工费与工资率。
    /// 直接人工费 = 直接工资 + 直接加班总额；间接人工费 = 间接工资 + 间接加班总额；
    /// 工资率 = 人工费 ÷ 销售额（销售额为 0 时取 0）。
    /// </summary>
    /// <param name="entity">标准工资率实体</param>
    private static void ApplyStandardWageRateFormulas(TaktStandardWageRate entity)
    {
        entity.DirectLaborCost = entity.DirectLaborWage + entity.DirectOvertimeTotal;
        entity.IndirectLaborCost = entity.IndirectLaborWage + entity.IndirectOvertimeTotal;
        entity.DirectWageRate = entity.SalesAmount == 0m
            ? 0m
            : entity.DirectLaborCost / entity.SalesAmount;
        entity.IndirectWageRate = entity.SalesAmount == 0m
            ? 0m
            : entity.IndirectLaborCost / entity.SalesAmount;
    }
}
