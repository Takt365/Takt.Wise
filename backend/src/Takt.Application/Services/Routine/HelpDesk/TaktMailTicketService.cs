// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Routine.HelpDesk
// 文件名称：TaktMailTicketService.cs
// 创建时间：2026-12-10
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件密码应用服务实现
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

namespace Takt.Application.Services.Routine.HelpDesk;

/// <summary>
/// 邮件工单标准 CRUD（扩展能力见 TaktMailTicketOpsService）
/// </summary>
public class TaktMailTicketService : TaktServiceBase, ITaktMailTicketService
{
    private readonly ITaktCompanyRepository<TaktMailTicket> _mailTicketRepository;
    private readonly ITaktMailTicketOpsService _mailTicketOpsService;
    private readonly ITaktUniqueValidator _uniqueValidator;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="mailTicketRepository">邮件工单仓储</param>
    /// <param name="mailTicketOpsService">邮件工单扩展服务</param>
    /// <param name="uniqueValidator">唯一性验证器</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化服务</param>
    public TaktMailTicketService(
        ITaktCompanyRepository<TaktMailTicket> mailTicketRepository,
        ITaktMailTicketOpsService mailTicketOpsService,
        ITaktUniqueValidator uniqueValidator,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _mailTicketRepository = mailTicketRepository;
        _mailTicketOpsService = mailTicketOpsService;
        _uniqueValidator = uniqueValidator;
    }

    /// <summary>
    /// 获取邮件密码列表（分页；无业务查询条件时返回空结果）
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>分页结果</returns>
    public async Task<TaktPagedResult<TaktMailTicketDto>> GetMailTicketListAsync(TaktMailTicketQueryDto queryDto)
    {
        if (!HasAnyListQueryFilter(queryDto))
        {
            return TaktPagedResult<TaktMailTicketDto>.Create(
                new List<TaktMailTicketDto>(),
                0,
                queryDto.PageIndex,
                queryDto.PageSize);
        }
        var predicate = QueryExpression(queryDto);
        var (data, total) = await _mailTicketRepository.GetPagedAsync(
            queryDto.PageIndex,
            queryDto.PageSize,
            predicate);
        return TaktPagedResult<TaktMailTicketDto>.Create(
            data.Adapt<List<TaktMailTicketDto>>(),
            total,
            queryDto.PageIndex,
            queryDto.PageSize);
    }

    /// <summary>
    /// 根据ID获取邮件密码
    /// </summary>
    /// <param name="id">邮件密码ID</param>
    /// <returns>DTO</returns>
    public async Task<TaktMailTicketDto?> GetMailTicketByIdAsync(long id)
    {
        var entity = await _mailTicketRepository.GetByIdAsync(id);
        if (entity == null || entity.TenantCode != CurrentTenantCode || entity.CompanyCode != CurrentCompanyCode)
        {
            return null;
        }
        return entity.Adapt<TaktMailTicketDto>();
    }

    /// <summary>
    /// 获取邮件密码选项列表
    /// </summary>
    /// <param name="plantCode">工厂代码（可选，用于按工厂过滤）</param>
    /// <param name="keyword">搜索关键字（可选，模糊匹配）</param>
    /// <returns>下拉选项</returns>
    public async Task<List<TaktSelectOption>> GetMailTicketOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        EnsureThreeLayerContext();
        var normalizedPlantCode = plantCode?.Trim();
        var normalizedKeyword = keyword?.Trim();
        var predicate = Expressionable.Create<TaktMailTicket>()
            .And(x => x.TenantCode == CurrentTenantCode && x.CompanyCode == CurrentCompanyCode)
            .AndIF(!string.IsNullOrEmpty(normalizedKeyword), x =>
                (x.EmailAddr != null && x.EmailAddr.Contains(normalizedKeyword!)))
            .ToExpression();
        var list = await _mailTicketRepository.GetListAsync(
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
    /// 创建邮件密码
    /// </summary>
    /// <param name="dto">创建DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMailTicketDto> CreateMailTicketAsync(TaktMailTicketCreateDto dto)
    {
        var email = dto.EmailAddr.Trim();
        await EnsureEmailUniqueAsync(email, 0);
        var entity = dto.Adapt<TaktMailTicket>();
        entity.EmailAddr = email;
        // 密码可手工输入或由生成接口生成：统一按 PasswordPolicy 校验复杂度后哈希入库
        _mailTicketOpsService.ValidateMailTicketPasswordPolicy(dto.EmailPassword, email);
        var now = DateTime.Now;
        entity.EmailPasswordHash = TaktEncryptHelper.HashPassword(dto.EmailPassword);
        entity.EmailEffectiveAt = now;
        entity = await _mailTicketRepository.CreateAsync(entity);
        await _mailTicketOpsService.RecordMailTicketHistoryAsync(entity.Id, entity.EmailAddr, entity.EmailPasswordHash);
        return await GetMailTicketByIdAsync(entity.Id) ?? entity.Adapt<TaktMailTicketDto>();
    }

    /// <summary>
    /// 更新邮件密码
    /// </summary>
    /// <param name="id">邮件密码ID</param>
    /// <param name="dto">更新DTO</param>
    /// <returns>DTO</returns>
    public async Task<TaktMailTicketDto> UpdateMailTicketAsync(long id, TaktMailTicketUpdateDto dto)
    {
        var entity = await _mailTicketRepository.GetByIdAsync(id);
        if (entity == null)
        {
            throw new TaktBusinessException("邮件密码不存在");
        }
        var email = dto.EmailAddr.Trim();
        await EnsureEmailUniqueAsync(email, id);
        var oldPassword = entity.EmailPasswordHash;
        var oldEffectiveAt = entity.EmailEffectiveAt;
        dto.Adapt(entity);
        entity.EmailAddr = email;
        var passwordChanged = !string.IsNullOrEmpty(dto.EmailPassword);
        var now = DateTime.Now;
        if (passwordChanged)
        {
            _mailTicketOpsService.ValidateMailTicketPasswordPolicy(dto.EmailPassword, email);
            await _mailTicketOpsService.EnsureMailTicketPasswordNotReusedAsync(id, oldPassword, dto.EmailPassword);
            entity.EmailPasswordHash = TaktEncryptHelper.HashPassword(dto.EmailPassword);
            entity.EmailEffectiveAt = now;
        }
        else
        {
            // 更新时密码留空表示不修改密码：保留原密文与生效时间
            entity.EmailPasswordHash = oldPassword;
            entity.EmailEffectiveAt = oldEffectiveAt;
        }
        await _mailTicketRepository.UpdateAsync(entity);
        if (passwordChanged)
        {
            await _mailTicketOpsService.RecordMailTicketHistoryAsync(entity.Id, entity.EmailAddr, entity.EmailPasswordHash);
        }
        return await GetMailTicketByIdAsync(id) ?? throw new TaktBusinessException("邮件密码不存在");
    }

    /// <summary>
    /// 删除邮件密码
    /// </summary>
    /// <param name="id">邮件密码ID</param>
    /// <returns>任务</returns>
    public async Task DeleteMailTicketByIdAsync(long id)
    {
        var deleted = await _mailTicketRepository.DeleteAsync(id);
        if (!deleted)
        {
            throw new TaktBusinessException("邮件密码不存在或已删除");
        }
    }

    /// <summary>
    /// 批量删除邮件密码
    /// </summary>
    /// <param name="ids">ID列表</param>
    /// <returns>任务</returns>
    public async Task DeleteMailTicketBatchAsync(IEnumerable<long> ids)
    {
        var idList = ids?.Distinct().ToList() ?? new List<long>();
        if (idList.Count == 0)
        {
            return;
        }
        foreach (var id in idList)
        {
            await DeleteMailTicketByIdAsync(id);
        }
    }

    /// <summary>
    /// 获取导入模板
    /// </summary>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] content)> GetMailTicketTemplateAsync(string? sheetName = null, string? fileName = null)
    {
        return await TaktExcelHelper.GenerateTemplateAsync<TaktMailTicketTemplateDto>(
            sheetName ?? "MailTicketTpl",
            fileName ?? "邮件密码导入模板.xlsx");
    }

    /// <summary>
    /// 导入邮件密码
    /// </summary>
    /// <param name="fileStream">Excel 文件流</param>
    /// <param name="sheetName">工作表名称</param>
    /// <returns>导入结果</returns>
    public async Task<(int success, int fail, List<string> errors)> ImportMailTicketAsync(Stream fileStream, string? sheetName = null)
    {
        var errors = new List<string>();
        var success = 0;
        var fail = 0;
        var rows = await TaktExcelHelper.ImportAsync<TaktMailTicketImportDto>(fileStream, sheetName ?? "MailTicketTpl");
        if (rows == null || rows.Count == 0)
        {
            errors.Add("Excel文件中没有数据");
            return (0, 0, errors);
        }
        for (var i = 0; i < rows.Count; i++)
        {
            try
            {
                var row = rows[i];
                var email = row.EmailAddr?.Trim();
                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(row.EmailPassword))
                {
                    throw new TaktBusinessException("邮箱地址和邮箱密码不能为空");
                }
                _mailTicketOpsService.ValidateMailTicketPasswordPolicy(row.EmailPassword, email);
                await EnsureEmailUniqueAsync(email, 0);
                var entity = row.Adapt<TaktMailTicket>();
                var now = DateTime.Now;
                entity.EmailAddr = email;
                entity.EmailPasswordHash = TaktEncryptHelper.HashPassword(row.EmailPassword);
                entity.EmailEffectiveAt = now;
                if (row.EmailExpireDays == null)
                {
                    entity.EmailExpireDays = 180;
                }
                entity = await _mailTicketRepository.CreateAsync(entity);
                await _mailTicketOpsService.RecordMailTicketHistoryAsync(entity.Id, entity.EmailAddr, entity.EmailPasswordHash);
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
    /// 导出邮件密码
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="sheetName">工作表名称</param>
    /// <param name="fileName">文件名</param>
    /// <returns>Excel 文件</returns>
    public async Task<(string fileName, byte[] fileContent)> ExportMailTicketAsync(TaktMailTicketQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var queryDto = query ?? new TaktMailTicketQueryDto();
        if (!HasAnyListQueryFilter(queryDto))
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMailTicketExportDto>(),
                sheetName ?? "MailTicket",
                fileName ?? "邮件密码导出.xlsx");
        }
        var predicate = QueryExpression(queryDto);
        var list = await _mailTicketRepository.GetListAsync(predicate);
        if (list == null || list.Count == 0)
        {
            return await TaktExcelHelper.ExportAsync(
                new List<TaktMailTicketExportDto>(),
                sheetName ?? "MailTicket",
                fileName ?? "邮件密码导出.xlsx");
        }
        var exportData = list.Adapt<List<TaktMailTicketExportDto>>();
        return await TaktExcelHelper.ExportAsync(
            exportData,
            sheetName ?? "MailTicket",
            fileName ?? "邮件密码导出.xlsx");
    }

    // ========================================
    // 密码与唯一性
    // ========================================

    /// <summary>
    /// 校验邮箱地址在当前租户公司内唯一
    /// </summary>
    /// <param name="email">邮箱地址（已去空格）</param>
    /// <param name="excludeId">排除的记录ID（新增传 0）</param>
    /// <returns>任务</returns>
    private async Task EnsureEmailUniqueAsync(string email, long excludeId)
    {
        var exists = await _mailTicketRepository.GetListAsync(x => x.EmailAddr == email && x.Id != excludeId);
        if (exists.Any())
        {
            ThrowBusinessException($"邮箱地址 {email} 已存在");
        }
    }

    // ========================================
    // 查询表达式
    // ========================================

    /// <summary>
    /// 构建邮件密码查询表达式
    /// </summary>
    /// <param name="queryDto">查询DTO</param>
    /// <returns>查询表达式</returns>
    private static Expression<Func<TaktMailTicket, bool>> QueryExpression(TaktMailTicketQueryDto? queryDto)
    {
        var exp = Expressionable.Create<TaktMailTicket>();

        if (!string.IsNullOrWhiteSpace(queryDto?.KeyWords))
        {
            var keywords = queryDto.KeyWords!.Trim();
            exp = exp.And(x =>
                (x.CultureCode != null && x.CultureCode.Contains(keywords))
                || (x.PlantCode != null && x.PlantCode.Contains(keywords))
                || (x.EmailAddr != null && x.EmailAddr.Contains(keywords))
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

        if (!string.IsNullOrWhiteSpace(queryDto?.EmailAddr))
        {
            var email = queryDto.EmailAddr;
            exp = exp.And(x => x.EmailAddr != null && x.EmailAddr.Contains(email));
        }

        if (queryDto?.EmailExpireDays.HasValue == true)
        {
            var emailExpireDays = queryDto.EmailExpireDays.Value;
            exp = exp.And(x => x.EmailExpireDays == emailExpireDays);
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

        if (queryDto?.EmailEffectiveAtStart.HasValue == true)
        {
            var emailEffectiveAtStart = queryDto.EmailEffectiveAtStart.Value;
            exp = exp.And(x => x.EmailEffectiveAt >= emailEffectiveAtStart);
        }

        if (queryDto?.EmailEffectiveAtEnd.HasValue == true)
        {
            var emailEffectiveAtEnd = queryDto.EmailEffectiveAtEnd.Value;
            exp = exp.And(x => x.EmailEffectiveAt <= emailEffectiveAtEnd);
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
    private static bool HasAnyListQueryFilter(TaktMailTicketQueryDto? queryDto)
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
        if (!string.IsNullOrWhiteSpace(queryDto.EmailAddr))
        {
            return true;
        }
        if (queryDto.EmailExpireDays.HasValue)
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
        if (queryDto.EmailEffectiveAtStart.HasValue || queryDto.EmailEffectiveAtEnd.HasValue)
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
