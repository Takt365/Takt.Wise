// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktSourceEcLineService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：设变来源子应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.EngineeringChange;
using Takt.Domain.Entities.Logistics.Manufacturing.EngineeringChange;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.EngineeringChange;

/// <summary>
/// 设变来源子应用服务
/// </summary>
public class TaktSourceEcLineService : TaktServiceBase, ITaktSourceEcLineService
{
    private readonly ITaktCompanyRepository<TaktSourceEcLine> _sourceEcLineRepository;
    private readonly ITaktCompanyRepository<TaktSourceEcHeader> _sourceEcHeaderRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="sourceEcLineRepository">设变来源子仓储</param>
    /// <param name="sourceEcHeaderRepository">设变来源主仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktSourceEcLineService(
        ITaktCompanyRepository<TaktSourceEcLine> sourceEcLineRepository,
        ITaktCompanyRepository<TaktSourceEcHeader> sourceEcHeaderRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _sourceEcLineRepository = sourceEcLineRepository;
        _sourceEcHeaderRepository = sourceEcHeaderRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取设变来源子列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktSourceEcLineDto>> GetSourceEcLineListAsync(TaktSourceEcLineQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktSourceEcLineDto>.Create(
                new List<TaktSourceEcLineDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _sourceEcLineRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktSourceEcLineDto>.Create(
            data.Adapt<List<TaktSourceEcLineDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取设变来源子
    /// </summary>
    /// <param name="id">设变来源子ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktSourceEcLineDto?> GetSourceEcLineByIdAsync(long id)
    {
        var entity = await _sourceEcLineRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktSourceEcLineDto>();
    }

    /// <summary>
    /// 获取设变来源子选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetSourceEcLineOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _sourceEcLineRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode,
            x => x.SourceOldMaterialDescription ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.SourceOldMaterialCode ?? string.Empty,
            DictLabel = e.SourceOldMaterialDescription ?? e.SourceOldMaterialCode ?? string.Empty,
        }).ToList();
    }

    /// <summary>
    /// 创建设变来源子
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSourceEcLineDto> CreateSourceEcLineAsync(TaktSourceEcLineCreateDto dto)
    {
        var entity = dto.Adapt<TaktSourceEcLine>();
        entity.IsObsolete = 0;
        await StampSourceEcLineSourceEcHeaderAsync(entity, dto);
        var isUnique_ix_takt_logistics_manufacturing_ec_source_detail_line_unique = await _uniqueValidator.IsUniqueAsync(
            _sourceEcLineRepository,
            x => x.SourceEcHeaderId == entity.SourceEcHeaderId
                && x.SourceRootMaterialCode == entity.SourceRootMaterialCode
                && x.LineNumber == entity.LineNumber);
        if (!isUnique_ix_takt_logistics_manufacturing_ec_source_detail_line_unique)
        {
            throw new TaktBusinessException("设变来源子的SourceEcHeaderId、SourceRootMaterialCode、LineNumber已存在");
        }
        if (entity.LineNumber <= 0)
        {
            var maxLine = await _sourceEcLineRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode
                    && x.CompanyCode == CurrentCompanyCode
                    && x.SourceEcHeaderId == entity.SourceEcHeaderId
                    && x.SourceRootMaterialCode == entity.SourceRootMaterialCode,
                x => x.LineNumber);
            var businessCode = !string.IsNullOrWhiteSpace(entity.SourceEcCode) ? entity.SourceEcCode : entity.SourceEcHeaderId.ToString();
            entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
        }
        entity = await _sourceEcLineRepository.CreateAsync(entity);
        return await GetSourceEcLineByIdAsync(entity.Id) ?? entity.Adapt<TaktSourceEcLineDto>();
    }

    /// <summary>
    /// 更新设变来源子
    /// </summary>
    /// <param name="id">设变来源子ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSourceEcLineDto> UpdateSourceEcLineAsync(long id, TaktSourceEcLineUpdateDto dto)
    {
        var entity = await _sourceEcLineRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("设变来源子不存在");
        }
        dto.Adapt(entity);
        await StampSourceEcLineSourceEcHeaderAsync(entity, dto);
        var isUnique_ix_takt_logistics_manufacturing_ec_source_detail_line_unique = await _uniqueValidator.IsUniqueAsync(
            _sourceEcLineRepository,
            x => x.SourceEcHeaderId == entity.SourceEcHeaderId
                && x.SourceRootMaterialCode == entity.SourceRootMaterialCode
                && x.LineNumber == entity.LineNumber,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_ec_source_detail_line_unique)
        {
            throw new TaktBusinessException("设变来源子的SourceEcHeaderId、SourceRootMaterialCode、LineNumber已存在");
        }
        await _sourceEcLineRepository.UpdateAsync(entity);
        return await GetSourceEcLineByIdAsync(id) ?? throw new TaktBusinessException("设变来源子不存在");
    }

    /// <summary>
    /// 删除设变来源子
    /// </summary>
    /// <param name="id">设变来源子ID</param>
    /// <returns>任务</returns>
    public async Task DeleteSourceEcLineByIdAsync(long id)
    {
        var entity = await _sourceEcLineRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("设变来源子不存在或已删除");
        }
        if (entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("设变来源子不存在或已删除");
        }
        if (entity.IsObsolete == 1)
        {
            throw new TaktBusinessException("设变来源子已作废");
        }
        entity.IsObsolete = 1;
        await _sourceEcLineRepository.UpdateAsync(entity);
    }

    /// <summary>
    /// 批量删除设变来源子
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteSourceEcLineBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteSourceEcLineByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新设变来源子作废状态
    /// </summary>
    /// <param name="dto">作废DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktSourceEcLineDto> UpdateSourceEcLineObsoleteAsync(TaktSourceEcLineObsoleteDto dto)
    {
        var entity = await _sourceEcLineRepository.GetByIdAsync(dto.SourceEcLineId);
        if (entity == null)
        {
            throw new TaktBusinessException("设变来源子不存在");
        }
        if (entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("设变来源子不存在");
        }
        entity.IsObsolete = dto.IsObsolete;
        await _sourceEcLineRepository.UpdateAsync(entity);
        return await GetSourceEcLineByIdAsync(dto.SourceEcLineId) ?? throw new TaktBusinessException("设变来源子不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetSourceEcLineTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktSourceEcLineTemplateDto>(
            sheetName ?? "设变来源子导入模板",
            fileName ?? "设变来源子导入模板.xlsx");
    }

    /// <summary>
    /// 导入设变来源子
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportSourceEcLineAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktSourceEcLineImportDto>(fileStream, sheetName ?? "设变来源子导入模板");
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
                var entity = rows[i].Adapt<TaktSourceEcLine>();
                var importDto = rows[i].Adapt<TaktSourceEcLineCreateDto>();
                await StampSourceEcLineSourceEcHeaderAsync(entity, importDto);
                var importKey = $"{entity.SourceEcHeaderId}|{entity.SourceRootMaterialCode}|{entity.LineNumber}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（SourceEcHeaderId、SourceRootMaterialCode、LineNumber）");
                }
                var isUnique_ix_takt_logistics_manufacturing_ec_source_detail_line_unique = await _uniqueValidator.IsUniqueAsync(
                    _sourceEcLineRepository,
                    x => x.SourceEcHeaderId == entity.SourceEcHeaderId
                        && x.SourceRootMaterialCode == entity.SourceRootMaterialCode
                        && x.LineNumber == entity.LineNumber);
                if (!isUnique_ix_takt_logistics_manufacturing_ec_source_detail_line_unique)
                {
                    throw new TaktBusinessException("设变来源子的SourceEcHeaderId、SourceRootMaterialCode、LineNumber已存在");
                }
                if (entity.LineNumber <= 0)
                {
                    var maxLine = await _sourceEcLineRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode
                            && x.CompanyCode == CurrentCompanyCode
                            && x.SourceEcHeaderId == entity.SourceEcHeaderId
                            && x.SourceRootMaterialCode == entity.SourceRootMaterialCode,
                        x => x.LineNumber);
                    var businessCode = !string.IsNullOrWhiteSpace(entity.SourceEcCode) ? entity.SourceEcCode : entity.SourceEcHeaderId.ToString();
                    entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
                }
                await _sourceEcLineRepository.CreateAsync(entity);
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
    /// 导出设变来源子
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportSourceEcLineAsync(TaktSourceEcLineQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktSourceEcLineQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSourceEcLineExportDto>(),
                sheetName ?? "设变来源子数据",
                fileName ?? "设变来源子导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _sourceEcLineRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktSourceEcLineExportDto>(),
                sheetName ?? "设变来源子数据",
                fileName ?? "设变来源子导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktSourceEcLineExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "设变来源子数据",
            fileName ?? "设变来源子导出.xlsx");
    }

    // ========================================
    // 主表外键同步（ManyToOne）
    // ========================================

    /// <summary>
    /// 同步设变来源子主表外键（ManyToOne → 设变来源主）
    /// </summary>
    /// <param name="entity">当前实体</param>
    /// <param name="dto">创建 DTO</param>
    /// <returns>任务</returns>
    private async Task StampSourceEcLineSourceEcHeaderAsync(TaktSourceEcLine entity, TaktSourceEcLineCreateDto dto)
    {
        if (dto.SourceEcHeaderId <= 0)
        {
            return;
        }
        var master = await _sourceEcHeaderRepository.GetByIdAsync(dto.SourceEcHeaderId);
        if (master == null)
        {
            throw new TaktBusinessException("设变来源主不存在");
        }
        entity.SourceEcHeaderId = master.Id;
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
        if (string.IsNullOrEmpty(entity.SourceEcCode))
        {
            entity.SourceEcCode = master.SourceEcCode;
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建设变来源子查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktSourceEcLine, bool>> QueryExpression(TaktSourceEcLineQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktSourceEcLine>();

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
                || (x.SourceEcCode != null && x.SourceEcCode.Contains(keywords))
                || (x.SourceRootMaterialCode != null && x.SourceRootMaterialCode.Contains(keywords))
                || (x.SourceParentMaterialCode != null && x.SourceParentMaterialCode.Contains(keywords))
                || (x.SourceOldMaterialCode != null && x.SourceOldMaterialCode.Contains(keywords))
                || (x.SourceOldMaterialDescription != null && x.SourceOldMaterialDescription.Contains(keywords))
                || (x.SourceOldItemPosition != null && x.SourceOldItemPosition.Contains(keywords))
                || (x.SourceNewMaterialCode != null && x.SourceNewMaterialCode.Contains(keywords))
                || (x.SourceNewMaterialDescription != null && x.SourceNewMaterialDescription.Contains(keywords))
                || (x.SourceNewItemPosition != null && x.SourceNewItemPosition.Contains(keywords))
                || (x.SourceBomCode != null && x.SourceBomCode.Contains(keywords))
                || (x.SourceCompatibility != null && x.SourceCompatibility.Contains(keywords))
                || (x.Source2ndVendor != null && x.Source2ndVendor.Contains(keywords))
                || (x.SourceInstruction != null && x.SourceInstruction.Contains(keywords))
                || (x.SourceOldPartDisposition != null && x.SourceOldPartDisposition.Contains(keywords))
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

        if (queryDto?.SourceEcHeaderId.HasValue == true)
        {
            var sourceEcHeaderId = queryDto.SourceEcHeaderId.Value;
            exp = exp.And(x => x.SourceEcHeaderId == sourceEcHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceEcCode))
        {
            var sourceEcCode = queryDto.SourceEcCode;
            exp = exp.And(x => x.SourceEcCode != null && x.SourceEcCode.Contains(sourceEcCode));
        }

        if (queryDto?.LineNumber.HasValue == true)
        {
            var lineNumber = queryDto.LineNumber.Value;
            exp = exp.And(x => x.LineNumber == lineNumber);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceRootMaterialCode))
        {
            var sourceRootMaterialCode = queryDto.SourceRootMaterialCode;
            exp = exp.And(x => x.SourceRootMaterialCode != null && x.SourceRootMaterialCode.Contains(sourceRootMaterialCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceParentMaterialCode))
        {
            var sourceParentMaterialCode = queryDto.SourceParentMaterialCode;
            exp = exp.And(x => x.SourceParentMaterialCode != null && x.SourceParentMaterialCode.Contains(sourceParentMaterialCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceOldMaterialCode))
        {
            var sourceOldMaterialCode = queryDto.SourceOldMaterialCode;
            exp = exp.And(x => x.SourceOldMaterialCode != null && x.SourceOldMaterialCode.Contains(sourceOldMaterialCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceOldMaterialDescription))
        {
            var sourceOldMaterialDescription = queryDto.SourceOldMaterialDescription;
            exp = exp.And(x => x.SourceOldMaterialDescription != null && x.SourceOldMaterialDescription.Contains(sourceOldMaterialDescription));
        }

        if (queryDto?.SourceOldUsageQuantity.HasValue == true)
        {
            var sourceOldUsageQuantity = queryDto.SourceOldUsageQuantity.Value;
            exp = exp.And(x => x.SourceOldUsageQuantity == sourceOldUsageQuantity);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceOldItemPosition))
        {
            var sourceOldItemPosition = queryDto.SourceOldItemPosition;
            exp = exp.And(x => x.SourceOldItemPosition != null && x.SourceOldItemPosition.Contains(sourceOldItemPosition));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceNewMaterialCode))
        {
            var sourceNewMaterialCode = queryDto.SourceNewMaterialCode;
            exp = exp.And(x => x.SourceNewMaterialCode != null && x.SourceNewMaterialCode.Contains(sourceNewMaterialCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceNewMaterialDescription))
        {
            var sourceNewMaterialDescription = queryDto.SourceNewMaterialDescription;
            exp = exp.And(x => x.SourceNewMaterialDescription != null && x.SourceNewMaterialDescription.Contains(sourceNewMaterialDescription));
        }

        if (queryDto?.SourceNewUsageQuantity.HasValue == true)
        {
            var sourceNewUsageQuantity = queryDto.SourceNewUsageQuantity.Value;
            exp = exp.And(x => x.SourceNewUsageQuantity == sourceNewUsageQuantity);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceNewItemPosition))
        {
            var sourceNewItemPosition = queryDto.SourceNewItemPosition;
            exp = exp.And(x => x.SourceNewItemPosition != null && x.SourceNewItemPosition.Contains(sourceNewItemPosition));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceBomCode))
        {
            var sourceBomCode = queryDto.SourceBomCode;
            exp = exp.And(x => x.SourceBomCode != null && x.SourceBomCode.Contains(sourceBomCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceCompatibility))
        {
            var sourceCompatibility = queryDto.SourceCompatibility;
            exp = exp.And(x => x.SourceCompatibility != null && x.SourceCompatibility.Contains(sourceCompatibility));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.Source2ndVendor))
        {
            var source2ndVendor = queryDto.Source2ndVendor;
            exp = exp.And(x => x.Source2ndVendor != null && x.Source2ndVendor.Contains(source2ndVendor));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceInstruction))
        {
            var sourceInstruction = queryDto.SourceInstruction;
            exp = exp.And(x => x.SourceInstruction != null && x.SourceInstruction.Contains(sourceInstruction));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.SourceOldPartDisposition))
        {
            var sourceOldPartDisposition = queryDto.SourceOldPartDisposition;
            exp = exp.And(x => x.SourceOldPartDisposition != null && x.SourceOldPartDisposition.Contains(sourceOldPartDisposition));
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

        if (queryDto?.SourceBomEffectiveDateStart.HasValue == true)
        {
            var sourceBomEffectiveDateStart = queryDto.SourceBomEffectiveDateStart.Value;
            exp = exp.And(x => x.SourceBomEffectiveDate >= sourceBomEffectiveDateStart);
        }

        if (queryDto?.SourceBomEffectiveDateEnd.HasValue == true)
        {
            var sourceBomEffectiveDateEnd = queryDto.SourceBomEffectiveDateEnd.Value;
            exp = exp.And(x => x.SourceBomEffectiveDate <= sourceBomEffectiveDateEnd);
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
    private static bool HasAnyListQueryFilter(TaktSourceEcLineQueryDto? queryDto)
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
        if (queryDto.SourceEcHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceEcCode))
        {
            return true;
        }
        if (queryDto.LineNumber.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceRootMaterialCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceParentMaterialCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceOldMaterialCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceOldMaterialDescription))
        {
            return true;
        }
        if (queryDto.SourceOldUsageQuantity.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceOldItemPosition))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceNewMaterialCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceNewMaterialDescription))
        {
            return true;
        }
        if (queryDto.SourceNewUsageQuantity.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceNewItemPosition))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceBomCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceCompatibility))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.Source2ndVendor))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceInstruction))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.SourceOldPartDisposition))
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
        if (queryDto.SourceBomEffectiveDateStart.HasValue || queryDto.SourceBomEffectiveDateEnd.HasValue)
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
