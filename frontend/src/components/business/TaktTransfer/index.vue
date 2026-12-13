<!-- ======================================== -->
<!-- 项目名称：节拍智控·TaktWise -->
<!-- 命名空间：@/components/business/TaktTransfer -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：分配弹窗 Transfer：扁平走原生 ListBody+pagination；仅父级提供 #children 时才树形自定义（禁止默认劫持 children）。 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-spin
    :spinning="loading"
    class="takt-transfer-spin"
  >
    <!--
      扁平 / 树形拆成两个 a-transfer：
      ant-design-vue 一旦收到 #children 就会跳过原生 ListBody（mergedPagination=!children），
      默认空槽会把全项目分配列表掏空——禁止用「永远挂 #children 再内层 slot」写法。
    -->
    <a-transfer
      v-if="!hasCustomChildren"
      v-model:target-keys="targetKeys"
      class="takt-transfer"
      :class="{ 'takt-transfer--hide-select-all': hideSelectAll }"
      :data-source="dataSource"
      :show-search="showSearch"
      :filter-option="taktTransferFilterOption"
      :list-style="TAKT_ASSIGN_TRANSFER_LIST_STYLE"
      :operation-style="TAKT_TRANSFER_OPERATION_STYLE"
      :titles="titles"
      :disabled="disabled || loading"
      :render="resolveItemRender"
      :pagination="nativePagination"
      :show-select-all="!hideSelectAll"
      @scroll="taktAssignTransferHandleScroll"
      @search="handleSearch"
    />
    <a-transfer
      v-else
      v-model:target-keys="targetKeys"
      class="takt-transfer"
      :class="{ 'takt-transfer--hide-select-all': hideSelectAll }"
      :data-source="dataSource"
      :show-search="showSearch"
      :filter-option="taktTransferFilterOption"
      :list-style="TAKT_ASSIGN_TRANSFER_LIST_STYLE"
      :operation-style="TAKT_TRANSFER_OPERATION_STYLE"
      :titles="titles"
      :disabled="disabled || loading"
      :render="resolveItemRender"
      :pagination="false"
      :show-select-all="!hideSelectAll"
      @scroll="taktAssignTransferHandleScroll"
      @search="handleSearch"
    >
      <template #children="slotProps">
        <div class="takt-transfer-panel-scroll">
          <slot
            name="children"
            v-bind="normalizeChildrenSlotProps(slotProps)"
          />
        </div>
      </template>
    </a-transfer>
  </a-spin>
</template>

<script setup lang="ts">
/**
 * 业务 Transfer：扁平原生列表；树形仅在父级传入 #children 时启用。
 * 行文案必须显式 :render（antd defaultRender 为 () => null，否则只有勾选无文字）。
 */
import type { TransferProps } from 'ant-design-vue'
import {
  taktTransferFilterOption,
  TAKT_ASSIGN_TRANSFER_LIST_STYLE,
  TAKT_TRANSFER_OPERATION_STYLE,
  taktAssignTransferHandleScroll,
  type TaktAssignTransferDirection,
  type TaktTransferRecord,
} from '@/utils/taktTransfer'

/** 单侧默认分页大小（交给 a-transfer pagination） */
const DEFAULT_PANEL_PAGE_SIZE = 50

interface Props {
  /** 右侧已选 key 列表 */
  targetKeys?: string[]
  /** Transfer 数据源 */
  dataSource?: TransferProps['dataSource']
  /** 左右列标题 */
  titles: [string, string]
  /** 选项 loading（整框 Spin） */
  loading?: boolean
  /** 是否禁用 */
  disabled?: boolean
  /** 隐藏表头「全选」 */
  hideSelectAll?: boolean
  /** 是否显示两侧搜索框 */
  showSearch?: boolean
  /** 单侧分页大小（仅原生列表） */
  panelPageSize?: number
  /** 行渲染（可选；默认取 title / description / key） */
  itemRender?: TransferProps['render']
}

const props = withDefaults(defineProps<Props>(), {
  targetKeys: () => [],
  dataSource: () => [],
  loading: false,
  disabled: false,
  hideSelectAll: false,
  showSearch: true,
  panelPageSize: DEFAULT_PANEL_PAGE_SIZE,
  itemRender: undefined,
})

const emit = defineEmits<{
  'update:targetKeys': [value: string[]]
  /** 搜索（direction + 关键字） */
  'search': [direction: TaktAssignTransferDirection, value: string]
}>()

const slots = useSlots()

/** 父级是否提供自定义 #children（如角色菜单树） */
const hasCustomChildren = computed(() => typeof slots.children === 'function')

/** 原生分页（仅扁平实例） */
const nativePagination = computed(() => ({
  pageSize: Math.max(1, props.panelPageSize || DEFAULT_PANEL_PAGE_SIZE),
}))

/** 右侧已选 key（v-model:target-keys） */
const targetKeys = computed({
  get: () => props.targetKeys,
  set: (value: string[]) => emit('update:targetKeys', value),
})

/**
 * 默认行文案（antd Transfer 无 render 时 defaultRender 返回 null → 只有勾选无字）
 * @param item 数据行
 * @returns 展示文案
 */
function defaultItemRender(item: TaktTransferRecord): string {
  const title = item?.title
  if (title != null && String(title).length > 0) return String(title)
  const description = item?.description
  if (description != null && String(description).length > 0) return String(description)
  if (item?.key != null) return String(item.key)
  return ''
}

/**
 * 供 a-transfer 的 render（优先父级 itemRender）
 * @param item 数据行
 * @returns 渲染结果
 */
function resolveItemRender(item: TaktTransferRecord) {
  if (typeof props.itemRender === 'function') {
    return props.itemRender(item)
  }
  return defaultItemRender(item)
}

/**
 * 规范化 #children 槽参数（补 selectedKeys / selecmedKeys 别名）
 * @param slotProps a-transfer 原始槽参数
 * @returns 规范化后的槽参数
 */
function normalizeChildrenSlotProps(
  slotProps: Record<string, unknown>,
): Record<string, unknown> {
  const selectedKeys =
    slotProps.selectedKeys
    ?? slotProps.selecmedKeys
    ?? slotProps.checkedKeys
    ?? []
  return {
    ...slotProps,
    selectedKeys,
    selecmedKeys: selectedKeys,
  }
}

/**
 * Transfer 搜索框
 * @param direction 列方向
 * @param value 关键字
 */
function handleSearch(direction: TaktAssignTransferDirection, value: string): void {
  emit('search', direction, value)
}
</script>
