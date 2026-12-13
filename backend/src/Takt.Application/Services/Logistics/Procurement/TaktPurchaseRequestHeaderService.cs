// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Procurement
// 文件名称：TaktPurchaseRequestHeaderService.cs
// 创建时间：2026-09-04
// 创建人：Takt365(Cursor AI)
// 功能描述：采购申请应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Procurement;
using Takt.Domain.Entities.Logistics.Procurement;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Procurement;

/// <summary>
/// 采购申请应用服务
/// </summary>
public class TaktPurchaseRequestHeaderService : TaktServiceBase, ITaktPurchaseRequestHeaderService
{
    private readonly ITaktApprovalRepository<TaktPurchaseRequestHeader> _purchaseRequestHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseInquiryHeader> _purchaseInquiryHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseConditionHeader> _purchaseConditionHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseRequestLine> _purchaseRequestLineRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;
    private readonly ITaktNumberingGenerator _numberingGenerator;
    private readonly ITaktProcurementRoundingService _procurementRoundingService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="purchaseRequestHeaderRepository">采购申请仓储</param>
    /// <param name="purchaseInquiryHeaderRepository">采购询价仓储</param>
    /// <param name="purchaseConditionHeaderRepository">采购条件仓储</param>
    /// <param name="purchaseRequestLineRepository">PurchaseRequestLine仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="numberingGenerator">业务编码生成器</param>
    /// <param name="procurementRoundingService">采购舍入服务</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktPurchaseRequestHeaderService(
        ITaktApprovalRepository<TaktPurchaseRequestHeader> purchaseRequestHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseInquiryHeader> purchaseInquiryHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseConditionHeader> purchaseConditionHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseRequestLine> purchaseRequestLineRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktNumberingGenerator numberingGenerator,
        ITaktProcurementRoundingService procurementRoundingService,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _purchaseRequestHeaderRepository = purchaseRequestHeaderRepository;
        _purchaseInquiryHeaderRepository = purchaseInquiryHeaderRepository;
        _purchaseConditionHeaderRepository = purchaseConditionHeaderRepository;
        _purchaseRequestLineRepository = purchaseRequestLineRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
        _numberingGenerator = numberingGenerator;
        _procurementRoundingService = procurementRoundingService;
    }

    /// <summary>
    /// 获取采购申请列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktPurchaseRequestHeaderDto>> GetPurchaseRequestHeaderListAsync(TaktPurchaseRequestHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktPurchaseRequestHeaderDto>.Create(
                new List<TaktPurchaseRequestHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _purchaseRequestHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktPurchaseRequestHeaderDto>.Create(
            data.Adapt<List<TaktPurchaseRequestHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取采购申请
    /// </summary>
    /// <param name="id">采购申请ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseRequestHeaderDto?> GetPurchaseRequestHeaderByIdAsync(long id)
    {
        var entity = await _purchaseRequestHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktPurchaseRequestHeaderDto>();
        await FillPurchaseRequestHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取采购申请选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetPurchaseRequestHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _purchaseRequestHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.RequestStatus == 1,
            x => x.PlantCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.PurchaseRequestCode,
            DictLabel = string.IsNullOrWhiteSpace(e.PlantCode) ? e.PurchaseRequestCode : $"{e.PurchaseRequestCode} {e.PlantCode}",
            ExtValue = e.Id,
        }).ToList();
    }

    /// <summary>
    /// 创建采购申请
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseRequestHeaderDto> CreatePurchaseRequestHeaderAsync(TaktPurchaseRequestHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktPurchaseRequestHeader>();
        if (entity.PlannedDeliveryTime <= 0)
            entity.PlannedDeliveryTime = 30;
        var existingRows = await _purchaseRequestHeaderRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
        var generated = await _numberingGenerator.GenerateNextAsync(
            "LG-PUR-REQ",
            existingRows.Select(x => (string?)x.PurchaseRequestCode).ToList());
        if (string.IsNullOrWhiteSpace(generated.BusinessCode))
        {
            throw new TaktBusinessException("采购申请编码生成失败");
        }
        entity.PurchaseRequestCode = generated.BusinessCode;
        var isUnique_ix_takt_logistics_procurement_purchase_request_pr_unique = await _uniqueValidator.IsUniqueAsync(
            _purchaseRequestHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PurchaseRequestCode == entity.PurchaseRequestCode
                && x.RequestDate == entity.RequestDate);
        if (!isUnique_ix_takt_logistics_procurement_purchase_request_pr_unique)
        {
            throw new TaktBusinessException("采购申请的PlantCode、PurchaseRequestCode、RequestDate已存在");
        }
        entity = await _purchaseRequestHeaderRepository.CreateAsync(entity);
                await SavePurchaseRequestHeaderChildrenAsync(entity, dto);
        return await GetPurchaseRequestHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktPurchaseRequestHeaderDto>();
    }

    /// <summary>
    /// 更新采购申请
    /// </summary>
    /// <param name="id">采购申请ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseRequestHeaderDto> UpdatePurchaseRequestHeaderAsync(long id, TaktPurchaseRequestHeaderUpdateDto dto)
    {
        var entity = await _purchaseRequestHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("采购申请不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_procurement_purchase_request_pr_unique = await _uniqueValidator.IsUniqueAsync(
            _purchaseRequestHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PurchaseRequestCode == entity.PurchaseRequestCode
                && x.RequestDate == entity.RequestDate,
            id);
        if (!isUnique_ix_takt_logistics_procurement_purchase_request_pr_unique)
        {
            throw new TaktBusinessException("采购申请的PlantCode、PurchaseRequestCode、RequestDate已存在");
        }
        await _purchaseRequestHeaderRepository.UpdateAsync(entity);
                await SavePurchaseRequestHeaderChildrenAsync(entity, dto);
        return await GetPurchaseRequestHeaderByIdAsync(id) ?? throw new TaktBusinessException("采购申请不存在");
    }

    /// <summary>
    /// 删除采购申请
    /// </summary>
    /// <param name="id">采购申请ID</param>
    /// <returns>任务</returns>
    public async Task DeletePurchaseRequestHeaderByIdAsync(long id)
    {
        var entity = await _purchaseRequestHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("采购申请不存在或已删除");
        }
        await _purchaseRequestLineRepository.DeleteAsync(x => x.PurchaseRequestHeaderId == entity.Id);
        var deleted = await _purchaseRequestHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("采购申请不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除采购申请
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeletePurchaseRequestHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeletePurchaseRequestHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新采购申请状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseRequestHeaderDto> UpdatePurchaseRequestHeaderStatusAsync(TaktPurchaseRequestHeaderStatusDto dto)
    {
        var entity = await _purchaseRequestHeaderRepository.GetByIdAsync(dto.PurchaseRequestHeaderId);
        if (entity == null)
        {
            throw new TaktBusinessException("采购申请不存在");
        }
        entity.RequestStatus = dto.RequestStatus;
        await _purchaseRequestHeaderRepository.UpdateAsync(entity);
        return await GetPurchaseRequestHeaderByIdAsync(dto.PurchaseRequestHeaderId) ?? throw new TaktBusinessException("采购申请不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetPurchaseRequestHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktPurchaseRequestHeaderTemplateDto>(
            sheetName ?? "PurchaseRequestHeaderTpl",
            fileName ?? "采购申请导入模板.xlsx");
    }

    /// <summary>
    /// 导入采购申请
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportPurchaseRequestHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktPurchaseRequestHeaderImportDto>(fileStream, sheetName ?? "PurchaseRequestHeaderTpl");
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
                var entity = rows[i].Adapt<TaktPurchaseRequestHeader>();
                var importKey = $"{entity.PlantCode}|{entity.PurchaseRequestCode}|{entity.RequestDate}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、PurchaseRequestCode、RequestDate）");
                }
                var isUnique_ix_takt_logistics_procurement_purchase_request_pr_unique = await _uniqueValidator.IsUniqueAsync(
                    _purchaseRequestHeaderRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.PurchaseRequestCode == entity.PurchaseRequestCode
                        && x.RequestDate == entity.RequestDate);
                if (!isUnique_ix_takt_logistics_procurement_purchase_request_pr_unique)
                {
                    throw new TaktBusinessException("采购申请的PlantCode、PurchaseRequestCode、RequestDate已存在");
                }
                await _purchaseRequestHeaderRepository.CreateAsync(entity);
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
    /// 导出采购申请
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportPurchaseRequestHeaderAsync(TaktPurchaseRequestHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktPurchaseRequestHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktPurchaseRequestHeaderExportDto>(),
                sheetName ?? "PurchaseRequestHeader",
                fileName ?? "采购申请导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _purchaseRequestHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktPurchaseRequestHeaderExportDto>(),
                sheetName ?? "PurchaseRequestHeader",
                fileName ?? "采购申请导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktPurchaseRequestHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "PurchaseRequestHeader",
            fileName ?? "采购申请导出.xlsx");
    }

    // ========================================
    // 扩展方法（保留）
    // ========================================

    /// <summary>
    /// 获取采购申请统计（数据看板）
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>采购申请统计</returns>
    public async Task<TaktPurchaseRequestHeaderStatDto> GetPurchaseRequestHeaderStatAsync(TaktProcurementStatQueryDto queryDto)
    {
        ArgumentNullException.ThrowIfNull(queryDto);
        EnsureThreeLayerContext();
        var (start, end, statMonth) = TaktStatMonthRangeHelper.ResolveMonthRange(
            queryDto.RequestDateStart ?? queryDto.OrderDateStart,
            queryDto.RequestDateEnd ?? queryDto.OrderDateEnd);
        var tenantCode = CurrentTenantCode;
        var companyCode = CurrentCompanyCode;
        Expression<Func<TaktPurchaseRequestHeader, bool>> requestPredicate = x =>
            x.TenantCode == tenantCode
            && x.CompanyCode == companyCode
            && x.RequestDate >= start
            && x.RequestDate <= end;
        var monthRequestCount = await _purchaseRequestHeaderRepository.CountAsync(requestPredicate);
        Expression<Func<TaktPurchaseRequestLine, bool>> itemPredicate = x =>
            x.TenantCode == tenantCode
            && x.CompanyCode == companyCode
            && x.IsObsolete == 0
            && SqlFunc.Subqueryable<TaktPurchaseRequestHeader>()
                .Where(h =>
                    h.Id == x.PurchaseRequestHeaderId
                    && h.TenantCode == tenantCode
                    && h.CompanyCode == companyCode
                    && h.RequestDate >= start
                    && h.RequestDate <= end
                    && h.IsDeleted == 0)
                .Any();
        var monthTotalAmount = await _purchaseRequestLineRepository.SumAsync(x => x.RequestAmount, itemPredicate);
        if (monthTotalAmount == 0 && monthRequestCount > 0)
        {
            monthTotalAmount = await _purchaseRequestHeaderRepository.SumAsync(x => x.TotalAmount, requestPredicate);
        }
        return new TaktPurchaseRequestHeaderStatDto
        {
            StatMonth = statMonth,
            MonthRequestCount = monthRequestCount,
            MonthTotalAmount = monthTotalAmount,
        };
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废采购申请明细标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="purchaseRequestHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkPurchaseRequestHeaderItemsObsoleteAsync(long purchaseRequestHeaderId)
    {
        if (purchaseRequestHeaderId <= 0)
        {
            return;
        }
        var rows = await _purchaseRequestLineRepository.GetListAsync(
            x => x.PurchaseRequestHeaderId == purchaseRequestHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _purchaseRequestLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充采购申请详情（加载 OneToMany 子表：采购申请明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillPurchaseRequestHeaderDetailsAsync(TaktPurchaseRequestHeaderDto dto, TaktPurchaseRequestHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 采购申请明细 → dto.Items（含作废行）
        var items = await _purchaseRequestLineRepository.GetListAsync(x => x.PurchaseRequestHeaderId == entity.Id);
        dto.Items = items.Adapt<List<TaktPurchaseRequestLineDto>>();
    }

    /// <summary>
    /// 保存采购申请子表级联（采购申请明细；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SavePurchaseRequestHeaderChildrenAsync(TaktPurchaseRequestHeader entity, TaktPurchaseRequestHeaderCreateDto dto)
    {
        // 采购申请明细（Items）
        List<TaktPurchaseRequestLineUpdateDto>? itemsForSave;
        if (dto is TaktPurchaseRequestHeaderUpdateDto updateDtoForItems && updateDtoForItems.Items != null)
        {
            itemsForSave = updateDtoForItems.Items;
        }
        else if (dto.Items != null)
        {
            itemsForSave = dto.Items.Adapt<List<TaktPurchaseRequestLineUpdateDto>>();
        }
        else
        {
            itemsForSave = null;
        }
        entity.TaxCode = (entity.TaxCode ?? string.Empty).Trim();
        var taxRatePercent = await _procurementRoundingService.ResolveRatePercentAsync(entity.TaxCode);
        if (itemsForSave is not { Count: > 0 })
        {
            await MarkPurchaseRequestHeaderItemsObsoleteAsync(entity.Id);
        }
        else
        {
            var existingList = await _purchaseRequestLineRepository.GetListAsync(x => x.PurchaseRequestHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktPurchaseRequestLine>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < itemsForSave.Count; i++)
            {
                var childDto = itemsForSave[i];
                childDto.PurchaseRequestHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.PurchaseRequestCode = entity.PurchaseRequestCode;
                childDto.TaxCode = entity.TaxCode ?? string.Empty;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("采购申请明细第{i + 1}项与本次提交的其他项重复（CompanyCode、PurchaseRequestHeaderId、LineNumber）");
                }
                if (childDto.PurchaseRequestLineId > 0)
                {
                    if (!existingById.TryGetValue(childDto.PurchaseRequestLineId, out var target))
                    {
                        throw new TaktBusinessException("采购申请明细不存在（PurchaseRequestLineId={childDto.PurchaseRequestLineId}）");
                    }
                    if (target.PurchaseRequestHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("采购申请明细不属于当前主表（PurchaseRequestLineId={childDto.PurchaseRequestLineId}）");
                    }
                    submittedIds.Add(childDto.PurchaseRequestLineId);
                    var isUniqueUpdate_ix_takt_logistics_procurement_purchase_request_item_request_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _purchaseRequestLineRepository,
                        x => x.PurchaseRequestHeaderId == x.PurchaseRequestHeaderId
                && x.LineNumber == x.LineNumber
                && x.MaterialCode == x.MaterialCode,
                        childDto.PurchaseRequestLineId);
                    if (!isUniqueUpdate_ix_takt_logistics_procurement_purchase_request_item_request_line_unique)
                    {
                        throw new TaktBusinessException("采购申请明细的PurchaseRequestHeaderId、LineNumber、MaterialCode已存在");
                    }
                    childDto.Adapt(target);
                    await FillPurchaseRequestLineSourceAsync(target);
                    target.Id = childDto.PurchaseRequestLineId;
                    target.PurchaseRequestHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    target.TaxCode = entity.TaxCode;
                    _procurementRoundingService.ApplyPurchaseRequestLine(target, taxRatePercent);
                    await _purchaseRequestLineRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_takt_logistics_procurement_purchase_request_item_request_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _purchaseRequestLineRepository,
                        x => x.PurchaseRequestHeaderId == x.PurchaseRequestHeaderId
                && x.LineNumber == x.LineNumber
                && x.MaterialCode == x.MaterialCode);
                    if (!isUniqueCreate_ix_takt_logistics_procurement_purchase_request_item_request_line_unique)
                    {
                        throw new TaktBusinessException("采购申请明细的PurchaseRequestHeaderId、LineNumber、MaterialCode已存在");
                    }
                    var child = childDto.Adapt<TaktPurchaseRequestLine>();
                    await FillPurchaseRequestLineSourceAsync(child);
                    child.Id = 0;
                    child.PurchaseRequestHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    child.TaxCode = entity.TaxCode;
                    _procurementRoundingService.ApplyPurchaseRequestLine(child, taxRatePercent);
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _purchaseRequestLineRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.PurchaseRequestCode) ? entity.PurchaseRequestCode : entity.Id.ToString();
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
                await _purchaseRequestLineRepository.CreateRangeAsync(toCreate);
            }
        }
        await RefreshPurchaseRequestAmountAsync(entity);
    }

    /// <summary>
    /// 按未作废明细回填申请总数量、申请总金额、税费总金额
    /// </summary>
    /// <param name="header">采购申请</param>
    /// <returns>任务</returns>
    private async Task RefreshPurchaseRequestAmountAsync(TaktPurchaseRequestHeader header)
    {
        var lines = await _purchaseRequestLineRepository.GetListAsync(x => x.PurchaseRequestHeaderId == header.Id && x.IsObsolete == 0);
        _procurementRoundingService.ApplyPurchaseRequestHeader(header, lines);
        await _purchaseRequestHeaderRepository.UpdateAsync(header);
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建采购申请查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktPurchaseRequestHeader, bool>> QueryExpression(TaktPurchaseRequestHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktPurchaseRequestHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.PurchaseRequestCode != null && x.PurchaseRequestCode.Contains(keywords))
                || (x.CountersignCode != null && x.CountersignCode.Contains(keywords))
                || (x.RequestEmployeeName != null && x.RequestEmployeeName.Contains(keywords))
                || (x.SupplierCode != null && x.SupplierCode.Contains(keywords))
                || (x.SupplierName1 != null && x.SupplierName1.Contains(keywords))
                || (x.PurchaseRequestType != null && x.PurchaseRequestType.Contains(keywords))
                || (x.PricingProcedure != null && x.PricingProcedure.Contains(keywords))
                || (x.PricingConditionCode != null && x.PricingConditionCode.Contains(keywords))
                || (x.CurrencyCode != null && x.CurrencyCode.Contains(keywords))
                || (x.TaxCode != null && x.TaxCode.Contains(keywords))
                || (x.RequestReason != null && x.RequestReason.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchaseRequestCode))
        {
            var purchaseRequestCode = queryDto.PurchaseRequestCode;
            exp = exp.And(x => x.PurchaseRequestCode != null && x.PurchaseRequestCode.Contains(purchaseRequestCode));
        }

        if (queryDto?.ChainScheme.HasValue == true)
        {
            var chainScheme = queryDto.ChainScheme.Value;
            exp = exp.And(x => x.ChainScheme == chainScheme);
        }

        if (queryDto?.PoDecision.HasValue == true)
        {
            var poDecision = queryDto.PoDecision.Value;
            exp = exp.And(x => x.PoDecision == poDecision);
        }

        if (queryDto?.CountersignHeaderId.HasValue == true)
        {
            var countersignHeaderId = queryDto.CountersignHeaderId.Value;
            exp = exp.And(x => x.CountersignHeaderId == countersignHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CountersignCode))
        {
            var countersignCode = queryDto.CountersignCode;
            exp = exp.And(x => x.CountersignCode != null && x.CountersignCode.Contains(countersignCode));
        }

        if (queryDto?.RequestEmployeeId.HasValue == true)
        {
            var requestEmployeeId = queryDto.RequestEmployeeId.Value;
            exp = exp.And(x => x.RequestEmployeeId == requestEmployeeId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.RequestEmployeeName))
        {
            var requestEmployeeName = queryDto.RequestEmployeeName;
            exp = exp.And(x => x.RequestEmployeeName != null && x.RequestEmployeeName.Contains(requestEmployeeName));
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

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchaseRequestType))
        {
            var purchaseRequestType = queryDto.PurchaseRequestType;
            exp = exp.And(x => x.PurchaseRequestType != null && x.PurchaseRequestType.Contains(purchaseRequestType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PricingProcedure))
        {
            var pricingProcedure = queryDto.PricingProcedure;
            exp = exp.And(x => x.PricingProcedure != null && x.PricingProcedure.Contains(pricingProcedure));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PricingConditionCode))
        {
            var pricingConditionCode = queryDto.PricingConditionCode;
            exp = exp.And(x => x.PricingConditionCode != null && x.PricingConditionCode.Contains(pricingConditionCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CurrencyCode))
        {
            var currencyCode = queryDto.CurrencyCode;
            exp = exp.And(x => x.CurrencyCode != null && x.CurrencyCode.Contains(currencyCode));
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

        if (queryDto?.ConvertedQuantity.HasValue == true)
        {
            var convertedQuantity = queryDto.ConvertedQuantity.Value;
            exp = exp.And(x => x.ConvertedQuantity == convertedQuantity);
        }

        if (queryDto?.ConvertedAmount.HasValue == true)
        {
            var convertedAmount = queryDto.ConvertedAmount.Value;
            exp = exp.And(x => x.ConvertedAmount == convertedAmount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.RequestReason))
        {
            var requestReason = queryDto.RequestReason;
            exp = exp.And(x => x.RequestReason != null && x.RequestReason.Contains(requestReason));
        }

        if (queryDto?.RequestStatus.HasValue == true)
        {
            var requestStatus = queryDto.RequestStatus.Value;
            exp = exp.And(x => x.RequestStatus == requestStatus);
        }

        if (queryDto?.ConvertedStatus.HasValue == true)
        {
            var convertedStatus = queryDto.ConvertedStatus.Value;
            exp = exp.And(x => x.ConvertedStatus == convertedStatus);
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

        if (queryDto?.RequestDateStart.HasValue == true)
        {
            var requestDateStart = queryDto.RequestDateStart.Value;
            exp = exp.And(x => x.RequestDate >= requestDateStart);
        }

        if (queryDto?.RequestDateEnd.HasValue == true)
        {
            var requestDateEnd = queryDto.RequestDateEnd.Value;
            exp = exp.And(x => x.RequestDate <= requestDateEnd);
        }

        if (queryDto?.RequiredArrivalDateStart.HasValue == true)
        {
            var requiredArrivalDateStart = queryDto.RequiredArrivalDateStart.Value;
            exp = exp.And(x => x.RequiredArrivalDate >= requiredArrivalDateStart);
        }

        if (queryDto?.RequiredArrivalDateEnd.HasValue == true)
        {
            var requiredArrivalDateEnd = queryDto.RequiredArrivalDateEnd.Value;
            exp = exp.And(x => x.RequiredArrivalDate <= requiredArrivalDateEnd);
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

                if (queryDto?.PlannedDeliveryTime.HasValue == true)
        {
            var plannedDeliveryTime = queryDto.PlannedDeliveryTime.Value;
            exp = exp.And(x => x.PlannedDeliveryTime == plannedDeliveryTime);
        }
        if (queryDto?.MinOrderQuantity.HasValue == true)
        {
            var minOrderQuantity = queryDto.MinOrderQuantity.Value;
            exp = exp.And(x => x.MinOrderQuantity == minOrderQuantity);
        }
return exp.ToExpression();
    }

    /// <summary>
    /// 是否存在任一业务查询条件（KeyWords / 字段 / 日期范围）；无参时列表与导出返回空，避免全表扫描
    /// </summary>
    /// <param name="queryDto">查询 DTO</param>
    /// <returns>有条件为 true</returns>
    private static bool HasAnyListQueryFilter(TaktPurchaseRequestHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.PurchaseRequestCode))
        {
            return true;
        }
        if (queryDto.ChainScheme.HasValue)
        {
            return true;
        }
        if (queryDto.PoDecision.HasValue)
        {
            return true;
        }
        if (queryDto.CountersignHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CountersignCode))
        {
            return true;
        }
        if (queryDto.RequestEmployeeId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.RequestEmployeeName))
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
        if (!string.IsNullOrWhiteSpace(queryDto.PurchaseRequestType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PricingProcedure))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PricingConditionCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CurrencyCode))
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
        if (queryDto.TotalQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.TotalAmount.HasValue)
        {
            return true;
        }
        if (queryDto.ConvertedQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.ConvertedAmount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.RequestReason))
        {
            return true;
        }
        if (queryDto.RequestStatus.HasValue)
        {
            return true;
        }
        if (queryDto.ConvertedStatus.HasValue)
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
        if (queryDto.RequestDateStart.HasValue || queryDto.RequestDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.RequiredArrivalDateStart.HasValue || queryDto.RequiredArrivalDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.CreatedAtStart.HasValue || queryDto.CreatedAtEnd.HasValue)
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
        return false;
    }

    /// <summary>
    /// 按来源编码校验采购申请行。已选采购条件且条件上有询价时，询价编码以条件为准
    /// </summary>
    /// <param name="line">采购申请行</param>
    private async Task FillPurchaseRequestLineSourceAsync(TaktPurchaseRequestLine line)
    {
        line.PurchasePlanCode = string.IsNullOrWhiteSpace(line.PurchasePlanCode) ? null : line.PurchasePlanCode.Trim();
        if (line.PurchasePlanCode == null)
        {
            line.PurchasePlanLineNumber = null;
        }
        if (!string.IsNullOrWhiteSpace(line.PurchaseConditionCode))
        {
            var conditionCode = line.PurchaseConditionCode.Trim();
            var condition = await _purchaseConditionHeaderRepository.FirstAsync(x =>
                x.PurchaseConditionCode == conditionCode
                && x.TenantCode == CurrentTenantCode
                && x.CompanyCode == CurrentCompanyCode
                && x.IsDeleted == 0);
            if (condition == null)
            {
                throw new TaktBusinessException("来源采购条件不存在");
            }
            line.PurchaseConditionCode = condition.PurchaseConditionCode;
            if (condition.PurchaseInquiryHeaderId is > 0)
            {
                var inquiry = await _purchaseInquiryHeaderRepository.GetByIdAsync(condition.PurchaseInquiryHeaderId.Value);
                if (inquiry == null || inquiry.TenantCode != CurrentTenantCode || inquiry.CompanyCode != CurrentCompanyCode)
                {
                    throw new TaktBusinessException("来源采购询价不存在");
                }
                if (!string.IsNullOrWhiteSpace(line.PurchaseInquiryCode)
                    && !string.Equals(line.PurchaseInquiryCode.Trim(), inquiry.PurchaseInquiryCode, StringComparison.Ordinal))
                {
                    throw new TaktBusinessException("采购条件与采购询价不一致");
                }
                line.PurchaseInquiryCode = inquiry.PurchaseInquiryCode;
                return;
            }
        }
        else
        {
            line.PurchaseConditionCode = null;
            line.PurchaseConditionLineNumber = null;
        }
        if (string.IsNullOrWhiteSpace(line.PurchaseInquiryCode))
        {
            line.PurchaseInquiryCode = null;
            line.PurchaseInquiryLineNumber = null;
            return;
        }
        var inquiryCode = line.PurchaseInquiryCode.Trim();
        var inquiryByCode = await _purchaseInquiryHeaderRepository.FirstAsync(x =>
            x.PurchaseInquiryCode == inquiryCode
            && x.TenantCode == CurrentTenantCode
            && x.CompanyCode == CurrentCompanyCode
            && x.IsDeleted == 0);
        if (inquiryByCode == null)
        {
            throw new TaktBusinessException("来源采购询价不存在");
        }
        line.PurchaseInquiryCode = inquiryByCode.PurchaseInquiryCode;
    }
}
