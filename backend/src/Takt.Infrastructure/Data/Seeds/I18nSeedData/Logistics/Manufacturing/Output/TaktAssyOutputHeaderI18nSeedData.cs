// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Output
// 文件名称：TaktAssyOutputHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktAssyOutputHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Output;

/// <summary>
/// TaktAssyOutputHeader 实体国际化翻译种子（键前缀 entity.assyoutputheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktAssyOutputHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktAssyOutputHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 assyoutputheader 实体翻译...", tenantCode);

        foreach (var item in GetAssyOutputHeaderTranslations())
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

        TaktLogger.Information("TaktAssyOutputHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktAssyOutputHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.assyoutputheader._self / entity.assyoutputheader.{{field}}；ResourceGroup=Output；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetAssyOutputHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.assyoutputheader._self
            new CultureLineSeedItem("entity.assyoutputheader._self", "en-US", "Assy Output Header Information_us", "实体名称"),
            // entity.assyoutputheader._self
            new CultureLineSeedItem("entity.assyoutputheader._self", "ja-JP", "组立日报信息_jp", "实体名称"),
            // entity.assyoutputheader._self
            new CultureLineSeedItem("entity.assyoutputheader._self", "zh-CN", "组立日报信息", "实体名称"),
            // entity.assyoutputheader._self
            new CultureLineSeedItem("entity.assyoutputheader._self", "zh-HK", "组立日报信息_hk", "实体名称"),

            // entity.assyoutputheader.prodcategory
            new CultureLineSeedItem("entity.assyoutputheader.prodcategory", "en-US", "生产类别_us", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP；与租户、TeamCode、ProdDate、ProdOrderCode 组成唯一键）"),
            // entity.assyoutputheader.prodcategory
            new CultureLineSeedItem("entity.assyoutputheader.prodcategory", "ja-JP", "生产类别_jp", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP；与租户、TeamCode、ProdDate、ProdOrderCode 组成唯一键）"),
            // entity.assyoutputheader.prodcategory
            new CultureLineSeedItem("entity.assyoutputheader.prodcategory", "zh-CN", "生产类别", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP；与租户、TeamCode、ProdDate、ProdOrderCode 组成唯一键）"),
            // entity.assyoutputheader.prodcategory
            new CultureLineSeedItem("entity.assyoutputheader.prodcategory", "zh-HK", "生产类别_hk", "生产类别（字典 logistics_manufacturing_prod_category；存 DictValue：EPP/FPP/RWP/MDP/CPP；与租户、TeamCode、ProdDate、ProdOrderCode 组成唯一键）"),

            // entity.assyoutputheader.proddate
            new CultureLineSeedItem("entity.assyoutputheader.proddate", "en-US", "生产日期_us", "生产日期（与 TeamCode、ProdCategory、ProdOrderCode 组成唯一键）"),
            // entity.assyoutputheader.proddate
            new CultureLineSeedItem("entity.assyoutputheader.proddate", "ja-JP", "生产日期_jp", "生产日期（与 TeamCode、ProdCategory、ProdOrderCode 组成唯一键）"),
            // entity.assyoutputheader.proddate
            new CultureLineSeedItem("entity.assyoutputheader.proddate", "zh-CN", "生产日期", "生产日期（与 TeamCode、ProdCategory、ProdOrderCode 组成唯一键）"),
            // entity.assyoutputheader.proddate
            new CultureLineSeedItem("entity.assyoutputheader.proddate", "zh-HK", "生产日期_hk", "生产日期（与 TeamCode、ProdCategory、ProdOrderCode 组成唯一键）"),

            // entity.assyoutputheader.teamcode
            new CultureLineSeedItem("entity.assyoutputheader.teamcode", "en-US", "生产班组_us", "生产班组（选项 TaktProductionTeams/options?teamCategory=A；DictValue=TeamCode，ExtValue=PlantCode；与租户、ProdCategory、ProdDate、ProdOrderCode 组成唯一键）"),
            // entity.assyoutputheader.teamcode
            new CultureLineSeedItem("entity.assyoutputheader.teamcode", "ja-JP", "生产班组_jp", "生产班组（选项 TaktProductionTeams/options?teamCategory=A；DictValue=TeamCode，ExtValue=PlantCode；与租户、ProdCategory、ProdDate、ProdOrderCode 组成唯一键）"),
            // entity.assyoutputheader.teamcode
            new CultureLineSeedItem("entity.assyoutputheader.teamcode", "zh-CN", "生产班组", "生产班组（选项 TaktProductionTeams/options?teamCategory=A；DictValue=TeamCode，ExtValue=PlantCode；与租户、ProdCategory、ProdDate、ProdOrderCode 组成唯一键）"),
            // entity.assyoutputheader.teamcode
            new CultureLineSeedItem("entity.assyoutputheader.teamcode", "zh-HK", "生产班组_hk", "生产班组（选项 TaktProductionTeams/options?teamCategory=A；DictValue=TeamCode，ExtValue=PlantCode；与租户、ProdCategory、ProdDate、ProdOrderCode 组成唯一键）"),

            // entity.assyoutputheader.directlabor
            new CultureLineSeedItem("entity.assyoutputheader.directlabor", "en-US", "直接人员_us", "直接人员"),
            // entity.assyoutputheader.directlabor
            new CultureLineSeedItem("entity.assyoutputheader.directlabor", "ja-JP", "直接人员_jp", "直接人员"),
            // entity.assyoutputheader.directlabor
            new CultureLineSeedItem("entity.assyoutputheader.directlabor", "zh-CN", "直接人员", "直接人员"),
            // entity.assyoutputheader.directlabor
            new CultureLineSeedItem("entity.assyoutputheader.directlabor", "zh-HK", "直接人员_hk", "直接人员"),

            // entity.assyoutputheader.indirectlabor
            new CultureLineSeedItem("entity.assyoutputheader.indirectlabor", "en-US", "间接人员_us", "间接人员"),
            // entity.assyoutputheader.indirectlabor
            new CultureLineSeedItem("entity.assyoutputheader.indirectlabor", "ja-JP", "间接人员_jp", "间接人员"),
            // entity.assyoutputheader.indirectlabor
            new CultureLineSeedItem("entity.assyoutputheader.indirectlabor", "zh-CN", "间接人员", "间接人员"),
            // entity.assyoutputheader.indirectlabor
            new CultureLineSeedItem("entity.assyoutputheader.indirectlabor", "zh-HK", "间接人员_hk", "间接人员"),

            // entity.assyoutputheader.shiftno
            new CultureLineSeedItem("entity.assyoutputheader.shiftno", "en-US", "班次_us", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.assyoutputheader.shiftno
            new CultureLineSeedItem("entity.assyoutputheader.shiftno", "ja-JP", "班次_jp", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.assyoutputheader.shiftno
            new CultureLineSeedItem("entity.assyoutputheader.shiftno", "zh-CN", "班次", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),
            // entity.assyoutputheader.shiftno
            new CultureLineSeedItem("entity.assyoutputheader.shiftno", "zh-HK", "班次_hk", "班次（字典 logistics_manufacturing_shift_category；1=早 2=中 3=晚 4=白班 5=夜班）"),

            // entity.assyoutputheader.teamleaderemployeeid
            new CultureLineSeedItem("entity.assyoutputheader.teamleaderemployeeid", "en-US", "班长_us", "班长（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.assyoutputheader.teamleaderemployeeid
            new CultureLineSeedItem("entity.assyoutputheader.teamleaderemployeeid", "ja-JP", "班长_jp", "班长（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.assyoutputheader.teamleaderemployeeid
            new CultureLineSeedItem("entity.assyoutputheader.teamleaderemployeeid", "zh-CN", "班长", "班长（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.assyoutputheader.teamleaderemployeeid
            new CultureLineSeedItem("entity.assyoutputheader.teamleaderemployeeid", "zh-HK", "班长_hk", "班长（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.assyoutputheader.teamleadername
            new CultureLineSeedItem("entity.assyoutputheader.teamleadername", "en-US", "班长名称_us", "班长名称（冗余：按 TeamLeaderEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.assyoutputheader.teamleadername
            new CultureLineSeedItem("entity.assyoutputheader.teamleadername", "ja-JP", "班长名称_jp", "班长名称（冗余：按 TeamLeaderEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.assyoutputheader.teamleadername
            new CultureLineSeedItem("entity.assyoutputheader.teamleadername", "zh-CN", "班长名称", "班长名称（冗余：按 TeamLeaderEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.assyoutputheader.teamleadername
            new CultureLineSeedItem("entity.assyoutputheader.teamleadername", "zh-HK", "班长名称_hk", "班长名称（冗余：按 TeamLeaderEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.assyoutputheader.prodordertype
            new CultureLineSeedItem("entity.assyoutputheader.prodordertype", "en-US", "工单类别_us", "工单类别（字典 logistics_manufacturing_prod_order_type；常规随工单回填；返工 RWP 固定 ZDTB 改造改修）"),
            // entity.assyoutputheader.prodordertype
            new CultureLineSeedItem("entity.assyoutputheader.prodordertype", "ja-JP", "工单类别_jp", "工单类别（字典 logistics_manufacturing_prod_order_type；常规随工单回填；返工 RWP 固定 ZDTB 改造改修）"),
            // entity.assyoutputheader.prodordertype
            new CultureLineSeedItem("entity.assyoutputheader.prodordertype", "zh-CN", "工单类别", "工单类别（字典 logistics_manufacturing_prod_order_type；常规随工单回填；返工 RWP 固定 ZDTB 改造改修）"),
            // entity.assyoutputheader.prodordertype
            new CultureLineSeedItem("entity.assyoutputheader.prodordertype", "zh-HK", "工单类别_hk", "工单类别（字典 logistics_manufacturing_prod_order_type；常规随工单回填；返工 RWP 固定 ZDTB 改造改修）"),

            // entity.assyoutputheader.prodordercode
            new CultureLineSeedItem("entity.assyoutputheader.prodordercode", "en-US", "工单号_us", "工单号（常规：选项 TaktProductionOrders/options；返工 RWP：选物料后按 LG-APS-ASSY-RWP 生成 64+5位序号，例 6400001～6429999，不重置；与租户、TeamCode、ProdCategory、ProdDate 组成唯一键）"),
            // entity.assyoutputheader.prodordercode
            new CultureLineSeedItem("entity.assyoutputheader.prodordercode", "ja-JP", "工单号_jp", "工单号（常规：选项 TaktProductionOrders/options；返工 RWP：选物料后按 LG-APS-ASSY-RWP 生成 64+5位序号，例 6400001～6429999，不重置；与租户、TeamCode、ProdCategory、ProdDate 组成唯一键）"),
            // entity.assyoutputheader.prodordercode
            new CultureLineSeedItem("entity.assyoutputheader.prodordercode", "zh-CN", "工单号", "工单号（常规：选项 TaktProductionOrders/options；返工 RWP：选物料后按 LG-APS-ASSY-RWP 生成 64+5位序号，例 6400001～6429999，不重置；与租户、TeamCode、ProdCategory、ProdDate 组成唯一键）"),
            // entity.assyoutputheader.prodordercode
            new CultureLineSeedItem("entity.assyoutputheader.prodordercode", "zh-HK", "工单号_hk", "工单号（常规：选项 TaktProductionOrders/options；返工 RWP：选物料后按 LG-APS-ASSY-RWP 生成 64+5位序号，例 6400001～6429999，不重置；与租户、TeamCode、ProdCategory、ProdDate 组成唯一键）"),

            // entity.assyoutputheader.modelcode
            new CultureLineSeedItem("entity.assyoutputheader.modelcode", "en-US", "机种_us", "机种（常规回填随工单；返工时按物料查 TaktModelDestination）"),
            // entity.assyoutputheader.modelcode
            new CultureLineSeedItem("entity.assyoutputheader.modelcode", "ja-JP", "机种_jp", "机种（常规回填随工单；返工时按物料查 TaktModelDestination）"),
            // entity.assyoutputheader.modelcode
            new CultureLineSeedItem("entity.assyoutputheader.modelcode", "zh-CN", "机种", "机种（常规回填随工单；返工时按物料查 TaktModelDestination）"),
            // entity.assyoutputheader.modelcode
            new CultureLineSeedItem("entity.assyoutputheader.modelcode", "zh-HK", "机种_hk", "机种（常规回填随工单；返工时按物料查 TaktModelDestination）"),

            // entity.assyoutputheader.materialcode
            new CultureLineSeedItem("entity.assyoutputheader.materialcode", "en-US", "物料编码_us", "物料编码（常规回填随工单；返工：选项 TaktStandardOperationTimes/options-material，工序描述含「制一」且去重）"),
            // entity.assyoutputheader.materialcode
            new CultureLineSeedItem("entity.assyoutputheader.materialcode", "ja-JP", "物料编码_jp", "物料编码（常规回填随工单；返工：选项 TaktStandardOperationTimes/options-material，工序描述含「制一」且去重）"),
            // entity.assyoutputheader.materialcode
            new CultureLineSeedItem("entity.assyoutputheader.materialcode", "zh-CN", "物料编码", "物料编码（常规回填随工单；返工：选项 TaktStandardOperationTimes/options-material，工序描述含「制一」且去重）"),
            // entity.assyoutputheader.materialcode
            new CultureLineSeedItem("entity.assyoutputheader.materialcode", "zh-HK", "物料编码_hk", "物料编码（常规回填随工单；返工：选项 TaktStandardOperationTimes/options-material，工序描述含「制一」且去重）"),

            // entity.assyoutputheader.prodbatch
            new CultureLineSeedItem("entity.assyoutputheader.prodbatch", "en-US", "批次_us", "批次（常规回填随工单；返工：机种去「-」+yy+月份码 1～9/X/Y/Z，例 TDSC226Y）"),
            // entity.assyoutputheader.prodbatch
            new CultureLineSeedItem("entity.assyoutputheader.prodbatch", "ja-JP", "批次_jp", "批次（常规回填随工单；返工：机种去「-」+yy+月份码 1～9/X/Y/Z，例 TDSC226Y）"),
            // entity.assyoutputheader.prodbatch
            new CultureLineSeedItem("entity.assyoutputheader.prodbatch", "zh-CN", "批次", "批次（常规回填随工单；返工：机种去「-」+yy+月份码 1～9/X/Y/Z，例 TDSC226Y）"),
            // entity.assyoutputheader.prodbatch
            new CultureLineSeedItem("entity.assyoutputheader.prodbatch", "zh-HK", "批次_hk", "批次（常规回填随工单；返工：机种去「-」+yy+月份码 1～9/X/Y/Z，例 TDSC226Y）"),

            // entity.assyoutputheader.prodorderqty
            new CultureLineSeedItem("entity.assyoutputheader.prodorderqty", "en-US", "工单数量_us", "工单数量（常规回填随工单；返工：可手工输入台数，驱动序列号 001~台数）"),
            // entity.assyoutputheader.prodorderqty
            new CultureLineSeedItem("entity.assyoutputheader.prodorderqty", "ja-JP", "工单数量_jp", "工单数量（常规回填随工单；返工：可手工输入台数，驱动序列号 001~台数）"),
            // entity.assyoutputheader.prodorderqty
            new CultureLineSeedItem("entity.assyoutputheader.prodorderqty", "zh-CN", "工单数量", "工单数量（常规回填随工单；返工：可手工输入台数，驱动序列号 001~台数）"),
            // entity.assyoutputheader.prodorderqty
            new CultureLineSeedItem("entity.assyoutputheader.prodorderqty", "zh-HK", "工单数量_hk", "工单数量（常规回填随工单；返工：可手工输入台数，驱动序列号 001~台数）"),

            // entity.assyoutputheader.serialcode
            new CultureLineSeedItem("entity.assyoutputheader.serialcode", "en-US", "序列号_us", "序列号（常规回填随工单；返工：机种去「-」+001~台数，例 TDSC2001~30）"),
            // entity.assyoutputheader.serialcode
            new CultureLineSeedItem("entity.assyoutputheader.serialcode", "ja-JP", "序列号_jp", "序列号（常规回填随工单；返工：机种去「-」+001~台数，例 TDSC2001~30）"),
            // entity.assyoutputheader.serialcode
            new CultureLineSeedItem("entity.assyoutputheader.serialcode", "zh-CN", "序列号", "序列号（常规回填随工单；返工：机种去「-」+001~台数，例 TDSC2001~30）"),
            // entity.assyoutputheader.serialcode
            new CultureLineSeedItem("entity.assyoutputheader.serialcode", "zh-HK", "序列号_hk", "序列号（常规回填随工单；返工：机种去「-」+001~台数，例 TDSC2001~30）"),

            // entity.assyoutputheader.stdminutes
            new CultureLineSeedItem("entity.assyoutputheader.stdminutes", "en-US", "标准工时_us", "标准工时(分钟)（回填：按 MaterialCode 查询 TaktStandardOperationTime 汇总转换工时）"),
            // entity.assyoutputheader.stdminutes
            new CultureLineSeedItem("entity.assyoutputheader.stdminutes", "ja-JP", "标准工时_jp", "标准工时(分钟)（回填：按 MaterialCode 查询 TaktStandardOperationTime 汇总转换工时）"),
            // entity.assyoutputheader.stdminutes
            new CultureLineSeedItem("entity.assyoutputheader.stdminutes", "zh-CN", "标准工时", "标准工时(分钟)（回填：按 MaterialCode 查询 TaktStandardOperationTime 汇总转换工时）"),
            // entity.assyoutputheader.stdminutes
            new CultureLineSeedItem("entity.assyoutputheader.stdminutes", "zh-HK", "标准工时_hk", "标准工时(分钟)（回填：按 MaterialCode 查询 TaktStandardOperationTime 汇总转换工时）"),

            // entity.assyoutputheader.stdcapacity
            new CultureLineSeedItem("entity.assyoutputheader.stdcapacity", "en-US", "标准产能_us", "标准产能（计算结果：利用标准生产稼动率计算出小时产能，DirectLabor人数*60分钟/StdMinutes标准工时*标准生产稼动率）"),
            // entity.assyoutputheader.stdcapacity
            new CultureLineSeedItem("entity.assyoutputheader.stdcapacity", "ja-JP", "标准产能_jp", "标准产能（计算结果：利用标准生产稼动率计算出小时产能，DirectLabor人数*60分钟/StdMinutes标准工时*标准生产稼动率）"),
            // entity.assyoutputheader.stdcapacity
            new CultureLineSeedItem("entity.assyoutputheader.stdcapacity", "zh-CN", "标准产能", "标准产能（计算结果：利用标准生产稼动率计算出小时产能，DirectLabor人数*60分钟/StdMinutes标准工时*标准生产稼动率）"),
            // entity.assyoutputheader.stdcapacity
            new CultureLineSeedItem("entity.assyoutputheader.stdcapacity", "zh-HK", "标准产能_hk", "标准产能（计算结果：利用标准生产稼动率计算出小时产能，DirectLabor人数*60分钟/StdMinutes标准工时*标准生产稼动率）"),

            // entity.assyoutputheader.lines
            new CultureLineSeedItem("entity.assyoutputheader.lines", "en-US", "组立日报明细列表_us", "组立日报明细列表"),
            // entity.assyoutputheader.lines
            new CultureLineSeedItem("entity.assyoutputheader.lines", "ja-JP", "组立日报明细列表_jp", "组立日报明细列表"),
            // entity.assyoutputheader.lines
            new CultureLineSeedItem("entity.assyoutputheader.lines", "zh-CN", "组立日报明细列表", "组立日报明细列表"),
            // entity.assyoutputheader.lines
            new CultureLineSeedItem("entity.assyoutputheader.lines", "zh-HK", "组立日报明细列表_hk", "组立日报明细列表"),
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
        cultureLine.ResourceGroup = "Output";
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
