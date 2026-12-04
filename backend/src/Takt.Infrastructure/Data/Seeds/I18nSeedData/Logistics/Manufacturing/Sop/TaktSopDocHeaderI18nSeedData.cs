// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop
// 文件名称：TaktSopDocHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSopDocHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktSopDocHeader 实体国际化翻译种子（键前缀 entity.sopdocheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSopDocHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSopDocHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sopdocheader 实体翻译...", tenantCode);

        foreach (var item in GetSopDocHeaderTranslations())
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

        TaktLogger.Information("TaktSopDocHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSopDocHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sopdocheader._self / entity.sopdocheader.{{field}}；ResourceGroup=Sop；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSopDocHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sopdocheader._self
            new CultureLineSeedItem("entity.sopdocheader._self", "en-US", "Sop Doc Header Information_us", "实体名称"),
            // entity.sopdocheader._self
            new CultureLineSeedItem("entity.sopdocheader._self", "ja-JP", "SOP 文档头信息_jp", "实体名称"),
            // entity.sopdocheader._self
            new CultureLineSeedItem("entity.sopdocheader._self", "zh-CN", "SOP 文档头信息", "实体名称"),
            // entity.sopdocheader._self
            new CultureLineSeedItem("entity.sopdocheader._self", "zh-HK", "SOP 文档头信息_hk", "实体名称"),

            // entity.sopdocheader.sopcode
            new CultureLineSeedItem("entity.sopdocheader.sopcode", "en-US", "SOP编码_us", "SOP 编码（前端表单选择编码规则后自动通过 TaktNumbering SOP编码规则生成并展示，非手输；单据类型菜单：SOP文档）"),
            // entity.sopdocheader.sopcode
            new CultureLineSeedItem("entity.sopdocheader.sopcode", "ja-JP", "SOP编码_jp", "SOP 编码（前端表单选择编码规则后自动通过 TaktNumbering SOP编码规则生成并展示，非手输；单据类型菜单：SOP文档）"),
            // entity.sopdocheader.sopcode
            new CultureLineSeedItem("entity.sopdocheader.sopcode", "zh-CN", "SOP编码", "SOP 编码（前端表单选择编码规则后自动通过 TaktNumbering SOP编码规则生成并展示，非手输；单据类型菜单：SOP文档）"),
            // entity.sopdocheader.sopcode
            new CultureLineSeedItem("entity.sopdocheader.sopcode", "zh-HK", "SOP编码_hk", "SOP 编码（前端表单选择编码规则后自动通过 TaktNumbering SOP编码规则生成并展示，非手输；单据类型菜单：SOP文档）"),

            // entity.sopdocheader.sopname
            new CultureLineSeedItem("entity.sopdocheader.sopname", "en-US", "SOP名称_us", "SOP 名称"),
            // entity.sopdocheader.sopname
            new CultureLineSeedItem("entity.sopdocheader.sopname", "ja-JP", "SOP名称_jp", "SOP 名称"),
            // entity.sopdocheader.sopname
            new CultureLineSeedItem("entity.sopdocheader.sopname", "zh-CN", "SOP名称", "SOP 名称"),
            // entity.sopdocheader.sopname
            new CultureLineSeedItem("entity.sopdocheader.sopname", "zh-HK", "SOP名称_hk", "SOP 名称"),

            // entity.sopdocheader.materialcode
            new CultureLineSeedItem("entity.sopdocheader.materialcode", "en-US", "物料编码_us", "产品/物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.sopdocheader.materialcode
            new CultureLineSeedItem("entity.sopdocheader.materialcode", "ja-JP", "物料编码_jp", "产品/物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.sopdocheader.materialcode
            new CultureLineSeedItem("entity.sopdocheader.materialcode", "zh-CN", "物料编码", "产品/物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),
            // entity.sopdocheader.materialcode
            new CultureLineSeedItem("entity.sopdocheader.materialcode", "zh-HK", "物料编码_hk", "产品/物料编码（选项 TaktMaterialPlants/options；DictValue=MaterialCode，ExtValue=PlantCode）"),

            // entity.sopdocheader.routinglineid
            new CultureLineSeedItem("entity.sopdocheader.routinglineid", "en-US", "工序ID_us", "工艺路线明细 ID（选项 TaktRoutingLines/options；DictValue=Id）"),
            // entity.sopdocheader.routinglineid
            new CultureLineSeedItem("entity.sopdocheader.routinglineid", "ja-JP", "工序ID_jp", "工艺路线明细 ID（选项 TaktRoutingLines/options；DictValue=Id）"),
            // entity.sopdocheader.routinglineid
            new CultureLineSeedItem("entity.sopdocheader.routinglineid", "zh-CN", "工序ID", "工艺路线明细 ID（选项 TaktRoutingLines/options；DictValue=Id）"),
            // entity.sopdocheader.routinglineid
            new CultureLineSeedItem("entity.sopdocheader.routinglineid", "zh-HK", "工序ID_hk", "工艺路线明细 ID（选项 TaktRoutingLines/options；DictValue=Id）"),

            // entity.sopdocheader.workstationid
            new CultureLineSeedItem("entity.sopdocheader.workstationid", "en-US", "工位ID_us", "工位 ID（选项 TaktSopWorkstations/options；DictValue=Id）"),
            // entity.sopdocheader.workstationid
            new CultureLineSeedItem("entity.sopdocheader.workstationid", "ja-JP", "工位ID_jp", "工位 ID（选项 TaktSopWorkstations/options；DictValue=Id）"),
            // entity.sopdocheader.workstationid
            new CultureLineSeedItem("entity.sopdocheader.workstationid", "zh-CN", "工位ID", "工位 ID（选项 TaktSopWorkstations/options；DictValue=Id）"),
            // entity.sopdocheader.workstationid
            new CultureLineSeedItem("entity.sopdocheader.workstationid", "zh-HK", "工位ID_hk", "工位 ID（选项 TaktSopWorkstations/options；DictValue=Id）"),

            // entity.sopdocheader.currentsopdocrevisionid
            new CultureLineSeedItem("entity.sopdocheader.currentsopdocrevisionid", "en-US", "当前版本ID_us", "当前生效版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),
            // entity.sopdocheader.currentsopdocrevisionid
            new CultureLineSeedItem("entity.sopdocheader.currentsopdocrevisionid", "ja-JP", "当前版本ID_jp", "当前生效版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),
            // entity.sopdocheader.currentsopdocrevisionid
            new CultureLineSeedItem("entity.sopdocheader.currentsopdocrevisionid", "zh-CN", "当前版本ID", "当前生效版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),
            // entity.sopdocheader.currentsopdocrevisionid
            new CultureLineSeedItem("entity.sopdocheader.currentsopdocrevisionid", "zh-HK", "当前版本ID_hk", "当前生效版本 ID（选项 TaktSopDocRevisions/options；DictValue=Id）"),

            // entity.sopdocheader.sopstatus
            new CultureLineSeedItem("entity.sopdocheader.sopstatus", "en-US", "文档状态_us", "状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),
            // entity.sopdocheader.sopstatus
            new CultureLineSeedItem("entity.sopdocheader.sopstatus", "ja-JP", "文档状态_jp", "状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),
            // entity.sopdocheader.sopstatus
            new CultureLineSeedItem("entity.sopdocheader.sopstatus", "zh-CN", "文档状态", "状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),
            // entity.sopdocheader.sopstatus
            new CultureLineSeedItem("entity.sopdocheader.sopstatus", "zh-HK", "文档状态_hk", "状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),

            // entity.sopdocheader.routingline
            new CultureLineSeedItem("entity.sopdocheader.routingline", "en-US", "工序_us", "工序"),
            // entity.sopdocheader.routingline
            new CultureLineSeedItem("entity.sopdocheader.routingline", "ja-JP", "工序_jp", "工序"),
            // entity.sopdocheader.routingline
            new CultureLineSeedItem("entity.sopdocheader.routingline", "zh-CN", "工序", "工序"),
            // entity.sopdocheader.routingline
            new CultureLineSeedItem("entity.sopdocheader.routingline", "zh-HK", "工序_hk", "工序"),

            // entity.sopdocheader.workstation
            new CultureLineSeedItem("entity.sopdocheader.workstation", "en-US", "工位_us", "工位"),
            // entity.sopdocheader.workstation
            new CultureLineSeedItem("entity.sopdocheader.workstation", "ja-JP", "工位_jp", "工位"),
            // entity.sopdocheader.workstation
            new CultureLineSeedItem("entity.sopdocheader.workstation", "zh-CN", "工位", "工位"),
            // entity.sopdocheader.workstation
            new CultureLineSeedItem("entity.sopdocheader.workstation", "zh-HK", "工位_hk", "工位"),

            // entity.sopdocheader.revisions
            new CultureLineSeedItem("entity.sopdocheader.revisions", "en-US", "版本列表_us", "版本列表（一对多）"),
            // entity.sopdocheader.revisions
            new CultureLineSeedItem("entity.sopdocheader.revisions", "ja-JP", "版本列表_jp", "版本列表（一对多）"),
            // entity.sopdocheader.revisions
            new CultureLineSeedItem("entity.sopdocheader.revisions", "zh-CN", "版本列表", "版本列表（一对多）"),
            // entity.sopdocheader.revisions
            new CultureLineSeedItem("entity.sopdocheader.revisions", "zh-HK", "版本列表_hk", "版本列表（一对多）"),

            // entity.sopdocheader.acks
            new CultureLineSeedItem("entity.sopdocheader.acks", "en-US", "班组长确认记录_us", "班组长确认记录（一对多）"),
            // entity.sopdocheader.acks
            new CultureLineSeedItem("entity.sopdocheader.acks", "ja-JP", "班组长确认记录_jp", "班组长确认记录（一对多）"),
            // entity.sopdocheader.acks
            new CultureLineSeedItem("entity.sopdocheader.acks", "zh-CN", "班组长确认记录", "班组长确认记录（一对多）"),
            // entity.sopdocheader.acks
            new CultureLineSeedItem("entity.sopdocheader.acks", "zh-HK", "班组长确认记录_hk", "班组长确认记录（一对多）"),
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
