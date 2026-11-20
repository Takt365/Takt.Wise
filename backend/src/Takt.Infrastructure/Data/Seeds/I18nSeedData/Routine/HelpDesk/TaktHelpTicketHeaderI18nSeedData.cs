// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.HelpDesk
// 文件名称：TaktHelpTicketHeaderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：HelpTicketHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.HelpDesk;

/// <summary>
/// TaktHelpTicketHeader 实体国际化翻译种子（键前缀 entity.helpticketheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktHelpTicketHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktHelpTicketHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 helpticketheader 实体翻译...", tenantCode);

        foreach (var item in GetHelpTicketHeaderTranslations())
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

        TaktLogger.Information("TaktHelpTicketHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktHelpTicketHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.helpticketheader._self / entity.helpticketheader.{{field}}；ResourceGroup=HelpDesk；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetHelpTicketHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.helpticketheader._self
            new CultureLineSeedItem("entity.helpticketheader._self", "en-US", "Help Ticket Header Information_us", "实体名称"),
            // entity.helpticketheader._self
            new CultureLineSeedItem("entity.helpticketheader._self", "ja-JP", "服务台工单信息_jp", "实体名称"),
            // entity.helpticketheader._self
            new CultureLineSeedItem("entity.helpticketheader._self", "zh-CN", "服务台工单信息", "实体名称"),
            // entity.helpticketheader._self
            new CultureLineSeedItem("entity.helpticketheader._self", "zh-HK", "服务台工单信息_hk", "实体名称"),

            // entity.helpticketheader.ticketcode
            new CultureLineSeedItem("entity.helpticketheader.ticketcode", "en-US", "工单编码_us", "工单编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 工单编码规则生成并展示，非手输；单据类型菜单：工单管理）"),
            // entity.helpticketheader.ticketcode
            new CultureLineSeedItem("entity.helpticketheader.ticketcode", "ja-JP", "工单编码_jp", "工单编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 工单编码规则生成并展示，非手输；单据类型菜单：工单管理）"),
            // entity.helpticketheader.ticketcode
            new CultureLineSeedItem("entity.helpticketheader.ticketcode", "zh-CN", "工单编码", "工单编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 工单编码规则生成并展示，非手输；单据类型菜单：工单管理）"),
            // entity.helpticketheader.ticketcode
            new CultureLineSeedItem("entity.helpticketheader.ticketcode", "zh-HK", "工单编码_hk", "工单编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 工单编码规则生成并展示，非手输；单据类型菜单：工单管理）"),

            // entity.helpticketheader.tickettitle
            new CultureLineSeedItem("entity.helpticketheader.tickettitle", "en-US", "工单标题_us", "工单标题"),
            // entity.helpticketheader.tickettitle
            new CultureLineSeedItem("entity.helpticketheader.tickettitle", "ja-JP", "工单标题_jp", "工单标题"),
            // entity.helpticketheader.tickettitle
            new CultureLineSeedItem("entity.helpticketheader.tickettitle", "zh-CN", "工单标题", "工单标题"),
            // entity.helpticketheader.tickettitle
            new CultureLineSeedItem("entity.helpticketheader.tickettitle", "zh-HK", "工单标题_hk", "工单标题"),

            // entity.helpticketheader.ticketcontent
            new CultureLineSeedItem("entity.helpticketheader.ticketcontent", "en-US", "工单内容_us", "工单内容描述"),
            // entity.helpticketheader.ticketcontent
            new CultureLineSeedItem("entity.helpticketheader.ticketcontent", "ja-JP", "工单内容_jp", "工单内容描述"),
            // entity.helpticketheader.ticketcontent
            new CultureLineSeedItem("entity.helpticketheader.ticketcontent", "zh-CN", "工单内容", "工单内容描述"),
            // entity.helpticketheader.ticketcontent
            new CultureLineSeedItem("entity.helpticketheader.ticketcontent", "zh-HK", "工单内容_hk", "工单内容描述"),

            // entity.helpticketheader.attachments
            new CultureLineSeedItem("entity.helpticketheader.attachments", "en-US", "附件列表JSON_us", "附件（JSON 列表形式，由 TaktFile 统一上传到服务器）"),
            // entity.helpticketheader.attachments
            new CultureLineSeedItem("entity.helpticketheader.attachments", "ja-JP", "附件列表JSON_jp", "附件（JSON 列表形式，由 TaktFile 统一上传到服务器）"),
            // entity.helpticketheader.attachments
            new CultureLineSeedItem("entity.helpticketheader.attachments", "zh-CN", "附件列表JSON", "附件（JSON 列表形式，由 TaktFile 统一上传到服务器）"),
            // entity.helpticketheader.attachments
            new CultureLineSeedItem("entity.helpticketheader.attachments", "zh-HK", "附件列表JSON_hk", "附件（JSON 列表形式，由 TaktFile 统一上传到服务器）"),

            // entity.helpticketheader.priority
            new CultureLineSeedItem("entity.helpticketheader.priority", "en-US", "优先级_us", "优先级（字典 sys_priority_level；1=最高 2=高 3=普通 4=低）"),
            // entity.helpticketheader.priority
            new CultureLineSeedItem("entity.helpticketheader.priority", "ja-JP", "优先级_jp", "优先级（字典 sys_priority_level；1=最高 2=高 3=普通 4=低）"),
            // entity.helpticketheader.priority
            new CultureLineSeedItem("entity.helpticketheader.priority", "zh-CN", "优先级", "优先级（字典 sys_priority_level；1=最高 2=高 3=普通 4=低）"),
            // entity.helpticketheader.priority
            new CultureLineSeedItem("entity.helpticketheader.priority", "zh-HK", "优先级_hk", "优先级（字典 sys_priority_level；1=最高 2=高 3=普通 4=低）"),

            // entity.helpticketheader.urgency
            new CultureLineSeedItem("entity.helpticketheader.urgency", "en-US", "紧急度_us", "紧急度（字典 sys_urgency_level；1=高 2=中 3=低）"),
            // entity.helpticketheader.urgency
            new CultureLineSeedItem("entity.helpticketheader.urgency", "ja-JP", "紧急度_jp", "紧急度（字典 sys_urgency_level；1=高 2=中 3=低）"),
            // entity.helpticketheader.urgency
            new CultureLineSeedItem("entity.helpticketheader.urgency", "zh-CN", "紧急度", "紧急度（字典 sys_urgency_level；1=高 2=中 3=低）"),
            // entity.helpticketheader.urgency
            new CultureLineSeedItem("entity.helpticketheader.urgency", "zh-HK", "紧急度_hk", "紧急度（字典 sys_urgency_level；1=高 2=中 3=低）"),

            // entity.helpticketheader.impact
            new CultureLineSeedItem("entity.helpticketheader.impact", "en-US", "影响范围_us", "影响范围（字典 sys_impact_level；1=高 2=中 3=低）"),
            // entity.helpticketheader.impact
            new CultureLineSeedItem("entity.helpticketheader.impact", "ja-JP", "影响范围_jp", "影响范围（字典 sys_impact_level；1=高 2=中 3=低）"),
            // entity.helpticketheader.impact
            new CultureLineSeedItem("entity.helpticketheader.impact", "zh-CN", "影响范围", "影响范围（字典 sys_impact_level；1=高 2=中 3=低）"),
            // entity.helpticketheader.impact
            new CultureLineSeedItem("entity.helpticketheader.impact", "zh-HK", "影响范围_hk", "影响范围（字典 sys_impact_level；1=高 2=中 3=低）"),

            // entity.helpticketheader.categorycode
            new CultureLineSeedItem("entity.helpticketheader.categorycode", "en-US", "分类编码_us", "分类编码（业务编码；与 TaktHelpTicketCategoryAssign.CategoryCode 一致）"),
            // entity.helpticketheader.categorycode
            new CultureLineSeedItem("entity.helpticketheader.categorycode", "ja-JP", "分类编码_jp", "分类编码（业务编码；与 TaktHelpTicketCategoryAssign.CategoryCode 一致）"),
            // entity.helpticketheader.categorycode
            new CultureLineSeedItem("entity.helpticketheader.categorycode", "zh-CN", "分类编码", "分类编码（业务编码；与 TaktHelpTicketCategoryAssign.CategoryCode 一致）"),
            // entity.helpticketheader.categorycode
            new CultureLineSeedItem("entity.helpticketheader.categorycode", "zh-HK", "分类编码_hk", "分类编码（业务编码；与 TaktHelpTicketCategoryAssign.CategoryCode 一致）"),

            // entity.helpticketheader.ticketsource
            new CultureLineSeedItem("entity.helpticketheader.ticketsource", "en-US", "工单来源_us", "工单来源（字典 routine_help_desk_ticket_source；0=门户 1=邮件 2=电话 3=API）"),
            // entity.helpticketheader.ticketsource
            new CultureLineSeedItem("entity.helpticketheader.ticketsource", "ja-JP", "工单来源_jp", "工单来源（字典 routine_help_desk_ticket_source；0=门户 1=邮件 2=电话 3=API）"),
            // entity.helpticketheader.ticketsource
            new CultureLineSeedItem("entity.helpticketheader.ticketsource", "zh-CN", "工单来源", "工单来源（字典 routine_help_desk_ticket_source；0=门户 1=邮件 2=电话 3=API）"),
            // entity.helpticketheader.ticketsource
            new CultureLineSeedItem("entity.helpticketheader.ticketsource", "zh-HK", "工单来源_hk", "工单来源（字典 routine_help_desk_ticket_source；0=门户 1=邮件 2=电话 3=API）"),

            // entity.helpticketheader.submitterid
            new CultureLineSeedItem("entity.helpticketheader.submitterid", "en-US", "提交人ID_us", "提交人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketheader.submitterid
            new CultureLineSeedItem("entity.helpticketheader.submitterid", "ja-JP", "提交人ID_jp", "提交人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketheader.submitterid
            new CultureLineSeedItem("entity.helpticketheader.submitterid", "zh-CN", "提交人ID", "提交人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketheader.submitterid
            new CultureLineSeedItem("entity.helpticketheader.submitterid", "zh-HK", "提交人ID_hk", "提交人 ID（选项 TaktUsers/options；DictValue=Id）"),

            // entity.helpticketheader.submittername
            new CultureLineSeedItem("entity.helpticketheader.submittername", "en-US", "提交人姓名_us", "提交人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketheader.submittername
            new CultureLineSeedItem("entity.helpticketheader.submittername", "ja-JP", "提交人姓名_jp", "提交人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketheader.submittername
            new CultureLineSeedItem("entity.helpticketheader.submittername", "zh-CN", "提交人姓名", "提交人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketheader.submittername
            new CultureLineSeedItem("entity.helpticketheader.submittername", "zh-HK", "提交人姓名_hk", "提交人姓名（冗余：按对应 Id 取主数据名称联动）"),

            // entity.helpticketheader.assigneeid
            new CultureLineSeedItem("entity.helpticketheader.assigneeid", "en-US", "处理人ID_us", "处理人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketheader.assigneeid
            new CultureLineSeedItem("entity.helpticketheader.assigneeid", "ja-JP", "处理人ID_jp", "处理人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketheader.assigneeid
            new CultureLineSeedItem("entity.helpticketheader.assigneeid", "zh-CN", "处理人ID", "处理人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.helpticketheader.assigneeid
            new CultureLineSeedItem("entity.helpticketheader.assigneeid", "zh-HK", "处理人ID_hk", "处理人 ID（选项 TaktUsers/options；DictValue=Id）"),

            // entity.helpticketheader.assigneename
            new CultureLineSeedItem("entity.helpticketheader.assigneename", "en-US", "处理人姓名_us", "处理人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketheader.assigneename
            new CultureLineSeedItem("entity.helpticketheader.assigneename", "ja-JP", "处理人姓名_jp", "处理人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketheader.assigneename
            new CultureLineSeedItem("entity.helpticketheader.assigneename", "zh-CN", "处理人姓名", "处理人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketheader.assigneename
            new CultureLineSeedItem("entity.helpticketheader.assigneename", "zh-HK", "处理人姓名_hk", "处理人姓名（冗余：按对应 Id 取主数据名称联动）"),

            // entity.helpticketheader.knowledgeid
            new CultureLineSeedItem("entity.helpticketheader.knowledgeid", "en-US", "关联知识ID_us", "关联知识 ID（选项 TaktKnowledges/options；DictValue=Id）"),
            // entity.helpticketheader.knowledgeid
            new CultureLineSeedItem("entity.helpticketheader.knowledgeid", "ja-JP", "关联知识ID_jp", "关联知识 ID（选项 TaktKnowledges/options；DictValue=Id）"),
            // entity.helpticketheader.knowledgeid
            new CultureLineSeedItem("entity.helpticketheader.knowledgeid", "zh-CN", "关联知识ID", "关联知识 ID（选项 TaktKnowledges/options；DictValue=Id）"),
            // entity.helpticketheader.knowledgeid
            new CultureLineSeedItem("entity.helpticketheader.knowledgeid", "zh-HK", "关联知识ID_hk", "关联知识 ID（选项 TaktKnowledges/options；DictValue=Id）"),

            // entity.helpticketheader.parenthelpticketheaderid
            new CultureLineSeedItem("entity.helpticketheader.parenthelpticketheaderid", "en-US", "父工单ID_us", "父工单 ID（选项 TaktHelpTicketHeaders/options；为空表示顶级工单，DictValue=Id）"),
            // entity.helpticketheader.parenthelpticketheaderid
            new CultureLineSeedItem("entity.helpticketheader.parenthelpticketheaderid", "ja-JP", "父工单ID_jp", "父工单 ID（选项 TaktHelpTicketHeaders/options；为空表示顶级工单，DictValue=Id）"),
            // entity.helpticketheader.parenthelpticketheaderid
            new CultureLineSeedItem("entity.helpticketheader.parenthelpticketheaderid", "zh-CN", "父工单ID", "父工单 ID（选项 TaktHelpTicketHeaders/options；为空表示顶级工单，DictValue=Id）"),
            // entity.helpticketheader.parenthelpticketheaderid
            new CultureLineSeedItem("entity.helpticketheader.parenthelpticketheaderid", "zh-HK", "父工单ID_hk", "父工单 ID（选项 TaktHelpTicketHeaders/options；为空表示顶级工单，DictValue=Id）"),

            // entity.helpticketheader.firstresponseat
            new CultureLineSeedItem("entity.helpticketheader.firstresponseat", "en-US", "首次响应时间_us", "首次响应时间（支持人员首次回复用户的时间，SLA/OLA 时间追踪）"),
            // entity.helpticketheader.firstresponseat
            new CultureLineSeedItem("entity.helpticketheader.firstresponseat", "ja-JP", "首次响应时间_jp", "首次响应时间（支持人员首次回复用户的时间，SLA/OLA 时间追踪）"),
            // entity.helpticketheader.firstresponseat
            new CultureLineSeedItem("entity.helpticketheader.firstresponseat", "zh-CN", "首次响应时间", "首次响应时间（支持人员首次回复用户的时间，SLA/OLA 时间追踪）"),
            // entity.helpticketheader.firstresponseat
            new CultureLineSeedItem("entity.helpticketheader.firstresponseat", "zh-HK", "首次响应时间_hk", "首次响应时间（支持人员首次回复用户的时间，SLA/OLA 时间追踪）"),

            // entity.helpticketheader.firstresponsedueby
            new CultureLineSeedItem("entity.helpticketheader.firstresponsedueby", "en-US", "首次响应期限_us", "首次响应期限（根据 SLA 计算出的首次响应截止时间）"),
            // entity.helpticketheader.firstresponsedueby
            new CultureLineSeedItem("entity.helpticketheader.firstresponsedueby", "ja-JP", "首次响应期限_jp", "首次响应期限（根据 SLA 计算出的首次响应截止时间）"),
            // entity.helpticketheader.firstresponsedueby
            new CultureLineSeedItem("entity.helpticketheader.firstresponsedueby", "zh-CN", "首次响应期限", "首次响应期限（根据 SLA 计算出的首次响应截止时间）"),
            // entity.helpticketheader.firstresponsedueby
            new CultureLineSeedItem("entity.helpticketheader.firstresponsedueby", "zh-HK", "首次响应期限_hk", "首次响应期限（根据 SLA 计算出的首次响应截止时间）"),

            // entity.helpticketheader.resolvedat
            new CultureLineSeedItem("entity.helpticketheader.resolvedat", "en-US", "解决时间_us", "解决时间（问题被标记为已解决的时间）"),
            // entity.helpticketheader.resolvedat
            new CultureLineSeedItem("entity.helpticketheader.resolvedat", "ja-JP", "解决时间_jp", "解决时间（问题被标记为已解决的时间）"),
            // entity.helpticketheader.resolvedat
            new CultureLineSeedItem("entity.helpticketheader.resolvedat", "zh-CN", "解决时间", "解决时间（问题被标记为已解决的时间）"),
            // entity.helpticketheader.resolvedat
            new CultureLineSeedItem("entity.helpticketheader.resolvedat", "zh-HK", "解决时间_hk", "解决时间（问题被标记为已解决的时间）"),

            // entity.helpticketheader.resolutiondueby
            new CultureLineSeedItem("entity.helpticketheader.resolutiondueby", "en-US", "解决期限_us", "解决期限（根据 SLA 计算出的解决截止时间）"),
            // entity.helpticketheader.resolutiondueby
            new CultureLineSeedItem("entity.helpticketheader.resolutiondueby", "ja-JP", "解决期限_jp", "解决期限（根据 SLA 计算出的解决截止时间）"),
            // entity.helpticketheader.resolutiondueby
            new CultureLineSeedItem("entity.helpticketheader.resolutiondueby", "zh-CN", "解决期限", "解决期限（根据 SLA 计算出的解决截止时间）"),
            // entity.helpticketheader.resolutiondueby
            new CultureLineSeedItem("entity.helpticketheader.resolutiondueby", "zh-HK", "解决期限_hk", "解决期限（根据 SLA 计算出的解决截止时间）"),

            // entity.helpticketheader.closedat
            new CultureLineSeedItem("entity.helpticketheader.closedat", "en-US", "关闭时间_us", "关闭时间（工单最终关闭的时间）"),
            // entity.helpticketheader.closedat
            new CultureLineSeedItem("entity.helpticketheader.closedat", "ja-JP", "关闭时间_jp", "关闭时间（工单最终关闭的时间）"),
            // entity.helpticketheader.closedat
            new CultureLineSeedItem("entity.helpticketheader.closedat", "zh-CN", "关闭时间", "关闭时间（工单最终关闭的时间）"),
            // entity.helpticketheader.closedat
            new CultureLineSeedItem("entity.helpticketheader.closedat", "zh-HK", "关闭时间_hk", "关闭时间（工单最终关闭的时间）"),

            // entity.helpticketheader.equipmentid
            new CultureLineSeedItem("entity.helpticketheader.equipmentid", "en-US", "设备ID_us", "设备 ID（选项 TaktEquipments/options；DictValue=Id）"),
            // entity.helpticketheader.equipmentid
            new CultureLineSeedItem("entity.helpticketheader.equipmentid", "ja-JP", "设备ID_jp", "设备 ID（选项 TaktEquipments/options；DictValue=Id）"),
            // entity.helpticketheader.equipmentid
            new CultureLineSeedItem("entity.helpticketheader.equipmentid", "zh-CN", "设备ID", "设备 ID（选项 TaktEquipments/options；DictValue=Id）"),
            // entity.helpticketheader.equipmentid
            new CultureLineSeedItem("entity.helpticketheader.equipmentid", "zh-HK", "设备ID_hk", "设备 ID（选项 TaktEquipments/options；DictValue=Id）"),

            // entity.helpticketheader.equipcode
            new CultureLineSeedItem("entity.helpticketheader.equipcode", "en-US", "设备编码_us", "设备编码（冗余字段，便于查询；与 TaktEquipment.EquipCode 一致）"),
            // entity.helpticketheader.equipcode
            new CultureLineSeedItem("entity.helpticketheader.equipcode", "ja-JP", "设备编码_jp", "设备编码（冗余字段，便于查询；与 TaktEquipment.EquipCode 一致）"),
            // entity.helpticketheader.equipcode
            new CultureLineSeedItem("entity.helpticketheader.equipcode", "zh-CN", "设备编码", "设备编码（冗余字段，便于查询；与 TaktEquipment.EquipCode 一致）"),
            // entity.helpticketheader.equipcode
            new CultureLineSeedItem("entity.helpticketheader.equipcode", "zh-HK", "设备编码_hk", "设备编码（冗余字段，便于查询；与 TaktEquipment.EquipCode 一致）"),

            // entity.helpticketheader.flowinstanceid
            new CultureLineSeedItem("entity.helpticketheader.flowinstanceid", "en-US", "流程实例ID_us", "流程实例 ID（选项 TaktFlowInstances/options；DictValue=Id；BusinessType=HelpTicketHeader、BusinessKey=本表 Id）"),
            // entity.helpticketheader.flowinstanceid
            new CultureLineSeedItem("entity.helpticketheader.flowinstanceid", "ja-JP", "流程实例ID_jp", "流程实例 ID（选项 TaktFlowInstances/options；DictValue=Id；BusinessType=HelpTicketHeader、BusinessKey=本表 Id）"),
            // entity.helpticketheader.flowinstanceid
            new CultureLineSeedItem("entity.helpticketheader.flowinstanceid", "zh-CN", "流程实例ID", "流程实例 ID（选项 TaktFlowInstances/options；DictValue=Id；BusinessType=HelpTicketHeader、BusinessKey=本表 Id）"),
            // entity.helpticketheader.flowinstanceid
            new CultureLineSeedItem("entity.helpticketheader.flowinstanceid", "zh-HK", "流程实例ID_hk", "流程实例 ID（选项 TaktFlowInstances/options；DictValue=Id；BusinessType=HelpTicketHeader、BusinessKey=本表 Id）"),

            // entity.helpticketheader.applicantdeptid
            new CultureLineSeedItem("entity.helpticketheader.applicantdeptid", "en-US", "申请部门ID_us", "申请部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.helpticketheader.applicantdeptid
            new CultureLineSeedItem("entity.helpticketheader.applicantdeptid", "ja-JP", "申请部门ID_jp", "申请部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.helpticketheader.applicantdeptid
            new CultureLineSeedItem("entity.helpticketheader.applicantdeptid", "zh-CN", "申请部门ID", "申请部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.helpticketheader.applicantdeptid
            new CultureLineSeedItem("entity.helpticketheader.applicantdeptid", "zh-HK", "申请部门ID_hk", "申请部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.helpticketheader.applicantdeptname
            new CultureLineSeedItem("entity.helpticketheader.applicantdeptname", "en-US", "申请部门名称_us", "申请部门名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketheader.applicantdeptname
            new CultureLineSeedItem("entity.helpticketheader.applicantdeptname", "ja-JP", "申请部门名称_jp", "申请部门名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketheader.applicantdeptname
            new CultureLineSeedItem("entity.helpticketheader.applicantdeptname", "zh-CN", "申请部门名称", "申请部门名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.helpticketheader.applicantdeptname
            new CultureLineSeedItem("entity.helpticketheader.applicantdeptname", "zh-HK", "申请部门名称_hk", "申请部门名称（冗余：按对应 Id 取主数据名称联动）"),

            // entity.helpticketheader.applicantby
            new CultureLineSeedItem("entity.helpticketheader.applicantby", "en-US", "申请人ID_us", "申请人 ID（选项 TaktUsers/options；代理人代提时填被代理人，DictValue=Id）"),
            // entity.helpticketheader.applicantby
            new CultureLineSeedItem("entity.helpticketheader.applicantby", "ja-JP", "申请人ID_jp", "申请人 ID（选项 TaktUsers/options；代理人代提时填被代理人，DictValue=Id）"),
            // entity.helpticketheader.applicantby
            new CultureLineSeedItem("entity.helpticketheader.applicantby", "zh-CN", "申请人ID", "申请人 ID（选项 TaktUsers/options；代理人代提时填被代理人，DictValue=Id）"),
            // entity.helpticketheader.applicantby
            new CultureLineSeedItem("entity.helpticketheader.applicantby", "zh-HK", "申请人ID_hk", "申请人 ID（选项 TaktUsers/options；代理人代提时填被代理人，DictValue=Id）"),

            // entity.helpticketheader.applicantname
            new CultureLineSeedItem("entity.helpticketheader.applicantname", "en-US", "申请人名称_us", "申请人名称（冗余：按 ApplicantBy 取 TaktUser.UserName 联动）"),
            // entity.helpticketheader.applicantname
            new CultureLineSeedItem("entity.helpticketheader.applicantname", "ja-JP", "申请人名称_jp", "申请人名称（冗余：按 ApplicantBy 取 TaktUser.UserName 联动）"),
            // entity.helpticketheader.applicantname
            new CultureLineSeedItem("entity.helpticketheader.applicantname", "zh-CN", "申请人名称", "申请人名称（冗余：按 ApplicantBy 取 TaktUser.UserName 联动）"),
            // entity.helpticketheader.applicantname
            new CultureLineSeedItem("entity.helpticketheader.applicantname", "zh-HK", "申请人名称_hk", "申请人名称（冗余：按 ApplicantBy 取 TaktUser.UserName 联动）"),

            // entity.helpticketheader.ticketstatus
            new CultureLineSeedItem("entity.helpticketheader.ticketstatus", "en-US", "工单状态_us", "工单状态（字典 sys_ticket_status；0=新建 1=已分配 2=处理中 3=待确认 4=已完成 5=已关闭 6=已取消 7=重新打开）"),
            // entity.helpticketheader.ticketstatus
            new CultureLineSeedItem("entity.helpticketheader.ticketstatus", "ja-JP", "工单状态_jp", "工单状态（字典 sys_ticket_status；0=新建 1=已分配 2=处理中 3=待确认 4=已完成 5=已关闭 6=已取消 7=重新打开）"),
            // entity.helpticketheader.ticketstatus
            new CultureLineSeedItem("entity.helpticketheader.ticketstatus", "zh-CN", "工单状态", "工单状态（字典 sys_ticket_status；0=新建 1=已分配 2=处理中 3=待确认 4=已完成 5=已关闭 6=已取消 7=重新打开）"),
            // entity.helpticketheader.ticketstatus
            new CultureLineSeedItem("entity.helpticketheader.ticketstatus", "zh-HK", "工单状态_hk", "工单状态（字典 sys_ticket_status；0=新建 1=已分配 2=处理中 3=待确认 4=已完成 5=已关闭 6=已取消 7=重新打开）"),

            // entity.helpticketheader.childhelpticketheaders
            new CultureLineSeedItem("entity.helpticketheader.childhelpticketheaders", "en-US", "子工单列表_us", "子工单列表（父工单时有效；外键：本表 Id = 子工单 ParentHelpTicketHeaderId）"),
            // entity.helpticketheader.childhelpticketheaders
            new CultureLineSeedItem("entity.helpticketheader.childhelpticketheaders", "ja-JP", "子工单列表_jp", "子工单列表（父工单时有效；外键：本表 Id = 子工单 ParentHelpTicketHeaderId）"),
            // entity.helpticketheader.childhelpticketheaders
            new CultureLineSeedItem("entity.helpticketheader.childhelpticketheaders", "zh-CN", "子工单列表", "子工单列表（父工单时有效；外键：本表 Id = 子工单 ParentHelpTicketHeaderId）"),
            // entity.helpticketheader.childhelpticketheaders
            new CultureLineSeedItem("entity.helpticketheader.childhelpticketheaders", "zh-HK", "子工单列表_hk", "子工单列表（父工单时有效；外键：本表 Id = 子工单 ParentHelpTicketHeaderId）"),

            // entity.helpticketheader.replies
            new CultureLineSeedItem("entity.helpticketheader.replies", "en-US", "工单回复列表_us", "工单回复列表（主子表关系）"),
            // entity.helpticketheader.replies
            new CultureLineSeedItem("entity.helpticketheader.replies", "ja-JP", "工单回复列表_jp", "工单回复列表（主子表关系）"),
            // entity.helpticketheader.replies
            new CultureLineSeedItem("entity.helpticketheader.replies", "zh-CN", "工单回复列表", "工单回复列表（主子表关系）"),
            // entity.helpticketheader.replies
            new CultureLineSeedItem("entity.helpticketheader.replies", "zh-HK", "工单回复列表_hk", "工单回复列表（主子表关系）"),

            // entity.helpticketheader.evaluation
            new CultureLineSeedItem("entity.helpticketheader.evaluation", "en-US", "服务评价_us", "服务评价（工单关闭后的评价，一对一）"),
            // entity.helpticketheader.evaluation
            new CultureLineSeedItem("entity.helpticketheader.evaluation", "ja-JP", "服务评价_jp", "服务评价（工单关闭后的评价，一对一）"),
            // entity.helpticketheader.evaluation
            new CultureLineSeedItem("entity.helpticketheader.evaluation", "zh-CN", "服务评价", "服务评价（工单关闭后的评价，一对一）"),
            // entity.helpticketheader.evaluation
            new CultureLineSeedItem("entity.helpticketheader.evaluation", "zh-HK", "服务评价_hk", "服务评价（工单关闭后的评价，一对一）"),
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
        cultureLine.ResourceGroup = "HelpDesk";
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
