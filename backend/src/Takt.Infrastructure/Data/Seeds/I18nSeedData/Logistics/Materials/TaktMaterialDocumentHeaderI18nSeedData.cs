// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Materials
// 文件名称：TaktMaterialDocumentHeaderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：MaterialDocumentHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Materials;

/// <summary>
/// TaktMaterialDocumentHeader 实体国际化翻译种子（键前缀 entity.materialdocumentheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktMaterialDocumentHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktMaterialDocumentHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 materialdocumentheader 实体翻译...", tenantCode);

        foreach (var item in GetMaterialDocumentHeaderTranslations())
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

        TaktLogger.Information("TaktMaterialDocumentHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktMaterialDocumentHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.materialdocumentheader._self / entity.materialdocumentheader.{{field}}；ResourceGroup=Materials；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetMaterialDocumentHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.materialdocumentheader._self
            new CultureLineSeedItem("entity.materialdocumentheader._self", "en-US", "Material Document Header Information_us", "实体名称"),
            // entity.materialdocumentheader._self
            new CultureLineSeedItem("entity.materialdocumentheader._self", "ja-JP", "Takt物料凭证主表信息_jp", "实体名称"),
            // entity.materialdocumentheader._self
            new CultureLineSeedItem("entity.materialdocumentheader._self", "zh-CN", "Takt物料凭证主表信息", "实体名称"),
            // entity.materialdocumentheader._self
            new CultureLineSeedItem("entity.materialdocumentheader._self", "zh-HK", "Takt物料凭证主表信息_hk", "实体名称"),

            // entity.materialdocumentheader.materialdocumentcode
            new CultureLineSeedItem("entity.materialdocumentheader.materialdocumentcode", "en-US", "物料凭证_us", "物料凭证（前端表单选择编码规则后自动通过 TaktNumbering 物料凭证规则生成并展示，非手输；单据类型菜单：物料凭证）"),
            // entity.materialdocumentheader.materialdocumentcode
            new CultureLineSeedItem("entity.materialdocumentheader.materialdocumentcode", "ja-JP", "物料凭证_jp", "物料凭证（前端表单选择编码规则后自动通过 TaktNumbering 物料凭证规则生成并展示，非手输；单据类型菜单：物料凭证）"),
            // entity.materialdocumentheader.materialdocumentcode
            new CultureLineSeedItem("entity.materialdocumentheader.materialdocumentcode", "zh-CN", "物料凭证", "物料凭证（前端表单选择编码规则后自动通过 TaktNumbering 物料凭证规则生成并展示，非手输；单据类型菜单：物料凭证）"),
            // entity.materialdocumentheader.materialdocumentcode
            new CultureLineSeedItem("entity.materialdocumentheader.materialdocumentcode", "zh-HK", "物料凭证_hk", "物料凭证（前端表单选择编码规则后自动通过 TaktNumbering 物料凭证规则生成并展示，非手输；单据类型菜单：物料凭证）"),

            // entity.materialdocumentheader.materialdocumentyear
            new CultureLineSeedItem("entity.materialdocumentheader.materialdocumentyear", "en-US", "物料凭证的年份_us", "物料凭证的年份"),
            // entity.materialdocumentheader.materialdocumentyear
            new CultureLineSeedItem("entity.materialdocumentheader.materialdocumentyear", "ja-JP", "物料凭证的年份_jp", "物料凭证的年份"),
            // entity.materialdocumentheader.materialdocumentyear
            new CultureLineSeedItem("entity.materialdocumentheader.materialdocumentyear", "zh-CN", "物料凭证的年份", "物料凭证的年份"),
            // entity.materialdocumentheader.materialdocumentyear
            new CultureLineSeedItem("entity.materialdocumentheader.materialdocumentyear", "zh-HK", "物料凭证的年份_hk", "物料凭证的年份"),

            // entity.materialdocumentheader.transactioneventtype
            new CultureLineSeedItem("entity.materialdocumentheader.transactioneventtype", "en-US", "交易/事件类型_us", "交易/事件类型（字典 logistics_material_document_transaction_event_type）"),
            // entity.materialdocumentheader.transactioneventtype
            new CultureLineSeedItem("entity.materialdocumentheader.transactioneventtype", "ja-JP", "交易/事件类型_jp", "交易/事件类型（字典 logistics_material_document_transaction_event_type）"),
            // entity.materialdocumentheader.transactioneventtype
            new CultureLineSeedItem("entity.materialdocumentheader.transactioneventtype", "zh-CN", "交易/事件类型", "交易/事件类型（字典 logistics_material_document_transaction_event_type）"),
            // entity.materialdocumentheader.transactioneventtype
            new CultureLineSeedItem("entity.materialdocumentheader.transactioneventtype", "zh-HK", "交易/事件类型_hk", "交易/事件类型（字典 logistics_material_document_transaction_event_type）"),

            // entity.materialdocumentheader.documenttype
            new CultureLineSeedItem("entity.materialdocumentheader.documenttype", "en-US", "凭证类型_us", "凭证类型（字典 logistics_material_document_type）"),
            // entity.materialdocumentheader.documenttype
            new CultureLineSeedItem("entity.materialdocumentheader.documenttype", "ja-JP", "凭证类型_jp", "凭证类型（字典 logistics_material_document_type）"),
            // entity.materialdocumentheader.documenttype
            new CultureLineSeedItem("entity.materialdocumentheader.documenttype", "zh-CN", "凭证类型", "凭证类型（字典 logistics_material_document_type）"),
            // entity.materialdocumentheader.documenttype
            new CultureLineSeedItem("entity.materialdocumentheader.documenttype", "zh-HK", "凭证类型_hk", "凭证类型（字典 logistics_material_document_type）"),

            // entity.materialdocumentheader.revaluationtype
            new CultureLineSeedItem("entity.materialdocumentheader.revaluationtype", "en-US", "凭证类型重新评估_us", "凭证类型重新评估"),
            // entity.materialdocumentheader.revaluationtype
            new CultureLineSeedItem("entity.materialdocumentheader.revaluationtype", "ja-JP", "凭证类型重新评估_jp", "凭证类型重新评估"),
            // entity.materialdocumentheader.revaluationtype
            new CultureLineSeedItem("entity.materialdocumentheader.revaluationtype", "zh-CN", "凭证类型重新评估", "凭证类型重新评估"),
            // entity.materialdocumentheader.revaluationtype
            new CultureLineSeedItem("entity.materialdocumentheader.revaluationtype", "zh-HK", "凭证类型重新评估_hk", "凭证类型重新评估"),

            // entity.materialdocumentheader.documentdate
            new CultureLineSeedItem("entity.materialdocumentheader.documentdate", "en-US", "凭证日期_us", "凭证日期"),
            // entity.materialdocumentheader.documentdate
            new CultureLineSeedItem("entity.materialdocumentheader.documentdate", "ja-JP", "凭证日期_jp", "凭证日期"),
            // entity.materialdocumentheader.documentdate
            new CultureLineSeedItem("entity.materialdocumentheader.documentdate", "zh-CN", "凭证日期", "凭证日期"),
            // entity.materialdocumentheader.documentdate
            new CultureLineSeedItem("entity.materialdocumentheader.documentdate", "zh-HK", "凭证日期_hk", "凭证日期"),

            // entity.materialdocumentheader.postingdate
            new CultureLineSeedItem("entity.materialdocumentheader.postingdate", "en-US", "过帐日期_us", "过帐日期"),
            // entity.materialdocumentheader.postingdate
            new CultureLineSeedItem("entity.materialdocumentheader.postingdate", "ja-JP", "过帐日期_jp", "过帐日期"),
            // entity.materialdocumentheader.postingdate
            new CultureLineSeedItem("entity.materialdocumentheader.postingdate", "zh-CN", "过帐日期", "过帐日期"),
            // entity.materialdocumentheader.postingdate
            new CultureLineSeedItem("entity.materialdocumentheader.postingdate", "zh-HK", "过帐日期_hk", "过帐日期"),

            // entity.materialdocumentheader.referencecode
            new CultureLineSeedItem("entity.materialdocumentheader.referencecode", "en-US", "参照_us", "参照（最长 16，故 Length=16）"),
            // entity.materialdocumentheader.referencecode
            new CultureLineSeedItem("entity.materialdocumentheader.referencecode", "ja-JP", "参照_jp", "参照（最长 16，故 Length=16）"),
            // entity.materialdocumentheader.referencecode
            new CultureLineSeedItem("entity.materialdocumentheader.referencecode", "zh-CN", "参照", "参照（最长 16，故 Length=16）"),
            // entity.materialdocumentheader.referencecode
            new CultureLineSeedItem("entity.materialdocumentheader.referencecode", "zh-HK", "参照_hk", "参照（最长 16，故 Length=16）"),

            // entity.materialdocumentheader.headertext
            new CultureLineSeedItem("entity.materialdocumentheader.headertext", "en-US", "凭证抬头文本_us", "凭证抬头文本（最长 25，故 Length=25）"),
            // entity.materialdocumentheader.headertext
            new CultureLineSeedItem("entity.materialdocumentheader.headertext", "ja-JP", "凭证抬头文本_jp", "凭证抬头文本（最长 25，故 Length=25）"),
            // entity.materialdocumentheader.headertext
            new CultureLineSeedItem("entity.materialdocumentheader.headertext", "zh-CN", "凭证抬头文本", "凭证抬头文本（最长 25，故 Length=25）"),
            // entity.materialdocumentheader.headertext
            new CultureLineSeedItem("entity.materialdocumentheader.headertext", "zh-HK", "凭证抬头文本_hk", "凭证抬头文本（最长 25，故 Length=25）"),

            // entity.materialdocumentheader.billofladingcode
            new CultureLineSeedItem("entity.materialdocumentheader.billofladingcode", "en-US", "提货单_us", "提货单（最长 16，故 Length=16）"),
            // entity.materialdocumentheader.billofladingcode
            new CultureLineSeedItem("entity.materialdocumentheader.billofladingcode", "ja-JP", "提货单_jp", "提货单（最长 16，故 Length=16）"),
            // entity.materialdocumentheader.billofladingcode
            new CultureLineSeedItem("entity.materialdocumentheader.billofladingcode", "zh-CN", "提货单", "提货单（最长 16，故 Length=16）"),
            // entity.materialdocumentheader.billofladingcode
            new CultureLineSeedItem("entity.materialdocumentheader.billofladingcode", "zh-HK", "提货单_hk", "提货单（最长 16，故 Length=16）"),

            // entity.materialdocumentheader.deliverycode
            new CultureLineSeedItem("entity.materialdocumentheader.deliverycode", "en-US", "交货单_us", "交货单"),
            // entity.materialdocumentheader.deliverycode
            new CultureLineSeedItem("entity.materialdocumentheader.deliverycode", "ja-JP", "交货单_jp", "交货单"),
            // entity.materialdocumentheader.deliverycode
            new CultureLineSeedItem("entity.materialdocumentheader.deliverycode", "zh-CN", "交货单", "交货单"),
            // entity.materialdocumentheader.deliverycode
            new CultureLineSeedItem("entity.materialdocumentheader.deliverycode", "zh-HK", "交货单_hk", "交货单"),

            // entity.materialdocumentheader.transactioncode
            new CultureLineSeedItem("entity.materialdocumentheader.transactioncode", "en-US", "事务代码_us", "事务代码"),
            // entity.materialdocumentheader.transactioncode
            new CultureLineSeedItem("entity.materialdocumentheader.transactioncode", "ja-JP", "事务代码_jp", "事务代码"),
            // entity.materialdocumentheader.transactioncode
            new CultureLineSeedItem("entity.materialdocumentheader.transactioncode", "zh-CN", "事务代码", "事务代码"),
            // entity.materialdocumentheader.transactioncode
            new CultureLineSeedItem("entity.materialdocumentheader.transactioncode", "zh-HK", "事务代码_hk", "事务代码"),

            // entity.materialdocumentheader.postedby
            new CultureLineSeedItem("entity.materialdocumentheader.postedby", "en-US", "过账人_us", "过账人（当前登录用户对应的 EmployeeCode）"),
            // entity.materialdocumentheader.postedby
            new CultureLineSeedItem("entity.materialdocumentheader.postedby", "ja-JP", "过账人_jp", "过账人（当前登录用户对应的 EmployeeCode）"),
            // entity.materialdocumentheader.postedby
            new CultureLineSeedItem("entity.materialdocumentheader.postedby", "zh-CN", "过账人", "过账人（当前登录用户对应的 EmployeeCode）"),
            // entity.materialdocumentheader.postedby
            new CultureLineSeedItem("entity.materialdocumentheader.postedby", "zh-HK", "过账人_hk", "过账人（当前登录用户对应的 EmployeeCode）"),

            // entity.materialdocumentheader.lines
            new CultureLineSeedItem("entity.materialdocumentheader.lines", "en-US", "物料凭证行项目列表_us", "物料凭证行项目列表（主子表关系）"),
            // entity.materialdocumentheader.lines
            new CultureLineSeedItem("entity.materialdocumentheader.lines", "ja-JP", "物料凭证行项目列表_jp", "物料凭证行项目列表（主子表关系）"),
            // entity.materialdocumentheader.lines
            new CultureLineSeedItem("entity.materialdocumentheader.lines", "zh-CN", "物料凭证行项目列表", "物料凭证行项目列表（主子表关系）"),
            // entity.materialdocumentheader.lines
            new CultureLineSeedItem("entity.materialdocumentheader.lines", "zh-HK", "物料凭证行项目列表_hk", "物料凭证行项目列表（主子表关系）"),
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
        cultureLine.ResourceGroup = "Materials";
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
