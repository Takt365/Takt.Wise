# Proposal

## Why

项目已强制单表 / 主子表 / 树表 CRUD 与导入导出规范（`12-crud` / `10-header-line` / `11-tree-table`），但 OpenSpec 主规范尚未收录。需与 `ec-execution`、`wf-execution` 一样，把**现行约定**固化为可验收能力，避免新模块偏离页面壳、权限末段与双端分页。

## What Changes

- 新增三条能力（路径对齐 `foundation/` 与规则编号职责）：
  - `foundation/crud`：单表全栈 CRUD + 导入模板/导入/导出 + 分页/权限/命名
  - `foundation/crud-header-line`：主子表在基线上的级联与 UI 扩展
  - `foundation/crud-tree`：树表 ParentId **左右双 lazy**（部门/菜单/行政区划统一）
- 以现有参照实现为事实源：`identity/user`、`foundation/dict`、`admin-division` + `dept` + `menu`（三树页同构）
- **不**改业务代码；本变更 = 规范固化 + 对账清单
- 对照规则：`12-crud`、`10-header-line`、`11-tree-table`、`13-vue-view`、`14-vue-form`、`08-overflow-fullstack`、`16-permission-i18n`、`15-codegen`

## Capabilities

### New Capabilities

- `foundation/crud`: 单表 CRUD 基线与导入导出
- `foundation/crud-header-line`: 主子表扩展（一对一 Header/Line；一对多 Header/业务子表）
- `foundation/crud-tree`: 树表懒加载扩展

### Modified Capabilities

- （无）

## Impact

- 主规范：`openspec/specs/foundation/crud*/spec.md`
- 代码事实源（只读）：`TaktLoginLogService` / `TaktUsers*`、`TaktDictHeaders*`+`TaktDictLines*`、`TaktAdminDivision*`、前端对应 views/api
- 种子/菜单：不改；权限末段约定写入规范
- **BREAKING**：无
