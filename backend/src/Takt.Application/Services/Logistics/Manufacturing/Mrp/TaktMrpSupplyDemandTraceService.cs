// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mrp
// 文件名称：TaktMrpSupplyDemandTraceService.cs
// 创建时间：2026-11-25
// 创建人：Takt365(Cursor AI)
// 功能描述：MRP供需追溯应用服务实现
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
/// MRP供需追溯应用服务
/// </summary>
public class TaktMrpSupplyDemandTraceService : TaktServiceBase, ITaktMrpSupplyDemandTraceService
{
    private readonly ITaktCompanyRepository<TaktMrpSupplyDemandTrace> _mrpSupplyDemandTraceRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mrpSupplyDemandTraceRepository">MRP供需追溯仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMrpSupplyDemandTraceService(
        ITaktCompanyRepository<TaktMrpSupplyDemandTrace> mrpSupplyDemandTraceRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _mrpSupplyDemandTraceRepository = mrpSupplyDemandTraceRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取MRP供需追溯列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMrpSupplyDemandTraceDto>> GetMrpSupplyDemandTraceListAsync(TaktMrpSupplyDemandTraceQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMrpSupplyDemandTraceDto>.Create(
                new List<TaktMrpSupplyDemandTraceDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _mrpSupplyDemandTraceRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMrpSupplyDemandTraceDto>.Create(
            data.Adapt<List<TaktMrpSupplyDemandTraceDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取MRP供需追溯
    /// </summary>
    /// <param name="id">MRP供需追溯ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMrpSupplyDemandTraceDto?> GetMrpSupplyDemandTraceByIdAsync(long id)
    {
        var entity = await _mrpSupplyDemandTraceRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktMrpSupplyDemandTraceDto>();
    }

    /// <summary>
    /// 获取MRP供需追溯选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMrpSupplyDemandTraceOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktMrpSupplyDemandTrace>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.TraceCode != null && x.TraceCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _mrpSupplyDemandTraceRepository.GetListAsync(
            predicate,
            x => x.TraceCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.TraceCode,
            DictLabel = e.TraceCode,
        }).ToList();
    }

    /// <summary>
    /// 创建MRP供需追溯
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMrpSupplyDemandTraceDto> CreateMrpSupplyDemandTraceAsync(TaktMrpSupplyDemandTraceCreateDto dto)
    {
        var entity = dto.Adapt<TaktMrpSupplyDemandTrace>();
        entity = await _mrpSupplyDemandTraceRepository.CreateAsync(entity);
        return await GetMrpSupplyDemandTraceByIdAsync(entity.Id) ?? entity.Adapt<TaktMrpSupplyDemandTraceDto>();
    }

    /// <summary>
    /// 更新MRP供需追溯
    /// </summary>
    /// <param name="id">MRP供需追溯ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMrpSupplyDemandTraceDto> UpdateMrpSupplyDemandTraceAsync(long id, TaktMrpSupplyDemandTraceUpdateDto dto)
    {
        var entity = await _mrpSupplyDemandTraceRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("MRP供需追溯不存在");
        }
        dto.Adapt(entity);
        await _mrpSupplyDemandTraceRepository.UpdateAsync(entity);
        return await GetMrpSupplyDemandTraceByIdAsync(id) ?? throw new TaktBusinessException("MRP供需追溯不存在");
    }

    /// <summary>
    /// 删除MRP供需追溯
    /// </summary>
    /// <param name="id">MRP供需追溯ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMrpSupplyDemandTraceByIdAsync(long id)
    {
        var deleted = await _mrpSupplyDemandTraceRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("MRP供需追溯不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除MRP供需追溯
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMrpSupplyDemandTraceBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMrpSupplyDemandTraceByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMrpSupplyDemandTraceTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMrpSupplyDemandTraceTemplateDto>(
            sheetName ?? "MrpSupplyDemandTraceTpl",
            fileName ?? "MRP供需追溯导入模板.xlsx");
    }

    /// <summary>
    /// 导入MRP供需追溯
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMrpSupplyDemandTraceAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMrpSupplyDemandTraceImportDto>(fileStream, sheetName ?? "MrpSupplyDemandTraceTpl");
        if (rows == null || rows.Count == 0)
        {
            errors.Add("Excel文件中没有数据");
            return (0, 0, errors);
        }
        for (var i = 0; i < rows.Count; i++)
        {
            try
            {
                var entity = rows[i].Adapt<TaktMrpSupplyDemandTrace>();
                await _mrpSupplyDemandTraceRepository.CreateAsync(entity);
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
    /// 导出MRP供需追溯
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMrpSupplyDemandTraceAsync(TaktMrpSupplyDemandTraceQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktMrpSupplyDemandTraceQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMrpSupplyDemandTraceExportDto>(),
                sheetName ?? "MrpSupplyDemandTrace",
                fileName ?? "MRP供需追溯导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _mrpSupplyDemandTraceRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMrpSupplyDemandTraceExportDto>(),
                sheetName ?? "MrpSupplyDemandTrace",
                fileName ?? "MRP供需追溯导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktMrpSupplyDemandTraceExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "MrpSupplyDemandTrace",
            fileName ?? "MRP供需追溯导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建MRP供需追溯查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMrpSupplyDemandTrace, bool>> QueryExpression(TaktMrpSupplyDemandTraceQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMrpSupplyDemandTrace>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.TraceCode != null && x.TraceCode.Contains(keywords))
                || (x.MaterialRequirementsPlanningCode != null && x.MaterialRequirementsPlanningCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.MaterialDescription != null && x.MaterialDescription.Contains(keywords))
                || (x.ParentMaterialCode != null && x.ParentMaterialCode.Contains(keywords))
                || (x.PlannedBatch != null && x.PlannedBatch.Contains(keywords))
                || (x.DemandSourceCode != null && x.DemandSourceCode.Contains(keywords))
                || (x.SupplySourceCode != null && x.SupplySourceCode.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.TraceCode))
        {
            var traceCode = queryDto.TraceCode;
            exp = exp.And(x => x.TraceCode != null && x.TraceCode.Contains(traceCode));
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

        if (queryDto?.MaterialRequirementsPlanningLineId.HasValue == true)
        {
            var materialRequirementsPlanningLineId = queryDto.MaterialRequirementsPlanningLineId.Value;
            exp = exp.And(x => x.MaterialRequirementsPlanningLineId == materialRequirementsPlanningLineId);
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ParentMaterialCode))
        {
            var parentMaterialCode = queryDto.ParentMaterialCode;
            exp = exp.And(x => x.ParentMaterialCode != null && x.ParentMaterialCode.Contains(parentMaterialCode));
        }

        if (queryDto?.BomLevel.HasValue == true)
        {
            var bomLevel = queryDto.BomLevel.Value;
            exp = exp.And(x => x.BomLevel == bomLevel);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PlannedBatch))
        {
            var plannedBatch = queryDto.PlannedBatch;
            exp = exp.And(x => x.PlannedBatch != null && x.PlannedBatch.Contains(plannedBatch));
        }

        if (queryDto?.DemandType.HasValue == true)
        {
            var demandType = queryDto.DemandType.Value;
            exp = exp.And(x => x.DemandType == demandType);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DemandSourceCode))
        {
            var demandSourceCode = queryDto.DemandSourceCode;
            exp = exp.And(x => x.DemandSourceCode != null && x.DemandSourceCode.Contains(demandSourceCode));
        }

        if (queryDto?.DemandQuantity.HasValue == true)
        {
            var demandQuantity = queryDto.DemandQuantity.Value;
            exp = exp.And(x => x.DemandQuantity == demandQuantity);
        }

        if (queryDto?.SupplyType.HasValue == true)
        {
            var supplyType = queryDto.SupplyType.Value;
            exp = exp.And(x => x.SupplyType == supplyType);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SupplySourceCode))
        {
            var supplySourceCode = queryDto.SupplySourceCode;
            exp = exp.And(x => x.SupplySourceCode != null && x.SupplySourceCode.Contains(supplySourceCode));
        }

        if (queryDto?.SupplyQuantity.HasValue == true)
        {
            var supplyQuantity = queryDto.SupplyQuantity.Value;
            exp = exp.And(x => x.SupplyQuantity == supplyQuantity);
        }

        if (queryDto?.PeggingQuantity.HasValue == true)
        {
            var peggingQuantity = queryDto.PeggingQuantity.Value;
            exp = exp.And(x => x.PeggingQuantity == peggingQuantity);
        }

        if (queryDto?.GrossRequirement.HasValue == true)
        {
            var grossRequirement = queryDto.GrossRequirement.Value;
            exp = exp.And(x => x.GrossRequirement == grossRequirement);
        }

        if (queryDto?.OnHandQuantity.HasValue == true)
        {
            var onHandQuantity = queryDto.OnHandQuantity.Value;
            exp = exp.And(x => x.OnHandQuantity == onHandQuantity);
        }

        if (queryDto?.ScheduledReceipts.HasValue == true)
        {
            var scheduledReceipts = queryDto.ScheduledReceipts.Value;
            exp = exp.And(x => x.ScheduledReceipts == scheduledReceipts);
        }

        if (queryDto?.NetRequirement.HasValue == true)
        {
            var netRequirement = queryDto.NetRequirement.Value;
            exp = exp.And(x => x.NetRequirement == netRequirement);
        }

        if (queryDto?.ProcurementType.HasValue == true)
        {
            var procurementType = queryDto.ProcurementType.Value;
            exp = exp.And(x => x.ProcurementType == procurementType);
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

        if (queryDto?.RequirementDateStart.HasValue == true)
        {
            var requirementDateStart = queryDto.RequirementDateStart.Value;
            exp = exp.And(x => x.RequirementDate >= requirementDateStart);
        }

        if (queryDto?.RequirementDateEnd.HasValue == true)
        {
            var requirementDateEnd = queryDto.RequirementDateEnd.Value;
            exp = exp.And(x => x.RequirementDate <= requirementDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktMrpSupplyDemandTraceQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.TraceCode))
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
        if (queryDto.MaterialRequirementsPlanningLineId.HasValue)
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
        if (!string.IsNullOrWhiteSpace(queryDto.ParentMaterialCode))
        {
            return true;
        }
        if (queryDto.BomLevel.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PlannedBatch))
        {
            return true;
        }
        if (queryDto.DemandType.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DemandSourceCode))
        {
            return true;
        }
        if (queryDto.DemandQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.SupplyType.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SupplySourceCode))
        {
            return true;
        }
        if (queryDto.SupplyQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.PeggingQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.GrossRequirement.HasValue)
        {
            return true;
        }
        if (queryDto.OnHandQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.ScheduledReceipts.HasValue)
        {
            return true;
        }
        if (queryDto.NetRequirement.HasValue)
        {
            return true;
        }
        if (queryDto.ProcurementType.HasValue)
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
        if (queryDto.RequirementDateStart.HasValue || queryDto.RequirementDateEnd.HasValue)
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
