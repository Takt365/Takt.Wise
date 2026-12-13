// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Foundation
// 文件名称：TaktNumberingI18nSeedData.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktNumbering 实体字段国际化种子（已对齐前端 locales：src/locales/foundation/numbering）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Foundation;

/// <summary>
/// TaktNumbering 实体国际化翻译种子（键前缀 entity.numbering.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktNumberingI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktNumbering 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 numbering 实体翻译...", tenantCode);

        foreach (var item in GetNumberingTranslations())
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

        TaktLogger.Information("TaktNumbering 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktNumbering 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.numbering._self / entity.numbering.{{field}}；ResourceGroup=Foundation；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetNumberingTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.numbering._self
            new CultureLineSeedItem("entity.numbering._self", "en-US", "Numbering Information_us", "实体名称"),
            // entity.numbering._self
            new CultureLineSeedItem("entity.numbering._self", "ja-JP", "编码规则信息_jp", "实体名称"),
            // entity.numbering._self
            new CultureLineSeedItem("entity.numbering._self", "zh-CN", "编码规则信息", "实体名称"),
            // entity.numbering._self
            new CultureLineSeedItem("entity.numbering._self", "zh-HK", "编码规则信息_hk", "实体名称"),

            // entity.numbering.rulecode
            new CultureLineSeedItem("entity.numbering.rulecode", "en-US", "规则编码_us", "规则编码（唯一索引：租户+公司内唯一，见 ix_numbering_code_unique；如 SO, PO, CONTRACT）"),
            // entity.numbering.rulecode
            new CultureLineSeedItem("entity.numbering.rulecode", "ja-JP", "规则编码_jp", "规则编码（唯一索引：租户+公司内唯一，见 ix_numbering_code_unique；如 SO, PO, CONTRACT）"),
            // entity.numbering.rulecode
            new CultureLineSeedItem("entity.numbering.rulecode", "zh-CN", "规则编码", "规则编码（唯一索引：租户+公司内唯一，见 ix_numbering_code_unique；如 SO, PO, CONTRACT）"),
            // entity.numbering.rulecode
            new CultureLineSeedItem("entity.numbering.rulecode", "zh-HK", "规则编码_hk", "规则编码（唯一索引：租户+公司内唯一，见 ix_numbering_code_unique；如 SO, PO, CONTRACT）"),

            // entity.numbering.rulename
            new CultureLineSeedItem("entity.numbering.rulename", "en-US", "规则名称_us", "规则名称（如：销售订单号、采购订单号）"),
            // entity.numbering.rulename
            new CultureLineSeedItem("entity.numbering.rulename", "ja-JP", "规则名称_jp", "规则名称（如：销售订单号、采购订单号）"),
            // entity.numbering.rulename
            new CultureLineSeedItem("entity.numbering.rulename", "zh-CN", "规则名称", "规则名称（如：销售订单号、采购订单号）"),
            // entity.numbering.rulename
            new CultureLineSeedItem("entity.numbering.rulename", "zh-HK", "规则名称_hk", "规则名称（如：销售订单号、采购订单号）"),

            // entity.numbering.documenttype
            new CultureLineSeedItem("entity.numbering.documenttype", "en-US", "单据类型_us", "单据类型（关联 TaktMenu.MenuName，选项 TaktMenus/tree-options?valueBy=name；存菜单名称非 Id）"),
            // entity.numbering.documenttype
            new CultureLineSeedItem("entity.numbering.documenttype", "ja-JP", "单据类型_jp", "单据类型（关联 TaktMenu.MenuName，选项 TaktMenus/tree-options?valueBy=name；存菜单名称非 Id）"),
            // entity.numbering.documenttype
            new CultureLineSeedItem("entity.numbering.documenttype", "zh-CN", "单据类型", "单据类型（关联 TaktMenu.MenuName，选项 TaktMenus/tree-options?valueBy=name；存菜单名称非 Id）"),
            // entity.numbering.documenttype
            new CultureLineSeedItem("entity.numbering.documenttype", "zh-HK", "单据类型_hk", "单据类型（关联 TaktMenu.MenuName，选项 TaktMenus/tree-options?valueBy=name；存菜单名称非 Id）"),

            // entity.numbering.deptcode
            new CultureLineSeedItem("entity.numbering.deptcode", "en-US", "部门编码_us", "部门编码（关联 TaktDept.IsoCode，选项 TaktDepts/iso-tree-options；与部门简称一致，长度 6）"),
            // entity.numbering.deptcode
            new CultureLineSeedItem("entity.numbering.deptcode", "ja-JP", "部门编码_jp", "部门编码（关联 TaktDept.IsoCode，选项 TaktDepts/iso-tree-options；与部门简称一致，长度 6）"),
            // entity.numbering.deptcode
            new CultureLineSeedItem("entity.numbering.deptcode", "zh-CN", "部门编码", "部门编码（关联 TaktDept.IsoCode，选项 TaktDepts/iso-tree-options；与部门简称一致，长度 6）"),
            // entity.numbering.deptcode
            new CultureLineSeedItem("entity.numbering.deptcode", "zh-HK", "部门编码_hk", "部门编码（关联 TaktDept.IsoCode，选项 TaktDepts/iso-tree-options；与部门简称一致，长度 6）"),

            // entity.numbering.prefixcode
            new CultureLineSeedItem("entity.numbering.prefixcode", "en-US", "前缀编码_us", "前缀编码（如：PUR、SORD、ANN）"),
            // entity.numbering.prefixcode
            new CultureLineSeedItem("entity.numbering.prefixcode", "ja-JP", "前缀编码_jp", "前缀编码（如：PUR、SORD、ANN）"),
            // entity.numbering.prefixcode
            new CultureLineSeedItem("entity.numbering.prefixcode", "zh-CN", "前缀编码", "前缀编码（如：PUR、SORD、ANN）"),
            // entity.numbering.prefixcode
            new CultureLineSeedItem("entity.numbering.prefixcode", "zh-HK", "前缀编码_hk", "前缀编码（如：PUR、SORD、ANN）"),

            // entity.numbering.dateformat
            new CultureLineSeedItem("entity.numbering.dateformat", "en-US", "日期格式_us", "日期格式（字典 sys_numbering_date_format；none/空=不使用日期；yyyy、yyyyq、yyyyww、yyyywwmw、yyyyMM、yyyyMMdd、yyyyMMddHH；须与 reset_period 粒度匹配）"),
            // entity.numbering.dateformat
            new CultureLineSeedItem("entity.numbering.dateformat", "ja-JP", "日期格式_jp", "日期格式（字典 sys_numbering_date_format；none/空=不使用日期；yyyy、yyyyq、yyyyww、yyyywwmw、yyyyMM、yyyyMMdd、yyyyMMddHH；须与 reset_period 粒度匹配）"),
            // entity.numbering.dateformat
            new CultureLineSeedItem("entity.numbering.dateformat", "zh-CN", "日期格式", "日期格式（字典 sys_numbering_date_format；none/空=不使用日期；yyyy、yyyyq、yyyyww、yyyywwmw、yyyyMM、yyyyMMdd、yyyyMMddHH；须与 reset_period 粒度匹配）"),
            // entity.numbering.dateformat
            new CultureLineSeedItem("entity.numbering.dateformat", "zh-HK", "日期格式_hk", "日期格式（字典 sys_numbering_date_format；none/空=不使用日期；yyyy、yyyyq、yyyyww、yyyywwmw、yyyyMM、yyyyMMdd、yyyyMMddHH；须与 reset_period 粒度匹配）"),

            // entity.numbering.sequencelength
            new CultureLineSeedItem("entity.numbering.sequencelength", "en-US", "流水位数_us", "流水位数（3=001, 4=0001, 5=00001, 6=000001）"),
            // entity.numbering.sequencelength
            new CultureLineSeedItem("entity.numbering.sequencelength", "ja-JP", "流水位数_jp", "流水位数（3=001, 4=0001, 5=00001, 6=000001）"),
            // entity.numbering.sequencelength
            new CultureLineSeedItem("entity.numbering.sequencelength", "zh-CN", "流水位数", "流水位数（3=001, 4=0001, 5=00001, 6=000001）"),
            // entity.numbering.sequencelength
            new CultureLineSeedItem("entity.numbering.sequencelength", "zh-HK", "流水位数_hk", "流水位数（3=001, 4=0001, 5=00001, 6=000001）"),

            // entity.numbering.sequencestep
            new CultureLineSeedItem("entity.numbering.sequencestep", "en-US", "流水步长_us", "流水步长（每次递增的数值，默认1）"),
            // entity.numbering.sequencestep
            new CultureLineSeedItem("entity.numbering.sequencestep", "ja-JP", "流水步长_jp", "流水步长（每次递增的数值，默认1）"),
            // entity.numbering.sequencestep
            new CultureLineSeedItem("entity.numbering.sequencestep", "zh-CN", "流水步长", "流水步长（每次递增的数值，默认1）"),
            // entity.numbering.sequencestep
            new CultureLineSeedItem("entity.numbering.sequencestep", "zh-HK", "流水步长_hk", "流水步长（每次递增的数值，默认1）"),

            // entity.numbering.suffixcode
            new CultureLineSeedItem("entity.numbering.suffixcode", "en-US", "后缀编码_us", "后缀编码（可选，最多 4 位）"),
            // entity.numbering.suffixcode
            new CultureLineSeedItem("entity.numbering.suffixcode", "ja-JP", "后缀编码_jp", "后缀编码（可选，最多 4 位）"),
            // entity.numbering.suffixcode
            new CultureLineSeedItem("entity.numbering.suffixcode", "zh-CN", "后缀编码", "后缀编码（可选，最多 4 位）"),
            // entity.numbering.suffixcode
            new CultureLineSeedItem("entity.numbering.suffixcode", "zh-HK", "后缀编码_hk", "后缀编码（可选，最多 4 位）"),

            // entity.numbering.resetperiod
            new CultureLineSeedItem("entity.numbering.resetperiod", "en-US", "重置周期_us", "重置周期（字典 sys_reset_period；DictValue=None|Annually|Quarterly|Weekly|Monthly|Daily；须与 date_format 粒度匹配）"),
            // entity.numbering.resetperiod
            new CultureLineSeedItem("entity.numbering.resetperiod", "ja-JP", "重置周期_jp", "重置周期（字典 sys_reset_period；DictValue=None|Annually|Quarterly|Weekly|Monthly|Daily；须与 date_format 粒度匹配）"),
            // entity.numbering.resetperiod
            new CultureLineSeedItem("entity.numbering.resetperiod", "zh-CN", "重置周期", "重置周期（字典 sys_reset_period；DictValue=None|Annually|Quarterly|Weekly|Monthly|Daily；须与 date_format 粒度匹配）"),
            // entity.numbering.resetperiod
            new CultureLineSeedItem("entity.numbering.resetperiod", "zh-HK", "重置周期_hk", "重置周期（字典 sys_reset_period；DictValue=None|Annually|Quarterly|Weekly|Monthly|Daily；须与 date_format 粒度匹配）"),

            // entity.numbering.startingnumber
            new CultureLineSeedItem("entity.numbering.startingnumber", "en-US", "起始编码_us", "起始编码（样例；空表首号形态如 …000001；取号成功后可更新为最近一次产出编码；实际流水以业务表编码 max 为准）"),
            // entity.numbering.startingnumber
            new CultureLineSeedItem("entity.numbering.startingnumber", "ja-JP", "起始编码_jp", "起始编码（样例；空表首号形态如 …000001；取号成功后可更新为最近一次产出编码；实际流水以业务表编码 max 为准）"),
            // entity.numbering.startingnumber
            new CultureLineSeedItem("entity.numbering.startingnumber", "zh-CN", "起始编码", "起始编码（样例；空表首号形态如 …000001；取号成功后可更新为最近一次产出编码；实际流水以业务表编码 max 为准）"),
            // entity.numbering.startingnumber
            new CultureLineSeedItem("entity.numbering.startingnumber", "zh-HK", "起始编码_hk", "起始编码（样例；空表首号形态如 …000001；取号成功后可更新为最近一次产出编码；实际流水以业务表编码 max 为准）"),

            // entity.numbering.separator
            new CultureLineSeedItem("entity.numbering.separator", "en-US", "分隔符_us", "分隔符（空=段直接拼接；-=连字符分隔，默认 -）"),
            // entity.numbering.separator
            new CultureLineSeedItem("entity.numbering.separator", "ja-JP", "分隔符_jp", "分隔符（空=段直接拼接；-=连字符分隔，默认 -）"),
            // entity.numbering.separator
            new CultureLineSeedItem("entity.numbering.separator", "zh-CN", "分隔符", "分隔符（空=段直接拼接；-=连字符分隔，默认 -）"),
            // entity.numbering.separator
            new CultureLineSeedItem("entity.numbering.separator", "zh-HK", "分隔符_hk", "分隔符（空=段直接拼接；-=连字符分隔，默认 -）"),

            // entity.numbering.isbuiltin
            new CultureLineSeedItem("entity.numbering.isbuiltin", "en-US", "内置_us", "内置（字典 sys_yes_no；0=否 1=是）"),
            // entity.numbering.isbuiltin
            new CultureLineSeedItem("entity.numbering.isbuiltin", "ja-JP", "内置_jp", "内置（字典 sys_yes_no；0=否 1=是）"),
            // entity.numbering.isbuiltin
            new CultureLineSeedItem("entity.numbering.isbuiltin", "zh-CN", "内置", "内置（字典 sys_yes_no；0=否 1=是）"),
            // entity.numbering.isbuiltin
            new CultureLineSeedItem("entity.numbering.isbuiltin", "zh-HK", "内置_hk", "内置（字典 sys_yes_no；0=否 1=是）"),

            // entity.numbering.description
            new CultureLineSeedItem("entity.numbering.description", "en-US", "描述说明_us", "描述说明；可选配置编码段顺序，格式：segments:CompanyCode,DeptCode,PrefixCode,DateSequence（段名为实体属性名）"),
            // entity.numbering.description
            new CultureLineSeedItem("entity.numbering.description", "ja-JP", "描述说明_jp", "描述说明；可选配置编码段顺序，格式：segments:CompanyCode,DeptCode,PrefixCode,DateSequence（段名为实体属性名）"),
            // entity.numbering.description
            new CultureLineSeedItem("entity.numbering.description", "zh-CN", "描述说明", "描述说明；可选配置编码段顺序，格式：segments:CompanyCode,DeptCode,PrefixCode,DateSequence（段名为实体属性名）"),
            // entity.numbering.description
            new CultureLineSeedItem("entity.numbering.description", "zh-HK", "描述说明_hk", "描述说明；可选配置编码段顺序，格式：segments:CompanyCode,DeptCode,PrefixCode,DateSequence（段名为实体属性名）"),

            // entity.numbering.status
            new CultureLineSeedItem("entity.numbering.status", "en-US", "状态_us", "状态（字典 sys_normal_disable；1=启用 0=禁用）"),
            // entity.numbering.status
            new CultureLineSeedItem("entity.numbering.status", "ja-JP", "状态_jp", "状态（字典 sys_normal_disable；1=启用 0=禁用）"),
            // entity.numbering.status
            new CultureLineSeedItem("entity.numbering.status", "zh-CN", "状态", "状态（字典 sys_normal_disable；1=启用 0=禁用）"),
            // entity.numbering.status
            new CultureLineSeedItem("entity.numbering.status", "zh-HK", "状态_hk", "状态（字典 sys_normal_disable；1=启用 0=禁用）"),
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
        cultureLine.ResourceGroup = "Foundation";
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
