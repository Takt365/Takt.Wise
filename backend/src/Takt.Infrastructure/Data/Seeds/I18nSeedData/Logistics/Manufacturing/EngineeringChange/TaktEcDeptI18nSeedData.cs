// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcDeptI18nSeedData.cs
// 创建时间：2026-06-28
// 创建人：Takt365(Auto Generated)
// 功能描述：EcExec 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktEcExec 实体国际化翻译种子（键前缀 entity.ecdept.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEcDeptI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEcExec 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 ecdept 实体翻译...", tenantCode);

        foreach (var item in GetEcDeptTranslations())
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

        TaktLogger.Information("TaktEcExec 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEcExec 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.ecdept._self / entity.ecdept.{{field}}；ResourceGroup=EngineeringChange；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEcDeptTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.ecdept._self
            new CultureLineSeedItem("entity.ecdept._self", "en-US", "Ec Dept Information_us", "实体名称"),
            // entity.ecdept._self
            new CultureLineSeedItem("entity.ecdept._self", "ja-JP", "设变-部门通用信息_jp", "实体名称"),
            // entity.ecdept._self
            new CultureLineSeedItem("entity.ecdept._self", "zh-CN", "设变-部门通用信息", "实体名称"),
            // entity.ecdept._self
            new CultureLineSeedItem("entity.ecdept._self", "zh-HK", "设变-部门通用信息_hk", "实体名称"),

            // entity.ecdept.ecdetailid
            new CultureLineSeedItem("entity.ecdept.ecdetailid", "en-US", "设变明细ID_us", "设变明细ID（TaktEcDetail 主键）"),
            // entity.ecdept.ecdetailid
            new CultureLineSeedItem("entity.ecdept.ecdetailid", "ja-JP", "设变明细ID_jp", "设变明细ID（TaktEcDetail 主键）"),
            // entity.ecdept.ecdetailid
            new CultureLineSeedItem("entity.ecdept.ecdetailid", "zh-CN", "设变明细ID", "设变明细ID（TaktEcDetail 主键）"),
            // entity.ecdept.ecdetailid
            new CultureLineSeedItem("entity.ecdept.ecdetailid", "zh-HK", "设变明细ID_hk", "设变明细ID（TaktEcDetail 主键）"),

            // entity.ecdept.ecCode
            new CultureLineSeedItem("entity.ecdept.ecCode", "en-US", "设变单号_us", "设变单号（冗余字段,便于查询）"),
            // entity.ecdept.ecCode
            new CultureLineSeedItem("entity.ecdept.ecCode", "ja-JP", "设变单号_jp", "设变单号（冗余字段,便于查询）"),
            // entity.ecdept.ecCode
            new CultureLineSeedItem("entity.ecdept.ecCode", "zh-CN", "设变单号", "设变单号（冗余字段,便于查询）"),
            // entity.ecdept.ecCode
            new CultureLineSeedItem("entity.ecdept.ecCode", "zh-HK", "设变单号_hk", "设变单号（冗余字段,便于查询）"),

            // entity.ecdept.linenumber
            new CultureLineSeedItem("entity.ecdept.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.ecdept.linenumber
            new CultureLineSeedItem("entity.ecdept.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.ecdept.linenumber
            new CultureLineSeedItem("entity.ecdept.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.ecdept.linenumber
            new CultureLineSeedItem("entity.ecdept.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.ecdept.deptcode
            new CultureLineSeedItem("entity.ecdept.deptcode", "en-US", "部门编码_us", "部门编码。顺序严格为：Te=技术, Pc=生管, Mp=采购, Iqc=受检, Mc=部管, Pcba=制二, Assy=制一, Qa=品管, Te=制技。"),
            // entity.ecdept.deptcode
            new CultureLineSeedItem("entity.ecdept.deptcode", "ja-JP", "部门编码_jp", "部门编码。顺序严格为：Te=技术, Pc=生管, Mp=采购, Iqc=受检, Mc=部管, Pcba=制二, Assy=制一, Qa=品管, Te=制技。"),
            // entity.ecdept.deptcode
            new CultureLineSeedItem("entity.ecdept.deptcode", "zh-CN", "部门编码", "部门编码。顺序严格为：Te=技术, Pc=生管, Mp=采购, Iqc=受检, Mc=部管, Pcba=制二, Assy=制一, Qa=品管, Te=制技。"),
            // entity.ecdept.deptcode
            new CultureLineSeedItem("entity.ecdept.deptcode", "zh-HK", "部门编码_hk", "部门编码。顺序严格为：Te=技术, Pc=生管, Mp=采购, Iqc=受检, Mc=部管, Pcba=制二, Assy=制一, Qa=品管, Te=制技。"),

            // entity.ecdept.isimplemented
            new CultureLineSeedItem("entity.ecdept.isimplemented", "en-US", "实施_us", "是否实施（0=否 1=是）"),
            // entity.ecdept.isimplemented
            new CultureLineSeedItem("entity.ecdept.isimplemented", "ja-JP", "实施_jp", "是否实施（0=否 1=是）"),
            // entity.ecdept.isimplemented
            new CultureLineSeedItem("entity.ecdept.isimplemented", "zh-CN", "实施", "是否实施（0=否 1=是）"),
            // entity.ecdept.isimplemented
            new CultureLineSeedItem("entity.ecdept.isimplemented", "zh-HK", "实施_hk", "是否实施（0=否 1=是）"),

            // entity.ecdept.content
            new CultureLineSeedItem("entity.ecdept.content", "en-US", "内容_us", "内容（各部门通用）"),
            // entity.ecdept.content
            new CultureLineSeedItem("entity.ecdept.content", "ja-JP", "内容_jp", "内容（各部门通用）"),
            // entity.ecdept.content
            new CultureLineSeedItem("entity.ecdept.content", "zh-CN", "内容", "内容（各部门通用）"),
            // entity.ecdept.content
            new CultureLineSeedItem("entity.ecdept.content", "zh-HK", "内容_hk", "内容（各部门通用）"),

            // entity.ecdept.entrydate
            new CultureLineSeedItem("entity.ecdept.entrydate", "en-US", "录入日期_us", "录入日期"),
            // entity.ecdept.entrydate
            new CultureLineSeedItem("entity.ecdept.entrydate", "ja-JP", "录入日期_jp", "录入日期"),
            // entity.ecdept.entrydate
            new CultureLineSeedItem("entity.ecdept.entrydate", "zh-CN", "录入日期", "录入日期"),
            // entity.ecdept.entrydate
            new CultureLineSeedItem("entity.ecdept.entrydate", "zh-HK", "录入日期_hk", "录入日期"),

            // entity.ecdept.ecleader
            new CultureLineSeedItem("entity.ecdept.ecleader", "en-US", "担当_us", "担当（EcLeader）"),
            // entity.ecdept.ecleader
            new CultureLineSeedItem("entity.ecdept.ecleader", "ja-JP", "担当_jp", "担当（EcLeader）"),
            // entity.ecdept.ecleader
            new CultureLineSeedItem("entity.ecdept.ecleader", "zh-CN", "担当", "担当（EcLeader）"),
            // entity.ecdept.ecleader
            new CultureLineSeedItem("entity.ecdept.ecleader", "zh-HK", "担当_hk", "担当（EcLeader）"),

            // entity.ecdept.scheduleddate
            new CultureLineSeedItem("entity.ecdept.scheduleddate", "en-US", "预定日期_us", "预定日期"),
            // entity.ecdept.scheduleddate
            new CultureLineSeedItem("entity.ecdept.scheduleddate", "ja-JP", "预定日期_jp", "预定日期"),
            // entity.ecdept.scheduleddate
            new CultureLineSeedItem("entity.ecdept.scheduleddate", "zh-CN", "预定日期", "预定日期"),
            // entity.ecdept.scheduleddate
            new CultureLineSeedItem("entity.ecdept.scheduleddate", "zh-HK", "预定日期_hk", "预定日期"),

            // entity.ecdept.scheduledbatch
            new CultureLineSeedItem("entity.ecdept.scheduledbatch", "en-US", "预定批次_us", "预定批次"),
            // entity.ecdept.scheduledbatch
            new CultureLineSeedItem("entity.ecdept.scheduledbatch", "ja-JP", "预定批次_jp", "预定批次"),
            // entity.ecdept.scheduledbatch
            new CultureLineSeedItem("entity.ecdept.scheduledbatch", "zh-CN", "预定批次", "预定批次"),
            // entity.ecdept.scheduledbatch
            new CultureLineSeedItem("entity.ecdept.scheduledbatch", "zh-HK", "预定批次_hk", "预定批次"),

            // entity.ecdept.poremainder
            new CultureLineSeedItem("entity.ecdept.poremainder", "en-US", "Po残_us", "Po残（采购订单残）"),
            // entity.ecdept.poremainder
            new CultureLineSeedItem("entity.ecdept.poremainder", "ja-JP", "Po残_jp", "Po残（采购订单残）"),
            // entity.ecdept.poremainder
            new CultureLineSeedItem("entity.ecdept.poremainder", "zh-CN", "Po残", "Po残（采购订单残）"),
            // entity.ecdept.poremainder
            new CultureLineSeedItem("entity.ecdept.poremainder", "zh-HK", "Po残_hk", "Po残（采购订单残）"),

            // entity.ecdept.oldproducthandling
            new CultureLineSeedItem("entity.ecdept.oldproducthandling", "en-US", "旧品处理_us", "旧品处理"),
            // entity.ecdept.oldproducthandling
            new CultureLineSeedItem("entity.ecdept.oldproducthandling", "ja-JP", "旧品处理_jp", "旧品处理"),
            // entity.ecdept.oldproducthandling
            new CultureLineSeedItem("entity.ecdept.oldproducthandling", "zh-CN", "旧品处理", "旧品处理"),
            // entity.ecdept.oldproducthandling
            new CultureLineSeedItem("entity.ecdept.oldproducthandling", "zh-HK", "旧品处理_hk", "旧品处理"),

            // entity.ecdept.purchaseorderissuedate
            new CultureLineSeedItem("entity.ecdept.purchaseorderissuedate", "en-US", "采购订单发行日期_us", "采购订单发行日期"),
            // entity.ecdept.purchaseorderissuedate
            new CultureLineSeedItem("entity.ecdept.purchaseorderissuedate", "ja-JP", "采购订单发行日期_jp", "采购订单发行日期"),
            // entity.ecdept.purchaseorderissuedate
            new CultureLineSeedItem("entity.ecdept.purchaseorderissuedate", "zh-CN", "采购订单发行日期", "采购订单发行日期"),
            // entity.ecdept.purchaseorderissuedate
            new CultureLineSeedItem("entity.ecdept.purchaseorderissuedate", "zh-HK", "采购订单发行日期_hk", "采购订单发行日期"),

            // entity.ecdept.supplier
            new CultureLineSeedItem("entity.ecdept.supplier", "en-US", "供应商_us", "供应商"),
            // entity.ecdept.supplier
            new CultureLineSeedItem("entity.ecdept.supplier", "ja-JP", "供应商_jp", "供应商"),
            // entity.ecdept.supplier
            new CultureLineSeedItem("entity.ecdept.supplier", "zh-CN", "供应商", "供应商"),
            // entity.ecdept.supplier
            new CultureLineSeedItem("entity.ecdept.supplier", "zh-HK", "供应商_hk", "供应商"),

            // entity.ecdept.purchaseorderCode
            new CultureLineSeedItem("entity.ecdept.purchaseorderCode", "en-US", "采购订单号码_us", "采购订单号码"),
            // entity.ecdept.purchaseorderCode
            new CultureLineSeedItem("entity.ecdept.purchaseorderCode", "ja-JP", "采购订单号码_jp", "采购订单号码"),
            // entity.ecdept.purchaseorderCode
            new CultureLineSeedItem("entity.ecdept.purchaseorderCode", "zh-CN", "采购订单号码", "采购订单号码"),
            // entity.ecdept.purchaseorderCode
            new CultureLineSeedItem("entity.ecdept.purchaseorderCode", "zh-HK", "采购订单号码_hk", "采购订单号码"),

            // entity.ecdept.iqcorderCode
            new CultureLineSeedItem("entity.ecdept.iqcorderCode", "en-US", "受检单号_us", "受检单号"),
            // entity.ecdept.iqcorderCode
            new CultureLineSeedItem("entity.ecdept.iqcorderCode", "ja-JP", "受检单号_jp", "受检单号"),
            // entity.ecdept.iqcorderCode
            new CultureLineSeedItem("entity.ecdept.iqcorderCode", "zh-CN", "受检单号", "受检单号"),
            // entity.ecdept.iqcorderCode
            new CultureLineSeedItem("entity.ecdept.iqcorderCode", "zh-HK", "受检单号_hk", "受检单号"),

            // entity.ecdept.inspectiondate
            new CultureLineSeedItem("entity.ecdept.inspectiondate", "en-US", "检验日期_us", "检验/检查日期"),
            // entity.ecdept.inspectiondate
            new CultureLineSeedItem("entity.ecdept.inspectiondate", "ja-JP", "检验日期_jp", "检验/检查日期"),
            // entity.ecdept.inspectiondate
            new CultureLineSeedItem("entity.ecdept.inspectiondate", "zh-CN", "检验日期", "检验/检查日期"),
            // entity.ecdept.inspectiondate
            new CultureLineSeedItem("entity.ecdept.inspectiondate", "zh-HK", "检验日期_hk", "检验/检查日期"),

            // entity.ecdept.outboundbatch
            new CultureLineSeedItem("entity.ecdept.outboundbatch", "en-US", "出库批次_us", "出库批次"),
            // entity.ecdept.outboundbatch
            new CultureLineSeedItem("entity.ecdept.outboundbatch", "ja-JP", "出库批次_jp", "出库批次"),
            // entity.ecdept.outboundbatch
            new CultureLineSeedItem("entity.ecdept.outboundbatch", "zh-CN", "出库批次", "出库批次"),
            // entity.ecdept.outboundbatch
            new CultureLineSeedItem("entity.ecdept.outboundbatch", "zh-HK", "出库批次_hk", "出库批次"),

            // entity.ecdept.outbounddate
            new CultureLineSeedItem("entity.ecdept.outbounddate", "en-US", "出库日期_us", "出库日期"),
            // entity.ecdept.outbounddate
            new CultureLineSeedItem("entity.ecdept.outbounddate", "ja-JP", "出库日期_jp", "出库日期"),
            // entity.ecdept.outbounddate
            new CultureLineSeedItem("entity.ecdept.outbounddate", "zh-CN", "出库日期", "出库日期"),
            // entity.ecdept.outbounddate
            new CultureLineSeedItem("entity.ecdept.outbounddate", "zh-HK", "出库日期_hk", "出库日期"),

            // entity.ecdept.productiondate
            new CultureLineSeedItem("entity.ecdept.productiondate", "en-US", "生产日期_us", "生产日期"),
            // entity.ecdept.productiondate
            new CultureLineSeedItem("entity.ecdept.productiondate", "ja-JP", "生产日期_jp", "生产日期"),
            // entity.ecdept.productiondate
            new CultureLineSeedItem("entity.ecdept.productiondate", "zh-CN", "生产日期", "生产日期"),
            // entity.ecdept.productiondate
            new CultureLineSeedItem("entity.ecdept.productiondate", "zh-HK", "生产日期_hk", "生产日期"),

            // entity.ecdept.productionbatch
            new CultureLineSeedItem("entity.ecdept.productionbatch", "en-US", "生产批次_us", "生产批次"),
            // entity.ecdept.productionbatch
            new CultureLineSeedItem("entity.ecdept.productionbatch", "ja-JP", "生产批次_jp", "生产批次"),
            // entity.ecdept.productionbatch
            new CultureLineSeedItem("entity.ecdept.productionbatch", "zh-CN", "生产批次", "生产批次"),
            // entity.ecdept.productionbatch
            new CultureLineSeedItem("entity.ecdept.productionbatch", "zh-HK", "生产批次_hk", "生产批次"),

            // entity.ecdept.outboundorderCode
            new CultureLineSeedItem("entity.ecdept.outboundorderCode", "en-US", "出库单号_us", "出库单号"),
            // entity.ecdept.outboundorderCode
            new CultureLineSeedItem("entity.ecdept.outboundorderCode", "ja-JP", "出库单号_jp", "出库单号"),
            // entity.ecdept.outboundorderCode
            new CultureLineSeedItem("entity.ecdept.outboundorderCode", "zh-CN", "出库单号", "出库单号"),
            // entity.ecdept.outboundorderCode
            new CultureLineSeedItem("entity.ecdept.outboundorderCode", "zh-HK", "出库单号_hk", "出库单号"),

            // entity.ecdept.productionteam
            new CultureLineSeedItem("entity.ecdept.productionteam", "en-US", "生产班组_us", "生产班组"),
            // entity.ecdept.productionteam
            new CultureLineSeedItem("entity.ecdept.productionteam", "ja-JP", "生产班组_jp", "生产班组"),
            // entity.ecdept.productionteam
            new CultureLineSeedItem("entity.ecdept.productionteam", "zh-CN", "生产班组", "生产班组"),
            // entity.ecdept.productionteam
            new CultureLineSeedItem("entity.ecdept.productionteam", "zh-HK", "生产班组_hk", "生产班组"),

            // entity.ecdept.implementationdate
            new CultureLineSeedItem("entity.ecdept.implementationdate", "en-US", "实施日期_us", "实施日期"),
            // entity.ecdept.implementationdate
            new CultureLineSeedItem("entity.ecdept.implementationdate", "ja-JP", "实施日期_jp", "实施日期"),
            // entity.ecdept.implementationdate
            new CultureLineSeedItem("entity.ecdept.implementationdate", "zh-CN", "实施日期", "实施日期"),
            // entity.ecdept.implementationdate
            new CultureLineSeedItem("entity.ecdept.implementationdate", "zh-HK", "实施日期_hk", "实施日期"),

            // entity.ecdept.implementationbatch
            new CultureLineSeedItem("entity.ecdept.implementationbatch", "en-US", "实施批次_us", "实施批次"),
            // entity.ecdept.implementationbatch
            new CultureLineSeedItem("entity.ecdept.implementationbatch", "ja-JP", "实施批次_jp", "实施批次"),
            // entity.ecdept.implementationbatch
            new CultureLineSeedItem("entity.ecdept.implementationbatch", "zh-CN", "实施批次", "实施批次"),
            // entity.ecdept.implementationbatch
            new CultureLineSeedItem("entity.ecdept.implementationbatch", "zh-HK", "实施批次_hk", "实施批次"),



            // entity.ecdept.sopdate
            new CultureLineSeedItem("entity.ecdept.sopdate", "en-US", "SOP日期_us", "SOP日期"),
            // entity.ecdept.sopdate
            new CultureLineSeedItem("entity.ecdept.sopdate", "ja-JP", "SOP日期_jp", "SOP日期"),
            // entity.ecdept.sopdate
            new CultureLineSeedItem("entity.ecdept.sopdate", "zh-CN", "SOP日期", "SOP日期"),
            // entity.ecdept.sopdate
            new CultureLineSeedItem("entity.ecdept.sopdate", "zh-HK", "SOP日期_hk", "SOP日期"),

            // entity.ecdept.issopupdated
            new CultureLineSeedItem("entity.ecdept.issopupdated", "en-US", "更新SOP_us", "更新SOP（0=否 1=是）"),
            // entity.ecdept.issopupdated
            new CultureLineSeedItem("entity.ecdept.issopupdated", "ja-JP", "更新SOP_jp", "更新SOP（0=否 1=是）"),
            // entity.ecdept.issopupdated
            new CultureLineSeedItem("entity.ecdept.issopupdated", "zh-CN", "更新SOP", "更新SOP（0=否 1=是）"),
            // entity.ecdept.issopupdated
            new CultureLineSeedItem("entity.ecdept.issopupdated", "zh-HK", "更新SOP_hk", "更新SOP（0=否 1=是）"),

            // entity.ecdept.ecdetail
            new CultureLineSeedItem("entity.ecdept.ecdetail", "en-US", "设变明细_us", "设变明细（多对一）"),
            // entity.ecdept.ecdetail
            new CultureLineSeedItem("entity.ecdept.ecdetail", "ja-JP", "设变明细_jp", "设变明细（多对一）"),
            // entity.ecdept.ecdetail
            new CultureLineSeedItem("entity.ecdept.ecdetail", "zh-CN", "设变明细", "设变明细（多对一）"),
            // entity.ecdept.ecdetail
            new CultureLineSeedItem("entity.ecdept.ecdetail", "zh-HK", "设变明细_hk", "设变明细（多对一）"),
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
