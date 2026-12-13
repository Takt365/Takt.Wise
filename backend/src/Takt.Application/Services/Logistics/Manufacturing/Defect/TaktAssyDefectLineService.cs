// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Defect
// 文件名称：TaktAssyDefectLineService.cs
// 创建时间：2026-08-22
// 创建人：Takt365(Cursor AI)
// 功能描述：组立不良明细应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Logistics.Manufacturing.Defect;
using Takt.Domain.Entities.Logistics.Manufacturing.Defect;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Defect;

/// <summary>
/// 组立不良明细应用服务
/// </summary>
public class TaktAssyDefectLineService : TaktServiceBase, ITaktAssyDefectLineService
{
    private readonly ITaktCompanyRepository<TaktAssyDefectLine> _assyDefectLineRepository;
    private readonly ITaktCompanyRepository<TaktAssyDefectHeader> _assyDefectHeaderRepository;
    private readonly ITaktLineNumberGenerator _lineNumberGenerator;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="assyDefectLineRepository">组立不良明细仓储</param>
    /// <param name="assyDefectHeaderRepository">组立不良日报仓储</param>
    /// <param name="lineNumberGenerator">明细行号生成器</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktAssyDefectLineService(
        ITaktCompanyRepository<TaktAssyDefectLine> assyDefectLineRepository,
        ITaktCompanyRepository<TaktAssyDefectHeader> assyDefectHeaderRepository,
        ITaktLineNumberGenerator lineNumberGenerator,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _assyDefectLineRepository = assyDefectLineRepository;
        _assyDefectHeaderRepository = assyDefectHeaderRepository;
        _lineNumberGenerator = lineNumberGenerator;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取组立不良明细列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktAssyDefectLineDto>> GetAssyDefectLineListAsync(TaktAssyDefectLineQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktAssyDefectLineDto>.Create(
                new List<TaktAssyDefectLineDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _assyDefectLineRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktAssyDefectLineDto>.Create(
            data.Adapt<List<TaktAssyDefectLineDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取组立不良明细
    /// </summary>
    /// <param name="id">组立不良明细ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktAssyDefectLineDto?> GetAssyDefectLineByIdAsync(long id)
    {
        var entity = await _assyDefectLineRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktAssyDefectLineDto>();
    }

    /// <summary>
    /// 获取组立不良明细选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetAssyDefectLineOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var list = await _assyDefectLineRepository.GetListAsync(
            x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.IsObsolete == 0,
            x => x.ProdOrderCode ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.ProdOrderCode,
            DictLabel = e.ProdOrderCode,
        }).ToList();
    }

    /// <summary>
    /// 创建组立不良明细
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktAssyDefectLineDto> CreateAssyDefectLineAsync(TaktAssyDefectLineCreateDto dto)
    {
        var entity = dto.Adapt<TaktAssyDefectLine>();
        entity.IsObsolete = 0;
        await StampAssyDefectLineAssyDefectHeaderAsync(entity, dto);
        var isUnique_ix_takt_logistics_manufacturing_defect_assy_line_unique = await _uniqueValidator.IsUniqueAsync(
            _assyDefectLineRepository,
            x => x.AssyDefectHeaderId == entity.AssyDefectHeaderId
                && x.LineNumber == entity.LineNumber);
        if (!isUnique_ix_takt_logistics_manufacturing_defect_assy_line_unique)
        {
            throw new TaktBusinessException("组立不良明细的AssyDefectHeaderId、LineNumber已存在");
        }
        if (entity.LineNumber <= 0)
        {
            var maxLine = await _assyDefectLineRepository.GetMaxIntAsync(
                x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.AssyDefectHeaderId == entity.AssyDefectHeaderId,
                x => x.LineNumber);
            var businessCode = entity.AssyDefectHeaderId.ToString();
            entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
        }
        entity = await _assyDefectLineRepository.CreateAsync(entity);
        return await GetAssyDefectLineByIdAsync(entity.Id) ?? entity.Adapt<TaktAssyDefectLineDto>();
    }

    /// <summary>
    /// 更新组立不良明细
    /// </summary>
    /// <param name="id">组立不良明细ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktAssyDefectLineDto> UpdateAssyDefectLineAsync(long id, TaktAssyDefectLineUpdateDto dto)
    {
        var entity = await _assyDefectLineRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("组立不良明细不存在");
        }
        dto.Adapt(entity);
        await StampAssyDefectLineAssyDefectHeaderAsync(entity, dto);
        var isUnique_ix_takt_logistics_manufacturing_defect_assy_line_unique = await _uniqueValidator.IsUniqueAsync(
            _assyDefectLineRepository,
            x => x.AssyDefectHeaderId == entity.AssyDefectHeaderId
                && x.LineNumber == entity.LineNumber,
            id);
        if (!isUnique_ix_takt_logistics_manufacturing_defect_assy_line_unique)
        {
            throw new TaktBusinessException("组立不良明细的AssyDefectHeaderId、LineNumber已存在");
        }
        await _assyDefectLineRepository.UpdateAsync(entity);
        return await GetAssyDefectLineByIdAsync(id) ?? throw new TaktBusinessException("组立不良明细不存在");
    }

    /// <summary>
    /// 删除组立不良明细
    /// </summary>
    /// <param name="id">组立不良明细ID</param>
    /// <returns>任务</returns>
    public async Task DeleteAssyDefectLineByIdAsync(long id)
    {
        var entity = await _assyDefectLineRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("组立不良明细不存在或已删除");
        }
        if (entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("组立不良明细不存在或已删除");
        }
        if (entity.IsObsolete == 1)
        {
            throw new TaktBusinessException("组立不良明细已作废");
        }
        entity.IsObsolete = 1;
        await _assyDefectLineRepository.UpdateAsync(entity);
    }

    /// <summary>
    /// 批量删除组立不良明细
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteAssyDefectLineBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteAssyDefectLineByIdAsync(id);
        }
    }

    /// <summary>
    /// 更新组立不良明细作废状态
    /// </summary>
    /// <param name="dto">作废DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktAssyDefectLineDto> UpdateAssyDefectLineObsoleteAsync(TaktAssyDefectLineObsoleteDto dto)
    {
        var entity = await _assyDefectLineRepository.GetByIdAsync(dto.AssyDefectLineId);
        if (entity == null)
        {
            throw new TaktBusinessException("组立不良明细不存在");
        }
        if (entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            throw new TaktBusinessException("组立不良明细不存在");
        }
        entity.IsObsolete = dto.IsObsolete;
        await _assyDefectLineRepository.UpdateAsync(entity);
        return await GetAssyDefectLineByIdAsync(dto.AssyDefectLineId) ?? throw new TaktBusinessException("组立不良明细不存在");
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetAssyDefectLineTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktAssyDefectLineTemplateDto>(
            sheetName ?? "AssyDefectLineTpl",
            fileName ?? "组立不良明细导入模板.xlsx");
    }

    /// <summary>
    /// 导入组立不良明细
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportAssyDefectLineAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktAssyDefectLineImportDto>(fileStream, sheetName ?? "AssyDefectLineTpl");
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
                var entity = rows[i].Adapt<TaktAssyDefectLine>();
                var importDto = rows[i].Adapt<TaktAssyDefectLineCreateDto>();
                await StampAssyDefectLineAssyDefectHeaderAsync(entity, importDto);
                var importKey = $"{entity.AssyDefectHeaderId}|{entity.LineNumber}";
                if (!importSeenKeys.Add(importKey))
                {
                    throw new TaktBusinessException("与Excel中其他行重复（AssyDefectHeaderId、LineNumber）");
                }
                var isUnique_ix_takt_logistics_manufacturing_defect_assy_line_unique = await _uniqueValidator.IsUniqueAsync(
                    _assyDefectLineRepository,
                    x => x.AssyDefectHeaderId == entity.AssyDefectHeaderId
                        && x.LineNumber == entity.LineNumber);
                if (!isUnique_ix_takt_logistics_manufacturing_defect_assy_line_unique)
                {
                    throw new TaktBusinessException("组立不良明细的AssyDefectHeaderId、LineNumber已存在");
                }
                if (entity.LineNumber <= 0)
                {
                    var maxLine = await _assyDefectLineRepository.GetMaxIntAsync(
                        x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode && x.AssyDefectHeaderId == entity.AssyDefectHeaderId,
                        x => x.LineNumber);
                    var businessCode = entity.AssyDefectHeaderId.ToString();
                    entity.LineNumber = _lineNumberGenerator.GenerateNext(businessCode, maxLine);
                }
                await _assyDefectLineRepository.CreateAsync(entity);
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
    /// 导出组立不良明细
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportAssyDefectLineAsync(TaktAssyDefectLineQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktAssyDefectLineQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktAssyDefectLineExportDto>(),
                sheetName ?? "AssyDefectLine",
                fileName ?? "组立不良明细导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _assyDefectLineRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktAssyDefectLineExportDto>(),
                sheetName ?? "AssyDefectLine",
                fileName ?? "组立不良明细导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktAssyDefectLineExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "AssyDefectLine",
            fileName ?? "组立不良明细导出.xlsx");
    }

    // ========================================
    // 主表外键同步（ManyToOne）
    // ========================================

    /// <summary>
    /// 同步组立不良明细主表外键（ManyToOne → 组立不良日报）
    /// </summary>
    /// <param name="entity">当前实体</param>
    /// <param name="dto">创建 DTO</param>
    /// <returns>任务</returns>
    private async Task StampAssyDefectLineAssyDefectHeaderAsync(TaktAssyDefectLine entity, TaktAssyDefectLineCreateDto dto)
    {
        if (dto.AssyDefectHeaderId <= 0)
        {
            return;
        }
        var master = await _assyDefectHeaderRepository.GetByIdAsync(dto.AssyDefectHeaderId);
        if (master == null)
        {
            throw new TaktBusinessException("组立不良日报不存在");
        }
        entity.AssyDefectHeaderId = master.Id;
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
        if (string.IsNullOrEmpty(entity.ProdOrderCode))
        {
            entity.ProdOrderCode = master.ProdOrderCode;
        }
    }
    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建组立不良明细查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktAssyDefectLine, bool>> QueryExpression(TaktAssyDefectLineQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktAssyDefectLine>();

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
                || (x.ProdOrderCode != null && x.ProdOrderCode.Contains(keywords))
                || (x.DefectCategory != null && x.DefectCategory.Contains(keywords))
                || (x.RandomCardCode != null && x.RandomCardCode.Contains(keywords))
                || (x.OccurrenceEngineering != null && x.OccurrenceEngineering.Contains(keywords))
                || (x.TestStep != null && x.TestStep.Contains(keywords))
                || (x.DefectSymptom != null && x.DefectSymptom.Contains(keywords))
                || (x.DefectLocation != null && x.DefectLocation.Contains(keywords))
                || (x.DefectReason != null && x.DefectReason.Contains(keywords))
                || (x.RepairOperatorName != null && x.RepairOperatorName.Contains(keywords))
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

        if (queryDto?.AssyDefectHeaderId.HasValue == true)
        {
            var assyDefectHeaderId = queryDto.AssyDefectHeaderId.Value;
            exp = exp.And(x => x.AssyDefectHeaderId == assyDefectHeaderId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.ProdOrderCode))
        {
            var prodOrderCode = queryDto.ProdOrderCode;
            exp = exp.And(x => x.ProdOrderCode != null && x.ProdOrderCode.Contains(prodOrderCode));
        }

        if (queryDto?.ProdActualQty.HasValue == true)
        {
            var prodActualQty = queryDto.ProdActualQty.Value;
            exp = exp.And(x => x.ProdActualQty == prodActualQty);
        }

        if (queryDto?.GoodQuantity.HasValue == true)
        {
            var goodQuantity = queryDto.GoodQuantity.Value;
            exp = exp.And(x => x.GoodQuantity == goodQuantity);
        }

        if (queryDto?.LineNumber.HasValue == true)
        {
            var lineNumber = queryDto.LineNumber.Value;
            exp = exp.And(x => x.LineNumber == lineNumber);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DefectCategory))
        {
            var defectCategory = queryDto.DefectCategory;
            exp = exp.And(x => x.DefectCategory != null && x.DefectCategory.Contains(defectCategory));
        }

        if (queryDto?.DefectQty.HasValue == true)
        {
            var defectQty = queryDto.DefectQty.Value;
            exp = exp.And(x => x.DefectQty == defectQty);
        }

        if (queryDto?.CumulativeDefectQty.HasValue == true)
        {
            var cumulativeDefectQty = queryDto.CumulativeDefectQty.Value;
            exp = exp.And(x => x.CumulativeDefectQty == cumulativeDefectQty);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.RandomCardCode))
        {
            var randomCardCode = queryDto.RandomCardCode;
            exp = exp.And(x => x.RandomCardCode != null && x.RandomCardCode.Contains(randomCardCode));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.OccurrenceEngineering))
        {
            var occurrenceEngineering = queryDto.OccurrenceEngineering;
            exp = exp.And(x => x.OccurrenceEngineering != null && x.OccurrenceEngineering.Contains(occurrenceEngineering));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.TestStep))
        {
            var testStep = queryDto.TestStep;
            exp = exp.And(x => x.TestStep != null && x.TestStep.Contains(testStep));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DefectSymptom))
        {
            var defectSymptom = queryDto.DefectSymptom;
            exp = exp.And(x => x.DefectSymptom != null && x.DefectSymptom.Contains(defectSymptom));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DefectLocation))
        {
            var defectLocation = queryDto.DefectLocation;
            exp = exp.And(x => x.DefectLocation != null && x.DefectLocation.Contains(defectLocation));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.DefectReason))
        {
            var defectReason = queryDto.DefectReason;
            exp = exp.And(x => x.DefectReason != null && x.DefectReason.Contains(defectReason));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.RepairOperatorName))
        {
            var repairOperator = queryDto.RepairOperatorName;
            exp = exp.And(x => x.RepairOperatorName != null && x.RepairOperatorName.Contains(repairOperator));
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
    private static bool HasAnyListQueryFilter(TaktAssyDefectLineQueryDto? queryDto)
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
        if (queryDto.AssyDefectHeaderId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.ProdOrderCode))
        {
            return true;
        }
        if (queryDto.ProdActualQty.HasValue)
        {
            return true;
        }
        if (queryDto.GoodQuantity.HasValue)
        {
            return true;
        }
        if (queryDto.LineNumber.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DefectCategory))
        {
            return true;
        }
        if (queryDto.DefectQty.HasValue)
        {
            return true;
        }
        if (queryDto.CumulativeDefectQty.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.RandomCardCode))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.OccurrenceEngineering))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.TestStep))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DefectSymptom))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DefectLocation))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.DefectReason))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.RepairOperatorName))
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
