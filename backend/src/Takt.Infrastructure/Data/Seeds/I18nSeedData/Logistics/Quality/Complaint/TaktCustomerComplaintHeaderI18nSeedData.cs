// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Complaint
// 文件名称：TaktCustomerComplaintHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktCustomerComplaintHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Quality.Complaint;

/// <summary>
/// TaktCustomerComplaintHeader 实体国际化翻译种子（键前缀 entity.customercomplaintheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktCustomerComplaintHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktCustomerComplaintHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 customercomplaintheader 实体翻译...", tenantCode);

        foreach (var item in GetCustomerComplaintHeaderTranslations())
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

        TaktLogger.Information("TaktCustomerComplaintHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktCustomerComplaintHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.customercomplaintheader._self / entity.customercomplaintheader.{{field}}；ResourceGroup=Complaint；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetCustomerComplaintHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.customercomplaintheader._self
            new CultureLineSeedItem("entity.customercomplaintheader._self", "en-US", "Customer Complaint Header Information_us", "实体名称"),
            // entity.customercomplaintheader._self
            new CultureLineSeedItem("entity.customercomplaintheader._self", "ja-JP", "客诉主表信息_jp", "实体名称"),
            // entity.customercomplaintheader._self
            new CultureLineSeedItem("entity.customercomplaintheader._self", "zh-CN", "客诉主表信息", "实体名称"),
            // entity.customercomplaintheader._self
            new CultureLineSeedItem("entity.customercomplaintheader._self", "zh-HK", "客诉主表信息_hk", "实体名称"),

            // entity.customercomplaintheader.customercomplaintcode
            new CultureLineSeedItem("entity.customercomplaintheader.customercomplaintcode", "en-US", "客诉单号_us", "客诉单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 客诉单号规则生成并展示，非手输；单据类型菜单：客诉登记）"),
            // entity.customercomplaintheader.customercomplaintcode
            new CultureLineSeedItem("entity.customercomplaintheader.customercomplaintcode", "ja-JP", "客诉单号_jp", "客诉单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 客诉单号规则生成并展示，非手输；单据类型菜单：客诉登记）"),
            // entity.customercomplaintheader.customercomplaintcode
            new CultureLineSeedItem("entity.customercomplaintheader.customercomplaintcode", "zh-CN", "客诉单号", "客诉单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 客诉单号规则生成并展示，非手输；单据类型菜单：客诉登记）"),
            // entity.customercomplaintheader.customercomplaintcode
            new CultureLineSeedItem("entity.customercomplaintheader.customercomplaintcode", "zh-HK", "客诉单号_hk", "客诉单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 客诉单号规则生成并展示，非手输；单据类型菜单：客诉登记）"),

            // entity.customercomplaintheader.customercode
            new CultureLineSeedItem("entity.customercomplaintheader.customercode", "en-US", "客户编码_us", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.customercomplaintheader.customercode
            new CultureLineSeedItem("entity.customercomplaintheader.customercode", "ja-JP", "客户编码_jp", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.customercomplaintheader.customercode
            new CultureLineSeedItem("entity.customercomplaintheader.customercode", "zh-CN", "客户编码", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),
            // entity.customercomplaintheader.customercode
            new CultureLineSeedItem("entity.customercomplaintheader.customercode", "zh-HK", "客户编码_hk", "客户编码（选项 TaktCustomers/options；DictValue=CustomerCode）"),

            // entity.customercomplaintheader.customername1
            new CultureLineSeedItem("entity.customercomplaintheader.customername1", "en-US", "客户名称1_us", "客户名称1（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）"),
            // entity.customercomplaintheader.customername1
            new CultureLineSeedItem("entity.customercomplaintheader.customername1", "ja-JP", "客户名称1_jp", "客户名称1（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）"),
            // entity.customercomplaintheader.customername1
            new CultureLineSeedItem("entity.customercomplaintheader.customername1", "zh-CN", "客户名称1", "客户名称1（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）"),
            // entity.customercomplaintheader.customername1
            new CultureLineSeedItem("entity.customercomplaintheader.customername1", "zh-HK", "客户名称1_hk", "客户名称1（冗余：按 CustomerCode 取 TaktCustomer.CustomerName1 联动）"),

            // entity.customercomplaintheader.complaintdate
            new CultureLineSeedItem("entity.customercomplaintheader.complaintdate", "en-US", "投诉日期_us", "投诉日期"),
            // entity.customercomplaintheader.complaintdate
            new CultureLineSeedItem("entity.customercomplaintheader.complaintdate", "ja-JP", "投诉日期_jp", "投诉日期"),
            // entity.customercomplaintheader.complaintdate
            new CultureLineSeedItem("entity.customercomplaintheader.complaintdate", "zh-CN", "投诉日期", "投诉日期"),
            // entity.customercomplaintheader.complaintdate
            new CultureLineSeedItem("entity.customercomplaintheader.complaintdate", "zh-HK", "投诉日期_hk", "投诉日期"),

            // entity.customercomplaintheader.complaintmethod
            new CultureLineSeedItem("entity.customercomplaintheader.complaintmethod", "en-US", "投诉方式_us", "投诉方式（字典 logistics_quality_complaint_method；0=电话，1=邮件，2=传真，3=现场，4=其他）"),
            // entity.customercomplaintheader.complaintmethod
            new CultureLineSeedItem("entity.customercomplaintheader.complaintmethod", "ja-JP", "投诉方式_jp", "投诉方式（字典 logistics_quality_complaint_method；0=电话，1=邮件，2=传真，3=现场，4=其他）"),
            // entity.customercomplaintheader.complaintmethod
            new CultureLineSeedItem("entity.customercomplaintheader.complaintmethod", "zh-CN", "投诉方式", "投诉方式（字典 logistics_quality_complaint_method；0=电话，1=邮件，2=传真，3=现场，4=其他）"),
            // entity.customercomplaintheader.complaintmethod
            new CultureLineSeedItem("entity.customercomplaintheader.complaintmethod", "zh-HK", "投诉方式_hk", "投诉方式（字典 logistics_quality_complaint_method；0=电话，1=邮件，2=传真，3=现场，4=其他）"),

            // entity.customercomplaintheader.complainttype
            new CultureLineSeedItem("entity.customercomplaintheader.complainttype", "en-US", "投诉类型_us", "投诉类型（字典 logistics_quality_complaint_type）"),
            // entity.customercomplaintheader.complainttype
            new CultureLineSeedItem("entity.customercomplaintheader.complainttype", "ja-JP", "投诉类型_jp", "投诉类型（字典 logistics_quality_complaint_type）"),
            // entity.customercomplaintheader.complainttype
            new CultureLineSeedItem("entity.customercomplaintheader.complainttype", "zh-CN", "投诉类型", "投诉类型（字典 logistics_quality_complaint_type）"),
            // entity.customercomplaintheader.complainttype
            new CultureLineSeedItem("entity.customercomplaintheader.complainttype", "zh-HK", "投诉类型_hk", "投诉类型（字典 logistics_quality_complaint_type）"),

            // entity.customercomplaintheader.complaintlevel
            new CultureLineSeedItem("entity.customercomplaintheader.complaintlevel", "en-US", "投诉等级_us", "投诉等级（字典 logistics_quality_complaint_level）"),
            // entity.customercomplaintheader.complaintlevel
            new CultureLineSeedItem("entity.customercomplaintheader.complaintlevel", "ja-JP", "投诉等级_jp", "投诉等级（字典 logistics_quality_complaint_level）"),
            // entity.customercomplaintheader.complaintlevel
            new CultureLineSeedItem("entity.customercomplaintheader.complaintlevel", "zh-CN", "投诉等级", "投诉等级（字典 logistics_quality_complaint_level）"),
            // entity.customercomplaintheader.complaintlevel
            new CultureLineSeedItem("entity.customercomplaintheader.complaintlevel", "zh-HK", "投诉等级_hk", "投诉等级（字典 logistics_quality_complaint_level）"),

            // entity.customercomplaintheader.responsibledeptid
            new CultureLineSeedItem("entity.customercomplaintheader.responsibledeptid", "en-US", "责任部门ID_us", "责任部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.customercomplaintheader.responsibledeptid
            new CultureLineSeedItem("entity.customercomplaintheader.responsibledeptid", "ja-JP", "责任部门ID_jp", "责任部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.customercomplaintheader.responsibledeptid
            new CultureLineSeedItem("entity.customercomplaintheader.responsibledeptid", "zh-CN", "责任部门ID", "责任部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.customercomplaintheader.responsibledeptid
            new CultureLineSeedItem("entity.customercomplaintheader.responsibledeptid", "zh-HK", "责任部门ID_hk", "责任部门（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.customercomplaintheader.responsibledeptname
            new CultureLineSeedItem("entity.customercomplaintheader.responsibledeptname", "en-US", "责任部门名称_us", "责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.customercomplaintheader.responsibledeptname
            new CultureLineSeedItem("entity.customercomplaintheader.responsibledeptname", "ja-JP", "责任部门名称_jp", "责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.customercomplaintheader.responsibledeptname
            new CultureLineSeedItem("entity.customercomplaintheader.responsibledeptname", "zh-CN", "责任部门名称", "责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）"),
            // entity.customercomplaintheader.responsibledeptname
            new CultureLineSeedItem("entity.customercomplaintheader.responsibledeptname", "zh-HK", "责任部门名称_hk", "责任部门名称（冗余：按 ResponsibleDeptId 取 TaktDept.DeptName1 联动）"),

            // entity.customercomplaintheader.responsiblegroupcode
            new CultureLineSeedItem("entity.customercomplaintheader.responsiblegroupcode", "en-US", "责任组编码_us", "责任组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=1；DictValue=ComplaintGroupCode）"),
            // entity.customercomplaintheader.responsiblegroupcode
            new CultureLineSeedItem("entity.customercomplaintheader.responsiblegroupcode", "ja-JP", "责任组编码_jp", "责任组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=1；DictValue=ComplaintGroupCode）"),
            // entity.customercomplaintheader.responsiblegroupcode
            new CultureLineSeedItem("entity.customercomplaintheader.responsiblegroupcode", "zh-CN", "责任组编码", "责任组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=1；DictValue=ComplaintGroupCode）"),
            // entity.customercomplaintheader.responsiblegroupcode
            new CultureLineSeedItem("entity.customercomplaintheader.responsiblegroupcode", "zh-HK", "责任组编码_hk", "责任组编码（选项 TaktComplaintGroups/options?complaintGroupCategory=1；DictValue=ComplaintGroupCode）"),

            // entity.customercomplaintheader.responsiblegroupname
            new CultureLineSeedItem("entity.customercomplaintheader.responsiblegroupname", "en-US", "责任组名称_us", "责任组名称（冗余：按 ResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customercomplaintheader.responsiblegroupname
            new CultureLineSeedItem("entity.customercomplaintheader.responsiblegroupname", "ja-JP", "责任组名称_jp", "责任组名称（冗余：按 ResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customercomplaintheader.responsiblegroupname
            new CultureLineSeedItem("entity.customercomplaintheader.responsiblegroupname", "zh-CN", "责任组名称", "责任组名称（冗余：按 ResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),
            // entity.customercomplaintheader.responsiblegroupname
            new CultureLineSeedItem("entity.customercomplaintheader.responsiblegroupname", "zh-HK", "责任组名称_hk", "责任组名称（冗余：按 ResponsibleGroupCode 取 TaktComplaintGroups.ComplaintGroupName 联动）"),

            // entity.customercomplaintheader.requiredreplydate
            new CultureLineSeedItem("entity.customercomplaintheader.requiredreplydate", "en-US", "要求回复日期_us", "要求回复日期"),
            // entity.customercomplaintheader.requiredreplydate
            new CultureLineSeedItem("entity.customercomplaintheader.requiredreplydate", "ja-JP", "要求回复日期_jp", "要求回复日期"),
            // entity.customercomplaintheader.requiredreplydate
            new CultureLineSeedItem("entity.customercomplaintheader.requiredreplydate", "zh-CN", "要求回复日期", "要求回复日期"),
            // entity.customercomplaintheader.requiredreplydate
            new CultureLineSeedItem("entity.customercomplaintheader.requiredreplydate", "zh-HK", "要求回复日期_hk", "要求回复日期"),

            // entity.customercomplaintheader.actualreplydate
            new CultureLineSeedItem("entity.customercomplaintheader.actualreplydate", "en-US", "实际回复日期_us", "实际回复日期"),
            // entity.customercomplaintheader.actualreplydate
            new CultureLineSeedItem("entity.customercomplaintheader.actualreplydate", "ja-JP", "实际回复日期_jp", "实际回复日期"),
            // entity.customercomplaintheader.actualreplydate
            new CultureLineSeedItem("entity.customercomplaintheader.actualreplydate", "zh-CN", "实际回复日期", "实际回复日期"),
            // entity.customercomplaintheader.actualreplydate
            new CultureLineSeedItem("entity.customercomplaintheader.actualreplydate", "zh-HK", "实际回复日期_hk", "实际回复日期"),

            // entity.customercomplaintheader.complaintdescription
            new CultureLineSeedItem("entity.customercomplaintheader.complaintdescription", "en-US", "客诉描述_us", "客诉描述"),
            // entity.customercomplaintheader.complaintdescription
            new CultureLineSeedItem("entity.customercomplaintheader.complaintdescription", "ja-JP", "客诉描述_jp", "客诉描述"),
            // entity.customercomplaintheader.complaintdescription
            new CultureLineSeedItem("entity.customercomplaintheader.complaintdescription", "zh-CN", "客诉描述", "客诉描述"),
            // entity.customercomplaintheader.complaintdescription
            new CultureLineSeedItem("entity.customercomplaintheader.complaintdescription", "zh-HK", "客诉描述_hk", "客诉描述"),

            // entity.customercomplaintheader.handlingresult
            new CultureLineSeedItem("entity.customercomplaintheader.handlingresult", "en-US", "处理结果_us", "处理结果/回复内容"),
            // entity.customercomplaintheader.handlingresult
            new CultureLineSeedItem("entity.customercomplaintheader.handlingresult", "ja-JP", "处理结果_jp", "处理结果/回复内容"),
            // entity.customercomplaintheader.handlingresult
            new CultureLineSeedItem("entity.customercomplaintheader.handlingresult", "zh-CN", "处理结果", "处理结果/回复内容"),
            // entity.customercomplaintheader.handlingresult
            new CultureLineSeedItem("entity.customercomplaintheader.handlingresult", "zh-HK", "处理结果_hk", "处理结果/回复内容"),

            // entity.customercomplaintheader.customersatisfaction
            new CultureLineSeedItem("entity.customercomplaintheader.customersatisfaction", "en-US", "客户满意度_us", "客户满意度（字典 logistics_quality_customer_satisfaction）"),
            // entity.customercomplaintheader.customersatisfaction
            new CultureLineSeedItem("entity.customercomplaintheader.customersatisfaction", "ja-JP", "客户满意度_jp", "客户满意度（字典 logistics_quality_customer_satisfaction）"),
            // entity.customercomplaintheader.customersatisfaction
            new CultureLineSeedItem("entity.customercomplaintheader.customersatisfaction", "zh-CN", "客户满意度", "客户满意度（字典 logistics_quality_customer_satisfaction）"),
            // entity.customercomplaintheader.customersatisfaction
            new CultureLineSeedItem("entity.customercomplaintheader.customersatisfaction", "zh-HK", "客户满意度_hk", "客户满意度（字典 logistics_quality_customer_satisfaction）"),

            // entity.customercomplaintheader.attachments
            new CultureLineSeedItem("entity.customercomplaintheader.attachments", "en-US", "附件JSON_us", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),
            // entity.customercomplaintheader.attachments
            new CultureLineSeedItem("entity.customercomplaintheader.attachments", "ja-JP", "附件JSON_jp", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),
            // entity.customercomplaintheader.attachments
            new CultureLineSeedItem("entity.customercomplaintheader.attachments", "zh-CN", "附件JSON", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),
            // entity.customercomplaintheader.attachments
            new CultureLineSeedItem("entity.customercomplaintheader.attachments", "zh-HK", "附件JSON_hk", "附件 （JSON列表形式，由TaktFile 统一上传到服务器）"),

            // entity.customercomplaintheader.sortorder
            new CultureLineSeedItem("entity.customercomplaintheader.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前）"),
            // entity.customercomplaintheader.sortorder
            new CultureLineSeedItem("entity.customercomplaintheader.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前）"),
            // entity.customercomplaintheader.sortorder
            new CultureLineSeedItem("entity.customercomplaintheader.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前）"),
            // entity.customercomplaintheader.sortorder
            new CultureLineSeedItem("entity.customercomplaintheader.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前）"),

            // entity.customercomplaintheader.complaintstatus
            new CultureLineSeedItem("entity.customercomplaintheader.complaintstatus", "en-US", "客诉状态_us", "客诉状态（字典 logistics_quality_complaint_status）"),
            // entity.customercomplaintheader.complaintstatus
            new CultureLineSeedItem("entity.customercomplaintheader.complaintstatus", "ja-JP", "客诉状态_jp", "客诉状态（字典 logistics_quality_complaint_status）"),
            // entity.customercomplaintheader.complaintstatus
            new CultureLineSeedItem("entity.customercomplaintheader.complaintstatus", "zh-CN", "客诉状态", "客诉状态（字典 logistics_quality_complaint_status）"),
            // entity.customercomplaintheader.complaintstatus
            new CultureLineSeedItem("entity.customercomplaintheader.complaintstatus", "zh-HK", "客诉状态_hk", "客诉状态（字典 logistics_quality_complaint_status）"),

            // entity.customercomplaintheader.lines
            new CultureLineSeedItem("entity.customercomplaintheader.lines", "en-US", "客诉明细列表_us", "客诉明细列表（主子表关系）"),
            // entity.customercomplaintheader.lines
            new CultureLineSeedItem("entity.customercomplaintheader.lines", "ja-JP", "客诉明细列表_jp", "客诉明细列表（主子表关系）"),
            // entity.customercomplaintheader.lines
            new CultureLineSeedItem("entity.customercomplaintheader.lines", "zh-CN", "客诉明细列表", "客诉明细列表（主子表关系）"),
            // entity.customercomplaintheader.lines
            new CultureLineSeedItem("entity.customercomplaintheader.lines", "zh-HK", "客诉明细列表_hk", "客诉明细列表（主子表关系）"),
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
        cultureLine.ResourceGroup = "Complaint";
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
