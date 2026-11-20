// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Procurement
// 文件名称：TaktVendorService.cs
// 创建时间：2026-10-14
// 创建人：Takt365(Cursor AI)
// 功能描述：经销商信息应用服务实现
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
/// 经销商信息应用服务
/// </summary>
public class TaktVendorService : TaktServiceBase, ITaktVendorService
{
    private readonly ITaktCompanyRepository<TaktVendor> _vendorRepository;
    private readonly ITaktSortOrderGenerator _sortOrderGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;
    private readonly ITaktNumberingGenerator _numberingGenerator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="vendorRepository">经销商信息仓储</param>
    /// <param name="sortOrderGenerator">排序号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="numberingGenerator">业务编码生成器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktVendorService(
        ITaktCompanyRepository<TaktVendor> vendorRepository,
        ITaktSortOrderGenerator sortOrderGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktNumberingGenerator numberingGenerator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _vendorRepository = vendorRepository;
        _sortOrderGenerator = sortOrderGenerator;
        _uniqueValidator = uniqueValidator;
        _numberingGenerator = numberingGenerator;
    }

    /// <summary>
    /// 获取经销商信息列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktVendorDto>> GetVendorListAsync(TaktVendorQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktVendorDto>.Create(
                new List<TaktVendorDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _vendorRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktVendorDto>.Create(
            data.Adapt<List<TaktVendorDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取经销商信息
    /// </summary>
    /// <param name="id">经销商信息ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktVendorDto?> GetVendorByIdAsync(long id)
    {
        var entity = await _vendorRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktVendorDto>();
    }

    /// <summary>
    /// 获取经销商信息选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetVendorOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _vendorRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.VendorStatus == 1,
            x => x.VendorShortName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.VendorCode,
            DictLabel = e.VendorShortName ?? e.VendorCode,
        }).ToList();
    }

    /// <summary>
    /// 创建经销商信息
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktVendorDto> CreateVendorAsync(TaktVendorCreateDto dto)
    {
        var entity = dto.Adapt<TaktVendor>();
        var ruleCode = ResolveVendorNumberingRuleCode(entity.AccountGroup);
        var existingRows = await _vendorRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode);
        var generated = await _numberingGenerator.GenerateNextAsync(
            ruleCode,
            existingRows.Select(x => (string?)x.VendorCode).ToList());
        if (string.IsNullOrWhiteSpace(generated.BusinessCode))
        {
            throw new TaktBusinessException("经销商编码生成失败");
        }
        entity.VendorCode = generated.BusinessCode;
        var isUnique_ix_takt_logistics_procurement_vendor_vendor_code_unique = await _uniqueValidator.IsUniqueAsync(
            _vendorRepository,
            x => x.PurchasingOrganization == entity.PurchasingOrganization
                && x.VendorCode == entity.VendorCode);
        if (!isUnique_ix_takt_logistics_procurement_vendor_vendor_code_unique)
        {
            throw new TaktBusinessException("经销商信息的PurchasingOrganization、VendorCode已存在");
        }
        if (entity.SortOrder <= 0)
        {
            var maxSort = await _vendorRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
                x => x.SortOrder);
            entity.SortOrder = _sortOrderGenerator.GenerateNext(maxSort);
        }
        entity = await _vendorRepository.CreateAsync(entity);
        return await GetVendorByIdAsync(entity.Id) ?? entity.Adapt<TaktVendorDto>();
    }

    /// <summary>
    /// 更新经销商信息
    /// </summary>
    /// <param name="id">经销商信息ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktVendorDto> UpdateVendorAsync(long id, TaktVendorUpdateDto dto)
    {
        var entity = await _vendorRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("经销商信息不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_procurement_vendor_vendor_code_unique = await _uniqueValidator.IsUniqueAsync(
            _vendorRepository,
            x => x.PurchasingOrganization == entity.PurchasingOrganization
                && x.VendorCode == entity.VendorCode,
            id);
        if (!isUnique_ix_takt_logistics_procurement_vendor_vendor_code_unique)
        {
            throw new TaktBusinessException("经销商信息的PurchasingOrganization、VendorCode已存在");
        }
        await _vendorRepository.UpdateAsync(entity);
        return await GetVendorByIdAsync(id) ?? throw new TaktBusinessException("经销商信息不存在");
    }

    /// <summary>
    /// 删除经销商信息
    /// </summary>
    /// <param name="id">经销商信息ID</param>
    /// <returns>任务</returns>
    public async Task DeleteVendorByIdAsync(long id)
    {
        var deleted = await _vendorRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("经销商信息不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除经销商信息
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteVendorBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteVendorByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新经销商信息状态
    /// </summary>
    /// <param name="dto">状态DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktVendorDto> UpdateVendorStatusAsync(TaktVendorStatusDto dto)
    {
        var entity = await _vendorRepository.GetByIdAsync(dto.VendorId);
        if (entity == null)
        {
            throw new TaktBusinessException("经销商信息不存在");
        }
        entity.VendorStatus = dto.VendorStatus;
        await _vendorRepository.UpdateAsync(entity);
        return await GetVendorByIdAsync(dto.VendorId) ?? throw new TaktBusinessException("经销商信息不存在");
    }

    /// <summary>
    /// 更新经销商信息排序
    /// </summary>
    /// <param name="dto">排序DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktVendorDto> UpdateVendorSortAsync(TaktVendorSortDto dto)
    {
        var entity = await _vendorRepository.GetByIdAsync(dto.VendorId);
        if (entity == null)
        {
            throw new TaktBusinessException("经销商信息不存在");
        }
        entity.SortOrder = dto.SortOrder;
        await _vendorRepository.UpdateAsync(entity);
        return await GetVendorByIdAsync(dto.VendorId) ?? throw new TaktBusinessException("经销商信息不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetVendorTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktVendorTemplateDto>(
            sheetName ?? "经销商信息导入模板",
            fileName ?? "经销商信息导入模板.xlsx");
    }

    /// <summary>
    /// 导入经销商信息
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportVendorAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktVendorImportDto>(fileStream, sheetName ?? "经销商信息导入模板");
        if (rows == null || rows.Count == 0)
        {
            errors.Add("Excel文件中没有数据");
            return (0, 0, errors);
        }
        var importSeenKeys = new HashSet<string>(StringComparer.Ordinal);
        var importSortMax = await _vendorRepository.GetMaxIntAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
            x => x.SortOrder);
        for (var i = 0; i < rows.Count; i++)
        {
            try
            {
                var entity = rows[i].Adapt<TaktVendor>();
                var importKey = $"{entity.PurchasingOrganization}|{entity.VendorCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（PurchasingOrganization、VendorCode）");
                }
                var isUnique_ix_takt_logistics_procurement_vendor_vendor_code_unique = await _uniqueValidator.IsUniqueAsync(
                    _vendorRepository,
                    x => x.PurchasingOrganization == entity.PurchasingOrganization
                        && x.VendorCode == entity.VendorCode);
                if (!isUnique_ix_takt_logistics_procurement_vendor_vendor_code_unique)
                {
                    throw new TaktBusinessException("经销商信息的PurchasingOrganization、VendorCode已存在");
                }
                if (entity.SortOrder <= 0)
                {
                    entity.SortOrder = _sortOrderGenerator.GenerateNext(importSortMax);
                    importSortMax = entity.SortOrder;
                }
                await _vendorRepository.CreateAsync(entity);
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
    /// 导出经销商信息
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportVendorAsync(TaktVendorQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktVendorQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktVendorExportDto>(),
                sheetName ?? "经销商信息数据",
                fileName ?? "经销商信息导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _vendorRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktVendorExportDto>(),
                sheetName ?? "经销商信息数据",
                fileName ?? "经销商信息导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktVendorExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "经销商信息数据",
            fileName ?? "经销商信息导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建经销商信息查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktVendor, bool>> QueryExpression(TaktVendorQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktVendor>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.VendorCode != null && x.VendorCode.Contains(keywords))
                || (x.AccountGroup != null && x.AccountGroup.Contains(keywords))
                || (x.VendorName1 != null && x.VendorName1.Contains(keywords))
                || (x.VendorName2 != null && x.VendorName2.Contains(keywords))
                || (x.VendorName3 != null && x.VendorName3.Contains(keywords))
                || (x.VendorName4 != null && x.VendorName4.Contains(keywords))
                || (x.VendorShortName != null && x.VendorShortName.Contains(keywords))
                || (x.CountryCode != null && x.CountryCode.Contains(keywords))
                || (x.RegionCode != null && x.RegionCode.Contains(keywords))
                || (x.CityCode != null && x.CityCode.Contains(keywords))
                || (x.Addr1 != null && x.Addr1.Contains(keywords))
                || (x.Addr2 != null && x.Addr2.Contains(keywords))
                || (x.PostalCode != null && x.PostalCode.Contains(keywords))
                || (x.Phone1 != null && x.Phone1.Contains(keywords))
                || (x.Phone2 != null && x.Phone2.Contains(keywords))
                || (x.FaxNumber != null && x.FaxNumber.Contains(keywords))
                || (x.CustomerCode != null && x.CustomerCode.Contains(keywords))
                || (x.TradingPartner != null && x.TradingPartner.Contains(keywords))
                || (x.AuthorizationGroup != null && x.AuthorizationGroup.Contains(keywords))
                || (x.GroupKey != null && x.GroupKey.Contains(keywords))
                || (x.EnterpriseNature != null && x.EnterpriseNature.Contains(keywords))
                || (x.IndustryAttribute != null && x.IndustryAttribute.Contains(keywords))
                || (x.CreditInfoNumber != null && x.CreditInfoNumber.Contains(keywords))
                || (x.BankCountryCode != null && x.BankCountryCode.Contains(keywords))
                || (x.BankCode != null && x.BankCode.Contains(keywords))
                || (x.BankAccount != null && x.BankAccount.Contains(keywords))
                || (x.AccountHolder != null && x.AccountHolder.Contains(keywords))
                || (x.BankChargeBearerCode != null && x.BankChargeBearerCode.Contains(keywords))
                || (x.ReconciliationAccount != null && x.ReconciliationAccount.Contains(keywords))
                || (x.HeadOfficeAccountCode != null && x.HeadOfficeAccountCode.Contains(keywords))
                || (x.PlanningGroup != null && x.PlanningGroup.Contains(keywords))
                || (x.PaymentTerms != null && x.PaymentTerms.Contains(keywords))
                || (x.HouseBank != null && x.HouseBank.Contains(keywords))
                || (x.AccountingClerk != null && x.AccountingClerk.Contains(keywords))
                || (x.OurAccountAtVendor != null && x.OurAccountAtVendor.Contains(keywords))
                || (x.ContactPerson != null && x.ContactPerson.Contains(keywords))
                || (x.ContactPhone != null && x.ContactPhone.Contains(keywords))
                || (x.ContactEmail != null && x.ContactEmail.Contains(keywords))
                || (x.WithholdingTaxCountry != null && x.WithholdingTaxCountry.Contains(keywords))
                || (x.WithholdingTaxType != null && x.WithholdingTaxType.Contains(keywords))
                || (x.WithholdingTaxCode != null && x.WithholdingTaxCode.Contains(keywords))
                || (x.PurchasingOrganization != null && x.PurchasingOrganization.Contains(keywords))
                || (x.OrderCurrencyCode != null && x.OrderCurrencyCode.Contains(keywords))
                || (x.Incoterms1 != null && x.Incoterms1.Contains(keywords))
                || (x.Incoterms2 != null && x.Incoterms2.Contains(keywords))
                || (x.PurchaseGroup != null && x.PurchaseGroup.Contains(keywords))
                || (x.TaxNumber1 != null && x.TaxNumber1.Contains(keywords))
                || (x.TaxNumber2 != null && x.TaxNumber2.Contains(keywords))
                || (x.TaxNumber3 != null && x.TaxNumber3.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.VendorCode))
        {
            var vendorCode = queryDto.VendorCode;
            exp = exp.And(x => x.VendorCode != null && x.VendorCode.Contains(vendorCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AccountGroup))
        {
            var accountGroup = queryDto.AccountGroup;
            exp = exp.And(x => x.AccountGroup != null && x.AccountGroup.Contains(accountGroup));
        }

        if (queryDto?.VendorTitle.HasValue == true)
        {
            var vendorTitle = queryDto.VendorTitle.Value;
            exp = exp.And(x => x.VendorTitle == vendorTitle);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.VendorName1))
        {
            var vendorName1 = queryDto.VendorName1;
            exp = exp.And(x => x.VendorName1 != null && x.VendorName1.Contains(vendorName1));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.VendorName2))
        {
            var vendorName2 = queryDto.VendorName2;
            exp = exp.And(x => x.VendorName2 != null && x.VendorName2.Contains(vendorName2));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.VendorName3))
        {
            var vendorName3 = queryDto.VendorName3;
            exp = exp.And(x => x.VendorName3 != null && x.VendorName3.Contains(vendorName3));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.VendorName4))
        {
            var vendorName4 = queryDto.VendorName4;
            exp = exp.And(x => x.VendorName4 != null && x.VendorName4.Contains(vendorName4));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.VendorShortName))
        {
            var vendorShortName = queryDto.VendorShortName;
            exp = exp.And(x => x.VendorShortName != null && x.VendorShortName.Contains(vendorShortName));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CountryCode))
        {
            var countryCode = queryDto.CountryCode;
            exp = exp.And(x => x.CountryCode != null && x.CountryCode.Contains(countryCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.RegionCode))
        {
            var regionCode = queryDto.RegionCode;
            exp = exp.And(x => x.RegionCode != null && x.RegionCode.Contains(regionCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CityCode))
        {
            var cityCode = queryDto.CityCode;
            exp = exp.And(x => x.CityCode != null && x.CityCode.Contains(cityCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Addr1))
        {
            var addr1 = queryDto.Addr1;
            exp = exp.And(x => x.Addr1 != null && x.Addr1.Contains(addr1));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Addr2))
        {
            var addr2 = queryDto.Addr2;
            exp = exp.And(x => x.Addr2 != null && x.Addr2.Contains(addr2));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PostalCode))
        {
            var postalCode = queryDto.PostalCode;
            exp = exp.And(x => x.PostalCode != null && x.PostalCode.Contains(postalCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Phone1))
        {
            var phone1 = queryDto.Phone1;
            exp = exp.And(x => x.Phone1 != null && x.Phone1.Contains(phone1));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Phone2))
        {
            var phone2 = queryDto.Phone2;
            exp = exp.And(x => x.Phone2 != null && x.Phone2.Contains(phone2));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.FaxNumber))
        {
            var faxNumber = queryDto.FaxNumber;
            exp = exp.And(x => x.FaxNumber != null && x.FaxNumber.Contains(faxNumber));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CustomerCode))
        {
            var customerCode = queryDto.CustomerCode;
            exp = exp.And(x => x.CustomerCode != null && x.CustomerCode.Contains(customerCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TradingPartner))
        {
            var tradingPartner = queryDto.TradingPartner;
            exp = exp.And(x => x.TradingPartner != null && x.TradingPartner.Contains(tradingPartner));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AuthorizationGroup))
        {
            var authorizationGroup = queryDto.AuthorizationGroup;
            exp = exp.And(x => x.AuthorizationGroup != null && x.AuthorizationGroup.Contains(authorizationGroup));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.GroupKey))
        {
            var groupKey = queryDto.GroupKey;
            exp = exp.And(x => x.GroupKey != null && x.GroupKey.Contains(groupKey));
        }

        if (queryDto?.VendorType.HasValue == true)
        {
            var vendorType = queryDto.VendorType.Value;
            exp = exp.And(x => x.VendorType == vendorType);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.EnterpriseNature))
        {
            var enterpriseNature = queryDto.EnterpriseNature;
            exp = exp.And(x => x.EnterpriseNature != null && x.EnterpriseNature.Contains(enterpriseNature));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.IndustryAttribute))
        {
            var industryAttribute = queryDto.IndustryAttribute;
            exp = exp.And(x => x.IndustryAttribute != null && x.IndustryAttribute.Contains(industryAttribute));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CreditInfoNumber))
        {
            var creditInfoNumber = queryDto.CreditInfoNumber;
            exp = exp.And(x => x.CreditInfoNumber != null && x.CreditInfoNumber.Contains(creditInfoNumber));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.BankCountryCode))
        {
            var bankCountryCode = queryDto.BankCountryCode;
            exp = exp.And(x => x.BankCountryCode != null && x.BankCountryCode.Contains(bankCountryCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.BankCode))
        {
            var bankCode = queryDto.BankCode;
            exp = exp.And(x => x.BankCode != null && x.BankCode.Contains(bankCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.BankAccount))
        {
            var bankAccount = queryDto.BankAccount;
            exp = exp.And(x => x.BankAccount != null && x.BankAccount.Contains(bankAccount));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AccountHolder))
        {
            var accountHolder = queryDto.AccountHolder;
            exp = exp.And(x => x.AccountHolder != null && x.AccountHolder.Contains(accountHolder));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.BankChargeBearerCode))
        {
            var bankChargeBearerCode = queryDto.BankChargeBearerCode;
            exp = exp.And(x => x.BankChargeBearerCode != null && x.BankChargeBearerCode.Contains(bankChargeBearerCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ReconciliationAccount))
        {
            var reconciliationAccount = queryDto.ReconciliationAccount;
            exp = exp.And(x => x.ReconciliationAccount != null && x.ReconciliationAccount.Contains(reconciliationAccount));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.HeadOfficeAccountCode))
        {
            var headOfficeAccountCode = queryDto.HeadOfficeAccountCode;
            exp = exp.And(x => x.HeadOfficeAccountCode != null && x.HeadOfficeAccountCode.Contains(headOfficeAccountCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PlanningGroup))
        {
            var planningGroup = queryDto.PlanningGroup;
            exp = exp.And(x => x.PlanningGroup != null && x.PlanningGroup.Contains(planningGroup));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PaymentTerms))
        {
            var paymentTerms = queryDto.PaymentTerms;
            exp = exp.And(x => x.PaymentTerms != null && x.PaymentTerms.Contains(paymentTerms));
        }

        if (queryDto?.DoubleInvoiceCheck.HasValue == true)
        {
            var doubleInvoiceCheck = queryDto.DoubleInvoiceCheck.Value;
            exp = exp.And(x => x.DoubleInvoiceCheck == doubleInvoiceCheck);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PaymentMethod))
        {
            var paymentMethod = queryDto.PaymentMethod;
            exp = exp.And(x => x.PaymentMethod == paymentMethod);
        }

        if (queryDto?.PaymentBlock.HasValue == true)
        {
            var paymentBlock = queryDto.PaymentBlock.Value;
            exp = exp.And(x => x.PaymentBlock == paymentBlock);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.HouseBank))
        {
            var houseBank = queryDto.HouseBank;
            exp = exp.And(x => x.HouseBank != null && x.HouseBank.Contains(houseBank));
        }

        if (queryDto?.ClearingWithCustomer.HasValue == true)
        {
            var clearingWithCustomer = queryDto.ClearingWithCustomer.Value;
            exp = exp.And(x => x.ClearingWithCustomer == clearingWithCustomer);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AccountingClerk))
        {
            var accountingClerk = queryDto.AccountingClerk;
            exp = exp.And(x => x.AccountingClerk != null && x.AccountingClerk.Contains(accountingClerk));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.OurAccountAtVendor))
        {
            var ourAccountAtVendor = queryDto.OurAccountAtVendor;
            exp = exp.And(x => x.OurAccountAtVendor != null && x.OurAccountAtVendor.Contains(ourAccountAtVendor));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ContactPerson))
        {
            var contactPerson = queryDto.ContactPerson;
            exp = exp.And(x => x.ContactPerson != null && x.ContactPerson.Contains(contactPerson));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ContactPhone))
        {
            var contactPhone = queryDto.ContactPhone;
            exp = exp.And(x => x.ContactPhone != null && x.ContactPhone.Contains(contactPhone));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ContactEmail))
        {
            var contactEmail = queryDto.ContactEmail;
            exp = exp.And(x => x.ContactEmail != null && x.ContactEmail.Contains(contactEmail));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.WithholdingTaxCountry))
        {
            var withholdingTaxCountry = queryDto.WithholdingTaxCountry;
            exp = exp.And(x => x.WithholdingTaxCountry != null && x.WithholdingTaxCountry.Contains(withholdingTaxCountry));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.WithholdingTaxType))
        {
            var withholdingTaxType = queryDto.WithholdingTaxType;
            exp = exp.And(x => x.WithholdingTaxType != null && x.WithholdingTaxType.Contains(withholdingTaxType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.WithholdingTaxCode))
        {
            var withholdingTaxCode = queryDto.WithholdingTaxCode;
            exp = exp.And(x => x.WithholdingTaxCode != null && x.WithholdingTaxCode.Contains(withholdingTaxCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchasingOrganization))
        {
            var purchasingOrganization = queryDto.PurchasingOrganization;
            exp = exp.And(x => x.PurchasingOrganization != null && x.PurchasingOrganization.Contains(purchasingOrganization));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.OrderCurrencyCode))
        {
            var orderCurrencyCode = queryDto.OrderCurrencyCode;
            exp = exp.And(x => x.OrderCurrencyCode != null && x.OrderCurrencyCode.Contains(orderCurrencyCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Incoterms1))
        {
            var incoterms1 = queryDto.Incoterms1;
            exp = exp.And(x => x.Incoterms1 != null && x.Incoterms1.Contains(incoterms1));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Incoterms2))
        {
            var incoterms2 = queryDto.Incoterms2;
            exp = exp.And(x => x.Incoterms2 != null && x.Incoterms2.Contains(incoterms2));
        }

        if (queryDto?.PricingDateControl.HasValue == true)
        {
            var pricingDateControl = queryDto.PricingDateControl.Value;
            exp = exp.And(x => x.PricingDateControl == pricingDateControl);
        }

        if (queryDto?.GrBasedInvoiceInspection.HasValue == true)
        {
            var grBasedInvoiceInspection = queryDto.GrBasedInvoiceInspection.Value;
            exp = exp.And(x => x.GrBasedInvoiceInspection == grBasedInvoiceInspection);
        }

        if (queryDto?.EvaluatedReceiptSettlement.HasValue == true)
        {
            var evaluatedReceiptSettlement = queryDto.EvaluatedReceiptSettlement.Value;
            exp = exp.And(x => x.EvaluatedReceiptSettlement == evaluatedReceiptSettlement);
        }

        if (queryDto?.ReturnErsFlag.HasValue == true)
        {
            var returnErsFlag = queryDto.ReturnErsFlag.Value;
            exp = exp.And(x => x.ReturnErsFlag == returnErsFlag);
        }

        if (queryDto?.AutomaticPurchaseOrder.HasValue == true)
        {
            var automaticPurchaseOrder = queryDto.AutomaticPurchaseOrder.Value;
            exp = exp.And(x => x.AutomaticPurchaseOrder == automaticPurchaseOrder);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchaseGroup))
        {
            var purchaseGroup = queryDto.PurchaseGroup;
            exp = exp.And(x => x.PurchaseGroup != null && x.PurchaseGroup.Contains(purchaseGroup));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TaxNumber1))
        {
            var taxNumber1 = queryDto.TaxNumber1;
            exp = exp.And(x => x.TaxNumber1 != null && x.TaxNumber1.Contains(taxNumber1));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TaxNumber2))
        {
            var taxNumber2 = queryDto.TaxNumber2;
            exp = exp.And(x => x.TaxNumber2 != null && x.TaxNumber2.Contains(taxNumber2));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TaxNumber3))
        {
            var taxNumber3 = queryDto.TaxNumber3;
            exp = exp.And(x => x.TaxNumber3 != null && x.TaxNumber3.Contains(taxNumber3));
        }

        if (queryDto?.CreditLevel.HasValue == true)
        {
            var creditLevel = queryDto.CreditLevel.Value;
            exp = exp.And(x => x.CreditLevel == creditLevel);
        }

        if (queryDto?.VendorLevel.HasValue == true)
        {
            var vendorLevel = queryDto.VendorLevel.Value;
            exp = exp.And(x => x.VendorLevel == vendorLevel);
        }

        if (queryDto?.SortOrder.HasValue == true)
        {
            var sortOrder = queryDto.SortOrder.Value;
            exp = exp.And(x => x.SortOrder == sortOrder);
        }

        if (queryDto?.VendorStatus.HasValue == true)
        {
            var vendorStatus = queryDto.VendorStatus.Value;
            exp = exp.And(x => x.VendorStatus == vendorStatus);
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
    private static bool HasAnyListQueryFilter(TaktVendorQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.VendorCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AccountGroup))
        {
            return true;
        }
        if (queryDto.VendorTitle.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.VendorName1))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.VendorName2))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.VendorName3))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.VendorName4))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.VendorShortName))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CountryCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.RegionCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CityCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Addr1))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Addr2))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PostalCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Phone1))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Phone2))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.FaxNumber))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CustomerCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TradingPartner))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AuthorizationGroup))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.GroupKey))
        {
            return true;
        }
        if (queryDto.VendorType.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.EnterpriseNature))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.IndustryAttribute))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CreditInfoNumber))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.BankCountryCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.BankCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.BankAccount))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AccountHolder))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.BankChargeBearerCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ReconciliationAccount))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.HeadOfficeAccountCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PlanningGroup))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PaymentTerms))
        {
            return true;
        }
        if (queryDto.DoubleInvoiceCheck.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PaymentMethod))
        {
            return true;
        }
        if (queryDto.PaymentBlock.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.HouseBank))
        {
            return true;
        }
        if (queryDto.ClearingWithCustomer.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AccountingClerk))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.OurAccountAtVendor))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ContactPerson))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ContactPhone))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ContactEmail))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.WithholdingTaxCountry))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.WithholdingTaxType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.WithholdingTaxCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PurchasingOrganization))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.OrderCurrencyCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Incoterms1))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Incoterms2))
        {
            return true;
        }
        if (queryDto.PricingDateControl.HasValue)
        {
            return true;
        }
        if (queryDto.GrBasedInvoiceInspection.HasValue)
        {
            return true;
        }
        if (queryDto.EvaluatedReceiptSettlement.HasValue)
        {
            return true;
        }
        if (queryDto.ReturnErsFlag.HasValue)
        {
            return true;
        }
        if (queryDto.AutomaticPurchaseOrder.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PurchaseGroup))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TaxNumber1))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TaxNumber2))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TaxNumber3))
        {
            return true;
        }
        if (queryDto.CreditLevel.HasValue)
        {
            return true;
        }
        if (queryDto.VendorLevel.HasValue)
        {
            return true;
        }
        if (queryDto.SortOrder.HasValue)
        {
            return true;
        }
        if (queryDto.VendorStatus.HasValue)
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

    /// <summary>
    /// 按账户组解析经销商编码规则。
    /// </summary>
    /// <param name="accountGroup">账户组</param>
    /// <returns>编码规则码</returns>
    private static string ResolveVendorNumberingRuleCode(string? accountGroup)
    {
        return accountGroup?.Trim() switch
        {
            "V10" => "LG-VND-V10",
            "V20" => "LG-VND-V20",
            "V30" => "LG-VND-V30",
            "V40" => "LG-VND-V40",
            "V50" => "LG-VND-V50",
            "V60" => "LG-VND-V60",
            _ => throw new TaktBusinessException("账户组无法生成经销商编码"),
        };
    }
}
