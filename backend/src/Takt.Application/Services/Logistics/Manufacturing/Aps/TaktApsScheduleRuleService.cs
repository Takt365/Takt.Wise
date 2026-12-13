// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Aps
// 文件名称：TaktApsScheduleRuleService.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：APS排程规则应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Aps;
using Takt.Domain.Entities.Logistics.Manufacturing.Aps;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Aps;

/// <summary>
/// APS排程规则应用服务
/// </summary>
public class TaktApsScheduleRuleService : TaktServiceBase, ITaktApsScheduleRuleService
{
    private readonly ITaktCompanyRepository<TaktApsScheduleRule> _apsScheduleRuleRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="apsScheduleRuleRepository">APS排程规则仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktApsScheduleRuleService(
        ITaktCompanyRepository<TaktApsScheduleRule> apsScheduleRuleRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _apsScheduleRuleRepository = apsScheduleRuleRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取APS排程规则列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktApsScheduleRuleDto>> GetApsScheduleRuleListAsync(TaktApsScheduleRuleQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktApsScheduleRuleDto>.Create(
                new List<TaktApsScheduleRuleDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _apsScheduleRuleRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktApsScheduleRuleDto>.Create(
            data.Adapt<List<TaktApsScheduleRuleDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取APS排程规则
    /// </summary>
    /// <param name="id">APS排程规则ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsScheduleRuleDto?> GetApsScheduleRuleByIdAsync(long id)
    {
        var entity = await _apsScheduleRuleRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktApsScheduleRuleDto>();
    }

    /// <summary>
    /// 获取APS排程规则选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetApsScheduleRuleOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktApsScheduleRule>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.ScheduleRuleStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.ScheduleRuleCode != null && x.ScheduleRuleCode.Contains(normalizedKeyword!))
                || (x.ScheduleRuleName != null && x.ScheduleRuleName.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _apsScheduleRuleRepository.GetListAsync(
            predicate,
            x => x.ScheduleRuleName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.ScheduleRuleCode,
            DictLabel = e.ScheduleRuleName ?? e.ScheduleRuleCode,
        }).ToList();
    }

    /// <summary>
    /// 创建APS排程规则
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsScheduleRuleDto> CreateApsScheduleRuleAsync(TaktApsScheduleRuleCreateDto dto)
    {
        var entity = dto.Adapt<TaktApsScheduleRule>();
        var isUnique_ix_takt_logistics_manufacturing_aps_schedule_rule_unique = await _uniqueValidator.IsUniqueAsync(
            _apsScheduleRuleRepository,
            x => x.PlantCode == entity.PlantCode
                && x.ScheduleRuleCode == entity.ScheduleRuleCode);
        if (!isUnique_ix_takt_logistics_manufacturing_aps_schedule_rule_unique)
        {
            throw new TaktBusinessException("APS排程规则的PlantCode、ScheduleRuleCode已存在");
        }
        entity = await _apsScheduleRuleRepository.CreateAsync(entity);
        return await GetApsScheduleRuleByIdAsync(entity.Id) ?? entity.Adapt<TaktApsScheduleRuleDto>();
    }

    /// <summary>
    /// 更新APS排程规则
    /// </summary>
    /// <param name="id">APS排程规则ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsScheduleRuleDto> UpdateApsScheduleRuleAsync(long id, TaktApsScheduleRuleUpdateDto dto)
    {
        var entity = await _apsScheduleRuleRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("APS排程规则不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_manufacturing_aps_schedule_rule_unique = await _uniqueValidator.IsUniqueAsync(
            _apsScheduleRuleRepository,
            x => x.PlantCode == entity.PlantCode
                && x.ScheduleRuleCode == entity.ScheduleRuleCode,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_aps_schedule_rule_unique)
        {
            throw new TaktBusinessException("APS排程规则的PlantCode、ScheduleRuleCode已存在");
        }
        await _apsScheduleRuleRepository.UpdateAsync(entity);
        return await GetApsScheduleRuleByIdAsync(id) ?? throw new TaktBusinessException("APS排程规则不存在");
    }

    /// <summary>
    /// 删除APS排程规则
    /// </summary>
    /// <param name="id">APS排程规则ID</param>
    /// <returns>任务</returns>
    public async Task DeleteApsScheduleRuleByIdAsync(long id)
    {
        var deleted = await _apsScheduleRuleRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("APS排程规则不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除APS排程规则
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteApsScheduleRuleBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteApsScheduleRuleByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新APS排程规则状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsScheduleRuleDto> UpdateApsScheduleRuleStatusAsync(TaktApsScheduleRuleStatusDto dto)
    {
        var entity = await _apsScheduleRuleRepository.GetByIdAsync(dto.ApsScheduleRuleId);
        if (entity == null)
        {
            throw new TaktBusinessException("APS排程规则不存在");
        }
        entity.ScheduleRuleStatus = dto.ScheduleRuleStatus;
        await _apsScheduleRuleRepository.UpdateAsync(entity);
        return await GetApsScheduleRuleByIdAsync(dto.ApsScheduleRuleId) ?? throw new TaktBusinessException("APS排程规则不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetApsScheduleRuleTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktApsScheduleRuleTemplateDto>(
            sheetName ?? "ApsScheduleRuleTpl",
            fileName ?? "APS排程规则导入模板.xlsx");
    }

    /// <summary>
    /// 导入APS排程规则
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportApsScheduleRuleAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktApsScheduleRuleImportDto>(fileStream, sheetName ?? "ApsScheduleRuleTpl");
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
                var entity = rows[i].Adapt<TaktApsScheduleRule>();
                var importKey = $"{entity.PlantCode}|{entity.ScheduleRuleCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、ScheduleRuleCode）");
                }
                var isUnique_ix_takt_logistics_manufacturing_aps_schedule_rule_unique = await _uniqueValidator.IsUniqueAsync(
                    _apsScheduleRuleRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.ScheduleRuleCode == entity.ScheduleRuleCode);
                if (!isUnique_ix_takt_logistics_manufacturing_aps_schedule_rule_unique)
                {
                    throw new TaktBusinessException("APS排程规则的PlantCode、ScheduleRuleCode已存在");
                }
                await _apsScheduleRuleRepository.CreateAsync(entity);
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
    /// 导出APS排程规则
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportApsScheduleRuleAsync(TaktApsScheduleRuleQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktApsScheduleRuleQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktApsScheduleRuleExportDto>(),
                sheetName ?? "ApsScheduleRule",
                fileName ?? "APS排程规则导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _apsScheduleRuleRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktApsScheduleRuleExportDto>(),
                sheetName ?? "ApsScheduleRule",
                fileName ?? "APS排程规则导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktApsScheduleRuleExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "ApsScheduleRule",
            fileName ?? "APS排程规则导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建APS排程规则查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktApsScheduleRule, bool>> QueryExpression(TaktApsScheduleRuleQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktApsScheduleRule>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.ScheduleRuleCode != null && x.ScheduleRuleCode.Contains(keywords))
                || (x.ScheduleRuleName != null && x.ScheduleRuleName.Contains(keywords))
                || (x.RuleDescription != null && x.RuleDescription.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ScheduleRuleCode))
        {
            var scheduleRuleCode = queryDto.ScheduleRuleCode;
            exp = exp.And(x => x.ScheduleRuleCode != null && x.ScheduleRuleCode.Contains(scheduleRuleCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ScheduleRuleName))
        {
            var scheduleRuleName = queryDto.ScheduleRuleName;
            exp = exp.And(x => x.ScheduleRuleName != null && x.ScheduleRuleName.Contains(scheduleRuleName));
        }

        if (queryDto?.PriorityStrategy.HasValue == true)
        {
            var priorityStrategy = queryDto.PriorityStrategy.Value;
            exp = exp.And(x => x.PriorityStrategy == priorityStrategy);
        }

        if (queryDto?.TieBreakStrategy.HasValue == true)
        {
            var tieBreakStrategy = queryDto.TieBreakStrategy.Value;
            exp = exp.And(x => x.TieBreakStrategy == tieBreakStrategy);
        }

        if (queryDto?.PreferSameWorkCenter.HasValue == true)
        {
            var preferSameWorkCenter = queryDto.PreferSameWorkCenter.Value;
            exp = exp.And(x => x.PreferSameWorkCenter == preferSameWorkCenter);
        }

        if (queryDto?.MaxDailyLoadPercent.HasValue == true)
        {
            var maxDailyLoadPercent = queryDto.MaxDailyLoadPercent.Value;
            exp = exp.And(x => x.MaxDailyLoadPercent == maxDailyLoadPercent);
        }

        if (queryDto?.IsDefault.HasValue == true)
        {
            var isDefault = queryDto.IsDefault.Value;
            exp = exp.And(x => x.IsDefault == isDefault);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.RuleDescription))
        {
            var ruleDescription = queryDto.RuleDescription;
            exp = exp.And(x => x.RuleDescription != null && x.RuleDescription.Contains(ruleDescription));
        }

        if (queryDto?.ScheduleRuleStatus.HasValue == true)
        {
            var scheduleRuleStatus = queryDto.ScheduleRuleStatus.Value;
            exp = exp.And(x => x.ScheduleRuleStatus == scheduleRuleStatus);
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
    private static bool HasAnyListQueryFilter(TaktApsScheduleRuleQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.ScheduleRuleCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ScheduleRuleName))
        {
            return true;
        }
        if (queryDto.PriorityStrategy.HasValue)
        {
            return true;
        }
        if (queryDto.TieBreakStrategy.HasValue)
        {
            return true;
        }
        if (queryDto.PreferSameWorkCenter.HasValue)
        {
            return true;
        }
        if (queryDto.MaxDailyLoadPercent.HasValue)
        {
            return true;
        }
        if (queryDto.IsDefault.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.RuleDescription))
        {
            return true;
        }
        if (queryDto.ScheduleRuleStatus.HasValue)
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
