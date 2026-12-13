// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktSourceEcHeaderI18nSeedData.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSourceEcHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.EngineeringChange;

/// <summary>
/// TaktSourceEcHeader 实体国际化翻译种子（键前缀 entity.sourceecheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSourceEcHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSourceEcHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sourceecheader 实体翻译...", tenantCode);

        foreach (var item in GetSourceEcHeaderTranslations())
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

        TaktLogger.Information("TaktSourceEcHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSourceEcHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sourceecheader._self / entity.sourceecheader.{{field}}；ResourceGroup=EngineeringChange；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSourceEcHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sourceecheader._self
            new CultureLineSeedItem("entity.sourceecheader._self", "en-US", "Source Ec Header Information_us", "实体名称"),
            // entity.sourceecheader._self
            new CultureLineSeedItem("entity.sourceecheader._self", "ja-JP", "设变来源明细列表信息_jp", "实体名称"),
            // entity.sourceecheader._self
            new CultureLineSeedItem("entity.sourceecheader._self", "zh-CN", "设变来源明细列表信息", "实体名称"),
            // entity.sourceecheader._self
            new CultureLineSeedItem("entity.sourceecheader._self", "zh-HK", "设变来源明细列表信息_hk", "实体名称"),

            // entity.sourceecheader.sourceeccode
            new CultureLineSeedItem("entity.sourceecheader.sourceeccode", "en-US", "设变号码_us", "设变号码（前端表单选择编码规则后自动通过 TaktNumbering 设变号码规则生成并展示，非手输；单据类型菜单：设变来源）"),
            // entity.sourceecheader.sourceeccode
            new CultureLineSeedItem("entity.sourceecheader.sourceeccode", "ja-JP", "设变号码_jp", "设变号码（前端表单选择编码规则后自动通过 TaktNumbering 设变号码规则生成并展示，非手输；单据类型菜单：设变来源）"),
            // entity.sourceecheader.sourceeccode
            new CultureLineSeedItem("entity.sourceecheader.sourceeccode", "zh-CN", "设变号码", "设变号码（前端表单选择编码规则后自动通过 TaktNumbering 设变号码规则生成并展示，非手输；单据类型菜单：设变来源）"),
            // entity.sourceecheader.sourceeccode
            new CultureLineSeedItem("entity.sourceecheader.sourceeccode", "zh-HK", "设变号码_hk", "设变号码（前端表单选择编码规则后自动通过 TaktNumbering 设变号码规则生成并展示，非手输；单据类型菜单：设变来源）"),

            // entity.sourceecheader.sourcemodel
            new CultureLineSeedItem("entity.sourceecheader.sourcemodel", "en-US", "机种_us", "机种"),
            // entity.sourceecheader.sourcemodel
            new CultureLineSeedItem("entity.sourceecheader.sourcemodel", "ja-JP", "机种_jp", "机种"),
            // entity.sourceecheader.sourcemodel
            new CultureLineSeedItem("entity.sourceecheader.sourcemodel", "zh-CN", "机种", "机种"),
            // entity.sourceecheader.sourcemodel
            new CultureLineSeedItem("entity.sourceecheader.sourcemodel", "zh-HK", "机种_hk", "机种"),

            // entity.sourceecheader.sourcetitle
            new CultureLineSeedItem("entity.sourceecheader.sourcetitle", "en-US", "标题_us", "标题"),
            // entity.sourceecheader.sourcetitle
            new CultureLineSeedItem("entity.sourceecheader.sourcetitle", "ja-JP", "标题_jp", "标题"),
            // entity.sourceecheader.sourcetitle
            new CultureLineSeedItem("entity.sourceecheader.sourcetitle", "zh-CN", "标题", "标题"),
            // entity.sourceecheader.sourcetitle
            new CultureLineSeedItem("entity.sourceecheader.sourcetitle", "zh-HK", "标题_hk", "标题"),

            // entity.sourceecheader.sourcestatus
            new CultureLineSeedItem("entity.sourceecheader.sourcestatus", "en-US", "状态_us", "状态（来源 PLM 英文；包含关键字映射 ChangeStatus：Work→1、Cancel→2、Issued→3、Change→4、Fixed→5、Pending→6、Rejected→7）"),
            // entity.sourceecheader.sourcestatus
            new CultureLineSeedItem("entity.sourceecheader.sourcestatus", "ja-JP", "状态_jp", "状态（来源 PLM 英文；包含关键字映射 ChangeStatus：Work→1、Cancel→2、Issued→3、Change→4、Fixed→5、Pending→6、Rejected→7）"),
            // entity.sourceecheader.sourcestatus
            new CultureLineSeedItem("entity.sourceecheader.sourcestatus", "zh-CN", "状态", "状态（来源 PLM 英文；包含关键字映射 ChangeStatus：Work→1、Cancel→2、Issued→3、Change→4、Fixed→5、Pending→6、Rejected→7）"),
            // entity.sourceecheader.sourcestatus
            new CultureLineSeedItem("entity.sourceecheader.sourcestatus", "zh-HK", "状态_hk", "状态（来源 PLM 英文；包含关键字映射 ChangeStatus：Work→1、Cancel→2、Issued→3、Change→4、Fixed→5、Pending→6、Rejected→7）"),

            // entity.sourceecheader.sourceissuedate
            new CultureLineSeedItem("entity.sourceecheader.sourceissuedate", "en-US", "发行日期_us", "发行日期"),
            // entity.sourceecheader.sourceissuedate
            new CultureLineSeedItem("entity.sourceecheader.sourceissuedate", "ja-JP", "发行日期_jp", "发行日期"),
            // entity.sourceecheader.sourceissuedate
            new CultureLineSeedItem("entity.sourceecheader.sourceissuedate", "zh-CN", "发行日期", "发行日期"),
            // entity.sourceecheader.sourceissuedate
            new CultureLineSeedItem("entity.sourceecheader.sourceissuedate", "zh-HK", "发行日期_hk", "发行日期"),

            // entity.sourceecheader.sourcetcjowner
            new CultureLineSeedItem("entity.sourceecheader.sourcetcjowner", "en-US", "TCJ担当_us", "TCJ担当（来源 PLM 字段；与设变主 EcLeader 无对应关系，导入时不映射）"),
            // entity.sourceecheader.sourcetcjowner
            new CultureLineSeedItem("entity.sourceecheader.sourcetcjowner", "ja-JP", "TCJ担当_jp", "TCJ担当（来源 PLM 字段；与设变主 EcLeader 无对应关系，导入时不映射）"),
            // entity.sourceecheader.sourcetcjowner
            new CultureLineSeedItem("entity.sourceecheader.sourcetcjowner", "zh-CN", "TCJ担当", "TCJ担当（来源 PLM 字段；与设变主 EcLeader 无对应关系，导入时不映射）"),
            // entity.sourceecheader.sourcetcjowner
            new CultureLineSeedItem("entity.sourceecheader.sourcetcjowner", "zh-HK", "TCJ担当_hk", "TCJ担当（来源 PLM 字段；与设变主 EcLeader 无对应关系，导入时不映射）"),

            // entity.sourceecheader.sourcetcjdependency
            new CultureLineSeedItem("entity.sourceecheader.sourcetcjdependency", "en-US", "TCJ依赖_us", "TCJ依赖"),
            // entity.sourceecheader.sourcetcjdependency
            new CultureLineSeedItem("entity.sourceecheader.sourcetcjdependency", "ja-JP", "TCJ依赖_jp", "TCJ依赖"),
            // entity.sourceecheader.sourcetcjdependency
            new CultureLineSeedItem("entity.sourceecheader.sourcetcjdependency", "zh-CN", "TCJ依赖", "TCJ依赖"),
            // entity.sourceecheader.sourcetcjdependency
            new CultureLineSeedItem("entity.sourceecheader.sourcetcjdependency", "zh-HK", "TCJ依赖_hk", "TCJ依赖"),

            // entity.sourceecheader.sourceecmeeting
            new CultureLineSeedItem("entity.sourceecheader.sourceecmeeting", "en-US", "设变会议_us", "设变会议"),
            // entity.sourceecheader.sourceecmeeting
            new CultureLineSeedItem("entity.sourceecheader.sourceecmeeting", "ja-JP", "设变会议_jp", "设变会议"),
            // entity.sourceecheader.sourceecmeeting
            new CultureLineSeedItem("entity.sourceecheader.sourceecmeeting", "zh-CN", "设变会议", "设变会议"),
            // entity.sourceecheader.sourceecmeeting
            new CultureLineSeedItem("entity.sourceecheader.sourceecmeeting", "zh-HK", "设变会议_hk", "设变会议"),

            // entity.sourceecheader.sourceppcode
            new CultureLineSeedItem("entity.sourceecheader.sourceppcode", "en-US", "PP番号_us", "PP番号"),
            // entity.sourceecheader.sourceppcode
            new CultureLineSeedItem("entity.sourceecheader.sourceppcode", "ja-JP", "PP番号_jp", "PP番号"),
            // entity.sourceecheader.sourceppcode
            new CultureLineSeedItem("entity.sourceecheader.sourceppcode", "zh-CN", "PP番号", "PP番号"),
            // entity.sourceecheader.sourceppcode
            new CultureLineSeedItem("entity.sourceecheader.sourceppcode", "zh-HK", "PP番号_hk", "PP番号"),

            // entity.sourceecheader.sourcetechnicalnoticecode
            new CultureLineSeedItem("entity.sourceecheader.sourcetechnicalnoticecode", "en-US", "技联书_us", "技联书"),
            // entity.sourceecheader.sourcetechnicalnoticecode
            new CultureLineSeedItem("entity.sourceecheader.sourcetechnicalnoticecode", "ja-JP", "技联书_jp", "技联书"),
            // entity.sourceecheader.sourcetechnicalnoticecode
            new CultureLineSeedItem("entity.sourceecheader.sourcetechnicalnoticecode", "zh-CN", "技联书", "技联书"),
            // entity.sourceecheader.sourcetechnicalnoticecode
            new CultureLineSeedItem("entity.sourceecheader.sourcetechnicalnoticecode", "zh-HK", "技联书_hk", "技联书"),

            // entity.sourceecheader.sourceimplementation
            new CultureLineSeedItem("entity.sourceecheader.sourceimplementation", "en-US", "实施_us", "实施"),
            // entity.sourceecheader.sourceimplementation
            new CultureLineSeedItem("entity.sourceecheader.sourceimplementation", "ja-JP", "实施_jp", "实施"),
            // entity.sourceecheader.sourceimplementation
            new CultureLineSeedItem("entity.sourceecheader.sourceimplementation", "zh-CN", "实施", "实施"),
            // entity.sourceecheader.sourceimplementation
            new CultureLineSeedItem("entity.sourceecheader.sourceimplementation", "zh-HK", "实施_hk", "实施"),

            // entity.sourceecheader.sourcemainchangereason
            new CultureLineSeedItem("entity.sourceecheader.sourcemainchangereason", "en-US", "主变更理由_us", "主变更理由"),
            // entity.sourceecheader.sourcemainchangereason
            new CultureLineSeedItem("entity.sourceecheader.sourcemainchangereason", "ja-JP", "主变更理由_jp", "主变更理由"),
            // entity.sourceecheader.sourcemainchangereason
            new CultureLineSeedItem("entity.sourceecheader.sourcemainchangereason", "zh-CN", "主变更理由", "主变更理由"),
            // entity.sourceecheader.sourcemainchangereason
            new CultureLineSeedItem("entity.sourceecheader.sourcemainchangereason", "zh-HK", "主变更理由_hk", "主变更理由"),

            // entity.sourceecheader.sourcesecondarychangereason
            new CultureLineSeedItem("entity.sourceecheader.sourcesecondarychangereason", "en-US", "次变更理由_us", "次变更理由"),
            // entity.sourceecheader.sourcesecondarychangereason
            new CultureLineSeedItem("entity.sourceecheader.sourcesecondarychangereason", "ja-JP", "次变更理由_jp", "次变更理由"),
            // entity.sourceecheader.sourcesecondarychangereason
            new CultureLineSeedItem("entity.sourceecheader.sourcesecondarychangereason", "zh-CN", "次变更理由", "次变更理由"),
            // entity.sourceecheader.sourcesecondarychangereason
            new CultureLineSeedItem("entity.sourceecheader.sourcesecondarychangereason", "zh-HK", "次变更理由_hk", "次变更理由"),

            // entity.sourceecheader.sourcesafetyregulation
            new CultureLineSeedItem("entity.sourceecheader.sourcesafetyregulation", "en-US", "安规_us", "安规"),
            // entity.sourceecheader.sourcesafetyregulation
            new CultureLineSeedItem("entity.sourceecheader.sourcesafetyregulation", "ja-JP", "安规_jp", "安规"),
            // entity.sourceecheader.sourcesafetyregulation
            new CultureLineSeedItem("entity.sourceecheader.sourcesafetyregulation", "zh-CN", "安规", "安规"),
            // entity.sourceecheader.sourcesafetyregulation
            new CultureLineSeedItem("entity.sourceecheader.sourcesafetyregulation", "zh-HK", "安规_hk", "安规"),

            // entity.sourceecheader.sourceprogressstatus
            new CultureLineSeedItem("entity.sourceecheader.sourceprogressstatus", "en-US", "进行状况_us", "进行状况"),
            // entity.sourceecheader.sourceprogressstatus
            new CultureLineSeedItem("entity.sourceecheader.sourceprogressstatus", "ja-JP", "进行状况_jp", "进行状况"),
            // entity.sourceecheader.sourceprogressstatus
            new CultureLineSeedItem("entity.sourceecheader.sourceprogressstatus", "zh-CN", "进行状况", "进行状况"),
            // entity.sourceecheader.sourceprogressstatus
            new CultureLineSeedItem("entity.sourceecheader.sourceprogressstatus", "zh-HK", "进行状况_hk", "进行状况"),

            // entity.sourceecheader.sourceserialnumbercontrol
            new CultureLineSeedItem("entity.sourceecheader.sourceserialnumbercontrol", "en-US", "机番管理_us", "机番管理"),
            // entity.sourceecheader.sourceserialnumbercontrol
            new CultureLineSeedItem("entity.sourceecheader.sourceserialnumbercontrol", "ja-JP", "机番管理_jp", "机番管理"),
            // entity.sourceecheader.sourceserialnumbercontrol
            new CultureLineSeedItem("entity.sourceecheader.sourceserialnumbercontrol", "zh-CN", "机番管理", "机番管理"),
            // entity.sourceecheader.sourceserialnumbercontrol
            new CultureLineSeedItem("entity.sourceecheader.sourceserialnumbercontrol", "zh-HK", "机番管理_hk", "机番管理"),

            // entity.sourceecheader.sourcecustomerapproval
            new CultureLineSeedItem("entity.sourceecheader.sourcecustomerapproval", "en-US", "客户承认_us", "客户承认"),
            // entity.sourceecheader.sourcecustomerapproval
            new CultureLineSeedItem("entity.sourceecheader.sourcecustomerapproval", "ja-JP", "客户承认_jp", "客户承认"),
            // entity.sourceecheader.sourcecustomerapproval
            new CultureLineSeedItem("entity.sourceecheader.sourcecustomerapproval", "zh-CN", "客户承认", "客户承认"),
            // entity.sourceecheader.sourcecustomerapproval
            new CultureLineSeedItem("entity.sourceecheader.sourcecustomerapproval", "zh-HK", "客户承认_hk", "客户承认"),

            // entity.sourceecheader.sourceservicemanualrevision
            new CultureLineSeedItem("entity.sourceecheader.sourceservicemanualrevision", "en-US", "服务手册订正_us", "服务手册订正"),
            // entity.sourceecheader.sourceservicemanualrevision
            new CultureLineSeedItem("entity.sourceecheader.sourceservicemanualrevision", "ja-JP", "服务手册订正_jp", "服务手册订正"),
            // entity.sourceecheader.sourceservicemanualrevision
            new CultureLineSeedItem("entity.sourceecheader.sourceservicemanualrevision", "zh-CN", "服务手册订正", "服务手册订正"),
            // entity.sourceecheader.sourceservicemanualrevision
            new CultureLineSeedItem("entity.sourceecheader.sourceservicemanualrevision", "zh-HK", "服务手册订正_hk", "服务手册订正"),

            // entity.sourceecheader.sourceusermanualrevision
            new CultureLineSeedItem("entity.sourceecheader.sourceusermanualrevision", "en-US", "用户手册订正_us", "用户手册订正"),
            // entity.sourceecheader.sourceusermanualrevision
            new CultureLineSeedItem("entity.sourceecheader.sourceusermanualrevision", "ja-JP", "用户手册订正_jp", "用户手册订正"),
            // entity.sourceecheader.sourceusermanualrevision
            new CultureLineSeedItem("entity.sourceecheader.sourceusermanualrevision", "zh-CN", "用户手册订正", "用户手册订正"),
            // entity.sourceecheader.sourceusermanualrevision
            new CultureLineSeedItem("entity.sourceecheader.sourceusermanualrevision", "zh-HK", "用户手册订正_hk", "用户手册订正"),

            // entity.sourceecheader.sourcepromotionmanualrevision
            new CultureLineSeedItem("entity.sourceecheader.sourcepromotionmanualrevision", "en-US", "宣传手册订正_us", "宣传手册订正"),
            // entity.sourceecheader.sourcepromotionmanualrevision
            new CultureLineSeedItem("entity.sourceecheader.sourcepromotionmanualrevision", "ja-JP", "宣传手册订正_jp", "宣传手册订正"),
            // entity.sourceecheader.sourcepromotionmanualrevision
            new CultureLineSeedItem("entity.sourceecheader.sourcepromotionmanualrevision", "zh-CN", "宣传手册订正", "宣传手册订正"),
            // entity.sourceecheader.sourcepromotionmanualrevision
            new CultureLineSeedItem("entity.sourceecheader.sourcepromotionmanualrevision", "zh-HK", "宣传手册订正_hk", "宣传手册订正"),

            // entity.sourceecheader.sourcestandarddocumentrevision
            new CultureLineSeedItem("entity.sourceecheader.sourcestandarddocumentrevision", "en-US", "标准书订正_us", "标准书订正"),
            // entity.sourceecheader.sourcestandarddocumentrevision
            new CultureLineSeedItem("entity.sourceecheader.sourcestandarddocumentrevision", "ja-JP", "标准书订正_jp", "标准书订正"),
            // entity.sourceecheader.sourcestandarddocumentrevision
            new CultureLineSeedItem("entity.sourceecheader.sourcestandarddocumentrevision", "zh-CN", "标准书订正", "标准书订正"),
            // entity.sourceecheader.sourcestandarddocumentrevision
            new CultureLineSeedItem("entity.sourceecheader.sourcestandarddocumentrevision", "zh-HK", "标准书订正_hk", "标准书订正"),

            // entity.sourceecheader.sourceinformationrelease
            new CultureLineSeedItem("entity.sourceecheader.sourceinformationrelease", "en-US", "情报发行_us", "情报发行"),
            // entity.sourceecheader.sourceinformationrelease
            new CultureLineSeedItem("entity.sourceecheader.sourceinformationrelease", "ja-JP", "情报发行_jp", "情报发行"),
            // entity.sourceecheader.sourceinformationrelease
            new CultureLineSeedItem("entity.sourceecheader.sourceinformationrelease", "zh-CN", "情报发行", "情报发行"),
            // entity.sourceecheader.sourceinformationrelease
            new CultureLineSeedItem("entity.sourceecheader.sourceinformationrelease", "zh-HK", "情报发行_hk", "情报发行"),

            // entity.sourceecheader.sourcecostchange
            new CultureLineSeedItem("entity.sourceecheader.sourcecostchange", "en-US", "成本变动_us", "成本变动"),
            // entity.sourceecheader.sourcecostchange
            new CultureLineSeedItem("entity.sourceecheader.sourcecostchange", "ja-JP", "成本变动_jp", "成本变动"),
            // entity.sourceecheader.sourcecostchange
            new CultureLineSeedItem("entity.sourceecheader.sourcecostchange", "zh-CN", "成本变动", "成本变动"),
            // entity.sourceecheader.sourcecostchange
            new CultureLineSeedItem("entity.sourceecheader.sourcecostchange", "zh-HK", "成本变动_hk", "成本变动"),

            // entity.sourceecheader.sourceunitcost
            new CultureLineSeedItem("entity.sourceecheader.sourceunitcost", "en-US", "单位成本_us", "单位成本"),
            // entity.sourceecheader.sourceunitcost
            new CultureLineSeedItem("entity.sourceecheader.sourceunitcost", "ja-JP", "单位成本_jp", "单位成本"),
            // entity.sourceecheader.sourceunitcost
            new CultureLineSeedItem("entity.sourceecheader.sourceunitcost", "zh-CN", "单位成本", "单位成本"),
            // entity.sourceecheader.sourceunitcost
            new CultureLineSeedItem("entity.sourceecheader.sourceunitcost", "zh-HK", "单位成本_hk", "单位成本"),

            // entity.sourceecheader.sourcetoolingmodificationcost
            new CultureLineSeedItem("entity.sourceecheader.sourcetoolingmodificationcost", "en-US", "模具装备改修费_us", "模具装备改修费"),
            // entity.sourceecheader.sourcetoolingmodificationcost
            new CultureLineSeedItem("entity.sourceecheader.sourcetoolingmodificationcost", "ja-JP", "模具装备改修费_jp", "模具装备改修费"),
            // entity.sourceecheader.sourcetoolingmodificationcost
            new CultureLineSeedItem("entity.sourceecheader.sourcetoolingmodificationcost", "zh-CN", "模具装备改修费", "模具装备改修费"),
            // entity.sourceecheader.sourcetoolingmodificationcost
            new CultureLineSeedItem("entity.sourceecheader.sourcetoolingmodificationcost", "zh-HK", "模具装备改修费_hk", "模具装备改修费"),

            // entity.sourceecheader.sourcerelateddrawing
            new CultureLineSeedItem("entity.sourceecheader.sourcerelateddrawing", "en-US", "相关图纸_us", "相关图纸"),
            // entity.sourceecheader.sourcerelateddrawing
            new CultureLineSeedItem("entity.sourceecheader.sourcerelateddrawing", "ja-JP", "相关图纸_jp", "相关图纸"),
            // entity.sourceecheader.sourcerelateddrawing
            new CultureLineSeedItem("entity.sourceecheader.sourcerelateddrawing", "zh-CN", "相关图纸", "相关图纸"),
            // entity.sourceecheader.sourcerelateddrawing
            new CultureLineSeedItem("entity.sourceecheader.sourcerelateddrawing", "zh-HK", "相关图纸_hk", "相关图纸"),

            // entity.sourceecheader.sourceeccontent
            new CultureLineSeedItem("entity.sourceecheader.sourceeccontent", "en-US", "设变内容_us", "设变内容（富文本 HTML）"),
            // entity.sourceecheader.sourceeccontent
            new CultureLineSeedItem("entity.sourceecheader.sourceeccontent", "ja-JP", "设变内容_jp", "设变内容（富文本 HTML）"),
            // entity.sourceecheader.sourceeccontent
            new CultureLineSeedItem("entity.sourceecheader.sourceeccontent", "zh-CN", "设变内容", "设变内容（富文本 HTML）"),
            // entity.sourceecheader.sourceeccontent
            new CultureLineSeedItem("entity.sourceecheader.sourceeccontent", "zh-HK", "设变内容_hk", "设变内容（富文本 HTML）"),

            // entity.sourceecheader.sourceecdetails
            new CultureLineSeedItem("entity.sourceecheader.sourceecdetails", "en-US", "设变来源明细列表_us", "设变来源明细列表"),
            // entity.sourceecheader.sourceecdetails
            new CultureLineSeedItem("entity.sourceecheader.sourceecdetails", "ja-JP", "设变来源明细列表_jp", "设变来源明细列表"),
            // entity.sourceecheader.sourceecdetails
            new CultureLineSeedItem("entity.sourceecheader.sourceecdetails", "zh-CN", "设变来源明细列表", "设变来源明细列表"),
            // entity.sourceecheader.sourceecdetails
            new CultureLineSeedItem("entity.sourceecheader.sourceecdetails", "zh-HK", "设变来源明细列表_hk", "设变来源明细列表"),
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
        cultureLine.ResourceGroup = "EngineeringChange";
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
