// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Materials
// 文件名称：TaktWarehouseBinLocationI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：WarehouseBinLocation 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktWarehouseBinLocation 实体国际化翻译种子（键前缀 entity.warehousebinlocation.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktWarehouseBinLocationI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktWarehouseBinLocation 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 warehousebinlocation 实体翻译...", tenantCode);

        foreach (var item in GetWarehouseBinLocationTranslations())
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

        TaktLogger.Information("TaktWarehouseBinLocation 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktWarehouseBinLocation 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.warehousebinlocation._self / entity.warehousebinlocation.{{field}}；ResourceGroup=Materials；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetWarehouseBinLocationTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.warehousebinlocation._self
            new CultureLineSeedItem("entity.warehousebinlocation._self", "en-US", "Warehouse Bin Location Information_us", "实体名称"),
            // entity.warehousebinlocation._self
            new CultureLineSeedItem("entity.warehousebinlocation._self", "ja-JP", "Takt仓库库位子表信息_jp", "实体名称"),
            // entity.warehousebinlocation._self
            new CultureLineSeedItem("entity.warehousebinlocation._self", "zh-CN", "Takt仓库库位子表信息", "实体名称"),
            // entity.warehousebinlocation._self
            new CultureLineSeedItem("entity.warehousebinlocation._self", "zh-HK", "Takt仓库库位子表信息_hk", "实体名称"),

            // entity.warehousebinlocation.warehouseheaderid
            new CultureLineSeedItem("entity.warehousebinlocation.warehouseheaderid", "en-US", "仓库主表ID_us", "仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）"),
            // entity.warehousebinlocation.warehouseheaderid
            new CultureLineSeedItem("entity.warehousebinlocation.warehouseheaderid", "ja-JP", "仓库主表ID_jp", "仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）"),
            // entity.warehousebinlocation.warehouseheaderid
            new CultureLineSeedItem("entity.warehousebinlocation.warehouseheaderid", "zh-CN", "仓库主表ID", "仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）"),
            // entity.warehousebinlocation.warehouseheaderid
            new CultureLineSeedItem("entity.warehousebinlocation.warehouseheaderid", "zh-HK", "仓库主表ID_hk", "仓库主表 ID（选项 TaktWarehouseHeaders/options；DictValue=Id）"),

            // entity.warehousebinlocation.warehousecode
            new CultureLineSeedItem("entity.warehousebinlocation.warehousecode", "en-US", "存货地点编码_us", "仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）"),
            // entity.warehousebinlocation.warehousecode
            new CultureLineSeedItem("entity.warehousebinlocation.warehousecode", "ja-JP", "存货地点编码_jp", "仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）"),
            // entity.warehousebinlocation.warehousecode
            new CultureLineSeedItem("entity.warehousebinlocation.warehousecode", "zh-CN", "存货地点编码", "仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）"),
            // entity.warehousebinlocation.warehousecode
            new CultureLineSeedItem("entity.warehousebinlocation.warehousecode", "zh-HK", "存货地点编码_hk", "仓库编码（冗余；关联 TaktWarehouseHeader.WarehouseCode，选项 TaktWarehouseHeaders/options，DictValue=WarehouseCode）"),

            // entity.warehousebinlocation.linenumber
            new CultureLineSeedItem("entity.warehousebinlocation.linenumber", "en-US", "行号_us", "行号（项号/序号，固定步长=10）"),
            // entity.warehousebinlocation.linenumber
            new CultureLineSeedItem("entity.warehousebinlocation.linenumber", "ja-JP", "行号_jp", "行号（项号/序号，固定步长=10）"),
            // entity.warehousebinlocation.linenumber
            new CultureLineSeedItem("entity.warehousebinlocation.linenumber", "zh-CN", "行号", "行号（项号/序号，固定步长=10）"),
            // entity.warehousebinlocation.linenumber
            new CultureLineSeedItem("entity.warehousebinlocation.linenumber", "zh-HK", "行号_hk", "行号（项号/序号，固定步长=10）"),

            // entity.warehousebinlocation.locationcode
            new CultureLineSeedItem("entity.warehousebinlocation.locationcode", "en-US", "库位编码_us", "库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）"),
            // entity.warehousebinlocation.locationcode
            new CultureLineSeedItem("entity.warehousebinlocation.locationcode", "ja-JP", "库位编码_jp", "库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）"),
            // entity.warehousebinlocation.locationcode
            new CultureLineSeedItem("entity.warehousebinlocation.locationcode", "zh-CN", "库位编码", "库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）"),
            // entity.warehousebinlocation.locationcode
            new CultureLineSeedItem("entity.warehousebinlocation.locationcode", "zh-HK", "库位编码_hk", "库位编码（40，租户+公司+工厂+仓库内唯一；序列号入出库等业务表存此编码；前端表单选择编码规则后自动通过 TaktNumbering 库位编码规则生成并展示，非手输；单据类型菜单：仓库）"),

            // entity.warehousebinlocation.locationname
            new CultureLineSeedItem("entity.warehousebinlocation.locationname", "en-US", "库位名称_us", "库位名称"),
            // entity.warehousebinlocation.locationname
            new CultureLineSeedItem("entity.warehousebinlocation.locationname", "ja-JP", "库位名称_jp", "库位名称"),
            // entity.warehousebinlocation.locationname
            new CultureLineSeedItem("entity.warehousebinlocation.locationname", "zh-CN", "库位名称", "库位名称"),
            // entity.warehousebinlocation.locationname
            new CultureLineSeedItem("entity.warehousebinlocation.locationname", "zh-HK", "库位名称_hk", "库位名称"),

            // entity.warehousebinlocation.locationtype
            new CultureLineSeedItem("entity.warehousebinlocation.locationtype", "en-US", "库位类型_us", "库位类型（字典 logistics_materials_bin_location_type）"),
            // entity.warehousebinlocation.locationtype
            new CultureLineSeedItem("entity.warehousebinlocation.locationtype", "ja-JP", "库位类型_jp", "库位类型（字典 logistics_materials_bin_location_type）"),
            // entity.warehousebinlocation.locationtype
            new CultureLineSeedItem("entity.warehousebinlocation.locationtype", "zh-CN", "库位类型", "库位类型（字典 logistics_materials_bin_location_type）"),
            // entity.warehousebinlocation.locationtype
            new CultureLineSeedItem("entity.warehousebinlocation.locationtype", "zh-HK", "库位类型_hk", "库位类型（字典 logistics_materials_bin_location_type）"),

            // entity.warehousebinlocation.isbuiltin
            new CultureLineSeedItem("entity.warehousebinlocation.isbuiltin", "en-US", "内置_us", "内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）"),
            // entity.warehousebinlocation.isbuiltin
            new CultureLineSeedItem("entity.warehousebinlocation.isbuiltin", "ja-JP", "内置_jp", "内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）"),
            // entity.warehousebinlocation.isbuiltin
            new CultureLineSeedItem("entity.warehousebinlocation.isbuiltin", "zh-CN", "内置", "内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）"),
            // entity.warehousebinlocation.isbuiltin
            new CultureLineSeedItem("entity.warehousebinlocation.isbuiltin", "zh-HK", "内置_hk", "内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）"),

            // entity.warehousebinlocation.isobsolete
            new CultureLineSeedItem("entity.warehousebinlocation.isobsolete", "en-US", "是否作废_us", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.warehousebinlocation.isobsolete
            new CultureLineSeedItem("entity.warehousebinlocation.isobsolete", "ja-JP", "是否作废_jp", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.warehousebinlocation.isobsolete
            new CultureLineSeedItem("entity.warehousebinlocation.isobsolete", "zh-CN", "是否作废", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),
            // entity.warehousebinlocation.isobsolete
            new CultureLineSeedItem("entity.warehousebinlocation.isobsolete", "zh-HK", "是否作废_hk", "是否作废（字典 sys_yes_no；0=否 1=是；编辑移除子行时标记作废）"),

            // entity.warehousebinlocation.warehouseheader
            new CultureLineSeedItem("entity.warehousebinlocation.warehouseheader", "en-US", "所属仓库主表_us", "所属仓库主表（主子表关系）"),
            // entity.warehousebinlocation.warehouseheader
            new CultureLineSeedItem("entity.warehousebinlocation.warehouseheader", "ja-JP", "所属仓库主表_jp", "所属仓库主表（主子表关系）"),
            // entity.warehousebinlocation.warehouseheader
            new CultureLineSeedItem("entity.warehousebinlocation.warehouseheader", "zh-CN", "所属仓库主表", "所属仓库主表（主子表关系）"),
            // entity.warehousebinlocation.warehouseheader
            new CultureLineSeedItem("entity.warehousebinlocation.warehouseheader", "zh-HK", "所属仓库主表_hk", "所属仓库主表（主子表关系）"),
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
