// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Materials
// 文件名称：TaktWarehouseHeaderI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：WarehouseHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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
/// TaktWarehouseHeader 实体国际化翻译种子（键前缀 entity.warehouseheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktWarehouseHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktWarehouseHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 warehouseheader 实体翻译...", tenantCode);

        foreach (var item in GetWarehouseHeaderTranslations())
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

        TaktLogger.Information("TaktWarehouseHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktWarehouseHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.warehouseheader._self / entity.warehouseheader.{{field}}；ResourceGroup=Materials；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetWarehouseHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.warehouseheader._self
            new CultureLineSeedItem("entity.warehouseheader._self", "en-US", "Warehouse Header Information_us", "实体名称"),
            // entity.warehouseheader._self
            new CultureLineSeedItem("entity.warehouseheader._self", "ja-JP", "Takt仓库主数据主表信息_jp", "实体名称"),
            // entity.warehouseheader._self
            new CultureLineSeedItem("entity.warehouseheader._self", "zh-CN", "Takt仓库主数据主表信息", "实体名称"),
            // entity.warehouseheader._self
            new CultureLineSeedItem("entity.warehouseheader._self", "zh-HK", "Takt仓库主数据主表信息_hk", "实体名称"),

            // entity.warehouseheader.warehousecode
            new CultureLineSeedItem("entity.warehouseheader.warehousecode", "en-US", "存货地点编码_us", "存货地点编码（4位，租户+公司+工厂内唯一；业务表冗余存此编码）"),
            // entity.warehouseheader.warehousecode
            new CultureLineSeedItem("entity.warehouseheader.warehousecode", "ja-JP", "存货地点编码_jp", "存货地点编码（4位，租户+公司+工厂内唯一；业务表冗余存此编码）"),
            // entity.warehouseheader.warehousecode
            new CultureLineSeedItem("entity.warehouseheader.warehousecode", "zh-CN", "存货地点编码", "存货地点编码（4位，租户+公司+工厂内唯一；业务表冗余存此编码）"),
            // entity.warehouseheader.warehousecode
            new CultureLineSeedItem("entity.warehouseheader.warehousecode", "zh-HK", "存货地点编码_hk", "存货地点编码（4位，租户+公司+工厂内唯一；业务表冗余存此编码）"),

            // entity.warehouseheader.warehousename
            new CultureLineSeedItem("entity.warehouseheader.warehousename", "en-US", "仓库名称_us", "仓库名称"),
            // entity.warehouseheader.warehousename
            new CultureLineSeedItem("entity.warehouseheader.warehousename", "ja-JP", "仓库名称_jp", "仓库名称"),
            // entity.warehouseheader.warehousename
            new CultureLineSeedItem("entity.warehouseheader.warehousename", "zh-CN", "仓库名称", "仓库名称"),
            // entity.warehouseheader.warehousename
            new CultureLineSeedItem("entity.warehouseheader.warehousename", "zh-HK", "仓库名称_hk", "仓库名称"),

            // entity.warehouseheader.warehouseshortname
            new CultureLineSeedItem("entity.warehouseheader.warehouseshortname", "en-US", "仓库简称_us", "仓库简称"),
            // entity.warehouseheader.warehouseshortname
            new CultureLineSeedItem("entity.warehouseheader.warehouseshortname", "ja-JP", "仓库简称_jp", "仓库简称"),
            // entity.warehouseheader.warehouseshortname
            new CultureLineSeedItem("entity.warehouseheader.warehouseshortname", "zh-CN", "仓库简称", "仓库简称"),
            // entity.warehouseheader.warehouseshortname
            new CultureLineSeedItem("entity.warehouseheader.warehouseshortname", "zh-HK", "仓库简称_hk", "仓库简称"),

            // entity.warehouseheader.address
            new CultureLineSeedItem("entity.warehouseheader.address", "en-US", "仓库地址_us", "仓库地址（address）"),
            // entity.warehouseheader.address
            new CultureLineSeedItem("entity.warehouseheader.address", "ja-JP", "仓库地址_jp", "仓库地址（address）"),
            // entity.warehouseheader.address
            new CultureLineSeedItem("entity.warehouseheader.address", "zh-CN", "仓库地址", "仓库地址（address）"),
            // entity.warehouseheader.address
            new CultureLineSeedItem("entity.warehouseheader.address", "zh-HK", "仓库地址_hk", "仓库地址（address）"),

            // entity.warehouseheader.contactperson
            new CultureLineSeedItem("entity.warehouseheader.contactperson", "en-US", "联系人_us", "联系人（contact_person）"),
            // entity.warehouseheader.contactperson
            new CultureLineSeedItem("entity.warehouseheader.contactperson", "ja-JP", "联系人_jp", "联系人（contact_person）"),
            // entity.warehouseheader.contactperson
            new CultureLineSeedItem("entity.warehouseheader.contactperson", "zh-CN", "联系人", "联系人（contact_person）"),
            // entity.warehouseheader.contactperson
            new CultureLineSeedItem("entity.warehouseheader.contactperson", "zh-HK", "联系人_hk", "联系人（contact_person）"),

            // entity.warehouseheader.contactphone
            new CultureLineSeedItem("entity.warehouseheader.contactphone", "en-US", "联系电话_us", "联系电话（contact_phone）"),
            // entity.warehouseheader.contactphone
            new CultureLineSeedItem("entity.warehouseheader.contactphone", "ja-JP", "联系电话_jp", "联系电话（contact_phone）"),
            // entity.warehouseheader.contactphone
            new CultureLineSeedItem("entity.warehouseheader.contactphone", "zh-CN", "联系电话", "联系电话（contact_phone）"),
            // entity.warehouseheader.contactphone
            new CultureLineSeedItem("entity.warehouseheader.contactphone", "zh-HK", "联系电话_hk", "联系电话（contact_phone）"),

            // entity.warehouseheader.manageruserid
            new CultureLineSeedItem("entity.warehouseheader.manageruserid", "en-US", "仓库负责人ID_us", "仓库负责人（选项 TaktUsers/options；DictValue=Id）"),
            // entity.warehouseheader.manageruserid
            new CultureLineSeedItem("entity.warehouseheader.manageruserid", "ja-JP", "仓库负责人ID_jp", "仓库负责人（选项 TaktUsers/options；DictValue=Id）"),
            // entity.warehouseheader.manageruserid
            new CultureLineSeedItem("entity.warehouseheader.manageruserid", "zh-CN", "仓库负责人ID", "仓库负责人（选项 TaktUsers/options；DictValue=Id）"),
            // entity.warehouseheader.manageruserid
            new CultureLineSeedItem("entity.warehouseheader.manageruserid", "zh-HK", "仓库负责人ID_hk", "仓库负责人（选项 TaktUsers/options；DictValue=Id）"),

            // entity.warehouseheader.managerusername
            new CultureLineSeedItem("entity.warehouseheader.managerusername", "en-US", "仓库负责人姓名_us", "仓库负责人姓名（冗余：按 ManagerUserId 取 TaktUser.UserName 联动）"),
            // entity.warehouseheader.managerusername
            new CultureLineSeedItem("entity.warehouseheader.managerusername", "ja-JP", "仓库负责人姓名_jp", "仓库负责人姓名（冗余：按 ManagerUserId 取 TaktUser.UserName 联动）"),
            // entity.warehouseheader.managerusername
            new CultureLineSeedItem("entity.warehouseheader.managerusername", "zh-CN", "仓库负责人姓名", "仓库负责人姓名（冗余：按 ManagerUserId 取 TaktUser.UserName 联动）"),
            // entity.warehouseheader.managerusername
            new CultureLineSeedItem("entity.warehouseheader.managerusername", "zh-HK", "仓库负责人姓名_hk", "仓库负责人姓名（冗余：按 ManagerUserId 取 TaktUser.UserName 联动）"),

            // entity.warehouseheader.isvirtual
            new CultureLineSeedItem("entity.warehouseheader.isvirtual", "en-US", "虚拟仓_us", "虚拟仓（is_virtual；字典 sys_yes_no；0=实体仓，1=虚拟仓）"),
            // entity.warehouseheader.isvirtual
            new CultureLineSeedItem("entity.warehouseheader.isvirtual", "ja-JP", "虚拟仓_jp", "虚拟仓（is_virtual；字典 sys_yes_no；0=实体仓，1=虚拟仓）"),
            // entity.warehouseheader.isvirtual
            new CultureLineSeedItem("entity.warehouseheader.isvirtual", "zh-CN", "虚拟仓", "虚拟仓（is_virtual；字典 sys_yes_no；0=实体仓，1=虚拟仓）"),
            // entity.warehouseheader.isvirtual
            new CultureLineSeedItem("entity.warehouseheader.isvirtual", "zh-HK", "虚拟仓_hk", "虚拟仓（is_virtual；字典 sys_yes_no；0=实体仓，1=虚拟仓）"),

            // entity.warehouseheader.warehousetype
            new CultureLineSeedItem("entity.warehouseheader.warehousetype", "en-US", "仓库类型_us", "仓库类型（字典 logistics_materials_warehouse_type；0=原材料仓，1=半成品仓，2=成品仓，3=不良品仓，4=外协仓，5=其他）"),
            // entity.warehouseheader.warehousetype
            new CultureLineSeedItem("entity.warehouseheader.warehousetype", "ja-JP", "仓库类型_jp", "仓库类型（字典 logistics_materials_warehouse_type；0=原材料仓，1=半成品仓，2=成品仓，3=不良品仓，4=外协仓，5=其他）"),
            // entity.warehouseheader.warehousetype
            new CultureLineSeedItem("entity.warehouseheader.warehousetype", "zh-CN", "仓库类型", "仓库类型（字典 logistics_materials_warehouse_type；0=原材料仓，1=半成品仓，2=成品仓，3=不良品仓，4=外协仓，5=其他）"),
            // entity.warehouseheader.warehousetype
            new CultureLineSeedItem("entity.warehouseheader.warehousetype", "zh-HK", "仓库类型_hk", "仓库类型（字典 logistics_materials_warehouse_type；0=原材料仓，1=半成品仓，2=成品仓，3=不良品仓，4=外协仓，5=其他）"),

            // entity.warehouseheader.isbuiltin
            new CultureLineSeedItem("entity.warehouseheader.isbuiltin", "en-US", "内置_us", "内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）"),
            // entity.warehouseheader.isbuiltin
            new CultureLineSeedItem("entity.warehouseheader.isbuiltin", "ja-JP", "内置_jp", "内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）"),
            // entity.warehouseheader.isbuiltin
            new CultureLineSeedItem("entity.warehouseheader.isbuiltin", "zh-CN", "内置", "内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）"),
            // entity.warehouseheader.isbuiltin
            new CultureLineSeedItem("entity.warehouseheader.isbuiltin", "zh-HK", "内置_hk", "内置（字典 sys_yes_no；1=是，0=否；内置记录禁止删除）"),

            // entity.warehouseheader.sortorder
            new CultureLineSeedItem("entity.warehouseheader.sortorder", "en-US", "排序号_us", "排序号（回填）（越小越靠前）"),
            // entity.warehouseheader.sortorder
            new CultureLineSeedItem("entity.warehouseheader.sortorder", "ja-JP", "排序号_jp", "排序号（回填）（越小越靠前）"),
            // entity.warehouseheader.sortorder
            new CultureLineSeedItem("entity.warehouseheader.sortorder", "zh-CN", "排序号", "排序号（回填）（越小越靠前）"),
            // entity.warehouseheader.sortorder
            new CultureLineSeedItem("entity.warehouseheader.sortorder", "zh-HK", "排序号_hk", "排序号（回填）（越小越靠前）"),

            // entity.warehouseheader.warehousestatus
            new CultureLineSeedItem("entity.warehouseheader.warehousestatus", "en-US", "仓库状态_us", "仓库状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),
            // entity.warehouseheader.warehousestatus
            new CultureLineSeedItem("entity.warehouseheader.warehousestatus", "ja-JP", "仓库状态_jp", "仓库状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),
            // entity.warehouseheader.warehousestatus
            new CultureLineSeedItem("entity.warehouseheader.warehousestatus", "zh-CN", "仓库状态", "仓库状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),
            // entity.warehouseheader.warehousestatus
            new CultureLineSeedItem("entity.warehouseheader.warehousestatus", "zh-HK", "仓库状态_hk", "仓库状态（字典 sys_normal_disable；0=禁用，1=启用，2=锁定）"),

            // entity.warehouseheader.binlocations
            new CultureLineSeedItem("entity.warehouseheader.binlocations", "en-US", "库位列表_us", "库位列表（主子表关系；TaktWarehouseBinLocation）"),
            // entity.warehouseheader.binlocations
            new CultureLineSeedItem("entity.warehouseheader.binlocations", "ja-JP", "库位列表_jp", "库位列表（主子表关系；TaktWarehouseBinLocation）"),
            // entity.warehouseheader.binlocations
            new CultureLineSeedItem("entity.warehouseheader.binlocations", "zh-CN", "库位列表", "库位列表（主子表关系；TaktWarehouseBinLocation）"),
            // entity.warehouseheader.binlocations
            new CultureLineSeedItem("entity.warehouseheader.binlocations", "zh-HK", "库位列表_hk", "库位列表（主子表关系；TaktWarehouseBinLocation）"),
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
