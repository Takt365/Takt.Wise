// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Infrastructure.Data.Seeds.I18nSeedData.Code.Generator
// 文件名称：TaktGenHeaderI18nSeedData.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：TaktGenHeader 实体字段国际化种子（无对应 frontend locales；CultureLineText 取自 ColumnDescription，ContextNote 取自属性 XML summary）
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

namespace Takt.Infrastructure.Data.Seeds.I18nSeedData.Code.Generator;

/// <summary>
/// TaktGenHeader 实体国际化翻译种子（键前缀 entity.genheader.*）
/// 幂等性：存在则更新，不存在则创建
/// </summary>
public class TaktGenHeaderI18nSeedData : ITaktSeedDataCoordinator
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
        TaktLogger.Information("开始初始化 TaktGenHeader 实体国际化翻译种子...");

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

        TaktLogger.Information("正在为租户 {TenantCode} 初始化 genheader 实体翻译...", tenantCode);

        foreach (var item in GetGenHeaderTranslations())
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

        TaktLogger.Information("TaktGenHeader 实体翻译种子完成: 插入 {InsertCount} 条，更新 {UpdateCount} 条", insertCount, updateCount);
        return (insertCount, updateCount);
    }

    /// <summary>
    /// TaktGenHeader 实体翻译列表（en-US / ja-JP / zh-CN / zh-HK）
    /// I18nKey：entity.genheader._self / entity.genheader.{{field}}；ResourceGroup=Generator；ResourceType=frontend
    /// </summary>
    private static List<CultureLineSeedItem> GetGenHeaderTranslations()
    {
        return new List<CultureLineSeedItem>
        {
            // entity.genheader._self
            new CultureLineSeedItem("entity.genheader._self", "en-US", "Gen Header Information_us", "实体名称"),
            // entity.genheader._self
            new CultureLineSeedItem("entity.genheader._self", "ja-JP", "代码生成表配置信息_jp", "实体名称"),
            // entity.genheader._self
            new CultureLineSeedItem("entity.genheader._self", "zh-CN", "代码生成表配置信息", "实体名称"),
            // entity.genheader._self
            new CultureLineSeedItem("entity.genheader._self", "zh-HK", "代码生成表配置信息_hk", "实体名称"),

            // entity.genheader.datasource
            new CultureLineSeedItem("entity.genheader.datasource", "en-US", "数据源_us", "数据源（选项 TaktDatabaseInfos/list；持久化 displayName:tenantCode）"),
            // entity.genheader.datasource
            new CultureLineSeedItem("entity.genheader.datasource", "ja-JP", "数据源_jp", "数据源（选项 TaktDatabaseInfos/list；持久化 displayName:tenantCode）"),
            // entity.genheader.datasource
            new CultureLineSeedItem("entity.genheader.datasource", "zh-CN", "数据源", "数据源（选项 TaktDatabaseInfos/list；持久化 displayName:tenantCode）"),
            // entity.genheader.datasource
            new CultureLineSeedItem("entity.genheader.datasource", "zh-HK", "数据源_hk", "数据源（选项 TaktDatabaseInfos/list；持久化 displayName:tenantCode）"),

            // entity.genheader.tablename
            new CultureLineSeedItem("entity.genheader.tablename", "en-US", "表名称_us", "表名称（选项 TaktDatabaseInfos/tables；新建可手输；租户内与 DataSource 唯一）"),
            // entity.genheader.tablename
            new CultureLineSeedItem("entity.genheader.tablename", "ja-JP", "表名称_jp", "表名称（选项 TaktDatabaseInfos/tables；新建可手输；租户内与 DataSource 唯一）"),
            // entity.genheader.tablename
            new CultureLineSeedItem("entity.genheader.tablename", "zh-CN", "表名称", "表名称（选项 TaktDatabaseInfos/tables；新建可手输；租户内与 DataSource 唯一）"),
            // entity.genheader.tablename
            new CultureLineSeedItem("entity.genheader.tablename", "zh-HK", "表名称_hk", "表名称（选项 TaktDatabaseInfos/tables；新建可手输；租户内与 DataSource 唯一）"),

            // entity.genheader.tablecomment
            new CultureLineSeedItem("entity.genheader.tablecomment", "en-US", "表描述_us", "表描述（表注释）"),
            // entity.genheader.tablecomment
            new CultureLineSeedItem("entity.genheader.tablecomment", "ja-JP", "表描述_jp", "表描述（表注释）"),
            // entity.genheader.tablecomment
            new CultureLineSeedItem("entity.genheader.tablecomment", "zh-CN", "表描述", "表描述（表注释）"),
            // entity.genheader.tablecomment
            new CultureLineSeedItem("entity.genheader.tablecomment", "zh-HK", "表描述_hk", "表描述（表注释）"),

            // entity.genheader.subtablename
            new CultureLineSeedItem("entity.genheader.subtablename", "en-US", "关联父表_us", "关联父表（选项 TaktDatabaseInfos/tables 同库其他表；sub 模板必填）"),
            // entity.genheader.subtablename
            new CultureLineSeedItem("entity.genheader.subtablename", "ja-JP", "关联父表_jp", "关联父表（选项 TaktDatabaseInfos/tables 同库其他表；sub 模板必填）"),
            // entity.genheader.subtablename
            new CultureLineSeedItem("entity.genheader.subtablename", "zh-CN", "关联父表", "关联父表（选项 TaktDatabaseInfos/tables 同库其他表；sub 模板必填）"),
            // entity.genheader.subtablename
            new CultureLineSeedItem("entity.genheader.subtablename", "zh-HK", "关联父表_hk", "关联父表（选项 TaktDatabaseInfos/tables 同库其他表；sub 模板必填）"),

            // entity.genheader.subtablefkname
            new CultureLineSeedItem("entity.genheader.subtablefkname", "en-US", "关联外键_us", "关联外键（选项本表 columnList.databaseColumnName；sub 模板必填）"),
            // entity.genheader.subtablefkname
            new CultureLineSeedItem("entity.genheader.subtablefkname", "ja-JP", "关联外键_jp", "关联外键（选项本表 columnList.databaseColumnName；sub 模板必填）"),
            // entity.genheader.subtablefkname
            new CultureLineSeedItem("entity.genheader.subtablefkname", "zh-CN", "关联外键", "关联外键（选项本表 columnList.databaseColumnName；sub 模板必填）"),
            // entity.genheader.subtablefkname
            new CultureLineSeedItem("entity.genheader.subtablefkname", "zh-HK", "关联外键_hk", "关联外键（选项本表 columnList.databaseColumnName；sub 模板必填）"),

            // entity.genheader.treecode
            new CultureLineSeedItem("entity.genheader.treecode", "en-US", "树编码_us", "树编码（选项本表 columnList.databaseColumnName；tree 模板必填）"),
            // entity.genheader.treecode
            new CultureLineSeedItem("entity.genheader.treecode", "ja-JP", "树编码_jp", "树编码（选项本表 columnList.databaseColumnName；tree 模板必填）"),
            // entity.genheader.treecode
            new CultureLineSeedItem("entity.genheader.treecode", "zh-CN", "树编码", "树编码（选项本表 columnList.databaseColumnName；tree 模板必填）"),
            // entity.genheader.treecode
            new CultureLineSeedItem("entity.genheader.treecode", "zh-HK", "树编码_hk", "树编码（选项本表 columnList.databaseColumnName；tree 模板必填）"),

            // entity.genheader.treeparentcode
            new CultureLineSeedItem("entity.genheader.treeparentcode", "en-US", "树父编码_us", "树父编码（选项本表 columnList.databaseColumnName；tree 模板必填）"),
            // entity.genheader.treeparentcode
            new CultureLineSeedItem("entity.genheader.treeparentcode", "ja-JP", "树父编码_jp", "树父编码（选项本表 columnList.databaseColumnName；tree 模板必填）"),
            // entity.genheader.treeparentcode
            new CultureLineSeedItem("entity.genheader.treeparentcode", "zh-CN", "树父编码", "树父编码（选项本表 columnList.databaseColumnName；tree 模板必填）"),
            // entity.genheader.treeparentcode
            new CultureLineSeedItem("entity.genheader.treeparentcode", "zh-HK", "树父编码_hk", "树父编码（选项本表 columnList.databaseColumnName；tree 模板必填）"),

            // entity.genheader.treename
            new CultureLineSeedItem("entity.genheader.treename", "en-US", "树名称_us", "树名称（选项本表 columnList.databaseColumnName；tree 模板必填）"),
            // entity.genheader.treename
            new CultureLineSeedItem("entity.genheader.treename", "ja-JP", "树名称_jp", "树名称（选项本表 columnList.databaseColumnName；tree 模板必填）"),
            // entity.genheader.treename
            new CultureLineSeedItem("entity.genheader.treename", "zh-CN", "树名称", "树名称（选项本表 columnList.databaseColumnName；tree 模板必填）"),
            // entity.genheader.treename
            new CultureLineSeedItem("entity.genheader.treename", "zh-HK", "树名称_hk", "树名称（选项本表 columnList.databaseColumnName；tree 模板必填）"),

            // entity.genheader.indatabase
            new CultureLineSeedItem("entity.genheader.indatabase", "en-US", "库表标识_us", "库表标识（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.indatabase
            new CultureLineSeedItem("entity.genheader.indatabase", "ja-JP", "库表标识_jp", "库表标识（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.indatabase
            new CultureLineSeedItem("entity.genheader.indatabase", "zh-CN", "库表标识", "库表标识（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.indatabase
            new CultureLineSeedItem("entity.genheader.indatabase", "zh-HK", "库表标识_hk", "库表标识（字典 sys_yes_no；0=否 1=是）"),

            // entity.genheader.gentemplatetype
            new CultureLineSeedItem("entity.genheader.gentemplatetype", "en-US", "生成模板类型_us", "生成模板类型（字典 code_generator_template_type；DictValue=CRUD/TREE/SUB）"),
            // entity.genheader.gentemplatetype
            new CultureLineSeedItem("entity.genheader.gentemplatetype", "ja-JP", "生成模板类型_jp", "生成模板类型（字典 code_generator_template_type；DictValue=CRUD/TREE/SUB）"),
            // entity.genheader.gentemplatetype
            new CultureLineSeedItem("entity.genheader.gentemplatetype", "zh-CN", "生成模板类型", "生成模板类型（字典 code_generator_template_type；DictValue=CRUD/TREE/SUB）"),
            // entity.genheader.gentemplatetype
            new CultureLineSeedItem("entity.genheader.gentemplatetype", "zh-HK", "生成模板类型_hk", "生成模板类型（字典 code_generator_template_type；DictValue=CRUD/TREE/SUB）"),

            // entity.genheader.genmodulename
            new CultureLineSeedItem("entity.genheader.genmodulename", "en-US", "模块名_us", "模块名（功能模块名称）"),
            // entity.genheader.genmodulename
            new CultureLineSeedItem("entity.genheader.genmodulename", "ja-JP", "模块名_jp", "模块名（功能模块名称）"),
            // entity.genheader.genmodulename
            new CultureLineSeedItem("entity.genheader.genmodulename", "zh-CN", "模块名", "模块名（功能模块名称）"),
            // entity.genheader.genmodulename
            new CultureLineSeedItem("entity.genheader.genmodulename", "zh-HK", "模块名_hk", "模块名（功能模块名称）"),

            // entity.genheader.genbusinessname
            new CultureLineSeedItem("entity.genheader.genbusinessname", "en-US", "业务名_us", "业务名（用于类名，如 Company，与模块拼接为 Takt.模块+类名）"),
            // entity.genheader.genbusinessname
            new CultureLineSeedItem("entity.genheader.genbusinessname", "ja-JP", "业务名_jp", "业务名（用于类名，如 Company，与模块拼接为 Takt.模块+类名）"),
            // entity.genheader.genbusinessname
            new CultureLineSeedItem("entity.genheader.genbusinessname", "zh-CN", "业务名", "业务名（用于类名，如 Company，与模块拼接为 Takt.模块+类名）"),
            // entity.genheader.genbusinessname
            new CultureLineSeedItem("entity.genheader.genbusinessname", "zh-HK", "业务名_hk", "业务名（用于类名，如 Company，与模块拼接为 Takt.模块+类名）"),

            // entity.genheader.genfunctionname
            new CultureLineSeedItem("entity.genheader.genfunctionname", "en-US", "功能名_us", "功能名（用于接口与注释的中文名称，如：公司、部门）"),
            // entity.genheader.genfunctionname
            new CultureLineSeedItem("entity.genheader.genfunctionname", "ja-JP", "功能名_jp", "功能名（用于接口与注释的中文名称，如：公司、部门）"),
            // entity.genheader.genfunctionname
            new CultureLineSeedItem("entity.genheader.genfunctionname", "zh-CN", "功能名", "功能名（用于接口与注释的中文名称，如：公司、部门）"),
            // entity.genheader.genfunctionname
            new CultureLineSeedItem("entity.genheader.genfunctionname", "zh-HK", "功能名_hk", "功能名（用于接口与注释的中文名称，如：公司、部门）"),

            // entity.genheader.permsprefix
            new CultureLineSeedItem("entity.genheader.permsprefix", "en-US", "权限前缀_us", "权限前缀（与生成控制器/菜单/前端权限一致；对应库列 <c>perms_prefix</c>）。"),
            // entity.genheader.permsprefix
            new CultureLineSeedItem("entity.genheader.permsprefix", "ja-JP", "权限前缀_jp", "权限前缀（与生成控制器/菜单/前端权限一致；对应库列 <c>perms_prefix</c>）。"),
            // entity.genheader.permsprefix
            new CultureLineSeedItem("entity.genheader.permsprefix", "zh-CN", "权限前缀", "权限前缀（与生成控制器/菜单/前端权限一致；对应库列 <c>perms_prefix</c>）。"),
            // entity.genheader.permsprefix
            new CultureLineSeedItem("entity.genheader.permsprefix", "zh-HK", "权限前缀_hk", "权限前缀（与生成控制器/菜单/前端权限一致；对应库列 <c>perms_prefix</c>）。"),

            // entity.genheader.menubuttongroup
            new CultureLineSeedItem("entity.genheader.menubuttongroup", "en-US", "菜单权限组_us", "菜单权限组（字典 code_generator_button_category 多选逗号；仅用于生成 menu_and_translation.sql 按钮 INSERT，不参与控制器/前端代码生成）"),
            // entity.genheader.menubuttongroup
            new CultureLineSeedItem("entity.genheader.menubuttongroup", "ja-JP", "菜单权限组_jp", "菜单权限组（字典 code_generator_button_category 多选逗号；仅用于生成 menu_and_translation.sql 按钮 INSERT，不参与控制器/前端代码生成）"),
            // entity.genheader.menubuttongroup
            new CultureLineSeedItem("entity.genheader.menubuttongroup", "zh-CN", "菜单权限组", "菜单权限组（字典 code_generator_button_category 多选逗号；仅用于生成 menu_and_translation.sql 按钮 INSERT，不参与控制器/前端代码生成）"),
            // entity.genheader.menubuttongroup
            new CultureLineSeedItem("entity.genheader.menubuttongroup", "zh-HK", "菜单权限组_hk", "菜单权限组（字典 code_generator_button_category 多选逗号；仅用于生成 menu_and_translation.sql 按钮 INSERT，不参与控制器/前端代码生成）"),

            // entity.genheader.nameprefix
            new CultureLineSeedItem("entity.genheader.nameprefix", "en-US", "命名空间前缀_us", "命名空间前缀（用于生成类名、方法名等的前缀）"),
            // entity.genheader.nameprefix
            new CultureLineSeedItem("entity.genheader.nameprefix", "ja-JP", "命名空间前缀_jp", "命名空间前缀（用于生成类名、方法名等的前缀）"),
            // entity.genheader.nameprefix
            new CultureLineSeedItem("entity.genheader.nameprefix", "zh-CN", "命名空间前缀", "命名空间前缀（用于生成类名、方法名等的前缀）"),
            // entity.genheader.nameprefix
            new CultureLineSeedItem("entity.genheader.nameprefix", "zh-HK", "命名空间前缀_hk", "命名空间前缀（用于生成类名、方法名等的前缀）"),

            // entity.genheader.entitybasetier
            new CultureLineSeedItem("entity.genheader.entitybasetier", "en-US", "实体基类_us", "实体基类（tenant-core/tenant-culture/tenant-plant/tenant/company/approval；仅非库表必填且默认 company → TaktCompanyEntityBase；库表无法判断故可空）"),
            // entity.genheader.entitybasetier
            new CultureLineSeedItem("entity.genheader.entitybasetier", "ja-JP", "实体基类_jp", "实体基类（tenant-core/tenant-culture/tenant-plant/tenant/company/approval；仅非库表必填且默认 company → TaktCompanyEntityBase；库表无法判断故可空）"),
            // entity.genheader.entitybasetier
            new CultureLineSeedItem("entity.genheader.entitybasetier", "zh-CN", "实体基类", "实体基类（tenant-core/tenant-culture/tenant-plant/tenant/company/approval；仅非库表必填且默认 company → TaktCompanyEntityBase；库表无法判断故可空）"),
            // entity.genheader.entitybasetier
            new CultureLineSeedItem("entity.genheader.entitybasetier", "zh-HK", "实体基类_hk", "实体基类（tenant-core/tenant-culture/tenant-plant/tenant/company/approval；仅非库表必填且默认 company → TaktCompanyEntityBase；库表无法判断故可空）"),

            // entity.genheader.entitynamespace
            new CultureLineSeedItem("entity.genheader.entitynamespace", "en-US", "实体命名空间_us", "实体命名空间（默认当前项目：Takt.Domain.Entities）"),
            // entity.genheader.entitynamespace
            new CultureLineSeedItem("entity.genheader.entitynamespace", "ja-JP", "实体命名空间_jp", "实体命名空间（默认当前项目：Takt.Domain.Entities）"),
            // entity.genheader.entitynamespace
            new CultureLineSeedItem("entity.genheader.entitynamespace", "zh-CN", "实体命名空间", "实体命名空间（默认当前项目：Takt.Domain.Entities）"),
            // entity.genheader.entitynamespace
            new CultureLineSeedItem("entity.genheader.entitynamespace", "zh-HK", "实体命名空间_hk", "实体命名空间（默认当前项目：Takt.Domain.Entities）"),

            // entity.genheader.entityclassname
            new CultureLineSeedItem("entity.genheader.entityclassname", "en-US", "实体类名称_us", "实体类名称（首字母大写，驼峰命名）"),
            // entity.genheader.entityclassname
            new CultureLineSeedItem("entity.genheader.entityclassname", "ja-JP", "实体类名称_jp", "实体类名称（首字母大写，驼峰命名）"),
            // entity.genheader.entityclassname
            new CultureLineSeedItem("entity.genheader.entityclassname", "zh-CN", "实体类名称", "实体类名称（首字母大写，驼峰命名）"),
            // entity.genheader.entityclassname
            new CultureLineSeedItem("entity.genheader.entityclassname", "zh-HK", "实体类名称_hk", "实体类名称（首字母大写，驼峰命名）"),

            // entity.genheader.dtonamespace
            new CultureLineSeedItem("entity.genheader.dtonamespace", "en-US", "传输对象命名空间_us", "传输对象命名空间（默认当前项目：Takt.Application.Dtos）"),
            // entity.genheader.dtonamespace
            new CultureLineSeedItem("entity.genheader.dtonamespace", "ja-JP", "传输对象命名空间_jp", "传输对象命名空间（默认当前项目：Takt.Application.Dtos）"),
            // entity.genheader.dtonamespace
            new CultureLineSeedItem("entity.genheader.dtonamespace", "zh-CN", "传输对象命名空间", "传输对象命名空间（默认当前项目：Takt.Application.Dtos）"),
            // entity.genheader.dtonamespace
            new CultureLineSeedItem("entity.genheader.dtonamespace", "zh-HK", "传输对象命名空间_hk", "传输对象命名空间（默认当前项目：Takt.Application.Dtos）"),

            // entity.genheader.dtoclassname
            new CultureLineSeedItem("entity.genheader.dtoclassname", "en-US", "传输对象类名_us", "传输对象类名"),
            // entity.genheader.dtoclassname
            new CultureLineSeedItem("entity.genheader.dtoclassname", "ja-JP", "传输对象类名_jp", "传输对象类名"),
            // entity.genheader.dtoclassname
            new CultureLineSeedItem("entity.genheader.dtoclassname", "zh-CN", "传输对象类名", "传输对象类名"),
            // entity.genheader.dtoclassname
            new CultureLineSeedItem("entity.genheader.dtoclassname", "zh-HK", "传输对象类名_hk", "传输对象类名"),

            // entity.genheader.servicenamespace
            new CultureLineSeedItem("entity.genheader.servicenamespace", "en-US", "服务命名空间_us", "服务命名空间（默认当前项目：Takt.Application.Services）"),
            // entity.genheader.servicenamespace
            new CultureLineSeedItem("entity.genheader.servicenamespace", "ja-JP", "服务命名空间_jp", "服务命名空间（默认当前项目：Takt.Application.Services）"),
            // entity.genheader.servicenamespace
            new CultureLineSeedItem("entity.genheader.servicenamespace", "zh-CN", "服务命名空间", "服务命名空间（默认当前项目：Takt.Application.Services）"),
            // entity.genheader.servicenamespace
            new CultureLineSeedItem("entity.genheader.servicenamespace", "zh-HK", "服务命名空间_hk", "服务命名空间（默认当前项目：Takt.Application.Services）"),

            // entity.genheader.iserviceclassname
            new CultureLineSeedItem("entity.genheader.iserviceclassname", "en-US", "服务接口类名称_us", "服务接口类名称"),
            // entity.genheader.iserviceclassname
            new CultureLineSeedItem("entity.genheader.iserviceclassname", "ja-JP", "服务接口类名称_jp", "服务接口类名称"),
            // entity.genheader.iserviceclassname
            new CultureLineSeedItem("entity.genheader.iserviceclassname", "zh-CN", "服务接口类名称", "服务接口类名称"),
            // entity.genheader.iserviceclassname
            new CultureLineSeedItem("entity.genheader.iserviceclassname", "zh-HK", "服务接口类名称_hk", "服务接口类名称"),

            // entity.genheader.serviceclassname
            new CultureLineSeedItem("entity.genheader.serviceclassname", "en-US", "服务类名称_us", "服务类名称"),
            // entity.genheader.serviceclassname
            new CultureLineSeedItem("entity.genheader.serviceclassname", "ja-JP", "服务类名称_jp", "服务类名称"),
            // entity.genheader.serviceclassname
            new CultureLineSeedItem("entity.genheader.serviceclassname", "zh-CN", "服务类名称", "服务类名称"),
            // entity.genheader.serviceclassname
            new CultureLineSeedItem("entity.genheader.serviceclassname", "zh-HK", "服务类名称_hk", "服务类名称"),

            // entity.genheader.controllernamespace
            new CultureLineSeedItem("entity.genheader.controllernamespace", "en-US", "控制器命名空间_us", "控制器命名空间（默认当前项目：Takt.WebApi.Controllers）"),
            // entity.genheader.controllernamespace
            new CultureLineSeedItem("entity.genheader.controllernamespace", "ja-JP", "控制器命名空间_jp", "控制器命名空间（默认当前项目：Takt.WebApi.Controllers）"),
            // entity.genheader.controllernamespace
            new CultureLineSeedItem("entity.genheader.controllernamespace", "zh-CN", "控制器命名空间", "控制器命名空间（默认当前项目：Takt.WebApi.Controllers）"),
            // entity.genheader.controllernamespace
            new CultureLineSeedItem("entity.genheader.controllernamespace", "zh-HK", "控制器命名空间_hk", "控制器命名空间（默认当前项目：Takt.WebApi.Controllers）"),

            // entity.genheader.controllerclassname
            new CultureLineSeedItem("entity.genheader.controllerclassname", "en-US", "控制器类名称_us", "控制器类名称"),
            // entity.genheader.controllerclassname
            new CultureLineSeedItem("entity.genheader.controllerclassname", "ja-JP", "控制器类名称_jp", "控制器类名称"),
            // entity.genheader.controllerclassname
            new CultureLineSeedItem("entity.genheader.controllerclassname", "zh-CN", "控制器类名称", "控制器类名称"),
            // entity.genheader.controllerclassname
            new CultureLineSeedItem("entity.genheader.controllerclassname", "zh-HK", "控制器类名称_hk", "控制器类名称"),

            // entity.genheader.isrepository
            new CultureLineSeedItem("entity.genheader.isrepository", "en-US", "仓储层_us", "仓储层（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isrepository
            new CultureLineSeedItem("entity.genheader.isrepository", "ja-JP", "仓储层_jp", "仓储层（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isrepository
            new CultureLineSeedItem("entity.genheader.isrepository", "zh-CN", "仓储层", "仓储层（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isrepository
            new CultureLineSeedItem("entity.genheader.isrepository", "zh-HK", "仓储层_hk", "仓储层（字典 sys_yes_no；0=否 1=是）"),

            // entity.genheader.repositoryinterfacenamespace
            new CultureLineSeedItem("entity.genheader.repositoryinterfacenamespace", "en-US", "仓储接口命名空间_us", "仓储接口命名空间（默认当前项目：Takt.Domain.Repositories）"),
            // entity.genheader.repositoryinterfacenamespace
            new CultureLineSeedItem("entity.genheader.repositoryinterfacenamespace", "ja-JP", "仓储接口命名空间_jp", "仓储接口命名空间（默认当前项目：Takt.Domain.Repositories）"),
            // entity.genheader.repositoryinterfacenamespace
            new CultureLineSeedItem("entity.genheader.repositoryinterfacenamespace", "zh-CN", "仓储接口命名空间", "仓储接口命名空间（默认当前项目：Takt.Domain.Repositories）"),
            // entity.genheader.repositoryinterfacenamespace
            new CultureLineSeedItem("entity.genheader.repositoryinterfacenamespace", "zh-HK", "仓储接口命名空间_hk", "仓储接口命名空间（默认当前项目：Takt.Domain.Repositories）"),

            // entity.genheader.irepositoryclassname
            new CultureLineSeedItem("entity.genheader.irepositoryclassname", "en-US", "仓储接口类名称_us", "仓储接口类名称"),
            // entity.genheader.irepositoryclassname
            new CultureLineSeedItem("entity.genheader.irepositoryclassname", "ja-JP", "仓储接口类名称_jp", "仓储接口类名称"),
            // entity.genheader.irepositoryclassname
            new CultureLineSeedItem("entity.genheader.irepositoryclassname", "zh-CN", "仓储接口类名称", "仓储接口类名称"),
            // entity.genheader.irepositoryclassname
            new CultureLineSeedItem("entity.genheader.irepositoryclassname", "zh-HK", "仓储接口类名称_hk", "仓储接口类名称"),

            // entity.genheader.repositorynamespace
            new CultureLineSeedItem("entity.genheader.repositorynamespace", "en-US", "仓储命名空间_us", "仓储命名空间（默认当前项目：Takt.Infrastructure.Repositories）"),
            // entity.genheader.repositorynamespace
            new CultureLineSeedItem("entity.genheader.repositorynamespace", "ja-JP", "仓储命名空间_jp", "仓储命名空间（默认当前项目：Takt.Infrastructure.Repositories）"),
            // entity.genheader.repositorynamespace
            new CultureLineSeedItem("entity.genheader.repositorynamespace", "zh-CN", "仓储命名空间", "仓储命名空间（默认当前项目：Takt.Infrastructure.Repositories）"),
            // entity.genheader.repositorynamespace
            new CultureLineSeedItem("entity.genheader.repositorynamespace", "zh-HK", "仓储命名空间_hk", "仓储命名空间（默认当前项目：Takt.Infrastructure.Repositories）"),

            // entity.genheader.repositoryclassname
            new CultureLineSeedItem("entity.genheader.repositoryclassname", "en-US", "仓储类名称_us", "仓储类名称"),
            // entity.genheader.repositoryclassname
            new CultureLineSeedItem("entity.genheader.repositoryclassname", "ja-JP", "仓储类名称_jp", "仓储类名称"),
            // entity.genheader.repositoryclassname
            new CultureLineSeedItem("entity.genheader.repositoryclassname", "zh-CN", "仓储类名称", "仓储类名称"),
            // entity.genheader.repositoryclassname
            new CultureLineSeedItem("entity.genheader.repositoryclassname", "zh-HK", "仓储类名称_hk", "仓储类名称"),

            // entity.genheader.genfunction
            new CultureLineSeedItem("entity.genheader.genfunction", "en-US", "生成功能_us", "生成功能（字典 code_generator_function 多选逗号；亦支持 JSON/数组）。 核心设计：GenFunction 不仅决定生成哪些 Controller Actions 和 Service Methods，还决定生成哪些 DTO 类。功能与 DTO 的映射关系如下： Query → QueryDto；Create → CreateDto；Update → UpdateDto；Status → StatusDto；Sort → SortDto； Import → TemplateDto + ImportDto；Export → ExportDto；所有功能 → Dto（基础传输对象，包含所有字段）。"),
            // entity.genheader.genfunction
            new CultureLineSeedItem("entity.genheader.genfunction", "ja-JP", "生成功能_jp", "生成功能（字典 code_generator_function 多选逗号；亦支持 JSON/数组）。 核心设计：GenFunction 不仅决定生成哪些 Controller Actions 和 Service Methods，还决定生成哪些 DTO 类。功能与 DTO 的映射关系如下： Query → QueryDto；Create → CreateDto；Update → UpdateDto；Status → StatusDto；Sort → SortDto； Import → TemplateDto + ImportDto；Export → ExportDto；所有功能 → Dto（基础传输对象，包含所有字段）。"),
            // entity.genheader.genfunction
            new CultureLineSeedItem("entity.genheader.genfunction", "zh-CN", "生成功能", "生成功能（字典 code_generator_function 多选逗号；亦支持 JSON/数组）。 核心设计：GenFunction 不仅决定生成哪些 Controller Actions 和 Service Methods，还决定生成哪些 DTO 类。功能与 DTO 的映射关系如下： Query → QueryDto；Create → CreateDto；Update → UpdateDto；Status → StatusDto；Sort → SortDto； Import → TemplateDto + ImportDto；Export → ExportDto；所有功能 → Dto（基础传输对象，包含所有字段）。"),
            // entity.genheader.genfunction
            new CultureLineSeedItem("entity.genheader.genfunction", "zh-HK", "生成功能_hk", "生成功能（字典 code_generator_function 多选逗号；亦支持 JSON/数组）。 核心设计：GenFunction 不仅决定生成哪些 Controller Actions 和 Service Methods，还决定生成哪些 DTO 类。功能与 DTO 的映射关系如下： Query → QueryDto；Create → CreateDto；Update → UpdateDto；Status → StatusDto；Sort → SortDto； Import → TemplateDto + ImportDto；Export → ExportDto；所有功能 → Dto（基础传输对象，包含所有字段）。"),

            // entity.genheader.genmethod
            new CultureLineSeedItem("entity.genheader.genmethod", "en-US", "生成方式_us", "生成方式（字典 code_generator_method；0=zip 1=自定义路径 2=当前项目）"),
            // entity.genheader.genmethod
            new CultureLineSeedItem("entity.genheader.genmethod", "ja-JP", "生成方式_jp", "生成方式（字典 code_generator_method；0=zip 1=自定义路径 2=当前项目）"),
            // entity.genheader.genmethod
            new CultureLineSeedItem("entity.genheader.genmethod", "zh-CN", "生成方式", "生成方式（字典 code_generator_method；0=zip 1=自定义路径 2=当前项目）"),
            // entity.genheader.genmethod
            new CultureLineSeedItem("entity.genheader.genmethod", "zh-HK", "生成方式_hk", "生成方式（字典 code_generator_method；0=zip 1=自定义路径 2=当前项目）"),

            // entity.genheader.genpath
            new CultureLineSeedItem("entity.genheader.genpath", "en-US", "生成路径_us", "生成路径（字典 code_generator_path_type；GenMethod=1 时选择；0 默认 /；2 由 GenMethod 解析）"),
            // entity.genheader.genpath
            new CultureLineSeedItem("entity.genheader.genpath", "ja-JP", "生成路径_jp", "生成路径（字典 code_generator_path_type；GenMethod=1 时选择；0 默认 /；2 由 GenMethod 解析）"),
            // entity.genheader.genpath
            new CultureLineSeedItem("entity.genheader.genpath", "zh-CN", "生成路径", "生成路径（字典 code_generator_path_type；GenMethod=1 时选择；0 默认 /；2 由 GenMethod 解析）"),
            // entity.genheader.genpath
            new CultureLineSeedItem("entity.genheader.genpath", "zh-HK", "生成路径_hk", "生成路径（字典 code_generator_path_type；GenMethod=1 时选择；0 默认 /；2 由 GenMethod 解析）"),

            // entity.genheader.isgenmenu
            new CultureLineSeedItem("entity.genheader.isgenmenu", "en-US", "生成菜单_us", "生成菜单（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isgenmenu
            new CultureLineSeedItem("entity.genheader.isgenmenu", "ja-JP", "生成菜单_jp", "生成菜单（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isgenmenu
            new CultureLineSeedItem("entity.genheader.isgenmenu", "zh-CN", "生成菜单", "生成菜单（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isgenmenu
            new CultureLineSeedItem("entity.genheader.isgenmenu", "zh-HK", "生成菜单_hk", "生成菜单（字典 sys_yes_no；0=否 1=是）"),

            // entity.genheader.parentmenuid
            new CultureLineSeedItem("entity.genheader.parentmenuid", "en-US", "上级菜单ID_us", "上级菜单（关联 TaktMenu.Id，选项 TaktMenus/tree-options）"),
            // entity.genheader.parentmenuid
            new CultureLineSeedItem("entity.genheader.parentmenuid", "ja-JP", "上级菜单ID_jp", "上级菜单（关联 TaktMenu.Id，选项 TaktMenus/tree-options）"),
            // entity.genheader.parentmenuid
            new CultureLineSeedItem("entity.genheader.parentmenuid", "zh-CN", "上级菜单ID", "上级菜单（关联 TaktMenu.Id，选项 TaktMenus/tree-options）"),
            // entity.genheader.parentmenuid
            new CultureLineSeedItem("entity.genheader.parentmenuid", "zh-HK", "上级菜单ID_hk", "上级菜单（关联 TaktMenu.Id，选项 TaktMenus/tree-options）"),

            // entity.genheader.isgentranslation
            new CultureLineSeedItem("entity.genheader.isgentranslation", "en-US", "生成翻译_us", "生成翻译（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isgentranslation
            new CultureLineSeedItem("entity.genheader.isgentranslation", "ja-JP", "生成翻译_jp", "生成翻译（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isgentranslation
            new CultureLineSeedItem("entity.genheader.isgentranslation", "zh-CN", "生成翻译", "生成翻译（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isgentranslation
            new CultureLineSeedItem("entity.genheader.isgentranslation", "zh-HK", "生成翻译_hk", "生成翻译（字典 sys_yes_no；0=否 1=是）"),

            // entity.genheader.sortfield
            new CultureLineSeedItem("entity.genheader.sortfield", "en-US", "排序字段_us", "排序字段（选项本表 columnList.databaseColumnName）"),
            // entity.genheader.sortfield
            new CultureLineSeedItem("entity.genheader.sortfield", "ja-JP", "排序字段_jp", "排序字段（选项本表 columnList.databaseColumnName）"),
            // entity.genheader.sortfield
            new CultureLineSeedItem("entity.genheader.sortfield", "zh-CN", "排序字段", "排序字段（选项本表 columnList.databaseColumnName）"),
            // entity.genheader.sortfield
            new CultureLineSeedItem("entity.genheader.sortfield", "zh-HK", "排序字段_hk", "排序字段（选项本表 columnList.databaseColumnName）"),

            // entity.genheader.sorttype
            new CultureLineSeedItem("entity.genheader.sorttype", "en-US", "排序方向_us", "排序方向（字典 sys_sort_type；ASC=升序 DESC=降序）"),
            // entity.genheader.sorttype
            new CultureLineSeedItem("entity.genheader.sorttype", "ja-JP", "排序方向_jp", "排序方向（字典 sys_sort_type；ASC=升序 DESC=降序）"),
            // entity.genheader.sorttype
            new CultureLineSeedItem("entity.genheader.sorttype", "zh-CN", "排序方向", "排序方向（字典 sys_sort_type；ASC=升序 DESC=降序）"),
            // entity.genheader.sorttype
            new CultureLineSeedItem("entity.genheader.sorttype", "zh-HK", "排序方向_hk", "排序方向（字典 sys_sort_type；ASC=升序 DESC=降序）"),

            // entity.genheader.frontui
            new CultureLineSeedItem("entity.genheader.frontui", "en-US", "前端UI框架_us", "前端UI框架（字典 code_generator_frontend_ui_type；1=element plus 2=ant design vue）"),
            // entity.genheader.frontui
            new CultureLineSeedItem("entity.genheader.frontui", "ja-JP", "前端UI框架_jp", "前端UI框架（字典 code_generator_frontend_ui_type；1=element plus 2=ant design vue）"),
            // entity.genheader.frontui
            new CultureLineSeedItem("entity.genheader.frontui", "zh-CN", "前端UI框架", "前端UI框架（字典 code_generator_frontend_ui_type；1=element plus 2=ant design vue）"),
            // entity.genheader.frontui
            new CultureLineSeedItem("entity.genheader.frontui", "zh-HK", "前端UI框架_hk", "前端UI框架（字典 code_generator_frontend_ui_type；1=element plus 2=ant design vue）"),

            // entity.genheader.frontformlayout
            new CultureLineSeedItem("entity.genheader.frontformlayout", "en-US", "前端表单布局_us", "前端表单布局（字典 code_generator_frontend_form_layout；12=一行一列 24=一行两列）"),
            // entity.genheader.frontformlayout
            new CultureLineSeedItem("entity.genheader.frontformlayout", "ja-JP", "前端表单布局_jp", "前端表单布局（字典 code_generator_frontend_form_layout；12=一行一列 24=一行两列）"),
            // entity.genheader.frontformlayout
            new CultureLineSeedItem("entity.genheader.frontformlayout", "zh-CN", "前端表单布局", "前端表单布局（字典 code_generator_frontend_form_layout；12=一行一列 24=一行两列）"),
            // entity.genheader.frontformlayout
            new CultureLineSeedItem("entity.genheader.frontformlayout", "zh-HK", "前端表单布局_hk", "前端表单布局（字典 code_generator_frontend_form_layout；12=一行一列 24=一行两列）"),

            // entity.genheader.frontbtnstyle
            new CultureLineSeedItem("entity.genheader.frontbtnstyle", "en-US", "前端按钮样式_us", "前端按钮样式（字典 code_generator_button_style；0=文本 1=标准）"),
            // entity.genheader.frontbtnstyle
            new CultureLineSeedItem("entity.genheader.frontbtnstyle", "ja-JP", "前端按钮样式_jp", "前端按钮样式（字典 code_generator_button_style；0=文本 1=标准）"),
            // entity.genheader.frontbtnstyle
            new CultureLineSeedItem("entity.genheader.frontbtnstyle", "zh-CN", "前端按钮样式", "前端按钮样式（字典 code_generator_button_style；0=文本 1=标准）"),
            // entity.genheader.frontbtnstyle
            new CultureLineSeedItem("entity.genheader.frontbtnstyle", "zh-HK", "前端按钮样式_hk", "前端按钮样式（字典 code_generator_button_style；0=文本 1=标准）"),

            // entity.genheader.isgencode
            new CultureLineSeedItem("entity.genheader.isgencode", "en-US", "是否生成_us", "是否生成（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isgencode
            new CultureLineSeedItem("entity.genheader.isgencode", "ja-JP", "是否生成_jp", "是否生成（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isgencode
            new CultureLineSeedItem("entity.genheader.isgencode", "zh-CN", "是否生成", "是否生成（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isgencode
            new CultureLineSeedItem("entity.genheader.isgencode", "zh-HK", "是否生成_hk", "是否生成（字典 sys_yes_no；0=否 1=是）"),

            // entity.genheader.gencodecount
            new CultureLineSeedItem("entity.genheader.gencodecount", "en-US", "代码生成次数_us", "代码生成次数（每次生成成功后自增）"),
            // entity.genheader.gencodecount
            new CultureLineSeedItem("entity.genheader.gencodecount", "ja-JP", "代码生成次数_jp", "代码生成次数（每次生成成功后自增）"),
            // entity.genheader.gencodecount
            new CultureLineSeedItem("entity.genheader.gencodecount", "zh-CN", "代码生成次数", "代码生成次数（每次生成成功后自增）"),
            // entity.genheader.gencodecount
            new CultureLineSeedItem("entity.genheader.gencodecount", "zh-HK", "代码生成次数_hk", "代码生成次数（每次生成成功后自增）"),

            // entity.genheader.isusetabs
            new CultureLineSeedItem("entity.genheader.isusetabs", "en-US", "使用tabs_us", "使用tabs（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isusetabs
            new CultureLineSeedItem("entity.genheader.isusetabs", "ja-JP", "使用tabs_jp", "使用tabs（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isusetabs
            new CultureLineSeedItem("entity.genheader.isusetabs", "zh-CN", "使用tabs", "使用tabs（字典 sys_yes_no；0=否 1=是）"),
            // entity.genheader.isusetabs
            new CultureLineSeedItem("entity.genheader.isusetabs", "zh-HK", "使用tabs_hk", "使用tabs（字典 sys_yes_no；0=否 1=是）"),

            // entity.genheader.tabsfieldcount
            new CultureLineSeedItem("entity.genheader.tabsfieldcount", "en-US", "tabs标签字段_us", "tabs标签中字段的数量"),
            // entity.genheader.tabsfieldcount
            new CultureLineSeedItem("entity.genheader.tabsfieldcount", "ja-JP", "tabs标签字段_jp", "tabs标签中字段的数量"),
            // entity.genheader.tabsfieldcount
            new CultureLineSeedItem("entity.genheader.tabsfieldcount", "zh-CN", "tabs标签字段", "tabs标签中字段的数量"),
            // entity.genheader.tabsfieldcount
            new CultureLineSeedItem("entity.genheader.tabsfieldcount", "zh-HK", "tabs标签字段_hk", "tabs标签中字段的数量"),

            // entity.genheader.genauthor
            new CultureLineSeedItem("entity.genheader.genauthor", "en-US", "作者_us", "作者"),
            // entity.genheader.genauthor
            new CultureLineSeedItem("entity.genheader.genauthor", "ja-JP", "作者_jp", "作者"),
            // entity.genheader.genauthor
            new CultureLineSeedItem("entity.genheader.genauthor", "zh-CN", "作者", "作者"),
            // entity.genheader.genauthor
            new CultureLineSeedItem("entity.genheader.genauthor", "zh-HK", "作者_hk", "作者"),

            // entity.genheader.othergenoptions
            new CultureLineSeedItem("entity.genheader.othergenoptions", "en-US", "其他生成选项_us", "其他生成选项（JSON格式，存储其他生成配置）"),
            // entity.genheader.othergenoptions
            new CultureLineSeedItem("entity.genheader.othergenoptions", "ja-JP", "其他生成选项_jp", "其他生成选项（JSON格式，存储其他生成配置）"),
            // entity.genheader.othergenoptions
            new CultureLineSeedItem("entity.genheader.othergenoptions", "zh-CN", "其他生成选项", "其他生成选项（JSON格式，存储其他生成配置）"),
            // entity.genheader.othergenoptions
            new CultureLineSeedItem("entity.genheader.othergenoptions", "zh-HK", "其他生成选项_hk", "其他生成选项（JSON格式，存储其他生成配置）"),

            // entity.genheader.lines
            new CultureLineSeedItem("entity.genheader.lines", "en-US", "字段配置列表_us", "字段配置列表（子表，外键：TaktGenLine.GenHeaderId 关联本表 Id）"),
            // entity.genheader.lines
            new CultureLineSeedItem("entity.genheader.lines", "ja-JP", "字段配置列表_jp", "字段配置列表（子表，外键：TaktGenLine.GenHeaderId 关联本表 Id）"),
            // entity.genheader.lines
            new CultureLineSeedItem("entity.genheader.lines", "zh-CN", "字段配置列表", "字段配置列表（子表，外键：TaktGenLine.GenHeaderId 关联本表 Id）"),
            // entity.genheader.lines
            new CultureLineSeedItem("entity.genheader.lines", "zh-HK", "字段配置列表_hk", "字段配置列表（子表，外键：TaktGenLine.GenHeaderId 关联本表 Id）"),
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
        cultureLine.ResourceGroup = "Generator";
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
