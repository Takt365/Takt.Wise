// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Financial
// 文件名称：TaktAccountingVoucherHeaderService.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Cursor AI)
// 功能描述：会计凭证应用服务实现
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
/// 会计凭证应用服务
/// </summary>
public class TaktAccountingVoucherHeaderService : TaktServiceBase, ITaktAccountingVoucherHeaderService
{
    private readonly ITaktCompanyRepository<TaktAccountingVoucherHeader> _accountingVoucherHeaderRepository;
    private readonly ITaktCompanyRepository<TaktAccountingVoucherLine> _accountingVoucherLineRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="accountingVoucherHeaderRepository">会计凭证仓储</param>
    /// <param name="accountingVoucherLineRepository">AccountingVoucherLine仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktAccountingVoucherHeaderService(
        ITaktCompanyRepository<TaktAccountingVoucherHeader> accountingVoucherHeaderRepository,
        ITaktCompanyRepository<TaktAccountingVoucherLine> accountingVoucherLineRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _accountingVoucherHeaderRepository = accountingVoucherHeaderRepository;
        _accountingVoucherLineRepository = accountingVoucherLineRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取会计凭证列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktAccountingVoucherHeaderDto>> GetAccountingVoucherHeaderListAsync(TaktAccountingVoucherHeaderQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktAccountingVoucherHeaderDto>.Create(
                new List<TaktAccountingVoucherHeaderDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _accountingVoucherHeaderRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktAccountingVoucherHeaderDto>.Create(
            data.Adapt<List<TaktAccountingVoucherHeaderDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取会计凭证
    /// </summary>
    /// <param name="id">会计凭证ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktAccountingVoucherHeaderDto?> GetAccountingVoucherHeaderByIdAsync(long id)
    {
        var entity = await _accountingVoucherHeaderRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        var dto = entity.Adapt<TaktAccountingVoucherHeaderDto>();
        await FillAccountingVoucherHeaderDetailsAsync(dto, entity);
        return dto;    }

    /// <summary>
    /// 获取会计凭证选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetAccountingVoucherHeaderOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktAccountingVoucherHeader>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.AccountingVoucherCode != null && x.AccountingVoucherCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _accountingVoucherHeaderRepository.GetListAsync(
            predicate,
            x => x.AccountingVoucherCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.AccountingVoucherCode,
            DictLabel = e.AccountingVoucherCode,
        }).ToList();
    }

    /// <summary>
    /// 创建会计凭证
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktAccountingVoucherHeaderDto> CreateAccountingVoucherHeaderAsync(TaktAccountingVoucherHeaderCreateDto dto)
    {
        var entity = dto.Adapt<TaktAccountingVoucherHeader>();
        var isUnique_ix_accounting_voucher_header_code_unique = await _uniqueValidator.IsUniqueAsync(
            _accountingVoucherHeaderRepository,
            x => x.AccountingVoucherCode == entity.AccountingVoucherCode);
        if (!isUnique_ix_accounting_voucher_header_code_unique)
        {
            throw new TaktBusinessException("会计凭证的AccountingVoucherCode已存在");
        }
        entity = await _accountingVoucherHeaderRepository.CreateAsync(entity);
                await SaveAccountingVoucherHeaderChildrenAsync(entity, dto);
        return await GetAccountingVoucherHeaderByIdAsync(entity.Id) ?? entity.Adapt<TaktAccountingVoucherHeaderDto>();
    }

    /// <summary>
    /// 更新会计凭证
    /// </summary>
    /// <param name="id">会计凭证ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktAccountingVoucherHeaderDto> UpdateAccountingVoucherHeaderAsync(long id, TaktAccountingVoucherHeaderUpdateDto dto)
    {
        var entity = await _accountingVoucherHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("会计凭证不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_accounting_voucher_header_code_unique = await _uniqueValidator.IsUniqueAsync(
            _accountingVoucherHeaderRepository,
            x => x.AccountingVoucherCode == entity.AccountingVoucherCode,
            id);
        if (!isUnique_ix_accounting_voucher_header_code_unique)
        {
            throw new TaktBusinessException("会计凭证的AccountingVoucherCode已存在");
        }
        await _accountingVoucherHeaderRepository.UpdateAsync(entity);
                await SaveAccountingVoucherHeaderChildrenAsync(entity, dto);
        return await GetAccountingVoucherHeaderByIdAsync(id) ?? throw new TaktBusinessException("会计凭证不存在");
    }

    /// <summary>
    /// 删除会计凭证
    /// </summary>
    /// <param name="id">会计凭证ID</param>
    /// <returns>任务</returns>
    public async Task DeleteAccountingVoucherHeaderByIdAsync(long id)
    {
        var entity = await _accountingVoucherHeaderRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("会计凭证不存在或已删除");
        }
        await _accountingVoucherLineRepository.DeleteAsync(x => x.AccountingVoucherHeaderId == entity.Id);
        var deleted = await _accountingVoucherHeaderRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("会计凭证不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除会计凭证
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteAccountingVoucherHeaderBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteAccountingVoucherHeaderByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetAccountingVoucherHeaderTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktAccountingVoucherHeaderTemplateDto>(
            sheetName ?? "AccountingVoucherHeaderTpl",
            fileName ?? "会计凭证导入模板.xlsx");
    }

    /// <summary>
    /// 导入会计凭证
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportAccountingVoucherHeaderAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktAccountingVoucherHeaderImportDto>(fileStream, sheetName ?? "AccountingVoucherHeaderTpl");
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
                var entity = rows[i].Adapt<TaktAccountingVoucherHeader>();
                var importKey = $"{entity.AccountingVoucherCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（AccountingVoucherCode）");
                }
                var isUnique_ix_accounting_voucher_header_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _accountingVoucherHeaderRepository,
                    x => x.AccountingVoucherCode == entity.AccountingVoucherCode);
                if (!isUnique_ix_accounting_voucher_header_code_unique)
                {
                    throw new TaktBusinessException("会计凭证的AccountingVoucherCode已存在");
                }
                await _accountingVoucherHeaderRepository.CreateAsync(entity);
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
    /// 导出会计凭证
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportAccountingVoucherHeaderAsync(TaktAccountingVoucherHeaderQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktAccountingVoucherHeaderQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktAccountingVoucherHeaderExportDto>(),
                sheetName ?? "AccountingVoucherHeader",
                fileName ?? "会计凭证导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _accountingVoucherHeaderRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktAccountingVoucherHeaderExportDto>(),
                sheetName ?? "AccountingVoucherHeader",
                fileName ?? "会计凭证导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktAccountingVoucherHeaderExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "AccountingVoucherHeader",
            fileName ?? "会计凭证导出.xlsx");
    }

    // ========================================
    // 主子表级联（OneToMany）
    // ========================================

    /// <summary>
    /// 将指定主表下全部未作废会计凭证明细标记为作废（编辑清空子表）
    /// </summary>
    /// <param name="accountingVoucherHeaderId">主表主键</param>
    /// <returns>任务</returns>
    private async Task MarkAccountingVoucherLinesObsoleteAsync(long accountingVoucherHeaderId)
    {
        if (accountingVoucherHeaderId <= 0)
        {
            return;
        }
        var rows = await _accountingVoucherLineRepository.GetListAsync(
            x => x.AccountingVoucherHeaderId == accountingVoucherHeaderId && x.IsObsolete == 0);
        if (rows.Count == 0)
        {
            return;
        }
        foreach (var row in rows)
        {
            row.IsObsolete = 1;
        }
        await _accountingVoucherLineRepository.UpdateRangeAsync(rows);
    }

    /// <summary>
    /// 填充会计凭证详情（加载 OneToMany 子表：会计凭证明细）
    /// </summary>
    /// <param name="dto">响应 DTO</param>
    /// <param name="entity">主表实体</param>
    /// <returns>任务</returns>
    private async Task FillAccountingVoucherHeaderDetailsAsync(TaktAccountingVoucherHeaderDto dto, TaktAccountingVoucherHeader entity)
    {
        if (dto == null)
        {
            return;
        }
        // 会计凭证明细 → dto.AccountingVoucherLines（含作废行）
        var accountingvoucherlines = await _accountingVoucherLineRepository.GetListAsync(x => x.AccountingVoucherHeaderId == entity.Id);
        dto.AccountingVoucherLines = accountingvoucherlines.Adapt<List<TaktAccountingVoucherLineDto>>();
    }

    /// <summary>
    /// 保存会计凭证子表级联（会计凭证明细；按子表 Id 增量新增/更新；未提交行标记作废，禁止先删后插）
    /// </summary>
    /// <param name="entity">主表实体</param>
    /// <param name="dto">创建/更新 DTO（含子表集合；UpdateDto 须继承 CreateDto）</param>
    /// <returns>任务</returns>
    private async Task SaveAccountingVoucherHeaderChildrenAsync(TaktAccountingVoucherHeader entity, TaktAccountingVoucherHeaderCreateDto dto)
    {
        // 会计凭证明细（AccountingVoucherLines）
        List<TaktAccountingVoucherLineUpdateDto>? accountingVoucherLinesForSave;
        if (dto is TaktAccountingVoucherHeaderUpdateDto updateDtoForAccountingVoucherLines && updateDtoForAccountingVoucherLines.AccountingVoucherLines != null)
        {
            accountingVoucherLinesForSave = updateDtoForAccountingVoucherLines.AccountingVoucherLines;
        }
        else if (dto.AccountingVoucherLines != null)
        {
            accountingVoucherLinesForSave = dto.AccountingVoucherLines.Adapt<List<TaktAccountingVoucherLineUpdateDto>>();
        }
        else
        {
            accountingVoucherLinesForSave = null;
        }
        if (accountingVoucherLinesForSave is not { Count: > 0 })
        {
            await MarkAccountingVoucherLinesObsoleteAsync(entity.Id);
            return;
        }
        else
        {
            var existingList = await _accountingVoucherLineRepository.GetListAsync(x => x.AccountingVoucherHeaderId == entity.Id);
            var existingById = existingList.ToDictionary(x => x.Id);
            var submittedIds = new HashSet<long>();
            var toCreate = new List<TaktAccountingVoucherLine>();
            var seenLineKeys = new HashSet<string>(StringComparer.Ordinal);
            for (var i = 0; i < accountingVoucherLinesForSave.Count; i++)
            {
                var childDto = accountingVoucherLinesForSave[i];
                childDto.AccountingVoucherHeaderId = entity.Id;
                childDto.TenantCode = entity.TenantCode;
                childDto.CompanyCode = entity.CompanyCode;
                childDto.CultureCode = entity.CultureCode;
                childDto.PlantCode = entity.PlantCode;
                childDto.AccountingVoucherCode = entity.AccountingVoucherCode;
                childDto.VoucherCurrencyCode = entity.VoucherCurrencyCode;
                childDto.BaseCurrencyCode = entity.BaseCurrencyCode;
                var lineKey = $"{entity.CompanyCode}|{entity.Id}|{childDto.LineNumber}";
                if (!seenLineKeys.Add(lineKey))
                {
                    throw new TaktBusinessException("会计凭证明细第{i + 1}项与本次提交的其他项重复（CompanyCode、AccountingVoucherHeaderId、LineNumber）");
                }
                if (childDto.AccountingVoucherLineId > 0)
                {
                    if (!existingById.TryGetValue(childDto.AccountingVoucherLineId, out var target))
                    {
                        throw new TaktBusinessException("会计凭证明细不存在（AccountingVoucherLineId={childDto.AccountingVoucherLineId}）");
                    }
                    if (target.AccountingVoucherHeaderId != entity.Id)
                    {
                        throw new TaktBusinessException("会计凭证明细不属于当前主表（AccountingVoucherLineId={childDto.AccountingVoucherLineId}）");
                    }
                    submittedIds.Add(childDto.AccountingVoucherLineId);
                    var isUniqueUpdate_ix_accounting_voucher_line_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _accountingVoucherLineRepository,
                        x => x.AccountingVoucherHeaderId == x.AccountingVoucherHeaderId
                && x.LineNumber == x.LineNumber,
                        childDto.AccountingVoucherLineId);
                    if (!isUniqueUpdate_ix_accounting_voucher_line_line_unique)
                    {
                        throw new TaktBusinessException("会计凭证明细的AccountingVoucherHeaderId、LineNumber已存在");
                    }
                    childDto.Adapt(target);
                    target.Id = childDto.AccountingVoucherLineId;
                    target.AccountingVoucherHeaderId = entity.Id;
                    target.IsObsolete = 0;
                    await _accountingVoucherLineRepository.UpdateAsync(target);
                }
                else
                {
                    var isUniqueCreate_ix_accounting_voucher_line_line_unique = await _uniqueValidator.IsUniqueAsync(
                        _accountingVoucherLineRepository,
                        x => x.AccountingVoucherHeaderId == x.AccountingVoucherHeaderId
                && x.LineNumber == x.LineNumber);
                    if (!isUniqueCreate_ix_accounting_voucher_line_line_unique)
                    {
                        throw new TaktBusinessException("会计凭证明细的AccountingVoucherHeaderId、LineNumber已存在");
                    }
                    var child = childDto.Adapt<TaktAccountingVoucherLine>();
                    child.Id = 0;
                    child.AccountingVoucherHeaderId = entity.Id;
                    child.IsObsolete = 0;
                    toCreate.Add(child);
                }
            }
            var toObsolete = existingList.Where(x => !submittedIds.Contains(x.Id) && x.IsObsolete == 0).ToList();
            foreach (var removed in toObsolete)
            {
                removed.IsObsolete = 1;
                await _accountingVoucherLineRepository.UpdateAsync(removed);
            }
            if (toCreate.Count > 0)
            {
                var needLine = toCreate.Where(c => c.LineNumber <= 0).ToList();
                if (needLine.Count > 0)
                {
                    var businessCode = !string.IsNullOrWhiteSpace(entity.AccountingVoucherCode) ? entity.AccountingVoucherCode : entity.Id.ToString();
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
                await _accountingVoucherLineRepository.CreateRangeAsync(toCreate);
            }
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建会计凭证查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktAccountingVoucherHeader, bool>> QueryExpression(TaktAccountingVoucherHeaderQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktAccountingVoucherHeader>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.AccountingVoucherCode != null && x.AccountingVoucherCode.Contains(keywords))
                || (x.AccountingVoucherType != null && x.AccountingVoucherType.Contains(keywords))
                || (x.ControllingAreaCode != null && x.ControllingAreaCode.Contains(keywords))
                || (x.PeriodCode != null && x.PeriodCode.Contains(keywords))
                || (x.VoucherCurrencyCode != null && x.VoucherCurrencyCode.Contains(keywords))
                || (x.ExchangeRateType != null && x.ExchangeRateType.Contains(keywords))
                || (x.ReferenceCode != null && x.ReferenceCode.Contains(keywords))
                || (x.HeaderText != null && x.HeaderText.Contains(keywords))
                || (x.BaseCurrencyCode != null && x.BaseCurrencyCode.Contains(keywords))
                || (x.ReversalReason != null && x.ReversalReason.Contains(keywords))
                || (x.ReversalIndicator != null && x.ReversalIndicator.Contains(keywords))
                || (x.ReversalAbout != null && x.ReversalAbout.Contains(keywords))
                || (x.ReferenceTransaction != null && x.ReferenceTransaction.Contains(keywords))
                || (x.FieldReferenceKey != null && x.FieldReferenceKey.Contains(keywords))
                || (x.TransactionCode != null && x.TransactionCode.Contains(keywords))
                || (x.PostedBy != null && x.PostedBy.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.AccountingVoucherCode))
        {
            var accountingVoucherCode = queryDto.AccountingVoucherCode;
            exp = exp.And(x => x.AccountingVoucherCode != null && x.AccountingVoucherCode.Contains(accountingVoucherCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AccountingVoucherType))
        {
            var accountingVoucherType = queryDto.AccountingVoucherType;
            exp = exp.And(x => x.AccountingVoucherType != null && x.AccountingVoucherType.Contains(accountingVoucherType));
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

        if (queryDto?.ExchangeRate.HasValue == true)
        {
            var exchangeRate = queryDto.ExchangeRate.Value;
            exp = exp.And(x => x.ExchangeRate == exchangeRate);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ExchangeRateType))
        {
            var exchangeRateType = queryDto.ExchangeRateType;
            exp = exp.And(x => x.ExchangeRateType != null && x.ExchangeRateType.Contains(exchangeRateType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ReferenceCode))
        {
            var referenceCode = queryDto.ReferenceCode;
            exp = exp.And(x => x.ReferenceCode != null && x.ReferenceCode.Contains(referenceCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.HeaderText))
        {
            var headerText = queryDto.HeaderText;
            exp = exp.And(x => x.HeaderText != null && x.HeaderText.Contains(headerText));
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

        if (queryDto?.IsCalculateTax.HasValue == true)
        {
            var isCalculateTax = queryDto.IsCalculateTax.Value;
            exp = exp.And(x => x.IsCalculateTax == isCalculateTax);
        }

        if (queryDto?.IsTaxDetailChanged.HasValue == true)
        {
            var isTaxDetailChanged = queryDto.IsTaxDetailChanged.Value;
            exp = exp.And(x => x.IsTaxDetailChanged == isTaxDetailChanged);
        }

        if (queryDto?.IsReversal.HasValue == true)
        {
            var isReversal = queryDto.IsReversal.Value;
            exp = exp.And(x => x.IsReversal == isReversal);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ReversalReason))
        {
            var reversalReason = queryDto.ReversalReason;
            exp = exp.And(x => x.ReversalReason != null && x.ReversalReason.Contains(reversalReason));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ReversalIndicator))
        {
            var reversalIndicator = queryDto.ReversalIndicator;
            exp = exp.And(x => x.ReversalIndicator != null && x.ReversalIndicator.Contains(reversalIndicator));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ReversalAbout))
        {
            var reversalAbout = queryDto.ReversalAbout;
            exp = exp.And(x => x.ReversalAbout != null && x.ReversalAbout.Contains(reversalAbout));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ReferenceTransaction))
        {
            var referenceTransaction = queryDto.ReferenceTransaction;
            exp = exp.And(x => x.ReferenceTransaction != null && x.ReferenceTransaction.Contains(referenceTransaction));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.FieldReferenceKey))
        {
            var fieldReferenceKey = queryDto.FieldReferenceKey;
            exp = exp.And(x => x.FieldReferenceKey != null && x.FieldReferenceKey.Contains(fieldReferenceKey));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TransactionCode))
        {
            var transactionCode = queryDto.TransactionCode;
            exp = exp.And(x => x.TransactionCode != null && x.TransactionCode.Contains(transactionCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PostedBy))
        {
            var postedBy = queryDto.PostedBy;
            exp = exp.And(x => x.PostedBy != null && x.PostedBy.Contains(postedBy));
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
    private static bool HasAnyListQueryFilter(TaktAccountingVoucherHeaderQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.AccountingVoucherCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AccountingVoucherType))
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
        if (queryDto.VoucherAmount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.VoucherCurrencyCode))
        {
            return true;
        }
        if (queryDto.ExchangeRate.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ExchangeRateType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ReferenceCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.HeaderText))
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
        if (queryDto.IsCalculateTax.HasValue)
        {
            return true;
        }
        if (queryDto.IsTaxDetailChanged.HasValue)
        {
            return true;
        }
        if (queryDto.IsReversal.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ReversalReason))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ReversalIndicator))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ReversalAbout))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ReferenceTransaction))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.FieldReferenceKey))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TransactionCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PostedBy))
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
