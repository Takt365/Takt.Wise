// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Serial
// 文件名称：TaktSerialOutboundHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktSerialOutboundHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Serial;

/// <summary>
/// TaktSerialOutboundHeader 实体国际化翻译种子（键前缀 entity.serialoutboundheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktSerialOutboundHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktSerialOutboundHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 serialoutboundheader 实体翻译...", tenantCode);

        foreach (var item in GetSerialOutboundHeaderTranslations())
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

        TaktLogger.Information("TaktSerialOutboundHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktSerialOutboundHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.serialoutboundheader._self / entity.serialoutboundheader.{{field}}；ResourceGroup=Serial；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetSerialOutboundHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.serialoutboundheader._self
            new CultureLineSeedItem("entity.serialoutboundheader._self", "en-US", "Serial Outbound Header Information_us", "实体名称"),
            // entity.serialoutboundheader._self
            new CultureLineSeedItem("entity.serialoutboundheader._self", "ja-JP", "序列号出库主表信息_jp", "实体名称"),
            // entity.serialoutboundheader._self
            new CultureLineSeedItem("entity.serialoutboundheader._self", "zh-CN", "序列号出库主表信息", "实体名称"),
            // entity.serialoutboundheader._self
            new CultureLineSeedItem("entity.serialoutboundheader._self", "zh-HK", "序列号出库主表信息_hk", "实体名称"),

            // entity.serialoutboundheader.outboundcode
            new CultureLineSeedItem("entity.serialoutboundheader.outboundcode", "en-US", "出库单号_us", "出库单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 出库单号规则生成并展示，非手输；单据类型菜单：序列号出库）"),
            // entity.serialoutboundheader.outboundcode
            new CultureLineSeedItem("entity.serialoutboundheader.outboundcode", "ja-JP", "出库单号_jp", "出库单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 出库单号规则生成并展示，非手输；单据类型菜单：序列号出库）"),
            // entity.serialoutboundheader.outboundcode
            new CultureLineSeedItem("entity.serialoutboundheader.outboundcode", "zh-CN", "出库单号", "出库单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 出库单号规则生成并展示，非手输；单据类型菜单：序列号出库）"),
            // entity.serialoutboundheader.outboundcode
            new CultureLineSeedItem("entity.serialoutboundheader.outboundcode", "zh-HK", "出库单号_hk", "出库单号（租户+公司+工厂内唯一；前端表单选择编码规则后自动通过 TaktNumbering 出库单号规则生成并展示，非手输；单据类型菜单：序列号出库）"),

            // entity.serialoutboundheader.shippinginvoicecode
            new CultureLineSeedItem("entity.serialoutboundheader.shippinginvoicecode", "en-US", "发货单号_us", "发货单号"),
            // entity.serialoutboundheader.shippinginvoicecode
            new CultureLineSeedItem("entity.serialoutboundheader.shippinginvoicecode", "ja-JP", "发货单号_jp", "发货单号"),
            // entity.serialoutboundheader.shippinginvoicecode
            new CultureLineSeedItem("entity.serialoutboundheader.shippinginvoicecode", "zh-CN", "发货单号", "发货单号"),
            // entity.serialoutboundheader.shippinginvoicecode
            new CultureLineSeedItem("entity.serialoutboundheader.shippinginvoicecode", "zh-HK", "发货单号_hk", "发货单号"),

            // entity.serialoutboundheader.outbounddate
            new CultureLineSeedItem("entity.serialoutboundheader.outbounddate", "en-US", "装车日期_us", "装车日期"),
            // entity.serialoutboundheader.outbounddate
            new CultureLineSeedItem("entity.serialoutboundheader.outbounddate", "ja-JP", "装车日期_jp", "装车日期"),
            // entity.serialoutboundheader.outbounddate
            new CultureLineSeedItem("entity.serialoutboundheader.outbounddate", "zh-CN", "装车日期", "装车日期"),
            // entity.serialoutboundheader.outbounddate
            new CultureLineSeedItem("entity.serialoutboundheader.outbounddate", "zh-HK", "装车日期_hk", "装车日期"),

            // entity.serialoutboundheader.destination
            new CultureLineSeedItem("entity.serialoutboundheader.destination", "en-US", "仕向地_us", "仕向地（选项 TaktModelDestinations/options；DictValue=DestinationCode）"),
            // entity.serialoutboundheader.destination
            new CultureLineSeedItem("entity.serialoutboundheader.destination", "ja-JP", "仕向地_jp", "仕向地（选项 TaktModelDestinations/options；DictValue=DestinationCode）"),
            // entity.serialoutboundheader.destination
            new CultureLineSeedItem("entity.serialoutboundheader.destination", "zh-CN", "仕向地", "仕向地（选项 TaktModelDestinations/options；DictValue=DestinationCode）"),
            // entity.serialoutboundheader.destination
            new CultureLineSeedItem("entity.serialoutboundheader.destination", "zh-HK", "仕向地_hk", "仕向地（选项 TaktModelDestinations/options；DictValue=DestinationCode）"),

            // entity.serialoutboundheader.destinationport
            new CultureLineSeedItem("entity.serialoutboundheader.destinationport", "en-US", "目的地港_us", "目的地港（字典 logistics_serial_destination_port_code；DictValue 为港口/运输编码，如 ACE_AIR、VIE）"),
            // entity.serialoutboundheader.destinationport
            new CultureLineSeedItem("entity.serialoutboundheader.destinationport", "ja-JP", "目的地港_jp", "目的地港（字典 logistics_serial_destination_port_code；DictValue 为港口/运输编码，如 ACE_AIR、VIE）"),
            // entity.serialoutboundheader.destinationport
            new CultureLineSeedItem("entity.serialoutboundheader.destinationport", "zh-CN", "目的地港", "目的地港（字典 logistics_serial_destination_port_code；DictValue 为港口/运输编码，如 ACE_AIR、VIE）"),
            // entity.serialoutboundheader.destinationport
            new CultureLineSeedItem("entity.serialoutboundheader.destinationport", "zh-HK", "目的地港_hk", "目的地港（字典 logistics_serial_destination_port_code；DictValue 为港口/运输编码，如 ACE_AIR、VIE）"),

            // entity.serialoutboundheader.outboundtype
            new CultureLineSeedItem("entity.serialoutboundheader.outboundtype", "en-US", "出库类型_us", "出库类型（字典 logistics_materials_outbound_type；0=销售出库 1=生产领料 2=退货出库 3=调拨出库 4=报废出库 5=序列号出库 6=其他）"),
            // entity.serialoutboundheader.outboundtype
            new CultureLineSeedItem("entity.serialoutboundheader.outboundtype", "ja-JP", "出库类型_jp", "出库类型（字典 logistics_materials_outbound_type；0=销售出库 1=生产领料 2=退货出库 3=调拨出库 4=报废出库 5=序列号出库 6=其他）"),
            // entity.serialoutboundheader.outboundtype
            new CultureLineSeedItem("entity.serialoutboundheader.outboundtype", "zh-CN", "出库类型", "出库类型（字典 logistics_materials_outbound_type；0=销售出库 1=生产领料 2=退货出库 3=调拨出库 4=报废出库 5=序列号出库 6=其他）"),
            // entity.serialoutboundheader.outboundtype
            new CultureLineSeedItem("entity.serialoutboundheader.outboundtype", "zh-HK", "出库类型_hk", "出库类型（字典 logistics_materials_outbound_type；0=销售出库 1=生产领料 2=退货出库 3=调拨出库 4=报废出库 5=序列号出库 6=其他）"),

            // entity.serialoutboundheader.warehousecode
            new CultureLineSeedItem("entity.serialoutboundheader.warehousecode", "en-US", "仓库编码_us", "仓库编码（选项 TaktWarehouseHeaders/options；DictValue=Id）"),
            // entity.serialoutboundheader.warehousecode
            new CultureLineSeedItem("entity.serialoutboundheader.warehousecode", "ja-JP", "仓库编码_jp", "仓库编码（选项 TaktWarehouseHeaders/options；DictValue=Id）"),
            // entity.serialoutboundheader.warehousecode
            new CultureLineSeedItem("entity.serialoutboundheader.warehousecode", "zh-CN", "仓库编码", "仓库编码（选项 TaktWarehouseHeaders/options；DictValue=Id）"),
            // entity.serialoutboundheader.warehousecode
            new CultureLineSeedItem("entity.serialoutboundheader.warehousecode", "zh-HK", "仓库编码_hk", "仓库编码（选项 TaktWarehouseHeaders/options；DictValue=Id）"),

            // entity.serialoutboundheader.locationcode
            new CultureLineSeedItem("entity.serialoutboundheader.locationcode", "en-US", "库位编码_us", "库位编码（选项 TaktWarehouseBinLocations/options；DictValue=Id）"),
            // entity.serialoutboundheader.locationcode
            new CultureLineSeedItem("entity.serialoutboundheader.locationcode", "ja-JP", "库位编码_jp", "库位编码（选项 TaktWarehouseBinLocations/options；DictValue=Id）"),
            // entity.serialoutboundheader.locationcode
            new CultureLineSeedItem("entity.serialoutboundheader.locationcode", "zh-CN", "库位编码", "库位编码（选项 TaktWarehouseBinLocations/options；DictValue=Id）"),
            // entity.serialoutboundheader.locationcode
            new CultureLineSeedItem("entity.serialoutboundheader.locationcode", "zh-HK", "库位编码_hk", "库位编码（选项 TaktWarehouseBinLocations/options；DictValue=Id）"),

            // entity.serialoutboundheader.totalquantity
            new CultureLineSeedItem("entity.serialoutboundheader.totalquantity", "en-US", "总数量_us", "总数量"),
            // entity.serialoutboundheader.totalquantity
            new CultureLineSeedItem("entity.serialoutboundheader.totalquantity", "ja-JP", "总数量_jp", "总数量"),
            // entity.serialoutboundheader.totalquantity
            new CultureLineSeedItem("entity.serialoutboundheader.totalquantity", "zh-CN", "总数量", "总数量"),
            // entity.serialoutboundheader.totalquantity
            new CultureLineSeedItem("entity.serialoutboundheader.totalquantity", "zh-HK", "总数量_hk", "总数量"),

            // entity.serialoutboundheader.lines
            new CultureLineSeedItem("entity.serialoutboundheader.lines", "en-US", "序列号出库明细列表_us", "序列号出库明细列表（主子表关系）"),
            // entity.serialoutboundheader.lines
            new CultureLineSeedItem("entity.serialoutboundheader.lines", "ja-JP", "序列号出库明细列表_jp", "序列号出库明细列表（主子表关系）"),
            // entity.serialoutboundheader.lines
            new CultureLineSeedItem("entity.serialoutboundheader.lines", "zh-CN", "序列号出库明细列表", "序列号出库明细列表（主子表关系）"),
            // entity.serialoutboundheader.lines
            new CultureLineSeedItem("entity.serialoutboundheader.lines", "zh-HK", "序列号出库明细列表_hk", "序列号出库明细列表（主子表关系）"),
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
        cultureLine.ResourceGroup = "Serial";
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
