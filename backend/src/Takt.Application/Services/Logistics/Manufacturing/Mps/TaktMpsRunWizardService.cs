// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsRunWizardService.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MPS运算向导应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Mps;
using Takt.Domain.Entities.Logistics.Manufacturing.Mps;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Mps;

/// <summary>
/// MPS运算向导应用服务
/// </summary>
public class TaktMpsRunWizardService : TaktServiceBase, ITaktMpsRunWizardService
{
    private readonly ITaktCompanyRepository<TaktMpsRunWizard> _mpsRunWizardRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mpsRunWizardRepository">MPS运算向导仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMpsRunWizardService(
        ITaktCompanyRepository<TaktMpsRunWizard> mpsRunWizardRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _mpsRunWizardRepository = mpsRunWizardRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取MPS运算向导列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMpsRunWizardDto>> GetMpsRunWizardListAsync(TaktMpsRunWizardQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMpsRunWizardDto>.Create(
                new List<TaktMpsRunWizardDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _mpsRunWizardRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMpsRunWizardDto>.Create(
            data.Adapt<List<TaktMpsRunWizardDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取MPS运算向导
    /// </summary>
    /// <param name="id">MPS运算向导ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsRunWizardDto?> GetMpsRunWizardByIdAsync(long id)
    {
        var entity = await _mpsRunWizardRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktMpsRunWizardDto>();
    }

    /// <summary>
    /// 获取MPS运算向导选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMpsRunWizardOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktMpsRunWizard>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.ResultStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.RunWizardCode != null && x.RunWizardCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _mpsRunWizardRepository.GetListAsync(
            predicate,
            x => x.RunWizardCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.RunWizardCode,
            DictLabel = e.RunWizardCode,
        }).ToList();
    }

    /// <summary>
    /// 创建MPS运算向导
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsRunWizardDto> CreateMpsRunWizardAsync(TaktMpsRunWizardCreateDto dto)
    {
        var entity = dto.Adapt<TaktMpsRunWizard>();
        var isUnique_ix_takt_logistics_manufacturing_mps_run_wizard_unique = await _uniqueValidator.IsUniqueAsync(
            _mpsRunWizardRepository,
            x => x.PlantCode == entity.PlantCode
                && x.RunWizardCode == entity.RunWizardCode);
        if (!isUnique_ix_takt_logistics_manufacturing_mps_run_wizard_unique)
        {
            throw new TaktBusinessException("MPS运算向导的PlantCode、RunWizardCode已存在");
        }
        entity = await _mpsRunWizardRepository.CreateAsync(entity);
        return await GetMpsRunWizardByIdAsync(entity.Id) ?? entity.Adapt<TaktMpsRunWizardDto>();
    }

    /// <summary>
    /// 更新MPS运算向导
    /// </summary>
    /// <param name="id">MPS运算向导ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsRunWizardDto> UpdateMpsRunWizardAsync(long id, TaktMpsRunWizardUpdateDto dto)
    {
        var entity = await _mpsRunWizardRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("MPS运算向导不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_manufacturing_mps_run_wizard_unique = await _uniqueValidator.IsUniqueAsync(
            _mpsRunWizardRepository,
            x => x.PlantCode == entity.PlantCode
                && x.RunWizardCode == entity.RunWizardCode,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_mps_run_wizard_unique)
        {
            throw new TaktBusinessException("MPS运算向导的PlantCode、RunWizardCode已存在");
        }
        await _mpsRunWizardRepository.UpdateAsync(entity);
        return await GetMpsRunWizardByIdAsync(id) ?? throw new TaktBusinessException("MPS运算向导不存在");
    }

    /// <summary>
    /// 删除MPS运算向导
    /// </summary>
    /// <param name="id">MPS运算向导ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMpsRunWizardByIdAsync(long id)
    {
        var deleted = await _mpsRunWizardRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("MPS运算向导不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除MPS运算向导
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMpsRunWizardBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMpsRunWizardByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新MPS运算向导状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMpsRunWizardDto> UpdateMpsRunWizardStatusAsync(TaktMpsRunWizardStatusDto dto)
    {
        var entity = await _mpsRunWizardRepository.GetByIdAsync(dto.MpsRunWizardId);
        if (entity == null)
        {
            throw new TaktBusinessException("MPS运算向导不存在");
        }
        entity.ResultStatus = dto.ResultStatus;
        await _mpsRunWizardRepository.UpdateAsync(entity);
        return await GetMpsRunWizardByIdAsync(dto.MpsRunWizardId) ?? throw new TaktBusinessException("MPS运算向导不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMpsRunWizardTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMpsRunWizardTemplateDto>(
            sheetName ?? "MpsRunWizardTpl",
            fileName ?? "MPS运算向导导入模板.xlsx");
    }

    /// <summary>
    /// 导入MPS运算向导
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMpsRunWizardAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMpsRunWizardImportDto>(fileStream, sheetName ?? "MpsRunWizardTpl");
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
                var entity = rows[i].Adapt<TaktMpsRunWizard>();
                var importKey = $"{entity.PlantCode}|{entity.RunWizardCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、RunWizardCode）");
                }
                var isUnique_ix_takt_logistics_manufacturing_mps_run_wizard_unique = await _uniqueValidator.IsUniqueAsync(
                    _mpsRunWizardRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.RunWizardCode == entity.RunWizardCode);
                if (!isUnique_ix_takt_logistics_manufacturing_mps_run_wizard_unique)
                {
                    throw new TaktBusinessException("MPS运算向导的PlantCode、RunWizardCode已存在");
                }
                await _mpsRunWizardRepository.CreateAsync(entity);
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
    /// 导出MPS运算向导
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMpsRunWizardAsync(TaktMpsRunWizardQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktMpsRunWizardQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMpsRunWizardExportDto>(),
                sheetName ?? "MpsRunWizard",
                fileName ?? "MPS运算向导导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _mpsRunWizardRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMpsRunWizardExportDto>(),
                sheetName ?? "MpsRunWizard",
                fileName ?? "MPS运算向导导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktMpsRunWizardExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "MpsRunWizard",
            fileName ?? "MPS运算向导导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建MPS运算向导查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMpsRunWizard, bool>> QueryExpression(TaktMpsRunWizardQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMpsRunWizard>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.RunWizardCode != null && x.RunWizardCode.Contains(keywords))
                || (x.MdsCode != null && x.MdsCode.Contains(keywords))
                || (x.MpsCode != null && x.MpsCode.Contains(keywords))
                || (x.ParameterCode != null && x.ParameterCode.Contains(keywords))
                || (x.PeriodSchemeCode != null && x.PeriodSchemeCode.Contains(keywords))
                || (x.ErrorMessage != null && x.ErrorMessage.Contains(keywords))
                || (x.ResultMessage != null && x.ResultMessage.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.RunWizardCode))
        {
            var runWizardCode = queryDto.RunWizardCode;
            exp = exp.And(x => x.RunWizardCode != null && x.RunWizardCode.Contains(runWizardCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MdsCode))
        {
            var mdsCode = queryDto.MdsCode;
            exp = exp.And(x => x.MdsCode != null && x.MdsCode.Contains(mdsCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MpsCode))
        {
            var mpsCode = queryDto.MpsCode;
            exp = exp.And(x => x.MpsCode != null && x.MpsCode.Contains(mpsCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ParameterCode))
        {
            var parameterCode = queryDto.ParameterCode;
            exp = exp.And(x => x.ParameterCode != null && x.ParameterCode.Contains(parameterCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PeriodSchemeCode))
        {
            var periodSchemeCode = queryDto.PeriodSchemeCode;
            exp = exp.And(x => x.PeriodSchemeCode != null && x.PeriodSchemeCode.Contains(periodSchemeCode));
        }

        if (queryDto?.ElapsedMs.HasValue == true)
        {
            var elapsedMs = queryDto.ElapsedMs.Value;
            exp = exp.And(x => x.ElapsedMs == elapsedMs);
        }

        if (queryDto?.ResultStatus.HasValue == true)
        {
            var resultStatus = queryDto.ResultStatus.Value;
            exp = exp.And(x => x.ResultStatus == resultStatus);
        }

        if (queryDto?.LineCount.HasValue == true)
        {
            var lineCount = queryDto.LineCount.Value;
            exp = exp.And(x => x.LineCount == lineCount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ErrorMessage))
        {
            var errorMessage = queryDto.ErrorMessage;
            exp = exp.And(x => x.ErrorMessage != null && x.ErrorMessage.Contains(errorMessage));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ResultMessage))
        {
            var resultMessage = queryDto.ResultMessage;
            exp = exp.And(x => x.ResultMessage != null && x.ResultMessage.Contains(resultMessage));
        }

        if (queryDto?.RunWizardStatus.HasValue == true)
        {
            var runWizardStatus = queryDto.RunWizardStatus.Value;
            exp = exp.And(x => x.RunWizardStatus == runWizardStatus);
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

        if (queryDto?.PlanPeriodStartStart.HasValue == true)
        {
            var planPeriodStartStart = queryDto.PlanPeriodStartStart.Value;
            exp = exp.And(x => x.PlanPeriodStart >= planPeriodStartStart);
        }

        if (queryDto?.PlanPeriodStartEnd.HasValue == true)
        {
            var planPeriodStartEnd = queryDto.PlanPeriodStartEnd.Value;
            exp = exp.And(x => x.PlanPeriodStart <= planPeriodStartEnd);
        }

        if (queryDto?.PlanPeriodEndStart.HasValue == true)
        {
            var planPeriodEndStart = queryDto.PlanPeriodEndStart.Value;
            exp = exp.And(x => x.PlanPeriodEnd >= planPeriodEndStart);
        }

        if (queryDto?.PlanPeriodEndEnd.HasValue == true)
        {
            var planPeriodEndEnd = queryDto.PlanPeriodEndEnd.Value;
            exp = exp.And(x => x.PlanPeriodEnd <= planPeriodEndEnd);
        }

        if (queryDto?.RunAtStart.HasValue == true)
        {
            var runAtStart = queryDto.RunAtStart.Value;
            exp = exp.And(x => x.RunAt >= runAtStart);
        }

        if (queryDto?.RunAtEnd.HasValue == true)
        {
            var runAtEnd = queryDto.RunAtEnd.Value;
            exp = exp.And(x => x.RunAt <= runAtEnd);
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
    private static bool HasAnyListQueryFilter(TaktMpsRunWizardQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.RunWizardCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MdsCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MpsCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ParameterCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PeriodSchemeCode))
        {
            return true;
        }
        if (queryDto.ElapsedMs.HasValue)
        {
            return true;
        }
        if (queryDto.ResultStatus.HasValue)
        {
            return true;
        }
        if (queryDto.LineCount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ErrorMessage))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ResultMessage))
        {
            return true;
        }
        if (queryDto.RunWizardStatus.HasValue)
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
        if (queryDto.PlanPeriodStartStart.HasValue || queryDto.PlanPeriodStartEnd.HasValue)
        {
            return true;
        }
        if (queryDto.PlanPeriodEndStart.HasValue || queryDto.PlanPeriodEndEnd.HasValue)
        {
            return true;
        }
        if (queryDto.RunAtStart.HasValue || queryDto.RunAtEnd.HasValue)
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
