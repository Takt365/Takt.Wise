// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Procurement
// 文件名称：TaktSourceOfSupplyService.cs
// 创建时间：2026-11-12
// 创建人：Takt365(Cursor AI)
// 功能描述：货源清单应用服务实现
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
/// 货源清单应用服务
/// </summary>
public class TaktSourceOfSupplyService : TaktServiceBase, ITaktSourceOfSupplyService
{
    private readonly ITaktCompanyRepository<TaktSourceOfSupply> _sourceOfSupplyRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="sourceOfSupplyRepository">货源清单仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktSourceOfSupplyService(
        ITaktCompanyRepository<TaktSourceOfSupply> sourceOfSupplyRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _sourceOfSupplyRepository = sourceOfSupplyRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取货源清单列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktSourceOfSupplyDto>> GetSourceOfSupplyListAsync(TaktSourceOfSupplyQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktSourceOfSupplyDto>.Create(
                new List<TaktSourceOfSupplyDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _sourceOfSupplyRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktSourceOfSupplyDto>.Create(
            data.Adapt<List<TaktSourceOfSupplyDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取货源清单
    /// </summary>
    /// <param name="id">货源清单ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktSourceOfSupplyDto?> GetSourceOfSupplyByIdAsync(long id)
    {
        var entity = await _sourceOfSupplyRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktSourceOfSupplyDto>();
    }

    /// <summary>
    /// 获取货源清单选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetSourceOfSupplyOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktSourceOfSupply>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode)
            .AndIF(!string.IsNullOrEmpty(normalizedPlantCode), x => x.PlantCode == normalizedPlantCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.MaterialCode != null && x.MaterialCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _sourceOfSupplyRepository.GetListAsync(
            predicate,
            x => x.MaterialCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.MaterialCode,
            DictLabel = e.MaterialCode,
        }).ToList();
    }

    /// <summary>
    /// 创建货源清单
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSourceOfSupplyDto> CreateSourceOfSupplyAsync(TaktSourceOfSupplyCreateDto dto)
    {
        var entity = dto.Adapt<TaktSourceOfSupply>();
        var isUnique_ix_source_of_supply_material_line_supplier_unique = await _uniqueValidator.IsUniqueAsync(
            _sourceOfSupplyRepository,
            x => x.MaterialCode == entity.MaterialCode
                && x.LineNumber == entity.LineNumber
                && x.SupplierCode == entity.SupplierCode);
        if (!isUnique_ix_source_of_supply_material_line_supplier_unique)
        {
            throw new TaktBusinessException("货源清单的MaterialCode、LineNumber、SupplierCode已存在");
        }
        if (entity.LineNumber <= 0)
        {
          var maxLine = await _sourceOfSupplyRepository.GetMaxIntAsync(
              x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.MaterialCode == entity.MaterialCode,
              x => x.LineNumber);
          var businessCode = entity.Id.ToString();
          entity.LineNumber = _lineNumberGenerator.GenerateNextForGroup(businessCode, entity.MaterialCode, maxLine);
        }
        entity = await _sourceOfSupplyRepository.CreateAsync(entity);
        return await GetSourceOfSupplyByIdAsync(entity.Id) ?? entity.Adapt<TaktSourceOfSupplyDto>();
    }

    /// <summary>
    /// 更新货源清单
    /// </summary>
    /// <param name="id">货源清单ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSourceOfSupplyDto> UpdateSourceOfSupplyAsync(long id, TaktSourceOfSupplyUpdateDto dto)
    {
        var entity = await _sourceOfSupplyRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("货源清单不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_source_of_supply_material_line_supplier_unique = await _uniqueValidator.IsUniqueAsync(
            _sourceOfSupplyRepository,
            x => x.MaterialCode == entity.MaterialCode
                && x.LineNumber == entity.LineNumber
                && x.SupplierCode == entity.SupplierCode,
            id);
        if (!isUnique_ix_source_of_supply_material_line_supplier_unique)
        {
            throw new TaktBusinessException("货源清单的MaterialCode、LineNumber、SupplierCode已存在");
        }
        await _sourceOfSupplyRepository.UpdateAsync(entity);
        return await GetSourceOfSupplyByIdAsync(id) ?? throw new TaktBusinessException("货源清单不存在");
    }

    /// <summary>
    /// 删除货源清单
    /// </summary>
    /// <param name="id">货源清单ID</param>
    /// <returns>任务</returns>
    public async Task DeleteSourceOfSupplyByIdAsync(long id)
    {
        var deleted = await _sourceOfSupplyRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("货源清单不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除货源清单
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteSourceOfSupplyBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteSourceOfSupplyByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetSourceOfSupplyTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktSourceOfSupplyTemplateDto>(
            sheetName ?? "SourceOfSupplyTpl",
            fileName ?? "货源清单导入模板.xlsx");
    }

    /// <summary>
    /// 导入货源清单
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportSourceOfSupplyAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktSourceOfSupplyImportDto>(fileStream, sheetName ?? "SourceOfSupplyTpl");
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
                var entity = rows[i].Adapt<TaktSourceOfSupply>();
                var importKey = $"{entity.MaterialCode}|{entity.LineNumber}|{entity.SupplierCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（MaterialCode、LineNumber、SupplierCode）");
                }
                var isUnique_ix_source_of_supply_material_line_supplier_unique = await _uniqueValidator.IsUniqueAsync(
                    _sourceOfSupplyRepository,
                    x => x.MaterialCode == entity.MaterialCode
                        && x.LineNumber == entity.LineNumber
                        && x.SupplierCode == entity.SupplierCode);
                if (!isUnique_ix_source_of_supply_material_line_supplier_unique)
                {
                    throw new TaktBusinessException("货源清单的MaterialCode、LineNumber、SupplierCode已存在");
                }
                if (entity.LineNumber <= 0)
                {
                  var maxLine = await _sourceOfSupplyRepository.GetMaxIntAsync(
                      x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.MaterialCode == entity.MaterialCode,
                      x => x.LineNumber);
                  var businessCode = entity.Id.ToString();
                  entity.LineNumber = _lineNumberGenerator.GenerateNextForGroup(businessCode, entity.MaterialCode, maxLine);
                }
                await _sourceOfSupplyRepository.CreateAsync(entity);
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
    /// 导出货源清单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportSourceOfSupplyAsync(TaktSourceOfSupplyQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktSourceOfSupplyQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSourceOfSupplyExportDto>(),
                sheetName ?? "SourceOfSupply",
                fileName ?? "货源清单导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _sourceOfSupplyRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSourceOfSupplyExportDto>(),
                sheetName ?? "SourceOfSupply",
                fileName ?? "货源清单导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktSourceOfSupplyExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "SourceOfSupply",
            fileName ?? "货源清单导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建货源清单查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktSourceOfSupply, bool>> QueryExpression(TaktSourceOfSupplyQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktSourceOfSupply>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.SupplierCode != null && x.SupplierCode.Contains(keywords))
                || (x.PurchasingOrganization != null && x.PurchasingOrganization.Contains(keywords))
                || (x.PurchasingDocumentCategory != null && x.PurchasingDocumentCategory.Contains(keywords))
                || (x.OrderUnit != null && x.OrderUnit.Contains(keywords))
                || (x.LogicalSystem != null && x.LogicalSystem.Contains(keywords))
                || (x.SpecialStock != null && x.SpecialStock.Contains(keywords))
                || (x.CentralContractCode != null && x.CentralContractCode.Contains(keywords))
                || (x.CentralContractItem != null && x.CentralContractItem.Contains(keywords))
                || (x.MpnMaterialCode != null && x.MpnMaterialCode.Contains(keywords))
                || (x.AgreementCode != null && x.AgreementCode.Contains(keywords))
                || (x.AgreementItem != null && x.AgreementItem.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialCode))
        {
            var materialCode = queryDto.MaterialCode;
            exp = exp.And(x => x.MaterialCode != null && x.MaterialCode.Contains(materialCode));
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

        if (queryDto?.FixedSupplier.HasValue == true)
        {
            var fixedSupplier = queryDto.FixedSupplier.Value;
            exp = exp.And(x => x.FixedSupplier == fixedSupplier);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchasingOrganization))
        {
            var purchasingOrganization = queryDto.PurchasingOrganization;
            exp = exp.And(x => x.PurchasingOrganization != null && x.PurchasingOrganization.Contains(purchasingOrganization));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.PurchasingDocumentCategory))
        {
            var purchasingDocumentCategory = queryDto.PurchasingDocumentCategory;
            exp = exp.And(x => x.PurchasingDocumentCategory != null && x.PurchasingDocumentCategory.Contains(purchasingDocumentCategory));
        }

        if (queryDto?.ControlIndicator.HasValue == true)
        {
            var controlIndicator = queryDto.ControlIndicator.Value;
            exp = exp.And(x => x.ControlIndicator == controlIndicator);
        }

        if (queryDto?.MaterialPlanning.HasValue == true)
        {
            var materialPlanning = queryDto.MaterialPlanning.Value;
            exp = exp.And(x => x.MaterialPlanning == materialPlanning);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.OrderUnit))
        {
            var orderUnit = queryDto.OrderUnit;
            exp = exp.And(x => x.OrderUnit != null && x.OrderUnit.Contains(orderUnit));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.LogicalSystem))
        {
            var logicalSystem = queryDto.LogicalSystem;
            exp = exp.And(x => x.LogicalSystem != null && x.LogicalSystem.Contains(logicalSystem));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SpecialStock))
        {
            var specialStock = queryDto.SpecialStock;
            exp = exp.And(x => x.SpecialStock != null && x.SpecialStock.Contains(specialStock));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CentralContractCode))
        {
            var centralContractCode = queryDto.CentralContractCode;
            exp = exp.And(x => x.CentralContractCode != null && x.CentralContractCode.Contains(centralContractCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.CentralContractItem))
        {
            var centralContractItem = queryDto.CentralContractItem;
            exp = exp.And(x => x.CentralContractItem != null && x.CentralContractItem.Contains(centralContractItem));
        }

        if (queryDto?.FixedSupplyingPlant.HasValue == true)
        {
            var fixedSupplyingPlant = queryDto.FixedSupplyingPlant.Value;
            exp = exp.And(x => x.FixedSupplyingPlant == fixedSupplyingPlant);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MpnMaterialCode))
        {
            var mpnMaterialCode = queryDto.MpnMaterialCode;
            exp = exp.And(x => x.MpnMaterialCode != null && x.MpnMaterialCode.Contains(mpnMaterialCode));
        }

        if (queryDto?.IsBlocked.HasValue == true)
        {
            var isBlocked = queryDto.IsBlocked.Value;
            exp = exp.And(x => x.IsBlocked == isBlocked);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AgreementCode))
        {
            var agreementCode = queryDto.AgreementCode;
            exp = exp.And(x => x.AgreementCode != null && x.AgreementCode.Contains(agreementCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.AgreementItem))
        {
            var agreementItem = queryDto.AgreementItem;
            exp = exp.And(x => x.AgreementItem != null && x.AgreementItem.Contains(agreementItem));
        }

        if (queryDto?.FixedAgreementTerms.HasValue == true)
        {
            var fixedAgreementTerms = queryDto.FixedAgreementTerms.Value;
            exp = exp.And(x => x.FixedAgreementTerms == fixedAgreementTerms);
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

        if (queryDto?.ValidFromStart.HasValue == true)
        {
            var validFromStart = queryDto.ValidFromStart.Value;
            exp = exp.And(x => x.ValidFrom >= validFromStart);
        }

        if (queryDto?.ValidFromEnd.HasValue == true)
        {
            var validFromEnd = queryDto.ValidFromEnd.Value;
            exp = exp.And(x => x.ValidFrom <= validFromEnd);
        }

        if (queryDto?.ValidToStart.HasValue == true)
        {
            var validToStart = queryDto.ValidToStart.Value;
            exp = exp.And(x => x.ValidTo >= validToStart);
        }

        if (queryDto?.ValidToEnd.HasValue == true)
        {
            var validToEnd = queryDto.ValidToEnd.Value;
            exp = exp.And(x => x.ValidTo <= validToEnd);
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
    private static bool HasAnyListQueryFilter(TaktSourceOfSupplyQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialCode))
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
        if (queryDto.FixedSupplier.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PurchasingOrganization))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.PurchasingDocumentCategory))
        {
            return true;
        }
        if (queryDto.ControlIndicator.HasValue)
        {
            return true;
        }
        if (queryDto.MaterialPlanning.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.OrderUnit))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.LogicalSystem))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SpecialStock))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CentralContractCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.CentralContractItem))
        {
            return true;
        }
        if (queryDto.FixedSupplyingPlant.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MpnMaterialCode))
        {
            return true;
        }
        if (queryDto.IsBlocked.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AgreementCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.AgreementItem))
        {
            return true;
        }
        if (queryDto.FixedAgreementTerms.HasValue)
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
        if (queryDto.ValidFromStart.HasValue || queryDto.ValidFromEnd.HasValue)
        {
            return true;
        }
        if (queryDto.ValidToStart.HasValue || queryDto.ValidToEnd.HasValue)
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
