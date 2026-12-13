// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Routine.HelpDesk
// 文件名称：TaktMailTicketHistoryService.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件密码历史应用服务实现
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using SqlSugar;
using Takt.Application.Dtos.Routine.HelpDesk;
using Takt.Domain.Entities.Routine.HelpDesk;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Exceptions;
using Takt.Shared.Helpers;
using Takt.Shared.Models;
using Takt.Shared.Options;

namespace Takt.Application.Services.Routine.HelpDesk;

/// <summary>
/// 邮件密码历史应用服务
/// </summary>
public class TaktMailTicketHistoryService : TaktServiceBase, ITaktMailTicketHistoryService
{
    private readonly ITaktCompanyRepository<TaktMailTicketHistory> _mailTicketHistoryRepository;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mailTicketHistoryRepository">邮件密码历史仓储</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMailTicketHistoryService(
        ITaktCompanyRepository<TaktMailTicketHistory> mailTicketHistoryRepository,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _mailTicketHistoryRepository = mailTicketHistoryRepository;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取邮件密码历史列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMailTicketHistoryDto>> GetMailTicketHistoryListAsync(TaktMailTicketHistoryQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMailTicketHistoryDto>.Create(
                new List<TaktMailTicketHistoryDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _mailTicketHistoryRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMailTicketHistoryDto>.Create(
            data.Adapt<List<TaktMailTicketHistoryDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取邮件密码历史
    /// </summary>
    /// <param name="id">邮件密码历史ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMailTicketHistoryDto?> GetMailTicketHistoryByIdAsync(long id)
    {
        var entity = await _mailTicketHistoryRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktMailTicketHistoryDto>();
    }

    /// <summary>
    /// 获取邮件密码历史选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMailTicketHistoryOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktMailTicketHistory>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.EmailAddr != null && x.EmailAddr.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _mailTicketHistoryRepository.GetListAsync(
            predicate,
            x => x.EmailAddr ?? string.Empty,
            false);
        return list.Select(e => new TaktSelectOption
        {
            DictValue = e.EmailAddr,
            DictLabel = e.EmailAddr,
        }).ToList();
    }

    /// <summary>
    /// 创建邮件密码历史
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMailTicketHistoryDto> CreateMailTicketHistoryAsync(TaktMailTicketHistoryCreateDto dto)
    {
        var entity = dto.Adapt<TaktMailTicketHistory>();
        entity = await _mailTicketHistoryRepository.CreateAsync(entity);
        return await GetMailTicketHistoryByIdAsync(entity.Id) ?? entity.Adapt<TaktMailTicketHistoryDto>();
    }

    /// <summary>
    /// 更新邮件密码历史
    /// </summary>
    /// <param name="id">邮件密码历史ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMailTicketHistoryDto> UpdateMailTicketHistoryAsync(long id, TaktMailTicketHistoryUpdateDto dto)
    {
        var entity = await _mailTicketHistoryRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("邮件密码历史不存在");
        }
        dto.Adapt(entity);
        await _mailTicketHistoryRepository.UpdateAsync(entity);
        return await GetMailTicketHistoryByIdAsync(id) ?? throw new TaktBusinessException("邮件密码历史不存在");
    }

    /// <summary>
    /// 删除邮件密码历史
    /// </summary>
    /// <param name="id">邮件密码历史ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMailTicketHistoryByIdAsync(long id)
    {
        var deleted = await _mailTicketHistoryRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("邮件密码历史不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除邮件密码历史
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMailTicketHistoryBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMailTicketHistoryByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMailTicketHistoryTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMailTicketHistoryTemplateDto>(
            sheetName ?? "MailTicketHistoryTpl",
            fileName ?? "邮件密码历史导入模板.xlsx");
    }

    /// <summary>
    /// 导入邮件密码历史
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMailTicketHistoryAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMailTicketHistoryImportDto>(fileStream, sheetName ?? "MailTicketHistoryTpl");
        if (rows == null || rows.Count == 0)
        {
            errors.Add("Excel文件中没有数据");
            return (0, 0, errors);
        }
        for (var i = 0; i < rows.Count; i++)
        {
            try
            {
                var entity = rows[i].Adapt<TaktMailTicketHistory>();
                await _mailTicketHistoryRepository.CreateAsync(entity);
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
    /// 导出邮件密码历史
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMailTicketHistoryAsync(TaktMailTicketHistoryQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktMailTicketHistoryQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMailTicketHistoryExportDto>(),
                sheetName ?? "MailTicketHistory",
                fileName ?? "邮件密码历史导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _mailTicketHistoryRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMailTicketHistoryExportDto>(),
                sheetName ?? "MailTicketHistory",
                fileName ?? "邮件密码历史导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktMailTicketHistoryExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "MailTicketHistory",
            fileName ?? "邮件密码历史导出.xlsx");
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建邮件密码历史查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMailTicketHistory, bool>> QueryExpression(TaktMailTicketHistoryQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMailTicketHistory>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.EmailAddr != null && x.EmailAddr.Contains(keywords))
                || (x.EmailPasswordHash != null && x.EmailPasswordHash.Contains(keywords))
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

        if (queryDto?.MailTicketId.HasValue == true)
        {
            var mailTicketId = queryDto.MailTicketId.Value;
            exp = exp.And(x => x.MailTicketId == mailTicketId);
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.EmailAddr))
        {
            var emailAddr = queryDto.EmailAddr;
            exp = exp.And(x => x.EmailAddr != null && x.EmailAddr.Contains(emailAddr));
        }

        if (!string.IsNullOrWhiteSpace(queryDto?.EmailPasswordHash))
        {
            var emailPasswordHash = queryDto.EmailPasswordHash;
            exp = exp.And(x => x.EmailPasswordHash != null && x.EmailPasswordHash.Contains(emailPasswordHash));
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
    private static bool HasAnyListQueryFilter(TaktMailTicketHistoryQueryDto? queryDto)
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
        if (queryDto.MailTicketId.HasValue)
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.EmailAddr))
        {
            return true;
        }
        if (!string.IsNullOrWhiteSpace(queryDto.EmailPasswordHash))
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
