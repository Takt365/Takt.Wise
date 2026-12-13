// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Bom
// 文件名称：TaktRoutingLineArgumentService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：工艺路线工序参数应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Bom;
using Takt.Domain.Entities.Logistics.Manufacturing.Bom;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Bom;

/// <summary>
/// 工艺路线工序参数应用服务
/// </summary>
public class TaktRoutingLineArgumentService : TaktServiceBase, ITaktRoutingLineArgumentService
{
    private readonly ITaktCompanyRepository<TaktRoutingLineArgument> _routingLineArgumentRepository;
    private readonly ITaktCompanyRepository<TaktRoutingLine> _routingLineRepository;
    private readonly ITaktSortOrderGenerator _sortOrderGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="routingLineArgumentRepository">工艺路线工序参数仓储</param>
    /// <param name="routingLineRepository">工艺路线明细仓储</param>
    /// <param name="sortOrderGenerator">排序号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktRoutingLineArgumentService(
        ITaktCompanyRepository<TaktRoutingLineArgument> routingLineArgumentRepository,
        ITaktCompanyRepository<TaktRoutingLine> routingLineRepository,
        ITaktSortOrderGenerator sortOrderGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _routingLineArgumentRepository = routingLineArgumentRepository;
        _routingLineRepository = routingLineRepository;
        _sortOrderGenerator = sortOrderGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取工艺路线工序参数列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktRoutingLineArgumentDto>> GetRoutingLineArgumentListAsync(TaktRoutingLineArgumentQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktRoutingLineArgumentDto>.Create(
                new List<TaktRoutingLineArgumentDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _routingLineArgumentRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktRoutingLineArgumentDto>.Create(
            data.Adapt<List<TaktRoutingLineArgumentDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取工艺路线工序参数
    /// </summary>
    /// <param name="id">工艺路线工序参数ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktRoutingLineArgumentDto?> GetRoutingLineArgumentByIdAsync(long id)
    {
        var entity = await _routingLineArgumentRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktRoutingLineArgumentDto>();
    }

    /// <summary>
    /// 获取工艺路线工序参数选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetRoutingLineArgumentOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _routingLineArgumentRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
            x => x.ParamName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.ParamCode,
            DictLabel = e.ParamName ?? e.ParamCode,
        }).ToList();
    }

    /// <summary>
    /// 创建工艺路线工序参数
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktRoutingLineArgumentDto> CreateRoutingLineArgumentAsync(TaktRoutingLineArgumentCreateDto dto)
    {
        var entity = dto.Adapt<TaktRoutingLineArgument>();
        await StampRoutingLineArgumentRoutingLineAsync(entity, dto);
        if (entity.SortOrder <= 0)
        {
            var maxSort = await _routingLineArgumentRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.RoutingLineId == entity.RoutingLineId,
                x => x.SortOrder);
            entity.SortOrder = _sortOrderGenerator.GenerateNextForMaster(entity.RoutingLineId, maxSort);
        }
        entity = await _routingLineArgumentRepository.CreateAsync(entity);
        return await GetRoutingLineArgumentByIdAsync(entity.Id) ?? entity.Adapt<TaktRoutingLineArgumentDto>();
    }

    /// <summary>
    /// 更新工艺路线工序参数
    /// </summary>
    /// <param name="id">工艺路线工序参数ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktRoutingLineArgumentDto> UpdateRoutingLineArgumentAsync(long id, TaktRoutingLineArgumentUpdateDto dto)
    {
        var entity = await _routingLineArgumentRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("工艺路线工序参数不存在");
        }
        dto.Adapt(entity);
        await StampRoutingLineArgumentRoutingLineAsync(entity, dto);
        await _routingLineArgumentRepository.UpdateAsync(entity);
        return await GetRoutingLineArgumentByIdAsync(id) ?? throw new TaktBusinessException("工艺路线工序参数不存在");
    }

    /// <summary>
    /// 删除工艺路线工序参数
    /// </summary>
    /// <param name="id">工艺路线工序参数ID</param>
    /// <returns>任务</returns>
    public async Task DeleteRoutingLineArgumentByIdAsync(long id)
    {
        var deleted = await _routingLineArgumentRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("工艺路线工序参数不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除工艺路线工序参数
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteRoutingLineArgumentBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteRoutingLineArgumentByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新工艺路线工序参数排序
    /// </summary>
    /// <param name="dto">排序DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktRoutingLineArgumentDto> UpdateRoutingLineArgumentSortAsync(TaktRoutingLineArgumentSortDto dto)
    {
        var entity = await _routingLineArgumentRepository.GetByIdAsync(dto.RoutingLineArgumentId);
        if (entity == null)
        {
            throw new TaktBusinessException("工艺路线工序参数不存在");
        }
        entity.SortOrder = dto.SortOrder;
        await _routingLineArgumentRepository.UpdateAsync(entity);
        return await GetRoutingLineArgumentByIdAsync(dto.RoutingLineArgumentId) ?? throw new TaktBusinessException("工艺路线工序参数不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetRoutingLineArgumentTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktRoutingLineArgumentTemplateDto>(
            sheetName ?? "RoutingLineArgumentTpl",
            fileName ?? "工艺路线工序参数导入模板.xlsx");
    }

    /// <summary>
    /// 导入工艺路线工序参数
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportRoutingLineArgumentAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktRoutingLineArgumentImportDto>(fileStream, sheetName ?? "RoutingLineArgumentTpl");
        if (rows == null || rows.Count == 0)
        {
            errors.Add("Excel文件中没有数据");
            return (0, 0, errors);
        }
        for (var i = 0; i < rows.Count; i++)
        {
            try
            {
                var entity = rows[i].Adapt<TaktRoutingLineArgument>();
                var importDto = rows[i].Adapt<TaktRoutingLineArgumentCreateDto>();
                await StampRoutingLineArgumentRoutingLineAsync(entity, importDto);
                if (entity.SortOrder <= 0)
                {
                    var maxSort = await _routingLineArgumentRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.RoutingLineId == entity.RoutingLineId,
                        x => x.SortOrder);
                    entity.SortOrder = _sortOrderGenerator.GenerateNextForMaster(entity.RoutingLineId, maxSort);
                }
                await _routingLineArgumentRepository.CreateAsync(entity);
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
    /// 导出工艺路线工序参数
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportRoutingLineArgumentAsync(TaktRoutingLineArgumentQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktRoutingLineArgumentQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktRoutingLineArgumentExportDto>(),
                sheetName ?? "RoutingLineArgument",
                fileName ?? "工艺路线工序参数导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _routingLineArgumentRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktRoutingLineArgumentExportDto>(),
                sheetName ?? "RoutingLineArgument",
                fileName ?? "工艺路线工序参数导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktRoutingLineArgumentExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "RoutingLineArgument",
            fileName ?? "工艺路线工序参数导出.xlsx");
    }

    // ========================================
    // 主表外键同步（ManyToOne）
    // ========================================

    /// <summary>
    /// 同步工艺路线工序参数主表外键（ManyToOne → 工艺路线明细）
    /// </summary>
    /// <param name="entity">当前实体</param>
    /// <param name="dto">创建 DTO</param>
    /// <returns>任务</returns>
    private async Task StampRoutingLineArgumentRoutingLineAsync(TaktRoutingLineArgument entity, TaktRoutingLineArgumentCreateDto dto)
    {
        if (dto.RoutingLineId <= 0)
        {
            return;
        }
        var master = await _routingLineRepository.GetByIdAsync(dto.RoutingLineId);
        if (master == null)
        {
            throw new TaktBusinessException("工艺路线明细不存在");
        }
        entity.RoutingLineId = master.Id;
        if (string.IsNullOrEmpty(entity.TenantCode))
        {
            entity.TenantCode = master.TenantCode;
        }
        if (string.IsNullOrEmpty(entity.CompanyCode))
        {
            entity.CompanyCode = master.CompanyCode;
        }
        if (string.IsNullOrEmpty(entity.CultureCode))
        {
            entity.CultureCode = master.CultureCode;
        }
        if (string.IsNullOrEmpty(entity.PlantCode))
        {
            entity.PlantCode = master.PlantCode;
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建工艺路线工序参数查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktRoutingLineArgument, bool>> QueryExpression(TaktRoutingLineArgumentQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktRoutingLineArgument>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.ParamCode != null && x.ParamCode.Contains(keywords))
                || (x.ParamName != null && x.ParamName.Contains(keywords))
                || (x.ParamUnit != null && x.ParamUnit.Contains(keywords))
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

        if (queryDto?.RoutingLineId.HasValue == true)
        {
            var routingLineId = queryDto.RoutingLineId.Value;
            exp = exp.And(x => x.RoutingLineId == routingLineId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ParamCode))
        {
            var paramCode = queryDto.ParamCode;
            exp = exp.And(x => x.ParamCode != null && x.ParamCode.Contains(paramCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ParamName))
        {
            var paramName = queryDto.ParamName;
            exp = exp.And(x => x.ParamName != null && x.ParamName.Contains(paramName));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ParamUnit))
        {
            var paramUnit = queryDto.ParamUnit;
            exp = exp.And(x => x.ParamUnit != null && x.ParamUnit.Contains(paramUnit));
        }

        if (queryDto?.StandardValue.HasValue == true)
        {
            var standardValue = queryDto.StandardValue.Value;
            exp = exp.And(x => x.StandardValue == standardValue);
        }

        if (queryDto?.LowerLimit.HasValue == true)
        {
            var lowerLimit = queryDto.LowerLimit.Value;
            exp = exp.And(x => x.LowerLimit == lowerLimit);
        }

        if (queryDto?.UpperLimit.HasValue == true)
        {
            var upperLimit = queryDto.UpperLimit.Value;
            exp = exp.And(x => x.UpperLimit == upperLimit);
        }

        if (queryDto?.SortOrder.HasValue == true)
        {
            var sortOrder = queryDto.SortOrder.Value;
            exp = exp.And(x => x.SortOrder == sortOrder);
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
    private static bool HasAnyListQueryFilter(TaktRoutingLineArgumentQueryDto? queryDto)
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
        if (queryDto.RoutingLineId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ParamCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ParamName))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ParamUnit))
        {
            return true;
        }
        if (queryDto.StandardValue.HasValue)
        {
            return true;
        }
        if (queryDto.LowerLimit.HasValue)
        {
            return true;
        }
        if (queryDto.UpperLimit.HasValue)
        {
            return true;
        }
        if (queryDto.SortOrder.HasValue)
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
