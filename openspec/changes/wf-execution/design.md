# Design

## Context

见 `proposal.md` Why。命名与目录对齐项目 `workflow/` 域，对标设变侧 `ec-execution` → `logistics/manufacturing/ec-execution`。

| 层 | 项目路径 |
|----|----------|
| Domain | `Takt.Domain/Entities/Workflow/*` |
| Application | `…/Services/Workflow/FlowEngine/*`、`…/Services/Workflow/*` CRUD |
| WebApi | `Controllers/Workflow/*` |
| Frontend views | `frontend/src/views/workflow/{todo,my,processed,instance,scheme,form,flow-instance}` |
| Frontend api | `frontend/src/api/workflow/flowEngine.api.ts` 等 |
| OpenSpec | `openspec/specs/workflow/wf-execution/spec.md` |
| 规则 | `09-workflow.mdc` |

实体/DTO/Vue 变更清单：**N/A**（as-is 固化）。

## Goals / Non-Goals

**Goals:**

- Change 名 `wf-execution`；capability `workflow/wf-execution`
- 删除/替代 `audit-workflow-mainstream-parity` + 旧路径 `workflow/runtime-parity`
- 与 `logistics/manufacturing/ec-execution` 并列、互不覆盖

**Non-Goals:**

- 改撤回终态、砍 undo/resume、改设变执行
- 引入 BPMN

## Decisions

1. **Capability 路径**用 `workflow/wf-execution`（域=`workflow`，短名=`wf-execution`，与代码目录一致）。  
2. **内容继承**原 runtime-parity 审计结论，并增加「与设变切割」Requirement。  
3. **API 引用**以仓库现有 `flowEngine.api.ts` / `flowInstance.api.ts` 为准，不用过时 `instance.ts` 文件名。

## Risks / Trade-offs

- [旧 change 残留] → 删除 `openspec/changes/audit-workflow-mainstream-parity`  
- [与 ec-execution 混淆] → 规范交叉引用切割句  

## Migration Plan

- 迁内容至 `wf-execution` → 写主规范 → 删除旧 change 目录  
- 无库迁移  

## Open Questions

- 无（as-is；撤回→草稿等另开 change）
