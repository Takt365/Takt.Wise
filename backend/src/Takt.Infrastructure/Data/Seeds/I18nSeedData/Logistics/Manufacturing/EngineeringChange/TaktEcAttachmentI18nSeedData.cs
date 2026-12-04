// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Manufacturing.EngineeringChange
// 文件名称：TaktEcAttachmentI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktEcAttachment 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktEcAttachment 实体国际化翻译种子（键前缀 entity.ecattachment.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEcAttachmentI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEcAttachment 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 ecattachment 实体翻译...", tenantCode);

        foreach (var item in GetEcAttachmentTranslations())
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

        TaktLogger.Information("TaktEcAttachment 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEcAttachment 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.ecattachment._self / entity.ecattachment.{{field}}；ResourceGroup=EngineeringChange；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEcAttachmentTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.ecattachment._self
            new CultureLineSeedItem("entity.ecattachment._self", "en-US", "Ec Attachment Information_us", "实体名称"),
            // entity.ecattachment._self
            new CultureLineSeedItem("entity.ecattachment._self", "ja-JP", "设变附件信息_jp", "实体名称"),
            // entity.ecattachment._self
            new CultureLineSeedItem("entity.ecattachment._self", "zh-CN", "设变附件信息", "实体名称"),
            // entity.ecattachment._self
            new CultureLineSeedItem("entity.ecattachment._self", "zh-HK", "设变附件信息_hk", "实体名称"),

            // entity.ecattachment.eccode
            new CultureLineSeedItem("entity.ecattachment.eccode", "en-US", "设变单号_us", "设变单号（冗余字段,便于查询）"),
            // entity.ecattachment.eccode
            new CultureLineSeedItem("entity.ecattachment.eccode", "ja-JP", "设变单号_jp", "设变单号（冗余字段,便于查询）"),
            // entity.ecattachment.eccode
            new CultureLineSeedItem("entity.ecattachment.eccode", "zh-CN", "设变单号", "设变单号（冗余字段,便于查询）"),
            // entity.ecattachment.eccode
            new CultureLineSeedItem("entity.ecattachment.eccode", "zh-HK", "设变单号_hk", "设变单号（冗余字段,便于查询）"),

            // entity.ecattachment.linenumber
            new CultureLineSeedItem("entity.ecattachment.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10；与租户、EcTeId、DocCode 组成唯一键）"),
            // entity.ecattachment.linenumber
            new CultureLineSeedItem("entity.ecattachment.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10；与租户、EcTeId、DocCode 组成唯一键）"),
            // entity.ecattachment.linenumber
            new CultureLineSeedItem("entity.ecattachment.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10；与租户、EcTeId、DocCode 组成唯一键）"),
            // entity.ecattachment.linenumber
            new CultureLineSeedItem("entity.ecattachment.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10；与租户、EcTeId、DocCode 组成唯一键）"),

            // entity.ecattachment.attachmenttype
            new CultureLineSeedItem("entity.ecattachment.attachmenttype", "en-US", "文件类别_us", "文件类别（字典 logistics_manufacturing_ec_attachment_type；TL=联络，EPP=EPP，FPP=FPP，EL=外部联络，TCJ=TCJ，源PDF=源PDF，EC=EC）"),
            // entity.ecattachment.attachmenttype
            new CultureLineSeedItem("entity.ecattachment.attachmenttype", "ja-JP", "文件类别_jp", "文件类别（字典 logistics_manufacturing_ec_attachment_type；TL=联络，EPP=EPP，FPP=FPP，EL=外部联络，TCJ=TCJ，源PDF=源PDF，EC=EC）"),
            // entity.ecattachment.attachmenttype
            new CultureLineSeedItem("entity.ecattachment.attachmenttype", "zh-CN", "文件类别", "文件类别（字典 logistics_manufacturing_ec_attachment_type；TL=联络，EPP=EPP，FPP=FPP，EL=外部联络，TCJ=TCJ，源PDF=源PDF，EC=EC）"),
            // entity.ecattachment.attachmenttype
            new CultureLineSeedItem("entity.ecattachment.attachmenttype", "zh-HK", "文件类别_hk", "文件类别（字典 logistics_manufacturing_ec_attachment_type；TL=联络，EPP=EPP，FPP=FPP，EL=外部联络，TCJ=TCJ，源PDF=源PDF，EC=EC）"),

            // entity.ecattachment.doccode
            new CultureLineSeedItem("entity.ecattachment.doccode", "en-US", "文件编码_us", "文件编码（按 AttachmentType：EC=与设变单号一致；EPP/FPP=P-四位数字；TL=DTS-四位数字；TCJ/EL=四位-四位数字；与租户、EcTeId、LineNumber 组成唯一键；前端表单选择编码规则后自动通过 TaktNumbering 文件编码规则生成并展示，非手输；单据类型菜单：设变附件）"),
            // entity.ecattachment.doccode
            new CultureLineSeedItem("entity.ecattachment.doccode", "ja-JP", "文件编码_jp", "文件编码（按 AttachmentType：EC=与设变单号一致；EPP/FPP=P-四位数字；TL=DTS-四位数字；TCJ/EL=四位-四位数字；与租户、EcTeId、LineNumber 组成唯一键；前端表单选择编码规则后自动通过 TaktNumbering 文件编码规则生成并展示，非手输；单据类型菜单：设变附件）"),
            // entity.ecattachment.doccode
            new CultureLineSeedItem("entity.ecattachment.doccode", "zh-CN", "文件编码", "文件编码（按 AttachmentType：EC=与设变单号一致；EPP/FPP=P-四位数字；TL=DTS-四位数字；TCJ/EL=四位-四位数字；与租户、EcTeId、LineNumber 组成唯一键；前端表单选择编码规则后自动通过 TaktNumbering 文件编码规则生成并展示，非手输；单据类型菜单：设变附件）"),
            // entity.ecattachment.doccode
            new CultureLineSeedItem("entity.ecattachment.doccode", "zh-HK", "文件编码_hk", "文件编码（按 AttachmentType：EC=与设变单号一致；EPP/FPP=P-四位数字；TL=DTS-四位数字；TCJ/EL=四位-四位数字；与租户、EcTeId、LineNumber 组成唯一键；前端表单选择编码规则后自动通过 TaktNumbering 文件编码规则生成并展示，非手输；单据类型菜单：设变附件）"),

            // entity.ecattachment.filename
            new CultureLineSeedItem("entity.ecattachment.filename", "en-US", "文件名称_us", "文件名称（上传后强制等于文件编码 DocCode + 原扩展名，与源文件名无关；含扩展名故 Length=200）"),
            // entity.ecattachment.filename
            new CultureLineSeedItem("entity.ecattachment.filename", "ja-JP", "文件名称_jp", "文件名称（上传后强制等于文件编码 DocCode + 原扩展名，与源文件名无关；含扩展名故 Length=200）"),
            // entity.ecattachment.filename
            new CultureLineSeedItem("entity.ecattachment.filename", "zh-CN", "文件名称", "文件名称（上传后强制等于文件编码 DocCode + 原扩展名，与源文件名无关；含扩展名故 Length=200）"),
            // entity.ecattachment.filename
            new CultureLineSeedItem("entity.ecattachment.filename", "zh-HK", "文件名称_hk", "文件名称（上传后强制等于文件编码 DocCode + 原扩展名，与源文件名无关；含扩展名故 Length=200）"),

            // entity.ecattachment.accessurl
            new CultureLineSeedItem("entity.ecattachment.accessurl", "en-US", "访问地址_us", "访问地址（URL）"),
            // entity.ecattachment.accessurl
            new CultureLineSeedItem("entity.ecattachment.accessurl", "ja-JP", "访问地址_jp", "访问地址（URL）"),
            // entity.ecattachment.accessurl
            new CultureLineSeedItem("entity.ecattachment.accessurl", "zh-CN", "访问地址", "访问地址（URL）"),
            // entity.ecattachment.accessurl
            new CultureLineSeedItem("entity.ecattachment.accessurl", "zh-HK", "访问地址_hk", "访问地址（URL）"),

            // entity.ecattachment.ecteid
            new CultureLineSeedItem("entity.ecattachment.ecteid", "en-US", "技术课主表ID_us", "技术课主表 ID（TaktEcTe 主键；与租户、DocCode、LineNumber 组成唯一键）"),
            // entity.ecattachment.ecteid
            new CultureLineSeedItem("entity.ecattachment.ecteid", "ja-JP", "技术课主表ID_jp", "技术课主表 ID（TaktEcTe 主键；与租户、DocCode、LineNumber 组成唯一键）"),
            // entity.ecattachment.ecteid
            new CultureLineSeedItem("entity.ecattachment.ecteid", "zh-CN", "技术课主表ID", "技术课主表 ID（TaktEcTe 主键；与租户、DocCode、LineNumber 组成唯一键）"),
            // entity.ecattachment.ecteid
            new CultureLineSeedItem("entity.ecattachment.ecteid", "zh-HK", "技术课主表ID_hk", "技术课主表 ID（TaktEcTe 主键；与租户、DocCode、LineNumber 组成唯一键）"),

            // entity.ecattachment.isobsolete
            new CultureLineSeedItem("entity.ecattachment.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.ecattachment.isobsolete
            new CultureLineSeedItem("entity.ecattachment.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.ecattachment.isobsolete
            new CultureLineSeedItem("entity.ecattachment.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.ecattachment.isobsolete
            new CultureLineSeedItem("entity.ecattachment.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.ecattachment.ecte
            new CultureLineSeedItem("entity.ecattachment.ecte", "en-US", "设变主表_us", "设变主表（多对一）"),
            // entity.ecattachment.ecte
            new CultureLineSeedItem("entity.ecattachment.ecte", "ja-JP", "设变主表_jp", "设变主表（多对一）"),
            // entity.ecattachment.ecte
            new CultureLineSeedItem("entity.ecattachment.ecte", "zh-CN", "设变主表", "设变主表（多对一）"),
            // entity.ecattachment.ecte
            new CultureLineSeedItem("entity.ecattachment.ecte", "zh-HK", "设变主表_hk", "设变主表（多对一）"),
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
