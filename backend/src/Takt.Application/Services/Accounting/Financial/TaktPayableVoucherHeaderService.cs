// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Financial
// 文件名称：TaktPayableVoucherHeaderService.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Cursor AI)
// 功能描述：应付凭证应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Accounting.Financial;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Accounting.Financial;

/// <summary>
/// 应付凭证应用服务
/// </summary>
public class TaktPayableVoucherHeaderService : TaktServiceBase, ITaktPayableVoucherHeaderService
{
    private readonly ITaktCompanyRepository<TaktPayableVoucherHeader> _payableVoucherHeaderRepository;
    private readonly ITaktCompanyRepository<TaktPayableVoucherLine> _payableVoucherLineRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="payableVoucherHeaderRepository">应付凭证仓储</param>
    /// <param name="payableVoucherLineRepository">PayableVoucherLine仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktPayableVoucherHeaderService(
        ITaktCompanyRepository<TaktPayableVoucherHeader> payableVoucherHeaderRepository,
        ITaktCompanyRepository<TaktPayableVoucherLine> payableVoucherLineRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _payableVoucherHeaderRepository = payableVoucherHeaderRepository;
        _payableVoucherLineRepository = payableVoucherLineRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取应付凭证列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktPayableVoucherHeaderDto>> GetPayableVoucherHeaderListAsync(TaktPayableVoucherHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktPayableVoucherHeaderDto>.Create(
                new List<TaktPayableVoucherHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _payableVoucherHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktPayableVoucherHeaderDto>.Create(
            data.Adapt<List<TaktPayableVoucherHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取应付凭证
    /// </summary>
    /// <param name="id">应付凭证ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktPayableVoucherHeaderDto?> GetPayableVoucherHeaderByIdAsync(long id)
    {
        var entity = await _payableVoucherHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktPayableVoucherHeaderDto>();
        await FillPayableVoucherHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取应付凭证选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetPayableVoucherHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktPayableVoucherHeader>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.PayableVoucherCode != null && x.PayableVoucherCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _payableVoucherHeaderRepository.GetListAsync(
            predicate,
            x => x.PayableVoucherCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.PayableVoucherCode,
            DictLabel = e.PayableVoucherCode,
        }).ToList();
    }

    /// <summary>
    /// 创建应付凭证
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktPayableVoucherHeaderDto> CreatePayableVoucherHeaderAsync(TaktPayableVoucherHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktPayableVoucherHeader>();
        var isUnique_ix_payable_voucher_header_code_unique = await _uniqueValidator.IsUniqueAsync(
            _payableVoucherHeaderRepository,
            x => x.PayableVoucherCode == entity.PayableVoucherCode);
        if (!isUnique_ix_payable_voucher_header_code_unique)
        {
            throw new TaktBusinessException("应付凭证的PayableVoucherCode已存在");
        }
        if (entity.LineNumber <= 0)
        {
            var maxLine = await _payableVoucherHeaderRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
                x => x.LineNumber);
            var businessCode = entity.Id.ToString();
            entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
        }
        entity = await _payableVoucherHeaderRepository.CreateAsync(entity);
                await SavePayableVoucherHeaderChildrenAsync(entity, dto);
        return await GetPayableVoucherHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktPayableVoucherHeaderDto>();
    }

    /// <summary>
    /// 更新应付凭证
    /// </summary>
    /// <param name="id">应付凭证ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktPayableVoucherHeaderDto> UpdatePayableVoucherHeaderAsync(long id, TaktPayableVoucherHeaderUpdateDto dto)
    {
        var entity = await _payableVoucherHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("应付凭证不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_payable_voucher_header_code_unique = await _uniqueValidator.IsUniqueAsync(
            _payableVoucherHeaderRepository,
            x => x.PayableVoucherCode == entity.PayableVoucherCode,
            id);
        if (!isUnique_ix_payable_voucher_header_code_unique)
        {
            throw new TaktBusinessException("应付凭证的PayableVoucherCode已存在");
        }
        await _payableVoucherHeaderRepository.UpdateAsync(entity);
                await SavePayableVoucherHeaderChildrenAsync(entity, dto);
        return await GetPayableVoucherHeaderByIdAsync(id) ?? throw new TaktBusinessException("应付凭证不存在");
    }

    /// <summary>
    /// 删除应付凭证
    /// </summary>
    /// <param name="id">应付凭证ID</param>
    /// <returns>任务</returns>
    public async Task DeletePayableVoucherHeaderByIdAsync(long id)
    {
        var entity = await _payableVoucherHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("应付凭证不存在或已删除");
        }
        await _payableVoucherLineRepository.DeleteAsync(x => x.PayableVoucherHeaderId == entity.Id);
        var deleted = await _payableVoucherHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("应付凭证不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除应付凭证
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeletePayableVoucherHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeletePayableVoucherHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetPayableVoucherHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktPayableVoucherHeaderTemplateDto>(
            sheetName ?? "PayableVoucherHeaderTpl",
            fileName ?? "应付凭证导入模板.xlsx");
    }

    /// <summary>
    /// 导入应付凭证
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportPayableVoucherHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktPayableVoucherHeaderImportDto>(fileStream, sheetName ?? "PayableVoucherHeaderTpl");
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
                var entity = rows[i].Adapt<TaktPayableVoucherHeader>();
                var importKey = $"{entity.PayableVoucherCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PayableVoucherCode）");
                }
                var isUnique_ix_payable_voucher_header_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _payableVoucherHeaderRepository,
                    x => x.PayableVoucherCode == entity.PayableVoucherCode);
                if (!isUnique_ix_payable_voucher_header_code_unique)
                {
                    throw new TaktBusinessException("应付凭证的PayableVoucherCode已存在");
                }
                if (entity.LineNumber <= 0)
                {
                    var maxLine = await _payableVoucherHeaderRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
                        x => x.LineNumber);
                    var businessCode = entity.Id.ToString();
                    entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
                }
                await _payableVoucherHeaderRepository.CreateAsync(entity);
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
    /// 导出应付凭证
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportPayableVoucherHeaderAsync(TaktPayableVoucherHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktPayableVoucherHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktPayableVoucherHeaderExportDto>(),
                sheetName ?? "PayableVoucherHeader",
                fileName ?? "应付凭证导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _payableVoucherHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktPayableVoucherHeaderExportDto>(),
                sheetName ?? "PayableVoucherHeader",
                fileName ?? "应付凭证导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktPayableVoucherHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "PayableVoucherHeader",
            fileName ?? "应付凭证导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废应付凭证明细标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="payableVoucherHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkPayableVoucherLinesObsoleteAsync(long payableVoucherHeaderId)
    {
        if (payableVoucherHeaderId <= 0)
        {
            return;
        }
        var rows = await _payableVoucherLineRepository.GetListAsync(
            x => x.PayableVoucherHeaderId == payableVoucherHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _payableVoucherLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充应付凭证详情（加载 OneToMany 子表：应付凭证明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillPayableVoucherHeaderDetailsAsync(TaktPayableVoucherHeaderDto dto, TaktPayableVoucherHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 应付凭证明细 → dto.PayableVoucherLines（含作废行）
        var payablevoucherlines = await _payableVoucherLineRepository.GetListAsync(x => x.PayableVoucherHeaderId == entity.Id);
        dto.PayableVoucherLines = payablevoucherlines.Adapt<List<TaktPayableVoucherLineDto>>();
    }

    /// <summary>
    /// 保存应付凭证子表级联（应付凭证明细；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SavePayableVoucherHeaderChildrenAsync(TaktPayableVoucherHeader entity, TaktPayableVoucherHeaderCreateDto dto)
    {
        // 应付凭证明细（PayableVoucherLines）
        List<TaktPayableVoucherLineUpdateDto>? payableVoucherLinesForSave;
        if (dto is TaktPayableVoucherHeaderUpdateDto updateDtoForPayableVoucherLines && updateDtoForPayableVoucherLines.PayableVoucherLines != null)
        {
            payableVoucherLinesForSave = updateDtoForPayableVoucherLines.PayableVoucherLines;
        }
        else if (dto.PayableVoucherLines != null)
        {
            payableVoucherLinesForSave = dto.PayableVoucherLines.Adapt<List<TaktPayableVoucherLineUpdateDto>>();
        }
        else
        {
            payableVoucherLinesForSave = null;
        }
        if (payableVoucherLinesForSave is not { Count: > 0 })
        {
            await MarkPayableVoucherLinesObsoleteAsync(entity.Id);
            return;
        }
        else
        {
            var existingList = await _payableVoucherLineRepository.GetListAsync(x => x.PayableVoucherHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktPayableVoucherLine>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < payableVoucherLinesForSave.Count; i++)
            {
                var childDto = payableVoucherLinesForSave[i];
                childDto.PayableVoucherHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.PayableVoucherCode = entity.PayableVoucherCode;
                childDto.SupplierCode = entity.SupplierCode ?? string.Empty;
                childDto.Assignment = entity.Assignment ?? string.Empty;
                childDto.ReferenceCode = entity.ReferenceCode ?? string.Empty;
                childDto.PayableVoucherType = entity.PayableVoucherType;
                childDto.DebitCreditIndicator = entity.DebitCreditIndicator ?? string.Empty;
                childDto.BaseCurrencyCode = entity.BaseCurrencyCode;
                childDto.VoucherCurrencyCode = entity.VoucherCurrencyCode;
                childDto.TaxCode = entity.TaxCode ?? string.Empty;
                childDto.AccountTitleCode = entity.AccountTitleCode ?? string.Empty;
                childDto.AccountTitleName = entity.AccountTitleName ?? string.Empty;
                childDto.GeneralLedgerCurrencyCode = entity.GeneralLedgerCurrencyCode;
                childDto.PaymentTerms = entity.PaymentTerms ?? string.Empty;
                childDto.PaymentMethod = entity.PaymentMethod ?? string.Empty;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("应付凭证明细第{i + 1}项与本次提交的其他项重复（CompanyCode、PayableVoucherHeaderId、LineNumber）");
                }
                if (childDto.PayableVoucherLineId > 0)
                {
                    if (!existingById.TryGetValue(childDto.PayableVoucherLineId, out var target))
                    {
                        throw new TaktBusinessException("应付凭证明细不存在（PayableVoucherLineId={childDto.PayableVoucherLineId}）");
                    }
                    if (target.PayableVoucherHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("应付凭证明细不属于当前主表（PayableVoucherLineId={childDto.PayableVoucherLineId}）");
                    }
                    submittedIds.Add(childDto.PayableVoucherLineId);
                    var isUniqueUpdate_ix_payable_voucher_line_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _payableVoucherLineRepository,
                        x => x.PayableVoucherHeaderId == x.PayableVoucherHeaderId
                && x.LineNumber == x.LineNumber,
                        childDto.PayableVoucherLineId);
                    if (!isUniqueUpdate_ix_payable_voucher_line_line_unique)
                    {
                        throw new TaktBusinessException("应付凭证明细的PayableVoucherHeaderId、LineNumber已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.PayableVoucherLineId;
                    target.PayableVoucherHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    await _payableVoucherLineRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_payable_voucher_line_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _payableVoucherLineRepository,
                        x => x.PayableVoucherHeaderId == x.PayableVoucherHeaderId
                && x.LineNumber == x.LineNumber);
                    if (!isUniqueCreate_ix_payable_voucher_line_line_unique)
                    {
                        throw new TaktBusinessException("应付凭证明细的PayableVoucherHeaderId、LineNumber已存在");
                    }
                    var child = childDto.Adapt<TaktPayableVoucherLine>();
                    child.Id = 0;
                    child.PayableVoucherHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _payableVoucherLineRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.PayableVoucherCode) ? entity.PayableVoucherCode : entity.Id.ToString();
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
                await _payableVoucherLineRepository.CreateRangeAsync(toCreate);
            }
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建应付凭证查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktPayableVoucherHeader, bool>> QueryExpression(TaktPayableVoucherHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktPayableVoucherHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.PayableVoucherCode != null && x.PayableVoucherCode.Contains(keywords))
                || (x.SupplierCode != null && x.SupplierCode.Contains(keywords))
                || (x.ReferenceCode != null && x.ReferenceCode.Contains(keywords))
                || (x.PayableVoucherType != null && x.PayableVoucherType.Contains(keywords))
                || (x.ControllingAreaCode != null && x.ControllingAreaCode.Contains(keywords))
                || (x.PeriodCode != null && x.PeriodCode.Contains(keywords))
                || (x.DebitCreditIndicator != null && x.DebitCreditIndicator.Contains(keywords))
                || (x.BaseCurrencyCode != null && x.BaseCurrencyCode.Contains(keywords))
                || (x.VoucherCurrencyCode != null && x.VoucherCurrencyCode.Contains(keywords))
                || (x.TaxCode != null && x.TaxCode.Contains(keywords))
                || (x.HeaderText != null && x.HeaderText.Contains(keywords))
                || (x.AccountTitleCode != null && x.AccountTitleCode.Contains(keywords))
                || (x.AccountTitleName != null && x.AccountTitleName.Contains(keywords))
                || (x.GeneralLedgerCurrencyCode != null && x.GeneralLedgerCurrencyCode.Contains(keywords))
                || (x.PaymentTerms != null && x.PaymentTerms.Contains(keywords))
                || (x.PaymentMethod != null && x.PaymentMethod.Contains(keywords))
                || (x.Assignment != null && x.Assignment.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.PayableVoucherCode))
        {
            var payableVoucherCode = queryDto.PayableVoucherCode;
            exp = exp.And(x => x.PayableVoucherCode != null && x.PayableVoucherCode.Contains(payableVoucherCode));
        }

        if (queryDto?.LineNumber.HasValue == true)
        {
            var lineNumber = queryDto.LineNumber.Value;
            exp = exp.And(x => x.LineNumber == lineNumber);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SupplierCode))
        {
            var supplierCode = queryDto.SupplierCode;
            exp = exp.And(x => x.SupplierCode != null && x.SupplierCode.Contains(supplierCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ReferenceCode))
        {
            var referenceCode = queryDto.ReferenceCode;
            exp = exp.And(x => x.ReferenceCode != null && x.ReferenceCode.Contains(referenceCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PayableVoucherType))
        {
            var payableVoucherType = queryDto.PayableVoucherType;
            exp = exp.And(x => x.PayableVoucherType != null && x.PayableVoucherType.Contains(payableVoucherType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ControllingAreaCode))
        {
            var controllingAreaCode = queryDto.ControllingAreaCode;
            exp = exp.And(x => x.ControllingAreaCode != null && x.ControllingAreaCode.Contains(controllingAreaCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PeriodCode))
        {
            var periodCode = queryDto.PeriodCode;
            exp = exp.And(x => x.PeriodCode != null && x.PeriodCode.Contains(periodCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DebitCreditIndicator))
        {
            var debitCreditIndicator = queryDto.DebitCreditIndicator;
            exp = exp.And(x => x.DebitCreditIndicator != null && x.DebitCreditIndicator.Contains(debitCreditIndicator));
        }

        if (queryDto?.Amount.HasValue == true)
        {
            var amount = queryDto.Amount.Value;
            exp = exp.And(x => x.Amount == amount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.BaseCurrencyCode))
        {
            var baseCurrencyCode = queryDto.BaseCurrencyCode;
            exp = exp.And(x => x.BaseCurrencyCode != null && x.BaseCurrencyCode.Contains(baseCurrencyCode));
        }

        if (queryDto?.VoucherAmount.HasValue == true)
        {
            var voucherAmount = queryDto.VoucherAmount.Value;
            exp = exp.And(x => x.VoucherAmount == voucherAmount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.VoucherCurrencyCode))
        {
            var voucherCurrencyCode = queryDto.VoucherCurrencyCode;
            exp = exp.And(x => x.VoucherCurrencyCode != null && x.VoucherCurrencyCode.Contains(voucherCurrencyCode));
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

        if (!string.IsNullOrWhiteSpace(queryDto?.HeaderText))
        {
            var headerText = queryDto.HeaderText;
            exp = exp.And(x => x.HeaderText != null && x.HeaderText.Contains(headerText));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AccountTitleCode))
        {
            var accountTitleCode = queryDto.AccountTitleCode;
            exp = exp.And(x => x.AccountTitleCode != null && x.AccountTitleCode.Contains(accountTitleCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AccountTitleName))
        {
            var accountTitleName = queryDto.AccountTitleName;
            exp = exp.And(x => x.AccountTitleName != null && x.AccountTitleName.Contains(accountTitleName));
        }

        if (queryDto?.GeneralLedgerAmount.HasValue == true)
        {
            var generalLedgerAmount = queryDto.GeneralLedgerAmount.Value;
            exp = exp.And(x => x.GeneralLedgerAmount == generalLedgerAmount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.GeneralLedgerCurrencyCode))
        {
            var generalLedgerCurrencyCode = queryDto.GeneralLedgerCurrencyCode;
            exp = exp.And(x => x.GeneralLedgerCurrencyCode != null && x.GeneralLedgerCurrencyCode.Contains(generalLedgerCurrencyCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PaymentTerms))
        {
            var paymentTerms = queryDto.PaymentTerms;
            exp = exp.And(x => x.PaymentTerms != null && x.PaymentTerms.Contains(paymentTerms));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PaymentMethod))
        {
            var paymentMethod = queryDto.PaymentMethod;
            exp = exp.And(x => x.PaymentMethod != null && x.PaymentMethod.Contains(paymentMethod));
        }

        if (queryDto?.IsVoucherArchived.HasValue == true)
        {
            var isVoucherArchived = queryDto.IsVoucherArchived.Value;
            exp = exp.And(x => x.IsVoucherArchived == isVoucherArchived);
        }

        if (queryDto?.IsReversePosting.HasValue == true)
        {
            var isReversePosting = queryDto.IsReversePosting.Value;
            exp = exp.And(x => x.IsReversePosting == isReversePosting);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Assignment))
        {
            var assignment = queryDto.Assignment;
            exp = exp.And(x => x.Assignment != null && x.Assignment.Contains(assignment));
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

        if (queryDto?.DocumentDateStart.HasValue == true)
        {
            var documentDateStart = queryDto.DocumentDateStart.Value;
            exp = exp.And(x => x.DocumentDate >= documentDateStart);
        }

        if (queryDto?.DocumentDateEnd.HasValue == true)
        {
            var documentDateEnd = queryDto.DocumentDateEnd.Value;
            exp = exp.And(x => x.DocumentDate <= documentDateEnd);
        }

        if (queryDto?.PostingDateStart.HasValue == true)
        {
            var postingDateStart = queryDto.PostingDateStart.Value;
            exp = exp.And(x => x.PostingDate >= postingDateStart);
        }

        if (queryDto?.PostingDateEnd.HasValue == true)
        {
            var postingDateEnd = queryDto.PostingDateEnd.Value;
            exp = exp.And(x => x.PostingDate <= postingDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktPayableVoucherHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.PayableVoucherCode))
        {
            return true;
        }
        if (queryDto.LineNumber.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SupplierCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ReferenceCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PayableVoucherType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ControllingAreaCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PeriodCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DebitCreditIndicator))
        {
            return true;
        }
        if (queryDto.Amount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.BaseCurrencyCode))
        {
            return true;
        }
        if (queryDto.VoucherAmount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.VoucherCurrencyCode))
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
        if (!string.IsNullOrWhiteSpace(queryDto.HeaderText))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AccountTitleCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AccountTitleName))
        {
            return true;
        }
        if (queryDto.GeneralLedgerAmount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.GeneralLedgerCurrencyCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PaymentTerms))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PaymentMethod))
        {
            return true;
        }
        if (queryDto.IsVoucherArchived.HasValue)
        {
            return true;
        }
        if (queryDto.IsReversePosting.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Assignment))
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
        if (queryDto.DocumentDateStart.HasValue || queryDto.DocumentDateEnd.HasValue)
        {
            return true;
        }
        if (queryDto.PostingDateStart.HasValue || queryDto.PostingDateEnd.HasValue)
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
