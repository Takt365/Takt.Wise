// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial
// 文件名称：TaktAccountTitleI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktAccountTitle 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Accounting.Financial;

/// <summary>
/// TaktAccountTitle 实体国际化翻译种子（键前缀 entity.accounttitle.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktAccountTitleI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktAccountTitle 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 accounttitle 实体翻译...", tenantCode);

        foreach (var item in GetAccountTitleTranslations())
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

        TaktLogger.Information("TaktAccountTitle 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktAccountTitle 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.accounttitle._self / entity.accounttitle.{{field}}；ResourceGroup=Financial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetAccountTitleTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.accounttitle._self
            new CultureLineSeedItem("entity.accounttitle._self", "en-US", "Account Title Information_us", "实体名称"),
            // entity.accounttitle._self
            new CultureLineSeedItem("entity.accounttitle._self", "ja-JP", "会计科目信息_jp", "实体名称"),
            // entity.accounttitle._self
            new CultureLineSeedItem("entity.accounttitle._self", "zh-CN", "会计科目信息", "实体名称"),
            // entity.accounttitle._self
            new CultureLineSeedItem("entity.accounttitle._self", "zh-HK", "会计科目信息_hk", "实体名称"),

            // entity.accounttitle.code
            new CultureLineSeedItem("entity.accounttitle.code", "en-US", "科目编码_us", "科目编码（前端表单选择编码规则后自动通过 TaktNumbering 科目编码规则生成并展示，非手输；单据类型菜单：会计科目）"),
            // entity.accounttitle.code
            new CultureLineSeedItem("entity.accounttitle.code", "ja-JP", "科目编码_jp", "科目编码（前端表单选择编码规则后自动通过 TaktNumbering 科目编码规则生成并展示，非手输；单据类型菜单：会计科目）"),
            // entity.accounttitle.code
            new CultureLineSeedItem("entity.accounttitle.code", "zh-CN", "科目编码", "科目编码（前端表单选择编码规则后自动通过 TaktNumbering 科目编码规则生成并展示，非手输；单据类型菜单：会计科目）"),
            // entity.accounttitle.code
            new CultureLineSeedItem("entity.accounttitle.code", "zh-HK", "科目编码_hk", "科目编码（前端表单选择编码规则后自动通过 TaktNumbering 科目编码规则生成并展示，非手输；单据类型菜单：会计科目）"),

            // entity.accounttitle.name
            new CultureLineSeedItem("entity.accounttitle.name", "en-US", "科目名称_us", "科目名称"),
            // entity.accounttitle.name
            new CultureLineSeedItem("entity.accounttitle.name", "ja-JP", "科目名称_jp", "科目名称"),
            // entity.accounttitle.name
            new CultureLineSeedItem("entity.accounttitle.name", "zh-CN", "科目名称", "科目名称"),
            // entity.accounttitle.name
            new CultureLineSeedItem("entity.accounttitle.name", "zh-HK", "科目名称_hk", "科目名称"),

            // entity.accounttitle.parentid
            new CultureLineSeedItem("entity.accounttitle.parentid", "en-US", "父级ID_us", "父级 ID"),
            // entity.accounttitle.parentid
            new CultureLineSeedItem("entity.accounttitle.parentid", "ja-JP", "父级ID_jp", "父级 ID"),
            // entity.accounttitle.parentid
            new CultureLineSeedItem("entity.accounttitle.parentid", "zh-CN", "父级ID", "父级 ID"),
            // entity.accounttitle.parentid
            new CultureLineSeedItem("entity.accounttitle.parentid", "zh-HK", "父级ID_hk", "父级 ID"),

            // entity.accounttitle.type
            new CultureLineSeedItem("entity.accounttitle.type", "en-US", "科目类型_us", "科目类型（字典 accounting_financial_account_title_type=资产负债表科目，P=初级成本或收入，S=次级成本，N=非经营性收支，C=现金/银行账户）"),
            // entity.accounttitle.type
            new CultureLineSeedItem("entity.accounttitle.type", "ja-JP", "科目类型_jp", "科目类型（字典 accounting_financial_account_title_type=资产负债表科目，P=初级成本或收入，S=次级成本，N=非经营性收支，C=现金/银行账户）"),
            // entity.accounttitle.type
            new CultureLineSeedItem("entity.accounttitle.type", "zh-CN", "科目类型", "科目类型（字典 accounting_financial_account_title_type=资产负债表科目，P=初级成本或收入，S=次级成本，N=非经营性收支，C=现金/银行账户）"),
            // entity.accounttitle.type
            new CultureLineSeedItem("entity.accounttitle.type", "zh-HK", "科目类型_hk", "科目类型（字典 accounting_financial_account_title_type=资产负债表科目，P=初级成本或收入，S=次级成本，N=非经营性收支，C=现金/银行账户）"),

            // entity.accounttitle.balancedirection
            new CultureLineSeedItem("entity.accounttitle.balancedirection", "en-US", "余额方向_us", "余额方向（0=借方，1=贷方）"),
            // entity.accounttitle.balancedirection
            new CultureLineSeedItem("entity.accounttitle.balancedirection", "ja-JP", "余额方向_jp", "余额方向（0=借方，1=贷方）"),
            // entity.accounttitle.balancedirection
            new CultureLineSeedItem("entity.accounttitle.balancedirection", "zh-CN", "余额方向", "余额方向（0=借方，1=贷方）"),
            // entity.accounttitle.balancedirection
            new CultureLineSeedItem("entity.accounttitle.balancedirection", "zh-HK", "余额方向_hk", "余额方向（0=借方，1=贷方）"),

            // entity.accounttitle.level
            new CultureLineSeedItem("entity.accounttitle.level", "en-US", "科目层级_us", "科目层级"),
            // entity.accounttitle.level
            new CultureLineSeedItem("entity.accounttitle.level", "ja-JP", "科目层级_jp", "科目层级"),
            // entity.accounttitle.level
            new CultureLineSeedItem("entity.accounttitle.level", "zh-CN", "科目层级", "科目层级"),
            // entity.accounttitle.level
            new CultureLineSeedItem("entity.accounttitle.level", "zh-HK", "科目层级_hk", "科目层级"),

            // entity.accounttitle.isleaf
            new CultureLineSeedItem("entity.accounttitle.isleaf", "en-US", "末级科目_us", "末级科目（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.isleaf
            new CultureLineSeedItem("entity.accounttitle.isleaf", "ja-JP", "末级科目_jp", "末级科目（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.isleaf
            new CultureLineSeedItem("entity.accounttitle.isleaf", "zh-CN", "末级科目", "末级科目（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.isleaf
            new CultureLineSeedItem("entity.accounttitle.isleaf", "zh-HK", "末级科目_hk", "末级科目（字典 sys_yes_no；1=是，0=否）"),

            // entity.accounttitle.isauxiliary
            new CultureLineSeedItem("entity.accounttitle.isauxiliary", "en-US", "辅助核算_us", "辅助核算（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.isauxiliary
            new CultureLineSeedItem("entity.accounttitle.isauxiliary", "ja-JP", "辅助核算_jp", "辅助核算（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.isauxiliary
            new CultureLineSeedItem("entity.accounttitle.isauxiliary", "zh-CN", "辅助核算", "辅助核算（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.isauxiliary
            new CultureLineSeedItem("entity.accounttitle.isauxiliary", "zh-HK", "辅助核算_hk", "辅助核算（字典 sys_yes_no；1=是，0=否）"),

            // entity.accounttitle.auxiliarytype
            new CultureLineSeedItem("entity.accounttitle.auxiliarytype", "en-US", "辅助核算类型_us", "辅助核算类型 / 统驭标识（字典 accounting_financial_auxiliary_type；D=客户，K=供应商，A=资产，S=总账无辅助，M=物料）"),
            // entity.accounttitle.auxiliarytype
            new CultureLineSeedItem("entity.accounttitle.auxiliarytype", "ja-JP", "辅助核算类型_jp", "辅助核算类型 / 统驭标识（字典 accounting_financial_auxiliary_type；D=客户，K=供应商，A=资产，S=总账无辅助，M=物料）"),
            // entity.accounttitle.auxiliarytype
            new CultureLineSeedItem("entity.accounttitle.auxiliarytype", "zh-CN", "辅助核算类型", "辅助核算类型 / 统驭标识（字典 accounting_financial_auxiliary_type；D=客户，K=供应商，A=资产，S=总账无辅助，M=物料）"),
            // entity.accounttitle.auxiliarytype
            new CultureLineSeedItem("entity.accounttitle.auxiliarytype", "zh-HK", "辅助核算类型_hk", "辅助核算类型 / 统驭标识（字典 accounting_financial_auxiliary_type；D=客户，K=供应商，A=资产，S=总账无辅助，M=物料）"),

            // entity.accounttitle.isquantity
            new CultureLineSeedItem("entity.accounttitle.isquantity", "en-US", "数量核算_us", "数量核算（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.isquantity
            new CultureLineSeedItem("entity.accounttitle.isquantity", "ja-JP", "数量核算_jp", "数量核算（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.isquantity
            new CultureLineSeedItem("entity.accounttitle.isquantity", "zh-CN", "数量核算", "数量核算（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.isquantity
            new CultureLineSeedItem("entity.accounttitle.isquantity", "zh-HK", "数量核算_hk", "数量核算（字典 sys_yes_no；1=是，0=否）"),

            // entity.accounttitle.iscurrency
            new CultureLineSeedItem("entity.accounttitle.iscurrency", "en-US", "外币核算_us", "外币核算（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.iscurrency
            new CultureLineSeedItem("entity.accounttitle.iscurrency", "ja-JP", "外币核算_jp", "外币核算（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.iscurrency
            new CultureLineSeedItem("entity.accounttitle.iscurrency", "zh-CN", "外币核算", "外币核算（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.iscurrency
            new CultureLineSeedItem("entity.accounttitle.iscurrency", "zh-HK", "外币核算_hk", "外币核算（字典 sys_yes_no；1=是，0=否）"),

            // entity.accounttitle.iscash
            new CultureLineSeedItem("entity.accounttitle.iscash", "en-US", "现金科目_us", "现金科目（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.iscash
            new CultureLineSeedItem("entity.accounttitle.iscash", "ja-JP", "现金科目_jp", "现金科目（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.iscash
            new CultureLineSeedItem("entity.accounttitle.iscash", "zh-CN", "现金科目", "现金科目（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.iscash
            new CultureLineSeedItem("entity.accounttitle.iscash", "zh-HK", "现金科目_hk", "现金科目（字典 sys_yes_no；1=是，0=否）"),

            // entity.accounttitle.isbank
            new CultureLineSeedItem("entity.accounttitle.isbank", "en-US", "银行科目_us", "银行科目（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.isbank
            new CultureLineSeedItem("entity.accounttitle.isbank", "ja-JP", "银行科目_jp", "银行科目（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.isbank
            new CultureLineSeedItem("entity.accounttitle.isbank", "zh-CN", "银行科目", "银行科目（字典 sys_yes_no；1=是，0=否）"),
            // entity.accounttitle.isbank
            new CultureLineSeedItem("entity.accounttitle.isbank", "zh-HK", "银行科目_hk", "银行科目（字典 sys_yes_no；1=是，0=否）"),

            // entity.accounttitle.validfrom
            new CultureLineSeedItem("entity.accounttitle.validfrom", "en-US", "有效起始日_us", "有效起始日"),
            // entity.accounttitle.validfrom
            new CultureLineSeedItem("entity.accounttitle.validfrom", "ja-JP", "有效起始日_jp", "有效起始日"),
            // entity.accounttitle.validfrom
            new CultureLineSeedItem("entity.accounttitle.validfrom", "zh-CN", "有效起始日", "有效起始日"),
            // entity.accounttitle.validfrom
            new CultureLineSeedItem("entity.accounttitle.validfrom", "zh-HK", "有效起始日_hk", "有效起始日"),

            // entity.accounttitle.validto
            new CultureLineSeedItem("entity.accounttitle.validto", "en-US", "有效截止日_us", "有效截止日"),
            // entity.accounttitle.validto
            new CultureLineSeedItem("entity.accounttitle.validto", "ja-JP", "有效截止日_jp", "有效截止日"),
            // entity.accounttitle.validto
            new CultureLineSeedItem("entity.accounttitle.validto", "zh-CN", "有效截止日", "有效截止日"),
            // entity.accounttitle.validto
            new CultureLineSeedItem("entity.accounttitle.validto", "zh-HK", "有效截止日_hk", "有效截止日"),

            // entity.accounttitle.sortorder
            new CultureLineSeedItem("entity.accounttitle.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.accounttitle.sortorder
            new CultureLineSeedItem("entity.accounttitle.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.accounttitle.sortorder
            new CultureLineSeedItem("entity.accounttitle.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.accounttitle.sortorder
            new CultureLineSeedItem("entity.accounttitle.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),

            // entity.accounttitle.status
            new CultureLineSeedItem("entity.accounttitle.status", "en-US", "科目状态_us", "科目状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.accounttitle.status
            new CultureLineSeedItem("entity.accounttitle.status", "ja-JP", "科目状态_jp", "科目状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.accounttitle.status
            new CultureLineSeedItem("entity.accounttitle.status", "zh-CN", "科目状态", "科目状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.accounttitle.status
            new CultureLineSeedItem("entity.accounttitle.status", "zh-HK", "科目状态_hk", "科目状态（字典 sys_normal_disable；1=启用，0=禁用）"),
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
        cultureLine.ResourceGroup = "Financial";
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
