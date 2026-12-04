// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop
// 文件名称：TaktSopExecScanI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSopExecScan 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop;

/// <summary>
/// TaktSopExecScan 实体国际化翻译种子（键前缀 entity.sopexecscan.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSopExecScanI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSopExecScan 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sopexecscan 实体翻译...", tenantCode);

        foreach (var item in GetSopExecScanTranslations())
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

        TaktLogger.Information("TaktSopExecScan 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSopExecScan 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sopexecscan._self / entity.sopexecscan.{{field}}；ResourceGroup=Sop；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSopExecScanTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sopexecscan._self
            new CultureLineSeedItem("entity.sopexecscan._self", "en-US", "Sop Exec Scan Information_us", "实体名称"),
            // entity.sopexecscan._self
            new CultureLineSeedItem("entity.sopexecscan._self", "ja-JP", "SOP 物料扫码记录信息_jp", "实体名称"),
            // entity.sopexecscan._self
            new CultureLineSeedItem("entity.sopexecscan._self", "zh-CN", "SOP 物料扫码记录信息", "实体名称"),
            // entity.sopexecscan._self
            new CultureLineSeedItem("entity.sopexecscan._self", "zh-HK", "SOP 物料扫码记录信息_hk", "实体名称"),

            // entity.sopexecscan.sopexecheaderid
            new CultureLineSeedItem("entity.sopexecscan.sopexecheaderid", "en-US", "执行追溯ID_us", "执行追溯 ID（选项 TaktSopExecHeaders/options；DictValue=Id）"),
            // entity.sopexecscan.sopexecheaderid
            new CultureLineSeedItem("entity.sopexecscan.sopexecheaderid", "ja-JP", "执行追溯ID_jp", "执行追溯 ID（选项 TaktSopExecHeaders/options；DictValue=Id）"),
            // entity.sopexecscan.sopexecheaderid
            new CultureLineSeedItem("entity.sopexecscan.sopexecheaderid", "zh-CN", "执行追溯ID", "执行追溯 ID（选项 TaktSopExecHeaders/options；DictValue=Id）"),
            // entity.sopexecscan.sopexecheaderid
            new CultureLineSeedItem("entity.sopexecscan.sopexecheaderid", "zh-HK", "执行追溯ID_hk", "执行追溯 ID（选项 TaktSopExecHeaders/options；DictValue=Id）"),

            // entity.sopexecscan.execstepid
            new CultureLineSeedItem("entity.sopexecscan.execstepid", "en-US", "工步执行明细ID_us", "工步执行明细 ID（选项 TaktSopExecSteps/options；DictValue=Id）"),
            // entity.sopexecscan.execstepid
            new CultureLineSeedItem("entity.sopexecscan.execstepid", "ja-JP", "工步执行明细ID_jp", "工步执行明细 ID（选项 TaktSopExecSteps/options；DictValue=Id）"),
            // entity.sopexecscan.execstepid
            new CultureLineSeedItem("entity.sopexecscan.execstepid", "zh-CN", "工步执行明细ID", "工步执行明细 ID（选项 TaktSopExecSteps/options；DictValue=Id）"),
            // entity.sopexecscan.execstepid
            new CultureLineSeedItem("entity.sopexecscan.execstepid", "zh-HK", "工步执行明细ID_hk", "工步执行明细 ID（选项 TaktSopExecSteps/options；DictValue=Id）"),

            // entity.sopexecscan.sopdocstepid
            new CultureLineSeedItem("entity.sopexecscan.sopdocstepid", "en-US", "工步ID_us", "工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),
            // entity.sopexecscan.sopdocstepid
            new CultureLineSeedItem("entity.sopexecscan.sopdocstepid", "ja-JP", "工步ID_jp", "工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),
            // entity.sopexecscan.sopdocstepid
            new CultureLineSeedItem("entity.sopexecscan.sopdocstepid", "zh-CN", "工步ID", "工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),
            // entity.sopexecscan.sopdocstepid
            new CultureLineSeedItem("entity.sopexecscan.sopdocstepid", "zh-HK", "工步ID_hk", "工步 ID（选项 TaktSopDocSteps/options；DictValue=Id）"),

            // entity.sopexecscan.scannedbarcode
            new CultureLineSeedItem("entity.sopexecscan.scannedbarcode", "en-US", "扫描条码_us", "扫描条码"),
            // entity.sopexecscan.scannedbarcode
            new CultureLineSeedItem("entity.sopexecscan.scannedbarcode", "ja-JP", "扫描条码_jp", "扫描条码"),
            // entity.sopexecscan.scannedbarcode
            new CultureLineSeedItem("entity.sopexecscan.scannedbarcode", "zh-CN", "扫描条码", "扫描条码"),
            // entity.sopexecscan.scannedbarcode
            new CultureLineSeedItem("entity.sopexecscan.scannedbarcode", "zh-HK", "扫描条码_hk", "扫描条码"),

            // entity.sopexecscan.expectedmaterialcode
            new CultureLineSeedItem("entity.sopexecscan.expectedmaterialcode", "en-US", "期望物料编码_us", "期望物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.sopexecscan.expectedmaterialcode
            new CultureLineSeedItem("entity.sopexecscan.expectedmaterialcode", "ja-JP", "期望物料编码_jp", "期望物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.sopexecscan.expectedmaterialcode
            new CultureLineSeedItem("entity.sopexecscan.expectedmaterialcode", "zh-CN", "期望物料编码", "期望物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.sopexecscan.expectedmaterialcode
            new CultureLineSeedItem("entity.sopexecscan.expectedmaterialcode", "zh-HK", "期望物料编码_hk", "期望物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.sopexecscan.scanresult
            new CultureLineSeedItem("entity.sopexecscan.scanresult", "en-US", "扫码结果_us", "扫码结果（字典 logistics_manufacturing_sop_scan_result；1=PASS，2=NG）"),
            // entity.sopexecscan.scanresult
            new CultureLineSeedItem("entity.sopexecscan.scanresult", "ja-JP", "扫码结果_jp", "扫码结果（字典 logistics_manufacturing_sop_scan_result；1=PASS，2=NG）"),
            // entity.sopexecscan.scanresult
            new CultureLineSeedItem("entity.sopexecscan.scanresult", "zh-CN", "扫码结果", "扫码结果（字典 logistics_manufacturing_sop_scan_result；1=PASS，2=NG）"),
            // entity.sopexecscan.scanresult
            new CultureLineSeedItem("entity.sopexecscan.scanresult", "zh-HK", "扫码结果_hk", "扫码结果（字典 logistics_manufacturing_sop_scan_result；1=PASS，2=NG）"),

            // entity.sopexecscan.matchmessage
            new CultureLineSeedItem("entity.sopexecscan.matchmessage", "en-US", "比对说明_us", "比对说明"),
            // entity.sopexecscan.matchmessage
            new CultureLineSeedItem("entity.sopexecscan.matchmessage", "ja-JP", "比对说明_jp", "比对说明"),
            // entity.sopexecscan.matchmessage
            new CultureLineSeedItem("entity.sopexecscan.matchmessage", "zh-CN", "比对说明", "比对说明"),
            // entity.sopexecscan.matchmessage
            new CultureLineSeedItem("entity.sopexecscan.matchmessage", "zh-HK", "比对说明_hk", "比对说明"),

            // entity.sopexecscan.scannedat
            new CultureLineSeedItem("entity.sopexecscan.scannedat", "en-US", "扫描时间_us", "扫描时间"),
            // entity.sopexecscan.scannedat
            new CultureLineSeedItem("entity.sopexecscan.scannedat", "ja-JP", "扫描时间_jp", "扫描时间"),
            // entity.sopexecscan.scannedat
            new CultureLineSeedItem("entity.sopexecscan.scannedat", "zh-CN", "扫描时间", "扫描时间"),
            // entity.sopexecscan.scannedat
            new CultureLineSeedItem("entity.sopexecscan.scannedat", "zh-HK", "扫描时间_hk", "扫描时间"),

            // entity.sopexecscan.sopexecheader
            new CultureLineSeedItem("entity.sopexecscan.sopexecheader", "en-US", "执行追溯_us", "执行追溯"),
            // entity.sopexecscan.sopexecheader
            new CultureLineSeedItem("entity.sopexecscan.sopexecheader", "ja-JP", "执行追溯_jp", "执行追溯"),
            // entity.sopexecscan.sopexecheader
            new CultureLineSeedItem("entity.sopexecscan.sopexecheader", "zh-CN", "执行追溯", "执行追溯"),
            // entity.sopexecscan.sopexecheader
            new CultureLineSeedItem("entity.sopexecscan.sopexecheader", "zh-HK", "执行追溯_hk", "执行追溯"),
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
        cultureLine.ResourceGroup = "Sop";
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
