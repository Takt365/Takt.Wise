// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop
// 文件名称：TaktSopWorkstationI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSopWorkstation 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Sop;

/// <summary>
/// TaktSopWorkstation 实体国际化翻译种子（键前缀 entity.sopworkstation.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSopWorkstationI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSopWorkstation 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 sopworkstation 实体翻译...", tenantCode);

        foreach (var item in GetSopWorkstationTranslations())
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

        TaktLogger.Information("TaktSopWorkstation 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSopWorkstation 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.sopworkstation._self / entity.sopworkstation.{{field}}；ResourceGroup=Sop；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSopWorkstationTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.sopworkstation._self
            new CultureLineSeedItem("entity.sopworkstation._self", "en-US", "Sop Workstation Information_us", "实体名称"),
            // entity.sopworkstation._self
            new CultureLineSeedItem("entity.sopworkstation._self", "ja-JP", "SOP 工位主数据信息_jp", "实体名称"),
            // entity.sopworkstation._self
            new CultureLineSeedItem("entity.sopworkstation._self", "zh-CN", "SOP 工位主数据信息", "实体名称"),
            // entity.sopworkstation._self
            new CultureLineSeedItem("entity.sopworkstation._self", "zh-HK", "SOP 工位主数据信息_hk", "实体名称"),

            // entity.sopworkstation.workstationcode
            new CultureLineSeedItem("entity.sopworkstation.workstationcode", "en-US", "工位编码_us", "工位编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 工位编码规则生成并展示，非手输；单据类型菜单：工位管理）"),
            // entity.sopworkstation.workstationcode
            new CultureLineSeedItem("entity.sopworkstation.workstationcode", "ja-JP", "工位编码_jp", "工位编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 工位编码规则生成并展示，非手输；单据类型菜单：工位管理）"),
            // entity.sopworkstation.workstationcode
            new CultureLineSeedItem("entity.sopworkstation.workstationcode", "zh-CN", "工位编码", "工位编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 工位编码规则生成并展示，非手输；单据类型菜单：工位管理）"),
            // entity.sopworkstation.workstationcode
            new CultureLineSeedItem("entity.sopworkstation.workstationcode", "zh-HK", "工位编码_hk", "工位编码（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 工位编码规则生成并展示，非手输；单据类型菜单：工位管理）"),

            // entity.sopworkstation.workstationname
            new CultureLineSeedItem("entity.sopworkstation.workstationname", "en-US", "工位名称_us", "工位名称"),
            // entity.sopworkstation.workstationname
            new CultureLineSeedItem("entity.sopworkstation.workstationname", "ja-JP", "工位名称_jp", "工位名称"),
            // entity.sopworkstation.workstationname
            new CultureLineSeedItem("entity.sopworkstation.workstationname", "zh-CN", "工位名称", "工位名称"),
            // entity.sopworkstation.workstationname
            new CultureLineSeedItem("entity.sopworkstation.workstationname", "zh-HK", "工位名称_hk", "工位名称"),

            // entity.sopworkstation.workcenter
            new CultureLineSeedItem("entity.sopworkstation.workcenter", "en-US", "工作中心_us", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.sopworkstation.workcenter
            new CultureLineSeedItem("entity.sopworkstation.workcenter", "ja-JP", "工作中心_jp", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.sopworkstation.workcenter
            new CultureLineSeedItem("entity.sopworkstation.workcenter", "zh-CN", "工作中心", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),
            // entity.sopworkstation.workcenter
            new CultureLineSeedItem("entity.sopworkstation.workcenter", "zh-HK", "工作中心_hk", "工作中心（选项 TaktWorkCenterHeaders/options；DictValue=WorkCenterCode）"),

            // entity.sopworkstation.productionline
            new CultureLineSeedItem("entity.sopworkstation.productionline", "en-US", "生产班组_us", "生产班组"),
            // entity.sopworkstation.productionline
            new CultureLineSeedItem("entity.sopworkstation.productionline", "ja-JP", "生产班组_jp", "生产班组"),
            // entity.sopworkstation.productionline
            new CultureLineSeedItem("entity.sopworkstation.productionline", "zh-CN", "生产班组", "生产班组"),
            // entity.sopworkstation.productionline
            new CultureLineSeedItem("entity.sopworkstation.productionline", "zh-HK", "生产班组_hk", "生产班组"),

            // entity.sopworkstation.workstationtype
            new CultureLineSeedItem("entity.sopworkstation.workstationtype", "en-US", "工位类型_us", "工位类型（字典 sys_workstation_type；1=SMT，2=DIP，3=AI，4=后焊，5=修理，6=组装，7=检验，8=测试，9=包装，10=加工，11=其他）"),
            // entity.sopworkstation.workstationtype
            new CultureLineSeedItem("entity.sopworkstation.workstationtype", "ja-JP", "工位类型_jp", "工位类型（字典 sys_workstation_type；1=SMT，2=DIP，3=AI，4=后焊，5=修理，6=组装，7=检验，8=测试，9=包装，10=加工，11=其他）"),
            // entity.sopworkstation.workstationtype
            new CultureLineSeedItem("entity.sopworkstation.workstationtype", "zh-CN", "工位类型", "工位类型（字典 sys_workstation_type；1=SMT，2=DIP，3=AI，4=后焊，5=修理，6=组装，7=检验，8=测试，9=包装，10=加工，11=其他）"),
            // entity.sopworkstation.workstationtype
            new CultureLineSeedItem("entity.sopworkstation.workstationtype", "zh-HK", "工位类型_hk", "工位类型（字典 sys_workstation_type；1=SMT，2=DIP，3=AI，4=后焊，5=修理，6=组装，7=检验，8=测试，9=包装，10=加工，11=其他）"),

            // entity.sopworkstation.processsegmenttype
            new CultureLineSeedItem("entity.sopworkstation.processsegmenttype", "en-US", "工艺段类型_us", "工艺段类型（字典 logistics_manufacturing_process_segment_type；1=SMT，2=自插，3=手插，4=修正，5=总装）"),
            // entity.sopworkstation.processsegmenttype
            new CultureLineSeedItem("entity.sopworkstation.processsegmenttype", "ja-JP", "工艺段类型_jp", "工艺段类型（字典 logistics_manufacturing_process_segment_type；1=SMT，2=自插，3=手插，4=修正，5=总装）"),
            // entity.sopworkstation.processsegmenttype
            new CultureLineSeedItem("entity.sopworkstation.processsegmenttype", "zh-CN", "工艺段类型", "工艺段类型（字典 logistics_manufacturing_process_segment_type；1=SMT，2=自插，3=手插，4=修正，5=总装）"),
            // entity.sopworkstation.processsegmenttype
            new CultureLineSeedItem("entity.sopworkstation.processsegmenttype", "zh-HK", "工艺段类型_hk", "工艺段类型（字典 logistics_manufacturing_process_segment_type；1=SMT，2=自插，3=手插，4=修正，5=总装）"),

            // entity.sopworkstation.workstationstatus
            new CultureLineSeedItem("entity.sopworkstation.workstationstatus", "en-US", "启用状态_us", "启用状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),
            // entity.sopworkstation.workstationstatus
            new CultureLineSeedItem("entity.sopworkstation.workstationstatus", "ja-JP", "启用状态_jp", "启用状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),
            // entity.sopworkstation.workstationstatus
            new CultureLineSeedItem("entity.sopworkstation.workstationstatus", "zh-CN", "启用状态", "启用状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),
            // entity.sopworkstation.workstationstatus
            new CultureLineSeedItem("entity.sopworkstation.workstationstatus", "zh-HK", "启用状态_hk", "启用状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),

            // entity.sopworkstation.sortorder
            new CultureLineSeedItem("entity.sopworkstation.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.sopworkstation.sortorder
            new CultureLineSeedItem("entity.sopworkstation.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.sopworkstation.sortorder
            new CultureLineSeedItem("entity.sopworkstation.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.sopworkstation.sortorder
            new CultureLineSeedItem("entity.sopworkstation.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),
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
        cultureLine.ResourceGroup = "Sop";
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
