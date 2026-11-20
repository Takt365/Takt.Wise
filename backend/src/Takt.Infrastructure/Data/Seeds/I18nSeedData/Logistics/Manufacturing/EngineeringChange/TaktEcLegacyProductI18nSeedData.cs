// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcLegacyProductI18nSeedData.cs
// 创建时间：2026-08-27
// 创建人：Takt365(Cursor AI)
// 功能描述：旧品管制视图翻译种子（_self + 生管旧品处理）；其余业务字段复用 entity.ecdetail.*
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Takt.Domain.Entities.Foundation;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.EngineeringChange;

/// <summary>
/// 旧品管制视图国际化翻译种子（键前缀 entity.eclegacyproduct.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEcLegacyProductI18nSeedData : ITaktSeedDataCoordinator
{
    /// <summary>
    /// 执行顺序（实体翻译种子，位于部门翻译之后）
    /// </summary>
    public int Order => 52;

    /// <summary>
    /// 初始化旧品管制视图自称翻译
    /// </summary>
    /// <param name="serviceProvider">服务提供者</param>
    /// <param name="tenantCode">租户编码</param>
    /// <returns>插入与更新条数</returns>
    public async Task<(int InsertCount, int UpdateCount)> SeedAsync(IServiceProvider serviceProvider, string? tenantCode = null)
    {
        TaktLogger.Information("开始初始化 TaktEcLegacyProduct 实体国际化翻译种子...");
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
        foreach (var item in GetEcLegacyProductTranslations())
        {
            if (!cultureHeaderIdByCode.TryGetValue(item.CultureCode, out var cultureHeaderId))
            {
                TaktLogger.Warning("未找到区域文化 {CultureCode}，跳过翻译 {I18nKey}", item.CultureCode, item.I18nKey);
                continue;
            }
            var (_, i, u) = await CreateOrUpdateCultureLineAsync(repository, tenantCode, cultureHeaderId, item);
            insertCount += i;
            updateCount += u;
        }
        TaktLogger.Information("TaktEcLegacyProduct 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// 旧品管制自称，以及生管、采购、明细三列旧品处理（其余字段走 ecdetail 种子）
    /// </summary>
    private static List<CultureLineSeedItem> GetEcLegacyProductTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            new CultureLineSeedItem("entity.eclegacyproduct._self", "en-US", "旧品管制_us", "实体名称"),
            new CultureLineSeedItem("entity.eclegacyproduct._self", "ja-JP", "旧品管制_jp", "实体名称"),
            new CultureLineSeedItem("entity.eclegacyproduct._self", "zh-CN", "旧品管制", "实体名称"),
            new CultureLineSeedItem("entity.eclegacyproduct._self", "zh-HK", "旧品管制_hk", "实体名称"),
            new CultureLineSeedItem("entity.eclegacyproduct.oldproducthandling", "en-US", "生管旧品结余_us", "生管课执行行旧品结余（TaktEcPc.EcOldPartBalance；ntext「旧物料-采购单10位:序号4位:数量;结余;处理方式;」）"),
            new CultureLineSeedItem("entity.eclegacyproduct.oldproducthandling", "ja-JP", "生管旧品结余_jp", "生管课执行行旧品结余（TaktEcPc.EcOldPartBalance；ntext「旧物料-采购单10位:序号4位:数量;结余;处理方式;」）"),
            new CultureLineSeedItem("entity.eclegacyproduct.oldproducthandling", "zh-CN", "生管旧品结余", "生管课执行行旧品结余（TaktEcPc.EcOldPartBalance；ntext「旧物料-采购单10位:序号4位:数量;结余;处理方式;」）"),
            new CultureLineSeedItem("entity.eclegacyproduct.oldproducthandling", "zh-HK", "生管旧品结余_hk", "生管课执行行旧品结余（TaktEcPc.EcOldPartBalance；ntext「旧物料-采购单10位:序号4位:数量;结余;处理方式;」）"),
            new CultureLineSeedItem("entity.eclegacyproduct.mpoldpartdisposition", "en-US", "采购旧品结余_us", "采购课执行行旧品结余（TaktEcPur.EcOldPartBalance；ntext「旧物料-采购单10位:序号4位:数量;结余;处理方式;」）"),
            new CultureLineSeedItem("entity.eclegacyproduct.mpoldpartdisposition", "ja-JP", "采购旧品结余_jp", "采购课执行行旧品结余（TaktEcPur.EcOldPartBalance；ntext「旧物料-采购单10位:序号4位:数量;结余;处理方式;」）"),
            new CultureLineSeedItem("entity.eclegacyproduct.mpoldpartdisposition", "zh-CN", "采购旧品结余", "采购课执行行旧品结余（TaktEcPur.EcOldPartBalance；ntext「旧物料-采购单10位:序号4位:数量;结余;处理方式;」）"),
            new CultureLineSeedItem("entity.eclegacyproduct.mpoldpartdisposition", "zh-HK", "采购旧品结余_hk", "采购课执行行旧品结余（TaktEcPur.EcOldPartBalance；ntext「旧物料-采购单10位:序号4位:数量;结余;处理方式;」）"),
            new CultureLineSeedItem("entity.eclegacyproduct.ecoldpartdisposition", "en-US", "明细旧品处理_us", "设变明细旧品处理（TaktEcDetail.EcOldPartDisposition；字典 logistics_manufacturing_ec_old_part_disposition）"),
            new CultureLineSeedItem("entity.eclegacyproduct.ecoldpartdisposition", "ja-JP", "明细旧品处理_jp", "设变明细旧品处理（TaktEcDetail.EcOldPartDisposition；字典 logistics_manufacturing_ec_old_part_disposition）"),
            new CultureLineSeedItem("entity.eclegacyproduct.ecoldpartdisposition", "zh-CN", "明细旧品处理", "设变明细旧品处理（TaktEcDetail.EcOldPartDisposition；字典 logistics_manufacturing_ec_old_part_disposition）"),
            new CultureLineSeedItem("entity.eclegacyproduct.ecoldpartdisposition", "zh-HK", "明细旧品处理_hk", "设变明细旧品处理（TaktEcDetail.EcOldPartDisposition；字典 logistics_manufacturing_ec_old_part_disposition）"),
        };
    }

    /// <summary>
    /// 填充 TaktCultureLine 全部业务字段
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
        cultureLine.ResourceGroup = "EngineeringChange";
        cultureLine.ResourceType = "frontend";
        cultureLine.ContextNote = item.ContextNote;
        cultureLine.ExtField = null;
        cultureLine.Remark = null;
        cultureLine.IsDeleted = 0;
        cultureLine.DeletedBy = null;
        cultureLine.DeletedAt = null;
    }

    /// <summary>
    /// 按 I18nKey + CultureCode 幂等写入翻译
    /// </summary>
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
    /// 翻译种子项
    /// </summary>
    private sealed record CultureLineSeedItem(
        string I18nKey,
        string CultureCode,
        string CultureLineText,
        string? ContextNote);
}
