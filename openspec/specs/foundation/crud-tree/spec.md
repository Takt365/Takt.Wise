# foundation/crud-tree Specification

## Purpose

在 `foundation/crud` 之上定义树表（ParentId）扩展：节点仍具备完整 CRUD；树与下拉一律按 parentId 一层懒加载；**左树与右树一律 lazy + virtual**（部门 / 菜单 / 行政区划及一切 ParentId 树页统一，禁止右区改走全量 list）。

## Requirements

### Requirement: Node CRUD plus tree APIs
树节点实体 SHALL 保留完整 CRUD；另增 `GetXxxTreeAsync(parentId)` 与 `GetXxxTreeOptionsAsync(parentId)`，返回仅一层直接子节点。

#### Scenario: Tree one level
- **WHEN** 请求 `tree?parentId=0`
- **THEN** 服务 MUST 只查询 `ParentId == parentId` 的一层，禁止全表 ToList 后内存递归 Build 整树

### Requirement: Entity tree fields
树实体 SHALL 含 `ParentId`（0=根）、`SortOrder`；推荐维护 `Level`、物化路径、`IsLeaf`；Create/Update/Delete MUST 维护层级并防环。

#### Scenario: Delete with children blocked
- **WHEN** 删除仍有子节点的节点（业务禁止级联删时）
- **THEN** 服务 MUST 拒绝删除或按文档化策略处理，不得静默破坏树结构

### Requirement: Lazy left tree UI
左侧导航树 MUST `:lazy` + `virtual`；展开再拉一层；禁止 `getXxxTree('0')` 当全量；禁止 `:lazy="false"` 作为新代码路径。

#### Scenario: Expand loads children
- **WHEN** 用户展开左树节点
- **THEN** 前端 MUST 以该节点 Id 为 parentId 再请求 tree，合并子节点

### Requirement: Dual lazy tree panes unified
左树与右树 SHALL **同一套** `getXxxTree(parentId)` 一层懒加载 + `virtual`；标准参照统一为 `dept` / `menu` / `admin-division`（`loadRightChildrenByParentId` + `:load-children`）。❌ 禁止右区一次拉全量子树；❌ 禁止右区默认改走 `getXxxList` 全量子级拼树；❌ 禁止按阈值回退「list 拼全树」。

#### Scenario: Select node refreshes right tree
- **WHEN** 选中左树节点
- **THEN** 右树 MUST 以该节点 Id 为 parentId 调用 `getXxxTree` 仅拉一层直接子节点，再经 `:load-children` 展开续拉

#### Scenario: Dept menu admin-division same pattern
- **WHEN** 审查部门、菜单、行政区划三页
- **THEN** 三者 MUST 均为左 `:load-data` + 右 `:load-children`，API 均为 `getXxxTree(parentId)`，行为一致

### Requirement: Form parent picker lazy
表单选父级 MUST 使用 `TaktTreeSelect` + `:lazy="true"` + `tree-options?parentId=`；parentId 出站为 string。

#### Scenario: Parent id string
- **WHEN** 提交树节点表单
- **THEN** `parentId` MUST 为字符串；根与后端约定一致（如 `"0"`）

### Requirement: Tree depth and expand bound
业务树深度建议 ≤ 10；左树搜索仅过滤已加载节点；展开子节点 MUST 走一层 lazy API，禁止单次无 parentId 的全表树接口。

#### Scenario: Expand uses parentId
- **WHEN** 用户展开某一节点
- **THEN** 请求 MUST 带该节点 Id 作为 parentId，仅返回直接子级
