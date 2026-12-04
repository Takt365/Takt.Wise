// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mps
// 文件名称：TaktMpsReleaseI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktMpsRelease 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Takt.Domain.Entities.Foundation;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mps;

/// <summary>
/// TaktMpsRelease 实体国际化翻译种子（键前缀 entity.mpsrelease.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMpsReleaseI18nSeedData : ITaktSeedDataCoordinator
{
    /// <summary>
    /// 执行顺序（实体翻译种子，位于部门翻译之后）
    /// </summary>
    public int Order => 52;

    /// <summary>
    /// 初始化实体字段翻译种子
    /// </summary>
    public async Task<(int InsertCount, int UpdateCount)> SeedAsync(IServiceProvider serviceProvider, string? tenantCode = null)
    {
        TaktLogger.Information("开始初始化 TaktMpsRelease 实体国际化翻译种子...");

        if (string.IsNullOrEmpty(tenantCode))
        {
            TaktLogger.Warning("租户编码为空，跳过实体国际化翻译种子初始化");
            return (0, 0);
        }

        var repository = serviceProvider.GetRequiredService<ITaktTenantSeedRepository<TaktCultureLine>>();
        var cultureHeaderRepository = serviceProvider.GetRequiredService<ITaktTenantSeedRepository<TaktCultureHeader>>();
        var cultureHeaderIdByCode = (await cultureHeaderRepository.GetListAsync(c => c.TenantCode == tenantCode))
            .ToDictionary(c => c.CultureCode, c => c.Id);
        int insertCount = 0;
        int updateCount = 0;

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 mpsrelease 实体翻译...", tenantCode);

        foreach (var item in GetMpsReleaseTranslations())
        {
            if (!cultureHeaderIdByCode.TryGetValue(item.CultureCode, out var cultureHeaderId))
            {
                TaktLogger.Warning("未找到区域文化 {CultureCode}，跳过翻译 {I18nKey}", item.CultureCode, item.I18nKey);
                continue;
            }

            var (cultureLine, i, u) = await CreateOrUpdateCultureLineAsync(
                repository,
                tenantCode,
                cultureHeaderId,
                item);
            insertCount += i;
            updateCount += u;
        }

        TaktLogger.Information("TaktMpsRelease 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMpsRelease 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.mpsrelease._self / entity.mpsrelease.{{field}}；ResourceGroup=Mps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMpsReleaseTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.mpsrelease._self
            new CultureLineSeedItem("entity.mpsrelease._self", "en-US", "Mps Release Information_us", "实体名称"),
            // entity.mpsrelease._self
            new CultureLineSeedItem("entity.mpsrelease._self", "ja-JP", "MPS 下达信息_jp", "实体名称"),
            // entity.mpsrelease._self
            new CultureLineSeedItem("entity.mpsrelease._self", "zh-CN", "MPS 下达信息", "实体名称"),
            // entity.mpsrelease._self
            new CultureLineSeedItem("entity.mpsrelease._self", "zh-HK", "MPS 下达信息_hk", "实体名称"),

            // entity.mpsrelease.releasecode
            new CultureLineSeedItem("entity.mpsrelease.releasecode", "en-US", "下达编码_us", "下达编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsrelease.releasecode
            new CultureLineSeedItem("entity.mpsrelease.releasecode", "ja-JP", "下达编码_jp", "下达编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsrelease.releasecode
            new CultureLineSeedItem("entity.mpsrelease.releasecode", "zh-CN", "下达编码", "下达编码（租户+公司+工厂内业务唯一）"),
            // entity.mpsrelease.releasecode
            new CultureLineSeedItem("entity.mpsrelease.releasecode", "zh-HK", "下达编码_hk", "下达编码（租户+公司+工厂内业务唯一）"),

            // entity.mpsrelease.mpscode
            new CultureLineSeedItem("entity.mpsrelease.mpscode", "en-US", "MPS编码_us", "MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）"),
            // entity.mpsrelease.mpscode
            new CultureLineSeedItem("entity.mpsrelease.mpscode", "ja-JP", "MPS编码_jp", "MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）"),
            // entity.mpsrelease.mpscode
            new CultureLineSeedItem("entity.mpsrelease.mpscode", "zh-CN", "MPS编码", "MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）"),
            // entity.mpsrelease.mpscode
            new CultureLineSeedItem("entity.mpsrelease.mpscode", "zh-HK", "MPS编码_hk", "MPS 编码（选项 TaktMasterProductionScheduleHeaders/options；DictValue=MpsCode）"),

            // entity.mpsrelease.targettype
            new CultureLineSeedItem("entity.mpsrelease.targettype", "en-US", "下达目标类型_us", "下达目标类型（0=MRP 1=计划订单）"),
            // entity.mpsrelease.targettype
            new CultureLineSeedItem("entity.mpsrelease.targettype", "ja-JP", "下达目标类型_jp", "下达目标类型（0=MRP 1=计划订单）"),
            // entity.mpsrelease.targettype
            new CultureLineSeedItem("entity.mpsrelease.targettype", "zh-CN", "下达目标类型", "下达目标类型（0=MRP 1=计划订单）"),
            // entity.mpsrelease.targettype
            new CultureLineSeedItem("entity.mpsrelease.targettype", "zh-HK", "下达目标类型_hk", "下达目标类型（0=MRP 1=计划订单）"),

            // entity.mpsrelease.releasedat
            new CultureLineSeedItem("entity.mpsrelease.releasedat", "en-US", "下达时间_us", "下达时间"),
            // entity.mpsrelease.releasedat
            new CultureLineSeedItem("entity.mpsrelease.releasedat", "ja-JP", "下达时间_jp", "下达时间"),
            // entity.mpsrelease.releasedat
            new CultureLineSeedItem("entity.mpsrelease.releasedat", "zh-CN", "下达时间", "下达时间"),
            // entity.mpsrelease.releasedat
            new CultureLineSeedItem("entity.mpsrelease.releasedat", "zh-HK", "下达时间_hk", "下达时间"),

            // entity.mpsrelease.releasedbyemployeename
            new CultureLineSeedItem("entity.mpsrelease.releasedbyemployeename", "en-US", "下达人姓名_us", "下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.mpsrelease.releasedbyemployeename
            new CultureLineSeedItem("entity.mpsrelease.releasedbyemployeename", "ja-JP", "下达人姓名_jp", "下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.mpsrelease.releasedbyemployeename
            new CultureLineSeedItem("entity.mpsrelease.releasedbyemployeename", "zh-CN", "下达人姓名", "下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.mpsrelease.releasedbyemployeename
            new CultureLineSeedItem("entity.mpsrelease.releasedbyemployeename", "zh-HK", "下达人姓名_hk", "下达人姓名（冗余：按下达人取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.mpsrelease.linecount
            new CultureLineSeedItem("entity.mpsrelease.linecount", "en-US", "下达行数_us", "下达行数"),
            // entity.mpsrelease.linecount
            new CultureLineSeedItem("entity.mpsrelease.linecount", "ja-JP", "下达行数_jp", "下达行数"),
            // entity.mpsrelease.linecount
            new CultureLineSeedItem("entity.mpsrelease.linecount", "zh-CN", "下达行数", "下达行数"),
            // entity.mpsrelease.linecount
            new CultureLineSeedItem("entity.mpsrelease.linecount", "zh-HK", "下达行数_hk", "下达行数"),

            // entity.mpsrelease.resultstatus
            new CultureLineSeedItem("entity.mpsrelease.resultstatus", "en-US", "结果状态_us", "结果状态（0=失败 1=成功）"),
            // entity.mpsrelease.resultstatus
            new CultureLineSeedItem("entity.mpsrelease.resultstatus", "ja-JP", "结果状态_jp", "结果状态（0=失败 1=成功）"),
            // entity.mpsrelease.resultstatus
            new CultureLineSeedItem("entity.mpsrelease.resultstatus", "zh-CN", "结果状态", "结果状态（0=失败 1=成功）"),
            // entity.mpsrelease.resultstatus
            new CultureLineSeedItem("entity.mpsrelease.resultstatus", "zh-HK", "结果状态_hk", "结果状态（0=失败 1=成功）"),

            // entity.mpsrelease.resultmessage
            new CultureLineSeedItem("entity.mpsrelease.resultmessage", "en-US", "结果说明_us", "结果说明"),
            // entity.mpsrelease.resultmessage
            new CultureLineSeedItem("entity.mpsrelease.resultmessage", "ja-JP", "结果说明_jp", "结果说明"),
            // entity.mpsrelease.resultmessage
            new CultureLineSeedItem("entity.mpsrelease.resultmessage", "zh-CN", "结果说明", "结果说明"),
            // entity.mpsrelease.resultmessage
            new CultureLineSeedItem("entity.mpsrelease.resultmessage", "zh-HK", "结果说明_hk", "结果说明"),

            // entity.mpsrelease.releasestatus
            new CultureLineSeedItem("entity.mpsrelease.releasestatus", "en-US", "状态_us", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsrelease.releasestatus
            new CultureLineSeedItem("entity.mpsrelease.releasestatus", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsrelease.releasestatus
            new CultureLineSeedItem("entity.mpsrelease.releasestatus", "zh-CN", "状态", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
            // entity.mpsrelease.releasestatus
            new CultureLineSeedItem("entity.mpsrelease.releasestatus", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；0=禁用 1=启用）"),
        };
    }

    /// <summary>
    /// 填充 TaktCultureLine 全部业务字段（含租户基类字段）
    /// </summary>
    private static void ApplyCultureLineFields(
        TaktCultureLine cultureLine,
        string tenantCode,
        long cultureHeaderId,
        CultureLineSeedItem item)
    {
        cultureLine.TenantCode = tenantCode;
        cultureLine.CultureHeaderId = cultureHeaderId;
        cultureLine.CultureCode = item.CultureCode;
        cultureLine.I18nKey = item.I18nKey;
        cultureLine.CultureLineText = item.CultureLineText;
        cultureLine.ResourceGroup = "Mps";
        cultureLine.ResourceType = "frontend";
        cultureLine.ContextNote = item.ContextNote;
        cultureLine.ExtField = null;
        cultureLine.Remark = null;
        cultureLine.IsDeleted = 0;
        cultureLine.DeletedBy = null;
        cultureLine.DeletedAt = null;
    }

    private static async Task<(TaktCultureLine CultureLine, int InsertCount, int UpdateCount)> CreateOrUpdateCultureLineAsync(
        ITaktTenantSeedRepository<TaktCultureLine> repository,
        string tenantCode,
        long cultureHeaderId,
        CultureLineSeedItem item)
    {
        var cultureLine = await repository.FirstAsync(t =>
            t.TenantCode == tenantCode &&
            t.I18nKey == item.I18nKey &&
            t.CultureCode == item.CultureCode);

        if (cultureLine == null)
        {
            cultureLine = new TaktCultureLine();
            ApplyCultureLineFields(cultureLine, tenantCode, cultureHeaderId, item);
            cultureLine = await repository.CreateAsync(cultureLine);
            return (cultureLine, 1, 0);
        }

        ApplyCultureLineFields(cultureLine, tenantCode, cultureHeaderId, item);
        await repository.UpdateAsync(cultureLine);
        return (cultureLine, 0, 1);
    }

    /// <summary>
    /// 翻译种子项（对应 TaktCultureLine 全部可写字段，CultureHeaderId 由 SeedAsync 解析）
    /// </summary>
    private sealed record CultureLineSeedItem(
        string I18nKey,
        string CultureCode,
        string CultureLineText,
        string? ContextNote);
}
