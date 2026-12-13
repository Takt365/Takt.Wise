// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Quality.Operation
// 文件名称：TaktIqcOrderHeaderService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：进货检验单应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Quality.Operation;
using Takt.Domain.Entities.Logistics.Quality.Operation;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Quality.Operation;

/// <summary>
/// 进货检验单应用服务
/// </summary>
public class TaktIqcOrderHeaderService : TaktServiceBase, ITaktIqcOrderHeaderService
{
    private readonly ITaktCompanyRepository<TaktIqcOrderHeader> _iqcOrderHeaderRepository;
    private readonly ITaktCompanyRepository<TaktIqcOrderLine> _iqcOrderLineRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;
    private readonly ITaktNumberingGenerator _numberingGenerator;
    private readonly ITaktOperationRoundingService _operationRoundingService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="iqcOrderHeaderRepository">进货检验单仓储</param>
    /// <param name="iqcOrderLineRepository">IqcOrderLine仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="numberingGenerator">业务编码生成器</param>
    /// <param name="operationRoundingService">品质作业舍入服务</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktIqcOrderHeaderService(
        ITaktCompanyRepository<TaktIqcOrderHeader> iqcOrderHeaderRepository,
        ITaktCompanyRepository<TaktIqcOrderLine> iqcOrderLineRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktNumberingGenerator numberingGenerator,
        ITaktOperationRoundingService operationRoundingService,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _iqcOrderHeaderRepository = iqcOrderHeaderRepository;
        _iqcOrderLineRepository = iqcOrderLineRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
        _numberingGenerator = numberingGenerator;
        _operationRoundingService = operationRoundingService;
    }

    /// <summary>
    /// 获取进货检验单列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktIqcOrderHeaderDto>> GetIqcOrderHeaderListAsync(TaktIqcOrderHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktIqcOrderHeaderDto>.Create(
                new List<TaktIqcOrderHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _iqcOrderHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktIqcOrderHeaderDto>.Create(
            data.Adapt<List<TaktIqcOrderHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取进货检验单
    /// </summary>
    /// <param name="id">进货检验单ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktIqcOrderHeaderDto?> GetIqcOrderHeaderByIdAsync(long id)
    {
        var entity = await _iqcOrderHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktIqcOrderHeaderDto>();
        await FillIqcOrderHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取进货检验单选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetIqcOrderHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _iqcOrderHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.JudgeStatus == 1,
            x => x.IqcOrderCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.IqcOrderCode,
            DictLabel = e.IqcOrderCode,
        }).ToList();
    }

    /// <summary>
    /// 创建进货检验单
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktIqcOrderHeaderDto> CreateIqcOrderHeaderAsync(TaktIqcOrderHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktIqcOrderHeader>();
        var existingRows = await _iqcOrderHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
        var generated = await _numberingGenerator.GenerateNextAsync(
            "LG-QLT-IQC-ORD",
            existingRows
                .Select(x => (string?)x.IqcOrderCode)
                .Where(x => x != null && x.StartsWith("24", StringComparison.Ordinal))
                .ToList());
        if (string.IsNullOrWhiteSpace(generated.BusinessCode))
        {
            throw new TaktBusinessException("IQC检验单编码生成失败");
        }
        entity.IqcOrderCode = generated.BusinessCode;
        var isUnique_ix_takt_logistics_quality_iqc_order_iqc_order_unique = await _uniqueValidator.IsUniqueAsync(
            _iqcOrderHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.IqcOrderCode == entity.IqcOrderCode);
        if (!isUnique_ix_takt_logistics_quality_iqc_order_iqc_order_unique)
        {
            throw new TaktBusinessException("进货检验单的PlantCode、IqcOrderCode已存在");
        }
        entity = await _iqcOrderHeaderRepository.CreateAsync(entity);
                await SaveIqcOrderHeaderChildrenAsync(entity, dto);
        return await GetIqcOrderHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktIqcOrderHeaderDto>();
    }

    /// <summary>
    /// 更新进货检验单
    /// </summary>
    /// <param name="id">进货检验单ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktIqcOrderHeaderDto> UpdateIqcOrderHeaderAsync(long id, TaktIqcOrderHeaderUpdateDto dto)
    {
        var entity = await _iqcOrderHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("进货检验单不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_quality_iqc_order_iqc_order_unique = await _uniqueValidator.IsUniqueAsync(
            _iqcOrderHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.IqcOrderCode == entity.IqcOrderCode,
            id);
        if (!isUnique_ix_takt_logistics_quality_iqc_order_iqc_order_unique)
        {
            throw new TaktBusinessException("进货检验单的PlantCode、IqcOrderCode已存在");
        }
        await _iqcOrderHeaderRepository.UpdateAsync(entity);
                await SaveIqcOrderHeaderChildrenAsync(entity, dto);
        return await GetIqcOrderHeaderByIdAsync(id) ?? throw new TaktBusinessException("进货检验单不存在");
    }

    /// <summary>
    /// 删除进货检验单
    /// </summary>
    /// <param name="id">进货检验单ID</param>
    /// <returns>任务</returns>
    public async Task DeleteIqcOrderHeaderByIdAsync(long id)
    {
        var entity = await _iqcOrderHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("进货检验单不存在或已删除");
        }
        await _iqcOrderLineRepository.DeleteAsync(x => x.IqcOrderHeaderId == entity.Id);
        var deleted = await _iqcOrderHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("进货检验单不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除进货检验单
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteIqcOrderHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteIqcOrderHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新进货检验单状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktIqcOrderHeaderDto> UpdateIqcOrderHeaderStatusAsync(TaktIqcOrderHeaderStatusDto dto)
    {
        var entity = await _iqcOrderHeaderRepository.GetByIdAsync(dto.IqcOrderHeaderId);
        if (entity == null)
        {
            throw new TaktBusinessException("进货检验单不存在");
        }
        entity.JudgeStatus = dto.JudgeStatus;
        await _iqcOrderHeaderRepository.UpdateAsync(entity);
        return await GetIqcOrderHeaderByIdAsync(dto.IqcOrderHeaderId) ?? throw new TaktBusinessException("进货检验单不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetIqcOrderHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktIqcOrderHeaderTemplateDto>(
            sheetName ?? "IqcOrderHeaderTpl",
            fileName ?? "进货检验单导入模板.xlsx");
    }

    /// <summary>
    /// 导入进货检验单
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportIqcOrderHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktIqcOrderHeaderImportDto>(fileStream, sheetName ?? "IqcOrderHeaderTpl");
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
                var entity = rows[i].Adapt<TaktIqcOrderHeader>();
                var importKey = $"{entity.PlantCode}|{entity.IqcOrderCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、IqcOrderCode）");
                }
                var isUnique_ix_takt_logistics_quality_iqc_order_iqc_order_unique = await _uniqueValidator.IsUniqueAsync(
                    _iqcOrderHeaderRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.IqcOrderCode == entity.IqcOrderCode);
                if (!isUnique_ix_takt_logistics_quality_iqc_order_iqc_order_unique)
                {
                    throw new TaktBusinessException("进货检验单的PlantCode、IqcOrderCode已存在");
                }
                await _iqcOrderHeaderRepository.CreateAsync(entity);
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
    /// 导出进货检验单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportIqcOrderHeaderAsync(TaktIqcOrderHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktIqcOrderHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktIqcOrderHeaderExportDto>(),
                sheetName ?? "IqcOrderHeader",
                fileName ?? "进货检验单导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _iqcOrderHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktIqcOrderHeaderExportDto>(),
                sheetName ?? "IqcOrderHeader",
                fileName ?? "进货检验单导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktIqcOrderHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "IqcOrderHeader",
            fileName ?? "进货检验单导出.xlsx");
    }

    // ========================================
    // 扩展方法（保留）
    // ========================================

    /// <summary>
    /// 获取 IQC 检验统计（数据看板）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>IQC 检验统计</returns>
    public async Task<TaktIqcOrderHeaderStatDto> GetIqcOrderHeaderStatAsync(TaktQualityStatQueryDto queryDto)
    {
        EnsureThreeLayerContext();
        var (start, end, statMonth) = TaktStatMonthRangeHelper.ResolveMonthRange(
            queryDto.InspectionDateStart,
            queryDto.InspectionDateEnd);
        var tenantCode = CurrentTenantCode;
        var companyCode = CurrentCompanyCode;
        Expression<Func<TaktIqcOrderHeader, bool>> predicate = x =>
            x.TenantCode == tenantCode
            && x.CompanyCode == companyCode
            && x.InspectionDate != null
            && x.InspectionDate >= start
            && x.InspectionDate <= end;
        var monthOrderCount = await _iqcOrderHeaderRepository.CountAsync(predicate);
        var monthSampleQuantity = await _iqcOrderHeaderRepository.SumAsync(x => x.TotalSampleQuantity, predicate);
        var monthQualifiedQuantity = await _iqcOrderHeaderRepository.SumAsync(x => x.TotalQualifiedQuantity, predicate);
        var monthUnqualifiedQuantity = await _iqcOrderHeaderRepository.SumAsync(x => x.TotalUnqualifiedQuantity, predicate);
        return new TaktIqcOrderHeaderStatDto
        {
            StatMonth = statMonth,
            MonthOrderCount = monthOrderCount,
            MonthSampleQuantity = monthSampleQuantity,
            MonthQualifiedQuantity = monthQualifiedQuantity,
            MonthUnqualifiedQuantity = monthUnqualifiedQuantity,
            MonthPassRatePercent = TaktQualityStatHelper.CalculatePassRatePercent(monthQualifiedQuantity, monthSampleQuantity),
        };
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废进货检验单明细标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="iqcOrderHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkIqcOrderHeaderItemsObsoleteAsync(long iqcOrderHeaderId)
    {
        if (iqcOrderHeaderId <= 0)
        {
            return;
        }
        var rows = await _iqcOrderLineRepository.GetListAsync(
            x => x.IqcOrderHeaderId == iqcOrderHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _iqcOrderLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充进货检验单详情（加载 OneToMany 子表：进货检验单明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillIqcOrderHeaderDetailsAsync(TaktIqcOrderHeaderDto dto, TaktIqcOrderHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 进货检验单明细 → dto.Items（含作废行）
        var items = await _iqcOrderLineRepository.GetListAsync(x => x.IqcOrderHeaderId == entity.Id);
        dto.Items = items.Adapt<List<TaktIqcOrderLineDto>>();
    }

    /// <summary>
    /// 保存进货检验单子表级联（进货检验单明细；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveIqcOrderHeaderChildrenAsync(TaktIqcOrderHeader entity, TaktIqcOrderHeaderCreateDto dto)
    {
        // 进货检验单明细（Items）
        List<TaktIqcOrderLineUpdateDto>? itemsForSave;
        if (dto is TaktIqcOrderHeaderUpdateDto updateDtoForItems && updateDtoForItems.Items != null)
        {
            itemsForSave = updateDtoForItems.Items;
        }
        else if (dto.Items != null)
        {
            itemsForSave = dto.Items.Adapt<List<TaktIqcOrderLineUpdateDto>>();
        }
        else
        {
            itemsForSave = null;
        }
        if (itemsForSave is not { Count: > 0 })
        {
            await MarkIqcOrderHeaderItemsObsoleteAsync(entity.Id);
        }
        else
        {
            var existingList = await _iqcOrderLineRepository.GetListAsync(x => x.IqcOrderHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktIqcOrderLine>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < itemsForSave.Count; i++)
            {
                var childDto = itemsForSave[i];
                childDto.IqcOrderHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.IqcOrderCode = entity.IqcOrderCode;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("进货检验单明细第{i + 1}项与本次提交的其他项重复（CompanyCode、IqcOrderHeaderId、LineNumber）");
                }
                if (childDto.IqcOrderLineId > 0)
                {
                    if (!existingById.TryGetValue(childDto.IqcOrderLineId, out var target))
                    {
                        throw new TaktBusinessException("进货检验单明细不存在（IqcOrderLineId={childDto.IqcOrderLineId}）");
                    }
                    if (target.IqcOrderHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("进货检验单明细不属于当前主表（IqcOrderLineId={childDto.IqcOrderLineId}）");
                    }
                    submittedIds.Add(childDto.IqcOrderLineId);
                    var isUniqueUpdate_ix_takt_logistics_quality_iqc_order_item_order_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _iqcOrderLineRepository,
                        x => x.IqcOrderHeaderId == x.IqcOrderHeaderId
                && x.LineNumber == x.LineNumber,
                        childDto.IqcOrderLineId);
                    if (!isUniqueUpdate_ix_takt_logistics_quality_iqc_order_item_order_line_unique)
                    {
                        throw new TaktBusinessException("进货检验单明细的IqcOrderHeaderId、LineNumber已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.IqcOrderLineId;
                    target.IqcOrderHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    _operationRoundingService.ApplyIqcOrderLine(target);
                    await _iqcOrderLineRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_takt_logistics_quality_iqc_order_item_order_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _iqcOrderLineRepository,
                        x => x.IqcOrderHeaderId == x.IqcOrderHeaderId
                && x.LineNumber == x.LineNumber);
                    if (!isUniqueCreate_ix_takt_logistics_quality_iqc_order_item_order_line_unique)
                    {
                        throw new TaktBusinessException("进货检验单明细的IqcOrderHeaderId、LineNumber已存在");
                    }
                    var child = childDto.Adapt<TaktIqcOrderLine>();
                    child.Id = 0;
                    child.IqcOrderHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    _operationRoundingService.ApplyIqcOrderLine(child);
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _iqcOrderLineRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.IqcOrderCode) ? entity.IqcOrderCode : entity.Id.ToString();
                    var maxLine = existingList.Count > 0 ? existingList.Max(x => x.LineNumber) : 0;
                    var lineSeq = _lineNumberGenerator.GenerateSequence(businessCode, needLine.Count, maxLine).ToList();
                    var lineIdx = 0;
                    foreach (var child in toCreate)
                    {
                        if (child.LineNumber <= 0)
                        {
                            child.LineNumber = lineSeq[lineIdx++];
                        }
                    }
                }
                await _iqcOrderLineRepository.CreateRangeAsync(toCreate);
            }
        }
        await RefreshIqcOrderQuantityAsync(entity);
    }

    /// <summary>
    /// 按未作废明细回填进货总数、总抽样数量、总合格数量、总不合格数量、总验退数量。
    /// </summary>
    /// <param name="header">进货检验单</param>
    /// <returns>任务</returns>
    private async Task RefreshIqcOrderQuantityAsync(TaktIqcOrderHeader header)
    {
        var lines = await _iqcOrderLineRepository.GetListAsync(x => x.IqcOrderHeaderId == header.Id);
        _operationRoundingService.ApplyIqcOrderHeader(header, lines);
        await _iqcOrderHeaderRepository.UpdateAsync(header);
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建进货检验单查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktIqcOrderHeader, bool>> QueryExpression(TaktIqcOrderHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktIqcOrderHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.SourceCode != null && x.SourceCode.Contains(keywords))
                || (x.IqcOrderCode != null && x.IqcOrderCode.Contains(keywords))
                || (x.SupplierCode != null && x.SupplierCode.Contains(keywords))
                || (x.JudgeByEmployeeName != null && x.JudgeByEmployeeName.Contains(keywords))
                || (x.JudgeDescription != null && x.JudgeDescription.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceCode))
        {
            var sourceCode = queryDto.SourceCode;
            exp = exp.And(x => x.SourceCode != null && x.SourceCode.Contains(sourceCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.IqcOrderCode))
        {
            var iqcOrderCode = queryDto.IqcOrderCode;
            exp = exp.And(x => x.IqcOrderCode != null && x.IqcOrderCode.Contains(iqcOrderCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SupplierCode))
        {
            var supplierCode = queryDto.SupplierCode;
            exp = exp.And(x => x.SupplierCode != null && x.SupplierCode.Contains(supplierCode));
        }

        if (queryDto?.TotalPurchaseQuantity.HasValue == true)
        {
            var totalPurchaseQuantity = queryDto.TotalPurchaseQuantity.Value;
            exp = exp.And(x => x.TotalPurchaseQuantity == totalPurchaseQuantity);
        }

        if (queryDto?.TotalSampleQuantity.HasValue == true)
        {
            var totalSampleQuantity = queryDto.TotalSampleQuantity.Value;
            exp = exp.And(x => x.TotalSampleQuantity == totalSampleQuantity);
        }

        if (queryDto?.TotalQualifiedQuantity.HasValue == true)
        {
            var totalQualifiedQuantity = queryDto.TotalQualifiedQuantity.Value;
            exp = exp.And(x => x.TotalQualifiedQuantity == totalQualifiedQuantity);
        }

        if (queryDto?.TotalUnqualifiedQuantity.HasValue == true)
        {
            var totalUnqualifiedQuantity = queryDto.TotalUnqualifiedQuantity.Value;
            exp = exp.And(x => x.TotalUnqualifiedQuantity == totalUnqualifiedQuantity);
        }

        if (queryDto?.TotalInspectionReturnQuantity.HasValue == true)
        {
            var totalInspectionReturnQuantity = queryDto.TotalInspectionReturnQuantity.Value;
            exp = exp.And(x => x.TotalInspectionReturnQuantity == totalInspectionReturnQuantity);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.JudgeByEmployeeName))
        {
            var judgeBy = queryDto.JudgeByEmployeeName;
            exp = exp.And(x => x.JudgeByEmployeeName != null && x.JudgeByEmployeeName.Contains(judgeBy));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.JudgeDescription))
        {
            var judgeDescription = queryDto.JudgeDescription;
            exp = exp.And(x => x.JudgeDescription != null && x.JudgeDescription.Contains(judgeDescription));
        }

        if (queryDto?.JudgeStatus.HasValue == true)
        {
            var judgeStatus = queryDto.JudgeStatus.Value;
            exp = exp.And(x => x.JudgeStatus == judgeStatus);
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

        if (queryDto?.InspectionDateStart.HasValue == true)
        {
            var inspectionDateStart = queryDto.InspectionDateStart.Value;
            exp = exp.And(x => x.InspectionDate >= inspectionDateStart);
        }

        if (queryDto?.InspectionDateEnd.HasValue == true)
        {
            var inspectionDateEnd = queryDto.InspectionDateEnd.Value;
            exp = exp.And(x => x.InspectionDate <= inspectionDateEnd);
        }

        if (queryDto?.JudgeDateStart.HasValue == true)
        {
            var judgeDateStart = queryDto.JudgeDateStart.Value;
            exp = exp.And(x => x.JudgeDate >= judgeDateStart);
        }

        if (queryDto?.JudgeDateEnd.HasValue == true)
        {
            var judgeDateEnd = queryDto.JudgeDateEnd.Value;
            exp = exp.And(x => x.JudgeDate <= judgeDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktIqcOrderHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.SourceCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.IqcOrderCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SupplierCode))
        {
            return true;
        }
        if (queryDto.TotalPurchaseQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.TotalSampleQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.TotalQualifiedQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.TotalUnqualifiedQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.TotalInspectionReturnQuantity.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.JudgeByEmployeeName))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.JudgeDescription))
        {
            return true;
        }
        if (queryDto.JudgeStatus.HasValue)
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
        if (queryDto.InspectionDateStart.HasValue || queryDto.InspectionDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.JudgeDateStart.HasValue || queryDto.JudgeDateEnd.HasValue)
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
