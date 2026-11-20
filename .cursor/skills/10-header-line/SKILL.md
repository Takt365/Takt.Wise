---
name: 10-header-line
description: >-
  主子表扩展：实体含 OneToMany/ManyToOne 导航时统一 Takt{Biz}Header / Takt{Biz}Line；
  多处 OneToMany 主表仍只加 Header；级联 Fill/Save、TaktHeaderLineTableLr/Tb。
  须先满足 12-crud。
---

# 主子表（Header + 业务子表）

完整规范：`.cursor/rules/10-header-line.mdc`。

**标准公式**：**一对多 = 主表统一 Header + 子表各业务名称后缀**。

**前置（强制）**：[12-crud](../12-crud/SKILL.md) — 主表与各子表均须完整 CRUD。

## 〇、命名速查（强制）

判定：实体存在 `NavigateType.OneToMany`（主）与/或 `NavigateType.ManyToOne`（子→主）。

| 侧 | 命名 |
|----|------|
| **主表** | `Takt{Biz}Header`（多子表仍只加一次 Header） |
| **行型子表** | `Takt{Biz}Line`（明细行业务后缀） |
| **其它子表** | `Takt{Biz}{业务后缀}`（Comment/Reply/Attendee/Material…），FK → `*Header.Id` |

```text
✅ Header ↔ Line（单据行）
✅ Header ↔ Comment/Like/Reply…（业务后缀）
❌ 主表不加 Header
❌ **仅** Workflow / RBAC 不套
```

表名：`takt_{模块}_{实体蛇形}`（`…_header` / `…_line`）。外键：`{Biz}HeaderId`。API：`Takt{Biz}Headers` / `Takt{Biz}Lines`。

**菜单 / 权限 / views**：去掉 Header 后缀（脚本 `stripDocumentHeaderSuffix*`）。例：`PurchaseConditionHeader` → MenuCode `…_PURCHASE_CONDITION`、Permission `…:purchase:condition:list`、目录 `purchase-condition`。类名与 api/types **保留** Header。

存量重命名脚本：`node scripts/rename-entity-header-line-safe.cjs <BizPascal>…`

---

## 一、UI 布局选型

| 布局 | 组件 | 场景 |
|------|------|------|
| **左右（LR）** | `TaktHeaderLineTableLr` + `#detail` | 从表列多、独立 QueryBar/ToolsBar（默认） |
| **上下（TB）** | `TaktHeaderLineTableTb` | 从表列少、同页内嵌 |
| **弹窗上下** | `TaktEditableTable`（`*Form.vue`） | 级联提交子表行 |
| **展开行 / 独立窗** | 特例 | dict 等遗留 |

### 1.1 LR 必备

- `provideXxxMasterContext` + `v-model:selecmed-master-key` + `@master-select`
- 右栏 panel：`watch(masterId)` → `getXxxLineList({ xxxHeaderId, pageIndex, pageSize })`
- `scroll-layout="headerLineLr"`；`defineExpose({ reload })`

### 1.2 表单级联

- `getValues()` 含主表字段 + 子表数组（与 Create/UpdateDto 对齐）

---

## 二、后端

| 能力 | 要求 |
|------|------|
| Fill | `Fill{Biz}HeaderDetailsAsync` — 仅详情 |
| Save | `Save{Biz}HeaderChildrenAsync` |
| 主表 list | **禁止**默认加载全量子表 |
| 子表 list | QueryDto 含 `{Biz}HeaderId` + 分页 clamp |
| 导航属性 | 主表 `Lines`；子→主 ManyToOne |

---

## 三、代码生成

| 脚本 | 产出 |
|------|------|
| `generate-vue-header-line-from-api.cjs` | LR + Panel + Form |
| `generate-all.cjs --Xxx` | 含 OneToMany → sub 模板 |

---

## 四、交付清单

```
- [ ] 主表 Header、行子表 Line；多导航主表仍 Header
- [ ] 表名 / 外键 / 控制器复数 Headers|Lines
- [ ] Fill + Save 成对；主表 list 无全量子表
- [ ] 前端 Header/Line API + types；主键 string
- [ ] LR/TB/表单其一；双端分页
```

---

## 五、禁止

- 有 OneToMany/ManyToOne 单据导航却不用 Header/Line
- 多处导航给主表重复加 Header
- 主表 list 塞全量 Lines；子表无分页上限
- Workflow/RBAC 以外有主从导航却不加 Header

---

## 六、交叉规则

| 主题 | 文件 |
|------|------|
| CRUD 基线 | [12-crud](../12-crud/SKILL.md) |
| 列表壳 | [13-vue-view](../13-vue-view/SKILL.md) |
| 表单 | [14-vue-form](../14-vue-form/SKILL.md) |
| 代码生成 | [15-codegen](../15-codegen/SKILL.md) |
| 溢出 | [07](../07-overflow-vue/SKILL.md) / [08](../08-overflow-fullstack/SKILL.md) |
| 树 | [11-tree-table](../11-tree-table/SKILL.md)（非本章） |
