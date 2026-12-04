// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps
// 文件名称：TaktWorkCenterHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktWorkCenterHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.Aps;

/// <summary>
/// TaktWorkCenterHeader 实体国际化翻译种子（键前缀 entity.workcenterheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktWorkCenterHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktWorkCenterHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 workcenterheader 实体翻译...", tenantCode);

        foreach (var item in GetWorkCenterHeaderTranslations())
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

        TaktLogger.Information("TaktWorkCenterHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktWorkCenterHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.workcenterheader._self / entity.workcenterheader.{{field}}；ResourceGroup=Aps；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetWorkCenterHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.workcenterheader._self
            new CultureLineSeedItem("entity.workcenterheader._self", "en-US", "Work Center Header Information_us", "实体名称"),
            // entity.workcenterheader._self
            new CultureLineSeedItem("entity.workcenterheader._self", "ja-JP", "工作中心信息_jp", "实体名称"),
            // entity.workcenterheader._self
            new CultureLineSeedItem("entity.workcenterheader._self", "zh-CN", "工作中心信息", "实体名称"),
            // entity.workcenterheader._self
            new CultureLineSeedItem("entity.workcenterheader._self", "zh-HK", "工作中心信息_hk", "实体名称"),

            // entity.workcenterheader.workcentercode
            new CultureLineSeedItem("entity.workcenterheader.workcentercode", "en-US", "工作中心编码_us", "工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）"),
            // entity.workcenterheader.workcentercode
            new CultureLineSeedItem("entity.workcenterheader.workcentercode", "ja-JP", "工作中心编码_jp", "工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）"),
            // entity.workcenterheader.workcentercode
            new CultureLineSeedItem("entity.workcenterheader.workcentercode", "zh-CN", "工作中心编码", "工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）"),
            // entity.workcenterheader.workcentercode
            new CultureLineSeedItem("entity.workcenterheader.workcentercode", "zh-HK", "工作中心编码_hk", "工作中心编码（前端表单选择编码规则后自动通过 TaktNumbering 工作中心编码规则生成并展示，非手输；单据类型菜单：工作中心）"),

            // entity.workcenterheader.workcenterdescription
            new CultureLineSeedItem("entity.workcenterheader.workcenterdescription", "en-US", "工作中心描述_us", "工作中心描述"),
            // entity.workcenterheader.workcenterdescription
            new CultureLineSeedItem("entity.workcenterheader.workcenterdescription", "ja-JP", "工作中心描述_jp", "工作中心描述"),
            // entity.workcenterheader.workcenterdescription
            new CultureLineSeedItem("entity.workcenterheader.workcenterdescription", "zh-CN", "工作中心描述", "工作中心描述"),
            // entity.workcenterheader.workcenterdescription
            new CultureLineSeedItem("entity.workcenterheader.workcenterdescription", "zh-HK", "工作中心描述_hk", "工作中心描述"),

            // entity.workcenterheader.workcentercategory
            new CultureLineSeedItem("entity.workcenterheader.workcentercategory", "en-US", "工作中心类别_us", "工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；默认 0003=工时；0001=机器 0002=机器组 0003=工时 0004=工时组 0005=工厂维护 0006=项目管理 0007=生产线 0008=加工单位 0009=人员资源 0010=生产线 0011=地区 0012=站 0014=存储资源 0015=处理单位/存储资源）"),
            // entity.workcenterheader.workcentercategory
            new CultureLineSeedItem("entity.workcenterheader.workcentercategory", "ja-JP", "工作中心类别_jp", "工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；默认 0003=工时；0001=机器 0002=机器组 0003=工时 0004=工时组 0005=工厂维护 0006=项目管理 0007=生产线 0008=加工单位 0009=人员资源 0010=生产线 0011=地区 0012=站 0014=存储资源 0015=处理单位/存储资源）"),
            // entity.workcenterheader.workcentercategory
            new CultureLineSeedItem("entity.workcenterheader.workcentercategory", "zh-CN", "工作中心类别", "工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；默认 0003=工时；0001=机器 0002=机器组 0003=工时 0004=工时组 0005=工厂维护 0006=项目管理 0007=生产线 0008=加工单位 0009=人员资源 0010=生产线 0011=地区 0012=站 0014=存储资源 0015=处理单位/存储资源）"),
            // entity.workcenterheader.workcentercategory
            new CultureLineSeedItem("entity.workcenterheader.workcentercategory", "zh-HK", "工作中心类别_hk", "工作中心类别（字典 logistics_manufacturing_work_center_category；DictValue=0001～0015；默认 0003=工时；0001=机器 0002=机器组 0003=工时 0004=工时组 0005=工厂维护 0006=项目管理 0007=生产线 0008=加工单位 0009=人员资源 0010=生产线 0011=地区 0012=站 0014=存储资源 0015=处理单位/存储资源）"),

            // entity.workcenterheader.usagecategory
            new CultureLineSeedItem("entity.workcenterheader.usagecategory", "en-US", "用途类别_us", "用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）"),
            // entity.workcenterheader.usagecategory
            new CultureLineSeedItem("entity.workcenterheader.usagecategory", "ja-JP", "用途类别_jp", "用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）"),
            // entity.workcenterheader.usagecategory
            new CultureLineSeedItem("entity.workcenterheader.usagecategory", "zh-CN", "用途类别", "用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）"),
            // entity.workcenterheader.usagecategory
            new CultureLineSeedItem("entity.workcenterheader.usagecategory", "zh-HK", "用途类别_hk", "用途类别（字典 logistics_manufacturing_work_center_usage_category；DictValue=000～010；默认 009=所有任务单类型）"),

            // entity.workcenterheader.validfrom
            new CultureLineSeedItem("entity.workcenterheader.validfrom", "en-US", "有效起始日_us", "有效起始日"),
            // entity.workcenterheader.validfrom
            new CultureLineSeedItem("entity.workcenterheader.validfrom", "ja-JP", "有效起始日_jp", "有效起始日"),
            // entity.workcenterheader.validfrom
            new CultureLineSeedItem("entity.workcenterheader.validfrom", "zh-CN", "有效起始日", "有效起始日"),
            // entity.workcenterheader.validfrom
            new CultureLineSeedItem("entity.workcenterheader.validfrom", "zh-HK", "有效起始日_hk", "有效起始日"),

            // entity.workcenterheader.validto
            new CultureLineSeedItem("entity.workcenterheader.validto", "en-US", "有效截止日_us", "有效截止日"),
            // entity.workcenterheader.validto
            new CultureLineSeedItem("entity.workcenterheader.validto", "ja-JP", "有效截止日_jp", "有效截止日"),
            // entity.workcenterheader.validto
            new CultureLineSeedItem("entity.workcenterheader.validto", "zh-CN", "有效截止日", "有效截止日"),
            // entity.workcenterheader.validto
            new CultureLineSeedItem("entity.workcenterheader.validto", "zh-HK", "有效截止日_hk", "有效截止日"),

            // entity.workcenterheader.workcenterstatus
            new CultureLineSeedItem("entity.workcenterheader.workcenterstatus", "en-US", "工作中心状态_us", "状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.workcenterheader.workcenterstatus
            new CultureLineSeedItem("entity.workcenterheader.workcenterstatus", "ja-JP", "工作中心状态_jp", "状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.workcenterheader.workcenterstatus
            new CultureLineSeedItem("entity.workcenterheader.workcenterstatus", "zh-CN", "工作中心状态", "状态（字典 sys_normal_disable；1=启用，0=禁用）"),
            // entity.workcenterheader.workcenterstatus
            new CultureLineSeedItem("entity.workcenterheader.workcenterstatus", "zh-HK", "工作中心状态_hk", "状态（字典 sys_normal_disable；1=启用，0=禁用）"),

            // entity.workcenterheader.lines
            new CultureLineSeedItem("entity.workcenterheader.lines", "en-US", "工作中心明细列表_us", "工作中心明细列表"),
            // entity.workcenterheader.lines
            new CultureLineSeedItem("entity.workcenterheader.lines", "ja-JP", "工作中心明细列表_jp", "工作中心明细列表"),
            // entity.workcenterheader.lines
            new CultureLineSeedItem("entity.workcenterheader.lines", "zh-CN", "工作中心明细列表", "工作中心明细列表"),
            // entity.workcenterheader.lines
            new CultureLineSeedItem("entity.workcenterheader.lines", "zh-HK", "工作中心明细列表_hk", "工作中心明细列表"),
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
        cultureLine.ResourceGroup = "Aps";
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
