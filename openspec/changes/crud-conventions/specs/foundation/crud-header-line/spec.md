# Spec Delta

## Purpose

在 `foundation/crud` 之上定义主子表扩展：实体命名（一对一 `*Header`/`*Line`；一对多 `*Header`/业务子表）、主表与子表各一套完整 CRUD、级联 Fill/Save、列表不默认带全量子表、前端展开/抽屉懒加载。

## ADDED Requirements

### Requirement: Entity naming by cardinality
新建主子模块实体命名 MUST 按业务基数区分：一对一 → `Takt{Biz}Header` / `Takt{Biz}Line`；一对多 → `Takt{Biz}Header` / 业务子表名（禁止子表用 `Line`）。存量无 Header 后缀模块迁移时只写目标态。

#### Scenario: One-to-one header line
- **WHEN** 新建一对一主子模块
- **THEN** 主实体 MUST 以 `Header` 结尾，子实体 MUST 为同前缀 `Line`

#### Scenario: One-to-many business child
- **WHEN** 新建一对多主子模块
- **THEN** 主实体 MUST 为 `*Header`；子实体 MUST 为业务名且 MUST NOT 为 `*Line`

### Requirement: Dual entity CRUD baseline
主表与子表实体均 SHALL 先满足 `foundation/crud` 能力映射；子表 MUST 具备按主表 Id 过滤的分页列表。

#### Scenario: Dict type and data
- **WHEN** 审查字典主子模块
- **THEN** `TaktDictHeaders` 与 `TaktDictLines` 均有独立控制器与分页 list；子表 list MUST 接受主表外键参数

### Requirement: List without full child payload
主表分页列表接口 MUST NOT 默认 Include/Fill 全量子表行；子表仅在详情、展开或显式需求时加载。

#### Scenario: Master list omit children
- **WHEN** 调用主表 `GetXxxListAsync`
- **THEN** 返回行 MUST 不含未分页的全量子表明细集合（或集合为空/未填充）

### Requirement: Cascade Fill and Save
详情可 Fill 子表；Create/Update 主表成功后 SHALL 调用成对的 `SaveXxxChildrenAsync`（策略须在服务注释写清；参照字典为按子表 Id 增量新增/更新、未提交行删除，空集合清空子行）。

#### Scenario: Save children after create
- **WHEN** 新建主表且 DTO 含子表数组
- **THEN** 主表持久化后 MUST 执行子表级联保存，且不得静默丢弃子表变更

### Requirement: Frontend lazy child load
展开行、主从抽屉或子表窗口打开时 SHALL 按主表 Id 请求子表；子表独立管理窗口 MUST 分页；禁止主表 list 一次绑定全量明细。

#### Scenario: Expand loads children async
- **WHEN** 用户展开主表行且当前行尚未缓存子表
- **THEN** 前端 MUST async 按主表 Id 加载子表（参照 `dict/index.vue` 的 `loadDictData` / `DictLineWindow`）

### Requirement: Child import export scoped
子表导入导出 MUST 带主表 Id（或业务键）条件，并遵守行数/文件大小上限；主表导出 MUST NOT 默认塞入全量子表。

#### Scenario: Child export filtered
- **WHEN** 导出某主表下的子表
- **THEN** 查询条件 MUST 含主表外键，且导出走分批/上限策略
