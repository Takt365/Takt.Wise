// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.DocumentCenter
// 文件名称：TaktDocumentHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktDocumentHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Routine.DocumentCenter;

/// <summary>
/// TaktDocumentHeader 实体国际化翻译种子（键前缀 entity.documentheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktDocumentHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktDocumentHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 documentheader 实体翻译...", tenantCode);

        foreach (var item in GetDocumentHeaderTranslations())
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

        TaktLogger.Information("TaktDocumentHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktDocumentHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.documentheader._self / entity.documentheader.{{field}}；ResourceGroup=DocumentCenter；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetDocumentHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.documentheader._self
            new CultureLineSeedItem("entity.documentheader._self", "en-US", "Document Header Information_us", "实体名称"),
            // entity.documentheader._self
            new CultureLineSeedItem("entity.documentheader._self", "ja-JP", "文管中心主信息_jp", "实体名称"),
            // entity.documentheader._self
            new CultureLineSeedItem("entity.documentheader._self", "zh-CN", "文管中心主信息", "实体名称"),
            // entity.documentheader._self
            new CultureLineSeedItem("entity.documentheader._self", "zh-HK", "文管中心主信息_hk", "实体名称"),

            // entity.documentheader.documentcode
            new CultureLineSeedItem("entity.documentheader.documentcode", "en-US", "文档编码_us", "文档编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 文档编码规则生成并展示，非手输；单据类型菜单：文管中心）"),
            // entity.documentheader.documentcode
            new CultureLineSeedItem("entity.documentheader.documentcode", "ja-JP", "文档编码_jp", "文档编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 文档编码规则生成并展示，非手输；单据类型菜单：文管中心）"),
            // entity.documentheader.documentcode
            new CultureLineSeedItem("entity.documentheader.documentcode", "zh-CN", "文档编码", "文档编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 文档编码规则生成并展示，非手输；单据类型菜单：文管中心）"),
            // entity.documentheader.documentcode
            new CultureLineSeedItem("entity.documentheader.documentcode", "zh-HK", "文档编码_hk", "文档编码（租户+公司内唯一；前端表单选择编码规则后自动通过 TaktNumbering 文档编码规则生成并展示，非手输；单据类型菜单：文管中心）"),

            // entity.documentheader.documenttitle
            new CultureLineSeedItem("entity.documentheader.documenttitle", "en-US", "文档标题_us", "文档标题"),
            // entity.documentheader.documenttitle
            new CultureLineSeedItem("entity.documentheader.documenttitle", "ja-JP", "文档标题_jp", "文档标题"),
            // entity.documentheader.documenttitle
            new CultureLineSeedItem("entity.documentheader.documenttitle", "zh-CN", "文档标题", "文档标题"),
            // entity.documentheader.documenttitle
            new CultureLineSeedItem("entity.documentheader.documenttitle", "zh-HK", "文档标题_hk", "文档标题"),

            // entity.documentheader.documentcategory
            new CultureLineSeedItem("entity.documentheader.documentcategory", "en-US", "文档分类_us", "文档分类（字典 routine_document_center_category；0=制度 1=流程 2=模板 3=规范 4=其他）"),
            // entity.documentheader.documentcategory
            new CultureLineSeedItem("entity.documentheader.documentcategory", "ja-JP", "文档分类_jp", "文档分类（字典 routine_document_center_category；0=制度 1=流程 2=模板 3=规范 4=其他）"),
            // entity.documentheader.documentcategory
            new CultureLineSeedItem("entity.documentheader.documentcategory", "zh-CN", "文档分类", "文档分类（字典 routine_document_center_category；0=制度 1=流程 2=模板 3=规范 4=其他）"),
            // entity.documentheader.documentcategory
            new CultureLineSeedItem("entity.documentheader.documentcategory", "zh-HK", "文档分类_hk", "文档分类（字典 routine_document_center_category；0=制度 1=流程 2=模板 3=规范 4=其他）"),

            // entity.documentheader.confidentiallevel
            new CultureLineSeedItem("entity.documentheader.confidentiallevel", "en-US", "密级_us", "密级（字典 routine_document_center_confidential_level；0=公开 1=内部 2=机密 3=绝密）"),
            // entity.documentheader.confidentiallevel
            new CultureLineSeedItem("entity.documentheader.confidentiallevel", "ja-JP", "密级_jp", "密级（字典 routine_document_center_confidential_level；0=公开 1=内部 2=机密 3=绝密）"),
            // entity.documentheader.confidentiallevel
            new CultureLineSeedItem("entity.documentheader.confidentiallevel", "zh-CN", "密级", "密级（字典 routine_document_center_confidential_level；0=公开 1=内部 2=机密 3=绝密）"),
            // entity.documentheader.confidentiallevel
            new CultureLineSeedItem("entity.documentheader.confidentiallevel", "zh-HK", "密级_hk", "密级（字典 routine_document_center_confidential_level；0=公开 1=内部 2=机密 3=绝密）"),

            // entity.documentheader.version
            new CultureLineSeedItem("entity.documentheader.version", "en-US", "当前版本号_us", "当前版本号"),
            // entity.documentheader.version
            new CultureLineSeedItem("entity.documentheader.version", "ja-JP", "当前版本号_jp", "当前版本号"),
            // entity.documentheader.version
            new CultureLineSeedItem("entity.documentheader.version", "zh-CN", "当前版本号", "当前版本号"),
            // entity.documentheader.version
            new CultureLineSeedItem("entity.documentheader.version", "zh-HK", "当前版本号_hk", "当前版本号"),

            // entity.documentheader.documentcontent
            new CultureLineSeedItem("entity.documentheader.documentcontent", "en-US", "文档内容_us", "文档内容（富文本 HTML）"),
            // entity.documentheader.documentcontent
            new CultureLineSeedItem("entity.documentheader.documentcontent", "ja-JP", "文档内容_jp", "文档内容（富文本 HTML）"),
            // entity.documentheader.documentcontent
            new CultureLineSeedItem("entity.documentheader.documentcontent", "zh-CN", "文档内容", "文档内容（富文本 HTML）"),
            // entity.documentheader.documentcontent
            new CultureLineSeedItem("entity.documentheader.documentcontent", "zh-HK", "文档内容_hk", "文档内容（富文本 HTML）"),

            // entity.documentheader.documentsummary
            new CultureLineSeedItem("entity.documentheader.documentsummary", "en-US", "文档摘要_us", "文档摘要（用于列表展示）"),
            // entity.documentheader.documentsummary
            new CultureLineSeedItem("entity.documentheader.documentsummary", "ja-JP", "文档摘要_jp", "文档摘要（用于列表展示）"),
            // entity.documentheader.documentsummary
            new CultureLineSeedItem("entity.documentheader.documentsummary", "zh-CN", "文档摘要", "文档摘要（用于列表展示）"),
            // entity.documentheader.documentsummary
            new CultureLineSeedItem("entity.documentheader.documentsummary", "zh-HK", "文档摘要_hk", "文档摘要（用于列表展示）"),

            // entity.documentheader.documenttags
            new CultureLineSeedItem("entity.documentheader.documenttags", "en-US", "标签_us", "标签（逗号分隔或 JSON 数组存储）"),
            // entity.documentheader.documenttags
            new CultureLineSeedItem("entity.documentheader.documenttags", "ja-JP", "标签_jp", "标签（逗号分隔或 JSON 数组存储）"),
            // entity.documentheader.documenttags
            new CultureLineSeedItem("entity.documentheader.documenttags", "zh-CN", "标签", "标签（逗号分隔或 JSON 数组存储）"),
            // entity.documentheader.documenttags
            new CultureLineSeedItem("entity.documentheader.documenttags", "zh-HK", "标签_hk", "标签（逗号分隔或 JSON 数组存储）"),

            // entity.documentheader.filename
            new CultureLineSeedItem("entity.documentheader.filename", "en-US", "文件名称_us", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.documentheader.filename
            new CultureLineSeedItem("entity.documentheader.filename", "ja-JP", "文件名称_jp", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.documentheader.filename
            new CultureLineSeedItem("entity.documentheader.filename", "zh-CN", "文件名称", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),
            // entity.documentheader.filename
            new CultureLineSeedItem("entity.documentheader.filename", "zh-HK", "文件名称_hk", "文件名称（原始文件名，长度对齐 TaktFile.FileName）"),

            // entity.documentheader.accessurl
            new CultureLineSeedItem("entity.documentheader.accessurl", "en-US", "访问地址_us", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.documentheader.accessurl
            new CultureLineSeedItem("entity.documentheader.accessurl", "ja-JP", "访问地址_jp", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.documentheader.accessurl
            new CultureLineSeedItem("entity.documentheader.accessurl", "zh-CN", "访问地址", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),
            // entity.documentheader.accessurl
            new CultureLineSeedItem("entity.documentheader.accessurl", "zh-HK", "访问地址_hk", "访问地址（文件访问 URL，长度对齐 TaktFile.AccessUrl）"),

            // entity.documentheader.documenteffectivetime
            new CultureLineSeedItem("entity.documentheader.documenteffectivetime", "en-US", "生效时间_us", "生效时间"),
            // entity.documentheader.documenteffectivetime
            new CultureLineSeedItem("entity.documentheader.documenteffectivetime", "ja-JP", "生效时间_jp", "生效时间"),
            // entity.documentheader.documenteffectivetime
            new CultureLineSeedItem("entity.documentheader.documenteffectivetime", "zh-CN", "生效时间", "生效时间"),
            // entity.documentheader.documenteffectivetime
            new CultureLineSeedItem("entity.documentheader.documenteffectivetime", "zh-HK", "生效时间_hk", "生效时间"),

            // entity.documentheader.documentexpiretime
            new CultureLineSeedItem("entity.documentheader.documentexpiretime", "en-US", "失效时间_us", "失效时间"),
            // entity.documentheader.documentexpiretime
            new CultureLineSeedItem("entity.documentheader.documentexpiretime", "ja-JP", "失效时间_jp", "失效时间"),
            // entity.documentheader.documentexpiretime
            new CultureLineSeedItem("entity.documentheader.documentexpiretime", "zh-CN", "失效时间", "失效时间"),
            // entity.documentheader.documentexpiretime
            new CultureLineSeedItem("entity.documentheader.documentexpiretime", "zh-HK", "失效时间_hk", "失效时间"),

            // entity.documentheader.documentpublishtime
            new CultureLineSeedItem("entity.documentheader.documentpublishtime", "en-US", "发布时间_us", "发布时间"),
            // entity.documentheader.documentpublishtime
            new CultureLineSeedItem("entity.documentheader.documentpublishtime", "ja-JP", "发布时间_jp", "发布时间"),
            // entity.documentheader.documentpublishtime
            new CultureLineSeedItem("entity.documentheader.documentpublishtime", "zh-CN", "发布时间", "发布时间"),
            // entity.documentheader.documentpublishtime
            new CultureLineSeedItem("entity.documentheader.documentpublishtime", "zh-HK", "发布时间_hk", "发布时间"),

            // entity.documentheader.publisherid
            new CultureLineSeedItem("entity.documentheader.publisherid", "en-US", "发布人ID_us", "发布人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.documentheader.publisherid
            new CultureLineSeedItem("entity.documentheader.publisherid", "ja-JP", "发布人ID_jp", "发布人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.documentheader.publisherid
            new CultureLineSeedItem("entity.documentheader.publisherid", "zh-CN", "发布人ID", "发布人 ID（选项 TaktUsers/options；DictValue=Id）"),
            // entity.documentheader.publisherid
            new CultureLineSeedItem("entity.documentheader.publisherid", "zh-HK", "发布人ID_hk", "发布人 ID（选项 TaktUsers/options；DictValue=Id）"),

            // entity.documentheader.publishername
            new CultureLineSeedItem("entity.documentheader.publishername", "en-US", "发布人姓名_us", "发布人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.documentheader.publishername
            new CultureLineSeedItem("entity.documentheader.publishername", "ja-JP", "发布人姓名_jp", "发布人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.documentheader.publishername
            new CultureLineSeedItem("entity.documentheader.publishername", "zh-CN", "发布人姓名", "发布人姓名（冗余：按对应 Id 取主数据名称联动）"),
            // entity.documentheader.publishername
            new CultureLineSeedItem("entity.documentheader.publishername", "zh-HK", "发布人姓名_hk", "发布人姓名（冗余：按对应 Id 取主数据名称联动）"),

            // entity.documentheader.deptid
            new CultureLineSeedItem("entity.documentheader.deptid", "en-US", "归属部门ID_us", "归属部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.documentheader.deptid
            new CultureLineSeedItem("entity.documentheader.deptid", "ja-JP", "归属部门ID_jp", "归属部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.documentheader.deptid
            new CultureLineSeedItem("entity.documentheader.deptid", "zh-CN", "归属部门ID", "归属部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.documentheader.deptid
            new CultureLineSeedItem("entity.documentheader.deptid", "zh-HK", "归属部门ID_hk", "归属部门 ID（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.documentheader.deptname
            new CultureLineSeedItem("entity.documentheader.deptname", "en-US", "归属部门名称_us", "归属部门名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.documentheader.deptname
            new CultureLineSeedItem("entity.documentheader.deptname", "ja-JP", "归属部门名称_jp", "归属部门名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.documentheader.deptname
            new CultureLineSeedItem("entity.documentheader.deptname", "zh-CN", "归属部门名称", "归属部门名称（冗余：按对应 Id 取主数据名称联动）"),
            // entity.documentheader.deptname
            new CultureLineSeedItem("entity.documentheader.deptname", "zh-HK", "归属部门名称_hk", "归属部门名称（冗余：按对应 Id 取主数据名称联动）"),

            // entity.documentheader.documentistop
            new CultureLineSeedItem("entity.documentheader.documentistop", "en-US", "置顶_us", "置顶（字典 sys_yes_no；0=否 1=是）"),
            // entity.documentheader.documentistop
            new CultureLineSeedItem("entity.documentheader.documentistop", "ja-JP", "置顶_jp", "置顶（字典 sys_yes_no；0=否 1=是）"),
            // entity.documentheader.documentistop
            new CultureLineSeedItem("entity.documentheader.documentistop", "zh-CN", "置顶", "置顶（字典 sys_yes_no；0=否 1=是）"),
            // entity.documentheader.documentistop
            new CultureLineSeedItem("entity.documentheader.documentistop", "zh-HK", "置顶_hk", "置顶（字典 sys_yes_no；0=否 1=是）"),

            // entity.documentheader.documentviewcount
            new CultureLineSeedItem("entity.documentheader.documentviewcount", "en-US", "浏览次数_us", "浏览次数"),
            // entity.documentheader.documentviewcount
            new CultureLineSeedItem("entity.documentheader.documentviewcount", "ja-JP", "浏览次数_jp", "浏览次数"),
            // entity.documentheader.documentviewcount
            new CultureLineSeedItem("entity.documentheader.documentviewcount", "zh-CN", "浏览次数", "浏览次数"),
            // entity.documentheader.documentviewcount
            new CultureLineSeedItem("entity.documentheader.documentviewcount", "zh-HK", "浏览次数_hk", "浏览次数"),

            // entity.documentheader.targetscope
            new CultureLineSeedItem("entity.documentheader.targetscope", "en-US", "目标范围_us", "目标范围（字典 sys_publish_scope；0=全部 1=指定部门 2=指定用户）"),
            // entity.documentheader.targetscope
            new CultureLineSeedItem("entity.documentheader.targetscope", "ja-JP", "目标范围_jp", "目标范围（字典 sys_publish_scope；0=全部 1=指定部门 2=指定用户）"),
            // entity.documentheader.targetscope
            new CultureLineSeedItem("entity.documentheader.targetscope", "zh-CN", "目标范围", "目标范围（字典 sys_publish_scope；0=全部 1=指定部门 2=指定用户）"),
            // entity.documentheader.targetscope
            new CultureLineSeedItem("entity.documentheader.targetscope", "zh-HK", "目标范围_hk", "目标范围（字典 sys_publish_scope；0=全部 1=指定部门 2=指定用户）"),

            // entity.documentheader.targetdepartments
            new CultureLineSeedItem("entity.documentheader.targetdepartments", "en-US", "目标部门编码_us", "目标部门编码（多个用逗号分隔；TargetScope=1 时使用）"),
            // entity.documentheader.targetdepartments
            new CultureLineSeedItem("entity.documentheader.targetdepartments", "ja-JP", "目标部门编码_jp", "目标部门编码（多个用逗号分隔；TargetScope=1 时使用）"),
            // entity.documentheader.targetdepartments
            new CultureLineSeedItem("entity.documentheader.targetdepartments", "zh-CN", "目标部门编码", "目标部门编码（多个用逗号分隔；TargetScope=1 时使用）"),
            // entity.documentheader.targetdepartments
            new CultureLineSeedItem("entity.documentheader.targetdepartments", "zh-HK", "目标部门编码_hk", "目标部门编码（多个用逗号分隔；TargetScope=1 时使用）"),

            // entity.documentheader.targetusers
            new CultureLineSeedItem("entity.documentheader.targetusers", "en-US", "目标用户名_us", "目标用户名（多个用逗号分隔；TargetScope=2 时使用；关联 TaktUser.UserName）"),
            // entity.documentheader.targetusers
            new CultureLineSeedItem("entity.documentheader.targetusers", "ja-JP", "目标用户名_jp", "目标用户名（多个用逗号分隔；TargetScope=2 时使用；关联 TaktUser.UserName）"),
            // entity.documentheader.targetusers
            new CultureLineSeedItem("entity.documentheader.targetusers", "zh-CN", "目标用户名", "目标用户名（多个用逗号分隔；TargetScope=2 时使用；关联 TaktUser.UserName）"),
            // entity.documentheader.targetusers
            new CultureLineSeedItem("entity.documentheader.targetusers", "zh-HK", "目标用户名_hk", "目标用户名（多个用逗号分隔；TargetScope=2 时使用；关联 TaktUser.UserName）"),

            // entity.documentheader.sortorder
            new CultureLineSeedItem("entity.documentheader.sortorder", "en-US", "排序号_us", "排序号（回填）"),
            // entity.documentheader.sortorder
            new CultureLineSeedItem("entity.documentheader.sortorder", "ja-JP", "排序号_jp", "排序号（回填）"),
            // entity.documentheader.sortorder
            new CultureLineSeedItem("entity.documentheader.sortorder", "zh-CN", "排序号", "排序号（回填）"),
            // entity.documentheader.sortorder
            new CultureLineSeedItem("entity.documentheader.sortorder", "zh-HK", "排序号_hk", "排序号（回填）"),

            // entity.documentheader.documentstatus
            new CultureLineSeedItem("entity.documentheader.documentstatus", "en-US", "文档状态_us", "文档状态（字典 sys_publish_status；0=草稿 1=已发布 2=已撤回 3=已过期）"),
            // entity.documentheader.documentstatus
            new CultureLineSeedItem("entity.documentheader.documentstatus", "ja-JP", "文档状态_jp", "文档状态（字典 sys_publish_status；0=草稿 1=已发布 2=已撤回 3=已过期）"),
            // entity.documentheader.documentstatus
            new CultureLineSeedItem("entity.documentheader.documentstatus", "zh-CN", "文档状态", "文档状态（字典 sys_publish_status；0=草稿 1=已发布 2=已撤回 3=已过期）"),
            // entity.documentheader.documentstatus
            new CultureLineSeedItem("entity.documentheader.documentstatus", "zh-HK", "文档状态_hk", "文档状态（字典 sys_publish_status；0=草稿 1=已发布 2=已撤回 3=已过期）"),

            // entity.documentheader.versions
            new CultureLineSeedItem("entity.documentheader.versions", "en-US", "版本列表_us", "版本列表（主子表关系）"),
            // entity.documentheader.versions
            new CultureLineSeedItem("entity.documentheader.versions", "ja-JP", "版本列表_jp", "版本列表（主子表关系）"),
            // entity.documentheader.versions
            new CultureLineSeedItem("entity.documentheader.versions", "zh-CN", "版本列表", "版本列表（主子表关系）"),
            // entity.documentheader.versions
            new CultureLineSeedItem("entity.documentheader.versions", "zh-HK", "版本列表_hk", "版本列表（主子表关系）"),

            // entity.documentheader.revisions
            new CultureLineSeedItem("entity.documentheader.revisions", "en-US", "修订历史列表_us", "修订历史列表（主子表关系）"),
            // entity.documentheader.revisions
            new CultureLineSeedItem("entity.documentheader.revisions", "ja-JP", "修订历史列表_jp", "修订历史列表（主子表关系）"),
            // entity.documentheader.revisions
            new CultureLineSeedItem("entity.documentheader.revisions", "zh-CN", "修订历史列表", "修订历史列表（主子表关系）"),
            // entity.documentheader.revisions
            new CultureLineSeedItem("entity.documentheader.revisions", "zh-HK", "修订历史列表_hk", "修订历史列表（主子表关系）"),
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
        cultureLine.ResourceGroup = "DocumentCenter";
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
