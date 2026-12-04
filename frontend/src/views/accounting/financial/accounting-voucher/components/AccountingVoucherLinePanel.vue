<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/accounting-voucher/components -->
<!-- 文件名称：AccountingVoucherLinePanel.vue -->
<!-- 功能描述：会计凭证主表主表实体右侧明细 accountingVoucherLine 独立 CRUD（按主表选中 accountingVoucherHeaderId 分页） -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <div class="voucher-line-panel flex h-full min-h-0 flex-col overflow-hidden">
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
      create-permission="accounting:financial:voucher:create"
      update-permission="accounting:financial:voucher:update"
      delete-permission="accounting:financial:voucher:delete"
      import-permission="accounting:financial:voucher:import"
      export-permission="accounting:financial:voucher:export"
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
      class="voucher-line-panel__table-wrap min-h-0 flex-1 overflow-hidden"
    >
      <TaktSingleTable
        class="h-full min-h-0"
        :columns="columns"
        entity-scope="company"
        :data-source="dataSource"
        :loading="loading"
        :stripe="true"
        :virtual="true"
        :row-key="getAccountingVoucherLineId"
        :row-selection="rowSelection"
        :custom-row="onClickRow"
        :visible-column-keys="visibleColumnKeys"
        id-column-key="accountingVoucherLineId"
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
      <AccountingVoucherLineForm
        ref="formRef"
        :form-data="formData"
        :master-id="masterAccountingVoucherHeaderId"
        :master-row="selecmedMasterRow"
        :loading="formLoading"
      />
    </TaktModal>

    <TaktQueryDrawer
      v-model:open="advancedQueryVisible"
      v-model:visible-field-keys="visibleQueryFieldKeys"
      :fields="queryFieldsMeta"
      storage-key="takt-query-fields-accounting-financial-accounting-voucher-voucher-line"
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
      <div v-show="isFieldVisible('accountingVoucherCode')">
      <a-form-item :label="pi.queryLabel('accountingVoucherCode')">
        <a-input
          v-model:value="advancedQueryForm.accountingVoucherCode"
          :placeholder="pi.queryPh('accountingVoucherCode', 'required')"
          show-count
          :maxlength="40"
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
      <div v-show="isFieldVisible('clearingDateStart')">
      <a-form-item :label="pi.queryLabel('clearingDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.clearingDateStart"
          :placeholder="pi.queryPh('clearingDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('clearingDateEnd')">
      <a-form-item :label="pi.queryLabel('clearingDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.clearingDateEnd"
          :placeholder="pi.queryPh('clearingDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('clearingEntryDateStart')">
      <a-form-item :label="pi.queryLabel('clearingEntryDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.clearingEntryDateStart"
          :placeholder="pi.queryPh('clearingEntryDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('clearingEntryDateEnd')">
      <a-form-item :label="pi.queryLabel('clearingEntryDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.clearingEntryDateEnd"
          :placeholder="pi.queryPh('clearingEntryDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('clearingVoucherCode')">
      <a-form-item :label="pi.queryLabel('clearingVoucherCode')">
        <a-input
          v-model:value="advancedQueryForm.clearingVoucherCode"
          :placeholder="pi.queryPh('clearingVoucherCode', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('debitCreditIndicator')">
      <a-form-item :label="pi.queryLabel('debitCreditIndicator')">
        <TaktSelect
          v-model:value="advancedQueryForm.debitCreditIndicator"
          dict-type="logistics_accounting_debit_credit"
          :placeholder="pi.queryPh('debitCreditIndicator', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('accountType')">
      <a-form-item :label="pi.queryLabel('accountType')">
        <TaktSelect
          v-model:value="advancedQueryForm.accountType"
          dict-type="accounting_financial_account_type"
          :placeholder="pi.queryPh('accountType', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('accountTitleCode')">
      <a-form-item :label="pi.queryLabel('accountTitleCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.accountTitleCode"
          api-url="TaktAccountTitles/options"
          :placeholder="pi.queryPh('accountTitleCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('accountTitleName')">
      <a-form-item :label="pi.queryLabel('accountTitleName')">
        <a-input
          v-model:value="advancedQueryForm.accountTitleName"
          :placeholder="pi.queryPh('accountTitleName', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('generalLedgerAmount')">
      <a-form-item :label="pi.queryLabel('generalLedgerAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.generalLedgerAmount"
          :placeholder="pi.queryPh('generalLedgerAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('generalLedgerCurrencyCode')">
      <a-form-item :label="pi.queryLabel('generalLedgerCurrencyCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.generalLedgerCurrencyCode"
          dict-type="accounting_financial_currency_code"
          :placeholder="pi.queryPh('generalLedgerCurrencyCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('voucherAmount')">
      <a-form-item :label="pi.queryLabel('voucherAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.voucherAmount"
          :placeholder="pi.queryPh('voucherAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('voucherCurrencyCode')">
      <a-form-item :label="pi.queryLabel('voucherCurrencyCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.voucherCurrencyCode"
          dict-type="accounting_financial_currency_code"
          :placeholder="pi.queryPh('voucherCurrencyCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('amount')">
      <a-form-item :label="pi.queryLabel('amount')">
        <a-input-number
          v-model:value="advancedQueryForm.amount"
          :placeholder="pi.queryPh('amount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('baseCurrencyCode')">
      <a-form-item :label="pi.queryLabel('baseCurrencyCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.baseCurrencyCode"
          dict-type="accounting_financial_currency_code"
          :placeholder="pi.queryPh('baseCurrencyCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('isBs')">
      <a-form-item :label="pi.queryLabel('isBs')">
        <TaktSelect
          v-model:value="advancedQueryForm.isBs"
          dict-type="sys_yes_no"
          :placeholder="pi.queryPh('isBs', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('isPl')">
      <a-form-item :label="pi.queryLabel('isPl')">
        <TaktSelect
          v-model:value="advancedQueryForm.isPl"
          dict-type="sys_yes_no"
          :placeholder="pi.queryPh('isPl', 'select')"
          allow-clear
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
      <div v-show="isFieldVisible('quantity')">
      <a-form-item :label="pi.queryLabel('quantity')">
        <a-input-number
          v-model:value="advancedQueryForm.quantity"
          :placeholder="pi.queryPh('quantity', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('baseUnit')">
      <a-form-item :label="pi.queryLabel('baseUnit')">
        <TaktSelect
          v-model:value="advancedQueryForm.baseUnit"
          dict-type="logistics_materials_unit_of_measure_code"
          :placeholder="pi.queryPh('baseUnit', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('customerCode')">
      <a-form-item :label="pi.queryLabel('customerCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.customerCode"
          api-url="TaktCustomers/options"
          :placeholder="pi.queryPh('customerCode', 'select')"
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
      <div v-show="isFieldVisible('paymentTerms')">
      <a-form-item :label="pi.queryLabel('paymentTerms')">
        <TaktSelect
          v-model:value="advancedQueryForm.paymentTerms"
          dict-type="accounting_payment_terms"
          :placeholder="pi.queryPh('paymentTerms', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('paymentMethod')">
      <a-form-item :label="pi.queryLabel('paymentMethod')">
        <TaktSelect
          v-model:value="advancedQueryForm.paymentMethod"
          dict-type="accounting_payment_method"
          :placeholder="pi.queryPh('paymentMethod', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('lineText')">
      <a-form-item :label="pi.queryLabel('lineText')">
        <a-input
          v-model:value="advancedQueryForm.lineText"
          :placeholder="pi.queryPh('lineText', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('invoiceReferenceCode')">
      <a-form-item :label="pi.queryLabel('invoiceReferenceCode')">
        <a-input
          v-model:value="advancedQueryForm.invoiceReferenceCode"
          :placeholder="pi.queryPh('invoiceReferenceCode', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('taxCode')">
      <a-form-item :label="pi.queryLabel('taxCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.taxCode"
          api-url="TaktTaxCodes/options"
          :placeholder="pi.queryPh('taxCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netAmount')">
      <a-form-item :label="pi.queryLabel('netAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.netAmount"
          :placeholder="pi.queryPh('netAmount', 'required')"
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
      <div v-show="isFieldVisible('costCenterCode')">
      <a-form-item :label="pi.queryLabel('costCenterCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.costCenterCode"
          api-url="TaktCostCenters/options"
          :placeholder="pi.queryPh('costCenterCode', 'select')"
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
      <div v-show="isFieldVisible('costElementCode')">
      <a-form-item :label="pi.queryLabel('costElementCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.costElementCode"
          api-url="TaktCostElements/options"
          :placeholder="pi.queryPh('costElementCode', 'select')"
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
        :entity-i18n-key="ACCOUNTINGVOUCHERLINE_SELF_I18N_KEY"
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
      id-column-key="accountingVoucherLineId"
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
 * 会计凭证主表子表 accountingVoucherLine 右栏面板
 * @module views/accounting/financial/accounting-voucher/components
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
import AccountingVoucherLineForm from './AccountingVoucherLineForm.vue'
import { useAccountingVoucherHeaderMasterContext } from '../composables/useAccountingVoucherHeaderMasterContext'
import {
  getAccountingVoucherLineList,
  getAccountingVoucherLineById,
  createAccountingVoucherLine,
  updateAccountingVoucherLine,
  deleteAccountingVoucherLineById,
  deleteAccountingVoucherLineBatch,
  getAccountingVoucherLineTemplate,
  importAccountingVoucherLine,
  exportAccountingVoucherLine,
} from '@/api/accounting/financial/voucherLine.api'
import type { AccountingVoucherLine, AccountingVoucherLineQuery } from '@/types/accounting/financial/voucherLine.types'

import {
  useAccountingVoucherLineI18n,
  ACCOUNTINGVOUCHERLINE_DEFAULT_VISIBLE_COLUMN_KEYS,
  ACCOUNTINGVOUCHERLINE_SUMMARY_SUM_FIELDS,
  ACCOUNTINGVOUCHERLINE_QUERY_STRING_FIELDS,
  ACCOUNTINGVOUCHERLINE_QUERY_FIELDS,
  ACCOUNTINGVOUCHERLINE_SELF_I18N_KEY,
} from '../composables/useVoucherLineI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = useAccountingVoucherLineI18n()

const { t } = useI18n()
const { selecmedMasterRow } = useAccountingVoucherHeaderMasterContext()

/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktAccountingVoucherLine')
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
const dataSource = ref<AccountingVoucherLine[]>([])
const currentPage = ref(getTaktDefaultPageIndex())
const pageSize = ref(getTaktDefaultPageSize())
const total = ref(0)
const queryKeyword = ref('')

/** 查询栏期间（默认当前月；clearingDate） */
const {
  range: listPeriodRange,
  limit: listPeriodLimit,
  reset: resetListPeriod,
  hasPeriod: hasListPeriod,
  applyDateRange: applyListPeriodDate,
} = useListPeriodQuery()

/** 将查询栏期间写入 clearingDateStart / clearingDateEnd */
function applyListPeriod(query: object): void {
  applyListPeriodDate(query, 'clearingDateStart', 'clearingDateEnd')
}

const selecmedRow = ref<AccountingVoucherLine | null>(null)
const selecmedRows = ref<AccountingVoucherLine[]>([])
const selecmedRowKeys = ref<(string | number)[]>([])
const formVisible = ref(false)
const formTitle = ref('')
const formData = ref<Partial<AccountingVoucherLine>>({})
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
  for (const key of ACCOUNTINGVOUCHERLINE_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    return true
  }
  if (form.generalLedgerAmount !== undefined && form.generalLedgerAmount !== null) {
    return true
  }
  if (form.voucherAmount !== undefined && form.voucherAmount !== null) {
    return true
  }
  if (form.amount !== undefined && form.amount !== null) {
    return true
  }
  if (form.isBs !== undefined && form.isBs !== null) {
    return true
  }
  if (form.isPl !== undefined && form.isPl !== null) {
    return true
  }
  if (form.quantity !== undefined && form.quantity !== null) {
    return true
  }
  if (form.netAmount !== undefined && form.netAmount !== null) {
    return true
  }
  if (form.taxAmount !== undefined && form.taxAmount !== null) {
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
  const form = Object.fromEntries(ACCOUNTINGVOUCHERLINE_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof ACCOUNTINGVOUCHERLINE_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    lineNumber: undefined as number | undefined,
    generalLedgerAmount: undefined as number | undefined,
    voucherAmount: undefined as number | undefined,
    amount: undefined as number | undefined,
    isBs: undefined as number | undefined,
    isPl: undefined as number | undefined,
    quantity: undefined as number | undefined,
    netAmount: undefined as number | undefined,
    taxAmount: undefined as number | undefined,
    isObsolete: undefined as number | undefined,  }
}
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
const visibleQueryFieldKeys = ref<string[]>([])

/** 高级查询字段元数据 */
const queryFieldsMeta = computed(() =>
  ACCOUNTINGVOUCHERLINE_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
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
const visibleColumnKeys = ref<string[]>([...ACCOUNTINGVOUCHERLINE_DEFAULT_VISIBLE_COLUMN_KEYS])

function handleColumnSetting() {
  columnSettingVisible.value = true
}

function handleColumnKeysChange(keys: string[]) {
  visibleColumnKeys.value = keys
}

function handleColumnSettingReset() {
  visibleColumnKeys.value = [...ACCOUNTINGVOUCHERLINE_DEFAULT_VISIBLE_COLUMN_KEYS]
}
const importVisible = ref(false)

const entityIdName = 'accountingVoucherLineId'
const masterAccountingVoucherHeaderId = computed((): string => {
  const id = (selecmedMasterRow.value as Record<string, unknown> | null)?.['accountingVoucherHeaderId']
  return id != null ? String(id) : ''
})
const hasMasterSelection = computed(() => masterAccountingVoucherHeaderId.value !== '')
const updateDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length !== 1)
const deleteDisabled = computed(() => !hasMasterSelection.value || selecmedRows.value.length === 0)

function getAccountingVoucherLineId(record: AccountingVoucherLine | Record<string, unknown>): string {
  return String((record as AccountingVoucherLine)?.[entityIdName] ?? '')
}

function getAccountingVoucherLineField(record: AccountingVoucherLine | Record<string, unknown>, field: string): unknown {
  return (record as AccountingVoucherLine)?.[field as keyof AccountingVoucherLine]
}

const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'accountingVoucherLineId',
    key: 'accountingVoucherLineId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'accountingVoucherLineId') ?? ''),
  },
  {
    title: pi.label('accountingVoucherHeaderId'),
    dataIndex: 'accountingVoucherHeaderId',
    key: 'accountingVoucherHeaderId',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'accountingVoucherHeaderId') ?? ''),
  },
  {
    title: pi.label('accountingVoucherCode'),
    dataIndex: 'accountingVoucherCode',
    key: 'accountingVoucherCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'accountingVoucherCode') ?? ''),
  },
  {
    title: pi.label('lineNumber'),
    dataIndex: 'lineNumber',
    key: 'lineNumber',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'lineNumber') ?? ''),
  },
  {
    title: pi.label('clearingDate'),
    dataIndex: 'clearingDate',
    key: 'clearingDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'clearingDate') ?? ''),
  },
  {
    title: pi.label('clearingEntryDate'),
    dataIndex: 'clearingEntryDate',
    key: 'clearingEntryDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'clearingEntryDate') ?? ''),
  },
  {
    title: pi.label('clearingVoucherCode'),
    dataIndex: 'clearingVoucherCode',
    key: 'clearingVoucherCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'clearingVoucherCode') ?? ''),
  },
  {
    title: pi.label('debitCreditIndicator'),
    dataIndex: 'debitCreditIndicator',
    key: 'debitCreditIndicator',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'debitCreditIndicator') ?? ''),
  },
  {
    title: pi.label('accountType'),
    dataIndex: 'accountType',
    key: 'accountType',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'accountType') ?? ''),
  },
  {
    title: pi.label('accountTitleCode'),
    dataIndex: 'accountTitleCode',
    key: 'accountTitleCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'accountTitleCode') ?? ''),
  },
  {
    title: pi.label('accountTitleName'),
    dataIndex: 'accountTitleName',
    key: 'accountTitleName',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'accountTitleName') ?? ''),
  },
  {
    title: pi.label('generalLedgerAmount'),
    dataIndex: 'generalLedgerAmount',
    key: 'generalLedgerAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'generalLedgerAmount') ?? ''),
  },
  {
    title: pi.label('generalLedgerCurrencyCode'),
    dataIndex: 'generalLedgerCurrencyCode',
    key: 'generalLedgerCurrencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'generalLedgerCurrencyCode') ?? ''),
  },
  {
    title: pi.label('voucherAmount'),
    dataIndex: 'voucherAmount',
    key: 'voucherAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'voucherAmount') ?? ''),
  },
  {
    title: pi.label('voucherCurrencyCode'),
    dataIndex: 'voucherCurrencyCode',
    key: 'voucherCurrencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'voucherCurrencyCode') ?? ''),
  },
  {
    title: pi.label('amount'),
    dataIndex: 'amount',
    key: 'amount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'amount') ?? ''),
  },
  {
    title: pi.label('baseCurrencyCode'),
    dataIndex: 'baseCurrencyCode',
    key: 'baseCurrencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'baseCurrencyCode') ?? ''),
  },
  {
    title: pi.label('isBs'),
    dataIndex: 'isBs',
    key: 'isBs',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'isBs') ?? ''),
  },
  {
    title: pi.label('isPl'),
    dataIndex: 'isPl',
    key: 'isPl',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'isPl') ?? ''),
  },
  {
    title: pi.label('materialCode'),
    dataIndex: 'materialCode',
    key: 'materialCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'materialCode') ?? ''),
  },
  {
    title: pi.label('quantity'),
    dataIndex: 'quantity',
    key: 'quantity',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'quantity') ?? ''),
  },
  {
    title: pi.label('baseUnit'),
    dataIndex: 'baseUnit',
    key: 'baseUnit',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'baseUnit') ?? ''),
  },
  {
    title: pi.label('customerCode'),
    dataIndex: 'customerCode',
    key: 'customerCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'customerCode') ?? ''),
  },
  {
    title: pi.label('supplierCode'),
    dataIndex: 'supplierCode',
    key: 'supplierCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'supplierCode') ?? ''),
  },
  {
    title: pi.label('paymentTerms'),
    dataIndex: 'paymentTerms',
    key: 'paymentTerms',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'paymentTerms') ?? ''),
  },
  {
    title: pi.label('paymentMethod'),
    dataIndex: 'paymentMethod',
    key: 'paymentMethod',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'paymentMethod') ?? ''),
  },
  {
    title: pi.label('lineText'),
    dataIndex: 'lineText',
    key: 'lineText',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'lineText') ?? ''),
  },
  {
    title: pi.label('invoiceReferenceCode'),
    dataIndex: 'invoiceReferenceCode',
    key: 'invoiceReferenceCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'invoiceReferenceCode') ?? ''),
  },
  {
    title: pi.label('taxCode'),
    dataIndex: 'taxCode',
    key: 'taxCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'taxCode') ?? ''),
  },
  {
    title: pi.label('netAmount'),
    dataIndex: 'netAmount',
    key: 'netAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'netAmount') ?? ''),
  },
  {
    title: pi.label('taxAmount'),
    dataIndex: 'taxAmount',
    key: 'taxAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'taxAmount') ?? ''),
  },
  {
    title: pi.label('costCenterCode'),
    dataIndex: 'costCenterCode',
    key: 'costCenterCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'costCenterCode') ?? ''),
  },
  {
    title: pi.label('profitCenterCode'),
    dataIndex: 'profitCenterCode',
    key: 'profitCenterCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'profitCenterCode') ?? ''),
  },
  {
    title: pi.label('costElementCode'),
    dataIndex: 'costElementCode',
    key: 'costElementCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'costElementCode') ?? ''),
  },
  {
    title: pi.label('isObsolete'),
    dataIndex: 'isObsolete',
    key: 'isObsolete',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: AccountingVoucherLine }) =>
      String(getAccountingVoucherLineField(record, 'isObsolete') ?? ''),
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'accounting:financial:voucher:update',
        onClick: (record: AccountingVoucherLine) => void handleEdit(record),
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'accounting:financial:voucher:delete',
        onClick: (record: AccountingVoucherLine) => void handleDeleteOne(record),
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
    idColumnKey: 'accountingVoucherLineId',
    actionColumnKey: 'action',
    tableMode: 'masterDetailDetail',
    entityScope: 'company',
  })
})

const summarySumFieldSet = new Set<string>(ACCOUNTINGVOUCHERLINE_SUMMARY_SUM_FIELDS)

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
    ACCOUNTINGVOUCHERLINE_SUMMARY_SUM_FIELDS.map((field) => [field, 0]),
  ) as Record<(typeof ACCOUNTINGVOUCHERLINE_SUMMARY_SUM_FIELDS)[number], number>
  for (const row of dataSource.value) {
    for (const field of ACCOUNTINGVOUCHERLINE_SUMMARY_SUM_FIELDS) {
      const num = Number(getAccountingVoucherLineField(row, field))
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
  onChange: (keys: (string | number)[], rows: AccountingVoucherLine[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: AccountingVoucherLine, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (selecmedRow.value && getAccountingVoucherLineId(selecmedRow.value) === getAccountingVoucherLineId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: AccountingVoucherLine[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  },
}))

/**
 * 行点击选中（与左主表 masterCustomRow 一致，联动 rowSelection）
 * @param record 行数据
 */
function onClickRow(record: AccountingVoucherLine) {
  const key = getAccountingVoucherLineId(record)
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
 * @returns {AccountingVoucherLineQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<AccountingVoucherLineQuery>): AccountingVoucherLineQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: AccountingVoucherLineQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    accountingVoucherHeaderId: masterAccountingVoucherHeaderId.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof AccountingVoucherLineQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of ACCOUNTINGVOUCHERLINE_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    query.lineNumber = form.lineNumber
  }
  if (form.generalLedgerAmount !== undefined && form.generalLedgerAmount !== null) {
    query.generalLedgerAmount = form.generalLedgerAmount
  }
  if (form.voucherAmount !== undefined && form.voucherAmount !== null) {
    query.voucherAmount = form.voucherAmount
  }
  if (form.amount !== undefined && form.amount !== null) {
    query.amount = form.amount
  }
  if (form.isBs !== undefined && form.isBs !== null) {
    query.isBs = form.isBs
  }
  if (form.isPl !== undefined && form.isPl !== null) {
    query.isPl = form.isPl
  }
  if (form.quantity !== undefined && form.quantity !== null) {
    query.quantity = form.quantity
  }
  if (form.netAmount !== undefined && form.netAmount !== null) {
    query.netAmount = form.netAmount
  }
  if (form.taxAmount !== undefined && form.taxAmount !== null) {
    query.taxAmount = form.taxAmount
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
    const res = await getAccountingVoucherLineList(buildListQuery())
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
watch(masterAccountingVoucherHeaderId, () => {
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

async function handleEdit(record: AccountingVoucherLine) {
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await getAccountingVoucherLineById(getAccountingVoucherLineId(record))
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
    const id = formData.value?.accountingVoucherLineId
    if (id) {
      await updateAccountingVoucherLine(id, payload)
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createAccountingVoucherLine(payload)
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

async function handleDeleteOne(record: AccountingVoucherLine) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', {
      entity: pi.self(),
      name: t('common.tip.this.target', { target: pi.self() }),
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      await deleteAccountingVoucherLineById(getAccountingVoucherLineId(record))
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
      const ids = selecmedRows.value.map((r) => getAccountingVoucherLineId(r)).filter(Boolean)
      await deleteAccountingVoucherLineBatch(ids)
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
  const res = await getAccountingVoucherLineTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importAccountingVoucherLine(file, sheetName)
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
    const exportMeta = await exportAccountingVoucherLine(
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
