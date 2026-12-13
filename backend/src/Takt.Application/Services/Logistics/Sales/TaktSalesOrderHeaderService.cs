// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Sales
// 文件名称：TaktSalesOrderHeaderService.cs
// 创建时间：2026-11-09
// 创建人：Takt365(Cursor AI)
// 功能描述：销售订单应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Sales;
using Takt.Domain.Entities.Logistics.Sales;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Sales;

/// <summary>
/// 销售订单应用服务
/// </summary>
public class TaktSalesOrderHeaderService : TaktServiceBase, ITaktSalesOrderHeaderService
{
    private readonly ITaktCompanyRepository<TaktSalesOrderHeader> _salesOrderHeaderRepository;
    private readonly ITaktCompanyRepository<TaktSalesOrderLine> _salesOrderLineRepository;
    private readonly ITaktApprovalRepository<TaktSalesQuotationHeader> _salesQuotationHeaderRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;
    private readonly ITaktNumberingGenerator _numberingGenerator;
    private readonly ITaktSalesRoundingService _salesRoundingService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="salesOrderHeaderRepository">销售订单仓储</param>
    /// <param name="salesOrderLineRepository">SalesOrderLine仓储</param>
    /// <param name="salesQuotationHeaderRepository">销售报价仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="numberingGenerator">编码生成器</param>
    /// <param name="salesRoundingService">销售舍入服务</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktSalesOrderHeaderService(
        ITaktCompanyRepository<TaktSalesOrderHeader> salesOrderHeaderRepository,
        ITaktCompanyRepository<TaktSalesOrderLine> salesOrderLineRepository,
        ITaktApprovalRepository<TaktSalesQuotationHeader> salesQuotationHeaderRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktNumberingGenerator numberingGenerator,
        ITaktSalesRoundingService salesRoundingService,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _salesOrderHeaderRepository = salesOrderHeaderRepository;
        _salesOrderLineRepository = salesOrderLineRepository;
        _salesQuotationHeaderRepository = salesQuotationHeaderRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
        _numberingGenerator = numberingGenerator;
        _salesRoundingService = salesRoundingService;
    }

    /// <summary>
    /// 获取销售订单列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktSalesOrderHeaderDto>> GetSalesOrderHeaderListAsync(TaktSalesOrderHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktSalesOrderHeaderDto>.Create(
                new List<TaktSalesOrderHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _salesOrderHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktSalesOrderHeaderDto>.Create(
            data.Adapt<List<TaktSalesOrderHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取销售订单
    /// </summary>
    /// <param name="id">销售订单ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesOrderHeaderDto?> GetSalesOrderHeaderByIdAsync(long id)
    {
        var entity = await _salesOrderHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktSalesOrderHeaderDto>();
        await FillSalesOrderHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取销售订单选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetSalesOrderHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktSalesOrderHeader>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.OrderStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.SalesOrderCode != null && x.SalesOrderCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _salesOrderHeaderRepository.GetListAsync(
            predicate,
            x => x.SalesOrderCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.SalesOrderCode,
            DictLabel = e.SalesOrderCode,
        }).ToList();
    }

    /// <summary>
    /// 创建销售订单
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesOrderHeaderDto> CreateSalesOrderHeaderAsync(TaktSalesOrderHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktSalesOrderHeader>();
        await _salesRoundingService.ApplySalesHeaderAsync(entity);
        var year = DateTime.Now.Year;
        var ruleCode = ResolveSalesOrderNumberingRuleCode(entity.SalesOrderType);
        var existingRows = await _salesOrderHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
        var generated = await _numberingGenerator.GenerateNextAsync(
            ruleCode,
            existingRows.Where(x => x.CreatedAt.Year == year).Select(x => (string?)x.SalesOrderCode).ToList());
        if (string.IsNullOrWhiteSpace(generated.BusinessCode))
        {
            throw new TaktBusinessException("销售订单编码生成失败");
        }
        entity.SalesOrderCode = generated.BusinessCode;
        var isUnique_ix_takt_logistics_sales_order_so_unique = await _uniqueValidator.IsUniqueAsync(
            _salesOrderHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.SalesOrderCode == entity.SalesOrderCode);
        if (!isUnique_ix_takt_logistics_sales_order_so_unique)
        {
            throw new TaktBusinessException("销售订单的PlantCode、SalesOrderCode已存在");
        }
        entity = await _salesOrderHeaderRepository.CreateAsync(entity);
                await SaveSalesOrderHeaderChildrenAsync(entity, dto);
        await RefreshQuotationLinksForOrderAsync(entity.Id);
        return await GetSalesOrderHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktSalesOrderHeaderDto>();
    }

    /// <summary>
    /// 更新销售订单
    /// </summary>
    /// <param name="id">销售订单ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesOrderHeaderDto> UpdateSalesOrderHeaderAsync(long id, TaktSalesOrderHeaderUpdateDto dto)
    {
        var entity = await _salesOrderHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("销售订单不存在");
        }
        var previousQuotationCodes = await ListQuotationCodesOnOrderAsync(entity.Id);
        dto.Adapt(entity);
        await _salesRoundingService.ApplySalesHeaderAsync(entity);
        var isUnique_ix_takt_logistics_sales_order_so_unique = await _uniqueValidator.IsUniqueAsync(
            _salesOrderHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.SalesOrderCode == entity.SalesOrderCode,
            id);
        if (!isUnique_ix_takt_logistics_sales_order_so_unique)
        {
            throw new TaktBusinessException("销售订单的PlantCode、SalesOrderCode已存在");
        }
        await _salesOrderHeaderRepository.UpdateAsync(entity);
                await SaveSalesOrderHeaderChildrenAsync(entity, dto);
        foreach (var code in previousQuotationCodes)
        {
            await RefreshQuotationHasSalesOrderAsync(code);
        }
        await RefreshQuotationLinksForOrderAsync(entity.Id);
        return await GetSalesOrderHeaderByIdAsync(id) ?? throw new TaktBusinessException("销售订单不存在");
    }

    /// <summary>
    /// 删除销售订单
    /// </summary>
    /// <param name="id">销售订单ID</param>
    /// <returns>任务</returns>
    public async Task DeleteSalesOrderHeaderByIdAsync(long id)
    {
        var entity = await _salesOrderHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("销售订单不存在或已删除");
        }
        var quotationCodes = await ListQuotationCodesOnOrderAsync(entity.Id);
        await _salesOrderLineRepository.DeleteAsync(x => x.SalesOrderHeaderId == entity.Id);
        var deleted = await _salesOrderHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("销售订单不存在或已删除");
        }
        foreach (var code in quotationCodes)
        {
            await RefreshQuotationHasSalesOrderAsync(code);
        }
    }

    /// <summary>
    /// 批量删除销售订单
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteSalesOrderHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteSalesOrderHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新销售订单状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSalesOrderHeaderDto> UpdateSalesOrderHeaderStatusAsync(TaktSalesOrderHeaderStatusDto dto)
    {
        var entity = await _salesOrderHeaderRepository.GetByIdAsync(dto.SalesOrderHeaderId);
        if (entity == null)
        {
            throw new TaktBusinessException("销售订单不存在");
        }
        entity.OrderStatus = dto.OrderStatus;
        await _salesOrderHeaderRepository.UpdateAsync(entity);
        return await GetSalesOrderHeaderByIdAsync(dto.SalesOrderHeaderId) ?? throw new TaktBusinessException("销售订单不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetSalesOrderHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktSalesOrderHeaderTemplateDto>(
            sheetName ?? "SalesOrderHeaderTpl",
            fileName ?? "销售订单导入模板.xlsx");
    }

    /// <summary>
    /// 导入销售订单
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportSalesOrderHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktSalesOrderHeaderImportDto>(fileStream, sheetName ?? "SalesOrderHeaderTpl");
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
                var entity = rows[i].Adapt<TaktSalesOrderHeader>();
                await _salesRoundingService.ApplySalesHeaderAsync(entity);
                var importKey = $"{entity.PlantCode}|{entity.SalesOrderCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、SalesOrderCode）");
                }
                var isUnique_ix_takt_logistics_sales_order_so_unique = await _uniqueValidator.IsUniqueAsync(
                    _salesOrderHeaderRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.SalesOrderCode == entity.SalesOrderCode);
                if (!isUnique_ix_takt_logistics_sales_order_so_unique)
                {
                    throw new TaktBusinessException("销售订单的PlantCode、SalesOrderCode已存在");
                }
                await _salesOrderHeaderRepository.CreateAsync(entity);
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
    /// 导出销售订单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportSalesOrderHeaderAsync(TaktSalesOrderHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktSalesOrderHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSalesOrderHeaderExportDto>(),
                sheetName ?? "SalesOrderHeader",
                fileName ?? "销售订单导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _salesOrderHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSalesOrderHeaderExportDto>(),
                sheetName ?? "SalesOrderHeader",
                fileName ?? "销售订单导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktSalesOrderHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "SalesOrderHeader",
            fileName ?? "销售订单导出.xlsx");
    }

    // ========================================
    // 扩展方法（保留）
    // ========================================

    /// <summary>
    /// 获取销售订单统计（数据看板）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>销售订单统计</returns>
    public async Task<TaktSalesOrderStatDto> GetSalesOrderStatAsync(TaktSalesStatQueryDto queryDto)
    {
        ArgumentNullException.ThrowIfNull(queryDto);
        EnsureThreeLayerContext();
        var (start, end, statMonth) = TaktStatMonthRangeHelper.ResolveMonthRange(
            queryDto.OrderDateStart,
            queryDto.OrderDateEnd);
        var tenantCode = CurrentTenantCode;
        var companyCode = CurrentCompanyCode;
        Expression<Func<TaktSalesOrderHeader, bool>> orderPredicate = x =>
            x.TenantCode == tenantCode
            && x.CompanyCode == companyCode
            && x.OrderDate >= start
            && x.OrderDate <= end;
        var monthOrderCount = await _salesOrderHeaderRepository.CountAsync(orderPredicate);
        Expression<Func<TaktSalesOrderLine, bool>> itemPredicate = x =>
            x.TenantCode == tenantCode
            && x.CompanyCode == companyCode
            && x.IsObsolete == 0
            && SqlFunc.Subqueryable<TaktSalesOrderHeader>()
                .Where(o =>
                    o.Id == x.SalesOrderHeaderId
                    && o.TenantCode == tenantCode
                    && o.CompanyCode == companyCode
                    && o.OrderDate >= start
                    && o.OrderDate <= end
                    && o.IsDeleted == 0)
                .Any();
        var monthTotalAmount = await _salesOrderLineRepository.SumAsync(x => x.SalesAmount, itemPredicate);
        if (monthTotalAmount == 0 && monthOrderCount > 0)
        {
            monthTotalAmount = await _salesOrderHeaderRepository.SumAsync(x => x.TotalAmount, orderPredicate);
        }
        var compareOrderCount = 0;
        if (queryDto.CompareOrderDateStart.HasValue && queryDto.CompareOrderDateEnd.HasValue)
        {
            var compareStart = queryDto.CompareOrderDateStart.Value;
            var compareEnd = queryDto.CompareOrderDateEnd.Value;
            Expression<Func<TaktSalesOrderHeader, bool>> comparePredicate = x =>
                x.TenantCode == tenantCode
                && x.CompanyCode == companyCode
                && x.OrderDate >= compareStart
                && x.OrderDate <= compareEnd;
            compareOrderCount = await _salesOrderHeaderRepository.CountAsync(comparePredicate);
        }
        return new TaktSalesOrderStatDto
        {
            StatMonth = statMonth,
            MonthOrderCount = monthOrderCount,
            MonthTotalAmount = monthTotalAmount,
            CompareOrderCount = compareOrderCount,
            OrderCountYoYPercent = TaktYoYStatHelper.CalculateYoYPercent(monthOrderCount, compareOrderCount),
        };
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废销售订单明细标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="salesOrderHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkSalesOrderLinesObsoleteAsync(long salesOrderHeaderId)
    {
        if (salesOrderHeaderId <= 0)
        {
            return;
        }
        var rows = await _salesOrderLineRepository.GetListAsync(
            x => x.SalesOrderHeaderId == salesOrderHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _salesOrderLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充销售订单详情（加载 OneToMany 子表：销售订单明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillSalesOrderHeaderDetailsAsync(TaktSalesOrderHeaderDto dto, TaktSalesOrderHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 销售订单明细 → dto.Lines（含作废行）
        var lines = await _salesOrderLineRepository.GetListAsync(x => x.SalesOrderHeaderId == entity.Id);
        dto.Lines = lines.Adapt<List<TaktSalesOrderLineDto>>();
    }

    /// <summary>
    /// 保存销售订单子表级联（销售订单明细；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveSalesOrderHeaderChildrenAsync(TaktSalesOrderHeader entity, TaktSalesOrderHeaderCreateDto dto)
    {
        // 销售订单明细（Lines）
        List<TaktSalesOrderLineUpdateDto>? linesForSave;
        if (dto is TaktSalesOrderHeaderUpdateDto updateDtoForLines && updateDtoForLines.Lines != null)
        {
            linesForSave = updateDtoForLines.Lines;
        }
        else if (dto.Lines != null)
        {
            linesForSave = dto.Lines.Adapt<List<TaktSalesOrderLineUpdateDto>>();
        }
        else
        {
            linesForSave = null;
        }
        if (linesForSave is not { Count: > 0 })
        {
            await MarkSalesOrderLinesObsoleteAsync(entity.Id);
        }
        else
        {
            var existingList = await _salesOrderLineRepository.GetListAsync(x => x.SalesOrderHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktSalesOrderLine>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            var taxRatePercent = await _salesRoundingService.ResolveRatePercentAsync(entity.TaxCode);
            for (var i = 0; i < linesForSave.Count; i++)
            {
                var childDto = linesForSave[i];
                childDto.SalesOrderHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.SalesOrderCode = entity.SalesOrderCode;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("销售订单明细第{i + 1}项与本次提交的其他项重复（CompanyCode、SalesOrderHeaderId、LineNumber）");
                }
                if (childDto.SalesOrderLineId > 0)
                {
                    if (!existingById.TryGetValue(childDto.SalesOrderLineId, out var target))
                    {
                        throw new TaktBusinessException("销售订单明细不存在（SalesOrderLineId={childDto.SalesOrderLineId}）");
                    }
                    if (target.SalesOrderHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("销售订单明细不属于当前主表（SalesOrderLineId={childDto.SalesOrderLineId}）");
                    }
                    submittedIds.Add(childDto.SalesOrderLineId);
                    var isUniqueUpdate_ix_takt_logistics_sales_order_line_order_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _salesOrderLineRepository,
                        x => x.SalesOrderHeaderId == x.SalesOrderHeaderId
                && x.LineNumber == x.LineNumber,
                        childDto.SalesOrderLineId);
                    if (!isUniqueUpdate_ix_takt_logistics_sales_order_line_order_line_unique)
                    {
                        throw new TaktBusinessException("销售订单明细的SalesOrderHeaderId、LineNumber已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.SalesOrderLineId;
                    target.SalesOrderHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    NormalizeSalesOrderLinePricingCondition(target);
                    _salesRoundingService.ApplySalesLine(target, taxRatePercent);
                    await _salesOrderLineRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_takt_logistics_sales_order_line_order_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _salesOrderLineRepository,
                        x => x.SalesOrderHeaderId == x.SalesOrderHeaderId
                && x.LineNumber == x.LineNumber);
                    if (!isUniqueCreate_ix_takt_logistics_sales_order_line_order_line_unique)
                    {
                        throw new TaktBusinessException("销售订单明细的SalesOrderHeaderId、LineNumber已存在");
                    }
                    var child = childDto.Adapt<TaktSalesOrderLine>();
                    child.Id = 0;
                    child.SalesOrderHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    NormalizeSalesOrderLinePricingCondition(child);
                    _salesRoundingService.ApplySalesLine(child, taxRatePercent);
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _salesOrderLineRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.SalesOrderCode) ? entity.SalesOrderCode : entity.Id.ToString();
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
                await _salesOrderLineRepository.CreateRangeAsync(toCreate);
            }
        }
        await RefreshSalesOrderTaxTotalAsync(entity);
    }

    /// <summary>
    /// 按未作废明细回填订单总数量、订单总金额、税费总金额
    /// </summary>
    /// <param name="header">销售订单</param>
    /// <returns>任务</returns>
    private async Task RefreshSalesOrderTaxTotalAsync(TaktSalesOrderHeader header)
    {
        var lines = await _salesOrderLineRepository.GetListAsync(x => x.SalesOrderHeaderId == header.Id && x.IsObsolete == 0);
        _salesRoundingService.ApplySalesOrderHeader(header, lines);
        await _salesOrderHeaderRepository.UpdateAsync(header);
    }

    /// <summary>
    /// 定价条件编码为空时清空定价条件行号
    /// </summary>
    /// <param name="line">销售订单行</param>
    private static void NormalizeSalesOrderLinePricingCondition(TaktSalesOrderLine line)
    {
        line.PricingConditionCode = string.IsNullOrWhiteSpace(line.PricingConditionCode) ? null : line.PricingConditionCode.Trim();
        if (line.PricingConditionCode == null)
        {
            line.PricingConditionLineNumber = null;
        }
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建销售订单查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktSalesOrderHeader, bool>> QueryExpression(TaktSalesOrderHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktSalesOrderHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.SalesOrderCode != null && x.SalesOrderCode.Contains(keywords))
                || (x.CustomerCode != null && x.CustomerCode.Contains(keywords))
                || (x.CustomerName1 != null && x.CustomerName1.Contains(keywords))
                || (x.SalesGroup != null && x.SalesGroup.Contains(keywords))
                || (x.SalesOrderType != null && x.SalesOrderType.Contains(keywords))
                || (x.OrderReason != null && x.OrderReason.Contains(keywords))
                || (x.SalesOrganization != null && x.SalesOrganization.Contains(keywords))
                || (x.PricingProcedure != null && x.PricingProcedure.Contains(keywords))
                || (x.InvoiceType != null && x.InvoiceType.Contains(keywords))
                || (x.PurchaseOrderCode != null && x.PurchaseOrderCode.Contains(keywords))
                || (x.CurrencyCode != null && x.CurrencyCode.Contains(keywords))
                || (x.TaxCode != null && x.TaxCode.Contains(keywords))
                || (x.DeliveryAddress != null && x.DeliveryAddress.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.SalesOrderCode))
        {
            var salesOrderCode = queryDto.SalesOrderCode;
            exp = exp.And(x => x.SalesOrderCode != null && x.SalesOrderCode.Contains(salesOrderCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CustomerCode))
        {
            var customerCode = queryDto.CustomerCode;
            exp = exp.And(x => x.CustomerCode != null && x.CustomerCode.Contains(customerCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CustomerName1))
        {
            var customerName1 = queryDto.CustomerName1;
            exp = exp.And(x => x.CustomerName1 != null && x.CustomerName1.Contains(customerName1));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SalesGroup))
        {
            var salesGroup = queryDto.SalesGroup;
            exp = exp.And(x => x.SalesGroup != null && x.SalesGroup.Contains(salesGroup));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SalesOrderType))
        {
            var salesOrderType = queryDto.SalesOrderType;
            exp = exp.And(x => x.SalesOrderType != null && x.SalesOrderType.Contains(salesOrderType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.OrderReason))
        {
            var orderReason = queryDto.OrderReason;
            exp = exp.And(x => x.OrderReason != null && x.OrderReason.Contains(orderReason));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SalesOrganization))
        {
            var salesOrganization = queryDto.SalesOrganization;
            exp = exp.And(x => x.SalesOrganization != null && x.SalesOrganization.Contains(salesOrganization));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PricingProcedure))
        {
            var pricingProcedure = queryDto.PricingProcedure;
            exp = exp.And(x => x.PricingProcedure != null && x.PricingProcedure.Contains(pricingProcedure));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.InvoiceType))
        {
            var invoiceType = queryDto.InvoiceType;
            exp = exp.And(x => x.InvoiceType != null && x.InvoiceType.Contains(invoiceType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchaseOrderCode))
        {
            var purchaseOrderCode = queryDto.PurchaseOrderCode;
            exp = exp.And(x => x.PurchaseOrderCode != null && x.PurchaseOrderCode.Contains(purchaseOrderCode));
        }

        if (queryDto?.TotalQuantity.HasValue == true)
        {
            var totalQuantity = queryDto.TotalQuantity.Value;
            exp = exp.And(x => x.TotalQuantity == totalQuantity);
        }

        if (queryDto?.TotalAmount.HasValue == true)
        {
            var totalAmount = queryDto.TotalAmount.Value;
            exp = exp.And(x => x.TotalAmount == totalAmount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CurrencyCode))
        {
            var currencyCode = queryDto.CurrencyCode;
            exp = exp.And(x => x.CurrencyCode != null && x.CurrencyCode.Contains(currencyCode));
        }

        if (queryDto?.ExchangeRate.HasValue == true)
        {
            var exchangeRate = queryDto.ExchangeRate.Value;
            exp = exp.And(x => x.ExchangeRate == exchangeRate);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TaxCode))
        {
            var taxCode = queryDto.TaxCode;
            exp = exp.And(x => x.TaxCode != null && x.TaxCode.Contains(taxCode));
        }

        if (queryDto?.TaxAmount.HasValue == true)
        {
            var taxAmount = queryDto.TaxAmount.Value;
            exp = exp.And(x => x.TaxAmount == taxAmount);
        }

        if (queryDto?.ActualAmount.HasValue == true)
        {
            var actualAmount = queryDto.ActualAmount.Value;
            exp = exp.And(x => x.ActualAmount == actualAmount);
        }

        if (queryDto?.DeliveryMethod.HasValue == true)
        {
            var deliveryMethod = queryDto.DeliveryMethod.Value;
            exp = exp.And(x => x.DeliveryMethod == deliveryMethod);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PaymentMethod))
        {
            var paymentMethod = queryDto.PaymentMethod;
            exp = exp.And(x => x.PaymentMethod == paymentMethod);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DeliveryAddress))
        {
            var deliveryAddress = queryDto.DeliveryAddress;
            exp = exp.And(x => x.DeliveryAddress != null && x.DeliveryAddress.Contains(deliveryAddress));
        }

        if (queryDto?.OrderStatus.HasValue == true)
        {
            var orderStatus = queryDto.OrderStatus.Value;
            exp = exp.And(x => x.OrderStatus == orderStatus);
        }

        if (queryDto?.DeliveryStatus.HasValue == true)
        {
            var deliveryStatus = queryDto.DeliveryStatus.Value;
            exp = exp.And(x => x.DeliveryStatus == deliveryStatus);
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

        if (queryDto?.OrderDateStart.HasValue == true)
        {
            var orderDateStart = queryDto.OrderDateStart.Value;
            exp = exp.And(x => x.OrderDate >= orderDateStart);
        }

        if (queryDto?.OrderDateEnd.HasValue == true)
        {
            var orderDateEnd = queryDto.OrderDateEnd.Value;
            exp = exp.And(x => x.OrderDate <= orderDateEnd);
        }

        if (queryDto?.PurchaseOrderDateStart.HasValue == true)
        {
            var purchaseOrderDateStart = queryDto.PurchaseOrderDateStart.Value;
            exp = exp.And(x => x.PurchaseOrderDate >= purchaseOrderDateStart);
        }

        if (queryDto?.PurchaseOrderDateEnd.HasValue == true)
        {
            var purchaseOrderDateEnd = queryDto.PurchaseOrderDateEnd.Value;
            exp = exp.And(x => x.PurchaseOrderDate <= purchaseOrderDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktSalesOrderHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.SalesOrderCode))
        {
            return true;
        }
        if (queryDto.SalesQuotationHeaderId is > 0)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SalesQuotationCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CustomerCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CustomerName1))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SalesGroup))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SalesOrderType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.OrderReason))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SalesOrganization))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PricingProcedure))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.InvoiceType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PurchaseOrderCode))
        {
            return true;
        }
        if (queryDto.TotalQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.TotalAmount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CurrencyCode))
        {
            return true;
        }
        if (queryDto.ExchangeRate.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TaxCode))
        {
            return true;
        }
        if (queryDto.TaxAmount.HasValue)
        {
            return true;
        }
        if (queryDto.ActualAmount.HasValue)
        {
            return true;
        }
        if (queryDto.ShippedQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.ShippedAmount.HasValue)
        {
            return true;
        }
        if (queryDto.ReceivedAmount.HasValue)
        {
            return true;
        }
        if (queryDto.DeliveryMethod.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PaymentMethod))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DeliveryAddress))
        {
            return true;
        }
        if (queryDto.OrderStatus.HasValue)
        {
            return true;
        }
        if (queryDto.DeliveryStatus.HasValue)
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
        if (queryDto.OrderDateStart.HasValue || queryDto.OrderDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.RequiredDeliveryDateStart.HasValue || queryDto.RequiredDeliveryDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.PlannedDeliveryTime.HasValue)
        {
            return true;
        }
if (queryDto.MinOrderQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.ActualDeliveryDateStart.HasValue || queryDto.ActualDeliveryDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.PurchaseOrderDateStart.HasValue || queryDto.PurchaseOrderDateEnd.HasValue)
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
    /// 按销售订单类型解析编码规则。Z800/Z801/Z850/Z851 共用 195 序号。
    /// </summary>
    /// <param name="salesOrderType">销售订单类型</param>
    /// <returns>编码规则码</returns>
    private static string ResolveSalesOrderNumberingRuleCode(string? salesOrderType)
    {
        return salesOrderType?.Trim() switch
        {
            "Z800" or "Z801" or "Z850" or "Z851" => "LG-SLS-ORD",
            "ZCR" => "LG-SLS-ORD-60",
            "ZDR" => "LG-SLS-ORD-70",
            _ => throw new TaktBusinessException("销售订单类型无法生成销售订单编码"),
        };
    }

    /// <summary>
    /// 读取订单行上的来源销售报价编码
    /// </summary>
    /// <param name="salesOrderHeaderId">销售订单主键</param>
    /// <returns>去重后的报价编码</returns>
    private async Task<List<string>> ListQuotationCodesOnOrderAsync(long salesOrderHeaderId)
    {
        var lines = await _salesOrderLineRepository.GetListAsync(x =>
            x.SalesOrderHeaderId == salesOrderHeaderId && x.IsDeleted == 0);
        return lines
            .Select(x => x.SalesQuotationCode)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x!)
            .Distinct(StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>
    /// 按订单行上的来源报价编码回填报价的是否有销售订单
    /// </summary>
    /// <param name="salesOrderHeaderId">销售订单主键</param>
    private async Task RefreshQuotationLinksForOrderAsync(long salesOrderHeaderId)
    {
        foreach (var code in await ListQuotationCodesOnOrderAsync(salesOrderHeaderId))
        {
            await RefreshQuotationHasSalesOrderAsync(code);
        }
    }

    /// <summary>
    /// 按仍关联该报价编码的销售订单行回填是否有销售订单
    /// </summary>
    /// <param name="salesQuotationCode">来源销售报价编码</param>
    private async Task RefreshQuotationHasSalesOrderAsync(string? salesQuotationCode)
    {
        if (string.IsNullOrWhiteSpace(salesQuotationCode))
        {
            return;
        }
        var quotation = await _salesQuotationHeaderRepository.FirstAsync(x =>
            x.SalesQuotationCode == salesQuotationCode
            && x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && x.IsDeleted == 0);
        if (quotation == null)
        {
            return;
        }
        var linked = await _salesOrderLineRepository.GetListAsync(x =>
            x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && x.SalesQuotationCode == salesQuotationCode
            && x.IsObsolete == 0
            && x.IsDeleted == 0);
        var hasSalesOrder = linked.Count > 0 ? 1 : 0;
        if (quotation.HasSalesOrder == hasSalesOrder)
        {
            return;
        }
        quotation.HasSalesOrder = hasSalesOrder;
        await _salesQuotationHeaderRepository.UpdateAsync(quotation);
    }
}
