<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/output/pcba-output/components -->
<!-- 文件名称：PcbaOutputHeaderForm.vue -->
<!-- 功能描述：PCBA日报维护弹窗内嵌表单（上主下从各占约 1/2 级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form pcba-output-form flex h-full min-h-0 flex-col overflow-hidden"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <!-- 上：主表（弹窗视口约 1/2） -->
    <div class="pcba-output-form__master min-h-0 flex-1 overflow-hidden">
    <a-tabs
      v-model:active-key="activeTab"
      class="pcba-output-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/3)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('plantCode')"
                name="plantCode"
              >
                <TaktSelect
                  v-model:value="formState.plantCode"
                  api-url="TaktPlants/options"
                  :placeholder="pi.ph('plantCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('cultureCode')"
                name="cultureCode"
              >
                <TaktSelect
                  v-model:value="formState.cultureCode"
                  dict-type="sys_culture_code"
                  :placeholder="pi.ph('cultureCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('prodCategory')"
                name="prodCategory"
              >
                <TaktSelect
                  v-model:value="formState.prodCategory"
                  dict-type="logistics_manufacturing_prod_category"
                  :placeholder="pi.ph('prodCategory')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('prodDate')"
                name="prodDate"
              >
                <a-date-picker
                  v-model:value="formState.prodDate"
                  :placeholder="pi.ph('prodDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('teamLeaderEmployeeId')"
                name="teamLeaderEmployeeId"
              >
                <TaktSelect
                  v-model:value="formState.teamLeaderEmployeeId"
                  api-url="TaktEmployeeHeaders/options"
                  :placeholder="pi.ph('teamLeaderEmployeeId')"
                  allow-clear
                  @change="handleTeamLeaderChange"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('teamLeaderName')"
                name="teamLeaderName"
              >
                <a-input
                  v-model:value="formState.teamLeaderName"
                  :placeholder="pi.ph('teamLeaderName')"
                  show-count
                  :maxlength="80"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('prodOrderType')"
                name="prodOrderType"
              >
                <a-input
                  v-model:value="formState.prodOrderType"
                  :placeholder="pi.ph('prodOrderType')"
                  show-count
                  :maxlength="4"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('prodOrderCode')"
                name="prodOrderCode"
              >
                <TaktSelect
                  v-model:value="formState.prodOrderCode"
                  api-url="TaktProductionOrders/options"
                  :api-params="prodOrderOptionsParams"
                  :placeholder="pi.ph('prodOrderCode')"
                  :disabled="!!formData?.pcbaOutputHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('modelCode')"
                name="modelCode"
              >
                <a-input
                  v-model:value="formState.modelCode"
                  :placeholder="pi.ph('modelCode')"
                  show-count
                  :maxlength="40"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialCode')"
                name="materialCode"
              >
                <a-input
                  v-model:value="formState.materialCode"
                  :placeholder="pi.ph('materialCode')"
                  show-count
                  :maxlength="20"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('prodBatch')"
                name="prodBatch"
              >
                <a-input
                  v-model:value="formState.prodBatch"
                  :placeholder="pi.ph('prodBatch')"
                  show-count
                  :maxlength="40"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('prodOrderQty')"
                name="prodOrderQty"
              >
                <a-input-number
                  v-model:value="formState.prodOrderQty"
                  :placeholder="pi.ph('prodOrderQty')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-1"
        :tab="t('common.page.form.tabs.basicinfo') + ' (2/3)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="24">
              <a-form-item
                :label="pi.label('serialCode')"
                name="serialCode"
              >
                <a-input
                  v-model:value="formState.serialCode"
                  :placeholder="pi.ph('serialCode')"
                  show-count
                  :maxlength="80"
                  disabled
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-2"
        :tab="t('common.page.form.tabs.basicinfo') + ' (3/3)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="24">
              <a-form-item
                :label="pi.label('tenantCode')"
                name="tenantCode"
              >
                <a-input
                  v-model:value="formState.tenantCode"
                  :placeholder="pi.ph('tenantCode')"
                  show-count
                  :maxlength="20"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('companyCode')"
                name="companyCode"
              >
                <TaktSelect
                  v-model:value="formState.companyCode"
                  api-url="TaktCompanies/options"
                  :placeholder="pi.ph('companyCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                name="extField"
                class="takt-form-item-ext-field"
              >
                <template #label>
                  <span class="takt-form-ext-field-label">
                    <a-tooltip
                      :title="t('common.page.entity.extfieldhint')"
                      placement="top"
                    >
                      <span class="takt-form-label-hint-icon"><RiQuestionLine class="takt-remix-icon" /></span>
                    </a-tooltip>
                    <span>{{ pi.label('extField') }}</span>
                  </span>
                </template>
                <a-textarea
                  v-model:value="formState.extField"
                  :placeholder="t('common.page.form.placeholder.extfield')"
                  :rows="4"
                  show-count
                  :maxlength="400"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('remark')"
                name="remark"
              >
                <a-textarea
                  v-model:value="formState.remark"
                  :placeholder="pi.ph('remark')"
                  :rows="4"
                  show-count
                  :maxlength="400"
                  allow-clear
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
    </a-tabs>
    </div>
    <!-- 下：子表（弹窗视口约 1/2；表体内横+纵滚动） -->
    <div
      ref="detailHostRef"
      class="pcba-output-form__detail flex min-h-0 flex-1 flex-col overflow-hidden"
    >
    <TaktEditableTable
      ref="pcbaOutputLineTableRef"
      v-model="childPcbaOutputLineRows"
      :columns="pcbaOutputLineFormColumns"
      :title="pcbaOutputLinePi.self()"
      :add-button-entity="pcbaOutputLinePi.self()"
      id-field="pcbaOutputLineId"
      :default-row="createDefaultPcbaOutputLineRow"
      :disabled="loading"
      :enable-vertical-scroll="true"
      :virtual="false"
      :scroll="{ y: detailScrollYPx }"
      section-border
      class="w-full min-h-0 min-w-0 flex-1"
    >
      <template #cell-teamCode="{ record }">
        <TaktSelect
          v-model:value="record.teamCode"
          api-url="TaktProductionTeams/options"
          :api-params="pcbaTeamOptionsParams"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaOutputLinePi.queryPh('teamCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-prodEquipCode="{ record }">
        <TaktSelect
          v-model:value="record.prodEquipCode"
          api-url="TaktProductionEquipments/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaOutputLinePi.queryPh('prodEquipCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-shiftNo="{ record }">
        <TaktSelect
          v-model:value="record.shiftNo"
          dict-type="logistics_manufacturing_shift_category"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaOutputLinePi.ph('shiftNo')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-pcbBoardType="{ record }">
        <TaktSelect
          v-model:value="record.pcbBoardType"
          :dict-type="PCBA_DETAIL_PCB_BOARD_TYPE_DICT"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaOutputLinePi.ph('pcbBoardType')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-panelSide="{ record }">
        <TaktSelect
          v-model:value="record.panelSide"
          dict-type="logistics_manufacturing_pcba_side_category"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaOutputLinePi.ph('panelSide')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-completedStatus="{ record }">
        <TaktSelect
          v-model:value="record.completedStatus"
          dict-type="logistics_manufacturing_pcba_completed_status"
          force-select
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaOutputLinePi.ph('completedStatus')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-downtimeReason="{ record }">
        <TaktSelect
          v-model:value="record.downtimeReason"
          mode="multiple"
          :dict-type="PCBA_DETAIL_DOWNTIME_REASON_DICT"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaOutputLinePi.ph('downtimeReason')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-unachievedReason="{ record }">
        <TaktSelect
          v-model:value="record.unachievedReason"
          mode="multiple"
          :dict-type="PCBA_DETAIL_UNACHIEVED_REASON_DICT"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaOutputLinePi.ph('unachievedReason')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-isObsolete="{ record }">
        <TaktSelect
          v-model:value="record.isObsolete"
          dict-type="sys_yes_no"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaOutputLinePi.ph('isObsolete')"
          :disabled="loading"
          allow-clear
        />
      </template>
    </TaktEditableTable>
    </div>
  </a-form>
</template>

<script setup lang="ts">
/**
 * PCBA日报实体 达成率维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/output/pcba-output/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import { message } from 'ant-design-vue'
import type { Rule } from 'ant-design-vue/es/form'
import { usePcbaOutputHeaderI18n } from '../composables/usePcbaOutputHeaderI18n'
import {
  TAKT_TABLE_HEADER_FALLBACK_PX,
  TAKT_TABLE_SCROLL_Y_MIN,
  TAKT_TABLE_SUMMARY_ROW_HEIGHT_PX,
} from '@/utils/tableScroll'

/** 实体字段 i18n */
const pi = usePcbaOutputHeaderI18n()

/** 页面静态文案前缀（机种/点数/工时校验提示） */
const PCBA_OUTPUT_PAGE_I18N = 'logistics.manufacturing.output.pcba-output.page'

import type { PcbaOutputHeaderCreate } from '@/types/logistics/manufacturing/output/pcbaOutputHeader.types'
import {
  buildPcbaProductionTeamOptionsParams,
} from '../../composables/productionTeamCategory'
import {
  PCBA_DETAIL_DOWNTIME_REASON_DICT,
  PCBA_DETAIL_PCB_BOARD_TYPE_DICT,
  PCBA_DETAIL_UNACHIEVED_REASON_DICT,
} from '../composables/pcbaOutputLineDictFormat'
import { usePcbaOutputLineDictFormat } from '../composables/usePcbaOutputLineDictFormat'
import { RiQuestionLine } from '@remixicon/vue'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useUserStore } from '@/stores/identity/useUserStore'
import {
  applyProductionOrderFormFillToMaster,
  fetchProductionOrderFormFill,
  mapFormFillDefaultDetailsToPcbaRows,
  MANUFACTURING_DEFAULT_SHIFT_DAY,
} from '../../composables/useProductionOrderFormFill'

/** i18n 翻译函数 */
const { t } = useI18n()

/** Pinia：租户上下文 */
const tenantStore = useTenantStore()
/** Pinia：用户上下文（当前公司 CultureCode 注入源） */
const userStore = useUserStore()

/**
 * 上下文隔离字段：租户 / 公司 / CultureCode / PlantCode（登录或公司切换注入；工厂可选改）
 * @param target 表单数据
 * @param force 为 true 时强制覆盖（新增态或上下文切换）
 */
function applyScopeDefaults(target: Record<string, unknown>, force = false) {
  if (force || !target.tenantCode) {
    target.tenantCode = tenantStore.tenantCode
  }
  if (force || !target.companyCode) {
    target.companyCode = tenantStore.companyCode
  }
  if (force || !target.cultureCode) {
    target.cultureCode = userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? ''
  }
  if (force || !target.plantCode) {
    const nextPlant = tenantStore.currentCompanyRelatedPlant || ''
    if (nextPlant) {
      target.plantCode = nextPlant
    }
  }
}
/** 表单内容区高度 class（字段多时 tab-10 行） */
const formContentClass = computed(() => (formFields.length > 10 ? 'takt-form-content-rows-10' : 'takt-form-content-rows-5'))
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["tenantCode","companyCode","cultureCode","plantCode","prodCategory","prodDate","teamLeaderEmployeeId","teamLeaderName","prodOrderType","prodOrderCode","modelCode","materialCode","prodBatch","prodOrderQty","serialCode","extField","remark"]

import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { resolveNextDetailLineNumber } from '@/utils/taktSequence'
import { usePcbaOutputLineI18n } from '../composables/usePcbaOutputLineI18n'

const pcbaOutputLinePi = usePcbaOutputLineI18n()
/** 子表字典：PCB板别等 Label/Value 转换 */
const { hydrateDetailDictFields, formatDetailDictFieldsForSubmit } = usePcbaOutputLineDictFormat()

/** 弹窗/表格内 TaktSelect 下拉挂载容器（避免 overflow 裁剪与表头列错位） */
function getSelectPopupContainer(triggerNode?: HTMLElement): HTMLElement {
  return triggerNode?.ownerDocument?.body ?? document.body
}

const childPcbaOutputLineRows = ref<Record<string, unknown>[]>([])
const pcbaOutputLineTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 子表半区宿主（弹窗视口约 1/2） */
const detailHostRef = ref<HTMLElement | null>(null)
/** 子表 scroll.y（半区内扣除标题/表头/汇总） */
const detailScrollYPx = ref(TAKT_TABLE_SCROLL_Y_MIN)
let detailHostResizeObserver: ResizeObserver | null = null

/**
 * 按子表半区实测 scroll.y
 */
function recalcDetailScrollYPx(): void {
  const host = detailHostRef.value
  if (host == null || host.clientHeight <= 0) {
    return
  }
  const tableRoot = host.querySelector('.takt-editable-table') as HTMLElement | null
  const toolbar = tableRoot?.querySelector(':scope > .mb-2') as HTMLElement | null
  const toolbarH = toolbar?.offsetHeight ?? 0
  const sectionPad = 12
  const next = Math.floor(
    host.clientHeight
      - toolbarH
      - sectionPad
      - TAKT_TABLE_HEADER_FALLBACK_PX
      - TAKT_TABLE_SUMMARY_ROW_HEIGHT_PX,
  )
  detailScrollYPx.value = Math.max(TAKT_TABLE_SCROLL_Y_MIN, next)
}

/** 监听弹窗/半区尺寸变化 */
function bindDetailHostResizeObserver(): void {
  detailHostResizeObserver?.disconnect()
  detailHostResizeObserver = null
  const host = detailHostRef.value
  if (host == null || typeof ResizeObserver === 'undefined') {
    return
  }
  const target =
    (host.closest('.ant-modal-content') as HTMLElement | null)
    ?? (host.closest('.ant-modal-body') as HTMLElement | null)
    ?? host
  detailHostResizeObserver = new ResizeObserver(() => {
    recalcDetailScrollYPx()
  })
  detailHostResizeObserver.observe(target)
  detailHostResizeObserver.observe(host)
}

/** 是否已持久化的子表行 */
function isPersistedPcbaOutputLineRow(row: Record<string, unknown>): boolean {
  const id = row.pcbaOutputLineId
  if (id == null || id === '') {
    return false
  }
  return String(id) !== '0'
}

/** 分配下一可用子表行号（含作废行，仅据当前表格行递增） */
function allocateNextPcbaOutputLineNumber(): number {
  const rows = pcbaOutputLineTableRef.value?.getRows?.() ?? childPcbaOutputLineRows.value
  return resolveNextDetailLineNumber(0, rows)
}

/** 子表数值列合计：当日完成数、不良台数、报废台数、报工工时 */
const PCBA_DETAIL_FORM_SUMMARY_SUM_KEYS = new Set([
  'dailyCompletedQty',
  'defectCount',
  'scrapCount',
  'confirmMinutes',
])

/**
 * 构建带合计的数值列
 * @param key 字段名
 * @param width 列宽
 * @returns 列配置
 */
function buildPcbaDetailNumberColumn(key: string, width = 140): TaktEditableTableColumn {
  const column: TaktEditableTableColumn = {
    key,
    title: pcbaOutputLinePi.label(key as 'dailyCompletedQty'),
    editor: 'inputNumber',
    width,
  }
  if (PCBA_DETAIL_FORM_SUMMARY_SUM_KEYS.has(key)) {
    column.summary = 'sum'
  }
  return column
}

/** 子表 pcbaOutputLine 可编辑列（与 TaktPcbaOutputLine 实体业务字段一一对应） */
const pcbaOutputLineFormColumns = computed<TaktEditableTableColumn[]>(() => [
  {
    key: 'prodOrderCode',
    title: pcbaOutputLinePi.label('prodOrderCode'),
    editor: 'readonly',
    width: 140,
  },
  {
    key: 'lineNumber',
    title: pcbaOutputLinePi.label('lineNumber'),
    editor: 'readonly',
    width: 100,
  },
  {
    key: 'teamCode',
    title: pcbaOutputLinePi.label('teamCode'),
    width: 140,
  },
  {
    key: 'shiftNo',
    title: pcbaOutputLinePi.label('shiftNo'),
    width: 120,
  },
  {
    key: 'stdMinutes',
    title: pcbaOutputLinePi.label('stdMinutes'),
    editor: 'readonly',
    width: 120,
  },
  {
    key: 'stdShorts',
    title: pcbaOutputLinePi.label('stdShorts'),
    editor: 'readonly',
    width: 120,
  },
  {
    key: 'pcbBoardType',
    title: pcbaOutputLinePi.label('pcbBoardType'),
    width: 160,
  },
  {
    key: 'panelSide',
    title: pcbaOutputLinePi.label('panelSide'),
    width: 120,
  },
  buildPcbaDetailNumberColumn('batchQty'),
  buildPcbaDetailNumberColumn('dailyCompletedQty'),
  {
    key: 'totalCompletedQty',
    title: pcbaOutputLinePi.label('totalCompletedQty'),
    editor: 'readonly',
    width: 120,
  },
  {
    key: 'completedStatus',
    title: pcbaOutputLinePi.label('completedStatus'),
    width: 200,
  },
  {
    key: 'serialCode',
    title: pcbaOutputLinePi.label('serialCode'),
    editor: 'input',
    width: 140,
  },
  buildPcbaDetailNumberColumn('defectCount'),
  buildPcbaDetailNumberColumn('scrapCount'),
  {
    key: 'scrapReason',
    title: pcbaOutputLinePi.label('scrapReason'),
    editor: 'input',
    width: 180,
    allowClear: true,
    placeholder: pcbaOutputLinePi.ph('scrapReason'),
  },
  {
    key: 'inputMinutes',
    title: pcbaOutputLinePi.label('inputMinutes'),
    editor: 'readonly',
    width: 120,
  },
  {
    key: 'actualMinutes',
    title: pcbaOutputLinePi.label('actualMinutes'),
    editor: 'readonly',
    width: 120,
  },
  buildPcbaDetailNumberColumn('repairMinutes'),
  buildPcbaDetailNumberColumn('handInsertLossMinutes'),
  buildPcbaDetailNumberColumn('correctionLossMinutes'),
  buildPcbaDetailNumberColumn('switchCount'),
  buildPcbaDetailNumberColumn('switchTime'),
  buildPcbaDetailNumberColumn('stopTime'),
  buildPcbaDetailNumberColumn('totalMinutes'),
  // 生产时段→设备→直接/间接人员→人员/设备标准产能→停线…→未达成…→报工工时/混合生产（只读）
  {
    key: 'timePeriod',
    title: pcbaOutputLinePi.label('timePeriod'),
    editor: 'input',
    width: 140,
  },
  {
    key: 'prodEquipCode',
    title: pcbaOutputLinePi.label('prodEquipCode'),
    width: 140,
  },
  buildPcbaDetailNumberColumn('directLabor'),
  buildPcbaDetailNumberColumn('indirectLabor'),
  // 人员/设备标准产能：只读派生；排在间接人员与停线时间之间
  {
    key: 'stdLaborCapacity',
    title: pcbaOutputLinePi.label('stdLaborCapacity'),
    editor: 'readonly',
    width: 140,
  },
  {
    key: 'stdEquipmentCapacity',
    title: pcbaOutputLinePi.label('stdEquipmentCapacity'),
    editor: 'readonly',
    width: 140,
  },
  buildPcbaDetailNumberColumn('downtimeMinutes'),
  {
    key: 'downtimeReason',
    title: pcbaOutputLinePi.label('downtimeReason'),
    width: 160,
    allowClear: true,
    placeholder: pcbaOutputLinePi.ph('downtimeReason'),
  },
  {
    key: 'downtimeDescription',
    title: pcbaOutputLinePi.label('downtimeDescription'),
    editor: 'textarea',
    rows: 1,
    placeholder: pcbaOutputLinePi.ph('downtimeDescription'),
    width: 180,
  },
  {
    key: 'unachievedReason',
    title: pcbaOutputLinePi.label('unachievedReason'),
    width: 160,
    allowClear: true,
    placeholder: pcbaOutputLinePi.ph('unachievedReason'),
  },
  {
    key: 'unachievedDescription',
    title: pcbaOutputLinePi.label('unachievedDescription'),
    editor: 'textarea',
    rows: 1,
    placeholder: pcbaOutputLinePi.ph('unachievedDescription'),
    width: 180,
  },
  {
    key: 'confirmMinutes',
    title: pcbaOutputLinePi.label('confirmMinutes'),
    editor: 'readonly',
    width: 120,
    summary: 'sum',
  },
  {
    key: 'mixedProd',
    title: pcbaOutputLinePi.label('mixedProd'),
    editor: 'readonly',
    width: 120,
  },
  {
    key: 'achievementRate',
    title: pcbaOutputLinePi.label('achievementRate'),
    editor: 'readonly',
    width: 120,
  },
  {
    key: 'isObsolete',
    title: pcbaOutputLinePi.label('isObsolete'),
    width: 120,
  },
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<PcbaOutputHeaderCreate & { pcbaOutputHeaderId?: string }> | null | undefined) {
  const rows_pcbaOutputLine = readUnknownRecordList(copyUnknownRecord(val).lines)
  childPcbaOutputLineRows.value = rows_pcbaOutputLine.map((row) => {
    const next = { ...row }
    hydrateDetailDictFields(next)
    return next
  })
}

/** 新建空行默认值（字段与实体对齐） */
function createDefaultPcbaOutputLineRow(): Record<string, unknown> {
  return {
    prodOrderCode: String(formState.prodOrderCode ?? '').trim(),
    lineNumber: allocateNextPcbaOutputLineNumber(),
    timePeriod: '',
    operationDesc: '',
    teamCode: '',
    prodEquipCode: '',
    directLabor: 0,
    indirectLabor: 0,
    shiftNo: MANUFACTURING_DEFAULT_SHIFT_DAY,
    stdMinutes: 0,
    stdLaborCapacity: 0,
    stdShorts: 0,
    stdEquipmentCapacity: 0,
    pcbBoardType: '',
    panelSide: '',
    batchQty: 0,
    dailyCompletedQty: 0,
    totalCompletedQty: 0,
    completedStatus: 0,
    serialCode: '',
    defectCount: 0,
    scrapCount: 0,
    scrapReason: '',
    downtimeMinutes: 0,
    downtimeReason: '',
    downtimeDescription: '',
    inputMinutes: 0,
    actualMinutes: 0,
    repairMinutes: 0,
    handInsertLossMinutes: 0,
    correctionLossMinutes: 0,
    switchCount: 0,
    switchTime: 0,
    stopTime: 0,
    totalMinutes: 0,
    unachievedReason: '',
    unachievedDescription: '',
    confirmMinutes: 0,
    mixedProd: 0,
    achievementRate: 0,
    isObsolete: 0,
  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = String(props.formData?.pcbaOutputHeaderId ?? '').trim()
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    lines: (pcbaOutputLineTableRef.value?.getRows?.() ?? childPcbaOutputLineRows.value).map((row) => {
      const normalized = {
        ...row,
        tenantCode: tenantStore.tenantCode,
        companyCode: tenantStore.companyCode,
        cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
        // 新增时主表尚未落库：须传 0，禁止 ""（后端 long 无法反序列化空串）
        pcbaOutputHeaderId: isUpdate ? masterId : 0,
        prodOrderCode: String(row.prodOrderCode ?? '').trim() || String(formState.prodOrderCode ?? '').trim(),
      }
      formatDetailDictFieldsForSubmit(normalized)
      if (isUpdate && isPersistedPcbaOutputLineRow(row)) {
        normalized.pcbaOutputLineId = row.pcbaOutputLineId
      } else {
        delete normalized.pcbaOutputLineId
      }
      // 工序描述仅前端按工作中心校验用，不提交
      delete normalized.operationDesc
      return normalized
    }),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<PcbaOutputHeaderCreate & { pcbaOutputHeaderId?: string }> | null
  /** 父级提交 loading，禁用表单项 */
  loading?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  formData: null,
  loading: false,
})

/** a-form 实例 ref */
const formRef = ref()
/** 表单双向绑定模型 */
const formState = reactive<Record<string, unknown>>({})

/** 班组下拉：按工厂 + PCBA 分类 */
const pcbaTeamOptionsParams = computed(() =>
  buildPcbaProductionTeamOptionsParams(
    String(formState.plantCode ?? '').trim() || tenantStore.currentCompanyRelatedPlant || '',
  ),
)

/** 工单下拉：按工厂过滤 */
const prodOrderOptionsParams = computed(() => {
  const plant =
    String(formState.plantCode ?? '').trim() || tenantStore.currentCompanyRelatedPlant || ''
  return plant ? { plantCode: plant } : {}
})

/** 表单字段默认值（字典 IsDefault=1，来自 TaktDictLineSeedData） */
const FORM_FIELD_DEFAULTS: Record<string, string | number> = {
  prodCategory: "FPP"
}

/** 写入表单默认值（新增 / resetFields / 弹窗再次打开时） */
function applyFormDefaults(target: Record<string, unknown>) {
  Object.assign(target, FORM_FIELD_DEFAULTS)
}

/** Pinia：字典缓存（TaktSelect dict-type 渲染前预热，避免选项空白） */
const dictLineStore = useDictLineStore()

/** 表单挂载：预热字典 + 半区高度测量 */
onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
  void nextTick(() => {
    recalcDetailScrollYPx()
    bindDetailHostResizeObserver()
  })
  if (typeof window !== 'undefined') {
    window.addEventListener('resize', recalcDetailScrollYPx)
  }
})

onBeforeUnmount(() => {
  detailHostResizeObserver?.disconnect()
  detailHostResizeObserver = null
  if (typeof window !== 'undefined') {
    window.removeEventListener('resize', recalcDetailScrollYPx)
  }
})

/** 编辑态灌入 formData；新增态恢复默认值（须含 pcbaOutputHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.pcbaOutputHeaderId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])
    delete next.lines
      applyScopeDefaults(next)
      Object.assign(formState, next)
    syncChildRowsFromFormData(val)
      formRef.value?.clearValidate()
    } else {
      Object.keys(formState).forEach((k) => delete formState[k])
      if (val && typeof val === 'object' && Object.keys(val).length > 0) {
        Object.assign(formState, val)
      }
      applyFormDefaults(formState)
      applyScopeDefaults(formState, true)
      formRef.value?.clearValidate()
    }
    void nextTick(() => {
      recalcDetailScrollYPx()
      bindDetailHostResizeObserver()
    })
  },
  { immediate: true }
)

/** 公司/租户切换时，新增态表单同步隔离字段 */
watch(
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture, tenantStore.currentCompanyRelatedPlant] as const,
  () => {
    if (!props.formData?.pcbaOutputHeaderId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 选工单 / 改生产日期时回填主表只读字段，并按标准工序生成子表预览行（仅新增态） */
let pcbaProdOrderFillSeq = 0
watch(
  () => [formState.prodOrderCode, formState.prodDate] as const,
  async ([prodOrderCode, prodDate]) => {
    if (props.formData?.pcbaOutputHeaderId) {
      return
    }
    const code = String(prodOrderCode ?? '').trim()
    if (!code) {
      formState.prodOrderType = ''
      formState.modelCode = ''
      formState.materialCode = ''
      formState.prodBatch = ''
      formState.prodOrderQty = undefined
      formState.serialCode = ''
      childPcbaOutputLineRows.value = []
      return
    }
    const seq = ++pcbaProdOrderFillSeq
    const fill = await fetchProductionOrderFormFill(code, {
      plantCode: String(formState.plantCode ?? '').trim() || undefined,
      prodDate: String(prodDate ?? '').trim().slice(0, 10) || undefined,
      includeDefaultDetails: true,
    })
    if (seq !== pcbaProdOrderFillSeq) {
      return
    }
    if (!fill) {
      return
    }
    applyProductionOrderFormFillToMaster(formState, fill, false)
    childPcbaOutputLineRows.value = mapFormFillDefaultDetailsToPcbaRows(
      fill.defaultDetails,
      code,
    ).map((row) => {
      const next = { ...row }
      hydrateDetailDictFields(next)
      return next
    })
    warnPcbaFillMissingMasterData(childPcbaOutputLineRows.value)
    void nextTick(() => {
      recalcDetailScrollYPx()
      bindDetailHostResizeObserver()
      void formRef.value?.validateFields?.(['modelCode']).catch(() => undefined)
    })
  }
)

/**
 * 数值是否有效且大于 0（0/空视为未维护）
 * @param value 待检查值
 * @returns 有效正数则为 true
 */
function isPositiveNumber(value: unknown): boolean {
  if (value === undefined || value === null || value === '') {
    return false
  }
  const num = typeof value === 'number' ? value : Number(value)
  return Number.isFinite(num) && num > 0
}

/**
 * 工序描述是否按工时校验（含「手插修」或「制一」→ 标准工时；否则 → 标准点数）
 * @param operationDesc 工序描述
 * @returns 需校验标准工时则为 true
 */
function requiresStdMinutesByOperationDesc(operationDesc: unknown): boolean {
  const desc = String(operationDesc ?? '')
  return desc.includes('手插修') || desc.includes('制一')
}

/**
 * 按工作中心工序描述校验明细标准点数/工时是否已维护
 * @param rows 子表行（须含 operationDesc / stdMinutes / stdShorts）
 * @returns 各行按规则均有效则为 true
 */
function hasValidStdPointAndHour(rows: readonly Record<string, unknown>[]): boolean {
  if (!rows.length) {
    return false
  }
  return rows.every((row) => {
    const desc = String(row.operationDesc ?? '').trim()
    if (!desc) {
      // 编辑回显可能无工序描述：工时或点数任一已维护即可
      return isPositiveNumber(row.stdMinutes) || isPositiveNumber(row.stdShorts)
    }
    if (requiresStdMinutesByOperationDesc(desc)) {
      return isPositiveNumber(row.stdMinutes)
    }
    return isPositiveNumber(row.stdShorts)
  })
}

/**
 * 选工单回填后：机种或点数/工时缺失时即时提示
 * @param rows 当前子表行
 */
function warnPcbaFillMissingMasterData(rows: readonly Record<string, unknown>[]): void {
  if (!String(formState.modelCode ?? '').trim()) {
    message.warning(t(`${PCBA_OUTPUT_PAGE_I18N}.validation.modelEmpty`))
  }
  if (!hasValidStdPointAndHour(rows)) {
    message.warning(t(`${PCBA_OUTPUT_PAGE_I18N}.validation.stdPointOrHourEmpty`))
  }
}

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  prodCategory: [
    {
      required: true,
      message: pi.ph('prodCategory'),
      trigger: 'change'
    }
  ],
  prodDate: [
    {
      required: true,
      message: pi.ph('prodDate'),
      trigger: 'change'
    }
  ],
  prodOrderCode: [
    {
      required: true,
      message: pi.ph('prodOrderCode'),
      trigger: 'change'
    }
  ],
  modelCode: [
    {
      validator: async (_rule, value) => {
        if (!String(value ?? '').trim()) {
          return Promise.reject(t(`${PCBA_OUTPUT_PAGE_I18N}.validation.modelEmpty`))
        }
        return Promise.resolve()
      },
      trigger: 'change',
    },
  ],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  const detailRows =
    pcbaOutputLineTableRef.value?.getRows?.() ?? childPcbaOutputLineRows.value
  if (!hasValidStdPointAndHour(detailRows)) {
    message.warning(t(`${PCBA_OUTPUT_PAGE_I18N}.validation.stdPointOrHourEmpty`))
    throw new Error('pcba-output-std-point-or-hour-empty')
  }
  await pcbaOutputLineTableRef.value?.validate?.()
  return formState
}

/**
 * 班长变更：回填员工姓名（选项 ExtValue=EmployeeName）
 * @param value 员工 Id
 * @param option 下拉选项
 */
function handleTeamLeaderChange(
  value: string | number | (string | number)[] | undefined,
  option: { label?: string; dictLabel?: string; extValue?: string } | Array<{ label?: string; dictLabel?: string; extValue?: string }> | unknown,
) {
  if (value === undefined || value === null || value === '') {
    formState.teamLeaderName = ''
    return
  }
  const opt = Array.isArray(option) ? option[0] : option
  const rec = opt && typeof opt === 'object'
    ? (opt as { label?: string; dictLabel?: string; extValue?: string })
    : undefined
  formState.teamLeaderName = String(rec?.extValue ?? rec?.label ?? rec?.dictLabel ?? '').trim()
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if (payload.teamLeaderEmployeeId === undefined || payload.teamLeaderEmployeeId === null || payload.teamLeaderEmployeeId === '') {
    delete payload.teamLeaderEmployeeId
    payload.teamLeaderName = ''
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }
  if (props.formData?.pcbaOutputHeaderId) {
    payload.pcbaOutputHeaderId = props.formData.pcbaOutputHeaderId
  }
  return payload
}

/** 重置表单与子表行（弹窗未 destroy 时父级 nextTick 也会调用） */
function resetFields() {
  Object.keys(formState).forEach((k) => delete formState[k])
  if (props.formData && typeof props.formData === 'object') {
    Object.assign(formState, props.formData)
  }
  applyFormDefaults(formState)
  applyScopeDefaults(formState, !props.formData?.pcbaOutputHeaderId)
  childPcbaOutputLineRows.value = []
  pcbaOutputLineTableRef.value?.resetRows?.()
  activeTab.value = 'tab-0'
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

<style scoped lang="css">
/* 上主下从各占弹窗 body 约 1/2；主表区内部滚动，子表用 scroll.y */
.pcba-output-form__master {
  display: flex;
  flex-direction: column;
  min-height: 0;
}

.pcba-output-form__master :deep(.pcba-output-form-tabs.ant-tabs) {
  display: flex;
  flex: 1 1 auto;
  flex-direction: column;
  min-height: 0;
  height: 100%;
}

.pcba-output-form__master :deep(.ant-tabs-nav) {
  flex-shrink: 0;
  margin-bottom: 8px;
}

.pcba-output-form__master :deep(.ant-tabs-content-holder) {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.pcba-output-form__master :deep(.ant-tabs-content),
.pcba-output-form__master :deep(.ant-tabs-tabpane) {
  height: 100%;
}
</style>
