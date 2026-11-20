# Design

## Context

见 `proposal.md` Why。仓库已通过 `.cursor/rules/12-crud`、`10-header-line`、`11-tree-table` 强制三形态 CRUD；OpenSpec 主规范尚未收录。本设计把**现行约定**固化为三条 `foundation/*` 能力，并对齐真实参照模块，不引入新运行时行为。

权威参照（代码事实源）：

| 形态 | 后端 | 前端 |
|------|------|------|
| 单表 | `TaktLoginLogService` / `TaktUsersController` + `TaktUserService`（含 import/export） | `views/identity/user` + `api/identity/user.api.ts` |
| 主子表 | `TaktDictHeaderService` + `TaktDictLineService`；`TaktDictHeadersController` + `TaktDictLinesController` | `views/foundation/dict` |
| 树表 | `TaktAdminDivisionService` / `TaktDeptService` / `TaktMenuService`（`GetXxxTreeAsync(parentId)` 一层） | **统一**：`admin-division`、`dept`、`menu` — 左右双 lazy（`getXxxTree` + `:load-data` / `:load-children`） |

规则映射：`12`→`foundation/crud`；`10`→`foundation/crud-header-line`；`11`→`foundation/crud-tree`；页面壳/表单叠加 `13`/`14`；溢出 `06`/`07`/`08`；权限 `16`；生成 `15`。

实体/DTO/Vue/种子变更清单：**N/A**（默认不改业务代码；apply = 对账 + 主规范落盘）。

## Goals / Non-Goals

**Goals:**

- 三条能力路径可归档到 `openspec/specs/foundation/crud*`
- 验收可对照参照模块的命名、路由、权限末段、分页与导入导出
- tasks 可勾选、可复现；发现代码与 delta 冲突时以代码为事实源并回修 delta

**Non-Goals:**

- 重写现有 CRUD 模块或批量 codegen 再生全库页面
- 改变 Domain 实体字段、菜单种子结构、兼容迁移逻辑
- 工作流单据审批集成（见 `09-workflow` / `wf-execution`，本能力不覆盖）

## Decisions

1. **Capability 放在 `foundation/`**：CRUD 为横切基线，非某一业务域；与 `identity/user` 等业务能力并存，业务模块引用基线而非复制。  
   - 备选：按域拆 `identity/crud` 等 → 拒绝（会重复三份同一基线）。

2. **三 capability 拆分而非一份超大 spec**：单表基线独立；主子/树只写「叠加」要求，并显式依赖 `foundation/crud`。  
   - 备选：单文件三种形态 → 拒绝（归档与引用粒度差）。

3. **规范描述 as-is**：SHALL 对齐已实现行为与规则文档；不以「理想目标态」重写栈。

4. **导入导出归入单表基线**：模板/导入/导出属 `12-crud` 标准能力；主子表仅约束「子表导出须带主表外键、主表导出不塞全量子表」；树表无额外导入形态（仍走节点实体 CRUD 的 import/export）。

5. **溢出策略写进需求层**：列表双端分页；树一层 lazy；主键 string；禁止「全量再前端切」作为默认方案（与 `08` 一致）。  
6. **树左右双 lazy 强制统一**（纠正「右表 list」旧述）：`dept` / `menu` / `admin-division` 与 `generate-vue-tree-from-api.cjs` 均为左右 `getXxxTree(parentId)` 一层；OpenSpec / `11-tree-table` / `13-vue-view` 须与此对齐，禁止再写「右区可用 list 分页」作树页默认。

7. **主子表实体命名按基数统一**（`.cursor/rules/10-header-line` §〇）：  
   - **一对一**：`Takt{Biz}Header` / `Takt{Biz}Line`（`Line` 专属一对一）  
   - **一对多**：`Takt{Biz}Header` / **业务子表名**（`Item`/`Detail`/`Data`/…；禁止一对多子表叫 `Line`）  
   - 存量（如 DictHeader/DictLine）不对账任务内批量改名；迁移另开 change、只写目标态。

## Risks / Trade-offs

- [规范绑定过多类名] → 需求层写行为；设计层保留参照路径 → 已拆分  
- [排除实体（User/Dept/Menu…）与 codegen 生成页不一致] → tasks 对账时区分「标准生成」与「手工参照」；不以排除实体否定基线  
- [归档后规则 `.mdc` 漂移] → 重大行为变更须新 OpenSpec change（MODIFIED）；日常以 `.mdc` 为权威细则、主规范为验收摘要  
- [误把树表右表客户端 slice 当大数据方案] → spec 明确禁止；对账以 `admin-division` 为准

## Migration Plan

- 无库迁移、无种子变更  
- 归档：`opsx archive` 将 delta 同步到 `openspec/specs/foundation/crud*/spec.md`  
- 回滚：删除 change / 归档目录即可，不影响运行时

## Open Questions

- 无（as-is 固化；新业务模块偏离基线时另开 change 或按 tasks 对账修代码）
