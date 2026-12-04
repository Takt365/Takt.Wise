// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcTeI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktEcTe 实体字段国际化种子（已对齐前端 locales：src/locales/logistics/manufacturing/engineering-change/ec-te）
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
/// TaktEcTe 实体国际化翻译种子（键前缀 entity.ecte.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEcTeI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEcTe 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 ecte 实体翻译...", tenantCode);

        foreach (var item in GetEcTeTranslations())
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

        TaktLogger.Information("TaktEcTe 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEcTe 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.ecte._self / entity.ecte.{{field}}；ResourceGroup=EngineeringChange；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEcTeTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.ecte._self
            new CultureLineSeedItem("entity.ecte._self", "en-US", "Ec Te Information_us", "实体名称"),
            // entity.ecte._self
            new CultureLineSeedItem("entity.ecte._self", "ja-JP", "设变技术课主表信息_jp", "实体名称"),
            // entity.ecte._self
            new CultureLineSeedItem("entity.ecte._self", "zh-CN", "设变技术课主表信息", "实体名称"),
            // entity.ecte._self
            new CultureLineSeedItem("entity.ecte._self", "zh-HK", "设变技术课主表信息_hk", "实体名称"),

            // entity.ecte.eccode
            new CultureLineSeedItem("entity.ecte.eccode", "en-US", "设变单号_us", "设变单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 设变单号规则生成并展示，非手输；单据类型菜单：技术部门）"),
            // entity.ecte.eccode
            new CultureLineSeedItem("entity.ecte.eccode", "ja-JP", "设变单号_jp", "设变单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 设变单号规则生成并展示，非手输；单据类型菜单：技术部门）"),
            // entity.ecte.eccode
            new CultureLineSeedItem("entity.ecte.eccode", "zh-CN", "设变单号", "设变单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 设变单号规则生成并展示，非手输；单据类型菜单：技术部门）"),
            // entity.ecte.eccode
            new CultureLineSeedItem("entity.ecte.eccode", "zh-HK", "设变单号_hk", "设变单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 设变单号规则生成并展示，非手输；单据类型菜单：技术部门）"),

            // entity.ecte.ecissuedate
            new CultureLineSeedItem("entity.ecte.ecissuedate", "en-US", "发行日期_us", "发行日期"),
            // entity.ecte.ecissuedate
            new CultureLineSeedItem("entity.ecte.ecissuedate", "ja-JP", "发行日期_jp", "发行日期"),
            // entity.ecte.ecissuedate
            new CultureLineSeedItem("entity.ecte.ecissuedate", "zh-CN", "发行日期", "发行日期"),
            // entity.ecte.ecissuedate
            new CultureLineSeedItem("entity.ecte.ecissuedate", "zh-HK", "发行日期_hk", "发行日期"),

            // entity.ecte.changestatus
            new CultureLineSeedItem("entity.ecte.changestatus", "en-US", "变更状态_us", "变更状态（字典 logistics_manufacturing_ec_status；1=工作的，2=取消的，3=发行的，4=P.P中变更的，5=固定的，6=挂起的，7=拒绝的；默认 5=固定的，表示设变将被实施）"),
            // entity.ecte.changestatus
            new CultureLineSeedItem("entity.ecte.changestatus", "ja-JP", "变更状态_jp", "变更状态（字典 logistics_manufacturing_ec_status；1=工作的，2=取消的，3=发行的，4=P.P中变更的，5=固定的，6=挂起的，7=拒绝的；默认 5=固定的，表示设变将被实施）"),
            // entity.ecte.changestatus
            new CultureLineSeedItem("entity.ecte.changestatus", "zh-CN", "变更状态", "变更状态（字典 logistics_manufacturing_ec_status；1=工作的，2=取消的，3=发行的，4=P.P中变更的，5=固定的，6=挂起的，7=拒绝的；默认 5=固定的，表示设变将被实施）"),
            // entity.ecte.changestatus
            new CultureLineSeedItem("entity.ecte.changestatus", "zh-HK", "变更状态_hk", "变更状态（字典 logistics_manufacturing_ec_status；1=工作的，2=取消的，3=发行的，4=P.P中变更的，5=固定的，6=挂起的，7=拒绝的；默认 5=固定的，表示设变将被实施）"),

            // entity.ecte.ectitle
            new CultureLineSeedItem("entity.ecte.ectitle", "en-US", "设变标题_us", "设变标题"),
            // entity.ecte.ectitle
            new CultureLineSeedItem("entity.ecte.ectitle", "ja-JP", "设变标题_jp", "设变标题"),
            // entity.ecte.ectitle
            new CultureLineSeedItem("entity.ecte.ectitle", "zh-CN", "设变标题", "设变标题"),
            // entity.ecte.ectitle
            new CultureLineSeedItem("entity.ecte.ectitle", "zh-HK", "设变标题_hk", "设变标题"),

            // entity.ecte.eccontent
            new CultureLineSeedItem("entity.ecte.eccontent", "en-US", "设变内容_us", "设变内容（富文本 HTML）"),
            // entity.ecte.eccontent
            new CultureLineSeedItem("entity.ecte.eccontent", "ja-JP", "设变内容_jp", "设变内容（富文本 HTML）"),
            // entity.ecte.eccontent
            new CultureLineSeedItem("entity.ecte.eccontent", "zh-CN", "设变内容", "设变内容（富文本 HTML）"),
            // entity.ecte.eccontent
            new CultureLineSeedItem("entity.ecte.eccontent", "zh-HK", "设变内容_hk", "设变内容（富文本 HTML）"),

            // entity.ecte.ecleader
            new CultureLineSeedItem("entity.ecte.ecleader", "en-US", "设变担当_us", "设变担当（选项 TaktEcGroups/options?ecGroupCategory=1；DictValue=EcGroupCode，DictLabel=EcGroupName）"),
            // entity.ecte.ecleader
            new CultureLineSeedItem("entity.ecte.ecleader", "ja-JP", "设变担当_jp", "设变担当（选项 TaktEcGroups/options?ecGroupCategory=1；DictValue=EcGroupCode，DictLabel=EcGroupName）"),
            // entity.ecte.ecleader
            new CultureLineSeedItem("entity.ecte.ecleader", "zh-CN", "设变担当", "设变担当（选项 TaktEcGroups/options?ecGroupCategory=1；DictValue=EcGroupCode，DictLabel=EcGroupName）"),
            // entity.ecte.ecleader
            new CultureLineSeedItem("entity.ecte.ecleader", "zh-HK", "设变担当_hk", "设变担当（选项 TaktEcGroups/options?ecGroupCategory=1；DictValue=EcGroupCode，DictLabel=EcGroupName）"),

            // entity.ecte.eclossamount
            new CultureLineSeedItem("entity.ecte.eclossamount", "en-US", "损失金额_us", "损失金额"),
            // entity.ecte.eclossamount
            new CultureLineSeedItem("entity.ecte.eclossamount", "ja-JP", "损失金额_jp", "损失金额"),
            // entity.ecte.eclossamount
            new CultureLineSeedItem("entity.ecte.eclossamount", "zh-CN", "损失金额", "损失金额"),
            // entity.ecte.eclossamount
            new CultureLineSeedItem("entity.ecte.eclossamount", "zh-HK", "损失金额_hk", "损失金额"),

            // entity.ecte.ecimplscope
            new CultureLineSeedItem("entity.ecte.ecimplscope", "en-US", "实施范围_us", "实施范围（字典 logistics_manufacturing_ec_impl_scope_category；1=全仕向，2=部管，3=内部，4=技术）"),
            // entity.ecte.ecimplscope
            new CultureLineSeedItem("entity.ecte.ecimplscope", "ja-JP", "实施范围_jp", "实施范围（字典 logistics_manufacturing_ec_impl_scope_category；1=全仕向，2=部管，3=内部，4=技术）"),
            // entity.ecte.ecimplscope
            new CultureLineSeedItem("entity.ecte.ecimplscope", "zh-CN", "实施范围", "实施范围（字典 logistics_manufacturing_ec_impl_scope_category；1=全仕向，2=部管，3=内部，4=技术）"),
            // entity.ecte.ecimplscope
            new CultureLineSeedItem("entity.ecte.ecimplscope", "zh-HK", "实施范围_hk", "实施范围（字典 logistics_manufacturing_ec_impl_scope_category；1=全仕向，2=部管，3=内部，4=技术）"),

            // entity.ecte.eccontrolscope
            new CultureLineSeedItem("entity.ecte.eccontrolscope", "en-US", "控制范围_us", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品，2=按机种，3=按设变，4=不管理），只记录生管/制二/制一/品管；全仕向时生管与此相同。采购/受检/部管/电子物料/制技固定设变+机种（DictValue=2）"),
            // entity.ecte.eccontrolscope
            new CultureLineSeedItem("entity.ecte.eccontrolscope", "ja-JP", "控制范围_jp", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品，2=按机种，3=按设变，4=不管理），只记录生管/制二/制一/品管；全仕向时生管与此相同。采购/受检/部管/电子物料/制技固定设变+机种（DictValue=2）"),
            // entity.ecte.eccontrolscope
            new CultureLineSeedItem("entity.ecte.eccontrolscope", "zh-CN", "控制范围", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品，2=按机种，3=按设变，4=不管理），只记录生管/制二/制一/品管；全仕向时生管与此相同。采购/受检/部管/电子物料/制技固定设变+机种（DictValue=2）"),
            // entity.ecte.eccontrolscope
            new CultureLineSeedItem("entity.ecte.eccontrolscope", "zh-HK", "控制范围_hk", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品，2=按机种，3=按设变，4=不管理），只记录生管/制二/制一/品管；全仕向时生管与此相同。采购/受检/部管/电子物料/制技固定设变+机种（DictValue=2）"),

            // entity.ecte.ecoldpartdisposition
            new CultureLineSeedItem("entity.ecte.ecoldpartdisposition", "en-US", "旧品处理_us", "旧品处理（可空；非空须按旧物料逐段「旧物料:处理方式;」，分号分隔；旧物料≤20；处理方式字典 logistics_manufacturing_ec_old_part_disposition；1=转用 2=废弃 3=返工 4=消耗 5=无处理 9=未定；由明细旧物料+旧品处理聚合；ntext）"),
            // entity.ecte.ecoldpartdisposition
            new CultureLineSeedItem("entity.ecte.ecoldpartdisposition", "ja-JP", "旧品处理_jp", "旧品处理（可空；非空须按旧物料逐段「旧物料:处理方式;」，分号分隔；旧物料≤20；处理方式字典 logistics_manufacturing_ec_old_part_disposition；1=转用 2=废弃 3=返工 4=消耗 5=无处理 9=未定；由明细旧物料+旧品处理聚合；ntext）"),
            // entity.ecte.ecoldpartdisposition
            new CultureLineSeedItem("entity.ecte.ecoldpartdisposition", "zh-CN", "旧品处理", "旧品处理（可空；非空须按旧物料逐段「旧物料:处理方式;」，分号分隔；旧物料≤20；处理方式字典 logistics_manufacturing_ec_old_part_disposition；1=转用 2=废弃 3=返工 4=消耗 5=无处理 9=未定；由明细旧物料+旧品处理聚合；ntext）"),
            // entity.ecte.ecoldpartdisposition
            new CultureLineSeedItem("entity.ecte.ecoldpartdisposition", "zh-HK", "旧品处理_hk", "旧品处理（可空；非空须按旧物料逐段「旧物料:处理方式;」，分号分隔；旧物料≤20；处理方式字典 logistics_manufacturing_ec_old_part_disposition；1=转用 2=废弃 3=返工 4=消耗 5=无处理 9=未定；由明细旧物料+旧品处理聚合；ntext）"),

            // entity.ecte.ecentrydate
            new CultureLineSeedItem("entity.ecte.ecentrydate", "en-US", "录入日期_us", "录入日期"),
            // entity.ecte.ecentrydate
            new CultureLineSeedItem("entity.ecte.ecentrydate", "ja-JP", "录入日期_jp", "录入日期"),
            // entity.ecte.ecentrydate
            new CultureLineSeedItem("entity.ecte.ecentrydate", "zh-CN", "录入日期", "录入日期"),
            // entity.ecte.ecentrydate
            new CultureLineSeedItem("entity.ecte.ecentrydate", "zh-HK", "录入日期_hk", "录入日期"),

            // entity.ecte.ecstatus
            new CultureLineSeedItem("entity.ecte.ecstatus", "en-US", "设变状态_us", "设变状态（字典 logistics_manufacturing_ec_te_status；1=发行，2=执行中，3=完成；由各部门执行表自动回写：任一有输入→2，全部填写→3，否则→1）"),
            // entity.ecte.ecstatus
            new CultureLineSeedItem("entity.ecte.ecstatus", "ja-JP", "设变状态_jp", "设变状态（字典 logistics_manufacturing_ec_te_status；1=发行，2=执行中，3=完成；由各部门执行表自动回写：任一有输入→2，全部填写→3，否则→1）"),
            // entity.ecte.ecstatus
            new CultureLineSeedItem("entity.ecte.ecstatus", "zh-CN", "设变状态", "设变状态（字典 logistics_manufacturing_ec_te_status；1=发行，2=执行中，3=完成；由各部门执行表自动回写：任一有输入→2，全部填写→3，否则→1）"),
            // entity.ecte.ecstatus
            new CultureLineSeedItem("entity.ecte.ecstatus", "zh-HK", "设变状态_hk", "设变状态（字典 logistics_manufacturing_ec_te_status；1=发行，2=执行中，3=完成；由各部门执行表自动回写：任一有输入→2，全部填写→3，否则→1）"),

            // entity.ecte.ecdetails
            new CultureLineSeedItem("entity.ecte.ecdetails", "en-US", "设变明细列表_us", "设变明细列表（技术阶段一：③，BOM/料号变更行）"),
            // entity.ecte.ecdetails
            new CultureLineSeedItem("entity.ecte.ecdetails", "ja-JP", "设变明细列表_jp", "设变明细列表（技术阶段一：③，BOM/料号变更行）"),
            // entity.ecte.ecdetails
            new CultureLineSeedItem("entity.ecte.ecdetails", "zh-CN", "设变明细列表", "设变明细列表（技术阶段一：③，BOM/料号变更行）"),
            // entity.ecte.ecdetails
            new CultureLineSeedItem("entity.ecte.ecdetails", "zh-HK", "设变明细列表_hk", "设变明细列表（技术阶段一：③，BOM/料号变更行）"),

            // entity.ecte.attachments
            new CultureLineSeedItem("entity.ecte.attachments", "en-US", "设变附件列表_us", "设变附件列表（技术阶段一：②，联络/EPP/FPP 等文档）"),
            // entity.ecte.attachments
            new CultureLineSeedItem("entity.ecte.attachments", "ja-JP", "设变附件列表_jp", "设变附件列表（技术阶段一：②，联络/EPP/FPP 等文档）"),
            // entity.ecte.attachments
            new CultureLineSeedItem("entity.ecte.attachments", "zh-CN", "设变附件列表", "设变附件列表（技术阶段一：②，联络/EPP/FPP 等文档）"),
            // entity.ecte.attachments
            new CultureLineSeedItem("entity.ecte.attachments", "zh-HK", "设变附件列表_hk", "设变附件列表（技术阶段一：②，联络/EPP/FPP 等文档）"),

            // entity.ecte.notifications
            new CultureLineSeedItem("entity.ecte.notifications", "en-US", "设变通知列表_us", "设变通知列表（技术阶段一：④，发行通知至各部门）"),
            // entity.ecte.notifications
            new CultureLineSeedItem("entity.ecte.notifications", "ja-JP", "设变通知列表_jp", "设变通知列表（技术阶段一：④，发行通知至各部门）"),
            // entity.ecte.notifications
            new CultureLineSeedItem("entity.ecte.notifications", "zh-CN", "设变通知列表", "设变通知列表（技术阶段一：④，发行通知至各部门）"),
            // entity.ecte.notifications
            new CultureLineSeedItem("entity.ecte.notifications", "zh-HK", "设变通知列表_hk", "设变通知列表（技术阶段一：④，发行通知至各部门）"),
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
