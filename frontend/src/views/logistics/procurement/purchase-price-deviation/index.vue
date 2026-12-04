<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/procurement/purchase-price-deviation -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：PO/MIRO价偏离（同生效周期单价与采购条件不一致；页签切换） -->
<!-- 版权信息：Copyright (c) 2026 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="flex h-full min-h-0 min-w-0 flex-col p-4">
    <a-tabs
      v-model:activeKey="analysisTab"
      class="purchase-price-deviation-tabs flex min-h-0 min-w-0 flex-1 flex-col overflow-hidden [&_.ant-tabs-content]:h-full [&_.ant-tabs-content]:w-full [&_.ant-tabs-content]:min-w-0 [&_.ant-tabs-content-holder]:flex [&_.ant-tabs-content-holder]:w-full [&_.ant-tabs-content-holder]:min-h-0 [&_.ant-tabs-content-holder]:min-w-0 [&_.ant-tabs-content-holder]:flex-1 [&_.ant-tabs-content-holder]:flex-col [&_.ant-tabs-tabpane]:flex [&_.ant-tabs-tabpane]:h-full [&_.ant-tabs-tabpane]:w-full [&_.ant-tabs-tabpane]:min-h-0 [&_.ant-tabs-tabpane]:min-w-0 [&_.ant-tabs-tabpane]:flex-col"
      @change="handleAnalysisTabChange"
    >
      <a-tab-pane
        v-for="tab in analysisTabs"
        :key="tab.key"
        :tab="t(`${localePrefix}.tabs.${tab.label}`)"
        class="h-full min-h-0 min-w-0"
      >
        <div
          v-if="analysisTab === tab.key"
          class="flex h-full min-h-0 min-w-0 flex-col"
        >
          <PurchasePriceDeviationQueryForm
            v-model:plant-code="plantCode"
            v-model:period-range="periodRange"
            v-model:supplier-code="supplierCode"
            v-model:material-code="materialCode"
            :analysis-tab="tab.key"
            :loading="panelLoading"
            @search="handleSearch"
            @reset="handleReset"
          />
          <TaktToolsBar
            :show-create="false"
            :show-update="false"
            :show-delete="false"
            :show-import="false"
            :show-export="true"
            :show-expand="false"
            :show-advanced-query="false"
            :show-column-setting="false"
            :show-fullscreen="false"
            :show-refresh="true"
            :export-disabled="!plantCode?.trim() || !hasRows"
            :export-loading="exportLoading"
            :refresh-loading="panelLoading"
            :right-actions="trendFilterActions"
            export-permission="logistics:procurement:purchase:price:deviation:export"
            @export="handleExport"
            @refresh="handleRefresh"
          />
          <PurchasePriceDeviationPanel
            v-if="tab.key === 'po'"
            :ref="(el) => setPanelRef('po', el)"
            v-model:loading="panelLoading"
            v-model:has-rows="hasRows"
            class="min-h-0 flex-1 overflow-hidden"
            :trend-filter="trendFilter"
            :plant-code="plantCode"
            :period-range="periodRange"
            :supplier-code="supplierCode"
            :material-code="materialCode"
          />
          <MiroPricePcrDeviationPanel
            v-else
            :ref="(el) => setPanelRef('miro', el)"
            v-model:loading="panelLoading"
            v-model:has-rows="hasRows"
            class="min-h-0 flex-1 overflow-hidden"
            :trend-filter="trendFilter"
            :plant-code="plantCode"
            :period-range="periodRange"
            :supplier-code="supplierCode"
            :material-code="materialCode"
          />
        </div>
      </a-tab-pane>
    </a-tabs>
  </div>
</template>

<script setup lang="ts">
/**
 * PO/MIRO价偏离：页签切换查询、工具栏与明细
 */
import { message } from 'ant-design-vue'
import { useI18n } from 'vue-i18n'
import type { ToolBarAction } from '@/components/business/TaktToolsBar/index.vue'
import {
  RiArrowDownLine,
  RiArrowUpDownLine,
  RiArrowUpLine,
  RiListCheck,
} from '@remixicon/vue'
import { ensureTaktPaginationConfigAsync } from '@/utils/taktPaged'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import PurchasePriceDeviationQueryForm from './components/PurchasePriceDeviationQueryForm.vue'
import PurchasePriceDeviationPanel from './components/PurchasePriceDeviationPanel.vue'
import MiroPricePcrDeviationPanel from './components/MiroPricePcrDeviationPanel.vue'
import { useAnalysisPeriodRangeLimit } from '@/composables/useAnalysisPeriodRangeLimit'
import { useAnalysisQueryDefaults } from '@/composables/useAnalysisQueryDefaults'

const { t } = useI18n()

/** 期间最多 12 个月（查询前校验） */
const { assertPeriodRangeOk } = useAnalysisPeriodRangeLimit()
/** 静态 locales 前缀 */
const localePrefix = 'logistics.procurement.purchase-price-deviation.page'
const tenantStore = useTenantStore()

/** 页签 */
const analysisTabs = [
  { key: 'po' as const, label: 'po' },
  { key: 'miro' as const, label: 'miro' },
]
/** 当前页签 */
const analysisTab = ref<'po' | 'miro'>(analysisTabs[0].key)

/** 工厂 */
const plantCode = ref<string | undefined>()
/** 期间年月 */
const periodRange = ref<[string, string] | null>(null)

/** 默认工厂=公司 RelatedPlant；期间=前三月 */
const { applyDefaultPlantFromCompany, applyAnalysisQueryDefaults } = useAnalysisQueryDefaults(plantCode, periodRange)
/** 供应商 */
const supplierCode = ref<string | undefined>()
/** 物料 */
const materialCode = ref<string | undefined>()
/** 涨跌筛选：空=全部 */
const trendFilter = ref('')
/** 右侧涨跌筛选 */
const trendFilterActions = computed<ToolBarAction[]>(() => [
  {
    key: 'trend-all',
    icon: RiListCheck,
    tooltip: t(`${localePrefix}.filter.all`),
    active: trendFilter.value === '',
    onClick: () => setTrendFilter(''),
  },
  {
    key: 'trend-changed',
    icon: RiArrowUpDownLine,
    tooltip: t(`${localePrefix}.filter.changed`),
    active: trendFilter.value === 'changed',
    onClick: () => setTrendFilter('changed'),
  },
  {
    key: 'trend-up',
    icon: RiArrowUpLine,
    tooltip: t(`${localePrefix}.trend.up`),
    active: trendFilter.value === 'up',
    onClick: () => setTrendFilter('up'),
  },
  {
    key: 'trend-down',
    icon: RiArrowDownLine,
    tooltip: t(`${localePrefix}.trend.down`),
    active: trendFilter.value === 'down',
    onClick: () => setTrendFilter('down'),
  },
])
/** 面板 loading */
const panelLoading = ref(false)
/** 导出 loading */
const exportLoading = ref(false)
/** 是否有数据 */
const hasRows = ref(false)
/** 当前页签面板 */
type DeviationPanelExpose = {
  reload?: () => Promise<void>
  handleExport?: () => Promise<void>
  clear?: () => void
}
/** PO 面板 */
const poPanelRef = ref<DeviationPanelExpose | null>(null)
/** MIRO 面板 */
const miroPanelRef = ref<DeviationPanelExpose | null>(null)

/**
 * 页签内面板引用（v-for 内不能用单个 ref）
 * @param {'po' | 'miro'} key 页签
 * @param {unknown} el 组件实例
 */
function setPanelRef(key: 'po' | 'miro', el: unknown): void {
  const panel = (el as DeviationPanelExpose | null) ?? null
  if (key === 'miro') {
    miroPanelRef.value = panel
    return
  }
  poPanelRef.value = panel
}

/**
 * 当前页签面板
 * @returns {DeviationPanelExpose | null} 面板
 */
function activePanel(): DeviationPanelExpose | null {
  return analysisTab.value === 'miro' ? miroPanelRef.value : poPanelRef.value
}

/**
 * 期间已选齐
 * @returns {boolean} 起止年月都有值
 */
function hasRequiredPeriod(): boolean {
  return !!periodRange.value?.[0] && !!periodRange.value?.[1]
}

/**
 * 所选期间跨月数（含首尾月）
 * @returns {number} 月数；未选齐为 0
 */
function periodMonthCount(): number {
  const start = periodRange.value?.[0]
  const end = periodRange.value?.[1]
  if (!start || !end) {
    return 0
  }
  const [startYear, startMonth] = start.split('-').map(Number)
  const [endYear, endMonth] = end.split('-').map(Number)
  if (!startYear || !startMonth || !endYear || !endMonth) {
    return 0
  }
  return ((endYear - startYear) * 12) + endMonth - startMonth + 1
}

/**
 * 查询条件是否齐：期间必填；跨月超过 1 个月时供应商和物料都必填
 * @returns {boolean} 可以发起查询
 */
function assertQueryReady(): boolean {
  if (!hasRequiredPeriod()) {
    message.warning(t(`${localePrefix}.selectPeriodRequired`))
    return false
  }
  if (!assertPeriodRangeOk(periodRange.value)) {
    return false
  }
  if (periodMonthCount() > 1 && (!supplierCode.value?.trim() || !materialCode.value?.trim())) {
    message.warning(t(`${localePrefix}.selectSupplierMaterialRequired`))
    return false
  }
  return true
}

/**
 * 涨跌筛选
 * @param {string} value 筛选码
 */
function setTrendFilter(value: string): void {
  if (trendFilter.value === value) {
    return
  }
  trendFilter.value = value
}

/**
 * 切换页签：清空下游筛选与表格
 * @param {string | number} key 页签
 */
function handleAnalysisTabChange(key: string | number): void {
  activePanel()?.clear?.()
  analysisTab.value = key === 'miro' ? 'miro' : 'po'
  clearPlantCascade()
  trendFilter.value = ''
  hasRows.value = false
}

/**
 * 查询
 * @returns {Promise<void>}
 */
async function handleSearch(): Promise<void> {
  if (!assertQueryReady()) {
    return
  }
  if (!plantCode.value?.trim()) {
    await applyDefaultPlantFromCompany()
  }
  await activePanel()?.reload?.()
}

/**
 * 刷新
 */
function handleRefresh(): void {
  if (!assertQueryReady()) {
    return
  }
  void activePanel()?.reload?.()
}

/**
 * 清空工厂及下游
 */
function clearPlantCascade(): void {
  supplierCode.value = undefined
  materialCode.value = undefined
}

/**
 * 重置
 */
async function handleReset() {
  clearPlantCascade()
  trendFilter.value = ''
  await applyAnalysisQueryDefaults()
  hasRows.value = false
  activePanel()?.clear?.()
}

/**
 * 导出
 * @returns {Promise<void>}
 */
async function handleExport(): Promise<void> {
  if (!assertQueryReady()) {
    return
  }
  if (!hasRows.value) {
    message.warning(t(`${localePrefix}.exportEmpty`))
    return
  }
  exportLoading.value = true
  try {
    await activePanel()?.handleExport?.()
  } finally {
    exportLoading.value = false
  }
}

watch(
  () => tenantStore.companyCode,
  () => {
    clearPlantCascade()
    trendFilter.value = ''
    hasRows.value = false
    activePanel()?.clear?.()
    void applyDefaultPlantFromCompany()
  },
)

onMounted(async () => {
  await ensureTaktPaginationConfigAsync()
  await applyAnalysisQueryDefaults()
})
</script>
