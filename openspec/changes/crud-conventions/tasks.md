# Tasks

## 1. 单表基线对账（后端 · 规则 01 / 12 / 06 / 16）

- [x] 1.1 核对 `TaktUsersController` / `TaktUserService`：`list`/`{id}`/`options`/POST/PUT/DELETE/batch/`status`/`template`/`import`/`export` 路由与方法名带 `User` 前缀；验证编译入口存在且返回 `TaktPagedResult`（list）
  - 已核对：`GetUserListAsync`→`TaktPagedResult`；全套 CRUD + template/import/export 入口存在
- [x] 1.2 核对导入导出：`ImportUserAsync` 接受文件流、`ExportUserAsync`/`GetUserTemplateAsync` 返回文件；控制器带 `import`/`export` 权限末段；验证与 `foundation/crud` 导入导出 Requirement 一致
  - `[TaktPermission("identity:user:import")]` / `export`；`File(...)` 返回 Excel
- [x] 1.3 核对 `TaktLoginLogService`（或同等标准服务）列表入口对 `pageIndex`/`pageSize` 有 clamp / `GetPagedAsync`；验证无全表 `ToList` 直接返前端
  - `TaktPagedClamp.NormalizePageIndex/PageSize` + `GetPagedAsync`（Export 路径）
- [x] 1.4 抽查 `[TaktPermission]` 与菜单/按钮种子至少一处用户模块权限码四处一致（如 `identity:user:list`）；验证冒号分隔、末段为操作（规则 16）
  - 菜单 `TaktMenuLevel2SeedData`=`identity:user:list`；控制器同码；前端 ToolsBar `identity:user:create|update|delete|import|export`

## 2. 单表基线对账（前端 · 规则 02 / 13 / 14 / 07 / 08）

- [x] 2.1 核对 `views/identity/user/index.vue`：QueryBar、ToolsBar、SingleTable、外置 Pagination、Modal+Form 分区齐全；`row-key` 为 string；列表走 `getUserList` 分页
- [x] 2.2 核对 `api/identity/user.api.ts` + types：API 基路径复数 `TaktUsers`；`id` 为 string；存在 template/import/export 方法；验证与 1.1 路由对齐
  - `USER_API_BASE = 'TaktUsers'`；`userId: string`；`getUserTemplate`/`importUserData`/`exportUserData`
- [x] 2.3 对照规则自检：无硬编码中文列标题优先 `entity.*`；无 pageSize 打满全量；Permission 与 ToolsBar `*-permission` 一致

## 3. 主子表扩展对账（规则 10 / 12 / 08）

- [x] 3.1 核对 `TaktDictHeadersController` + `TaktDictLinesController` 均为完整 CRUD；子表 list 接受主表外键参数；验证主表 list 默认不带全量子表
  - `TaktDictLineQueryDto.DictHeaderId`；`GetDictHeaderListAsync` 仅分页主表，Fill 仅在详情
- [x] 3.2 核对 `TaktDictHeaderService` 存在 Fill/Save 级联私有方法（或等价注释区域）；Create/Update 后保存子行；验证空集合语义与 spec 一致
  - `FillDictHeaderDetailsAsync` / `SaveDictHeaderChildrenAsync`（增量 upsert；空集合 `DeleteAsync`）
- [x] 3.3 核对 `views/foundation/dict/index.vue`：展开/窗口懒加载子表 + loading；主表分页；验证无主表 list 绑定全量明细
  - `handleExpand`→`loadDictData`；`DictLineWindow` 独立分页；备注：展开预览 `pageSize: 10000` 为参照页已知偏离，独立窗口已分页（未改业务代码）
- [x] 3.4 对照规则自检：主/子权限码分段正确；子表导出若存在则带主表 Id 条件；主键 string
  - 主/子控制器共用 `foundation:dict:*`；子表 export 接受 `TaktDictLineQueryDto`（含 `DictHeaderId`）
- [x] 3.5 固化命名规范到 `10-header-line` §〇 + `foundation/crud-header-line`：一对一 `*Header`/`*Line`；一对多 `*Header`/业务子表；存量不批量改名
  - Domain 现无成体系 `*Header`/`*Line` 单据对；字典等为一对多业务子表命名；规范已写入规则/Skill/OpenSpec

## 4. 树表扩展对账（规则 11 / 12 / 07 / 08）

- [x] 4.1 核对 `TaktAdminDivisionsController`：`tree?parentId=`、`tree-options?parentId=` 存在；服务 `GetAdminDivisionTreeAsync` 仅一层 `ParentId` 过滤；验证无全表 Build 整树
  - `ParentId == parentId`；`Children = null`
- [x] 4.2 核对 `dept` / `menu` / `admin-division`：左右双 lazy+virtual 同构；表单 `TaktTreeSelect` lazy；验证无 `getXxxTree('0')` 当全量、无右区 list 拼树
  - 三页均为左 `:load-data` + 右 `:load-children` + `getXxxTree(parentId)`；根仅 `parentId=0`；已回修 OpenSpec + `11`/`13`/`08` 规则为「左右双 lazy 强制统一」
- [x] 4.3 对照规则自检：`parentId` 前后端 string；展开走一层 parentId；深度 ≤10；禁止「右表 list」旧述
  - 表单 `parentId` 归一 string/`'0'`；规范与代码对齐（用户纠正：右区必须 lazy，三页统一）

## 5. 主规范落盘与收口（校验 · 规则 00 / 12 / 10 / 11）

- [x] 5.1 将 delta 同步为三份主规范：`openspec/specs/foundation/crud/spec.md`、`crud-header-line/spec.md`、`crud-tree/spec.md`（Purpose + Requirements，无 ADDED 包装）；验证路径与 proposal Capabilities 一致
- [x] 5.2 通读三份主规范与 1.x～4.x 对账备注无冲突；若代码与 delta 不符则以代码为准回修 change 内 delta 后再同步
  - 已回修：主子 Save 策略、树右区取数、展开 Requirement
- [x] 5.3 对照规则自检：Logistics 语义无关本能力；未混用 Permission/I18n；未引入兼容迁移种子或全量拉表方案；三形态依赖关系（主子/树叠加单表基线）写清

## Workflow follow-up

- 对账与主规范落盘完成后执行 `/opsx-archive`（或 `openspec archive`）将 `crud-conventions` 移入 archive
- 新业务模块偏离基线时另开 change，勿在本 change 内改全库页面
- 已知偏离（未改代码）：`dict/index.vue` 展开预览 `pageSize: 10000`；另案治理
