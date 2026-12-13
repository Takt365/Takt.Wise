// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Aps
// 文件名称：TaktApsParameterService.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：APS参数设置应用服务实现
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
/// APS参数设置应用服务
/// </summary>
public class TaktApsParameterService : TaktServiceBase, ITaktApsParameterService
{
    private readonly ITaktCompanyRepository<TaktApsParameter> _apsParameterRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="apsParameterRepository">APS参数设置仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktApsParameterService(
        ITaktCompanyRepository<TaktApsParameter> apsParameterRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _apsParameterRepository = apsParameterRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取APS参数设置列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktApsParameterDto>> GetApsParameterListAsync(TaktApsParameterQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktApsParameterDto>.Create(
                new List<TaktApsParameterDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _apsParameterRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktApsParameterDto>.Create(
            data.Adapt<List<TaktApsParameterDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取APS参数设置
    /// </summary>
    /// <param name="id">APS参数设置ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsParameterDto?> GetApsParameterByIdAsync(long id)
    {
        var entity = await _apsParameterRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktApsParameterDto>();
    }

    /// <summary>
    /// 获取APS参数设置选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetApsParameterOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktApsParameter>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.ParameterStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.ParameterCode != null && x.ParameterCode.Contains(normalizedKeyword!))
                || (x.ParameterName != null && x.ParameterName.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _apsParameterRepository.GetListAsync(
            predicate,
            x => x.ParameterName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.ParameterCode,
            DictLabel = e.ParameterName ?? e.ParameterCode,
        }).ToList();
    }

    /// <summary>
    /// 创建APS参数设置
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsParameterDto> CreateApsParameterAsync(TaktApsParameterCreateDto dto)
    {
        var entity = dto.Adapt<TaktApsParameter>();
        var isUnique_ix_takt_logistics_manufacturing_aps_parameter_unique = await _uniqueValidator.IsUniqueAsync(
            _apsParameterRepository,
            x => x.PlantCode == entity.PlantCode
                && x.ParameterCode == entity.ParameterCode);
        if (!isUnique_ix_takt_logistics_manufacturing_aps_parameter_unique)
        {
            throw new TaktBusinessException("APS参数设置的PlantCode、ParameterCode已存在");
        }
        entity = await _apsParameterRepository.CreateAsync(entity);
        return await GetApsParameterByIdAsync(entity.Id) ?? entity.Adapt<TaktApsParameterDto>();
    }

    /// <summary>
    /// 更新APS参数设置
    /// </summary>
    /// <param name="id">APS参数设置ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsParameterDto> UpdateApsParameterAsync(long id, TaktApsParameterUpdateDto dto)
    {
        var entity = await _apsParameterRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("APS参数设置不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_manufacturing_aps_parameter_unique = await _uniqueValidator.IsUniqueAsync(
            _apsParameterRepository,
            x => x.PlantCode == entity.PlantCode
                && x.ParameterCode == entity.ParameterCode,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_aps_parameter_unique)
        {
            throw new TaktBusinessException("APS参数设置的PlantCode、ParameterCode已存在");
        }
        await _apsParameterRepository.UpdateAsync(entity);
        return await GetApsParameterByIdAsync(id) ?? throw new TaktBusinessException("APS参数设置不存在");
    }

    /// <summary>
    /// 删除APS参数设置
    /// </summary>
    /// <param name="id">APS参数设置ID</param>
    /// <returns>任务</returns>
    public async Task DeleteApsParameterByIdAsync(long id)
    {
        var deleted = await _apsParameterRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("APS参数设置不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除APS参数设置
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteApsParameterBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteApsParameterByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新APS参数设置状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktApsParameterDto> UpdateApsParameterStatusAsync(TaktApsParameterStatusDto dto)
    {
        var entity = await _apsParameterRepository.GetByIdAsync(dto.ApsParameterId);
        if (entity == null)
        {
            throw new TaktBusinessException("APS参数设置不存在");
        }
        entity.ParameterStatus = dto.ParameterStatus;
        await _apsParameterRepository.UpdateAsync(entity);
        return await GetApsParameterByIdAsync(dto.ApsParameterId) ?? throw new TaktBusinessException("APS参数设置不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetApsParameterTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktApsParameterTemplateDto>(
            sheetName ?? "ApsParameterTpl",
            fileName ?? "APS参数设置导入模板.xlsx");
    }

    /// <summary>
    /// 导入APS参数设置
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportApsParameterAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktApsParameterImportDto>(fileStream, sheetName ?? "ApsParameterTpl");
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
                var entity = rows[i].Adapt<TaktApsParameter>();
                var importKey = $"{entity.PlantCode}|{entity.ParameterCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、ParameterCode）");
                }
                var isUnique_ix_takt_logistics_manufacturing_aps_parameter_unique = await _uniqueValidator.IsUniqueAsync(
                    _apsParameterRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.ParameterCode == entity.ParameterCode);
                if (!isUnique_ix_takt_logistics_manufacturing_aps_parameter_unique)
                {
                    throw new TaktBusinessException("APS参数设置的PlantCode、ParameterCode已存在");
                }
                await _apsParameterRepository.CreateAsync(entity);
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
    /// 导出APS参数设置
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportApsParameterAsync(TaktApsParameterQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktApsParameterQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktApsParameterExportDto>(),
                sheetName ?? "ApsParameter",
                fileName ?? "APS参数设置导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _apsParameterRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktApsParameterExportDto>(),
                sheetName ?? "ApsParameter",
                fileName ?? "APS参数设置导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktApsParameterExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "ApsParameter",
            fileName ?? "APS参数设置导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建APS参数设置查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktApsParameter, bool>> QueryExpression(TaktApsParameterQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktApsParameter>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.ParameterCode != null && x.ParameterCode.Contains(keywords))
                || (x.ParameterName != null && x.ParameterName.Contains(keywords))
                || (x.ScheduleRuleCode != null && x.ScheduleRuleCode.Contains(keywords))
                || (x.ParameterDescription != null && x.ParameterDescription.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ParameterCode))
        {
            var parameterCode = queryDto.ParameterCode;
            exp = exp.And(x => x.ParameterCode != null && x.ParameterCode.Contains(parameterCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ParameterName))
        {
            var parameterName = queryDto.ParameterName;
            exp = exp.And(x => x.ParameterName != null && x.ParameterName.Contains(parameterName));
        }

        if (queryDto?.DefaultHorizonDays.HasValue == true)
        {
            var defaultHorizonDays = queryDto.DefaultHorizonDays.Value;
            exp = exp.And(x => x.DefaultHorizonDays == defaultHorizonDays);
        }

        if (queryDto?.AllowOverload.HasValue == true)
        {
            var allowOverload = queryDto.AllowOverload.Value;
            exp = exp.And(x => x.AllowOverload == allowOverload);
        }

        if (queryDto?.ConsiderChangeover.HasValue == true)
        {
            var considerChangeover = queryDto.ConsiderChangeover.Value;
            exp = exp.And(x => x.ConsiderChangeover == considerChangeover);
        }

        if (queryDto?.ForwardScheduling.HasValue == true)
        {
            var forwardScheduling = queryDto.ForwardScheduling.Value;
            exp = exp.And(x => x.ForwardScheduling == forwardScheduling);
        }

        if (queryDto?.MaxSplitCount.HasValue == true)
        {
            var maxSplitCount = queryDto.MaxSplitCount.Value;
            exp = exp.And(x => x.MaxSplitCount == maxSplitCount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ScheduleRuleCode))
        {
            var scheduleRuleCode = queryDto.ScheduleRuleCode;
            exp = exp.And(x => x.ScheduleRuleCode != null && x.ScheduleRuleCode.Contains(scheduleRuleCode));
        }

        if (queryDto?.IsDefault.HasValue == true)
        {
            var isDefault = queryDto.IsDefault.Value;
            exp = exp.And(x => x.IsDefault == isDefault);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ParameterDescription))
        {
            var parameterDescription = queryDto.ParameterDescription;
            exp = exp.And(x => x.ParameterDescription != null && x.ParameterDescription.Contains(parameterDescription));
        }

        if (queryDto?.ParameterStatus.HasValue == true)
        {
            var parameterStatus = queryDto.ParameterStatus.Value;
            exp = exp.And(x => x.ParameterStatus == parameterStatus);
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
    private static bool HasAnyListQueryFilter(TaktApsParameterQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.ParameterCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ParameterName))
        {
            return true;
        }
        if (queryDto.DefaultHorizonDays.HasValue)
        {
            return true;
        }
        if (queryDto.AllowOverload.HasValue)
        {
            return true;
        }
        if (queryDto.ConsiderChangeover.HasValue)
        {
            return true;
        }
        if (queryDto.ForwardScheduling.HasValue)
        {
            return true;
        }
        if (queryDto.MaxSplitCount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ScheduleRuleCode))
        {
            return true;
        }
        if (queryDto.IsDefault.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ParameterDescription))
        {
            return true;
        }
        if (queryDto.ParameterStatus.HasValue)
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
