// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Financial
// 文件名称：TaktInventoryProvisionLineService.cs
// 创建时间：2026-11-12
// 创建人：Takt365(Cursor AI)
// 功能描述：存货跌价准备明细应用服务实现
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
/// 存货跌价准备明细应用服务
/// </summary>
public class TaktInventoryProvisionLineService : TaktServiceBase, ITaktInventoryProvisionLineService
{
    private readonly ITaktCompanyRepository<TaktInventoryProvisionLine> _inventoryProvisionLineRepository;
    private readonly ITaktApprovalRepository<TaktInventoryProvisionHeader> _inventoryProvisionHeaderRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="inventoryProvisionLineRepository">存货跌价准备明细仓储</param>
    /// <param name="inventoryProvisionHeaderRepository">存货跌价准备仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktInventoryProvisionLineService(
        ITaktCompanyRepository<TaktInventoryProvisionLine> inventoryProvisionLineRepository,
        ITaktApprovalRepository<TaktInventoryProvisionHeader> inventoryProvisionHeaderRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _inventoryProvisionLineRepository = inventoryProvisionLineRepository;
        _inventoryProvisionHeaderRepository = inventoryProvisionHeaderRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取存货跌价准备明细列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktInventoryProvisionLineDto>> GetInventoryProvisionLineListAsync(TaktInventoryProvisionLineQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktInventoryProvisionLineDto>.Create(
                new List<TaktInventoryProvisionLineDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _inventoryProvisionLineRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktInventoryProvisionLineDto>.Create(
            data.Adapt<List<TaktInventoryProvisionLineDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取存货跌价准备明细
    /// </summary>
    /// <param name="id">存货跌价准备明细ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktInventoryProvisionLineDto?> GetInventoryProvisionLineByIdAsync(long id)
    {
        var entity = await _inventoryProvisionLineRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktInventoryProvisionLineDto>();
    }

    /// <summary>
    /// 获取存货跌价准备明细选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetInventoryProvisionLineOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktInventoryProvisionLine>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.IsObsolete == 0)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.InventoryProvisionCode != null && x.InventoryProvisionCode.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _inventoryProvisionLineRepository.GetListAsync(
            predicate,
            x => x.InventoryProvisionCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.InventoryProvisionCode,
            DictLabel = e.InventoryProvisionCode,
        }).ToList();
    }

    /// <summary>
    /// 创建存货跌价准备明细
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktInventoryProvisionLineDto> CreateInventoryProvisionLineAsync(TaktInventoryProvisionLineCreateDto dto)
    {
        var entity = dto.Adapt<TaktInventoryProvisionLine>();
        entity.IsObsolete = 0;
        await StampInventoryProvisionLineInventoryProvisionHeaderAsync(entity, dto);
        var isUnique_ix_inventory_provision_line_unique = await _uniqueValidator.IsUniqueAsync(
            _inventoryProvisionLineRepository,
            x => x.InventoryProvisionHeaderId == entity.InventoryProvisionHeaderId
                && x.LineNumber == entity.LineNumber);
        if (!isUnique_ix_inventory_provision_line_unique)
        {
            throw new TaktBusinessException("存货跌价准备明细的InventoryProvisionHeaderId、LineNumber已存在");
        }
        if (entity.LineNumber <= 0)
        {
            var maxLine = await _inventoryProvisionLineRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.InventoryProvisionHeaderId == entity.InventoryProvisionHeaderId,
                x => x.LineNumber);
            var businessCode = entity.InventoryProvisionHeaderId.ToString();
            entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
        }
        entity = await _inventoryProvisionLineRepository.CreateAsync(entity);
        return await GetInventoryProvisionLineByIdAsync(entity.Id) ?? entity.Adapt<TaktInventoryProvisionLineDto>();
    }

    /// <summary>
    /// 更新存货跌价准备明细
    /// </summary>
    /// <param name="id">存货跌价准备明细ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktInventoryProvisionLineDto> UpdateInventoryProvisionLineAsync(long id, TaktInventoryProvisionLineUpdateDto dto)
    {
        var entity = await _inventoryProvisionLineRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("存货跌价准备明细不存在");
        }
        dto.Adapt(entity);
        await StampInventoryProvisionLineInventoryProvisionHeaderAsync(entity, dto);
        var isUnique_ix_inventory_provision_line_unique = await _uniqueValidator.IsUniqueAsync(
            _inventoryProvisionLineRepository,
            x => x.InventoryProvisionHeaderId == entity.InventoryProvisionHeaderId
                && x.LineNumber == entity.LineNumber,
            id);
        if (!isUnique_ix_inventory_provision_line_unique)
        {
            throw new TaktBusinessException("存货跌价准备明细的InventoryProvisionHeaderId、LineNumber已存在");
        }
        await _inventoryProvisionLineRepository.UpdateAsync(entity);
        return await GetInventoryProvisionLineByIdAsync(id) ?? throw new TaktBusinessException("存货跌价准备明细不存在");
    }

    /// <summary>
    /// 删除存货跌价准备明细
    /// </summary>
    /// <param name="id">存货跌价准备明细ID</param>
    /// <returns>任务</returns>
    public async Task DeleteInventoryProvisionLineByIdAsync(long id)
    {
        var entity = await _inventoryProvisionLineRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("存货跌价准备明细不存在或已删除");
        }
        if (entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("存货跌价准备明细不存在或已删除");
        }
        if (entity.IsObsolete == 1)
        {
            throw new TaktBusinessException("存货跌价准备明细已作废");
        }
        entity.IsObsolete = 1;
        await _inventoryProvisionLineRepository.UpdateAsync(entity);
    }

    /// <summary>
    /// 批量删除存货跌价准备明细
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteInventoryProvisionLineBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteInventoryProvisionLineByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新存货跌价准备明细作废状态
    /// </summary>
    /// <param name="dto">作废DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktInventoryProvisionLineDto> UpdateInventoryProvisionLineObsoleteAsync(TaktInventoryProvisionLineObsoleteDto dto)
    {
        var entity = await _inventoryProvisionLineRepository.GetByIdAsync(dto.InventoryProvisionLineId);
        if (entity == null)
        {
            throw new TaktBusinessException("存货跌价准备明细不存在");
        }
        if (entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("存货跌价准备明细不存在");
        }
        entity.IsObsolete = dto.IsObsolete;
        await _inventoryProvisionLineRepository.UpdateAsync(entity);
        return await GetInventoryProvisionLineByIdAsync(dto.InventoryProvisionLineId) ?? throw new TaktBusinessException("存货跌价准备明细不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetInventoryProvisionLineTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktInventoryProvisionLineTemplateDto>(
            sheetName ?? "InventoryProvisionLineTpl",
            fileName ?? "存货跌价准备明细导入模板.xlsx");
    }

    /// <summary>
    /// 导入存货跌价准备明细
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportInventoryProvisionLineAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktInventoryProvisionLineImportDto>(fileStream, sheetName ?? "InventoryProvisionLineTpl");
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
                var entity = rows[i].Adapt<TaktInventoryProvisionLine>();
                var importDto = rows[i].Adapt<TaktInventoryProvisionLineCreateDto>();
                await StampInventoryProvisionLineInventoryProvisionHeaderAsync(entity, importDto);
                var importKey = $"{entity.InventoryProvisionHeaderId}|{entity.LineNumber}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（InventoryProvisionHeaderId、LineNumber）");
                }
                var isUnique_ix_inventory_provision_line_unique = await _uniqueValidator.IsUniqueAsync(
                    _inventoryProvisionLineRepository,
                    x => x.InventoryProvisionHeaderId == entity.InventoryProvisionHeaderId
                        && x.LineNumber == entity.LineNumber);
                if (!isUnique_ix_inventory_provision_line_unique)
                {
                    throw new TaktBusinessException("存货跌价准备明细的InventoryProvisionHeaderId、LineNumber已存在");
                }
                if (entity.LineNumber <= 0)
                {
                    var maxLine = await _inventoryProvisionLineRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.InventoryProvisionHeaderId == entity.InventoryProvisionHeaderId,
                        x => x.LineNumber);
                    var businessCode = entity.InventoryProvisionHeaderId.ToString();
                    entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
                }
                await _inventoryProvisionLineRepository.CreateAsync(entity);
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
    /// 导出存货跌价准备明细
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportInventoryProvisionLineAsync(TaktInventoryProvisionLineQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktInventoryProvisionLineQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktInventoryProvisionLineExportDto>(),
                sheetName ?? "InventoryProvisionLine",
                fileName ?? "存货跌价准备明细导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _inventoryProvisionLineRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktInventoryProvisionLineExportDto>(),
                sheetName ?? "InventoryProvisionLine",
                fileName ?? "存货跌价准备明细导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktInventoryProvisionLineExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "InventoryProvisionLine",
            fileName ?? "存货跌价准备明细导出.xlsx");
    }

    // ========================================
    // 主表外键同步（ManyToOne）
    // ========================================

    /// <summary>
    /// 同步存货跌价准备明细主表外键（ManyToOne → 存货跌价准备）
    /// </summary>
    /// <param name="entity">当前实体</param>
    /// <param name="dto">创建 DTO</param>
    /// <returns>任务</returns>
    private async Task StampInventoryProvisionLineInventoryProvisionHeaderAsync(TaktInventoryProvisionLine entity, TaktInventoryProvisionLineCreateDto dto)
    {
        if (dto.InventoryProvisionHeaderId <= 0)
        {
            return;
        }
        var master = await _inventoryProvisionHeaderRepository.GetByIdAsync(dto.InventoryProvisionHeaderId);
        if (master == null)
        {
            throw new TaktBusinessException("存货跌价准备不存在");
        }
        entity.InventoryProvisionHeaderId = master.Id;
        if (string.IsNullOrEmpty(entity.TenantCode))
        {
            entity.TenantCode = master.TenantCode;
        }
        if (string.IsNullOrEmpty(entity.CompanyCode))
        {
            entity.CompanyCode = master.CompanyCode;
        }
        if (string.IsNullOrEmpty(entity.CultureCode))
        {
            entity.CultureCode = master.CultureCode;
        }
        if (string.IsNullOrEmpty(entity.PlantCode))
        {
            entity.PlantCode = master.PlantCode;
        }
        if (string.IsNullOrEmpty(entity.InventoryProvisionCode))
        {
            entity.InventoryProvisionCode = master.InventoryProvisionCode;
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建存货跌价准备明细查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktInventoryProvisionLine, bool>> QueryExpression(TaktInventoryProvisionLineQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktInventoryProvisionLine>();

        if (queryDto?.IsObsolete.HasValue == true)
        {
            exp = exp.And(x => x.IsObsolete == queryDto.IsObsolete);
        }
        else
        {
            exp = exp.And(x => x.IsObsolete == 0);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.InventoryProvisionCode != null && x.InventoryProvisionCode.Contains(keywords))
                || (x.ItemType != null && x.ItemType.Contains(keywords))
                || (x.Division != null && x.Division.Contains(keywords))
                || (x.Category != null && x.Category.Contains(keywords))
                || (x.ModelGroup != null && x.ModelGroup.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.MaterialDescription != null && x.MaterialDescription.Contains(keywords))
                || (x.ModelCode != null && x.ModelCode.Contains(keywords))
                || (x.Valuation != null && x.Valuation.Contains(keywords))
                || (x.UnitCode != null && x.UnitCode.Contains(keywords))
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

        if (queryDto?.InventoryProvisionHeaderId.HasValue == true)
        {
            var inventoryProvisionHeaderId = queryDto.InventoryProvisionHeaderId.Value;
            exp = exp.And(x => x.InventoryProvisionHeaderId == inventoryProvisionHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.InventoryProvisionCode))
        {
            var inventoryProvisionCode = queryDto.InventoryProvisionCode;
            exp = exp.And(x => x.InventoryProvisionCode != null && x.InventoryProvisionCode.Contains(inventoryProvisionCode));
        }

        if (queryDto?.LineNumber.HasValue == true)
        {
            var lineNumber = queryDto.LineNumber.Value;
            exp = exp.And(x => x.LineNumber == lineNumber);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ItemType))
        {
            var itemType = queryDto.ItemType;
            exp = exp.And(x => x.ItemType != null && x.ItemType.Contains(itemType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Division))
        {
            var division = queryDto.Division;
            exp = exp.And(x => x.Division != null && x.Division.Contains(division));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Category))
        {
            var category = queryDto.Category;
            exp = exp.And(x => x.Category != null && x.Category.Contains(category));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ModelGroup))
        {
            var modelGroup = queryDto.ModelGroup;
            exp = exp.And(x => x.ModelGroup != null && x.ModelGroup.Contains(modelGroup));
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ModelCode))
        {
            var modelCode = queryDto.ModelCode;
            exp = exp.And(x => x.ModelCode != null && x.ModelCode.Contains(modelCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Valuation))
        {
            var valuation = queryDto.Valuation;
            exp = exp.And(x => x.Valuation != null && x.Valuation.Contains(valuation));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.UnitCode))
        {
            var unitCode = queryDto.UnitCode;
            exp = exp.And(x => x.UnitCode != null && x.UnitCode.Contains(unitCode));
        }

        if (queryDto?.StockQuantity.HasValue == true)
        {
            var stockQuantity = queryDto.StockQuantity.Value;
            exp = exp.And(x => x.StockQuantity == stockQuantity);
        }

        if (queryDto?.UnitCost.HasValue == true)
        {
            var unitCost = queryDto.UnitCost.Value;
            exp = exp.And(x => x.UnitCost == unitCost);
        }

        if (queryDto?.ExtendedCost.HasValue == true)
        {
            var extendedCost = queryDto.ExtendedCost.Value;
            exp = exp.And(x => x.ExtendedCost == extendedCost);
        }

        if (queryDto?.SellablePrice.HasValue == true)
        {
            var sellablePrice = queryDto.SellablePrice.Value;
            exp = exp.And(x => x.SellablePrice == sellablePrice);
        }

        if (queryDto?.NormalQty.HasValue == true)
        {
            var normalQty = queryDto.NormalQty.Value;
            exp = exp.And(x => x.NormalQty == normalQty);
        }

        if (queryDto?.BStockQty.HasValue == true)
        {
            var bStockQty = queryDto.BStockQty.Value;
            exp = exp.And(x => x.BStockQty == bStockQty);
        }

        if (queryDto?.BReserveRatio.HasValue == true)
        {
            var bReserveRatio = queryDto.BReserveRatio.Value;
            exp = exp.And(x => x.BReserveRatio == bReserveRatio);
        }

        if (queryDto?.CStockQty.HasValue == true)
        {
            var cStockQty = queryDto.CStockQty.Value;
            exp = exp.And(x => x.CStockQty == cStockQty);
        }

        if (queryDto?.CReserveRatio.HasValue == true)
        {
            var cReserveRatio = queryDto.CReserveRatio.Value;
            exp = exp.And(x => x.CReserveRatio == cReserveRatio);
        }

        if (queryDto?.AgingReserve.HasValue == true)
        {
            var agingReserve = queryDto.AgingReserve.Value;
            exp = exp.And(x => x.AgingReserve == agingReserve);
        }

        if (queryDto?.NrvReserve.HasValue == true)
        {
            var nrvReserve = queryDto.NrvReserve.Value;
            exp = exp.And(x => x.NrvReserve == nrvReserve);
        }

        if (queryDto?.FinalReserve.HasValue == true)
        {
            var finalReserve = queryDto.FinalReserve.Value;
            exp = exp.And(x => x.FinalReserve == finalReserve);
        }

        if (queryDto?.AdjustmentsReserve.HasValue == true)
        {
            var adjustmentsReserve = queryDto.AdjustmentsReserve.Value;
            exp = exp.And(x => x.AdjustmentsReserve == adjustmentsReserve);
        }

        if (queryDto?.BStockReserve.HasValue == true)
        {
            var bStockReserve = queryDto.BStockReserve.Value;
            exp = exp.And(x => x.BStockReserve == bStockReserve);
        }

        if (queryDto?.CStockReserve.HasValue == true)
        {
            var cStockReserve = queryDto.CStockReserve.Value;
            exp = exp.And(x => x.CStockReserve == cStockReserve);
        }

        if (queryDto?.TotalReserve.HasValue == true)
        {
            var totalReserve = queryDto.TotalReserve.Value;
            exp = exp.And(x => x.TotalReserve == totalReserve);
        }

        if (queryDto?.CurrentReserve.HasValue == true)
        {
            var currentReserve = queryDto.CurrentReserve.Value;
            exp = exp.And(x => x.CurrentReserve == currentReserve);
        }

        if (queryDto?.AddReserveRequired.HasValue == true)
        {
            var addReserveRequired = queryDto.AddReserveRequired.Value;
            exp = exp.And(x => x.AddReserveRequired == addReserveRequired);
        }

        if (queryDto?.AStockQty1Year.HasValue == true)
        {
            var aStockQty1Year = queryDto.AStockQty1Year.Value;
            exp = exp.And(x => x.AStockQty1Year == aStockQty1Year);
        }

        if (queryDto?.AStockQty2Year.HasValue == true)
        {
            var aStockQty2Year = queryDto.AStockQty2Year.Value;
            exp = exp.And(x => x.AStockQty2Year == aStockQty2Year);
        }

        if (queryDto?.AStockQty3Year.HasValue == true)
        {
            var aStockQty3Year = queryDto.AStockQty3Year.Value;
            exp = exp.And(x => x.AStockQty3Year == aStockQty3Year);
        }

        if (queryDto?.AStockQty4Year.HasValue == true)
        {
            var aStockQty4Year = queryDto.AStockQty4Year.Value;
            exp = exp.And(x => x.AStockQty4Year == aStockQty4Year);
        }

        if (queryDto?.AStockQty5Year.HasValue == true)
        {
            var aStockQty5Year = queryDto.AStockQty5Year.Value;
            exp = exp.And(x => x.AStockQty5Year == aStockQty5Year);
        }

        if (queryDto?.AStockQty6Year.HasValue == true)
        {
            var aStockQty6Year = queryDto.AStockQty6Year.Value;
            exp = exp.And(x => x.AStockQty6Year == aStockQty6Year);
        }

        if (queryDto?.AStockQty7Year.HasValue == true)
        {
            var aStockQty7Year = queryDto.AStockQty7Year.Value;
            exp = exp.And(x => x.AStockQty7Year == aStockQty7Year);
        }

        if (queryDto?.AStockQty8Year.HasValue == true)
        {
            var aStockQty8Year = queryDto.AStockQty8Year.Value;
            exp = exp.And(x => x.AStockQty8Year == aStockQty8Year);
        }

        if (queryDto?.AStockQty9Year.HasValue == true)
        {
            var aStockQty9Year = queryDto.AStockQty9Year.Value;
            exp = exp.And(x => x.AStockQty9Year == aStockQty9Year);
        }

        if (queryDto?.AStockQty10Year.HasValue == true)
        {
            var aStockQty10Year = queryDto.AStockQty10Year.Value;
            exp = exp.And(x => x.AStockQty10Year == aStockQty10Year);
        }

        if (queryDto?.ReserveAmount.HasValue == true)
        {
            var reserveAmount = queryDto.ReserveAmount.Value;
            exp = exp.And(x => x.ReserveAmount == reserveAmount);
        }

        if (queryDto?.ABalance1Year.HasValue == true)
        {
            var aBalance1Year = queryDto.ABalance1Year.Value;
            exp = exp.And(x => x.ABalance1Year == aBalance1Year);
        }

        if (queryDto?.ABalance2Year.HasValue == true)
        {
            var aBalance2Year = queryDto.ABalance2Year.Value;
            exp = exp.And(x => x.ABalance2Year == aBalance2Year);
        }

        if (queryDto?.ABalance3Year.HasValue == true)
        {
            var aBalance3Year = queryDto.ABalance3Year.Value;
            exp = exp.And(x => x.ABalance3Year == aBalance3Year);
        }

        if (queryDto?.ABalance4Year.HasValue == true)
        {
            var aBalance4Year = queryDto.ABalance4Year.Value;
            exp = exp.And(x => x.ABalance4Year == aBalance4Year);
        }

        if (queryDto?.ABalance5Year.HasValue == true)
        {
            var aBalance5Year = queryDto.ABalance5Year.Value;
            exp = exp.And(x => x.ABalance5Year == aBalance5Year);
        }

        if (queryDto?.ABalance6Year.HasValue == true)
        {
            var aBalance6Year = queryDto.ABalance6Year.Value;
            exp = exp.And(x => x.ABalance6Year == aBalance6Year);
        }

        if (queryDto?.ABalance7Year.HasValue == true)
        {
            var aBalance7Year = queryDto.ABalance7Year.Value;
            exp = exp.And(x => x.ABalance7Year == aBalance7Year);
        }

        if (queryDto?.ABalance8Year.HasValue == true)
        {
            var aBalance8Year = queryDto.ABalance8Year.Value;
            exp = exp.And(x => x.ABalance8Year == aBalance8Year);
        }

        if (queryDto?.ABalance9Year.HasValue == true)
        {
            var aBalance9Year = queryDto.ABalance9Year.Value;
            exp = exp.And(x => x.ABalance9Year == aBalance9Year);
        }

        if (queryDto?.ABalance10Year.HasValue == true)
        {
            var aBalance10Year = queryDto.ABalance10Year.Value;
            exp = exp.And(x => x.ABalance10Year == aBalance10Year);
        }

        if (queryDto?.BBalance.HasValue == true)
        {
            var bBalance = queryDto.BBalance.Value;
            exp = exp.And(x => x.BBalance == bBalance);
        }

        if (queryDto?.CBalance.HasValue == true)
        {
            var cBalance = queryDto.CBalance.Value;
            exp = exp.And(x => x.CBalance == cBalance);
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
    private static bool HasAnyListQueryFilter(TaktInventoryProvisionLineQueryDto? queryDto)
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
        if (queryDto.InventoryProvisionHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.InventoryProvisionCode))
        {
            return true;
        }
        if (queryDto.LineNumber.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ItemType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Division))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Category))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ModelGroup))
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
        if (!string.IsNullOrWhiteSpace(queryDto.ModelCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Valuation))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.UnitCode))
        {
            return true;
        }
        if (queryDto.StockQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.UnitCost.HasValue)
        {
            return true;
        }
        if (queryDto.ExtendedCost.HasValue)
        {
            return true;
        }
        if (queryDto.SellablePrice.HasValue)
        {
            return true;
        }
        if (queryDto.NormalQty.HasValue)
        {
            return true;
        }
        if (queryDto.BStockQty.HasValue)
        {
            return true;
        }
        if (queryDto.BReserveRatio.HasValue)
        {
            return true;
        }
        if (queryDto.CStockQty.HasValue)
        {
            return true;
        }
        if (queryDto.CReserveRatio.HasValue)
        {
            return true;
        }
        if (queryDto.AgingReserve.HasValue)
        {
            return true;
        }
        if (queryDto.NrvReserve.HasValue)
        {
            return true;
        }
        if (queryDto.FinalReserve.HasValue)
        {
            return true;
        }
        if (queryDto.AdjustmentsReserve.HasValue)
        {
            return true;
        }
        if (queryDto.BStockReserve.HasValue)
        {
            return true;
        }
        if (queryDto.CStockReserve.HasValue)
        {
            return true;
        }
        if (queryDto.TotalReserve.HasValue)
        {
            return true;
        }
        if (queryDto.CurrentReserve.HasValue)
        {
            return true;
        }
        if (queryDto.AddReserveRequired.HasValue)
        {
            return true;
        }
        if (queryDto.AStockQty1Year.HasValue)
        {
            return true;
        }
        if (queryDto.AStockQty2Year.HasValue)
        {
            return true;
        }
        if (queryDto.AStockQty3Year.HasValue)
        {
            return true;
        }
        if (queryDto.AStockQty4Year.HasValue)
        {
            return true;
        }
        if (queryDto.AStockQty5Year.HasValue)
        {
            return true;
        }
        if (queryDto.AStockQty6Year.HasValue)
        {
            return true;
        }
        if (queryDto.AStockQty7Year.HasValue)
        {
            return true;
        }
        if (queryDto.AStockQty8Year.HasValue)
        {
            return true;
        }
        if (queryDto.AStockQty9Year.HasValue)
        {
            return true;
        }
        if (queryDto.AStockQty10Year.HasValue)
        {
            return true;
        }
        if (queryDto.ReserveAmount.HasValue)
        {
            return true;
        }
        if (queryDto.ABalance1Year.HasValue)
        {
            return true;
        }
        if (queryDto.ABalance2Year.HasValue)
        {
            return true;
        }
        if (queryDto.ABalance3Year.HasValue)
        {
            return true;
        }
        if (queryDto.ABalance4Year.HasValue)
        {
            return true;
        }
        if (queryDto.ABalance5Year.HasValue)
        {
            return true;
        }
        if (queryDto.ABalance6Year.HasValue)
        {
            return true;
        }
        if (queryDto.ABalance7Year.HasValue)
        {
            return true;
        }
        if (queryDto.ABalance8Year.HasValue)
        {
            return true;
        }
        if (queryDto.ABalance9Year.HasValue)
        {
            return true;
        }
        if (queryDto.ABalance10Year.HasValue)
        {
            return true;
        }
        if (queryDto.BBalance.HasValue)
        {
            return true;
        }
        if (queryDto.CBalance.HasValue)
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
        if (queryDto.IsObsolete.HasValue)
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
