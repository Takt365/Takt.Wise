// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastHeaderI18nSeedData.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSalesForecastHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Mds;

/// <summary>
/// TaktSalesForecastHeader 实体国际化翻译种子（键前缀 entity.salesforecastheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSalesForecastHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSalesForecastHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 salesforecastheader 实体翻译...", tenantCode);

        foreach (var item in GetSalesForecastHeaderTranslations())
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

        TaktLogger.Information("TaktSalesForecastHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSalesForecastHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.salesforecastheader._self / entity.salesforecastheader.{{field}}；ResourceGroup=Mds；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSalesForecastHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.salesforecastheader._self
            new CultureLineSeedItem("entity.salesforecastheader._self", "en-US", "Sales Forecast Header Information_us", "实体名称"),
            // entity.salesforecastheader._self
            new CultureLineSeedItem("entity.salesforecastheader._self", "ja-JP", "销售预测主表信息_jp", "实体名称"),
            // entity.salesforecastheader._self
            new CultureLineSeedItem("entity.salesforecastheader._self", "zh-CN", "销售预测主表信息", "实体名称"),
            // entity.salesforecastheader._self
            new CultureLineSeedItem("entity.salesforecastheader._self", "zh-HK", "销售预测主表信息_hk", "实体名称"),

            // entity.salesforecastheader.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastheader.salesforecastcode", "en-US", "销售预测编码_us", "销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）"),
            // entity.salesforecastheader.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastheader.salesforecastcode", "ja-JP", "销售预测编码_jp", "销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）"),
            // entity.salesforecastheader.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastheader.salesforecastcode", "zh-CN", "销售预测编码", "销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）"),
            // entity.salesforecastheader.salesforecastcode
            new CultureLineSeedItem("entity.salesforecastheader.salesforecastcode", "zh-HK", "销售预测编码_hk", "销售预测编码（租户+公司+工厂内业务唯一；前端表单选择编码规则后自动通过 TaktNumbering 销售预测编码规则生成并展示，非手输；单据类型菜单：销售预测；同一周不同供应商使用不同编码：自然年+两位年内周次+两位月内周次+两位序号，月内周次取该周周四：1～7日为01、8～14日为02、15～21日为03、22～28日为04、29～31日为05；如 2026 年第 48 周、11 月 24 日所在周为月内第 4 周、序号 01：2026480401）"),

            // entity.salesforecastheader.plandate
            new CultureLineSeedItem("entity.salesforecastheader.plandate", "en-US", "计划编制日期_us", "计划编制日期（与接收日期分离）"),
            // entity.salesforecastheader.plandate
            new CultureLineSeedItem("entity.salesforecastheader.plandate", "ja-JP", "计划编制日期_jp", "计划编制日期（与接收日期分离）"),
            // entity.salesforecastheader.plandate
            new CultureLineSeedItem("entity.salesforecastheader.plandate", "zh-CN", "计划编制日期", "计划编制日期（与接收日期分离）"),
            // entity.salesforecastheader.plandate
            new CultureLineSeedItem("entity.salesforecastheader.plandate", "zh-HK", "计划编制日期_hk", "计划编制日期（与接收日期分离）"),

            // entity.salesforecastheader.receivedate
            new CultureLineSeedItem("entity.salesforecastheader.receivedate", "en-US", "接收日期_us", "接收日期（收到该版销售预测的日期）"),
            // entity.salesforecastheader.receivedate
            new CultureLineSeedItem("entity.salesforecastheader.receivedate", "ja-JP", "接收日期_jp", "接收日期（收到该版销售预测的日期）"),
            // entity.salesforecastheader.receivedate
            new CultureLineSeedItem("entity.salesforecastheader.receivedate", "zh-CN", "接收日期", "接收日期（收到该版销售预测的日期）"),
            // entity.salesforecastheader.receivedate
            new CultureLineSeedItem("entity.salesforecastheader.receivedate", "zh-HK", "接收日期_hk", "接收日期（收到该版销售预测的日期）"),

            // entity.salesforecastheader.fiscalyear
            new CultureLineSeedItem("entity.salesforecastheader.fiscalyear", "en-US", "财年_us", "财年（如 FY2027。与计划月份一起标识本张主表）"),
            // entity.salesforecastheader.fiscalyear
            new CultureLineSeedItem("entity.salesforecastheader.fiscalyear", "ja-JP", "财年_jp", "财年（如 FY2027。与计划月份一起标识本张主表）"),
            // entity.salesforecastheader.fiscalyear
            new CultureLineSeedItem("entity.salesforecastheader.fiscalyear", "zh-CN", "财年", "财年（如 FY2027。与计划月份一起标识本张主表）"),
            // entity.salesforecastheader.fiscalyear
            new CultureLineSeedItem("entity.salesforecastheader.fiscalyear", "zh-HK", "财年_hk", "财年（如 FY2027。与计划月份一起标识本张主表）"),

            // entity.salesforecastheader.planmonth
            new CultureLineSeedItem("entity.salesforecastheader.planmonth", "en-US", "计划月份_us", "计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）"),
            // entity.salesforecastheader.planmonth
            new CultureLineSeedItem("entity.salesforecastheader.planmonth", "ja-JP", "计划月份_jp", "计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）"),
            // entity.salesforecastheader.planmonth
            new CultureLineSeedItem("entity.salesforecastheader.planmonth", "zh-CN", "计划月份", "计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）"),
            // entity.salesforecastheader.planmonth
            new CultureLineSeedItem("entity.salesforecastheader.planmonth", "zh-HK", "计划月份_hk", "计划月份（会计月 1～12。同一工厂+供应商+计划版本+财年下，一个月一张主表）"),

            // entity.salesforecastheader.currencycode
            new CultureLineSeedItem("entity.salesforecastheader.currencycode", "en-US", "本位货币_us", "本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）"),
            // entity.salesforecastheader.currencycode
            new CultureLineSeedItem("entity.salesforecastheader.currencycode", "ja-JP", "本位货币_jp", "本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）"),
            // entity.salesforecastheader.currencycode
            new CultureLineSeedItem("entity.salesforecastheader.currencycode", "zh-CN", "本位货币", "本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）"),
            // entity.salesforecastheader.currencycode
            new CultureLineSeedItem("entity.salesforecastheader.currencycode", "zh-HK", "本位货币_hk", "本位货币（字典 accounting_financial_currency_code；ISO 4217；默认 CNY）"),

            // entity.salesforecastheader.suppliercode
            new CultureLineSeedItem("entity.salesforecastheader.suppliercode", "en-US", "供应商编码_us", "供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）"),
            // entity.salesforecastheader.suppliercode
            new CultureLineSeedItem("entity.salesforecastheader.suppliercode", "ja-JP", "供应商编码_jp", "供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）"),
            // entity.salesforecastheader.suppliercode
            new CultureLineSeedItem("entity.salesforecastheader.suppliercode", "zh-CN", "供应商编码", "供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）"),
            // entity.salesforecastheader.suppliercode
            new CultureLineSeedItem("entity.salesforecastheader.suppliercode", "zh-HK", "供应商编码_hk", "供应商编码（选项 TaktSuppliers/options；预测销售数量的采购来源，DictValue=SupplierCode）"),

            // entity.salesforecastheader.suppliername1
            new CultureLineSeedItem("entity.salesforecastheader.suppliername1", "en-US", "供应商名称_us", "供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）"),
            // entity.salesforecastheader.suppliername1
            new CultureLineSeedItem("entity.salesforecastheader.suppliername1", "ja-JP", "供应商名称_jp", "供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）"),
            // entity.salesforecastheader.suppliername1
            new CultureLineSeedItem("entity.salesforecastheader.suppliername1", "zh-CN", "供应商名称", "供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）"),
            // entity.salesforecastheader.suppliername1
            new CultureLineSeedItem("entity.salesforecastheader.suppliername1", "zh-HK", "供应商名称_hk", "供应商名称（冗余：按 SupplierCode 取 TaktSupplier.SupplierName1 联动）"),

            // entity.salesforecastheader.planversioncode
            new CultureLineSeedItem("entity.salesforecastheader.planversioncode", "en-US", "计划版本编码_us", "计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）"),
            // entity.salesforecastheader.planversioncode
            new CultureLineSeedItem("entity.salesforecastheader.planversioncode", "ja-JP", "计划版本编码_jp", "计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）"),
            // entity.salesforecastheader.planversioncode
            new CultureLineSeedItem("entity.salesforecastheader.planversioncode", "zh-CN", "计划版本编码", "计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）"),
            // entity.salesforecastheader.planversioncode
            new CultureLineSeedItem("entity.salesforecastheader.planversioncode", "zh-HK", "计划版本编码_hk", "计划版本编码（字典 logistics_manufacturing_mds_plan_version；001=4月计划 002=5月计划 003=6月计划 004=7月计划 005=8月计划 006=9月计划 007=10月计划 008=11月计划 009=12月计划 010=1月计划 011=2月计划 012=3月计划。各财年编码不变）"),

            // entity.salesforecastheader.planversionname
            new CultureLineSeedItem("entity.salesforecastheader.planversionname", "en-US", "计划版本名称_us", "计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）"),
            // entity.salesforecastheader.planversionname
            new CultureLineSeedItem("entity.salesforecastheader.planversionname", "ja-JP", "计划版本名称_jp", "计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）"),
            // entity.salesforecastheader.planversionname
            new CultureLineSeedItem("entity.salesforecastheader.planversionname", "zh-CN", "计划版本名称", "计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）"),
            // entity.salesforecastheader.planversionname
            new CultureLineSeedItem("entity.salesforecastheader.planversionname", "zh-HK", "计划版本名称_hk", "计划版本名称（冗余：按 PlanVersionCode 取字典 logistics_manufacturing_mds_plan_version 的标签）"),

            // entity.salesforecastheader.salesproduct
            new CultureLineSeedItem("entity.salesforecastheader.salesproduct", "en-US", "产品_us", "销售产品"),
            // entity.salesforecastheader.salesproduct
            new CultureLineSeedItem("entity.salesforecastheader.salesproduct", "ja-JP", "产品_jp", "销售产品"),
            // entity.salesforecastheader.salesproduct
            new CultureLineSeedItem("entity.salesforecastheader.salesproduct", "zh-CN", "产品", "销售产品"),
            // entity.salesforecastheader.salesproduct
            new CultureLineSeedItem("entity.salesforecastheader.salesproduct", "zh-HK", "产品_hk", "销售产品"),

            // entity.salesforecastheader.plandescription
            new CultureLineSeedItem("entity.salesforecastheader.plandescription", "en-US", "计划说明_us", "计划说明"),
            // entity.salesforecastheader.plandescription
            new CultureLineSeedItem("entity.salesforecastheader.plandescription", "ja-JP", "计划说明_jp", "计划说明"),
            // entity.salesforecastheader.plandescription
            new CultureLineSeedItem("entity.salesforecastheader.plandescription", "zh-CN", "计划说明", "计划说明"),
            // entity.salesforecastheader.plandescription
            new CultureLineSeedItem("entity.salesforecastheader.plandescription", "zh-HK", "计划说明_hk", "计划说明"),

            // entity.salesforecastheader.planstatus
            new CultureLineSeedItem("entity.salesforecastheader.planstatus", "en-US", "计划状态_us", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.salesforecastheader.planstatus
            new CultureLineSeedItem("entity.salesforecastheader.planstatus", "ja-JP", "计划状态_jp", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.salesforecastheader.planstatus
            new CultureLineSeedItem("entity.salesforecastheader.planstatus", "zh-CN", "计划状态", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),
            // entity.salesforecastheader.planstatus
            new CultureLineSeedItem("entity.salesforecastheader.planstatus", "zh-HK", "计划状态_hk", "计划状态（字典 sys_normal_disable；1=启用，0=禁用，2=锁定）"),

            // entity.salesforecastheader.lines
            new CultureLineSeedItem("entity.salesforecastheader.lines", "en-US", "销售预测明细_us", "销售预测明细（一行 = 一个物料在本主表财年、月份下的预测数量）"),
            // entity.salesforecastheader.lines
            new CultureLineSeedItem("entity.salesforecastheader.lines", "ja-JP", "销售预测明细_jp", "销售预测明细（一行 = 一个物料在本主表财年、月份下的预测数量）"),
            // entity.salesforecastheader.lines
            new CultureLineSeedItem("entity.salesforecastheader.lines", "zh-CN", "销售预测明细", "销售预测明细（一行 = 一个物料在本主表财年、月份下的预测数量）"),
            // entity.salesforecastheader.lines
            new CultureLineSeedItem("entity.salesforecastheader.lines", "zh-HK", "销售预测明细_hk", "销售预测明细（一行 = 一个物料在本主表财年、月份下的预测数量）"),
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
        cultureLine.ResourceGroup = "Mds";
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
