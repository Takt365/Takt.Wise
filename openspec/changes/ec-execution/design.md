# Design

## Context

见 `proposal.md` Why。设变执行已在代码中实现；本设计说明如何将**现状**固化为 OpenSpec 能力，并给出对账入口，避免与审批工作流混淆。

权威分层落点：

| 层 | 路径 |
|----|------|
| Domain | `Takt.Domain/Entities/Logistics/Manufacturing/EngineeringChange/*` |
| Shared | `TaktEcDeptCodes`、`TaktEcScopeConstants`、`TaktEcTeStatusConstants`、`TaktEcImplementationStatusConstants`、`TaktEcFlowConstants` |
| Application | `TaktEcTeService`、`TaktEcScopeExecOrchestrator`、`TaktEcExecPersistence(+Batch)`、`TaktEcTeStatusSynchronizer`、`TaktEcChangeFlowService`、`TaktEcKanbanService`、各部门 `TaktEc*Service` |
| WebApi | `Controllers/Logistics/Manufacturing/EngineeringChange/*` |
| Frontend | `views/logistics/manufacturing/engineering-change/*` |

主链路（现状）：

```text
TaktEcTe(+Detail) 保存
  → ScopeExecOrchestrator.ApplyAsync
  → 各部门执行表（EcCode+EcGrainKey）
  → 部门填写 → TeStatusSynchronizer 回写 EcStatus
  →（可选）Notification/Delivery/ExecutionTask 监测
  → Kanban 实施路径汇总（品管定正式完成）
```

实体/DTO/Vue 变更清单：**N/A**（默认不改代码）。

## Goals / Non-Goals

**Goals:**

- 主规范能力路径 `logistics/manufacturing/ec-execution` 可归档
- 验收以设变状态机与部门执行为准，不以 `TaktFlowInstanceStatus` 为准
- 对账任务可勾选、可复现

**Non-Goals:**

- 接入或改造 `TaktFlowEngine`
- 重写派生算法、改 EcGrainKey 类型策略（另案）
- 菜单结构调整 / SoftDelete 兼容种子

## Decisions

1. **Capability 命名**用 `logistics/manufacturing/ec-execution`（与域目录对齐；Logistics=后勤）。  
2. **规范描述现状（as-is）**：SHALL 对齐已实现行为；发现代码与规范冲突时以代码为事实源并回修 delta。  
3. **与 `audit-workflow-mainstream-parity` 并存**：工作流审计不覆盖设变；设变能力不引用审批五要素公式。  
4. **溢出**：看板/列表继续遵循双端分页（`08`）；对账时抽查禁止全表 ToList 到 UI。

## Risks / Trade-offs

- [规范写过细绑定类名] → 需求层用行为描述，设计层保留类名入口 → 已拆分  
- [误把 ChangeStatus 当 EcStatus] → 规范分列主表 EcStatus 与看板实施路径 → 对账清单显式区分  
- [归档后代码漂移] → tasks 含对账勾选；重大行为变更须新 change 改 MODIFIED

## Migration Plan

- 无库迁移  
- 归档：`opsx archive` 将 delta 同步到 `openspec/specs/logistics/manufacturing/ec-execution/spec.md`  
- 回滚：删除该 change / 归档目录即可，不影响运行时

## Open Questions

- 无（as-is 固化；若未来要把设变接入审批流，另开 change）
