// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Financial
// 文件名称：TaktProfitCenterVoucherService.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：利润中心凭证应用服务实现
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
/// 利润中心凭证应用服务
/// </summary>
public class TaktProfitCenterVoucherService : TaktServiceBase, ITaktProfitCenterVoucherService
{
    private readonly ITaktCompanyRepository<TaktProfitCenterVoucher> _profitCenterVoucherRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="profitCenterVoucherRepository">利润中心凭证仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktProfitCenterVoucherService(
        ITaktCompanyRepository<TaktProfitCenterVoucher> profitCenterVoucherRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _profitCenterVoucherRepository = profitCenterVoucherRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取利润中心凭证列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktProfitCenterVoucherDto>> GetProfitCenterVoucherListAsync(TaktProfitCenterVoucherQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktProfitCenterVoucherDto>.Create(
                new List<TaktProfitCenterVoucherDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _profitCenterVoucherRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktProfitCenterVoucherDto>.Create(
            data.Adapt<List<TaktProfitCenterVoucherDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取利润中心凭证
    /// </summary>
    /// <param name="id">利润中心凭证ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktProfitCenterVoucherDto?> GetProfitCenterVoucherByIdAsync(long id)
    {
        var entity = await _profitCenterVoucherRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktProfitCenterVoucherDto>();
    }

    /// <summary>
    /// 获取利润中心凭证选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetProfitCenterVoucherOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktProfitCenterVoucher>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.ProfitCenterVoucherCode != null && x.ProfitCenterVoucherCode.Contains(normalizedKeyword!))
                || (x.ProfitCenterVoucherName != null && x.ProfitCenterVoucherName.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _profitCenterVoucherRepository.GetListAsync(
            predicate,
            x => x.ProfitCenterVoucherName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.ProfitCenterVoucherCode,
            DictLabel = e.ProfitCenterVoucherName ?? e.ProfitCenterVoucherCode,
        }).ToList();
    }

    /// <summary>
    /// 创建利润中心凭证
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktProfitCenterVoucherDto> CreateProfitCenterVoucherAsync(TaktProfitCenterVoucherCreateDto dto)
    {
        var entity = dto.Adapt<TaktProfitCenterVoucher>();
        var isUnique_ix_profit_center_voucher_code_unique = await _uniqueValidator.IsUniqueAsync(
            _profitCenterVoucherRepository,
            x => x.PlantCode == entity.PlantCode
                && x.ProfitCenterVoucherCode == entity.ProfitCenterVoucherCode
                && x.LineNumber == entity.LineNumber);
        if (!isUnique_ix_profit_center_voucher_code_unique)
        {
            throw new TaktBusinessException("利润中心凭证的PlantCode、ProfitCenterVoucherCode、LineNumber已存在");
        }
        if (entity.LineNumber <= 0)
        {
            var maxLine = await _profitCenterVoucherRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
                x => x.LineNumber);
            var businessCode = entity.Id.ToString();
            entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
        }
        entity = await _profitCenterVoucherRepository.CreateAsync(entity);
        return await GetProfitCenterVoucherByIdAsync(entity.Id) ?? entity.Adapt<TaktProfitCenterVoucherDto>();
    }

    /// <summary>
    /// 更新利润中心凭证
    /// </summary>
    /// <param name="id">利润中心凭证ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktProfitCenterVoucherDto> UpdateProfitCenterVoucherAsync(long id, TaktProfitCenterVoucherUpdateDto dto)
    {
        var entity = await _profitCenterVoucherRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("利润中心凭证不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_profit_center_voucher_code_unique = await _uniqueValidator.IsUniqueAsync(
            _profitCenterVoucherRepository,
            x => x.PlantCode == entity.PlantCode
                && x.ProfitCenterVoucherCode == entity.ProfitCenterVoucherCode
                && x.LineNumber == entity.LineNumber,
            id);
        if (!isUnique_ix_profit_center_voucher_code_unique)
        {
            throw new TaktBusinessException("利润中心凭证的PlantCode、ProfitCenterVoucherCode、LineNumber已存在");
        }
        await _profitCenterVoucherRepository.UpdateAsync(entity);
        return await GetProfitCenterVoucherByIdAsync(id) ?? throw new TaktBusinessException("利润中心凭证不存在");
    }

    /// <summary>
    /// 删除利润中心凭证
    /// </summary>
    /// <param name="id">利润中心凭证ID</param>
    /// <returns>任务</returns>
    public async Task DeleteProfitCenterVoucherByIdAsync(long id)
    {
        var deleted = await _profitCenterVoucherRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("利润中心凭证不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除利润中心凭证
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteProfitCenterVoucherBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteProfitCenterVoucherByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetProfitCenterVoucherTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktProfitCenterVoucherTemplateDto>(
            sheetName ?? "ProfitCenterVoucherTpl",
            fileName ?? "利润中心凭证导入模板.xlsx");
    }

    /// <summary>
    /// 导入利润中心凭证
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportProfitCenterVoucherAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktProfitCenterVoucherImportDto>(fileStream, sheetName ?? "ProfitCenterVoucherTpl");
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
                var entity = rows[i].Adapt<TaktProfitCenterVoucher>();
                var importKey = $"{entity.PlantCode}|{entity.ProfitCenterVoucherCode}|{entity.LineNumber}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PlantCode、ProfitCenterVoucherCode、LineNumber）");
                }
                var isUnique_ix_profit_center_voucher_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _profitCenterVoucherRepository,
                    x => x.PlantCode == entity.PlantCode
                        && x.ProfitCenterVoucherCode == entity.ProfitCenterVoucherCode
                        && x.LineNumber == entity.LineNumber);
                if (!isUnique_ix_profit_center_voucher_code_unique)
                {
                    throw new TaktBusinessException("利润中心凭证的PlantCode、ProfitCenterVoucherCode、LineNumber已存在");
                }
                if (entity.LineNumber <= 0)
                {
                    var maxLine = await _profitCenterVoucherRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
                        x => x.LineNumber);
                    var businessCode = entity.Id.ToString();
                    entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
                }
                await _profitCenterVoucherRepository.CreateAsync(entity);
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
    /// 导出利润中心凭证
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportProfitCenterVoucherAsync(TaktProfitCenterVoucherQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktProfitCenterVoucherQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktProfitCenterVoucherExportDto>(),
                sheetName ?? "ProfitCenterVoucher",
                fileName ?? "利润中心凭证导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _profitCenterVoucherRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktProfitCenterVoucherExportDto>(),
                sheetName ?? "ProfitCenterVoucher",
                fileName ?? "利润中心凭证导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktProfitCenterVoucherExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "ProfitCenterVoucher",
            fileName ?? "利润中心凭证导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建利润中心凭证查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktProfitCenterVoucher, bool>> QueryExpression(TaktProfitCenterVoucherQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktProfitCenterVoucher>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.PeriodCode != null && x.PeriodCode.Contains(keywords))
                || (x.ProfitCenterVoucherCode != null && x.ProfitCenterVoucherCode.Contains(keywords))
                || (x.CustomerCode != null && x.CustomerCode.Contains(keywords))
                || (x.CustomerName1 != null && x.CustomerName1.Contains(keywords))
                || (x.SupplierCode != null && x.SupplierCode.Contains(keywords))
                || (x.SupplierName1 != null && x.SupplierName1.Contains(keywords))
                || (x.ProfitCenterCode != null && x.ProfitCenterCode.Contains(keywords))
                || (x.ProfitCenterName != null && x.ProfitCenterName.Contains(keywords))
                || (x.ModelCode != null && x.ModelCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.MaterialDescription != null && x.MaterialDescription.Contains(keywords))
                || (x.BaseUnit != null && x.BaseUnit.Contains(keywords))
                || (x.TransactionCurrencyCode != null && x.TransactionCurrencyCode.Contains(keywords))
                || (x.ReferenceVoucherCode != null && x.ReferenceVoucherCode.Contains(keywords))
                || (x.DebitCreditIndicator != null && x.DebitCreditIndicator.Contains(keywords))
                || (x.AccountTitleCode != null && x.AccountTitleCode.Contains(keywords))
                || (x.AccountTitleName != null && x.AccountTitleName.Contains(keywords))
                || (x.ProfitCenterVoucherType != null && x.ProfitCenterVoucherType.Contains(keywords))
                || (x.ProfitCenterVoucherName != null && x.ProfitCenterVoucherName.Contains(keywords))
                || (x.ProdOrderType != null && x.ProdOrderType.Contains(keywords))
                || (x.ProdOrderCode != null && x.ProdOrderCode.Contains(keywords))
                || (x.MaterialType != null && x.MaterialType.Contains(keywords))
                || (x.MovementType != null && x.MovementType.Contains(keywords))
                || (x.PurchaseOrderCode != null && x.PurchaseOrderCode.Contains(keywords))
                || (x.SalesOrderCode != null && x.SalesOrderCode.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.PeriodCode))
        {
            var periodCode = queryDto.PeriodCode;
            exp = exp.And(x => x.PeriodCode != null && x.PeriodCode.Contains(periodCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ProfitCenterVoucherCode))
        {
            var profitCenterVoucherCode = queryDto.ProfitCenterVoucherCode;
            exp = exp.And(x => x.ProfitCenterVoucherCode != null && x.ProfitCenterVoucherCode.Contains(profitCenterVoucherCode));
        }

        if (queryDto?.LineNumber.HasValue == true)
        {
            var lineNumber = queryDto.LineNumber.Value;
            exp = exp.And(x => x.LineNumber == lineNumber);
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ProfitCenterCode))
        {
            var profitCenterCode = queryDto.ProfitCenterCode;
            exp = exp.And(x => x.ProfitCenterCode != null && x.ProfitCenterCode.Contains(profitCenterCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ProfitCenterName))
        {
            var profitCenterName = queryDto.ProfitCenterName;
            exp = exp.And(x => x.ProfitCenterName != null && x.ProfitCenterName.Contains(profitCenterName));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ModelCode))
        {
            var modelCode = queryDto.ModelCode;
            exp = exp.And(x => x.ModelCode != null && x.ModelCode.Contains(modelCode));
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

        if (queryDto?.TransactionQuantity.HasValue == true)
        {
            var transactionQuantity = queryDto.TransactionQuantity.Value;
            exp = exp.And(x => x.TransactionQuantity == transactionQuantity);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.BaseUnit))
        {
            var baseUnit = queryDto.BaseUnit;
            exp = exp.And(x => x.BaseUnit != null && x.BaseUnit.Contains(baseUnit));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TransactionCurrencyCode))
        {
            var transactionCurrencyCode = queryDto.TransactionCurrencyCode;
            exp = exp.And(x => x.TransactionCurrencyCode != null && x.TransactionCurrencyCode.Contains(transactionCurrencyCode));
        }

        if (queryDto?.TransactionAmount.HasValue == true)
        {
            var transactionAmount = queryDto.TransactionAmount.Value;
            exp = exp.And(x => x.TransactionAmount == transactionAmount);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ReferenceVoucherCode))
        {
            var referenceVoucherCode = queryDto.ReferenceVoucherCode;
            exp = exp.And(x => x.ReferenceVoucherCode != null && x.ReferenceVoucherCode.Contains(referenceVoucherCode));
        }

        if (queryDto?.ReferenceLineNumber.HasValue == true)
        {
            var referenceLineNumber = queryDto.ReferenceLineNumber.Value;
            exp = exp.And(x => x.ReferenceLineNumber == referenceLineNumber);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DebitCreditIndicator))
        {
            var debitCreditIndicator = queryDto.DebitCreditIndicator;
            exp = exp.And(x => x.DebitCreditIndicator != null && x.DebitCreditIndicator.Contains(debitCreditIndicator));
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ProfitCenterVoucherType))
        {
            var profitCenterVoucherType = queryDto.ProfitCenterVoucherType;
            exp = exp.And(x => x.ProfitCenterVoucherType != null && x.ProfitCenterVoucherType.Contains(profitCenterVoucherType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ProfitCenterVoucherName))
        {
            var profitCenterVoucherName = queryDto.ProfitCenterVoucherName;
            exp = exp.And(x => x.ProfitCenterVoucherName != null && x.ProfitCenterVoucherName.Contains(profitCenterVoucherName));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ProdOrderType))
        {
            var prodOrderType = queryDto.ProdOrderType;
            exp = exp.And(x => x.ProdOrderType != null && x.ProdOrderType.Contains(prodOrderType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ProdOrderCode))
        {
            var prodOrderCode = queryDto.ProdOrderCode;
            exp = exp.And(x => x.ProdOrderCode != null && x.ProdOrderCode.Contains(prodOrderCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialType))
        {
            var materialType = queryDto.MaterialType;
            exp = exp.And(x => x.MaterialType != null && x.MaterialType.Contains(materialType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MovementType))
        {
            var movementType = queryDto.MovementType;
            exp = exp.And(x => x.MovementType != null && x.MovementType.Contains(movementType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchaseOrderCode))
        {
            var purchaseOrderCode = queryDto.PurchaseOrderCode;
            exp = exp.And(x => x.PurchaseOrderCode != null && x.PurchaseOrderCode.Contains(purchaseOrderCode));
        }

        if (queryDto?.PurchaseOrderLineNumber.HasValue == true)
        {
            var purchaseOrderLineNumber = queryDto.PurchaseOrderLineNumber.Value;
            exp = exp.And(x => x.PurchaseOrderLineNumber == purchaseOrderLineNumber);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SalesOrderCode))
        {
            var salesOrderCode = queryDto.SalesOrderCode;
            exp = exp.And(x => x.SalesOrderCode != null && x.SalesOrderCode.Contains(salesOrderCode));
        }

        if (queryDto?.SalesOrderLineNumber.HasValue == true)
        {
            var salesOrderLineNumber = queryDto.SalesOrderLineNumber.Value;
            exp = exp.And(x => x.SalesOrderLineNumber == salesOrderLineNumber);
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
    private static bool HasAnyListQueryFilter(TaktProfitCenterVoucherQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.PeriodCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProfitCenterVoucherCode))
        {
            return true;
        }
        if (queryDto.LineNumber.HasValue)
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
        if (!string.IsNullOrWhiteSpace(queryDto.SupplierCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SupplierName1))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProfitCenterCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProfitCenterName))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ModelCode))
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
        if (queryDto.TransactionQuantity.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.BaseUnit))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TransactionCurrencyCode))
        {
            return true;
        }
        if (queryDto.TransactionAmount.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ReferenceVoucherCode))
        {
            return true;
        }
        if (queryDto.ReferenceLineNumber.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DebitCreditIndicator))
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
        if (!string.IsNullOrWhiteSpace(queryDto.ProfitCenterVoucherType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProfitCenterVoucherName))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProdOrderType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProdOrderCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MovementType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PurchaseOrderCode))
        {
            return true;
        }
        if (queryDto.PurchaseOrderLineNumber.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SalesOrderCode))
        {
            return true;
        }
        if (queryDto.SalesOrderLineNumber.HasValue)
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
