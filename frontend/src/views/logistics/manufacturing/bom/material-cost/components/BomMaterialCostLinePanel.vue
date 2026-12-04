<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/bom/material-cost/components -->
<!-- 文件名称：BomMaterialCostLinePanel.vue -->
<!-- 功能描述：BOM 物料成本汇总表主表实体右侧明细 bomMaterialCostLine 独立 CRUD（按主表选中 bomMaterialCostHeaderId 分页） -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <div class="material-cost-line-panel flex h-full min-h-0 flex-col overflow-hidden">
    <TaktQueryBar
      v-model="queryKeyword"
      :placeholder="searchPlaceholder"
      :loading="loading"
      @search="handleSearch"
      @reset="handleQueryReset"
    >
      <template #leading>
        <a-range-picker
          v-model:value="listPeriodRange"
          picker="month"
          format="YYYY-MM"
          value-format="YYYY-MM"
          :placeholder="[t('common.page.form.periodRange'), t('common.page.form.periodRange')]"
          :disabled-date="listPeriodLimit.disabledDate"
          @calendar-change="listPeriodLimit.onCalendarChange"
          @open-change="listPeriodLimit.onOpenChange"
        />
      </template>
    </TaktQueryBar>
    <TaktToolsBar
      create-permission="logistics:manufacturing:bom:material:cost:create"
      update-permission="logistics:manufacturing:bom:material:cost:update"
      delete-permission="logistics:manufacturing:bom:material:cost:delete"
      import-permission="logistics:manufacturing:bom:material:cost:import"
      export-permission="logistics:manufacturing:bom:material:cost:export"
      :show-create="true"
      :show-update="true"
      :show-delete="true"
      :show-expand="false"
      :show-refresh="true"

      :show-import="true"
      :show-export="true"
      :show-advanced-query="true"
      :show-column-setting="true"
      :show-fullscreen="true"
      :import-disabled="!hasMasterSelection"
      :export-disabled="!hasMasterSelection"
      :import-loading="loading"
      :export-loading="loading"
      @import="handleImport"
      @export="handleExport"
      @advanced-query="handleAdvancedQuery"
      @column-setting="handleColumnSetting"
      :create-disabled="!hasMasterSelection"
      :update-disabled="updateDisabled"
      :delete-disabled="deleteDisabled"
      :create-loading="loading"
      :update-loading="loading"
      :delete-loading="loading"
      :refresh-loading="loading"
      @create="handleCreate"
      @update="handleUpdate"
      @delete="handleDelete"
      @refresh="handleRefresh"
    />
    <div
      ref="detailTableWrapRef"
      class="material-cost-line-panel__table-wrap min-h-0 flex-1 overflow-hidden"
    >
      <TaktSingleTable
        class="h-full min-h-0"
        :columns="columns"
        entity-scope="company"
        :data-source="dataSource"
        :loading="loading"
        :stripe="true"
        :virtual="true"
        :row-key="getBomMaterialCostLineId"
        :row-selection="rowSelection"
        :custom-row="onClickRow"
        :visible-column-keys="visibleColumnKeys"
        id-column-key="bomMaterialCostLineId"
        :show-pagination="true"
        v-model:current="currentPage"
        v-model:page-size="pageSize"
        :total="total"
        scroll-layout="headerLineLr"
        table-mode="masterDetailDetail"
        :scroll="{ y: detailTableScrollY }"
        :show-row-selection="true"
        @change="handleTableChange"
        @pagination-change="handleMasterDetailPaginationChange"
        @resize-column="handleResizeColumn"
      >
        <template #summary>
          <a-table-summary fixed>
            <a-table-summary-row>
              <a-table-summary-cell :index="0" />
              <a-table-summary-cell
                v-for="cell in summaryCells"
                :key="cell.key"
                :index="cell.index"
              >
                <span class="text-sm font-medium">{{ cell.text }}</span>
              </a-table-summary-cell>
            </a-table-summary-row>
          </a-table-summary>
        </template>
      </TaktSingleTable>
    </div>
    <TaktModal
      v-model:open="formVisible"
      :title="formTitle"
      :width="formModalWidthPx"
      :confirm-loading="formLoading"
      @ok="handleFormSubmit"
      @cancel="handleFormCancel"
    >
      <BomMaterialCostLineForm
        ref="formRef"
        :form-data="formData"
        :master-id="masterBomMaterialCostHeaderId"
        :master-row="selecmedMasterRow"
        :loading="formLoading"
      />
    </TaktModal>

    <TaktQueryDrawer
      v-model:open="advancedQueryVisible"
      v-model:visible-field-keys="visibleQueryFieldKeys"
      :fields="queryFieldsMeta"
      storage-key="takt-query-fields-logistics-manufacturing-bom-material-cost-material-cost-line"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('cultureCode')">
      <a-form-item :label="pi.queryLabel('cultureCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.cultureCode"
          dict-type="sys_culture_code"
          :placeholder="pi.queryPh('cultureCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('bomLevel')">
      <a-form-item :label="pi.queryLabel('bomLevel')">
        <a-input
          v-model:value="advancedQueryForm.bomLevel"
          :placeholder="pi.queryPh('bomLevel', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('bomItemCode')">
      <a-form-item :label="pi.queryLabel('bomItemCode')">
        <a-input
          v-model:value="advancedQueryForm.bomItemCode"
          :placeholder="pi.queryPh('bomItemCode', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('productCode')">
      <a-form-item :label="pi.queryLabel('productCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.productCode"
          api-url="TaktMaterialPlants/options"
          :placeholder="pi.queryPh('productCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('lineNumber')">
      <a-form-item :label="pi.queryLabel('lineNumber')">
        <a-input-number
          v-model:value="advancedQueryForm.lineNumber"
          :placeholder="pi.queryPh('lineNumber', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('productDescription')">
      <a-form-item :label="pi.queryLabel('productDescription')">
        <a-textarea
          v-model:value="advancedQueryForm.productDescription"
          :placeholder="pi.queryPh('productDescription', 'optional')"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('componentCode')">
      <a-form-item :label="pi.queryLabel('componentCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.componentCode"
          api-url="TaktMaterialPlants/options"
          :placeholder="pi.queryPh('componentCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('componentDescription')">
      <a-form-item :label="pi.queryLabel('componentDescription')">
        <a-textarea
          v-model:value="advancedQueryForm.componentDescription"
          :placeholder="pi.queryPh('componentDescription', 'optional')"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('componentQuantity')">
      <a-form-item :label="pi.queryLabel('componentQuantity')">
        <a-input-number
          v-model:value="advancedQueryForm.componentQuantity"
          :placeholder="pi.queryPh('componentQuantity', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('batchIndicator')">
      <a-form-item :label="pi.queryLabel('batchIndicator')">
        <a-input
          v-model:value="advancedQueryForm.batchIndicator"
          :placeholder="pi.queryPh('batchIndicator', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('productionRelated')">
      <a-form-item :label="pi.queryLabel('productionRelated')">
        <a-input
          v-model:value="advancedQueryForm.productionRelated"
          :placeholder="pi.queryPh('productionRelated', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('pcbSectIndicator')">
      <a-form-item :label="pi.queryLabel('pcbSectIndicator')">
        <a-input
          v-model:value="advancedQueryForm.pcbSectIndicator"
          :placeholder="pi.queryPh('pcbSectIndicator', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchaseType')">
      <a-form-item :label="pi.queryLabel('purchaseType')">
        <a-input
          v-model:value="advancedQueryForm.purchaseType"
          :placeholder="pi.queryPh('purchaseType', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('specialProcurementType')">
      <a-form-item :label="pi.queryLabel('specialProcurementType')">
        <a-input
          v-model:value="advancedQueryForm.specialProcurementType"
          :placeholder="pi.queryPh('specialProcurementType', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('profitCenterCode')">
      <a-form-item :label="pi.queryLabel('profitCenterCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.profitCenterCode"
          api-url="TaktProfitCenters/options"
          :placeholder="pi.queryPh('profitCenterCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('movingAveragePrice')">
      <a-form-item :label="pi.queryLabel('movingAveragePrice')">
        <a-input-number
          v-model:value="advancedQueryForm.movingAveragePrice"
          :placeholder="pi.queryPh('movingAveragePrice', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('movingPriceUnit')">
      <a-form-item :label="pi.queryLabel('movingPriceUnit')">
        <a-input-number
          v-model:value="advancedQueryForm.movingPriceUnit"
          :placeholder="pi.queryPh('movingPriceUnit', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('movingPriceCurrencyCode')">
      <a-form-item :label="pi.queryLabel('movingPriceCurrencyCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.movingPriceCurrencyCode"
          dict-type="accounting_financial_currency_code"
          :placeholder="pi.queryPh('movingPriceCurrencyCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('standardPrice')">
      <a-form-item :label="pi.queryLabel('standardPrice')">
        <a-input-number
          v-model:value="advancedQueryForm.standardPrice"
          :placeholder="pi.queryPh('standardPrice', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('standardPriceUnit')">
      <a-form-item :label="pi.queryLabel('standardPriceUnit')">
        <a-input-number
          v-model:value="advancedQueryForm.standardPriceUnit"
          :placeholder="pi.queryPh('standardPriceUnit', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('standardCurrencyCode')">
      <a-form-item :label="pi.queryLabel('standardCurrencyCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.standardCurrencyCode"
          dict-type="accounting_financial_currency_code"
          :placeholder="pi.queryPh('standardCurrencyCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchaseOrganization')">
      <a-form-item :label="pi.queryLabel('purchaseOrganization')">
        <a-input
          v-model:value="advancedQueryForm.purchaseOrganization"
          :placeholder="pi.queryPh('purchaseOrganization', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('supplierCode')">
      <a-form-item :label="pi.queryLabel('supplierCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.supplierCode"
          api-url="TaktSuppliers/options"
          :placeholder="pi.queryPh('supplierCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchaseGroup')">
      <a-form-item :label="pi.queryLabel('purchaseGroup')">
        <TaktSelect
          v-model:value="advancedQueryForm.purchaseGroup"
          api-url="TaktPurchaseGroups/options"
          :placeholder="pi.queryPh('purchaseGroup', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netPurchasePrice')">
      <a-form-item :label="pi.queryLabel('netPurchasePrice')">
        <a-input-number
          v-model:value="advancedQueryForm.netPurchasePrice"
          :placeholder="pi.queryPh('netPurchasePrice', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchasePriceUnit')">
      <a-form-item :label="pi.queryLabel('purchasePriceUnit')">
        <a-input-number
          v-model:value="advancedQueryForm.purchasePriceUnit"
          :placeholder="pi.queryPh('purchasePriceUnit', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchaseCurrencyCode')">
      <a-form-item :label="pi.queryLabel('purchaseCurrencyCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.purchaseCurrencyCode"
          dict-type="accounting_financial_currency_code"
          :placeholder="pi.queryPh('purchaseCurrencyCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('periodCode')">
      <a-form-item :label="pi.queryLabel('periodCode')">
        <a-date-picker
          v-model:value="advancedQueryForm.periodCode"
          :placeholder="pi.queryPh('periodCode', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('costingDateStart')">
      <a-form-item :label="pi.queryLabel('costingDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.costingDateStart"
          :placeholder="pi.queryPh('costingDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('costingDateEnd')">
      <a-form-item :label="pi.queryLabel('costingDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.costingDateEnd"
          :placeholder="pi.queryPh('costingDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('createdAtStart')">
      <a-form-item :label="pi.queryLabel('createdAtStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.createdAtStart"
          :placeholder="pi.queryPh('createdAtStart', 'select')"
          value-format="YYYY-MM-DD HH:mm:ss"
            show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('createdAtEnd')">
      <a-form-item :label="pi.queryLabel('createdAtEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.createdAtEnd"
          :placeholder="pi.queryPh('createdAtEnd', 'select')"
          value-format="YYYY-MM-DD HH:mm:ss"
            show-time
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('extField')">
      <a-form-item
        name="extField"
        class="takt-form-item-ext-field"
        :label-col="{ style: { width: 'auto', maxWidth: 'none', flex: '0 0 auto' } }"
        :wrapper-col="{ style: { flex: '1 1 0', minWidth: 0 } }"
      >
        <template #label>
          <span class="takt-form-ext-field-label">
            <a-tooltip
              :title="t('common.page.entity.extfieldhint')"
              placement="top"
            >
              <span class="takt-form-label-hint-icon"><RiQuestionLine class="takt-remix-icon" /></span>
            </a-tooltip>
            <span>{{ pi.queryLabel('extField') }}</span>
          </span>
        </template>
        <a-textarea
          v-model:value="advancedQueryForm.extField"
          :placeholder="t('common.page.form.placeholder.extfield')"
            :rows="4"
            show-count
            :maxlength="400"
            allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('remark')">
      <a-form-item :label="pi.queryLabel('remark')">
        <a-textarea
          v-model:value="advancedQueryForm.remark"
          :placeholder="pi.queryPh('remark', 'optional')"
            :rows="4"
            show-count
            :maxlength="400"
            allow-clear
        />
      </a-form-item>
      </div>
      </template>
    </TaktQueryDrawer>
    <!-- 导入对话框 -->
    <TaktModal
      v-model:open="importVisible"
      :title="t('common.dialog.title.import', { entity: pi.self() })"
      :width="600"
      :footer="null"
      :cancel-text="t('common.page.button.close')"
      @cancel="handleImportCancel"
    >
      <TaktImportFile
        v-if="importVisible"
        :entity-i18n-key="BOMMATERIALCOSTLINE_SELF_I18N_KEY"
        file-type="xlsx"
        :sheet-name="excelNames.sheet"
        :template-file-name="excelNames.fileBase"
        :download-template="handleDownloadTemplate"
        :import-file="handleImportFile"
        :max-size="10"
        :max-rows="1000"
        @success="handleImportSuccess"
      />
    </TaktModal>
    <TaktColumnDrawer
      v-model:open="columnSettingVisible"
      :columns="columns"
      :checked-keys="visibleColumnKeys"
      id-column-key="bomMaterialCostLineId"
      action-column-key="action"
      entity-scope="company"
      table-mode="masterDetailDetail"
      @update:checked-keys="handleColumnKeysChange"
      @reset="handleColumnSettingReset"
    />
  </div>
</template>

<script setup lang="ts">
/**
 * BOM 物料成本汇总表子表 bomMaterialCostLine 右栏面板
 * @module views/logistics/manufacturing/bom/material-cost/components
 */
import { message, Modal } from 'ant-design-vue'
import { readTemplateBlob, readErrorMessage } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { useI18n } from 'vue-i18n'
import { useListPeriodQuery } from '@/composables/useListPeriodQuery'
import { measureHeaderLineLrTableScrollY } from '@/composables/useTaktHeaderLineLrScrollY'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import { TAKT_TABLE_SCROLL_Y_MIN } from '@/utils/tableScroll'
import { getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { taktExcelEntityNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import {
  filterMergedColumnsByDefaultVisible,
  filterTableColumnsByVisibleKeys,
  mergeDefaultColumns,
  normalizeUserTableColumns,
} from '@/utils/tableColumns'
import { formatSummaryValue } from '@/components/business/TaktEditableTable/editableTableUtils'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'
import BomMaterialCostLineForm from './BomMaterialCostLineForm.vue'
import { useBomMaterialCostHeaderMasterContext } from '../composables/useBomMaterialCostHeaderMasterContext'
import {
  getBomMaterialCostLineList,
  getBomMaterialCostLineById,
  createBomMaterialCostLine,
  updateBomMaterialCostLine,
  deleteBomMaterialCostLineById,
  deleteBomMaterialCostLineBatch,
  getBomMaterialCostLineTemplate,
  importBomMaterialCostLine,
  exportBomMaterialCostLine,
} from '@/api/logistics/manufacturing/bom/materialCostLine.api'
import type { BomMaterialCostLine, BomMaterialCostLineQuery } from '@/types/logistics/manufacturing/bom/materialCostLine.types'

import {
  useBomMaterialCostLineI18n,
  BOMMATERIALCOSTLINE_DEFAULT_VISIBLE_COLUMN_KEYS,
  BOMMATERIALCOSTLINE_SUMMARY_SUM_FIELDS,
  BOMMATERIALCOSTLINE_QUERY_STRING_FIELDS,
  BOMMATERIALCOSTLINE_QUERY_FIELDS,
  BOMMATERIALCOSTLINE_SELF_I18N_KEY,
} from '../composables/useMaterialCostLineI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = useBomMaterialCostLineI18n()

const { t } = useI18n()
const { selecmedMasterRow } = useBomMaterialCostHeaderMasterContext()

/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktBomMaterialCostLine')
/** 快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() }),
)

const loading = ref(false)

/** 子表滚动区容器（扣除查询/工具栏后剩余高度） */
const detailTableWrapRef = ref<HTMLElement | null>(null)
/** 子表 scroll.y（按 __table-wrap 实测，避免沿用主表共享高度导致双滚动条） */
const detailTableScrollY = ref(TAKT_TABLE_SCROLL_Y_MIN)
let detailTableScrollResizeObserver: ResizeObserver | null = null

/** 按子表容器重算 scroll.y（扣除表头 + 汇总行，避免合计被裁切或双滚动条） */
function recalcDetailTableScrollY(): void {
  const wrap = detailTableWrapRef.value
  if (!wrap) {
    return
  }
  detailTableScrollY.value = measureHeaderLineLrTableScrollY(wrap, { reserveSummaryRow: true })
}

/** 监听子表容器尺寸变化 */
function startDetailTableScrollObserve(): void {
  stopDetailTableScrollObserve()
  recalcDetailTableScrollY()
  const wrap = detailTableWrapRef.value
  if (!wrap) {
    return
  }
  detailTableScrollResizeObserver = new ResizeObserver(() => {
    recalcDetailTableScrollY()
  })
  detailTableScrollResizeObserver.observe(wrap)
}

/** 停止监听子表容器尺寸 */
function stopDetailTableScrollObserve(): void {
  detailTableScrollResizeObserver?.disconnect()
  detailTableScrollResizeObserver = null
}
const dataSource = ref<BomMaterialCostLine[]>([])
const currentPage = ref(getTaktDefaultPageIndex())
const pageSize = ref(getTaktDefaultPageSize())
const total = ref(0)
const queryKeyword = ref('')

/** 查询栏期间（默认当前月；costingDate） */
const {
  range: listPeriodRange,
  limit: listPeriodLimit,
  reset: resetListPeriod,
  hasPeriod: hasListPeriod,
  applyDateRange: applyListPeriodDate,
} = useListPeriodQuery()

/** 将查询栏期间写入 costingDateStart / costingDateEnd */
function applyListPeriod(query: object): void {
  applyListPeriodDate(query, 'costingDateStart', 'costingDateEnd')
}

const selecmedRow = ref<BomMaterialCostLine | null>(null)
const selecmedRows = ref<BomMaterialCostLine[]>([])
const selecmedRowKeys = ref<(string | number)[]>([])
const formVisible = ref(false)
const formTitle = ref('')
const formData = ref<Partial<BomMaterialCostLine>>({})
const formLoading = ref(false)
const formRef = ref()
/** 表单弹窗宽度：（视口 − 左侧菜单）× 80% */
const formModalWidthPx = useTaktContentModalWidth()


const advancedQueryVisible = ref(false)
/**
 * 是否存在任一业务查询条件（分页除外）；无参时不请求列表/导出
 * @returns {boolean}
 */
function hasAnyListQueryFilter(): boolean {
  const kw = (queryKeyword.value ?? '').trim()
  if (kw.length > 0) {
    return true
  }
  if (hasListPeriod()) {
    return true
  }
  const form = advancedQueryForm.value
  for (const key of BOMMATERIALCOSTLINE_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    return true
  }
  if (form.componentQuantity !== undefined && form.componentQuantity !== null) {
    return true
  }
  if (form.movingAveragePrice !== undefined && form.movingAveragePrice !== null) {
    return true
  }
  if (form.movingPriceUnit !== undefined && form.movingPriceUnit !== null) {
    return true
  }
  if (form.standardPrice !== undefined && form.standardPrice !== null) {
    return true
  }
  if (form.standardPriceUnit !== undefined && form.standardPriceUnit !== null) {
    return true
  }
  if (form.netPurchasePrice !== undefined && form.netPurchasePrice !== null) {
    return true
  }
  if (form.purchasePriceUnit !== undefined && form.purchasePriceUnit !== null) {
    return true
  }
  return false
}

/**
 * 创建空的高级查询表单（无默认填充；无参时列表保持空）
 * @returns {Record<string, unknown>} 高级查询初始模型
 */
function createEmptyAdvancedQueryForm() {
  const form = Object.fromEntries(BOMMATERIALCOSTLINE_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof BOMMATERIALCOSTLINE_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    lineNumber: undefined as number | undefined,
    componentQuantity: undefined as number | undefined,
    movingAveragePrice: undefined as number | undefined,
    movingPriceUnit: undefined as number | undefined,
    standardPrice: undefined as number | undefined,
    standardPriceUnit: undefined as number | undefined,
    netPurchasePrice: undefined as number | undefined,
    purchasePriceUnit: undefined as number | undefined,  }
}
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
const visibleQueryFieldKeys = ref<string[]>([])

/** 高级查询字段元数据 */
const queryFieldsMeta = computed(() =>
  BOMMATERIALCOSTLINE_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
)

function handleAdvancedQuery() {
  advancedQueryVisible.value = true
}

function handleAdvancedQuerySubmit() {
  advancedQueryVisible.value = false
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

function handleAdvancedQueryReset() {
  advancedQueryForm.value = createEmptyAdvancedQueryForm()
}
const columnSettingVisible = ref(false)
/** 表格当前可见列 key */
const visibleColumnKeys = ref<string[]>([...BOMMATERIALCOSTLINE_DEFAULT_VISIBLE_COLUMN_KEYS])

function handleColumnSetting() {
  columnSettingVisible.value = true
}

function handleColumnKeysChange(keys: string[]) {
  visibleColumnKeys.value = keys
}

function handleColumnSettingReset() {
  visibleColumnKeys.value = [...BOMMATERIALCOSTLINE_DEFAULT_VISIBLE_COLUMN_KEYS]
}
const importVisible = ref(false)

const entityIdName = 'bomMaterialCostLineId'
const masterBomMaterialCostHeaderId = computed((): string => {
  const id = (selecmedMasterRow.value as Record<string, unknown> | null)?.['bomMaterialCostHeaderId']
  return id != null ? String(id) : ''
})
const hasMasterSelection = computed(() => masterBomMaterialCostHeaderId.value !== '')
const updateDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length !== 1)
const deleteDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length === 0)

function getBomMaterialCostLineId(record: BomMaterialCostLine | Record<string, unknown>): string {
  return String((record as BomMaterialCostLine)?.[entityIdName] ?? '')
}

function getBomMaterialCostLineField(record: BomMaterialCostLine | Record<string, unknown>, field: string): unknown {
  return (record as BomMaterialCostLine)?.[field as keyof BomMaterialCostLine]
}

const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'bomMaterialCostLineId',
    key: 'bomMaterialCostLineId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'bomMaterialCostLineId') ?? ''),
  },
  {
    title: pi.label('bomLevel'),
    dataIndex: 'bomLevel',
    key: 'bomLevel',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'bomLevel') ?? ''),
  },
  {
    title: pi.label('bomItemCode'),
    dataIndex: 'bomItemCode',
    key: 'bomItemCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'bomItemCode') ?? ''),
  },
  {
    title: pi.label('productCode'),
    dataIndex: 'productCode',
    key: 'productCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'productCode') ?? ''),
  },
  {
    title: pi.label('lineNumber'),
    dataIndex: 'lineNumber',
    key: 'lineNumber',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'lineNumber') ?? ''),
  },
  {
    title: pi.label('productDescription'),
    dataIndex: 'productDescription',
    key: 'productDescription',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'productDescription') ?? ''),
  },
  {
    title: pi.label('componentCode'),
    dataIndex: 'componentCode',
    key: 'componentCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'componentCode') ?? ''),
  },
  {
    title: pi.label('componentDescription'),
    dataIndex: 'componentDescription',
    key: 'componentDescription',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'componentDescription') ?? ''),
  },
  {
    title: pi.label('componentQuantity'),
    dataIndex: 'componentQuantity',
    key: 'componentQuantity',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'componentQuantity') ?? ''),
  },
  {
    title: pi.label('batchIndicator'),
    dataIndex: 'batchIndicator',
    key: 'batchIndicator',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'batchIndicator') ?? ''),
  },
  {
    title: pi.label('productionRelated'),
    dataIndex: 'productionRelated',
    key: 'productionRelated',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'productionRelated') ?? ''),
  },
  {
    title: pi.label('pcbSectIndicator'),
    dataIndex: 'pcbSectIndicator',
    key: 'pcbSectIndicator',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'pcbSectIndicator') ?? ''),
  },
  {
    title: pi.label('purchaseType'),
    dataIndex: 'purchaseType',
    key: 'purchaseType',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'purchaseType') ?? ''),
  },
  {
    title: pi.label('specialProcurementType'),
    dataIndex: 'specialProcurementType',
    key: 'specialProcurementType',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'specialProcurementType') ?? ''),
  },
  {
    title: pi.label('profitCenterCode'),
    dataIndex: 'profitCenterCode',
    key: 'profitCenterCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'profitCenterCode') ?? ''),
  },
  {
    title: pi.label('movingAveragePrice'),
    dataIndex: 'movingAveragePrice',
    key: 'movingAveragePrice',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'movingAveragePrice') ?? ''),
  },
  {
    title: pi.label('movingPriceUnit'),
    dataIndex: 'movingPriceUnit',
    key: 'movingPriceUnit',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'movingPriceUnit') ?? ''),
  },
  {
    title: pi.label('movingPriceCurrencyCode'),
    dataIndex: 'movingPriceCurrencyCode',
    key: 'movingPriceCurrencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'movingPriceCurrencyCode') ?? ''),
  },
  {
    title: pi.label('standardPrice'),
    dataIndex: 'standardPrice',
    key: 'standardPrice',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'standardPrice') ?? ''),
  },
  {
    title: pi.label('standardPriceUnit'),
    dataIndex: 'standardPriceUnit',
    key: 'standardPriceUnit',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'standardPriceUnit') ?? ''),
  },
  {
    title: pi.label('standardCurrencyCode'),
    dataIndex: 'standardCurrencyCode',
    key: 'standardCurrencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'standardCurrencyCode') ?? ''),
  },
  {
    title: pi.label('purchaseOrganization'),
    dataIndex: 'purchaseOrganization',
    key: 'purchaseOrganization',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'purchaseOrganization') ?? ''),
  },
  {
    title: pi.label('supplierCode'),
    dataIndex: 'supplierCode',
    key: 'supplierCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'supplierCode') ?? ''),
  },
  {
    title: pi.label('purchaseGroup'),
    dataIndex: 'purchaseGroup',
    key: 'purchaseGroup',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'purchaseGroup') ?? ''),
  },
  {
    title: pi.label('netPurchasePrice'),
    dataIndex: 'netPurchasePrice',
    key: 'netPurchasePrice',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'netPurchasePrice') ?? ''),
  },
  {
    title: pi.label('purchasePriceUnit'),
    dataIndex: 'purchasePriceUnit',
    key: 'purchasePriceUnit',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'purchasePriceUnit') ?? ''),
  },
  {
    title: pi.label('purchaseCurrencyCode'),
    dataIndex: 'purchaseCurrencyCode',
    key: 'purchaseCurrencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'purchaseCurrencyCode') ?? ''),
  },
  {
    title: pi.label('periodCode'),
    dataIndex: 'periodCode',
    key: 'periodCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'periodCode') ?? ''),
  },
  {
    title: pi.label('costingDate'),
    dataIndex: 'costingDate',
    key: 'costingDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: BomMaterialCostLine }) =>
      String(getBomMaterialCostLineField(record, 'costingDate') ?? ''),
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:manufacturing:bom:material:cost:update',
        onClick: (record: BomMaterialCostLine) => void handleEdit(record),
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:manufacturing:bom:material:cost:delete',
        onClick: (record: BomMaterialCostLine) => void handleDeleteOne(record),
      },
    ],
  }),
])

/** 与 TaktSingleTable 展示列对齐（用于汇总行单元格） */
const resolvedSummaryColumns = computed(() => {
  const userCols = normalizeUserTableColumns(columns.value)
  const merged = mergeDefaultColumns(userCols, t, true, 'company')
  const keys = visibleColumnKeys.value
  if (keys.length > 0) {
    return filterTableColumnsByVisibleKeys(merged, keys, merged)
  }
  return filterMergedColumnsByDefaultVisible(merged, userCols, {
    idColumnKey: 'bomMaterialCostLineId',
    actionColumnKey: 'action',
    tableMode: 'masterDetailDetail',
    entityScope: 'company',
  })
})

const summarySumFieldSet = new Set<string>(BOMMATERIALCOSTLINE_SUMMARY_SUM_FIELDS)

/** 汇总行首列文案 */
const summaryLabel = computed(() => t('components.business.page.editabletable.summarylabel'))

/** 汇总行单元格（index 与 a-table 列序一致：0=行选择，1..n=展示列） */
const summaryCells = computed(() => {
  const cells: Array<{ key: string; text: string; index: number }> = []
  resolvedSummaryColumns.value.forEach((col, columnIndex) => {
    const key = String(col.key ?? columnIndex)
    let text = ''
    if (columnIndex === 0) {
      text = summaryLabel.value
    } else if (isSummarySumField(key)) {
      text = formatSummaryFieldTotal(key)
    }
    cells.push({
      key,
      text,
      index: columnIndex + 1,
    })
  })
  return cells
})

/** 是否参与当前页合计 */
function isSummarySumField(field: string): boolean {
  return summarySumFieldSet.has(field)
}

/** 当前页 dataSource 各合计列求和 */
const summaryFieldTotals = computed(() => {
  const totals = Object.fromEntries(
    BOMMATERIALCOSTLINE_SUMMARY_SUM_FIELDS.map((field) => [field, 0]),
  ) as Record<(typeof BOMMATERIALCOSTLINE_SUMMARY_SUM_FIELDS)[number], number>
  for (const row of dataSource.value) {
    for (const field of BOMMATERIALCOSTLINE_SUMMARY_SUM_FIELDS) {
      const num = Number(getBomMaterialCostLineField(row, field))
      if (Number.isFinite(num)) {
        totals[field] += num
      }
    }
  }
  return totals
})

/** 格式化合计单元格展示值 */
function formatSummaryFieldTotal(field: string): string {
  if (!isSummarySumField(field)) {
    return ''
  }
  return formatSummaryValue(summaryFieldTotals.value[field as keyof typeof summaryFieldTotals.value])
}
const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: BomMaterialCostLine[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: BomMaterialCostLine, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (selecmedRow.value && getBomMaterialCostLineId(selecmedRow.value) === getBomMaterialCostLineId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: BomMaterialCostLine[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  },
}))

/**
 * 行点击选中（与左主表 masterCustomRow 一致，联动 rowSelection）
 * @param record 行数据
 */
function onClickRow(record: BomMaterialCostLine) {
  const key = getBomMaterialCostLineId(record)
  return {
    onClick: () => {
      selecmedRowKeys.value = [key]
      selecmedRows.value = [record]
      selecmedRow.value = record
    },
    class: selecmedRowKeys.value.includes(key)
      ? 'takt-header-line-table-row-selecmed cursor-pointer'
      : 'cursor-pointer',
  }
}

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400；无参不补默认）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {BomMaterialCostLineQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<BomMaterialCostLineQuery>): BomMaterialCostLineQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: BomMaterialCostLineQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    bomMaterialCostHeaderId: masterBomMaterialCostHeaderId.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof BomMaterialCostLineQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of BOMMATERIALCOSTLINE_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    query.lineNumber = form.lineNumber
  }
  if (form.componentQuantity !== undefined && form.componentQuantity !== null) {
    query.componentQuantity = form.componentQuantity
  }
  if (form.movingAveragePrice !== undefined && form.movingAveragePrice !== null) {
    query.movingAveragePrice = form.movingAveragePrice
  }
  if (form.movingPriceUnit !== undefined && form.movingPriceUnit !== null) {
    query.movingPriceUnit = form.movingPriceUnit
  }
  if (form.standardPrice !== undefined && form.standardPrice !== null) {
    query.standardPrice = form.standardPrice
  }
  if (form.standardPriceUnit !== undefined && form.standardPriceUnit !== null) {
    query.standardPriceUnit = form.standardPriceUnit
  }
  if (form.netPurchasePrice !== undefined && form.netPurchasePrice !== null) {
    query.netPurchasePrice = form.netPurchasePrice
  }
  if (form.purchasePriceUnit !== undefined && form.purchasePriceUnit !== null) {
    query.purchasePriceUnit = form.purchasePriceUnit
  }
  applyListPeriod(query)
  return query
}

async function loadData() {
  if (!hasMasterSelection.value) {
    dataSource.value = []
    total.value = 0
    selecmedRowKeys.value = []
    selecmedRows.value = []
    selecmedRow.value = null
    return
  }
  loading.value = true
  try {
    const res = await getBomMaterialCostLineList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    message.error(readErrorMessage(error, t('common.feedback.load.data.failed')))
    dataSource.value = []
    total.value = 0
  } finally {
    loading.value = false
  }
}

function reload() {
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

/** 主表选中变更时自动加载子表 */
watch(masterBomMaterialCostHeaderId, () => {
  reload()
}, { immediate: true })

/** 租户/公司切换时刷新子表 */
useTableRefresh(loadData)

onMounted(() => {
  startDetailTableScrollObserve()
})

onBeforeUnmount(() => {
  stopDetailTableScrollObserve()
})

watch(
  () => loading.value,
  (isLoading) => {
    if (!isLoading) {
      void nextTick(() => recalcDetailTableScrollY())
    }
  },
)

watch(
  () => [dataSource.value.length, visibleColumnKeys.value.join(',')],
  () => {
    void nextTick(() => recalcDetailTableScrollY())
  },
)

watch(hasMasterSelection, (selecmed) => {
  if (selecmed) {
    void nextTick(() => startDetailTableScrollObserve())
  }
})

function handleSearch() {
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

function handleQueryReset() {
  queryKeyword.value = ''
  resetListPeriod()
  currentPage.value = getTaktDefaultPageIndex()
  void loadData()
}

function handleCreate() {
  if (!hasMasterSelection.value) {
    message.warning(t('common.status.empty'))
    return
  }
  formTitle.value = t('common.dialog.title.create', { entity: pi.self() })
  formData.value = {}
  formVisible.value = true
}

async function handleEdit(record: BomMaterialCostLine) {
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await getBomMaterialCostLineById(getBomMaterialCostLineId(record))
    formData.value = detail ? { ...detail } : { ...record }
    formVisible.value = true
  } finally {
    formLoading.value = false
  }
}

function handleUpdate() {
  if (selecmedRow.value) {
    void handleEdit(selecmedRow.value)
  } else {
    message.warning(t('common.tip.select.to.action', {
      action: t('common.page.button.edit'),
      entity: pi.self(),
    }))
  }
}

async function handleFormSubmit() {
  const refInst = formRef.value
  if (!refInst?.validate) return
  try {
    await refInst.validate()
  } catch {
    return
  }
  formLoading.value = true
  try {
    const payload = refInst.getValues?.()
    const id = formData.value?.bomMaterialCostLineId
    if (id) {
      await updateBomMaterialCostLine(id, payload)
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createBomMaterialCostLine(payload)
      message.success(t('common.feedback.created', { target: pi.self() }))
    }
    formVisible.value = false
    await loadData()
  } finally {
    formLoading.value = false
  }
}

function handleFormCancel() {
  formVisible.value = false
}

async function handleDeleteOne(record: BomMaterialCostLine) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', {
      entity: pi.self(),
      name: t('common.tip.this.target', { target: pi.self() }),
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      await deleteBomMaterialCostLineById(getBomMaterialCostLineId(record))
      message.success(t('common.feedback.deleted', { target: pi.self() }))
      await loadData()
    },
  })
}

async function handleDelete() {
  if (!hasMasterSelection.value || selecmedRows.value.length === 0) {
    message.warning(t('common.tip.select.to.action', {
      action: t('common.page.button.delete'),
      entity: pi.self(),
    }))
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', {
      entity: pi.self(),
      count: selecmedRows.value.length,
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const ids = selecmedRows.value.map((r) => getBomMaterialCostLineId(r)).filter(Boolean)
      await deleteBomMaterialCostLineBatch(ids)
      message.success(t('common.feedback.deleted', { target: pi.self() }))
      await loadData()
    },
  })
}

function handleRefresh() {
  void loadData()
}

/** 打开导入对话框 */
function handleImport() {
  if (!hasMasterSelection.value) {
      message.warning(t('common.status.empty'))
      return
    }
  importVisible.value = true
}

/** 下载导入模板 Excel */
async function handleDownloadTemplate(sheetName?: string, fileName?: string): Promise<Blob> {
  const res = await getBomMaterialCostLineTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importBomMaterialCostLine(file, sheetName)
  return normalizeImportResult(raw)
}

/** 导入完成回调：刷新列表；全部成功时延迟关闭对话框 */
function handleImportSuccess(result: TaktImportResult) {
  void loadData()
  if (result.fail === 0 && result.success > 0) {
    setTimeout(() => { importVisible.value = false }, 2000)
  }
}

/** 关闭导入对话框 */
function handleImportCancel() {
  importVisible.value = false
}
async function handleExport() {
  if (!hasMasterSelection.value) {
    message.warning(t('common.status.empty'))
    return
  }
  try {
    loading.value = true
    if (!hasAnyListQueryFilter()) {
      return
    }
    const exportMeta = await exportBomMaterialCostLine(
      buildListQuery({ pageIndex: 1, pageSize: 100000 }),
      excelNames.sheet,
      excelNames.fileBase
    )
    const ts = new Date()
    const pad = (n: number, w = 2) => String(n).padStart(w, '0')
    const fallbackBase = `${excelNames.fileBase}_${ts.getFullYear()}${pad(ts.getMonth() + 1)}${pad(ts.getDate())}${pad(ts.getHours())}${pad(ts.getMinutes())}${pad(ts.getSeconds())}`
    const fileName = resolveExportDownloadFileName({
      contentDisposition: (exportMeta as { contentDisposition?: string | null }).contentDisposition ?? null,
      contentType: (exportMeta as { contentType?: string | null }).contentType ?? null,
      fallbackBase,
    })
    const blob = (exportMeta as { blob?: Blob }).blob ?? (exportMeta as Blob)
    const url = window.URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url
    link.download = fileName
    link.style.display = 'none'
    document.body.appendChild(link)
    link.click()
    document.body.removeChild(link)
    setTimeout(() => window.URL.revokeObjectURL(url), 100)
    message.success(t('common.feedback.export.success', { target: pi.self() }))
  } catch (error: unknown) {
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: pi.self() })))
  } finally {
    loading.value = false
  }
}
function handleTableChange() {}

function handleResizeColumn() {}

/**
 * 主子表内嵌分页变更
 * @param page 页码
 * @param size 每页条数
 */
function handleMasterDetailPaginationChange(page: number, size: number) {
  currentPage.value = page
  pageSize.value = size
  void loadData()
}

defineExpose({ reload, loadData })
</script>
