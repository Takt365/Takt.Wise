// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Maintenance
// 文件名称：TaktEquipmentI18nSeedData.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：Equipment 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Logistics.Maintenance;

/// <summary>
/// TaktEquipment 实体国际化翻译种子（键前缀 entity.equipment.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktEquipmentI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktEquipment 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 equipment 实体翻译...", tenantCode);

        foreach (var item in GetEquipmentTranslations())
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

        TaktLogger.Information("TaktEquipment 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktEquipment 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.equipment._self / entity.equipment.{{field}}；ResourceGroup=Maintenance；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetEquipmentTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.equipment._self
            new CultureLineSeedItem("entity.equipment._self", "en-US", "Equipment Information_us", "实体名称"),
            // entity.equipment._self
            new CultureLineSeedItem("entity.equipment._self", "ja-JP", "Takt工厂设备信息_jp", "实体名称"),
            // entity.equipment._self
            new CultureLineSeedItem("entity.equipment._self", "zh-CN", "Takt工厂设备信息", "实体名称"),
            // entity.equipment._self
            new CultureLineSeedItem("entity.equipment._self", "zh-HK", "Takt工厂设备信息_hk", "实体名称"),

            // entity.equipment.equipcode
            new CultureLineSeedItem("entity.equipment.equipcode", "en-US", "设备编码_us", "设备编码（唯一索引：租户+公司+工厂内唯一，见 ix_equipment_code_unique；前端表单选择编码规则后自动通过 TaktNumbering 设备编码规则生成并展示，非手输；单据类型菜单：设备信息）"),
            // entity.equipment.equipcode
            new CultureLineSeedItem("entity.equipment.equipcode", "ja-JP", "设备编码_jp", "设备编码（唯一索引：租户+公司+工厂内唯一，见 ix_equipment_code_unique；前端表单选择编码规则后自动通过 TaktNumbering 设备编码规则生成并展示，非手输；单据类型菜单：设备信息）"),
            // entity.equipment.equipcode
            new CultureLineSeedItem("entity.equipment.equipcode", "zh-CN", "设备编码", "设备编码（唯一索引：租户+公司+工厂内唯一，见 ix_equipment_code_unique；前端表单选择编码规则后自动通过 TaktNumbering 设备编码规则生成并展示，非手输；单据类型菜单：设备信息）"),
            // entity.equipment.equipcode
            new CultureLineSeedItem("entity.equipment.equipcode", "zh-HK", "设备编码_hk", "设备编码（唯一索引：租户+公司+工厂内唯一，见 ix_equipment_code_unique；前端表单选择编码规则后自动通过 TaktNumbering 设备编码规则生成并展示，非手输；单据类型菜单：设备信息）"),

            // entity.equipment.name
            new CultureLineSeedItem("entity.equipment.name", "en-US", "设备名称_us", "设备名称"),
            // entity.equipment.name
            new CultureLineSeedItem("entity.equipment.name", "ja-JP", "设备名称_jp", "设备名称"),
            // entity.equipment.name
            new CultureLineSeedItem("entity.equipment.name", "zh-CN", "设备名称", "设备名称"),
            // entity.equipment.name
            new CultureLineSeedItem("entity.equipment.name", "zh-HK", "设备名称_hk", "设备名称"),

            // entity.equipment.isfixedasset
            new CultureLineSeedItem("entity.equipment.isfixedasset", "en-US", "是否固定资产_us", "是否固定资产（字典 sys_yes_no；0=否 1=是；为 1 时应关联 TaktAsset）"),
            // entity.equipment.isfixedasset
            new CultureLineSeedItem("entity.equipment.isfixedasset", "ja-JP", "是否固定资产_jp", "是否固定资产（字典 sys_yes_no；0=否 1=是；为 1 时应关联 TaktAsset）"),
            // entity.equipment.isfixedasset
            new CultureLineSeedItem("entity.equipment.isfixedasset", "zh-CN", "是否固定资产", "是否固定资产（字典 sys_yes_no；0=否 1=是；为 1 时应关联 TaktAsset）"),
            // entity.equipment.isfixedasset
            new CultureLineSeedItem("entity.equipment.isfixedasset", "zh-HK", "是否固定资产_hk", "是否固定资产（字典 sys_yes_no；0=否 1=是；为 1 时应关联 TaktAsset）"),

            // entity.equipment.assetid
            new CultureLineSeedItem("entity.equipment.assetid", "en-US", "固定资产ID_us", "固定资产 ID（选项 TaktAssets/options；DictValue=Id；非固定资产可空）"),
            // entity.equipment.assetid
            new CultureLineSeedItem("entity.equipment.assetid", "ja-JP", "固定资产ID_jp", "固定资产 ID（选项 TaktAssets/options；DictValue=Id；非固定资产可空）"),
            // entity.equipment.assetid
            new CultureLineSeedItem("entity.equipment.assetid", "zh-CN", "固定资产ID", "固定资产 ID（选项 TaktAssets/options；DictValue=Id；非固定资产可空）"),
            // entity.equipment.assetid
            new CultureLineSeedItem("entity.equipment.assetid", "zh-HK", "固定资产ID_hk", "固定资产 ID（选项 TaktAssets/options；DictValue=Id；非固定资产可空）"),

            // entity.equipment.assetcode
            new CultureLineSeedItem("entity.equipment.assetcode", "en-US", "资产代码_us", "资产代码（冗余：按 AssetId 取 TaktAsset.AssetCode 联动；Length 与 TaktAsset.AssetCode 对齐）"),
            // entity.equipment.assetcode
            new CultureLineSeedItem("entity.equipment.assetcode", "ja-JP", "资产代码_jp", "资产代码（冗余：按 AssetId 取 TaktAsset.AssetCode 联动；Length 与 TaktAsset.AssetCode 对齐）"),
            // entity.equipment.assetcode
            new CultureLineSeedItem("entity.equipment.assetcode", "zh-CN", "资产代码", "资产代码（冗余：按 AssetId 取 TaktAsset.AssetCode 联动；Length 与 TaktAsset.AssetCode 对齐）"),
            // entity.equipment.assetcode
            new CultureLineSeedItem("entity.equipment.assetcode", "zh-HK", "资产代码_hk", "资产代码（冗余：按 AssetId 取 TaktAsset.AssetCode 联动；Length 与 TaktAsset.AssetCode 对齐）"),

            // entity.equipment.assetname
            new CultureLineSeedItem("entity.equipment.assetname", "en-US", "资产名称_us", "资产名称（冗余：按 AssetId 取 TaktAsset.AssetName 联动）"),
            // entity.equipment.assetname
            new CultureLineSeedItem("entity.equipment.assetname", "ja-JP", "资产名称_jp", "资产名称（冗余：按 AssetId 取 TaktAsset.AssetName 联动）"),
            // entity.equipment.assetname
            new CultureLineSeedItem("entity.equipment.assetname", "zh-CN", "资产名称", "资产名称（冗余：按 AssetId 取 TaktAsset.AssetName 联动）"),
            // entity.equipment.assetname
            new CultureLineSeedItem("entity.equipment.assetname", "zh-HK", "资产名称_hk", "资产名称（冗余：按 AssetId 取 TaktAsset.AssetName 联动）"),

            // entity.equipment.type
            new CultureLineSeedItem("entity.equipment.type", "en-US", "登录设备_us", "登录设备（0=生产设备，1=检测设备，2=辅助设备，3=办公设备，4=其他设备）"),
            // entity.equipment.type
            new CultureLineSeedItem("entity.equipment.type", "ja-JP", "登录设备_jp", "登录设备（0=生产设备，1=检测设备，2=辅助设备，3=办公设备，4=其他设备）"),
            // entity.equipment.type
            new CultureLineSeedItem("entity.equipment.type", "zh-CN", "登录设备", "登录设备（0=生产设备，1=检测设备，2=辅助设备，3=办公设备，4=其他设备）"),
            // entity.equipment.type
            new CultureLineSeedItem("entity.equipment.type", "zh-HK", "登录设备_hk", "登录设备（0=生产设备，1=检测设备，2=辅助设备，3=办公设备，4=其他设备）"),

            // entity.equipment.model
            new CultureLineSeedItem("entity.equipment.model", "en-US", "设备型号_us", "设备型号"),
            // entity.equipment.model
            new CultureLineSeedItem("entity.equipment.model", "ja-JP", "设备型号_jp", "设备型号"),
            // entity.equipment.model
            new CultureLineSeedItem("entity.equipment.model", "zh-CN", "设备型号", "设备型号"),
            // entity.equipment.model
            new CultureLineSeedItem("entity.equipment.model", "zh-HK", "设备型号_hk", "设备型号"),

            // entity.equipment.equipspecification
            new CultureLineSeedItem("entity.equipment.equipspecification", "en-US", "设备规格_us", "设备规格"),
            // entity.equipment.equipspecification
            new CultureLineSeedItem("entity.equipment.equipspecification", "ja-JP", "设备规格_jp", "设备规格"),
            // entity.equipment.equipspecification
            new CultureLineSeedItem("entity.equipment.equipspecification", "zh-CN", "设备规格", "设备规格"),
            // entity.equipment.equipspecification
            new CultureLineSeedItem("entity.equipment.equipspecification", "zh-HK", "设备规格_hk", "设备规格"),

            // entity.equipment.equipbrand
            new CultureLineSeedItem("entity.equipment.equipbrand", "en-US", "设备品牌_us", "设备品牌"),
            // entity.equipment.equipbrand
            new CultureLineSeedItem("entity.equipment.equipbrand", "ja-JP", "设备品牌_jp", "设备品牌"),
            // entity.equipment.equipbrand
            new CultureLineSeedItem("entity.equipment.equipbrand", "zh-CN", "设备品牌", "设备品牌"),
            // entity.equipment.equipbrand
            new CultureLineSeedItem("entity.equipment.equipbrand", "zh-HK", "设备品牌_hk", "设备品牌"),

            // entity.equipment.manufacturer
            new CultureLineSeedItem("entity.equipment.manufacturer", "en-US", "制造商_us", "制造商"),
            // entity.equipment.manufacturer
            new CultureLineSeedItem("entity.equipment.manufacturer", "ja-JP", "制造商_jp", "制造商"),
            // entity.equipment.manufacturer
            new CultureLineSeedItem("entity.equipment.manufacturer", "zh-CN", "制造商", "制造商"),
            // entity.equipment.manufacturer
            new CultureLineSeedItem("entity.equipment.manufacturer", "zh-HK", "制造商_hk", "制造商"),

            // entity.equipment.dealerby
            new CultureLineSeedItem("entity.equipment.dealerby", "en-US", "经销商_us", "经销商"),
            // entity.equipment.dealerby
            new CultureLineSeedItem("entity.equipment.dealerby", "ja-JP", "经销商_jp", "经销商"),
            // entity.equipment.dealerby
            new CultureLineSeedItem("entity.equipment.dealerby", "zh-CN", "经销商", "经销商"),
            // entity.equipment.dealerby
            new CultureLineSeedItem("entity.equipment.dealerby", "zh-HK", "经销商_hk", "经销商"),

            // entity.equipment.serialnumber
            new CultureLineSeedItem("entity.equipment.serialnumber", "en-US", "序列号_us", "序列号/出厂编码"),
            // entity.equipment.serialnumber
            new CultureLineSeedItem("entity.equipment.serialnumber", "ja-JP", "序列号_jp", "序列号/出厂编码"),
            // entity.equipment.serialnumber
            new CultureLineSeedItem("entity.equipment.serialnumber", "zh-CN", "序列号", "序列号/出厂编码"),
            // entity.equipment.serialnumber
            new CultureLineSeedItem("entity.equipment.serialnumber", "zh-HK", "序列号_hk", "序列号/出厂编码"),

            // entity.equipment.workshopby
            new CultureLineSeedItem("entity.equipment.workshopby", "en-US", "所属车间_us", "所属车间"),
            // entity.equipment.workshopby
            new CultureLineSeedItem("entity.equipment.workshopby", "ja-JP", "所属车间_jp", "所属车间"),
            // entity.equipment.workshopby
            new CultureLineSeedItem("entity.equipment.workshopby", "zh-CN", "所属车间", "所属车间"),
            // entity.equipment.workshopby
            new CultureLineSeedItem("entity.equipment.workshopby", "zh-HK", "所属车间_hk", "所属车间"),

            // entity.equipment.productionlineby
            new CultureLineSeedItem("entity.equipment.productionlineby", "en-US", "所属产线_us", "所属产线"),
            // entity.equipment.productionlineby
            new CultureLineSeedItem("entity.equipment.productionlineby", "ja-JP", "所属产线_jp", "所属产线"),
            // entity.equipment.productionlineby
            new CultureLineSeedItem("entity.equipment.productionlineby", "zh-CN", "所属产线", "所属产线"),
            // entity.equipment.productionlineby
            new CultureLineSeedItem("entity.equipment.productionlineby", "zh-HK", "所属产线_hk", "所属产线"),

            // entity.equipment.workstationby
            new CultureLineSeedItem("entity.equipment.workstationby", "en-US", "所属工位_us", "所属工位"),
            // entity.equipment.workstationby
            new CultureLineSeedItem("entity.equipment.workstationby", "ja-JP", "所属工位_jp", "所属工位"),
            // entity.equipment.workstationby
            new CultureLineSeedItem("entity.equipment.workstationby", "zh-CN", "所属工位", "所属工位"),
            // entity.equipment.workstationby
            new CultureLineSeedItem("entity.equipment.workstationby", "zh-HK", "所属工位_hk", "所属工位"),

            // entity.equipment.deptid
            new CultureLineSeedItem("entity.equipment.deptid", "en-US", "所属部门ID_us", "所属部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.equipment.deptid
            new CultureLineSeedItem("entity.equipment.deptid", "ja-JP", "所属部门ID_jp", "所属部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.equipment.deptid
            new CultureLineSeedItem("entity.equipment.deptid", "zh-CN", "所属部门ID", "所属部门（选项 TaktDepts/tree-options；DictValue=Id）"),
            // entity.equipment.deptid
            new CultureLineSeedItem("entity.equipment.deptid", "zh-HK", "所属部门ID_hk", "所属部门（选项 TaktDepts/tree-options；DictValue=Id）"),

            // entity.equipment.deptname
            new CultureLineSeedItem("entity.equipment.deptname", "en-US", "所属部门名称_us", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.equipment.deptname
            new CultureLineSeedItem("entity.equipment.deptname", "ja-JP", "所属部门名称_jp", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.equipment.deptname
            new CultureLineSeedItem("entity.equipment.deptname", "zh-CN", "所属部门名称", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),
            // entity.equipment.deptname
            new CultureLineSeedItem("entity.equipment.deptname", "zh-HK", "所属部门名称_hk", "所属部门名称（冗余：按 DeptId 取 TaktDept.DeptName1 联动）"),

            // entity.equipment.placementlocation
            new CultureLineSeedItem("entity.equipment.placementlocation", "en-US", "安置位置_us", "安置位置（物理场所 Placement Location；详细位置描述；≠ 物料库位 BinLocation）"),
            // entity.equipment.placementlocation
            new CultureLineSeedItem("entity.equipment.placementlocation", "ja-JP", "安置位置_jp", "安置位置（物理场所 Placement Location；详细位置描述；≠ 物料库位 BinLocation）"),
            // entity.equipment.placementlocation
            new CultureLineSeedItem("entity.equipment.placementlocation", "zh-CN", "安置位置", "安置位置（物理场所 Placement Location；详细位置描述；≠ 物料库位 BinLocation）"),
            // entity.equipment.placementlocation
            new CultureLineSeedItem("entity.equipment.placementlocation", "zh-HK", "安置位置_hk", "安置位置（物理场所 Placement Location；详细位置描述；≠ 物料库位 BinLocation）"),

            // entity.equipment.responsibleuserid
            new CultureLineSeedItem("entity.equipment.responsibleuserid", "en-US", "负责人用户ID_us", "负责人（选项 TaktUsers/options；DictValue=Id）"),
            // entity.equipment.responsibleuserid
            new CultureLineSeedItem("entity.equipment.responsibleuserid", "ja-JP", "负责人用户ID_jp", "负责人（选项 TaktUsers/options；DictValue=Id）"),
            // entity.equipment.responsibleuserid
            new CultureLineSeedItem("entity.equipment.responsibleuserid", "zh-CN", "负责人用户ID", "负责人（选项 TaktUsers/options；DictValue=Id）"),
            // entity.equipment.responsibleuserid
            new CultureLineSeedItem("entity.equipment.responsibleuserid", "zh-HK", "负责人用户ID_hk", "负责人（选项 TaktUsers/options；DictValue=Id）"),

            // entity.equipment.responsibleusername
            new CultureLineSeedItem("entity.equipment.responsibleusername", "en-US", "负责人名称_us", "负责人名称（冗余：按 ResponsibleUserId 取 TaktUser.UserName 联动）"),
            // entity.equipment.responsibleusername
            new CultureLineSeedItem("entity.equipment.responsibleusername", "ja-JP", "负责人名称_jp", "负责人名称（冗余：按 ResponsibleUserId 取 TaktUser.UserName 联动）"),
            // entity.equipment.responsibleusername
            new CultureLineSeedItem("entity.equipment.responsibleusername", "zh-CN", "负责人名称", "负责人名称（冗余：按 ResponsibleUserId 取 TaktUser.UserName 联动）"),
            // entity.equipment.responsibleusername
            new CultureLineSeedItem("entity.equipment.responsibleusername", "zh-HK", "负责人名称_hk", "负责人名称（冗余：按 ResponsibleUserId 取 TaktUser.UserName 联动）"),

            // entity.equipment.operatoremployeeid
            new CultureLineSeedItem("entity.equipment.operatoremployeeid", "en-US", "操作人员工ID_us", "操作人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.equipment.operatoremployeeid
            new CultureLineSeedItem("entity.equipment.operatoremployeeid", "ja-JP", "操作人员工ID_jp", "操作人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.equipment.operatoremployeeid
            new CultureLineSeedItem("entity.equipment.operatoremployeeid", "zh-CN", "操作人员工ID", "操作人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),
            // entity.equipment.operatoremployeeid
            new CultureLineSeedItem("entity.equipment.operatoremployeeid", "zh-HK", "操作人员工ID_hk", "操作人（选项 TaktEmployeeHeaders/options；DictValue=Id）"),

            // entity.equipment.operatoremployeename
            new CultureLineSeedItem("entity.equipment.operatoremployeename", "en-US", "操作人名称_us", "操作人名称（冗余：按 OperatorEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.equipment.operatoremployeename
            new CultureLineSeedItem("entity.equipment.operatoremployeename", "ja-JP", "操作人名称_jp", "操作人名称（冗余：按 OperatorEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.equipment.operatoremployeename
            new CultureLineSeedItem("entity.equipment.operatoremployeename", "zh-CN", "操作人名称", "操作人名称（冗余：按 OperatorEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),
            // entity.equipment.operatoremployeename
            new CultureLineSeedItem("entity.equipment.operatoremployeename", "zh-HK", "操作人名称_hk", "操作人名称（冗余：按 OperatorEmployeeId 取 TaktEmployeeHeader.EmployeeName 联动）"),

            // entity.equipment.purchasedate
            new CultureLineSeedItem("entity.equipment.purchasedate", "en-US", "购买日期_us", "购买日期"),
            // entity.equipment.purchasedate
            new CultureLineSeedItem("entity.equipment.purchasedate", "ja-JP", "购买日期_jp", "购买日期"),
            // entity.equipment.purchasedate
            new CultureLineSeedItem("entity.equipment.purchasedate", "zh-CN", "购买日期", "购买日期"),
            // entity.equipment.purchasedate
            new CultureLineSeedItem("entity.equipment.purchasedate", "zh-HK", "购买日期_hk", "购买日期"),

            // entity.equipment.installationdate
            new CultureLineSeedItem("entity.equipment.installationdate", "en-US", "安装日期_us", "安装日期"),
            // entity.equipment.installationdate
            new CultureLineSeedItem("entity.equipment.installationdate", "ja-JP", "安装日期_jp", "安装日期"),
            // entity.equipment.installationdate
            new CultureLineSeedItem("entity.equipment.installationdate", "zh-CN", "安装日期", "安装日期"),
            // entity.equipment.installationdate
            new CultureLineSeedItem("entity.equipment.installationdate", "zh-HK", "安装日期_hk", "安装日期"),

            // entity.equipment.startdate
            new CultureLineSeedItem("entity.equipment.startdate", "en-US", "启用日期_us", "启用日期"),
            // entity.equipment.startdate
            new CultureLineSeedItem("entity.equipment.startdate", "ja-JP", "启用日期_jp", "启用日期"),
            // entity.equipment.startdate
            new CultureLineSeedItem("entity.equipment.startdate", "zh-CN", "启用日期", "启用日期"),
            // entity.equipment.startdate
            new CultureLineSeedItem("entity.equipment.startdate", "zh-HK", "启用日期_hk", "启用日期"),

            // entity.equipment.warrantystartdate
            new CultureLineSeedItem("entity.equipment.warrantystartdate", "en-US", "保修开始日期_us", "保修开始日期"),
            // entity.equipment.warrantystartdate
            new CultureLineSeedItem("entity.equipment.warrantystartdate", "ja-JP", "保修开始日期_jp", "保修开始日期"),
            // entity.equipment.warrantystartdate
            new CultureLineSeedItem("entity.equipment.warrantystartdate", "zh-CN", "保修开始日期", "保修开始日期"),
            // entity.equipment.warrantystartdate
            new CultureLineSeedItem("entity.equipment.warrantystartdate", "zh-HK", "保修开始日期_hk", "保修开始日期"),

            // entity.equipment.warrantyenddate
            new CultureLineSeedItem("entity.equipment.warrantyenddate", "en-US", "保修结束日期_us", "保修结束日期"),
            // entity.equipment.warrantyenddate
            new CultureLineSeedItem("entity.equipment.warrantyenddate", "ja-JP", "保修结束日期_jp", "保修结束日期"),
            // entity.equipment.warrantyenddate
            new CultureLineSeedItem("entity.equipment.warrantyenddate", "zh-CN", "保修结束日期", "保修结束日期"),
            // entity.equipment.warrantyenddate
            new CultureLineSeedItem("entity.equipment.warrantyenddate", "zh-HK", "保修结束日期_hk", "保修结束日期"),

            // entity.equipment.warrantytype
            new CultureLineSeedItem("entity.equipment.warrantytype", "en-US", "保修类型_us", "保修类型（字典 sys_warranty_type；0=原厂保修 1=延长保修 2=上门保修 3=寄修保修 4=维保合同 5=付费保养）"),
            // entity.equipment.warrantytype
            new CultureLineSeedItem("entity.equipment.warrantytype", "ja-JP", "保修类型_jp", "保修类型（字典 sys_warranty_type；0=原厂保修 1=延长保修 2=上门保修 3=寄修保修 4=维保合同 5=付费保养）"),
            // entity.equipment.warrantytype
            new CultureLineSeedItem("entity.equipment.warrantytype", "zh-CN", "保修类型", "保修类型（字典 sys_warranty_type；0=原厂保修 1=延长保修 2=上门保修 3=寄修保修 4=维保合同 5=付费保养）"),
            // entity.equipment.warrantytype
            new CultureLineSeedItem("entity.equipment.warrantytype", "zh-HK", "保修类型_hk", "保修类型（字典 sys_warranty_type；0=原厂保修 1=延长保修 2=上门保修 3=寄修保修 4=维保合同 5=付费保养）"),

            // entity.equipment.warrantyprovider
            new CultureLineSeedItem("entity.equipment.warrantyprovider", "en-US", "保修服务商_us", "保修服务商/厂商（Length=200：服务商全称）"),
            // entity.equipment.warrantyprovider
            new CultureLineSeedItem("entity.equipment.warrantyprovider", "ja-JP", "保修服务商_jp", "保修服务商/厂商（Length=200：服务商全称）"),
            // entity.equipment.warrantyprovider
            new CultureLineSeedItem("entity.equipment.warrantyprovider", "zh-CN", "保修服务商", "保修服务商/厂商（Length=200：服务商全称）"),
            // entity.equipment.warrantyprovider
            new CultureLineSeedItem("entity.equipment.warrantyprovider", "zh-HK", "保修服务商_hk", "保修服务商/厂商（Length=200：服务商全称）"),

            // entity.equipment.warrantycontractcode
            new CultureLineSeedItem("entity.equipment.warrantycontractcode", "en-US", "保修合同编码_us", "保修合同编码"),
            // entity.equipment.warrantycontractcode
            new CultureLineSeedItem("entity.equipment.warrantycontractcode", "ja-JP", "保修合同编码_jp", "保修合同编码"),
            // entity.equipment.warrantycontractcode
            new CultureLineSeedItem("entity.equipment.warrantycontractcode", "zh-CN", "保修合同编码", "保修合同编码"),
            // entity.equipment.warrantycontractcode
            new CultureLineSeedItem("entity.equipment.warrantycontractcode", "zh-HK", "保修合同编码_hk", "保修合同编码"),

            // entity.equipment.servicehotline
            new CultureLineSeedItem("entity.equipment.servicehotline", "en-US", "服务电话_us", "服务电话"),
            // entity.equipment.servicehotline
            new CultureLineSeedItem("entity.equipment.servicehotline", "ja-JP", "服务电话_jp", "服务电话"),
            // entity.equipment.servicehotline
            new CultureLineSeedItem("entity.equipment.servicehotline", "zh-CN", "服务电话", "服务电话"),
            // entity.equipment.servicehotline
            new CultureLineSeedItem("entity.equipment.servicehotline", "zh-HK", "服务电话_hk", "服务电话"),

            // entity.equipment.serviceemail
            new CultureLineSeedItem("entity.equipment.serviceemail", "en-US", "服务邮箱_us", "服务邮箱（Length=100：邮箱地址）"),
            // entity.equipment.serviceemail
            new CultureLineSeedItem("entity.equipment.serviceemail", "ja-JP", "服务邮箱_jp", "服务邮箱（Length=100：邮箱地址）"),
            // entity.equipment.serviceemail
            new CultureLineSeedItem("entity.equipment.serviceemail", "zh-CN", "服务邮箱", "服务邮箱（Length=100：邮箱地址）"),
            // entity.equipment.serviceemail
            new CultureLineSeedItem("entity.equipment.serviceemail", "zh-HK", "服务邮箱_hk", "服务邮箱（Length=100：邮箱地址）"),

            // entity.equipment.maintenanceexpirydate
            new CultureLineSeedItem("entity.equipment.maintenanceexpirydate", "en-US", "维保到期日_us", "维保到期日"),
            // entity.equipment.maintenanceexpirydate
            new CultureLineSeedItem("entity.equipment.maintenanceexpirydate", "ja-JP", "维保到期日_jp", "维保到期日"),
            // entity.equipment.maintenanceexpirydate
            new CultureLineSeedItem("entity.equipment.maintenanceexpirydate", "zh-CN", "维保到期日", "维保到期日"),
            // entity.equipment.maintenanceexpirydate
            new CultureLineSeedItem("entity.equipment.maintenanceexpirydate", "zh-HK", "维保到期日_hk", "维保到期日"),

            // entity.equipment.lastmaintenancedate
            new CultureLineSeedItem("entity.equipment.lastmaintenancedate", "en-US", "上次维保日期_us", "上次维保日期"),
            // entity.equipment.lastmaintenancedate
            new CultureLineSeedItem("entity.equipment.lastmaintenancedate", "ja-JP", "上次维保日期_jp", "上次维保日期"),
            // entity.equipment.lastmaintenancedate
            new CultureLineSeedItem("entity.equipment.lastmaintenancedate", "zh-CN", "上次维保日期", "上次维保日期"),
            // entity.equipment.lastmaintenancedate
            new CultureLineSeedItem("entity.equipment.lastmaintenancedate", "zh-HK", "上次维保日期_hk", "上次维保日期"),

            // entity.equipment.nextmaintenancedate
            new CultureLineSeedItem("entity.equipment.nextmaintenancedate", "en-US", "下次维保日期_us", "下次维保日期"),
            // entity.equipment.nextmaintenancedate
            new CultureLineSeedItem("entity.equipment.nextmaintenancedate", "ja-JP", "下次维保日期_jp", "下次维保日期"),
            // entity.equipment.nextmaintenancedate
            new CultureLineSeedItem("entity.equipment.nextmaintenancedate", "zh-CN", "下次维保日期", "下次维保日期"),
            // entity.equipment.nextmaintenancedate
            new CultureLineSeedItem("entity.equipment.nextmaintenancedate", "zh-HK", "下次维保日期_hk", "下次维保日期"),

            // entity.equipment.warrantyremark
            new CultureLineSeedItem("entity.equipment.warrantyremark", "en-US", "保修说明_us", "保修/维保说明（Length=1000：长说明）"),
            // entity.equipment.warrantyremark
            new CultureLineSeedItem("entity.equipment.warrantyremark", "ja-JP", "保修说明_jp", "保修/维保说明（Length=1000：长说明）"),
            // entity.equipment.warrantyremark
            new CultureLineSeedItem("entity.equipment.warrantyremark", "zh-CN", "保修说明", "保修/维保说明（Length=1000：长说明）"),
            // entity.equipment.warrantyremark
            new CultureLineSeedItem("entity.equipment.warrantyremark", "zh-HK", "保修说明_hk", "保修/维保说明（Length=1000：长说明）"),

            // entity.equipment.originalvalue
            new CultureLineSeedItem("entity.equipment.originalvalue", "en-US", "设备原值_us", "设备原值（精确到分，存储为整数，单位为分）"),
            // entity.equipment.originalvalue
            new CultureLineSeedItem("entity.equipment.originalvalue", "ja-JP", "设备原值_jp", "设备原值（精确到分，存储为整数，单位为分）"),
            // entity.equipment.originalvalue
            new CultureLineSeedItem("entity.equipment.originalvalue", "zh-CN", "设备原值", "设备原值（精确到分，存储为整数，单位为分）"),
            // entity.equipment.originalvalue
            new CultureLineSeedItem("entity.equipment.originalvalue", "zh-HK", "设备原值_hk", "设备原值（精确到分，存储为整数，单位为分）"),

            // entity.equipment.technicalparameters
            new CultureLineSeedItem("entity.equipment.technicalparameters", "en-US", "设备技术参数_us", "设备技术参数（JSON格式，存储设备技术参数配置）"),
            // entity.equipment.technicalparameters
            new CultureLineSeedItem("entity.equipment.technicalparameters", "ja-JP", "设备技术参数_jp", "设备技术参数（JSON格式，存储设备技术参数配置）"),
            // entity.equipment.technicalparameters
            new CultureLineSeedItem("entity.equipment.technicalparameters", "zh-CN", "设备技术参数", "设备技术参数（JSON格式，存储设备技术参数配置）"),
            // entity.equipment.technicalparameters
            new CultureLineSeedItem("entity.equipment.technicalparameters", "zh-HK", "设备技术参数_hk", "设备技术参数（JSON格式，存储设备技术参数配置）"),

            // entity.equipment.images
            new CultureLineSeedItem("entity.equipment.images", "en-US", "设备图片_us", "设备图片（JSON格式，存储设备图片URL列表）"),
            // entity.equipment.images
            new CultureLineSeedItem("entity.equipment.images", "ja-JP", "设备图片_jp", "设备图片（JSON格式，存储设备图片URL列表）"),
            // entity.equipment.images
            new CultureLineSeedItem("entity.equipment.images", "zh-CN", "设备图片", "设备图片（JSON格式，存储设备图片URL列表）"),
            // entity.equipment.images
            new CultureLineSeedItem("entity.equipment.images", "zh-HK", "设备图片_hk", "设备图片（JSON格式，存储设备图片URL列表）"),

            // entity.equipment.documents
            new CultureLineSeedItem("entity.equipment.documents", "en-US", "设备文档_us", "设备文档（JSON格式，存储设备文档ID列表）"),
            // entity.equipment.documents
            new CultureLineSeedItem("entity.equipment.documents", "ja-JP", "设备文档_jp", "设备文档（JSON格式，存储设备文档ID列表）"),
            // entity.equipment.documents
            new CultureLineSeedItem("entity.equipment.documents", "zh-CN", "设备文档", "设备文档（JSON格式，存储设备文档ID列表）"),
            // entity.equipment.documents
            new CultureLineSeedItem("entity.equipment.documents", "zh-HK", "设备文档_hk", "设备文档（JSON格式，存储设备文档ID列表）"),

            // entity.equipment.iscritical
            new CultureLineSeedItem("entity.equipment.iscritical", "en-US", "是否关键设备_us", "是否关键设备（0=否，1=是）"),
            // entity.equipment.iscritical
            new CultureLineSeedItem("entity.equipment.iscritical", "ja-JP", "是否关键设备_jp", "是否关键设备（0=否，1=是）"),
            // entity.equipment.iscritical
            new CultureLineSeedItem("entity.equipment.iscritical", "zh-CN", "是否关键设备", "是否关键设备（0=否，1=是）"),
            // entity.equipment.iscritical
            new CultureLineSeedItem("entity.equipment.iscritical", "zh-HK", "是否关键设备_hk", "是否关键设备（0=否，1=是）"),

            // entity.equipment.warrantystatus
            new CultureLineSeedItem("entity.equipment.warrantystatus", "en-US", "保修状态_us", "保修状态（0=无保修，1=保修期内，2=保修期外，3=延保中）"),
            // entity.equipment.warrantystatus
            new CultureLineSeedItem("entity.equipment.warrantystatus", "ja-JP", "保修状态_jp", "保修状态（0=无保修，1=保修期内，2=保修期外，3=延保中）"),
            // entity.equipment.warrantystatus
            new CultureLineSeedItem("entity.equipment.warrantystatus", "zh-CN", "保修状态", "保修状态（0=无保修，1=保修期内，2=保修期外，3=延保中）"),
            // entity.equipment.warrantystatus
            new CultureLineSeedItem("entity.equipment.warrantystatus", "zh-HK", "保修状态_hk", "保修状态（0=无保修，1=保修期内，2=保修期外，3=延保中）"),

            // entity.equipment.status
            new CultureLineSeedItem("entity.equipment.status", "en-US", "设备状态_us", "设备状态（字典 sys_equipment_status）"),
            // entity.equipment.status
            new CultureLineSeedItem("entity.equipment.status", "ja-JP", "设备状态_jp", "设备状态（字典 sys_equipment_status）"),
            // entity.equipment.status
            new CultureLineSeedItem("entity.equipment.status", "zh-CN", "设备状态", "设备状态（字典 sys_equipment_status）"),
            // entity.equipment.status
            new CultureLineSeedItem("entity.equipment.status", "zh-HK", "设备状态_hk", "设备状态（字典 sys_equipment_status）"),

            // entity.equipment.asset
            new CultureLineSeedItem("entity.equipment.asset", "en-US", "关联固定资产_us", "关联固定资产（非固定资产时为空）"),
            // entity.equipment.asset
            new CultureLineSeedItem("entity.equipment.asset", "ja-JP", "关联固定资产_jp", "关联固定资产（非固定资产时为空）"),
            // entity.equipment.asset
            new CultureLineSeedItem("entity.equipment.asset", "zh-CN", "关联固定资产", "关联固定资产（非固定资产时为空）"),
            // entity.equipment.asset
            new CultureLineSeedItem("entity.equipment.asset", "zh-HK", "关联固定资产_hk", "关联固定资产（非固定资产时为空）"),

            // entity.equipment.maintenancenotifications
            new CultureLineSeedItem("entity.equipment.maintenancenotifications", "en-US", "维护通知单列表_us", "维护通知单列表"),
            // entity.equipment.maintenancenotifications
            new CultureLineSeedItem("entity.equipment.maintenancenotifications", "ja-JP", "维护通知单列表_jp", "维护通知单列表"),
            // entity.equipment.maintenancenotifications
            new CultureLineSeedItem("entity.equipment.maintenancenotifications", "zh-CN", "维护通知单列表", "维护通知单列表"),
            // entity.equipment.maintenancenotifications
            new CultureLineSeedItem("entity.equipment.maintenancenotifications", "zh-HK", "维护通知单列表_hk", "维护通知单列表"),

            // entity.equipment.maintenanceticketheaders
            new CultureLineSeedItem("entity.equipment.maintenanceticketheaders", "en-US", "维护工单列表_us", "维护工单列表"),
            // entity.equipment.maintenanceticketheaders
            new CultureLineSeedItem("entity.equipment.maintenanceticketheaders", "ja-JP", "维护工单列表_jp", "维护工单列表"),
            // entity.equipment.maintenanceticketheaders
            new CultureLineSeedItem("entity.equipment.maintenanceticketheaders", "zh-CN", "维护工单列表", "维护工单列表"),
            // entity.equipment.maintenanceticketheaders
            new CultureLineSeedItem("entity.equipment.maintenanceticketheaders", "zh-HK", "维护工单列表_hk", "维护工单列表"),

            // entity.equipment.maintenancehistories
            new CultureLineSeedItem("entity.equipment.maintenancehistories", "en-US", "维护履历列表_us", "维护履历列表（由维护工单完工归档生成，只读）"),
            // entity.equipment.maintenancehistories
            new CultureLineSeedItem("entity.equipment.maintenancehistories", "ja-JP", "维护履历列表_jp", "维护履历列表（由维护工单完工归档生成，只读）"),
            // entity.equipment.maintenancehistories
            new CultureLineSeedItem("entity.equipment.maintenancehistories", "zh-CN", "维护履历列表", "维护履历列表（由维护工单完工归档生成，只读）"),
            // entity.equipment.maintenancehistories
            new CultureLineSeedItem("entity.equipment.maintenancehistories", "zh-HK", "维护履历列表_hk", "维护履历列表（由维护工单完工归档生成，只读）"),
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
        cultureLine.ResourceGroup = "Maintenance";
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
