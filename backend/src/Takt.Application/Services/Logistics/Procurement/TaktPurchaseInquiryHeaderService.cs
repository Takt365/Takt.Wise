// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Procurement
// 文件名称：TaktPurchaseInquiryHeaderService.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：采购询价应用服务实现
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
/// 采购询价应用服务
/// </summary>
public class TaktPurchaseInquiryHeaderService : TaktServiceBase, ITaktPurchaseInquiryHeaderService
{
    private readonly ITaktCompanyRepository<TaktPurchaseInquiryHeader> _purchaseInquiryHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPurchaseInquiryLine> _purchaseInquiryLineRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;
    private readonly ITaktProcurementRoundingService _procurementRoundingService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="purchaseInquiryHeaderRepository">采购询价仓储</param>
    /// <param name="purchaseInquiryLineRepository">PurchaseInquiryLine仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="procurementRoundingService">采购舍入服务</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktPurchaseInquiryHeaderService(
        ITaktCompanyRepository<TaktPurchaseInquiryHeader> purchaseInquiryHeaderRepository,
        ITaktCompanyRepository<TaktPurchaseInquiryLine> purchaseInquiryLineRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktProcurementRoundingService procurementRoundingService,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _purchaseInquiryHeaderRepository = purchaseInquiryHeaderRepository;
        _purchaseInquiryLineRepository = purchaseInquiryLineRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
        _procurementRoundingService = procurementRoundingService;
    }

    /// <summary>
    /// 获取采购询价列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktPurchaseInquiryHeaderDto>> GetPurchaseInquiryHeaderListAsync(TaktPurchaseInquiryHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktPurchaseInquiryHeaderDto>.Create(
                new List<TaktPurchaseInquiryHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _purchaseInquiryHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktPurchaseInquiryHeaderDto>.Create(
            data.Adapt<List<TaktPurchaseInquiryHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取采购询价
    /// </summary>
    /// <param name="id">采购询价ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseInquiryHeaderDto?> GetPurchaseInquiryHeaderByIdAsync(long id)
    {
        var entity = await _purchaseInquiryHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktPurchaseInquiryHeaderDto>();
        await FillPurchaseInquiryHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取采购询价选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetPurchaseInquiryHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktPurchaseInquiryHeader>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.InquiryStatus == 1)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.PurchaseInquiryCode != null && x.PurchaseInquiryCode.Contains(normalizedKeyword!))
                || (x.InquiryEmployeeName != null && x.InquiryEmployeeName.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _purchaseInquiryHeaderRepository.GetListAsync(
            predicate,
            x => x.InquiryEmployeeName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.PurchaseInquiryCode,
            DictLabel = e.InquiryEmployeeName ?? e.PurchaseInquiryCode,
        }).ToList();
    }

    /// <summary>
    /// 创建采购询价
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseInquiryHeaderDto> CreatePurchaseInquiryHeaderAsync(TaktPurchaseInquiryHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktPurchaseInquiryHeader>();
        if (entity.PlannedDeliveryTime <= 0)
            entity.PlannedDeliveryTime = 30;
        var isUnique_ix_takt_logistics_procurement_purchase_inquiry_code_unique = await _uniqueValidator.IsUniqueAsync(
            _purchaseInquiryHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PurchaseInquiryCode == entity.PurchaseInquiryCode
                && x.InquiryDate == entity.InquiryDate);
        if (!isUnique_ix_takt_logistics_procurement_purchase_inquiry_code_unique)
        {
            throw new TaktBusinessException("采购询价的PlantCode、PurchaseInquiryCode、InquiryDate已存在");
        }
        entity = await _purchaseInquiryHeaderRepository.CreateAsync(entity);
                await SavePurchaseInquiryHeaderChildrenAsync(entity, dto);
        return await GetPurchaseInquiryHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktPurchaseInquiryHeaderDto>();
    }

    /// <summary>
    /// 更新采购询价
    /// </summary>
    /// <param name="id">采购询价ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseInquiryHeaderDto> UpdatePurchaseInquiryHeaderAsync(long id, TaktPurchaseInquiryHeaderUpdateDto dto)
    {
        var entity = await _purchaseInquiryHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("采购询价不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_procurement_purchase_inquiry_code_unique = await _uniqueValidator.IsUniqueAsync(
            _purchaseInquiryHeaderRepository,
            x => x.PlantCode == entity.PlantCode
                && x.PurchaseInquiryCode == entity.PurchaseInquiryCode
                && x.InquiryDate == entity.InquiryDate,
            id);
        if (!isUnique_ix_takt_logistics_procurement_purchase_inquiry_code_unique)
        {
            throw new TaktBusinessException("采购询价的PlantCode、PurchaseInquiryCode、InquiryDate已存在");
        }
        await _purchaseInquiryHeaderRepository.UpdateAsync(entity);
                await SavePurchaseInquiryHeaderChildrenAsync(entity, dto);
        return await GetPurchaseInquiryHeaderByIdAsync(id) ?? throw new TaktBusinessException("采购询价不存在");
    }

    /// <summary>
    /// 删除采购询价
    /// </summary>
    /// <param name="id">采购询价ID</param>
    /// <returns>任务</returns>
    public async Task DeletePurchaseInquiryHeaderByIdAsync(long id)
    {
        var entity = await _purchaseInquiryHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("采购询价不存在或已删除");
        }
        await _purchaseInquiryLineRepository.DeleteAsync(x => x.PurchaseInquiryHeaderId == entity.Id);
        var deleted = await _purchaseInquiryHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("采购询价不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除采购询价
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeletePurchaseInquiryHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeletePurchaseInquiryHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新采购询价状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktPurchaseInquiryHeaderDto> UpdatePurchaseInquiryHeaderStatusAsync(TaktPurchaseInquiryHeaderStatusDto dto)
    {
        var entity = await _purchaseInquiryHeaderRepository.GetByIdAsync(dto.PurchaseInquiryHeaderId);
        if (entity == null)
        {
            throw new TaktBusinessException("采购询价不存在");
        }
        entity.InquiryStatus = dto.InquiryStatus;
        await _purchaseInquiryHeaderRepository.UpdateAsync(entity);
        return await GetPurchaseInquiryHeaderByIdAsync(dto.PurchaseInquiryHeaderId) ?? throw new TaktBusinessException("采购询价不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetPurchaseInquiryHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktPurchaseInquiryHeaderTemplateDto>(
            sheetName ?? "PurchaseInquiryHeaderTpl",
            fileName ?? "采购询价导入模板.xlsx");
    }

    /// <summary>
    /// 导入采购询价
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportPurchaseInquiryHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktPurchaseInquiryHeaderImportDto>(fileStream, sheetName ?? "PurchaseInquiryHeaderTpl");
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
                var entity = rows[i].Adapt<TaktPurchaseInquiryHeader>();
                var importKey = $"{entity.PlantCode}|{entity.PurchaseInquiryCode}|{entity.InquiryDate}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、PurchaseInquiryCode、InquiryDate）");
                }
                var isUnique_ix_takt_logistics_procurement_purchase_inquiry_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _purchaseInquiryHeaderRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.PurchaseInquiryCode == entity.PurchaseInquiryCode
                        && x.InquiryDate == entity.InquiryDate);
                if (!isUnique_ix_takt_logistics_procurement_purchase_inquiry_code_unique)
                {
                    throw new TaktBusinessException("采购询价的PlantCode、PurchaseInquiryCode、InquiryDate已存在");
                }
                await _purchaseInquiryHeaderRepository.CreateAsync(entity);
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
    /// 导出采购询价
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportPurchaseInquiryHeaderAsync(TaktPurchaseInquiryHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktPurchaseInquiryHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktPurchaseInquiryHeaderExportDto>(),
                sheetName ?? "PurchaseInquiryHeader",
                fileName ?? "采购询价导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _purchaseInquiryHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktPurchaseInquiryHeaderExportDto>(),
                sheetName ?? "PurchaseInquiryHeader",
                fileName ?? "采购询价导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktPurchaseInquiryHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "PurchaseInquiryHeader",
            fileName ?? "采购询价导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废采购询价明细标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="purchaseInquiryHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkPurchaseInquiryLinesObsoleteAsync(long purchaseInquiryHeaderId)
    {
        if (purchaseInquiryHeaderId <= 0)
        {
            return;
        }
        var rows = await _purchaseInquiryLineRepository.GetListAsync(
            x => x.PurchaseInquiryHeaderId == purchaseInquiryHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _purchaseInquiryLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充采购询价详情（加载 OneToMany 子表：采购询价明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillPurchaseInquiryHeaderDetailsAsync(TaktPurchaseInquiryHeaderDto dto, TaktPurchaseInquiryHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 采购询价明细 → dto.Lines（含作废行）
        var lines = await _purchaseInquiryLineRepository.GetListAsync(x => x.PurchaseInquiryHeaderId == entity.Id);
        dto.Lines = lines.Adapt<List<TaktPurchaseInquiryLineDto>>();
    }

    /// <summary>
    /// 保存采购询价子表级联（采购询价明细；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SavePurchaseInquiryHeaderChildrenAsync(TaktPurchaseInquiryHeader entity, TaktPurchaseInquiryHeaderCreateDto dto)
    {
        // 采购询价明细（Lines）
        List<TaktPurchaseInquiryLineUpdateDto>? linesForSave;
        if (dto is TaktPurchaseInquiryHeaderUpdateDto updateDtoForLines && updateDtoForLines.Lines != null)
        {
            linesForSave = updateDtoForLines.Lines;
        }
        else if (dto.Lines != null)
        {
            linesForSave = dto.Lines.Adapt<List<TaktPurchaseInquiryLineUpdateDto>>();
        }
        else
        {
            linesForSave = null;
        }
        entity.TaxCode = (entity.TaxCode ?? string.Empty).Trim();
        var taxRatePercent = await _procurementRoundingService.ResolveRatePercentAsync(entity.TaxCode);
        if (linesForSave is not { Count: > 0 })
        {
            await MarkPurchaseInquiryLinesObsoleteAsync(entity.Id);
        }
        else
        {
            var existingList = await _purchaseInquiryLineRepository.GetListAsync(x => x.PurchaseInquiryHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktPurchaseInquiryLine>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < linesForSave.Count; i++)
            {
                var childDto = linesForSave[i];
                childDto.PurchaseInquiryHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.PurchaseInquiryCode = entity.PurchaseInquiryCode;
                childDto.TaxCode = entity.TaxCode ?? string.Empty;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("采购询价明细第{i + 1}项与本次提交的其他项重复（CompanyCode、PurchaseInquiryHeaderId、LineNumber）");
                }
                if (childDto.PurchaseInquiryLineId > 0)
                {
                    if (!existingById.TryGetValue(childDto.PurchaseInquiryLineId, out var target))
                    {
                        throw new TaktBusinessException("采购询价明细不存在（PurchaseInquiryLineId={childDto.PurchaseInquiryLineId}）");
                    }
                    if (target.PurchaseInquiryHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("采购询价明细不属于当前主表（PurchaseInquiryLineId={childDto.PurchaseInquiryLineId}）");
                    }
                    submittedIds.Add(childDto.PurchaseInquiryLineId);
                    var isUniqueUpdate_ix_takt_logistics_procurement_purchase_inquiry_item_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _purchaseInquiryLineRepository,
                        x => x.PurchaseInquiryHeaderId == x.PurchaseInquiryHeaderId
                && x.LineNumber == x.LineNumber
                && x.MaterialCode == x.MaterialCode,
                        childDto.PurchaseInquiryLineId);
                    if (!isUniqueUpdate_ix_takt_logistics_procurement_purchase_inquiry_item_line_unique)
                    {
                        throw new TaktBusinessException("采购询价明细的PurchaseInquiryHeaderId、LineNumber、MaterialCode已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.PurchaseInquiryLineId;
                    target.PurchaseInquiryHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    target.TaxCode = entity.TaxCode;
                    _procurementRoundingService.ApplyPurchaseInquiryLine(target, taxRatePercent);
                    await _purchaseInquiryLineRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_takt_logistics_procurement_purchase_inquiry_item_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _purchaseInquiryLineRepository,
                        x => x.PurchaseInquiryHeaderId == x.PurchaseInquiryHeaderId
                && x.LineNumber == x.LineNumber
                && x.MaterialCode == x.MaterialCode);
                    if (!isUniqueCreate_ix_takt_logistics_procurement_purchase_inquiry_item_line_unique)
                    {
                        throw new TaktBusinessException("采购询价明细的PurchaseInquiryHeaderId、LineNumber、MaterialCode已存在");
                    }
                    var child = childDto.Adapt<TaktPurchaseInquiryLine>();
                    child.Id = 0;
                    child.PurchaseInquiryHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    child.TaxCode = entity.TaxCode;
                    _procurementRoundingService.ApplyPurchaseInquiryLine(child, taxRatePercent);
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _purchaseInquiryLineRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.PurchaseInquiryCode) ? entity.PurchaseInquiryCode : entity.Id.ToString();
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
                await _purchaseInquiryLineRepository.CreateRangeAsync(toCreate);
            }
        }
        await RefreshPurchaseInquiryAmountAsync(entity);
    }

    /// <summary>
    /// 按未作废明细回填询价总数量、询价总金额、税费总金额
    /// </summary>
    /// <param name="header">采购询价</param>
    /// <returns>任务</returns>
    private async Task RefreshPurchaseInquiryAmountAsync(TaktPurchaseInquiryHeader header)
    {
        var lines = await _purchaseInquiryLineRepository.GetListAsync(x => x.PurchaseInquiryHeaderId == header.Id && x.IsObsolete == 0);
        _procurementRoundingService.ApplyPurchaseInquiryHeader(header, lines);
        await _purchaseInquiryHeaderRepository.UpdateAsync(header);
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建采购询价查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktPurchaseInquiryHeader, bool>> QueryExpression(TaktPurchaseInquiryHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktPurchaseInquiryHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.PurchaseInquiryCode != null && x.PurchaseInquiryCode.Contains(keywords))
                || (x.InquiryEmployeeName != null && x.InquiryEmployeeName.Contains(keywords))
                || (x.SupplierCode != null && x.SupplierCode.Contains(keywords))
                || (x.SupplierName1 != null && x.SupplierName1.Contains(keywords))
                || (x.PurchaseInquiryType != null && x.PurchaseInquiryType.Contains(keywords))
                || (x.PricingProcedure != null && x.PricingProcedure.Contains(keywords))
                || (x.PricingConditionCode != null && x.PricingConditionCode.Contains(keywords))
                || (x.CurrencyCode != null && x.CurrencyCode.Contains(keywords))
                || (x.TaxCode != null && x.TaxCode.Contains(keywords))
                || (x.InquiryReason != null && x.InquiryReason.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchaseInquiryCode))
        {
            var purchaseInquiryCode = queryDto.PurchaseInquiryCode;
            exp = exp.And(x => x.PurchaseInquiryCode != null && x.PurchaseInquiryCode.Contains(purchaseInquiryCode));
        }

        if (queryDto?.InquiryEmployeeId.HasValue == true)
        {
            var inquiryEmployeeId = queryDto.InquiryEmployeeId.Value;
            exp = exp.And(x => x.InquiryEmployeeId == inquiryEmployeeId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.InquiryEmployeeName))
        {
            var inquiryEmployeeName = queryDto.InquiryEmployeeName;
            exp = exp.And(x => x.InquiryEmployeeName != null && x.InquiryEmployeeName.Contains(inquiryEmployeeName));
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

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchaseInquiryType))
        {
            var purchaseInquiryType = queryDto.PurchaseInquiryType;
            exp = exp.And(x => x.PurchaseInquiryType != null && x.PurchaseInquiryType.Contains(purchaseInquiryType));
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

        if (!string.IsNullOrWhiteSpace(queryDto?.PaymentMode))
        {
            var paymentMode = queryDto.PaymentMode;
            exp = exp.And(x => x.PaymentMode == paymentMode);
        }

        if (queryDto?.ChainScheme.HasValue == true)
        {
            var chainScheme = queryDto.ChainScheme.Value;
            exp = exp.And(x => x.ChainScheme == chainScheme);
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

        if (!string.IsNullOrWhiteSpace(queryDto?.InquiryReason))
        {
            var inquiryReason = queryDto.InquiryReason;
            exp = exp.And(x => x.InquiryReason != null && x.InquiryReason.Contains(inquiryReason));
        }

        if (queryDto?.InquiryStatus.HasValue == true)
        {
            var inquiryStatus = queryDto.InquiryStatus.Value;
            exp = exp.And(x => x.InquiryStatus == inquiryStatus);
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

        if (queryDto?.InquiryDateStart.HasValue == true)
        {
            var inquiryDateStart = queryDto.InquiryDateStart.Value;
            exp = exp.And(x => x.InquiryDate >= inquiryDateStart);
        }

        if (queryDto?.InquiryDateEnd.HasValue == true)
        {
            var inquiryDateEnd = queryDto.InquiryDateEnd.Value;
            exp = exp.And(x => x.InquiryDate <= inquiryDateEnd);
        }

        if (queryDto?.QuoteDeadlineDateStart.HasValue == true)
        {
            var quoteDeadlineDateStart = queryDto.QuoteDeadlineDateStart.Value;
            exp = exp.And(x => x.QuoteDeadlineDate >= quoteDeadlineDateStart);
        }

        if (queryDto?.QuoteDeadlineDateEnd.HasValue == true)
        {
            var quoteDeadlineDateEnd = queryDto.QuoteDeadlineDateEnd.Value;
            exp = exp.And(x => x.QuoteDeadlineDate <= quoteDeadlineDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktPurchaseInquiryHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.PurchaseInquiryCode))
        {
            return true;
        }
        if (queryDto.InquiryEmployeeId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.InquiryEmployeeName))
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
        if (!string.IsNullOrWhiteSpace(queryDto.PurchaseInquiryType))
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
        if (!string.IsNullOrWhiteSpace(queryDto.PaymentMode))
        {
            return true;
        }
        if (queryDto.ChainScheme.HasValue)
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
        if (!string.IsNullOrWhiteSpace(queryDto.InquiryReason))
        {
            return true;
        }
        if (queryDto.InquiryStatus.HasValue)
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
        if (queryDto.InquiryDateStart.HasValue || queryDto.InquiryDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.QuoteDeadlineDateStart.HasValue || queryDto.QuoteDeadlineDateEnd.HasValue)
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
}
