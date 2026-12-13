// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastHeaderService.cs
// 创建时间：2026-12-09
// 创建人：Takt365(Cursor AI)
// 功能描述：销售预测应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Mds;
using Takt.Domain.Entities.Logistics.Manufacturing.Mds;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Mds;

/// <summary>
/// 销售预测应用服务
/// </summary>
public class TaktSalesForecastHeaderService : TaktServiceBase, ITaktSalesForecastHeaderService
{
    private readonly ITaktApprovalRepository<TaktSalesForecastHeader> _salesForecastHeaderRepository;
    private readonly ITaktCompanyRepository<TaktSalesForecastLine> _salesForecastLineRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="salesForecastHeaderRepository">销售预测仓储</param>
    /// <param name="salesForecastLineRepository">SalesForecastLine仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktSalesForecastHeaderService(
        ITaktApprovalRepository<TaktSalesForecastHeader> salesForecastHeaderRepository,
        ITaktCompanyRepository<TaktSalesForecastLine> salesForecastLineRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _salesForecastHeaderRepository = salesForecastHeaderRepository;
        _salesForecastLineRepository = salesForecastLineRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取销售预测列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktSalesForecastHeaderDto>> GetSalesForecastHeaderListAsync(TaktSalesForecastHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktSalesForecastHeaderDto>.Create(
                new List<TaktSalesForecastHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _salesForecastHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktSalesForecastHeaderDto>.Create(
            data.Adapt<List<TaktSalesForecastHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取销售预测
    /// </summary>
    /// <param name="id">销售预测ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesForecastHeaderDto?> GetSalesForecastHeaderByIdAsync(long id)
    {
        var entity = await _salesForecastHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktSalesForecastHeaderDto>();
        await FillSalesForecastHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取销售预测选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetSalesForecastHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _salesForecastHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.PlanStatus == 1,
            x => x.SalesForecastCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.SalesForecastCode,
            DictLabel = e.SalesForecastCode,
        }).ToList();
    }

    /// <summary>
    /// 创建销售预测
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesForecastHeaderDto> CreateSalesForecastHeaderAsync(TaktSalesForecastHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktSalesForecastHeader>();
        var isUnique_ix_takt_logistics_manufacturing_mds_sales_forecast_unique = await _uniqueValidator.IsUniqueAsync(
            _salesForecastHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.SalesForecastCode == entity.SalesForecastCode);
        if (!isUnique_ix_takt_logistics_manufacturing_mds_sales_forecast_unique)
        {
            throw new TaktBusinessException("销售预测的PlantCode、SalesForecastCode已存在");
        }
        var isUnique_ix_takt_logistics_manufacturing_mds_sales_forecast_version_unique = await _uniqueValidator.IsUniqueAsync(
            _salesForecastHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.SupplierCode == entity.SupplierCode
                && x.PlanVersionCode == entity.PlanVersionCode
                && x.FiscalYear == entity.FiscalYear
                && x.PlanMonth == entity.PlanMonth);
        if (!isUnique_ix_takt_logistics_manufacturing_mds_sales_forecast_version_unique)
        {
            throw new TaktBusinessException("销售预测的PlantCode、SupplierCode、PlanVersionCode、FiscalYear、PlanMonth已存在");
        }
        entity = await _salesForecastHeaderRepository.CreateAsync(entity);
                await SaveSalesForecastHeaderChildrenAsync(entity, dto);
        return await GetSalesForecastHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktSalesForecastHeaderDto>();
    }

    /// <summary>
    /// 更新销售预测
    /// </summary>
    /// <param name="id">销售预测ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesForecastHeaderDto> UpdateSalesForecastHeaderAsync(long id, TaktSalesForecastHeaderUpdateDto dto)
    {
        var entity = await _salesForecastHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("销售预测不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_manufacturing_mds_sales_forecast_unique = await _uniqueValidator.IsUniqueAsync(
            _salesForecastHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.SalesForecastCode == entity.SalesForecastCode,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_mds_sales_forecast_unique)
        {
            throw new TaktBusinessException("销售预测的PlantCode、SalesForecastCode已存在");
        }
        var isUnique_ix_takt_logistics_manufacturing_mds_sales_forecast_version_unique = await _uniqueValidator.IsUniqueAsync(
            _salesForecastHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.SupplierCode == entity.SupplierCode
                && x.PlanVersionCode == entity.PlanVersionCode
                && x.FiscalYear == entity.FiscalYear
                && x.PlanMonth == entity.PlanMonth,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_mds_sales_forecast_version_unique)
        {
            throw new TaktBusinessException("销售预测的PlantCode、SupplierCode、PlanVersionCode、FiscalYear、PlanMonth已存在");
        }
        await _salesForecastHeaderRepository.UpdateAsync(entity);
                await SaveSalesForecastHeaderChildrenAsync(entity, dto);
        return await GetSalesForecastHeaderByIdAsync(id) ?? throw new TaktBusinessException("销售预测不存在");
    }

    /// <summary>
    /// 删除销售预测
    /// </summary>
    /// <param name="id">销售预测ID</param>
    /// <returns>任务</returns>
    public async Task DeleteSalesForecastHeaderByIdAsync(long id)
    {
        var entity = await _salesForecastHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("销售预测不存在或已删除");
        }
        await _salesForecastLineRepository.DeleteAsync(x => x.SalesForecastHeaderId == entity.Id);
        var deleted = await _salesForecastHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("销售预测不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除销售预测
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteSalesForecastHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteSalesForecastHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新销售预测状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesForecastHeaderDto> UpdateSalesForecastHeaderStatusAsync(TaktSalesForecastHeaderStatusDto dto)
    {
        var entity = await _salesForecastHeaderRepository.GetByIdAsync(dto.SalesForecastHeaderId);
        if (entity == null)
        {
            throw new TaktBusinessException("销售预测不存在");
        }
        entity.PlanStatus = dto.PlanStatus;
        await _salesForecastHeaderRepository.UpdateAsync(entity);
        return await GetSalesForecastHeaderByIdAsync(dto.SalesForecastHeaderId) ?? throw new TaktBusinessException("销售预测不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetSalesForecastHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateSheetsAsync(
            new (Type TemplateType, string SheetName)[]
            {
                (typeof(TaktSalesForecastHeaderTemplateDto), sheetName ?? "SalesForecastHeaderTpl"),
                (typeof(TaktSalesForecastLineTemplateDto), "SalesForecastLineTpl"),
            },
            fileName ?? "销售预测导入模板.xlsx");
    }

    /// <summary>
    /// 导入销售预测
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportSalesForecastHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktSalesForecastHeaderImportDto>(fileStream, sheetName ?? "SalesForecastHeaderTpl");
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
                var entity = rows[i].Adapt<TaktSalesForecastHeader>();
                var importKey = $"{entity.PlantCode}|{entity.SalesForecastCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、SalesForecastCode）");
                }
                var isUnique_ix_takt_logistics_manufacturing_mds_sales_forecast_unique = await _uniqueValidator.IsUniqueAsync(
                    _salesForecastHeaderRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.SalesForecastCode == entity.SalesForecastCode);
                if (!isUnique_ix_takt_logistics_manufacturing_mds_sales_forecast_unique)
                {
                    throw new TaktBusinessException("销售预测的PlantCode、SalesForecastCode已存在");
                }
                var isUnique_ix_takt_logistics_manufacturing_mds_sales_forecast_version_unique = await _uniqueValidator.IsUniqueAsync(
                    _salesForecastHeaderRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.SupplierCode == entity.SupplierCode
                        && x.PlanVersionCode == entity.PlanVersionCode
                        && x.FiscalYear == entity.FiscalYear
                        && x.PlanMonth == entity.PlanMonth);
                if (!isUnique_ix_takt_logistics_manufacturing_mds_sales_forecast_version_unique)
                {
                    throw new TaktBusinessException("销售预测的PlantCode、SupplierCode、PlanVersionCode、FiscalYear、PlanMonth已存在");
                }
                await _salesForecastHeaderRepository.CreateAsync(entity);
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
    /// 导出销售预测
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportSalesForecastHeaderAsync(TaktSalesForecastHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktSalesForecastHeaderQueryDto();
        var headerSheetName = sheetName ?? "SalesForecastHeader";
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportSheetsAsync(
                new TaktExcelExportSheet[]
                {
                    new TaktExcelExportSheet(headerSheetName, new List<TaktSalesForecastHeaderExportDto>()),
                new TaktExcelExportSheet("SalesForecastLine", new List<TaktSalesForecastLineExportDto>()),
                },
                fileName ?? "销售预测导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _salesForecastHeaderRepository.GetListAsync(predicate) ?? new List<TaktSalesForecastHeader>();
        var exportData = list.Adapt<List<TaktSalesForecastHeaderExportDto>>();
        var headerIds = list.Select(x => x.Id).ToList();
        const int headerIdChunkSize = 500;
        var salesForecastLineRows = new List<TaktSalesForecastLine>();
        for (var headerIdOffset = 0; headerIdOffset < headerIds.Count; headerIdOffset += headerIdChunkSize)
        {
            var headerIdChunk = headerIds.Skip(headerIdOffset).Take(headerIdChunkSize).ToList();
            var part = await _salesForecastLineRepository.GetListAsync(x => headerIdChunk.Contains(x.SalesForecastHeaderId) && x.IsObsolete == 0);
            if (part is { Count: > 0 })
            {
                salesForecastLineRows.AddRange(part);
            }
        }
        var salesForecastLineExport = salesForecastLineRows.Adapt<List<TaktSalesForecastLineExportDto>>();
        return await TaktExcelHelper.ExportSheetsAsync(
            new TaktExcelExportSheet[]
            {
                new TaktExcelExportSheet(headerSheetName, exportData),
                new TaktExcelExportSheet("SalesForecastLine", salesForecastLineExport),
            },
            fileName ?? "销售预测导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废销售预测明细标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="salesForecastHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkSalesForecastLinesObsoleteAsync(long salesForecastHeaderId)
    {
        if (salesForecastHeaderId <= 0)
        {
            return;
        }
        var rows = await _salesForecastLineRepository.GetListAsync(
            x => x.SalesForecastHeaderId == salesForecastHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _salesForecastLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充销售预测详情（加载 OneToMany 子表：销售预测明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillSalesForecastHeaderDetailsAsync(TaktSalesForecastHeaderDto dto, TaktSalesForecastHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 销售预测明细 → dto.Lines（含作废行）
        var lines = await _salesForecastLineRepository.GetListAsync(x => x.SalesForecastHeaderId == entity.Id);
        dto.Lines = lines.Adapt<List<TaktSalesForecastLineDto>>();
    }

    /// <summary>
    /// 保存销售预测子表级联（销售预测明细；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveSalesForecastHeaderChildrenAsync(TaktSalesForecastHeader entity, TaktSalesForecastHeaderCreateDto dto)
    {
        // 销售预测明细（Lines）
        List<TaktSalesForecastLineUpdateDto>? linesForSave;
        if (dto is TaktSalesForecastHeaderUpdateDto updateDtoForLines && updateDtoForLines.Lines != null)
        {
            linesForSave = updateDtoForLines.Lines;
        }
        else if (dto.Lines != null)
        {
            linesForSave = dto.Lines.Adapt<List<TaktSalesForecastLineUpdateDto>>();
        }
        else
        {
            linesForSave = null;
        }
        if (linesForSave is not { Count: > 0 })
        {
            await MarkSalesForecastLinesObsoleteAsync(entity.Id);
            return;
        }
        else
        {
            var existingList = await _salesForecastLineRepository.GetListAsync(x => x.SalesForecastHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktSalesForecastLine>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < linesForSave.Count; i++)
            {
                var childDto = linesForSave[i];
                childDto.SalesForecastHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.SalesForecastCode = entity.SalesForecastCode;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("销售预测明细第{i + 1}项与本次提交的其他项重复（CompanyCode、SalesForecastHeaderId、LineNumber）");
                }
                if (childDto.SalesForecastLineId > 0)
                {
                    if (!existingById.TryGetValue(childDto.SalesForecastLineId, out var target))
                    {
                        throw new TaktBusinessException("销售预测明细不存在（SalesForecastLineId={childDto.SalesForecastLineId}）");
                    }
                    if (target.SalesForecastHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("销售预测明细不属于当前主表（SalesForecastLineId={childDto.SalesForecastLineId}）");
                    }
                    submittedIds.Add(childDto.SalesForecastLineId);
                    childDto.Adapt(target);
                    target.Id = childDto.SalesForecastLineId;
                    target.SalesForecastHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    await _salesForecastLineRepository.UpdateAsync(target);
                }
                else
                {
                    var child = childDto.Adapt<TaktSalesForecastLine>();
                    child.Id = 0;
                    child.SalesForecastHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _salesForecastLineRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.SalesForecastCode) ? entity.SalesForecastCode : entity.Id.ToString();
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
                await _salesForecastLineRepository.CreateRangeAsync(toCreate);
            }
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建销售预测查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktSalesForecastHeader, bool>> QueryExpression(TaktSalesForecastHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktSalesForecastHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.SalesForecastCode != null && x.SalesForecastCode.Contains(keywords))
                || (x.FiscalYear != null && x.FiscalYear.Contains(keywords))
                || (x.CurrencyCode != null && x.CurrencyCode.Contains(keywords))
                || (x.SupplierCode != null && x.SupplierCode.Contains(keywords))
                || (x.SupplierName1 != null && x.SupplierName1.Contains(keywords))
                || (x.PlanVersionCode != null && x.PlanVersionCode.Contains(keywords))
                || (x.PlanVersionName != null && x.PlanVersionName.Contains(keywords))
                || (x.SalesProduct != null && x.SalesProduct.Contains(keywords))
                || (x.PlanDescription != null && x.PlanDescription.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.SalesForecastCode))
        {
            var salesForecastCode = queryDto.SalesForecastCode;
            exp = exp.And(x => x.SalesForecastCode != null && x.SalesForecastCode.Contains(salesForecastCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.FiscalYear))
        {
            var fiscalYear = queryDto.FiscalYear;
            exp = exp.And(x => x.FiscalYear != null && x.FiscalYear.Contains(fiscalYear));
        }

        if (queryDto?.PlanMonth.HasValue == true)
        {
            var planMonth = queryDto.PlanMonth.Value;
            exp = exp.And(x => x.PlanMonth == planMonth);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CurrencyCode))
        {
            var currencyCode = queryDto.CurrencyCode;
            exp = exp.And(x => x.CurrencyCode != null && x.CurrencyCode.Contains(currencyCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SupplierCode))
        {
            var supplierCode = queryDto.SupplierCode;
            exp = exp.And(x => x.SupplierCode != null && x.SupplierCode.Contains(supplierCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SupplierName1))
        {
            var supplierName1 = queryDto.SupplierName1;
            exp = exp.And(x => x.SupplierName1 != null && x.SupplierName1.Contains(supplierName1));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PlanVersionCode))
        {
            var planVersionCode = queryDto.PlanVersionCode;
            exp = exp.And(x => x.PlanVersionCode != null && x.PlanVersionCode.Contains(planVersionCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PlanVersionName))
        {
            var planVersionName = queryDto.PlanVersionName;
            exp = exp.And(x => x.PlanVersionName != null && x.PlanVersionName.Contains(planVersionName));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SalesProduct))
        {
            var salesProduct = queryDto.SalesProduct;
            exp = exp.And(x => x.SalesProduct != null && x.SalesProduct.Contains(salesProduct));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PlanDescription))
        {
            var planDescription = queryDto.PlanDescription;
            exp = exp.And(x => x.PlanDescription != null && x.PlanDescription.Contains(planDescription));
        }

        if (queryDto?.PlanStatus.HasValue == true)
        {
            var planStatus = queryDto.PlanStatus.Value;
            exp = exp.And(x => x.PlanStatus == planStatus);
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

        if (queryDto?.PlanDateStart.HasValue == true)
        {
            var planDateStart = queryDto.PlanDateStart.Value;
            exp = exp.And(x => x.PlanDate >= planDateStart);
        }

        if (queryDto?.PlanDateEnd.HasValue == true)
        {
            var planDateEnd = queryDto.PlanDateEnd.Value;
            exp = exp.And(x => x.PlanDate <= planDateEnd);
        }

        if (queryDto?.ReceiveDateStart.HasValue == true)
        {
            var receiveDateStart = queryDto.ReceiveDateStart.Value;
            exp = exp.And(x => x.ReceiveDate >= receiveDateStart);
        }

        if (queryDto?.ReceiveDateEnd.HasValue == true)
        {
            var receiveDateEnd = queryDto.ReceiveDateEnd.Value;
            exp = exp.And(x => x.ReceiveDate <= receiveDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktSalesForecastHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.SalesForecastCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.FiscalYear))
        {
            return true;
        }
        if (queryDto.PlanMonth.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CurrencyCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SupplierCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SupplierName1))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PlanVersionCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PlanVersionName))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SalesProduct))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PlanDescription))
        {
            return true;
        }
        if (queryDto.PlanStatus.HasValue)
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
        if (queryDto.PlanDateStart.HasValue || queryDto.PlanDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.ReceiveDateStart.HasValue || queryDto.ReceiveDateEnd.HasValue)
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
