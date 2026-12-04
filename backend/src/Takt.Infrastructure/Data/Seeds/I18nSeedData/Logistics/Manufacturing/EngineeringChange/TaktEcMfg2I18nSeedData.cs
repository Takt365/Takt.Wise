// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcMfg2I18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktEcMfg2 实体字段国际化种子（已对齐前端 locales：src/locales/logistics/manufacturing/engineering-change/ec-mfg2）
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
/// TaktEcMfg2 实体国际化翻译种子（键前缀 entity.ecmfg2.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEcMfg2I18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEcMfg2 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 ecmfg2 实体翻译...", tenantCode);

        foreach (var item in GetEcMfg2Translations())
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

        TaktLogger.Information("TaktEcMfg2 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEcMfg2 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.ecmfg2._self / entity.ecmfg2.{{field}}；ResourceGroup=EngineeringChange；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEcMfg2Translations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.ecmfg2._self
            new CultureLineSeedItem("entity.ecmfg2._self", "en-US", "Ec Mfg2 Information_us", "实体名称"),
            // entity.ecmfg2._self
            new CultureLineSeedItem("entity.ecmfg2._self", "ja-JP", "设变制造2课信息_jp", "实体名称"),
            // entity.ecmfg2._self
            new CultureLineSeedItem("entity.ecmfg2._self", "zh-CN", "设变制造2课信息", "实体名称"),
            // entity.ecmfg2._self
            new CultureLineSeedItem("entity.ecmfg2._self", "zh-HK", "设变制造2课信息_hk", "实体名称"),

            // entity.ecmfg2.linenumber
            new CultureLineSeedItem("entity.ecmfg2.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.ecmfg2.linenumber
            new CultureLineSeedItem("entity.ecmfg2.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.ecmfg2.linenumber
            new CultureLineSeedItem("entity.ecmfg2.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.ecmfg2.linenumber
            new CultureLineSeedItem("entity.ecmfg2.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.ecmfg2.eccode
            new CultureLineSeedItem("entity.ecmfg2.eccode", "en-US", "设变单号_us", "设变单号（冗余：来自 TaktEcDetail.EcCode）"),
            // entity.ecmfg2.eccode
            new CultureLineSeedItem("entity.ecmfg2.eccode", "ja-JP", "设变单号_jp", "设变单号（冗余：来自 TaktEcDetail.EcCode）"),
            // entity.ecmfg2.eccode
            new CultureLineSeedItem("entity.ecmfg2.eccode", "zh-CN", "设变单号", "设变单号（冗余：来自 TaktEcDetail.EcCode）"),
            // entity.ecmfg2.eccode
            new CultureLineSeedItem("entity.ecmfg2.eccode", "zh-HK", "设变单号_hk", "设变单号（冗余：来自 TaktEcDetail.EcCode）"),

            // entity.ecmfg2.discontinuedstatus
            new CultureLineSeedItem("entity.ecmfg2.discontinuedstatus", "en-US", "停产状态_us", "停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）"),
            // entity.ecmfg2.discontinuedstatus
            new CultureLineSeedItem("entity.ecmfg2.discontinuedstatus", "ja-JP", "停产状态_jp", "停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）"),
            // entity.ecmfg2.discontinuedstatus
            new CultureLineSeedItem("entity.ecmfg2.discontinuedstatus", "zh-CN", "停产状态", "停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）"),
            // entity.ecmfg2.discontinuedstatus
            new CultureLineSeedItem("entity.ecmfg2.discontinuedstatus", "zh-HK", "停产状态_hk", "停产状态（冗余：来自 TaktEcDetail.DiscontinuedStatus）"),

            // entity.ecmfg2.ecmodelcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecmodelcodegroup", "en-US", "机种编码组_us", "机种编码组（单个或多个机种，分号分隔；ntext）"),
            // entity.ecmfg2.ecmodelcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecmodelcodegroup", "ja-JP", "机种编码组_jp", "机种编码组（单个或多个机种，分号分隔；ntext）"),
            // entity.ecmfg2.ecmodelcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecmodelcodegroup", "zh-CN", "机种编码组", "机种编码组（单个或多个机种，分号分隔；ntext）"),
            // entity.ecmfg2.ecmodelcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecmodelcodegroup", "zh-HK", "机种编码组_hk", "机种编码组（单个或多个机种，分号分隔；ntext）"),

            // entity.ecmfg2.ecrootmaterialcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecrootmaterialcodegroup", "en-US", "根物料编码组_us", "根物料编码组（同去重键下的根物料编码，分号分隔；ntext，按机种时同机种根物料可能很多）"),
            // entity.ecmfg2.ecrootmaterialcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecrootmaterialcodegroup", "ja-JP", "根物料编码组_jp", "根物料编码组（同去重键下的根物料编码，分号分隔；ntext，按机种时同机种根物料可能很多）"),
            // entity.ecmfg2.ecrootmaterialcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecrootmaterialcodegroup", "zh-CN", "根物料编码组", "根物料编码组（同去重键下的根物料编码，分号分隔；ntext，按机种时同机种根物料可能很多）"),
            // entity.ecmfg2.ecrootmaterialcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecrootmaterialcodegroup", "zh-HK", "根物料编码组_hk", "根物料编码组（同去重键下的根物料编码，分号分隔；ntext，按机种时同机种根物料可能很多）"),

            // entity.ecmfg2.ecparentmaterialcode
            new CultureLineSeedItem("entity.ecmfg2.ecparentmaterialcode", "en-US", "上阶物料编码_us", "上阶物料编码（冗余：来自 TaktEcDetail.EcParentMaterialCode）"),
            // entity.ecmfg2.ecparentmaterialcode
            new CultureLineSeedItem("entity.ecmfg2.ecparentmaterialcode", "ja-JP", "上阶物料编码_jp", "上阶物料编码（冗余：来自 TaktEcDetail.EcParentMaterialCode）"),
            // entity.ecmfg2.ecparentmaterialcode
            new CultureLineSeedItem("entity.ecmfg2.ecparentmaterialcode", "zh-CN", "上阶物料编码", "上阶物料编码（冗余：来自 TaktEcDetail.EcParentMaterialCode）"),
            // entity.ecmfg2.ecparentmaterialcode
            new CultureLineSeedItem("entity.ecmfg2.ecparentmaterialcode", "zh-HK", "上阶物料编码_hk", "上阶物料编码（冗余：来自 TaktEcDetail.EcParentMaterialCode）"),

            // entity.ecmfg2.ecparentmaterialdescription
            new CultureLineSeedItem("entity.ecmfg2.ecparentmaterialdescription", "en-US", "上阶物料描述_us", "上阶物料描述（冗余：来自 TaktEcDetail.EcParentMaterialDescription）"),
            // entity.ecmfg2.ecparentmaterialdescription
            new CultureLineSeedItem("entity.ecmfg2.ecparentmaterialdescription", "ja-JP", "上阶物料描述_jp", "上阶物料描述（冗余：来自 TaktEcDetail.EcParentMaterialDescription）"),
            // entity.ecmfg2.ecparentmaterialdescription
            new CultureLineSeedItem("entity.ecmfg2.ecparentmaterialdescription", "zh-CN", "上阶物料描述", "上阶物料描述（冗余：来自 TaktEcDetail.EcParentMaterialDescription）"),
            // entity.ecmfg2.ecparentmaterialdescription
            new CultureLineSeedItem("entity.ecmfg2.ecparentmaterialdescription", "zh-HK", "上阶物料描述_hk", "上阶物料描述（冗余：来自 TaktEcDetail.EcParentMaterialDescription）"),

            // entity.ecmfg2.ecoldmaterialcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecoldmaterialcodegroup", "en-US", "旧物料编码组_us", "旧物料编码组（同去重键下的旧物料编码，分号分隔；ntext）"),
            // entity.ecmfg2.ecoldmaterialcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecoldmaterialcodegroup", "ja-JP", "旧物料编码组_jp", "旧物料编码组（同去重键下的旧物料编码，分号分隔；ntext）"),
            // entity.ecmfg2.ecoldmaterialcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecoldmaterialcodegroup", "zh-CN", "旧物料编码组", "旧物料编码组（同去重键下的旧物料编码，分号分隔；ntext）"),
            // entity.ecmfg2.ecoldmaterialcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecoldmaterialcodegroup", "zh-HK", "旧物料编码组_hk", "旧物料编码组（同去重键下的旧物料编码，分号分隔；ntext）"),

            // entity.ecmfg2.ecnewmaterialcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecnewmaterialcodegroup", "en-US", "新物料编码组_us", "新物料编码组（同去重键下的新物料编码，分号分隔；ntext）"),
            // entity.ecmfg2.ecnewmaterialcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecnewmaterialcodegroup", "ja-JP", "新物料编码组_jp", "新物料编码组（同去重键下的新物料编码，分号分隔；ntext）"),
            // entity.ecmfg2.ecnewmaterialcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecnewmaterialcodegroup", "zh-CN", "新物料编码组", "新物料编码组（同去重键下的新物料编码，分号分隔；ntext）"),
            // entity.ecmfg2.ecnewmaterialcodegroup
            new CultureLineSeedItem("entity.ecmfg2.ecnewmaterialcodegroup", "zh-HK", "新物料编码组_hk", "新物料编码组（同去重键下的新物料编码，分号分隔；ntext）"),

            // entity.ecmfg2.scheduleddate
            new CultureLineSeedItem("entity.ecmfg2.scheduleddate", "en-US", "预定日期_us", "预定日期（冗余：来自 TaktEcPc.ScheduledDate）"),
            // entity.ecmfg2.scheduleddate
            new CultureLineSeedItem("entity.ecmfg2.scheduleddate", "ja-JP", "预定日期_jp", "预定日期（冗余：来自 TaktEcPc.ScheduledDate）"),
            // entity.ecmfg2.scheduleddate
            new CultureLineSeedItem("entity.ecmfg2.scheduleddate", "zh-CN", "预定日期", "预定日期（冗余：来自 TaktEcPc.ScheduledDate）"),
            // entity.ecmfg2.scheduleddate
            new CultureLineSeedItem("entity.ecmfg2.scheduleddate", "zh-HK", "预定日期_hk", "预定日期（冗余：来自 TaktEcPc.ScheduledDate）"),

            // entity.ecmfg2.scheduledbatch
            new CultureLineSeedItem("entity.ecmfg2.scheduledbatch", "en-US", "预定批次_us", "预定批次（冗余：来自 TaktEcPc.ScheduledBatch）"),
            // entity.ecmfg2.scheduledbatch
            new CultureLineSeedItem("entity.ecmfg2.scheduledbatch", "ja-JP", "预定批次_jp", "预定批次（冗余：来自 TaktEcPc.ScheduledBatch）"),
            // entity.ecmfg2.scheduledbatch
            new CultureLineSeedItem("entity.ecmfg2.scheduledbatch", "zh-CN", "预定批次", "预定批次（冗余：来自 TaktEcPc.ScheduledBatch）"),
            // entity.ecmfg2.scheduledbatch
            new CultureLineSeedItem("entity.ecmfg2.scheduledbatch", "zh-HK", "预定批次_hk", "预定批次（冗余：来自 TaktEcPc.ScheduledBatch）"),

            // entity.ecmfg2.isimplemented
            new CultureLineSeedItem("entity.ecmfg2.isimplemented", "en-US", "实施_us", "是否实施（0=否 1=是，字典 sys_yes_no）"),
            // entity.ecmfg2.isimplemented
            new CultureLineSeedItem("entity.ecmfg2.isimplemented", "ja-JP", "实施_jp", "是否实施（0=否 1=是，字典 sys_yes_no）"),
            // entity.ecmfg2.isimplemented
            new CultureLineSeedItem("entity.ecmfg2.isimplemented", "zh-CN", "实施", "是否实施（0=否 1=是，字典 sys_yes_no）"),
            // entity.ecmfg2.isimplemented
            new CultureLineSeedItem("entity.ecmfg2.isimplemented", "zh-HK", "实施_hk", "是否实施（0=否 1=是，字典 sys_yes_no）"),

            // entity.ecmfg2.productionteam
            new CultureLineSeedItem("entity.ecmfg2.productionteam", "en-US", "生产班组_us", "生产班组（多选；选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode 过滤；分号分隔；Length=200）"),
            // entity.ecmfg2.productionteam
            new CultureLineSeedItem("entity.ecmfg2.productionteam", "ja-JP", "生产班组_jp", "生产班组（多选；选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode 过滤；分号分隔；Length=200）"),
            // entity.ecmfg2.productionteam
            new CultureLineSeedItem("entity.ecmfg2.productionteam", "zh-CN", "生产班组", "生产班组（多选；选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode 过滤；分号分隔；Length=200）"),
            // entity.ecmfg2.productionteam
            new CultureLineSeedItem("entity.ecmfg2.productionteam", "zh-HK", "生产班组_hk", "生产班组（多选；选项 TaktProductionTeams/options；DictValue=TeamCode，ExtValue=PlantCode 过滤；分号分隔；Length=200）"),

            // entity.ecmfg2.productiondate
            new CultureLineSeedItem("entity.ecmfg2.productiondate", "en-US", "生产日期_us", "生产日期"),
            // entity.ecmfg2.productiondate
            new CultureLineSeedItem("entity.ecmfg2.productiondate", "ja-JP", "生产日期_jp", "生产日期"),
            // entity.ecmfg2.productiondate
            new CultureLineSeedItem("entity.ecmfg2.productiondate", "zh-CN", "生产日期", "生产日期"),
            // entity.ecmfg2.productiondate
            new CultureLineSeedItem("entity.ecmfg2.productiondate", "zh-HK", "生产日期_hk", "生产日期"),

            // entity.ecmfg2.productionbatch
            new CultureLineSeedItem("entity.ecmfg2.productionbatch", "en-US", "生产批次_us", "生产批次"),
            // entity.ecmfg2.productionbatch
            new CultureLineSeedItem("entity.ecmfg2.productionbatch", "ja-JP", "生产批次_jp", "生产批次"),
            // entity.ecmfg2.productionbatch
            new CultureLineSeedItem("entity.ecmfg2.productionbatch", "zh-CN", "生产批次", "生产批次"),
            // entity.ecmfg2.productionbatch
            new CultureLineSeedItem("entity.ecmfg2.productionbatch", "zh-HK", "生产批次_hk", "生产批次"),

            // entity.ecmfg2.execcontent
            new CultureLineSeedItem("entity.ecmfg2.execcontent", "en-US", "执行内容_us", "执行内容（各部门通用；nvarchar Length=-1）"),
            // entity.ecmfg2.execcontent
            new CultureLineSeedItem("entity.ecmfg2.execcontent", "ja-JP", "执行内容_jp", "执行内容（各部门通用；nvarchar Length=-1）"),
            // entity.ecmfg2.execcontent
            new CultureLineSeedItem("entity.ecmfg2.execcontent", "zh-CN", "执行内容", "执行内容（各部门通用；nvarchar Length=-1）"),
            // entity.ecmfg2.execcontent
            new CultureLineSeedItem("entity.ecmfg2.execcontent", "zh-HK", "执行内容_hk", "执行内容（各部门通用；nvarchar Length=-1）"),

            // entity.ecmfg2.deptcode
            new CultureLineSeedItem("entity.ecmfg2.deptcode", "en-US", "部门编码_us", "部门编码（TaktDept.DeptCode；本表固定课别）"),
            // entity.ecmfg2.deptcode
            new CultureLineSeedItem("entity.ecmfg2.deptcode", "ja-JP", "部门编码_jp", "部门编码（TaktDept.DeptCode；本表固定课别）"),
            // entity.ecmfg2.deptcode
            new CultureLineSeedItem("entity.ecmfg2.deptcode", "zh-CN", "部门编码", "部门编码（TaktDept.DeptCode；本表固定课别）"),
            // entity.ecmfg2.deptcode
            new CultureLineSeedItem("entity.ecmfg2.deptcode", "zh-HK", "部门编码_hk", "部门编码（TaktDept.DeptCode；本表固定课别）"),

            // entity.ecmfg2.deptname
            new CultureLineSeedItem("entity.ecmfg2.deptname", "en-US", "部门名称_us", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),
            // entity.ecmfg2.deptname
            new CultureLineSeedItem("entity.ecmfg2.deptname", "ja-JP", "部门名称_jp", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),
            // entity.ecmfg2.deptname
            new CultureLineSeedItem("entity.ecmfg2.deptname", "zh-CN", "部门名称", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),
            // entity.ecmfg2.deptname
            new CultureLineSeedItem("entity.ecmfg2.deptname", "zh-HK", "部门名称_hk", "部门名称（冗余：按 DeptCode 取 TaktDept.DeptName1 联动）"),

            // entity.ecmfg2.ecimplscope
            new CultureLineSeedItem("entity.ecmfg2.ecimplscope", "en-US", "实施范围_us", "实施范围（冗余：来自 TaktEcDetail.EcImplScope）"),
            // entity.ecmfg2.ecimplscope
            new CultureLineSeedItem("entity.ecmfg2.ecimplscope", "ja-JP", "实施范围_jp", "实施范围（冗余：来自 TaktEcDetail.EcImplScope）"),
            // entity.ecmfg2.ecimplscope
            new CultureLineSeedItem("entity.ecmfg2.ecimplscope", "zh-CN", "实施范围", "实施范围（冗余：来自 TaktEcDetail.EcImplScope）"),
            // entity.ecmfg2.ecimplscope
            new CultureLineSeedItem("entity.ecmfg2.ecimplscope", "zh-HK", "实施范围_hk", "实施范围（冗余：来自 TaktEcDetail.EcImplScope）"),

            // entity.ecmfg2.eccontrolscope
            new CultureLineSeedItem("entity.ecmfg2.eccontrolscope", "en-US", "控制范围_us", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品，2=按机种，3=按设变，4=不管理），只记录生管/制二/制一/品管；全仕向时生管与此相同。采购/受检/部管/电子物料/制技固定设变+机种（DictValue=2）"),
            // entity.ecmfg2.eccontrolscope
            new CultureLineSeedItem("entity.ecmfg2.eccontrolscope", "ja-JP", "控制范围_jp", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品，2=按机种，3=按设变，4=不管理），只记录生管/制二/制一/品管；全仕向时生管与此相同。采购/受检/部管/电子物料/制技固定设变+机种（DictValue=2）"),
            // entity.ecmfg2.eccontrolscope
            new CultureLineSeedItem("entity.ecmfg2.eccontrolscope", "zh-CN", "控制范围", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品，2=按机种，3=按设变，4=不管理），只记录生管/制二/制一/品管；全仕向时生管与此相同。采购/受检/部管/电子物料/制技固定设变+机种（DictValue=2）"),
            // entity.ecmfg2.eccontrolscope
            new CultureLineSeedItem("entity.ecmfg2.eccontrolscope", "zh-HK", "控制范围_hk", "控制范围（字典 logistics_manufacturing_ec_control_scope_category；1=按成品，2=按机种，3=按设变，4=不管理），只记录生管/制二/制一/品管；全仕向时生管与此相同。采购/受检/部管/电子物料/制技固定设变+机种（DictValue=2）"),

            // entity.ecmfg2.ecgrainkey
            new CultureLineSeedItem("entity.ecmfg2.ecgrainkey", "en-US", "执行去重键_us", "执行行去重键（设变单号、机种或根物料或新物料、分道；同一键的明细共用本行。ntext；禁止进索引）"),
            // entity.ecmfg2.ecgrainkey
            new CultureLineSeedItem("entity.ecmfg2.ecgrainkey", "ja-JP", "执行去重键_jp", "执行行去重键（设变单号、机种或根物料或新物料、分道；同一键的明细共用本行。ntext；禁止进索引）"),
            // entity.ecmfg2.ecgrainkey
            new CultureLineSeedItem("entity.ecmfg2.ecgrainkey", "zh-CN", "执行去重键", "执行行去重键（设变单号、机种或根物料或新物料、分道；同一键的明细共用本行。ntext；禁止进索引）"),
            // entity.ecmfg2.ecgrainkey
            new CultureLineSeedItem("entity.ecmfg2.ecgrainkey", "zh-HK", "执行去重键_hk", "执行行去重键（设变单号、机种或根物料或新物料、分道；同一键的明细共用本行。ntext；禁止进索引）"),

            // entity.ecmfg2.isobsolete
            new CultureLineSeedItem("entity.ecmfg2.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.ecmfg2.isobsolete
            new CultureLineSeedItem("entity.ecmfg2.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.ecmfg2.isobsolete
            new CultureLineSeedItem("entity.ecmfg2.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.ecmfg2.isobsolete
            new CultureLineSeedItem("entity.ecmfg2.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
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
