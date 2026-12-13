// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpHistoryService.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MRP历史记录应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Mrp;
using Takt.Domain.Entities.Logistics.Manufacturing.Mrp;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Mrp;

/// <summary>
/// MRP历史记录应用服务
/// </summary>
public class TaktMrpHistoryService : TaktServiceBase, ITaktMrpHistoryService
{
    private readonly ITaktCompanyRepository<TaktMrpHistory> _mrpHistoryRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mrpHistoryRepository">MRP历史记录仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMrpHistoryService(
        ITaktCompanyRepository<TaktMrpHistory> mrpHistoryRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _mrpHistoryRepository = mrpHistoryRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取MRP历史记录列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMrpHistoryDto>> GetMrpHistoryListAsync(TaktMrpHistoryQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMrpHistoryDto>.Create(
                new List<TaktMrpHistoryDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _mrpHistoryRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMrpHistoryDto>.Create(
            data.Adapt<List<TaktMrpHistoryDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取MRP历史记录
    /// </summary>
    /// <param name="id">MRP历史记录ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMrpHistoryDto?> GetMrpHistoryByIdAsync(long id)
    {
        var entity = await _mrpHistoryRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktMrpHistoryDto>();
    }

    /// <summary>
    /// 获取MRP历史记录选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMrpHistoryOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktMrpHistory>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.ResultStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.HistoryCode != null && x.HistoryCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _mrpHistoryRepository.GetListAsync(
            predicate,
            x => x.HistoryCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.HistoryCode,
            DictLabel = e.HistoryCode,
        }).ToList();
    }

    /// <summary>
    /// 创建MRP历史记录
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMrpHistoryDto> CreateMrpHistoryAsync(TaktMrpHistoryCreateDto dto)
    {
        var entity = dto.Adapt<TaktMrpHistory>();
        entity = await _mrpHistoryRepository.CreateAsync(entity);
        return await GetMrpHistoryByIdAsync(entity.Id) ?? entity.Adapt<TaktMrpHistoryDto>();
    }

    /// <summary>
    /// 更新MRP历史记录
    /// </summary>
    /// <param name="id">MRP历史记录ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMrpHistoryDto> UpdateMrpHistoryAsync(long id, TaktMrpHistoryUpdateDto dto)
    {
        var entity = await _mrpHistoryRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("MRP历史记录不存在");
        }
        dto.Adapt(entity);
        await _mrpHistoryRepository.UpdateAsync(entity);
        return await GetMrpHistoryByIdAsync(id) ?? throw new TaktBusinessException("MRP历史记录不存在");
    }

    /// <summary>
    /// 删除MRP历史记录
    /// </summary>
    /// <param name="id">MRP历史记录ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMrpHistoryByIdAsync(long id)
    {
        var deleted = await _mrpHistoryRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("MRP历史记录不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除MRP历史记录
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMrpHistoryBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMrpHistoryByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新MRP历史记录状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMrpHistoryDto> UpdateMrpHistoryStatusAsync(TaktMrpHistoryStatusDto dto)
    {
        var entity = await _mrpHistoryRepository.GetByIdAsync(dto.MrpHistoryId);
        if (entity == null)
        {
            throw new TaktBusinessException("MRP历史记录不存在");
        }
        entity.ResultStatus = dto.ResultStatus;
        await _mrpHistoryRepository.UpdateAsync(entity);
        return await GetMrpHistoryByIdAsync(dto.MrpHistoryId) ?? throw new TaktBusinessException("MRP历史记录不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMrpHistoryTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMrpHistoryTemplateDto>(
            sheetName ?? "MrpHistoryTpl",
            fileName ?? "MRP历史记录导入模板.xlsx");
    }

    /// <summary>
    /// 导入MRP历史记录
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMrpHistoryAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMrpHistoryImportDto>(fileStream, sheetName ?? "MrpHistoryTpl");
        if (rows == null || rows.Count == 0)
        {
            errors.Add("Excel文件中没有数据");
            return (0, 0, errors);
        }
        for (var i = 0; i < rows.Count; i++)
        {
            try
            {
                var entity = rows[i].Adapt<TaktMrpHistory>();
                await _mrpHistoryRepository.CreateAsync(entity);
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
    /// 导出MRP历史记录
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMrpHistoryAsync(TaktMrpHistoryQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktMrpHistoryQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMrpHistoryExportDto>(),
                sheetName ?? "MrpHistory",
                fileName ?? "MRP历史记录导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _mrpHistoryRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMrpHistoryExportDto>(),
                sheetName ?? "MrpHistory",
                fileName ?? "MRP历史记录导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktMrpHistoryExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "MrpHistory",
            fileName ?? "MRP历史记录导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建MRP历史记录查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMrpHistory, bool>> QueryExpression(TaktMrpHistoryQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMrpHistory>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.HistoryCode != null && x.HistoryCode.Contains(keywords))
                || (x.MaterialRequirementsPlanningCode != null && x.MaterialRequirementsPlanningCode.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.HistoryCode))
        {
            var historyCode = queryDto.HistoryCode;
            exp = exp.And(x => x.HistoryCode != null && x.HistoryCode.Contains(historyCode));
        }

        if (queryDto?.MaterialRequirementsPlanningHeaderId.HasValue == true)
        {
            var materialRequirementsPlanningHeaderId = queryDto.MaterialRequirementsPlanningHeaderId.Value;
            exp = exp.And(x => x.MaterialRequirementsPlanningHeaderId == materialRequirementsPlanningHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialRequirementsPlanningCode))
        {
            var materialRequirementsPlanningCode = queryDto.MaterialRequirementsPlanningCode;
            exp = exp.And(x => x.MaterialRequirementsPlanningCode != null && x.MaterialRequirementsPlanningCode.Contains(materialRequirementsPlanningCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MpsCode))
        {
            var mpsCode = queryDto.MpsCode;
            exp = exp.And(x => x.MpsCode != null && x.MpsCode.Contains(mpsCode));
        }

        if (queryDto?.ActionType.HasValue == true)
        {
            var actionType = queryDto.ActionType.Value;
            exp = exp.And(x => x.ActionType == actionType);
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

        if (queryDto?.BomType.HasValue == true)
        {
            var bomType = queryDto.BomType.Value;
            exp = exp.And(x => x.BomType == bomType);
        }

        if (queryDto?.MaxBomLevel.HasValue == true)
        {
            var maxBomLevel = queryDto.MaxBomLevel.Value;
            exp = exp.And(x => x.MaxBomLevel == maxBomLevel);
        }

        if (queryDto?.IncludeOpenPurchaseOrders.HasValue == true)
        {
            var includeOpenPurchaseOrders = queryDto.IncludeOpenPurchaseOrders.Value;
            exp = exp.And(x => x.IncludeOpenPurchaseOrders == includeOpenPurchaseOrders);
        }

        if (queryDto?.IncludePlannedOrders.HasValue == true)
        {
            var includePlannedOrders = queryDto.IncludePlannedOrders.Value;
            exp = exp.And(x => x.IncludePlannedOrders == includePlannedOrders);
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
    private static bool HasAnyListQueryFilter(TaktMrpHistoryQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.HistoryCode))
        {
            return true;
        }
        if (queryDto.MaterialRequirementsPlanningHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialRequirementsPlanningCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MpsCode))
        {
            return true;
        }
        if (queryDto.ActionType.HasValue)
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
        if (queryDto.BomType.HasValue)
        {
            return true;
        }
        if (queryDto.MaxBomLevel.HasValue)
        {
            return true;
        }
        if (queryDto.IncludeOpenPurchaseOrders.HasValue)
        {
            return true;
        }
        if (queryDto.IncludePlannedOrders.HasValue)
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
        if (!string.IsNullOrWhiteSpace(queryDto.ErrorMessage))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ResultMessage))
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
