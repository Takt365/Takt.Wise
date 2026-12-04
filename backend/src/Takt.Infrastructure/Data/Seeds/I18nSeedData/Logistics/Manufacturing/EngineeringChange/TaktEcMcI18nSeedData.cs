// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcMcI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktEcMc 实体字段国际化种子（已对齐前端 locales：src/locales/logistics/manufacturing/engineering-change/ec-mc）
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
/// TaktEcMc 实体国际化翻译种子（键前缀 entity.ecmc.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEcMcI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEcMc 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 ecmc 实体翻译...", tenantCode);

        foreach (var item in GetEcMcTranslations())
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

        TaktLogger.Information("TaktEcMc 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEcMc 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.ecmc._self / entity.ecmc.{{field}}；ResourceGroup=EngineeringChange；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEcMcTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.ecmc._self
            new CultureLineSeedItem("entity.ecmc._self", "en-US", "Ec Mc Information_us", "实体名称"),
            // entity.ecmc._self
            new CultureLineSeedItem("entity.ecmc._self", "ja-JP", "设变部管课信息_jp", "实体名称"),
            // entity.ecmc._self
            new CultureLineSeedItem("entity.ecmc._self", "zh-CN", "设变部管课信息", "实体名称"),
            // entity.ecmc._self
            new CultureLineSeedItem("entity.ecmc._self", "zh-HK", "设变部管课信息_hk", "实体名称"),

            // entity.ecmc.linenumber
            new CultureLineSeedItem("entity.ecmc.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.ecmc.linenumber
            new CultureLineSeedItem("entity.ecmc.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.ecmc.linenumber
            new CultureLineSeedItem("entity.ecmc.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.ecmc.linenumber
            new CultureLineSeedItem("entity.ecmc.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.ecmc.eccode
            new CultureLineSeedItem("entity.ecmc.eccode", "en-US", "设变单号_us", "设变单号（冗余：来自 TaktEcDetail.EcCode）"),
            // entity.ecmc.eccode
            new CultureLineSeedItem("entity.ecmc.eccode", "ja-JP", "设变单号_jp", "设变单号（冗余：来自 TaktEcDetail.EcCode）"),
            // entity.ecmc.eccode
            new CultureLineSeedItem("entity.ecmc.eccode", "zh-CN", "设变单号", "设变单号（冗余：来自 TaktEcDetail.EcCode）"),
            // entity.ecmc.eccode
            new CultureLineSeedItem("entity.ecmc.eccode", "zh-HK", "设变单号_hk", "设变单号（冗余：来自 TaktEcDetail.EcCode）"),

            // entity.ecmc.discontinuedstatus
            new CultureLineSeedItem("entity.ecmc.discontinuedstatus", "en-US", "停产状态_us", "停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）"),
            // entity.ecmc.discontinuedstatus
            new CultureLineSeedItem("entity.ecmc.discontinuedstatus", "ja-JP", "停产状态_jp", "停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）"),
            // entity.ecmc.discontinuedstatus
            new CultureLineSeedItem("entity.ecmc.discontinuedstatus", "zh-CN", "停产状态", "停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）"),
            // entity.ecmc.discontinuedstatus
            new CultureLineSeedItem("entity.ecmc.discontinuedstatus", "zh-HK", "停产状态_hk", "停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）"),

            // entity.ecmc.ecmodelcodegroup
            new CultureLineSeedItem("entity.ecmc.ecmodelcodegroup", "en-US", "机种编码组_us", "机种编码组（同设变下可见明细的机种编码，分号分隔；ntext）"),
            // entity.ecmc.ecmodelcodegroup
            new CultureLineSeedItem("entity.ecmc.ecmodelcodegroup", "ja-JP", "机种编码组_jp", "机种编码组（同设变下可见明细的机种编码，分号分隔；ntext）"),
            // entity.ecmc.ecmodelcodegroup
            new CultureLineSeedItem("entity.ecmc.ecmodelcodegroup", "zh-CN", "机种编码组", "机种编码组（同设变下可见明细的机种编码，分号分隔；ntext）"),
            // entity.ecmc.ecmodelcodegroup
            new CultureLineSeedItem("entity.ecmc.ecmodelcodegroup", "zh-HK", "机种编码组_hk", "机种编码组（同设变下可见明细的机种编码，分号分隔；ntext）"),

            // entity.ecmc.ecrootmaterialcodegroup
            new CultureLineSeedItem("entity.ecmc.ecrootmaterialcodegroup", "en-US", "根物料编码组_us", "根物料编码组（同设变下可见明细的根物料编码，分号分隔；ntext）"),
            // entity.ecmc.ecrootmaterialcodegroup
            new CultureLineSeedItem("entity.ecmc.ecrootmaterialcodegroup", "ja-JP", "根物料编码组_jp", "根物料编码组（同设变下可见明细的根物料编码，分号分隔；ntext）"),
            // entity.ecmc.ecrootmaterialcodegroup
            new CultureLineSeedItem("entity.ecmc.ecrootmaterialcodegroup", "zh-CN", "根物料编码组", "根物料编码组（同设变下可见明细的根物料编码，分号分隔；ntext）"),
            // entity.ecmc.ecrootmaterialcodegroup
            new CultureLineSeedItem("entity.ecmc.ecrootmaterialcodegroup", "zh-HK", "根物料编码组_hk", "根物料编码组（同设变下可见明细的根物料编码，分号分隔；ntext）"),

            // entity.ecmc.ecnewmaterialcodegroup
            new CultureLineSeedItem("entity.ecmc.ecnewmaterialcodegroup", "en-US", "新物料编码组_us", "新物料编码组（同设变下采购类型 F、仓库非 C003 的新物料编码，分号分隔；ntext）"),
            // entity.ecmc.ecnewmaterialcodegroup
            new CultureLineSeedItem("entity.ecmc.ecnewmaterialcodegroup", "ja-JP", "新物料编码组_jp", "新物料编码组（同设变下采购类型 F、仓库非 C003 的新物料编码，分号分隔；ntext）"),
            // entity.ecmc.ecnewmaterialcodegroup
            new CultureLineSeedItem("entity.ecmc.ecnewmaterialcodegroup", "zh-CN", "新物料编码组", "新物料编码组（同设变下采购类型 F、仓库非 C003 的新物料编码，分号分隔；ntext）"),
            // entity.ecmc.ecnewmaterialcodegroup
            new CultureLineSeedItem("entity.ecmc.ecnewmaterialcodegroup", "zh-HK", "新物料编码组_hk", "新物料编码组（同设变下采购类型 F、仓库非 C003 的新物料编码，分号分隔；ntext）"),

            // entity.ecmc.ecnewpurchasetype
            new CultureLineSeedItem("entity.ecmc.ecnewpurchasetype", "en-US", "新采购类型_us", "新采购类型（冗余：来自保留明细；落行多为 F）"),
            // entity.ecmc.ecnewpurchasetype
            new CultureLineSeedItem("entity.ecmc.ecnewpurchasetype", "ja-JP", "新采购类型_jp", "新采购类型（冗余：来自保留明细；落行多为 F）"),
            // entity.ecmc.ecnewpurchasetype
            new CultureLineSeedItem("entity.ecmc.ecnewpurchasetype", "zh-CN", "新采购类型", "新采购类型（冗余：来自保留明细；落行多为 F）"),
            // entity.ecmc.ecnewpurchasetype
            new CultureLineSeedItem("entity.ecmc.ecnewpurchasetype", "zh-HK", "新采购类型_hk", "新采购类型（冗余：来自保留明细；落行多为 F）"),

            // entity.ecmc.ecnewwarehouse
            new CultureLineSeedItem("entity.ecmc.ecnewwarehouse", "en-US", "新品仓库_us", "新品仓库（冗余：来自保留明细；非 C003）"),
            // entity.ecmc.ecnewwarehouse
            new CultureLineSeedItem("entity.ecmc.ecnewwarehouse", "ja-JP", "新品仓库_jp", "新品仓库（冗余：来自保留明细；非 C003）"),
            // entity.ecmc.ecnewwarehouse
            new CultureLineSeedItem("entity.ecmc.ecnewwarehouse", "zh-CN", "新品仓库", "新品仓库（冗余：来自保留明细；非 C003）"),
            // entity.ecmc.ecnewwarehouse
            new CultureLineSeedItem("entity.ecmc.ecnewwarehouse", "zh-HK", "新品仓库_hk", "新品仓库（冗余：来自保留明细；非 C003）"),

            // entity.ecmc.scheduleddate
            new CultureLineSeedItem("entity.ecmc.scheduleddate", "en-US", "预定日期_us", "预定日期（冗余：来自 TaktEcPc.ScheduledDate）"),
            // entity.ecmc.scheduleddate
            new CultureLineSeedItem("entity.ecmc.scheduleddate", "ja-JP", "预定日期_jp", "预定日期（冗余：来自 TaktEcPc.ScheduledDate）"),
            // entity.ecmc.scheduleddate
            new CultureLineSeedItem("entity.ecmc.scheduleddate", "zh-CN", "预定日期", "预定日期（冗余：来自 TaktEcPc.ScheduledDate）"),
            // entity.ecmc.scheduleddate
            new CultureLineSeedItem("entity.ecmc.scheduleddate", "zh-HK", "预定日期_hk", "预定日期（冗余：来自 TaktEcPc.ScheduledDate）"),

            // entity.ecmc.scheduledbatch
            new CultureLineSeedItem("entity.ecmc.scheduledbatch", "en-US", "预定批次_us", "预定批次（冗余：来自 TaktEcPc.ScheduledBatch）"),
            // entity.ecmc.scheduledbatch
            new CultureLineSeedItem("entity.ecmc.scheduledbatch", "ja-JP", "预定批次_jp", "预定批次（冗余：来自 TaktEcPc.ScheduledBatch）"),
            // entity.ecmc.scheduledbatch
            new CultureLineSeedItem("entity.ecmc.scheduledbatch", "zh-CN", "预定批次", "预定批次（冗余：来自 TaktEcPc.ScheduledBatch）"),
            // entity.ecmc.scheduledbatch
            new CultureLineSeedItem("entity.ecmc.scheduledbatch", "zh-HK", "预定批次_hk", "预定批次（冗余：来自 TaktEcPc.ScheduledBatch）"),

            // entity.ecmc.isimplemented
            new CultureLineSeedItem("entity.ecmc.isimplemented", "en-US", "实施_us", "是否实施（0=否 1=是，字典 sys_yes_no）"),
            // entity.ecmc.isimplemented
            new CultureLineSeedItem("entity.ecmc.isimplemented", "ja-JP", "实施_jp", "是否实施（0=否 1=是，字典 sys_yes_no）"),
            // entity.ecmc.isimplemented
            new CultureLineSeedItem("entity.ecmc.isimplemented", "zh-CN", "实施", "是否实施（0=否 1=是，字典 sys_yes_no）"),
            // entity.ecmc.isimplemented
            new CultureLineSeedItem("entity.ecmc.isimplemented", "zh-HK", "实施_hk", "是否实施（0=否 1=是，字典 sys_yes_no）"),

            // entity.ecmc.outbounddate
            new CultureLineSeedItem("entity.ecmc.outbounddate", "en-US", "出库日期_us", "出库日期"),
            // entity.ecmc.outbounddate
            new CultureLineSeedItem("entity.ecmc.outbounddate", "ja-JP", "出库日期_jp", "出库日期"),
            // entity.ecmc.outbounddate
            new CultureLineSeedItem("entity.ecmc.outbounddate", "zh-CN", "出库日期", "出库日期"),
            // entity.ecmc.outbounddate
            new CultureLineSeedItem("entity.ecmc.outbounddate", "zh-HK", "出库日期_hk", "出库日期"),

            // entity.ecmc.outboundbatch
            new CultureLineSeedItem("entity.ecmc.outboundbatch", "en-US", "出库批次_us", "出库批次"),
            // entity.ecmc.outboundbatch
            new CultureLineSeedItem("entity.ecmc.outboundbatch", "ja-JP", "出库批次_jp", "出库批次"),
            // entity.ecmc.outboundbatch
            new CultureLineSeedItem("entity.ecmc.outboundbatch", "zh-CN", "出库批次", "出库批次"),
            // entity.ecmc.outboundbatch
            new CultureLineSeedItem("entity.ecmc.outboundbatch", "zh-HK", "出库批次_hk", "出库批次"),

            // entity.ecmc.execcontent
            new CultureLineSeedItem("entity.ecmc.execcontent", "en-US", "执行内容_us", "执行内容（各部门通用；nvarchar Length=-1）"),
            // entity.ecmc.execcontent
            new CultureLineSeedItem("entity.ecmc.execcontent", "ja-JP", "执行内容_jp", "执行内容（各部门通用；nvarchar Length=-1）"),
            // entity.ecmc.execcontent
            new CultureLineSeedItem("entity.ecmc.execcontent", "zh-CN", "执行内容", "执行内容（各部门通用；nvarchar Length=-1）"),
            // entity.ecmc.execcontent
            new CultureLineSeedItem("entity.ecmc.execcontent", "zh-HK", "执行内容_hk", "执行内容（各部门通用；nvarchar Length=-1）"),

            // entity.ecmc.deptcode
            new CultureLineSeedItem("entity.ecmc.deptcode", "en-US", "部门编码_us", "部门编码（TaktDept.DeptCode；本表固定课别）"),
            // entity.ecmc.deptcode
            new CultureLineSeedItem("entity.ecmc.deptcode", "ja-JP", "部门编码_jp", "部门编码（TaktDept.DeptCode；本表固定课别）"),
            // entity.ecmc.deptcode
            new CultureLineSeedItem("entity.ecmc.deptcode", "zh-CN", "部门编码", "部门编码（TaktDept.DeptCode；本表固定课别）"),
            // entity.ecmc.deptcode
            new CultureLineSeedItem("entity.ecmc.deptcode", "zh-HK", "部门编码_hk", "部门编码（TaktDept.DeptCode；本表固定课别）"),

            // entity.ecmc.deptname
            new CultureLineSeedItem("entity.ecmc.deptname", "en-US", "部门名称_us", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),
            // entity.ecmc.deptname
            new CultureLineSeedItem("entity.ecmc.deptname", "ja-JP", "部门名称_jp", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),
            // entity.ecmc.deptname
            new CultureLineSeedItem("entity.ecmc.deptname", "zh-CN", "部门名称", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),
            // entity.ecmc.deptname
            new CultureLineSeedItem("entity.ecmc.deptname", "zh-HK", "部门名称_hk", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),

            // entity.ecmc.ecimplscope
            new CultureLineSeedItem("entity.ecmc.ecimplscope", "en-US", "实施范围_us", "实施范围（冗余：来自 TaktEcDetail.EcImplScope）"),
            // entity.ecmc.ecimplscope
            new CultureLineSeedItem("entity.ecmc.ecimplscope", "ja-JP", "实施范围_jp", "实施范围（冗余：来自 TaktEcDetail.EcImplScope）"),
            // entity.ecmc.ecimplscope
            new CultureLineSeedItem("entity.ecmc.ecimplscope", "zh-CN", "实施范围", "实施范围（冗余：来自 TaktEcDetail.EcImplScope）"),
            // entity.ecmc.ecimplscope
            new CultureLineSeedItem("entity.ecmc.ecimplscope", "zh-HK", "实施范围_hk", "实施范围（冗余：来自 TaktEcDetail.EcImplScope）"),

            // entity.ecmc.eccontrolscope
            new CultureLineSeedItem("entity.ecmc.eccontrolscope", "en-US", "控制范围_us", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品 2=按机种 3=按设变；跟随主表选中值）"),
            // entity.ecmc.eccontrolscope
            new CultureLineSeedItem("entity.ecmc.eccontrolscope", "ja-JP", "控制范围_jp", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品 2=按机种 3=按设变；跟随主表选中值）"),
            // entity.ecmc.eccontrolscope
            new CultureLineSeedItem("entity.ecmc.eccontrolscope", "zh-CN", "控制范围", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品 2=按机种 3=按设变；跟随主表选中值）"),
            // entity.ecmc.eccontrolscope
            new CultureLineSeedItem("entity.ecmc.eccontrolscope", "zh-HK", "控制范围_hk", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品 2=按机种 3=按设变；跟随主表选中值）"),

            // entity.ecmc.ecgrainkey
            new CultureLineSeedItem("entity.ecmc.ecgrainkey", "en-US", "执行去重键_us", "执行行去重键（按控制范围：按成品/按机种/按设变；同一键的明细共用本行。ntext；禁止进索引）"),
            // entity.ecmc.ecgrainkey
            new CultureLineSeedItem("entity.ecmc.ecgrainkey", "ja-JP", "执行去重键_jp", "执行行去重键（按控制范围：按成品/按机种/按设变；同一键的明细共用本行。ntext；禁止进索引）"),
            // entity.ecmc.ecgrainkey
            new CultureLineSeedItem("entity.ecmc.ecgrainkey", "zh-CN", "执行去重键", "执行行去重键（按控制范围：按成品/按机种/按设变；同一键的明细共用本行。ntext；禁止进索引）"),
            // entity.ecmc.ecgrainkey
            new CultureLineSeedItem("entity.ecmc.ecgrainkey", "zh-HK", "执行去重键_hk", "执行行去重键（按控制范围：按成品/按机种/按设变；同一键的明细共用本行。ntext；禁止进索引）"),

            // entity.ecmc.isobsolete
            new CultureLineSeedItem("entity.ecmc.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是）"),
            // entity.ecmc.isobsolete
            new CultureLineSeedItem("entity.ecmc.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是）"),
            // entity.ecmc.isobsolete
            new CultureLineSeedItem("entity.ecmc.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是）"),
            // entity.ecmc.isobsolete
            new CultureLineSeedItem("entity.ecmc.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是）"),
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
