// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Procurement
// 文件名称：TaktManufacturerMaterialService.cs
// 创建时间：2026-11-10
// 创建人：Takt365(Cursor AI)
// 功能描述：制造商物料应用服务实现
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
/// 制造商物料应用服务
/// </summary>
public class TaktManufacturerMaterialService : TaktServiceBase, ITaktManufacturerMaterialService
{
    private readonly ITaktTenantRepository<TaktManufacturerMaterial> _manufacturerMaterialRepository;
    private readonly ITaktNumberingGenerator _numberingGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="manufacturerMaterialRepository">制造商物料仓储</param>
    /// <param name="numberingGenerator">编码生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktManufacturerMaterialService(
        ITaktTenantRepository<TaktManufacturerMaterial> manufacturerMaterialRepository,
        ITaktNumberingGenerator numberingGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _manufacturerMaterialRepository = manufacturerMaterialRepository;
        _numberingGenerator = numberingGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取制造商物料列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktManufacturerMaterialDto>> GetManufacturerMaterialListAsync(TaktManufacturerMaterialQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktManufacturerMaterialDto>.Create(
                new List<TaktManufacturerMaterialDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _manufacturerMaterialRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktManufacturerMaterialDto>.Create(
            data.Adapt<List<TaktManufacturerMaterialDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取制造商物料
    /// </summary>
    /// <param name="id">制造商物料ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktManufacturerMaterialDto?> GetManufacturerMaterialByIdAsync(long id)
    {
        var entity = await _manufacturerMaterialRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode)
        {
            return null;
        }
        return entity.Adapt<TaktManufacturerMaterialDto>();
    }

    /// <summary>
    /// 获取制造商物料选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetManufacturerMaterialOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        var list = await _manufacturerMaterialRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode,
            x => x.VendorShortName ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.ManufacturerMaterialCode,
            DictLabel = e.VendorShortName ?? e.ManufacturerMaterialCode,
        }).ToList();
    }

    /// <summary>
    /// 创建制造商物料
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktManufacturerMaterialDto> CreateManufacturerMaterialAsync(TaktManufacturerMaterialCreateDto dto)
    {
        var entity = dto.Adapt<TaktManufacturerMaterial>();
        if (!string.IsNullOrWhiteSpace(dto.NumberingRuleCode))
        {
            var generated = await _numberingGenerator.GenerateNextAsync(dto.NumberingRuleCode.Trim());
            if (string.IsNullOrWhiteSpace(generated.BusinessCode))
            {
                throw new TaktBusinessException("业务编码生成失败");
            }
            entity.ManufacturerMaterialCode = generated.BusinessCode;
        }
        else if (string.IsNullOrWhiteSpace(entity.ManufacturerMaterialCode))
        {
            throw new TaktBusinessException("制造商物料编码不能为空");
        }
        var isUnique_ix_takt_logistics_procurement_manufacturer_material_unique = await _uniqueValidator.IsUniqueAsync(
            _manufacturerMaterialRepository,
            x => x.InternalMaterialCode == entity.InternalMaterialCode
                && x.MaterialCode == entity.MaterialCode);
        if (!isUnique_ix_takt_logistics_procurement_manufacturer_material_unique)
        {
            throw new TaktBusinessException("制造商物料的InternalMaterialCode、MaterialCode已存在");
        }
        entity = await _manufacturerMaterialRepository.CreateAsync(entity);
        return await GetManufacturerMaterialByIdAsync(entity.Id) ?? entity.Adapt<TaktManufacturerMaterialDto>();
    }

    /// <summary>
    /// 更新制造商物料
    /// </summary>
    /// <param name="id">制造商物料ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktManufacturerMaterialDto> UpdateManufacturerMaterialAsync(long id, TaktManufacturerMaterialUpdateDto dto)
    {
        var entity = await _manufacturerMaterialRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("制造商物料不存在");
        }
        dto.Adapt(entity);
        var isUnique_ix_takt_logistics_procurement_manufacturer_material_unique = await _uniqueValidator.IsUniqueAsync(
            _manufacturerMaterialRepository,
            x => x.InternalMaterialCode == entity.InternalMaterialCode
                && x.MaterialCode == entity.MaterialCode,
            id);
        if (!isUnique_ix_takt_logistics_procurement_manufacturer_material_unique)
        {
            throw new TaktBusinessException("制造商物料的InternalMaterialCode、MaterialCode已存在");
        }
        await _manufacturerMaterialRepository.UpdateAsync(entity);
        return await GetManufacturerMaterialByIdAsync(id) ?? throw new TaktBusinessException("制造商物料不存在");
    }

    /// <summary>
    /// 删除制造商物料
    /// </summary>
    /// <param name="id">制造商物料ID</param>
    /// <returns>任务</returns>
    public async Task DeleteManufacturerMaterialByIdAsync(long id)
    {
        var deleted = await _manufacturerMaterialRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("制造商物料不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除制造商物料
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteManufacturerMaterialBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteManufacturerMaterialByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetManufacturerMaterialTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktManufacturerMaterialTemplateDto>(
            sheetName ?? "ManufacturerMaterialTpl",
            fileName ?? "制造商物料导入模板.xlsx");
    }

    /// <summary>
    /// 导入制造商物料
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportManufacturerMaterialAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktManufacturerMaterialImportDto>(fileStream, sheetName ?? "ManufacturerMaterialTpl");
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
                var entity = rows[i].Adapt<TaktManufacturerMaterial>();
                var importKey = $"{entity.InternalMaterialCode}|{entity.MaterialCode}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（InternalMaterialCode、MaterialCode）");
                }
                var isUnique_ix_takt_logistics_procurement_manufacturer_material_unique = await _uniqueValidator.IsUniqueAsync(
                    _manufacturerMaterialRepository,
                    x => x.InternalMaterialCode == entity.InternalMaterialCode
                        && x.MaterialCode == entity.MaterialCode);
                if (!isUnique_ix_takt_logistics_procurement_manufacturer_material_unique)
                {
                    throw new TaktBusinessException("制造商物料的InternalMaterialCode、MaterialCode已存在");
                }
                await _manufacturerMaterialRepository.CreateAsync(entity);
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
    /// 导出制造商物料
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportManufacturerMaterialAsync(TaktManufacturerMaterialQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktManufacturerMaterialQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktManufacturerMaterialExportDto>(),
                sheetName ?? "ManufacturerMaterial",
                fileName ?? "制造商物料导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _manufacturerMaterialRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktManufacturerMaterialExportDto>(),
                sheetName ?? "ManufacturerMaterial",
                fileName ?? "制造商物料导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktManufacturerMaterialExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "ManufacturerMaterial",
            fileName ?? "制造商物料导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建制造商物料查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktManufacturerMaterial, bool>> QueryExpression(TaktManufacturerMaterialQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktManufacturerMaterial>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.VendorCode != null && x.VendorCode.Contains(keywords))
                || (x.VendorShortName != null && x.VendorShortName.Contains(keywords))
                || (x.SupplierCode != null && x.SupplierCode.Contains(keywords))
                || (x.SupplierShortName != null && x.SupplierShortName.Contains(keywords))
                || (x.MaterialType != null && x.MaterialType.Contains(keywords))
                || (x.MaterialGroup != null && x.MaterialGroup.Contains(keywords))
                || (x.InternalMaterialCode != null && x.InternalMaterialCode.Contains(keywords))
                || (x.MaterialCode != null && x.MaterialCode.Contains(keywords))
                || (x.MaterialDescription != null && x.MaterialDescription.Contains(keywords))
                || (x.ManufacturerMaterialCode != null && x.ManufacturerMaterialCode.Contains(keywords))
                || (x.ManufacturerMaterialDescription != null && x.ManufacturerMaterialDescription.Contains(keywords))
                || (x.ManufacturerMaterialSpecification != null && x.ManufacturerMaterialSpecification.Contains(keywords))
                || (x.ExtField != null && x.ExtField.Contains(keywords))
                || (x.Remark != null && x.Remark.Contains(keywords))
            );
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.VendorCode))
        {
            var vendorCode = queryDto.VendorCode;
            exp = exp.And(x => x.VendorCode != null && x.VendorCode.Contains(vendorCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.VendorShortName))
        {
            var vendorShortName = queryDto.VendorShortName;
            exp = exp.And(x => x.VendorShortName != null && x.VendorShortName.Contains(vendorShortName));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SupplierCode))
        {
            var supplierCode = queryDto.SupplierCode;
            exp = exp.And(x => x.SupplierCode != null && x.SupplierCode.Contains(supplierCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SupplierShortName))
        {
            var supplierShortName = queryDto.SupplierShortName;
            exp = exp.And(x => x.SupplierShortName != null && x.SupplierShortName.Contains(supplierShortName));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialType))
        {
            var materialType = queryDto.MaterialType;
            exp = exp.And(x => x.MaterialType != null && x.MaterialType.Contains(materialType));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.MaterialGroup))
        {
            var materialGroup = queryDto.MaterialGroup;
            exp = exp.And(x => x.MaterialGroup != null && x.MaterialGroup.Contains(materialGroup));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.InternalMaterialCode))
        {
            var internalMaterialCode = queryDto.InternalMaterialCode;
            exp = exp.And(x => x.InternalMaterialCode != null && x.InternalMaterialCode.Contains(internalMaterialCode));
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

        if (!string.IsNullOrWhiteSpace(queryDto?.ManufacturerMaterialCode))
        {
            var manufacturerMaterialCode = queryDto.ManufacturerMaterialCode;
            exp = exp.And(x => x.ManufacturerMaterialCode != null && x.ManufacturerMaterialCode.Contains(manufacturerMaterialCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ManufacturerMaterialDescription))
        {
            var manufacturerMaterialDescription = queryDto.ManufacturerMaterialDescription;
            exp = exp.And(x => x.ManufacturerMaterialDescription != null && x.ManufacturerMaterialDescription.Contains(manufacturerMaterialDescription));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ManufacturerMaterialSpecification))
        {
            var manufacturerMaterialSpecification = queryDto.ManufacturerMaterialSpecification;
            exp = exp.And(x => x.ManufacturerMaterialSpecification != null && x.ManufacturerMaterialSpecification.Contains(manufacturerMaterialSpecification));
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
    private static bool HasAnyListQueryFilter(TaktManufacturerMaterialQueryDto? queryDto)
    {
        if (queryDto == null)
        {
            return false;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.KeyWords))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.VendorCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.VendorShortName))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SupplierCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SupplierShortName))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialType))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.MaterialGroup))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.InternalMaterialCode))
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
        if (!string.IsNullOrWhiteSpace(queryDto.ManufacturerMaterialCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ManufacturerMaterialDescription))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ManufacturerMaterialSpecification))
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
}
