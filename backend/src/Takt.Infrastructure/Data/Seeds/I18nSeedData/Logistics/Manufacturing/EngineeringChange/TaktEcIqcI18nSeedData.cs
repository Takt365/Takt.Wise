// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcIqcI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktEcIqc 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktEcIqc 实体国际化翻译种子（键前缀 entity.eciqc.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEcIqcI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEcIqc 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 eciqc 实体翻译...", tenantCode);

        foreach (var item in GetEcIqcTranslations())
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

        TaktLogger.Information("TaktEcIqc 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEcIqc 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.eciqc._self / entity.eciqc.{{field}}；ResourceGroup=EngineeringChange；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEcIqcTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.eciqc._self
            new CultureLineSeedItem("entity.eciqc._self", "en-US", "Ec Iqc Information_us", "实体名称"),
            // entity.eciqc._self
            new CultureLineSeedItem("entity.eciqc._self", "ja-JP", "设变受检课信息_jp", "实体名称"),
            // entity.eciqc._self
            new CultureLineSeedItem("entity.eciqc._self", "zh-CN", "设变受检课信息", "实体名称"),
            // entity.eciqc._self
            new CultureLineSeedItem("entity.eciqc._self", "zh-HK", "设变受检课信息_hk", "实体名称"),

            // entity.eciqc.linenumber
            new CultureLineSeedItem("entity.eciqc.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.eciqc.linenumber
            new CultureLineSeedItem("entity.eciqc.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.eciqc.linenumber
            new CultureLineSeedItem("entity.eciqc.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.eciqc.linenumber
            new CultureLineSeedItem("entity.eciqc.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.eciqc.discontinuedstatus
            new CultureLineSeedItem("entity.eciqc.discontinuedstatus", "en-US", "停产状态_us", "停产状态（字典 logistics_discontinued_status）。同设变下任意成品未停产时为 Z0，全部停产时取保留明细状态。"),
            // entity.eciqc.discontinuedstatus
            new CultureLineSeedItem("entity.eciqc.discontinuedstatus", "ja-JP", "停产状态_jp", "停产状态（字典 logistics_discontinued_status）。同设变下任意成品未停产时为 Z0，全部停产时取保留明细状态。"),
            // entity.eciqc.discontinuedstatus
            new CultureLineSeedItem("entity.eciqc.discontinuedstatus", "zh-CN", "停产状态", "停产状态（字典 logistics_discontinued_status）。同设变下任意成品未停产时为 Z0，全部停产时取保留明细状态。"),
            // entity.eciqc.discontinuedstatus
            new CultureLineSeedItem("entity.eciqc.discontinuedstatus", "zh-HK", "停产状态_hk", "停产状态（字典 logistics_discontinued_status）。同设变下任意成品未停产时为 Z0，全部停产时取保留明细状态。"),

            // entity.eciqc.eccode
            new CultureLineSeedItem("entity.eciqc.eccode", "en-US", "设变单号_us", "设变单号（冗余：来自 TaktEcDetail.EcCode）"),
            // entity.eciqc.eccode
            new CultureLineSeedItem("entity.eciqc.eccode", "ja-JP", "设变单号_jp", "设变单号（冗余：来自 TaktEcDetail.EcCode）"),
            // entity.eciqc.eccode
            new CultureLineSeedItem("entity.eciqc.eccode", "zh-CN", "设变单号", "设变单号（冗余：来自 TaktEcDetail.EcCode）"),
            // entity.eciqc.eccode
            new CultureLineSeedItem("entity.eciqc.eccode", "zh-HK", "设变单号_hk", "设变单号（冗余：来自 TaktEcDetail.EcCode）"),

            // entity.eciqc.ecmodelcodegroup
            new CultureLineSeedItem("entity.eciqc.ecmodelcodegroup", "en-US", "机种编码组_us", "机种编码组（同设变下需检验明细的机种编码，分号分隔；ntext）"),
            // entity.eciqc.ecmodelcodegroup
            new CultureLineSeedItem("entity.eciqc.ecmodelcodegroup", "ja-JP", "机种编码组_jp", "机种编码组（同设变下需检验明细的机种编码，分号分隔；ntext）"),
            // entity.eciqc.ecmodelcodegroup
            new CultureLineSeedItem("entity.eciqc.ecmodelcodegroup", "zh-CN", "机种编码组", "机种编码组（同设变下需检验明细的机种编码，分号分隔；ntext）"),
            // entity.eciqc.ecmodelcodegroup
            new CultureLineSeedItem("entity.eciqc.ecmodelcodegroup", "zh-HK", "机种编码组_hk", "机种编码组（同设变下需检验明细的机种编码，分号分隔；ntext）"),

            // entity.eciqc.ecrootmaterialcodegroup
            new CultureLineSeedItem("entity.eciqc.ecrootmaterialcodegroup", "en-US", "根物料编码组_us", "根物料编码组（同设变下需检验明细的根物料编码，分号分隔；ntext）"),
            // entity.eciqc.ecrootmaterialcodegroup
            new CultureLineSeedItem("entity.eciqc.ecrootmaterialcodegroup", "ja-JP", "根物料编码组_jp", "根物料编码组（同设变下需检验明细的根物料编码，分号分隔；ntext）"),
            // entity.eciqc.ecrootmaterialcodegroup
            new CultureLineSeedItem("entity.eciqc.ecrootmaterialcodegroup", "zh-CN", "根物料编码组", "根物料编码组（同设变下需检验明细的根物料编码，分号分隔；ntext）"),
            // entity.eciqc.ecrootmaterialcodegroup
            new CultureLineSeedItem("entity.eciqc.ecrootmaterialcodegroup", "zh-HK", "根物料编码组_hk", "根物料编码组（同设变下需检验明细的根物料编码，分号分隔；ntext）"),

            // entity.eciqc.ecnewmaterialcodegroup
            new CultureLineSeedItem("entity.eciqc.ecnewmaterialcodegroup", "en-US", "新物料编码组_us", "新物料编码组（同设变下全部新品检验物料编码，分号分隔；ntext）"),
            // entity.eciqc.ecnewmaterialcodegroup
            new CultureLineSeedItem("entity.eciqc.ecnewmaterialcodegroup", "ja-JP", "新物料编码组_jp", "新物料编码组（同设变下全部新品检验物料编码，分号分隔；ntext）"),
            // entity.eciqc.ecnewmaterialcodegroup
            new CultureLineSeedItem("entity.eciqc.ecnewmaterialcodegroup", "zh-CN", "新物料编码组", "新物料编码组（同设变下全部新品检验物料编码，分号分隔；ntext）"),
            // entity.eciqc.ecnewmaterialcodegroup
            new CultureLineSeedItem("entity.eciqc.ecnewmaterialcodegroup", "zh-HK", "新物料编码组_hk", "新物料编码组（同设变下全部新品检验物料编码，分号分隔；ntext）"),

            // entity.eciqc.ecnewrequiresinspection
            new CultureLineSeedItem("entity.eciqc.ecnewrequiresinspection", "en-US", "新品检验_us", "新品检验（检查；冗余：来自保留明细；落行为 1）"),
            // entity.eciqc.ecnewrequiresinspection
            new CultureLineSeedItem("entity.eciqc.ecnewrequiresinspection", "ja-JP", "新品检验_jp", "新品检验（检查；冗余：来自保留明细；落行为 1）"),
            // entity.eciqc.ecnewrequiresinspection
            new CultureLineSeedItem("entity.eciqc.ecnewrequiresinspection", "zh-CN", "新品检验", "新品检验（检查；冗余：来自保留明细；落行为 1）"),
            // entity.eciqc.ecnewrequiresinspection
            new CultureLineSeedItem("entity.eciqc.ecnewrequiresinspection", "zh-HK", "新品检验_hk", "新品检验（检查；冗余：来自保留明细；落行为 1）"),

            // entity.eciqc.isimplemented
            new CultureLineSeedItem("entity.eciqc.isimplemented", "en-US", "实施_us", "是否实施（0=否 1=是，字典 sys_yes_no）"),
            // entity.eciqc.isimplemented
            new CultureLineSeedItem("entity.eciqc.isimplemented", "ja-JP", "实施_jp", "是否实施（0=否 1=是，字典 sys_yes_no）"),
            // entity.eciqc.isimplemented
            new CultureLineSeedItem("entity.eciqc.isimplemented", "zh-CN", "实施", "是否实施（0=否 1=是，字典 sys_yes_no）"),
            // entity.eciqc.isimplemented
            new CultureLineSeedItem("entity.eciqc.isimplemented", "zh-HK", "实施_hk", "是否实施（0=否 1=是，字典 sys_yes_no）"),

            // entity.eciqc.inspectiondate
            new CultureLineSeedItem("entity.eciqc.inspectiondate", "en-US", "检验日期_us", "检验日期"),
            // entity.eciqc.inspectiondate
            new CultureLineSeedItem("entity.eciqc.inspectiondate", "ja-JP", "检验日期_jp", "检验日期"),
            // entity.eciqc.inspectiondate
            new CultureLineSeedItem("entity.eciqc.inspectiondate", "zh-CN", "检验日期", "检验日期"),
            // entity.eciqc.inspectiondate
            new CultureLineSeedItem("entity.eciqc.inspectiondate", "zh-HK", "检验日期_hk", "检验日期"),

            // entity.eciqc.execcontent
            new CultureLineSeedItem("entity.eciqc.execcontent", "en-US", "执行内容_us", "执行内容（按新物料编码组拆行：物料:检验单10位:序号4位:PASS; 多行组合；缺省检验单 4300000000:0010；nvarchar Length=-1）"),
            // entity.eciqc.execcontent
            new CultureLineSeedItem("entity.eciqc.execcontent", "ja-JP", "执行内容_jp", "执行内容（按新物料编码组拆行：物料:检验单10位:序号4位:PASS; 多行组合；缺省检验单 4300000000:0010；nvarchar Length=-1）"),
            // entity.eciqc.execcontent
            new CultureLineSeedItem("entity.eciqc.execcontent", "zh-CN", "执行内容", "执行内容（按新物料编码组拆行：物料:检验单10位:序号4位:PASS; 多行组合；缺省检验单 4300000000:0010；nvarchar Length=-1）"),
            // entity.eciqc.execcontent
            new CultureLineSeedItem("entity.eciqc.execcontent", "zh-HK", "执行内容_hk", "执行内容（按新物料编码组拆行：物料:检验单10位:序号4位:PASS; 多行组合；缺省检验单 4300000000:0010；nvarchar Length=-1）"),

            // entity.eciqc.deptcode
            new CultureLineSeedItem("entity.eciqc.deptcode", "en-US", "部门编码_us", "部门编码（TaktDept.DeptCode；本表固定课别）"),
            // entity.eciqc.deptcode
            new CultureLineSeedItem("entity.eciqc.deptcode", "ja-JP", "部门编码_jp", "部门编码（TaktDept.DeptCode；本表固定课别）"),
            // entity.eciqc.deptcode
            new CultureLineSeedItem("entity.eciqc.deptcode", "zh-CN", "部门编码", "部门编码（TaktDept.DeptCode；本表固定课别）"),
            // entity.eciqc.deptcode
            new CultureLineSeedItem("entity.eciqc.deptcode", "zh-HK", "部门编码_hk", "部门编码（TaktDept.DeptCode；本表固定课别）"),

            // entity.eciqc.deptname
            new CultureLineSeedItem("entity.eciqc.deptname", "en-US", "部门名称_us", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),
            // entity.eciqc.deptname
            new CultureLineSeedItem("entity.eciqc.deptname", "ja-JP", "部门名称_jp", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),
            // entity.eciqc.deptname
            new CultureLineSeedItem("entity.eciqc.deptname", "zh-CN", "部门名称", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),
            // entity.eciqc.deptname
            new CultureLineSeedItem("entity.eciqc.deptname", "zh-HK", "部门名称_hk", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),

            // entity.eciqc.ecimplscope
            new CultureLineSeedItem("entity.eciqc.ecimplscope", "en-US", "实施范围_us", "实施范围（冗余：来自 TaktEcDetail.EcImplScope）"),
            // entity.eciqc.ecimplscope
            new CultureLineSeedItem("entity.eciqc.ecimplscope", "ja-JP", "实施范围_jp", "实施范围（冗余：来自 TaktEcDetail.EcImplScope）"),
            // entity.eciqc.ecimplscope
            new CultureLineSeedItem("entity.eciqc.ecimplscope", "zh-CN", "实施范围", "实施范围（冗余：来自 TaktEcDetail.EcImplScope）"),
            // entity.eciqc.ecimplscope
            new CultureLineSeedItem("entity.eciqc.ecimplscope", "zh-HK", "实施范围_hk", "实施范围（冗余：来自 TaktEcDetail.EcImplScope）"),

            // entity.eciqc.eccontrolscope
            new CultureLineSeedItem("entity.eciqc.eccontrolscope", "en-US", "控制范围_us", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；受检固定按设变 DictValue=3）"),
            // entity.eciqc.eccontrolscope
            new CultureLineSeedItem("entity.eciqc.eccontrolscope", "ja-JP", "控制范围_jp", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；受检固定按设变 DictValue=3）"),
            // entity.eciqc.eccontrolscope
            new CultureLineSeedItem("entity.eciqc.eccontrolscope", "zh-CN", "控制范围", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；受检固定按设变 DictValue=3）"),
            // entity.eciqc.eccontrolscope
            new CultureLineSeedItem("entity.eciqc.eccontrolscope", "zh-HK", "控制范围_hk", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；受检固定按设变 DictValue=3）"),

            // entity.eciqc.ecgrainkey
            new CultureLineSeedItem("entity.eciqc.ecgrainkey", "en-US", "执行去重键_us", "执行行去重键（受检为设变单号；同一键的明细共用本行。ntext；禁止进索引）"),
            // entity.eciqc.ecgrainkey
            new CultureLineSeedItem("entity.eciqc.ecgrainkey", "ja-JP", "执行去重键_jp", "执行行去重键（受检为设变单号；同一键的明细共用本行。ntext；禁止进索引）"),
            // entity.eciqc.ecgrainkey
            new CultureLineSeedItem("entity.eciqc.ecgrainkey", "zh-CN", "执行去重键", "执行行去重键（受检为设变单号；同一键的明细共用本行。ntext；禁止进索引）"),
            // entity.eciqc.ecgrainkey
            new CultureLineSeedItem("entity.eciqc.ecgrainkey", "zh-HK", "执行去重键_hk", "执行行去重键（受检为设变单号；同一键的明细共用本行。ntext；禁止进索引）"),

            // entity.eciqc.isobsolete
            new CultureLineSeedItem("entity.eciqc.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是）"),
            // entity.eciqc.isobsolete
            new CultureLineSeedItem("entity.eciqc.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是）"),
            // entity.eciqc.isobsolete
            new CultureLineSeedItem("entity.eciqc.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是）"),
            // entity.eciqc.isobsolete
            new CultureLineSeedItem("entity.eciqc.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是）"),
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
