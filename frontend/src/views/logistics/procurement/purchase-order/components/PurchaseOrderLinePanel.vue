<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/procurement/purchase-order/components -->
<!-- 文件名称：PurchaseOrderLinePanel.vue -->
<!-- 功能描述：采购订单实体主表实体右侧明细 purchaseOrderLine 独立 CRUD（按主表选中 purchaseOrderHeaderId 分页） -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <div class="purchase-order-line-panel flex h-full min-h-0 flex-col overflow-hidden">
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
      create-permission="logistics:procurement:purchase:order:create"
      update-permission="logistics:procurement:purchase:order:update"
      delete-permission="logistics:procurement:purchase:order:delete"
      import-permission="logistics:procurement:purchase:order:import"
      export-permission="logistics:procurement:purchase:order:export"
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
      class="purchase-order-line-panel__table-wrap min-h-0 flex-1 overflow-hidden"
    >
      <TaktSingleTable
        class="h-full min-h-0"
        :columns="columns"
        entity-scope="company"
        :data-source="dataSource"
        :loading="loading"
        :stripe="true"
        :virtual="true"
        :row-key="getPurchaseOrderLineId"
        :row-selection="rowSelection"
        :custom-row="onClickRow"
        :visible-column-keys="visibleColumnKeys"
        id-column-key="purchaseOrderLineId"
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
      <PurchaseOrderLineForm
        ref="formRef"
        :form-data="formData"
        :master-id="masterPurchaseOrderHeaderId"
        :master-row="selecmedMasterRow"
        :loading="formLoading"
      />
    </TaktModal>

    <TaktQueryDrawer
      v-model:open="advancedQueryVisible"
      v-model:visible-field-keys="visibleQueryFieldKeys"
      :fields="queryFieldsMeta"
      storage-key="takt-query-fields-logistics-procurement-purchase-order-purchase-order-line"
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
      <div v-show="isFieldVisible('purchaseOrderCode')">
      <a-form-item :label="pi.queryLabel('purchaseOrderCode')">
        <a-input
          v-model:value="advancedQueryForm.purchaseOrderCode"
          :placeholder="pi.queryPh('purchaseOrderCode', 'required')"
          show-count
          :maxlength="20"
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
      <div v-show="isFieldVisible('purchaseRequestLineNumber')">
      <a-form-item :label="pi.queryLabel('purchaseRequestLineNumber')">
        <a-input-number
          v-model:value="advancedQueryForm.purchaseRequestLineNumber"
          :placeholder="pi.queryPh('purchaseRequestLineNumber', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('materialCode')">
      <a-form-item :label="pi.queryLabel('materialCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.materialCode"
          api-url="TaktMaterialPlants/options"
          :placeholder="pi.queryPh('materialCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('materialDescription')">
      <a-form-item :label="pi.queryLabel('materialDescription')">
        <a-textarea
          v-model:value="advancedQueryForm.materialDescription"
          :placeholder="pi.queryPh('materialDescription', 'optional')"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('materialSpecification')">
      <a-form-item :label="pi.queryLabel('materialSpecification')">
        <a-input
          v-model:value="advancedQueryForm.materialSpecification"
          :placeholder="pi.queryPh('materialSpecification', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchaseConditionCode')">
      <a-form-item :label="pi.queryLabel('purchaseConditionCode')">
        <a-input
          v-model:value="advancedQueryForm.purchaseConditionCode"
          :placeholder="pi.queryPh('purchaseConditionCode', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchaseConditionLineNumber')">
      <a-form-item :label="pi.queryLabel('purchaseConditionLineNumber')">
        <a-input-number
          v-model:value="advancedQueryForm.purchaseConditionLineNumber"
          :placeholder="pi.queryPh('purchaseConditionLineNumber', 'optional')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('pricingConditionCode')">
      <a-form-item :label="pi.queryLabel('pricingConditionCode')">
        <a-input
          v-model:value="advancedQueryForm.pricingConditionCode"
          :placeholder="pi.queryPh('pricingConditionCode', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('pricingConditionLineNumber')">
      <a-form-item :label="pi.queryLabel('pricingConditionLineNumber')">
        <a-input-number
          v-model:value="advancedQueryForm.pricingConditionLineNumber"
          :placeholder="pi.queryPh('pricingConditionLineNumber', 'optional')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('supplierMaterialCode')">
      <a-form-item :label="pi.queryLabel('supplierMaterialCode')">
        <a-input
          v-model:value="advancedQueryForm.supplierMaterialCode"
          :placeholder="pi.queryPh('supplierMaterialCode', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchaseUnit')">
      <a-form-item :label="pi.queryLabel('purchaseUnit')">
        <TaktSelect
          v-model:value="advancedQueryForm.purchaseUnit"
          dict-type="logistics_materials_unit_of_measure_code"
          :placeholder="pi.queryPh('purchaseUnit', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('orderQuantity')">
      <a-form-item :label="pi.queryLabel('orderQuantity')">
        <a-input-number
          v-model:value="advancedQueryForm.orderQuantity"
          :placeholder="pi.queryPh('orderQuantity', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('receivedQuantity')">
      <a-form-item :label="pi.queryLabel('receivedQuantity')">
        <a-input-number
          v-model:value="advancedQueryForm.receivedQuantity"
          :placeholder="pi.queryPh('receivedQuantity', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchasePerUnit')">
      <a-form-item :label="pi.queryLabel('purchasePerUnit')">
        <TaktSelect
          v-model:value="advancedQueryForm.purchasePerUnit"
          dict-type="logistics_materials_price_unit_param"
          :placeholder="pi.queryPh('purchasePerUnit', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchaseUnitPrice')">
      <a-form-item :label="pi.queryLabel('purchaseUnitPrice')">
        <a-input-number
          v-model:value="advancedQueryForm.purchaseUnitPrice"
          :placeholder="pi.queryPh('purchaseUnitPrice', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('discountRate')">
      <a-form-item :label="pi.queryLabel('discountRate')">
        <TaktSelect
          v-model:value="advancedQueryForm.discountRate"
          dict-type="logistics_sales_discount_rate_param"
          :placeholder="pi.queryPh('discountRate', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('discountAmount')">
      <a-form-item :label="pi.queryLabel('discountAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.discountAmount"
          :placeholder="pi.queryPh('discountAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('taxCode')">
      <a-form-item :label="pi.queryLabel('taxCode')">
        <a-input
          v-model:value="advancedQueryForm.taxCode"
          :placeholder="pi.queryPh('taxCode', 'required')"
          show-count
          :maxlength="4"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('taxIncludedAmount')">
      <a-form-item :label="pi.queryLabel('taxIncludedAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.taxIncludedAmount"
          :placeholder="pi.queryPh('taxIncludedAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('untaxedAmount')">
      <a-form-item :label="pi.queryLabel('untaxedAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.untaxedAmount"
          :placeholder="pi.queryPh('untaxedAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('taxAmount')">
      <a-form-item :label="pi.queryLabel('taxAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.taxAmount"
          :placeholder="pi.queryPh('taxAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchaseAmount')">
      <a-form-item :label="pi.queryLabel('purchaseAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.purchaseAmount"
          :placeholder="pi.queryPh('purchaseAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('pricingDateStart')">
      <a-form-item :label="pi.queryLabel('pricingDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.pricingDateStart"
          :placeholder="pi.queryPh('pricingDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('pricingDateEnd')">
      <a-form-item :label="pi.queryLabel('pricingDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.pricingDateEnd"
          :placeholder="pi.queryPh('pricingDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('grossWeight')">
      <a-form-item :label="pi.queryLabel('grossWeight')">
        <a-input-number
          v-model:value="advancedQueryForm.grossWeight"
          :placeholder="pi.queryPh('grossWeight', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netWeight')">
      <a-form-item :label="pi.queryLabel('netWeight')">
        <a-input-number
          v-model:value="advancedQueryForm.netWeight"
          :placeholder="pi.queryPh('netWeight', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('weightUnit')">
      <a-form-item :label="pi.queryLabel('weightUnit')">
        <TaktSelect
          v-model:value="advancedQueryForm.weightUnit"
          dict-type="logistics_materials_unit_of_measure_code"
          :placeholder="pi.queryPh('weightUnit', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('volume')">
      <a-form-item :label="pi.queryLabel('volume')">
        <a-input-number
          v-model:value="advancedQueryForm.volume"
          :placeholder="pi.queryPh('volume', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('volumeUnit')">
      <a-form-item :label="pi.queryLabel('volumeUnit')">
        <TaktSelect
          v-model:value="advancedQueryForm.volumeUnit"
          dict-type="logistics_materials_unit_of_measure_code"
          :placeholder="pi.queryPh('volumeUnit', 'select')"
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
      <div v-show="isFieldVisible('deliveryStatus')">
      <a-form-item :label="pi.queryLabel('deliveryStatus')">
        <TaktSelect
          v-model:value="advancedQueryForm.deliveryStatus"
          dict-type="logistics_sales_delivery_status"
          :placeholder="pi.queryPh('deliveryStatus', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('isObsolete')">
      <a-form-item :label="pi.queryLabel('isObsolete')">
        <TaktSelect
          v-model:value="advancedQueryForm.isObsolete"
          dict-type="sys_yes_no"
          :placeholder="pi.queryPh('isObsolete', 'select')"
          allow-clear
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
        :entity-i18n-key="PURCHASEORDERLINE_SELF_I18N_KEY"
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
      id-column-key="purchaseOrderLineId"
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
 * Takt采购订单实体子表 purchaseOrderLine 右栏面板
 * @module views/logistics/procurement/purchase-order/components
 */
import { message, Modal } from 'ant-design-vue'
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
import PurchaseOrderLineForm from './PurchaseOrderLineForm.vue'
import { usePurchaseOrderHeaderMasterContext } from '../composables/usePurchaseOrderHeaderMasterContext'
import {
  getPurchaseOrderLineList,
  getPurchaseOrderLineById,
  createPurchaseOrderLine,
  updatePurchaseOrderLine,
  deletePurchaseOrderLineById,
  deletePurchaseOrderLineBatch,
  getPurchaseOrderLineTemplate,
  importPurchaseOrderLine,
  exportPurchaseOrderLine,
} from '@/api/logistics/procurement/purchaseOrderLine.api'
import type { PurchaseOrderLine, PurchaseOrderLineQuery } from '@/types/logistics/procurement/purchaseOrderLine.types'

import {
  usePurchaseOrderLineI18n,
  PURCHASEORDERLINE_DEFAULT_VISIBLE_COLUMN_KEYS,
  PURCHASEORDERLINE_SUMMARY_SUM_FIELDS,
  PURCHASEORDERLINE_QUERY_STRING_FIELDS,
  PURCHASEORDERLINE_QUERY_FIELDS,
  PURCHASEORDERLINE_SELF_I18N_KEY,
} from '../composables/usePurchaseOrderLineI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = usePurchaseOrderLineI18n()

const { t } = useI18n()
const { selecmedMasterRow } = usePurchaseOrderHeaderMasterContext()

/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktPurchaseOrderLine')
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
const dataSource = ref<PurchaseOrderLine[]>([])
const currentPage = ref(getTaktDefaultPageIndex())
const pageSize = ref(getTaktDefaultPageSize())
const total = ref(0)
const queryKeyword = ref('')

/** 查询栏期间（默认当前月；pricingDate） */
const {
  range: listPeriodRange,
  limit: listPeriodLimit,
  reset: resetListPeriod,
  hasPeriod: hasListPeriod,
  applyDateRange: applyListPeriodDate,
} = useListPeriodQuery()

/** 将查询栏期间写入 pricingDateStart / pricingDateEnd */
function applyListPeriod(query: object): void {
  applyListPeriodDate(query, 'pricingDateStart', 'pricingDateEnd')
}

const selecmedRow = ref<PurchaseOrderLine | null>(null)
const selecmedRows = ref<PurchaseOrderLine[]>([])
const selecmedRowKeys = ref<(string | number)[]>([])
const formVisible = ref(false)
const formTitle = ref('')
const formData = ref<Partial<PurchaseOrderLine>>({})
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
  for (const key of PURCHASEORDERLINE_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    return true
  }
  if (form.purchaseRequestLineNumber !== undefined && form.purchaseRequestLineNumber !== null) {
    return true
  }
  if (form.purchaseConditionLineNumber !== undefined && form.purchaseConditionLineNumber !== null) {
    return true
  }
  if (form.pricingConditionLineNumber !== undefined && form.pricingConditionLineNumber !== null) {
    return true
  }
  if (form.orderQuantity !== undefined && form.orderQuantity !== null) {
    return true
  }
  if (form.receivedQuantity !== undefined && form.receivedQuantity !== null) {
    return true
  }
  if (form.purchasePerUnit !== undefined && form.purchasePerUnit !== null) {
    return true
  }
  if (form.purchaseUnitPrice !== undefined && form.purchaseUnitPrice !== null) {
    return true
  }
  if (form.discountRate !== undefined && form.discountRate !== null) {
    return true
  }
  if (form.discountAmount !== undefined && form.discountAmount !== null) {
    return true
  }
  if (form.taxIncludedAmount !== undefined && form.taxIncludedAmount !== null) {
    return true
  }
  if (form.untaxedAmount !== undefined && form.untaxedAmount !== null) {
    return true
  }
  if (form.taxAmount !== undefined && form.taxAmount !== null) {
    return true
  }
  if (form.purchaseAmount !== undefined && form.purchaseAmount !== null) {
    return true
  }
  if (form.grossWeight !== undefined && form.grossWeight !== null) {
    return true
  }
  if (form.netWeight !== undefined && form.netWeight !== null) {
    return true
  }
  if (form.volume !== undefined && form.volume !== null) {
    return true
  }
  if (form.deliveryStatus !== undefined && form.deliveryStatus !== null) {
    return true
  }
  if (form.isObsolete !== undefined && form.isObsolete !== null) {
    return true
  }
  return false
}

/**
 * 创建空的高级查询表单（无默认填充；无参时列表保持空）
 * @returns {Record<string, unknown>} 高级查询初始模型
 */
function createEmptyAdvancedQueryForm() {
  const form = Object.fromEntries(PURCHASEORDERLINE_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof PURCHASEORDERLINE_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    lineNumber: undefined as number | undefined,
    purchaseRequestLineNumber: undefined as number | undefined,
    purchaseConditionLineNumber: undefined as number | undefined,
    pricingConditionLineNumber: undefined as number | undefined,
    orderQuantity: undefined as number | undefined,
    receivedQuantity: undefined as number | undefined,
    purchasePerUnit: undefined as number | undefined,
    purchaseUnitPrice: undefined as number | undefined,
    discountRate: undefined as number | undefined,
    discountAmount: undefined as number | undefined,
    taxIncludedAmount: undefined as number | undefined,
    untaxedAmount: undefined as number | undefined,
    taxAmount: undefined as number | undefined,
    purchaseAmount: undefined as number | undefined,
    grossWeight: undefined as number | undefined,
    netWeight: undefined as number | undefined,
    volume: undefined as number | undefined,
    deliveryStatus: undefined as number | undefined,
    isObsolete: undefined as number | undefined,  }
}
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
const visibleQueryFieldKeys = ref<string[]>([])

/** 高级查询字段元数据 */
const queryFieldsMeta = computed(() =>
  PURCHASEORDERLINE_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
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
const visibleColumnKeys = ref<string[]>([...PURCHASEORDERLINE_DEFAULT_VISIBLE_COLUMN_KEYS])

function handleColumnSetting() {
  columnSettingVisible.value = true
}

function handleColumnKeysChange(keys: string[]) {
  visibleColumnKeys.value = keys
}

function handleColumnSettingReset() {
  visibleColumnKeys.value = [...PURCHASEORDERLINE_DEFAULT_VISIBLE_COLUMN_KEYS]
}
const importVisible = ref(false)

const entityIdName = 'purchaseOrderLineId'
const masterPurchaseOrderHeaderId = computed((): string => {
  const id = (selecmedMasterRow.value as Record<string, unknown> | null)?.['purchaseOrderHeaderId']
  return id != null ? String(id) : ''
})
const hasMasterSelection = computed(() => masterPurchaseOrderHeaderId.value !== '')
const updateDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length !== 1)
const deleteDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length === 0)

function getPurchaseOrderLineId(record: PurchaseOrderLine | Record<string, unknown>): string {
  return String((record as PurchaseOrderLine)?.[entityIdName] ?? '')
}

function getPurchaseOrderLineField(record: PurchaseOrderLine | Record<string, unknown>, field: string): unknown {
  return (record as PurchaseOrderLine)?.[field as keyof PurchaseOrderLine]
}

const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'purchaseOrderLineId',
    key: 'purchaseOrderLineId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'purchaseOrderLineId') ?? ''),
  },
  {
    title: pi.label('purchaseOrderHeaderId'),
    dataIndex: 'purchaseOrderHeaderId',
    key: 'purchaseOrderHeaderId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'purchaseOrderHeaderId') ?? ''),
  },
  {
    title: pi.label('purchaseOrderCode'),
    dataIndex: 'purchaseOrderCode',
    key: 'purchaseOrderCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'purchaseOrderCode') ?? ''),
  },
  {
    title: pi.label('lineNumber'),
    dataIndex: 'lineNumber',
    key: 'lineNumber',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'lineNumber') ?? ''),
  },
  {
    title: pi.label('purchaseRequestLineNumber'),
    dataIndex: 'purchaseRequestLineNumber',
    key: 'purchaseRequestLineNumber',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'purchaseRequestLineNumber') ?? ''),
  },
  {
    title: pi.label('purchaseRequestHeaderId'),
    dataIndex: 'purchaseRequestHeaderId',
    key: 'purchaseRequestHeaderId',
    width: 140,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'purchaseRequestHeaderId') ?? ''),
  },
  {
    title: pi.label('purchaseRequestCode'),
    dataIndex: 'purchaseRequestCode',
    key: 'purchaseRequestCode',
    width: 140,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'purchaseRequestCode') ?? ''),
  },
  {
    title: pi.label('requiredArrivalDate'),
    dataIndex: 'requiredArrivalDate',
    key: 'requiredArrivalDate',
    width: 140,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'requiredArrivalDate') ?? ''),
  },
  {
    title: pi.label('actualArrivalDate'),
    dataIndex: 'actualArrivalDate',
    key: 'actualArrivalDate',
    width: 140,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'actualArrivalDate') ?? ''),
  },
  {
    title: pi.label('plannedDeliveryTime'),
    dataIndex: 'plannedDeliveryTime',
    key: 'plannedDeliveryTime',
    width: 140,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'plannedDeliveryTime') ?? ''),
  },
  {
    title: pi.label('minOrderQuantity'),
    dataIndex: 'minOrderQuantity',
    key: 'minOrderQuantity',
    width: 140,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'minOrderQuantity') ?? ''),
  },
  {
    title: pi.label('materialCode'),
    dataIndex: 'materialCode',
    key: 'materialCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'materialCode') ?? ''),
  },
  {
    title: pi.label('materialDescription'),
    dataIndex: 'materialDescription',
    key: 'materialDescription',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'materialDescription') ?? ''),
  },
  {
    title: pi.label('materialSpecification'),
    dataIndex: 'materialSpecification',
    key: 'materialSpecification',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'materialSpecification') ?? ''),
  },
  {
    title: pi.label('purchaseConditionCode'),
    dataIndex: 'purchaseConditionCode',
    key: 'purchaseConditionCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'purchaseConditionCode') ?? ''),
  },
  {
    title: pi.label('purchaseConditionLineNumber'),
    dataIndex: 'purchaseConditionLineNumber',
    key: 'purchaseConditionLineNumber',
    width: 140,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'purchaseConditionLineNumber') ?? ''),
  },
  {
    title: pi.label('supplierMaterialCode'),
    dataIndex: 'supplierMaterialCode',
    key: 'supplierMaterialCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'supplierMaterialCode') ?? ''),
  },
  {
    title: pi.label('purchaseUnit'),
    dataIndex: 'purchaseUnit',
    key: 'purchaseUnit',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'purchaseUnit') ?? ''),
  },
  {
    title: pi.label('orderQuantity'),
    dataIndex: 'orderQuantity',
    key: 'orderQuantity',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'orderQuantity') ?? ''),
  },
  {
    title: pi.label('pricingConditionCode'),
    dataIndex: 'pricingConditionCode',
    key: 'pricingConditionCode',
    width: 140,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'pricingConditionCode') ?? ''),
  },
  {
    title: pi.label('pricingConditionLineNumber'),
    dataIndex: 'pricingConditionLineNumber',
    key: 'pricingConditionLineNumber',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'pricingConditionLineNumber') ?? ''),
  },
  {
    title: pi.label('receivedQuantity'),
    dataIndex: 'receivedQuantity',
    key: 'receivedQuantity',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'receivedQuantity') ?? ''),
  },
  {
    title: pi.label('receivedAmount'),
    dataIndex: 'receivedAmount',
    key: 'receivedAmount',
    width: 140,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'receivedAmount') ?? ''),
  },
  {
    title: pi.label('paidAmount'),
    dataIndex: 'paidAmount',
    key: 'paidAmount',
    width: 140,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'paidAmount') ?? ''),
  },
  {
    title: pi.label('purchasePerUnit'),
    dataIndex: 'purchasePerUnit',
    key: 'purchasePerUnit',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'purchasePerUnit') ?? ''),
  },
  {
    title: pi.label('purchaseUnitPrice'),
    dataIndex: 'purchaseUnitPrice',
    key: 'purchaseUnitPrice',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'purchaseUnitPrice') ?? ''),
  },
  {
    title: pi.label('discountRate'),
    dataIndex: 'discountRate',
    key: 'discountRate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'discountRate') ?? ''),
  },
  {
    title: pi.label('discountAmount'),
    dataIndex: 'discountAmount',
    key: 'discountAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'discountAmount') ?? ''),
  },
  {
    title: pi.label('taxCode'),
    dataIndex: 'taxCode',
    key: 'taxCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'taxCode') ?? ''),
  },
  {
    title: pi.label('taxIncludedAmount'),
    dataIndex: 'taxIncludedAmount',
    key: 'taxIncludedAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'taxIncludedAmount') ?? ''),
  },
  {
    title: pi.label('untaxedAmount'),
    dataIndex: 'untaxedAmount',
    key: 'untaxedAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'untaxedAmount') ?? ''),
  },
  {
    title: pi.label('taxAmount'),
    dataIndex: 'taxAmount',
    key: 'taxAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'taxAmount') ?? ''),
  },
  {
    title: pi.label('purchaseAmount'),
    dataIndex: 'purchaseAmount',
    key: 'purchaseAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'purchaseAmount') ?? ''),
  },
  {
    title: pi.label('pricingDate'),
    dataIndex: 'pricingDate',
    key: 'pricingDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'pricingDate') ?? ''),
  },
  {
    title: pi.label('grossWeight'),
    dataIndex: 'grossWeight',
    key: 'grossWeight',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'grossWeight') ?? ''),
  },
  {
    title: pi.label('netWeight'),
    dataIndex: 'netWeight',
    key: 'netWeight',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'netWeight') ?? ''),
  },
  {
    title: pi.label('weightUnit'),
    dataIndex: 'weightUnit',
    key: 'weightUnit',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'weightUnit') ?? ''),
  },
  {
    title: pi.label('volume'),
    dataIndex: 'volume',
    key: 'volume',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'volume') ?? ''),
  },
  {
    title: pi.label('volumeUnit'),
    dataIndex: 'volumeUnit',
    key: 'volumeUnit',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'volumeUnit') ?? ''),
  },
  {
    title: pi.label('profitCenterCode'),
    dataIndex: 'profitCenterCode',
    key: 'profitCenterCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'profitCenterCode') ?? ''),
  },
  {
    title: pi.label('deliveryStatus'),
    dataIndex: 'deliveryStatus',
    key: 'deliveryStatus',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'deliveryStatus') ?? ''),
  },
  {
    title: pi.label('isObsolete'),
    dataIndex: 'isObsolete',
    key: 'isObsolete',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: PurchaseOrderLine }) =>
      String(getPurchaseOrderLineField(record, 'isObsolete') ?? ''),
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:procurement:purchase:order:update',
        onClick: (record: PurchaseOrderLine) => void handleEdit(record),
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:procurement:purchase:order:delete',
        onClick: (record: PurchaseOrderLine) => void handleDeleteOne(record),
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
    idColumnKey: 'purchaseOrderLineId',
    actionColumnKey: 'action',
    tableMode: 'masterDetailDetail',
    entityScope: 'company',
  })
})

const summarySumFieldSet = new Set<string>(PURCHASEORDERLINE_SUMMARY_SUM_FIELDS)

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
    PURCHASEORDERLINE_SUMMARY_SUM_FIELDS.map((field) => [field, 0]),
  ) as Record<(typeof PURCHASEORDERLINE_SUMMARY_SUM_FIELDS)[number], number>
  for (const row of dataSource.value) {
    for (const field of PURCHASEORDERLINE_SUMMARY_SUM_FIELDS) {
      const num = Number(getPurchaseOrderLineField(row, field))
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
  onChange: (keys: (string | number)[], rows: PurchaseOrderLine[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: PurchaseOrderLine, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (selecmedRow.value && getPurchaseOrderLineId(selecmedRow.value) === getPurchaseOrderLineId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: PurchaseOrderLine[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  },
}))

/**
 * 行点击选中（与左主表 masterCustomRow 一致，联动 rowSelection）
 * @param record 行数据
 */
function onClickRow(record: PurchaseOrderLine) {
  const key = getPurchaseOrderLineId(record)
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
 * @returns {PurchaseOrderLineQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<PurchaseOrderLineQuery>): PurchaseOrderLineQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: PurchaseOrderLineQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    purchaseOrderHeaderId: masterPurchaseOrderHeaderId.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof PurchaseOrderLineQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of PURCHASEORDERLINE_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    query.lineNumber = form.lineNumber
  }
  if (form.purchaseRequestLineNumber !== undefined && form.purchaseRequestLineNumber !== null) {
    query.purchaseRequestLineNumber = form.purchaseRequestLineNumber
  }
  if (form.purchaseConditionLineNumber !== undefined && form.purchaseConditionLineNumber !== null) {
    query.purchaseConditionLineNumber = form.purchaseConditionLineNumber
  }
  if (form.pricingConditionLineNumber !== undefined && form.pricingConditionLineNumber !== null) {
    query.pricingConditionLineNumber = form.pricingConditionLineNumber
  }
  if (form.orderQuantity !== undefined && form.orderQuantity !== null) {
    query.orderQuantity = form.orderQuantity
  }
  if (form.receivedQuantity !== undefined && form.receivedQuantity !== null) {
    query.receivedQuantity = form.receivedQuantity
  }
  if (form.purchasePerUnit !== undefined && form.purchasePerUnit !== null) {
    query.purchasePerUnit = form.purchasePerUnit
  }
  if (form.purchaseUnitPrice !== undefined && form.purchaseUnitPrice !== null) {
    query.purchaseUnitPrice = form.purchaseUnitPrice
  }
  if (form.discountRate !== undefined && form.discountRate !== null) {
    query.discountRate = form.discountRate
  }
  if (form.discountAmount !== undefined && form.discountAmount !== null) {
    query.discountAmount = form.discountAmount
  }
  if (form.taxIncludedAmount !== undefined && form.taxIncludedAmount !== null) {
    query.taxIncludedAmount = form.taxIncludedAmount
  }
  if (form.untaxedAmount !== undefined && form.untaxedAmount !== null) {
    query.untaxedAmount = form.untaxedAmount
  }
  if (form.taxAmount !== undefined && form.taxAmount !== null) {
    query.taxAmount = form.taxAmount
  }
  if (form.purchaseAmount !== undefined && form.purchaseAmount !== null) {
    query.purchaseAmount = form.purchaseAmount
  }
  if (form.grossWeight !== undefined && form.grossWeight !== null) {
    query.grossWeight = form.grossWeight
  }
  if (form.netWeight !== undefined && form.netWeight !== null) {
    query.netWeight = form.netWeight
  }
  if (form.volume !== undefined && form.volume !== null) {
    query.volume = form.volume
  }
  if (form.deliveryStatus !== undefined && form.deliveryStatus !== null) {
    query.deliveryStatus = form.deliveryStatus
  }
  if (form.isObsolete !== undefined && form.isObsolete !== null) {
    query.isObsolete = form.isObsolete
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
    const res = await getPurchaseOrderLineList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    const err = error as { message?: string }
    message.error(err?.message || t('common.feedback.load.data.failed'))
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
watch(masterPurchaseOrderHeaderId, () => {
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

async function handleEdit(record: PurchaseOrderLine) {
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await getPurchaseOrderLineById(getPurchaseOrderLineId(record))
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
    const id = formData.value?.purchaseOrderLineId
    if (id) {
      await updatePurchaseOrderLine(id, payload)
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createPurchaseOrderLine(payload)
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

async function handleDeleteOne(record: PurchaseOrderLine) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', {
      entity: pi.self(),
      name: t('common.tip.this.target', { target: pi.self() }),
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      await deletePurchaseOrderLineById(getPurchaseOrderLineId(record))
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
      const ids = selecmedRows.value.map((r) => getPurchaseOrderLineId(r)).filter(Boolean)
      await deletePurchaseOrderLineBatch(ids)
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
  const res = await getPurchaseOrderLineTemplate(sheetName, fileName)
  return (res as any)?.data ?? res
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importPurchaseOrderLine(file, sheetName)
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
    const exportMeta = await exportPurchaseOrderLine(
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
    const err = error as { message?: string }
    message.error(err?.message || t('common.feedback.export.failed', { target: pi.self() }))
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
