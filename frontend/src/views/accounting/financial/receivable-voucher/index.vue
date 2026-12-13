<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/receivable-voucher -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：应收凭证主表管理页面，含查询、增删改，由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="p-4 flex flex-col min-h-0 h-full">
    <!-- 左主右从 -->
    <TaktHeaderLineTableLr
      v-model:master-current="currentPage"
      v-model:master-page-size="pageSize"
      v-model:selecmed-master-key="selecmedMasterKey"
      class="min-h-0 flex-1"
      :master-columns="columns"
      :master-data-source="dataSource"
      :master-loading="loading"
      :master-row-key="getReceivableVoucherHeaderId"
      :master-row-selection="rowSelection"
      master-id-column-key="receivableVoucherHeaderId"
      :master-visible-column-keys="visibleColumnKeys"
      master-table-mode="masterDetailMaster"
      master-scroll-layout="headerLineLr"
      :master-total="total"
      master-entity-scope="company"
      @master-change="handleTableChange"
      @master-resize-column="handleResizeColumn"
      @master-pagination-change="handleMasterPaginationChange"
      @master-select="handleMasterSelect"
    >
      <template #master-toolbar>
        <TaktQueryBar
          v-model="queryKeyword"
          :placeholder="searchPlaceholder"
          :loading="loading"
          @search="handleSearch"
          @reset="handleReset"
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
      create-permission="accounting:financial:receivable:voucher:create"
      update-permission="accounting:financial:receivable:voucher:update"
      delete-permission="accounting:financial:receivable:voucher:delete"
      import-permission="accounting:financial:receivable:voucher:import"
      export-permission="accounting:financial:receivable:voucher:export"
      :show-create="true"
      :show-update="true"
      :show-delete="true"
      :show-import="true"
      :show-export="true"
      :show-expand="false"
      :show-advanced-query="true"
      :show-column-setting="true"
      :show-fullscreen="true"
      :show-refresh="true"
      :create-disabled="false"
      :create-loading="loading"
      :update-disabled="updateDisabled"
      :update-loading="loading"
      :delete-disabled="deleteDisabled"
      :delete-loading="loading"
      :refresh-loading="loading"
      @create="handleCreate"
      @update="handleUpdate"
      @delete="handleDelete"
      @import="handleImport"
      @export="handleExport"
      @advanced-query="handleAdvancedQuery"
      @column-setting="handleColumnSetting"
      @refresh="handleRefresh"
        >
          <template #before-import>
            <a-button
              v-permission="'accounting:financial:receivable:voucher:payment'"
              class="takt-button-payment"
              :disabled="selecmedRowKeys.length !== 1"
              :loading="clearReceivableLoading"
              @click="handleClearReceivable"
            >
              {{ t('accounting.financial.receivable-voucher.page.clearReceivable') }}
            </a-button>
          </template>
        </TaktToolsBar>
      </template>
      <!-- 字典/开关列渲染 -->
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'receivableVoucherType'">
          <TaktDictTag
            :value="getReceivableVoucherHeaderDictValue(record, 'receivableVoucherType')"
            dict-type="logistics_accounting_document_type"
          />
        </template>
        <template v-else-if="column.key === 'debitCreditIndicator'">
          <TaktDictTag
            :value="getReceivableVoucherHeaderDictValue(record, 'debitCreditIndicator')"
            dict-type="logistics_accounting_debit_credit"
          />
        </template>
        <template v-else-if="column.key === 'baseCurrencyCode'">
          <TaktDictTag
            :value="getReceivableVoucherHeaderDictValue(record, 'baseCurrencyCode')"
            dict-type="accounting_financial_currency_code"
          />
        </template>
        <template v-else-if="column.key === 'voucherCurrencyCode'">
          <TaktDictTag
            :value="getReceivableVoucherHeaderDictValue(record, 'voucherCurrencyCode')"
            dict-type="accounting_financial_currency_code"
          />
        </template>
        <template v-else-if="column.key === 'generalLedgerCurrencyCode'">
          <TaktDictTag
            :value="getReceivableVoucherHeaderDictValue(record, 'generalLedgerCurrencyCode')"
            dict-type="accounting_financial_currency_code"
          />
        </template>
        <template v-else-if="column.key === 'paymentTerms'">
          <TaktDictTag
            :value="getReceivableVoucherHeaderDictValue(record, 'paymentTerms')"
            dict-type="accounting_payment_terms"
          />
        </template>
        <template v-else-if="column.key === 'paymentMethod'">
          <TaktDictTag
            :value="getReceivableVoucherHeaderDictValue(record, 'paymentMethod')"
            dict-type="accounting_payment_method"
          />
        </template>
        <template v-else-if="column.key === 'isReversePosting'">
          <TaktDictTag
            :value="getReceivableVoucherHeaderDictValue(record, 'isReversePosting')"
            dict-type="sys_yes_no"
          />
        </template>
      </template>
      <template #detail>
        <ReceivableVoucherLinePanel
          ref="receivableVoucherLinePanelRef"
          class="h-full min-h-0 flex-1"
        />
      </template>
    </TaktHeaderLineTableLr>

    <!-- 新增/编辑对话框 -->
    <TaktModal
      v-model:open="formVisible"
      :title="formTitle"
      :width="formModalWidthPx"
      wrap-class-name="takt-form-modal-resizable"
      :confirm-loading="formLoading"
      @ok="handleFormSubmit"
      @cancel="handleFormCancel"
    >
      <ReceivableVoucherHeaderForm
        :key="formData?.receivableVoucherHeaderId ?? 'create'"
        ref="formRef"
        :form-data="formData"
        :loading="formLoading"
      />
    </TaktModal>
    <!-- 高级查询抽屉 -->
    <TaktQueryDrawer
      v-model:open="advancedQueryVisible"
      v-model:visible-field-keys="visibleQueryFieldKeys"
      :fields="queryFieldsMeta"
      :storage-key="'takt-query-fields-accounting-financial-receivable-voucher'"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('receivableVoucherCode')">
      <a-form-item :label="pi.queryLabel('receivableVoucherCode')">
        <a-input
          v-model:value="advancedQueryForm.receivableVoucherCode"
          :placeholder="pi.queryPh('receivableVoucherCode', 'required')"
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
      <div v-show="isFieldVisible('referenceCode')">
      <a-form-item :label="pi.queryLabel('referenceCode')">
        <a-input
          v-model:value="advancedQueryForm.referenceCode"
          :placeholder="pi.queryPh('referenceCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('receivableVoucherType')">
      <a-form-item :label="pi.queryLabel('receivableVoucherType')">
        <TaktSelect
          v-model:value="advancedQueryForm.receivableVoucherType"
          dict-type="logistics_accounting_document_type"
          :placeholder="pi.queryPh('receivableVoucherType', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('controllingAreaCode')">
      <a-form-item :label="pi.queryLabel('controllingAreaCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.controllingAreaCode"
          api-url="TaktCompanies/options"
          :placeholder="pi.queryPh('controllingAreaCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('periodCode')">
      <a-form-item :label="pi.queryLabel('periodCode')">
        <a-input
          v-model:value="advancedQueryForm.periodCode"
          :placeholder="pi.queryPh('periodCode', 'required')"
          show-count
          :maxlength="7"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('documentDateStart')">
      <a-form-item :label="pi.queryLabel('documentDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.documentDateStart"
          :placeholder="pi.queryPh('documentDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('documentDateEnd')">
      <a-form-item :label="pi.queryLabel('documentDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.documentDateEnd"
          :placeholder="pi.queryPh('documentDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('postingDateStart')">
      <a-form-item :label="pi.queryLabel('postingDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.postingDateStart"
          :placeholder="pi.queryPh('postingDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('postingDateEnd')">
      <a-form-item :label="pi.queryLabel('postingDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.postingDateEnd"
          :placeholder="pi.queryPh('postingDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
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
      <div v-show="isFieldVisible('taxAmount')">
      <a-form-item :label="pi.queryLabel('taxAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.taxAmount"
          :placeholder="pi.queryPh('taxAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('valuationDifference')">
      <a-form-item :label="pi.queryLabel('valuationDifference')">
        <a-input-number
          v-model:value="advancedQueryForm.valuationDifference"
          :placeholder="pi.queryPh('valuationDifference', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('headerText')">
      <a-form-item :label="pi.queryLabel('headerText')">
        <a-input
          v-model:value="advancedQueryForm.headerText"
          :placeholder="pi.queryPh('headerText', 'required')"
          show-count
          :maxlength="200"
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
          :maxlength="200"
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
      <div v-show="isFieldVisible('invoiceReferenceCode')">
      <a-form-item :label="pi.queryLabel('invoiceReferenceCode')">
        <a-input
          v-model:value="advancedQueryForm.invoiceReferenceCode"
          :placeholder="pi.queryPh('invoiceReferenceCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('invoiceReferenceLineNumber')">
      <a-form-item :label="pi.queryLabel('invoiceReferenceLineNumber')">
        <a-input-number
          v-model:value="advancedQueryForm.invoiceReferenceLineNumber"
          :placeholder="pi.queryPh('invoiceReferenceLineNumber', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('billingVoucherCode')">
      <a-form-item :label="pi.queryLabel('billingVoucherCode')">
        <a-input
          v-model:value="advancedQueryForm.billingVoucherCode"
          :placeholder="pi.queryPh('billingVoucherCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('isReversePosting')">
      <a-form-item :label="pi.queryLabel('isReversePosting')">
        <TaktSelect
          v-model:value="advancedQueryForm.isReversePosting"
          dict-type="sys_yes_no"
          :placeholder="pi.queryPh('isReversePosting', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('assignment')">
      <a-form-item :label="pi.queryLabel('assignment')">
        <a-input
          v-model:value="advancedQueryForm.assignment"
          :placeholder="pi.queryPh('assignment', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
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
        :entity-i18n-key="RECEIVABLEVOUCHERHEADER_SELF_I18N_KEY"
        file-type="xlsx"
        :sheet-name="workbookNames.templateSheet"
        :template-file-name="workbookNames.fileBase"
        :download-template="handleDownloadTemplate"
        :import-file="handleImportFile"
        :max-size="10"
        :max-rows="1000"
        @success="handleImportSuccess"
      />
    </TaktModal>
    <!-- 列设置抽屉 -->
    <TaktColumnDrawer
      v-model:open="columnSettingVisible"
      :columns="columns"
      :checked-keys="visibleColumnKeys"
      :id-column-key="'receivableVoucherHeaderId'"
      :action-column-key="'action'"
      entity-scope="company"
      table-mode="masterDetailMaster"
      @update:checked-keys="handleColumnKeysChange"
      @reset="handleColumnSettingReset"
    />
  </div>
</template>

<script setup lang="ts">
/**
 * 应收凭证主表管理页 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/accounting/financial/receivable-voucher
 */
import { message, Modal } from 'ant-design-vue'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readRecordField, readRecordId, readRecordIdList, readTemplateBlob, readExportDownload } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { useListPeriodQuery } from '@/composables/useListPeriodQuery'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import ReceivableVoucherHeaderForm from './components/ReceivableVoucherHeaderForm.vue'
import ReceivableVoucherLinePanel from './components/ReceivableVoucherLinePanel.vue'
import { provideReceivableVoucherHeaderMasterContext, type ReceivableVoucherHeaderRowRecord } from './composables/useReceivableVoucherHeaderMasterContext'
import { getReceivableVoucherHeaderList, getReceivableVoucherHeaderById, createReceivableVoucherHeader, updateReceivableVoucherHeader, deleteReceivableVoucherHeaderById, deleteReceivableVoucherHeaderBatch, getReceivableVoucherHeaderTemplate, importReceivableVoucherHeader, exportReceivableVoucherHeader } from '@/api/accounting/financial/receivableVoucherHeader.api'
import { clearReceivableVoucher } from '@/api/logistics/sales/salesChain.api'
import type { ReceivableVoucherHeader, ReceivableVoucherHeaderQuery } from '@/types/accounting/financial/receivableVoucherHeader.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { taktExcelEntityNames, taktHeaderLineWorkbookNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'

import {
  useReceivableVoucherHeaderI18n,
  RECEIVABLEVOUCHERHEADER_LIST_FIELDS,
  RECEIVABLEVOUCHERHEADER_QUERY_STRING_FIELDS,
  RECEIVABLEVOUCHERHEADER_QUERY_FIELDS,
  RECEIVABLEVOUCHERHEADER_SELF_I18N_KEY,
} from './composables/useReceivableVoucherI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = useReceivableVoucherHeaderI18n()

/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktReceivableVoucherHeader')
/** 主子表工作簿：文件名去掉 Header；模板主表 sheet 带 Tpl */
const workbookNames = taktHeaderLineWorkbookNames('TaktReceivableVoucherHeader')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<ReceivableVoucherHeader[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<ReceivableVoucherHeaderRowRecord | null>(null)
/** 表格多选行 */
const selecmedRows = ref<ReceivableVoucherHeaderRowRecord[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])
/** 核销 loading */
const clearReceivableLoading = ref(false)

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<ReceivableVoucherHeader> | null>(null)
/** 表单提交 loading */
const formLoading = ref(false)
/** 内嵌表单组件 ref（validate / getValues / resetFields） */
const formRef = ref()
/** 表单弹窗宽度：（视口 − 左侧菜单）× 80% */
const formModalWidthPx = useTaktContentModalWidth()

/** 高级查询抽屉是否打开 */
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
  for (const key of RECEIVABLEVOUCHERHEADER_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    return true
  }
  if (form.amount !== undefined && form.amount !== null) {
    return true
  }
  if (form.voucherAmount !== undefined && form.voucherAmount !== null) {
    return true
  }
  if (form.taxAmount !== undefined && form.taxAmount !== null) {
    return true
  }
  if (form.valuationDifference !== undefined && form.valuationDifference !== null) {
    return true
  }
  if (form.generalLedgerAmount !== undefined && form.generalLedgerAmount !== null) {
    return true
  }
  if (form.invoiceReferenceLineNumber !== undefined && form.invoiceReferenceLineNumber !== null) {
    return true
  }
  if (form.isReversePosting !== undefined && form.isReversePosting !== null) {
    return true
  }
  return false
}

/**
 * 创建空的高级查询表单（无默认填充；无参时列表保持空）
 * @returns {Record<string, unknown>} 高级查询初始模型
 */
function createEmptyAdvancedQueryForm() {
  const form = Object.fromEntries(RECEIVABLEVOUCHERHEADER_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof RECEIVABLEVOUCHERHEADER_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    lineNumber: undefined as number | undefined,
    amount: undefined as number | undefined,
    voucherAmount: undefined as number | undefined,
    taxAmount: undefined as number | undefined,
    valuationDifference: undefined as number | undefined,
    generalLedgerAmount: undefined as number | undefined,
    invoiceReferenceLineNumber: undefined as number | undefined,
    isReversePosting: undefined as number | undefined,  }
}
/** 高级查询表单模型 */
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() =>
  RECEIVABLEVOUCHERHEADER_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
)
/** 高级查询当前可见字段 key */
const visibleQueryFieldKeys = ref<string[]>([])
/** 列设置抽屉是否打开 */
const columnSettingVisible = ref(false)
/** 导入对话框是否打开 */
const importVisible = ref(false)
/** 表格当前可见列 key */
const visibleColumnKeys = ref<string[]>([])
/** 实体主键字段名（row-key、API 路径参数） */
const entityIdName = 'receivableVoucherHeaderId'
/** 工具栏「编辑」是否禁用（须恰好选中一行） */
const updateDisabled = computed(() => selecmedRows.value.length !== 1)
/** 工具栏「删除」是否禁用（未选中任何行） */
const deleteDisabled = computed(() => selecmedRows.value.length === 0)

/** 查询栏期间（默认当前月；documentDate） */
const {
  range: listPeriodRange,
  limit: listPeriodLimit,
  reset: resetListPeriod,
  hasPeriod: hasListPeriod,
  applyDateRange: applyListPeriodDate,
} = useListPeriodQuery()

/** 将查询栏期间写入 documentDateStart / documentDateEnd */
function applyListPeriod(query: object): void {
  applyListPeriodDate(query, 'documentDateStart', 'documentDateEnd')
}

/** Pinia：字典缓存（列表/查询 dict-type 渲染前预热） */
const dictLineStore = useDictLineStore()
/** 主表选中行上下文（右侧明细面板读取） */
const { selecmedMasterRow } = provideReceivableVoucherHeaderMasterContext(listPeriodRange)
const receivableVoucherLinePanelRef = ref<InstanceType<typeof ReceivableVoucherLinePanel> | null>(null)

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400；无参不补默认）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {ReceivableVoucherHeaderQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<ReceivableVoucherHeaderQuery>): ReceivableVoucherHeaderQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: ReceivableVoucherHeaderQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof ReceivableVoucherHeaderQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of RECEIVABLEVOUCHERHEADER_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    query.lineNumber = form.lineNumber
  }
  if (form.amount !== undefined && form.amount !== null) {
    query.amount = form.amount
  }
  if (form.voucherAmount !== undefined && form.voucherAmount !== null) {
    query.voucherAmount = form.voucherAmount
  }
  if (form.taxAmount !== undefined && form.taxAmount !== null) {
    query.taxAmount = form.taxAmount
  }
  if (form.valuationDifference !== undefined && form.valuationDifference !== null) {
    query.valuationDifference = form.valuationDifference
  }
  if (form.generalLedgerAmount !== undefined && form.generalLedgerAmount !== null) {
    query.generalLedgerAmount = form.generalLedgerAmount
  }
  if (form.invoiceReferenceLineNumber !== undefined && form.invoiceReferenceLineNumber !== null) {
    query.invoiceReferenceLineNumber = form.invoiceReferenceLineNumber
  }
  if (form.isReversePosting !== undefined && form.isReversePosting !== null) {
    query.isReversePosting = form.isReversePosting
  }
  applyListPeriod(query)
  return query
}
/** 页面挂载：租户上下文就绪后加载分页配置；无查询条件时 loadData 保持空表 */
onMounted(async () => {
  await ensureTaktPaginationConfigAsync()
  void dictLineStore.loadAllDictLineAsync()
  loadData()
})


/** 主表行点击选中 key（左右主子表高亮） */
const selecmedMasterKey = ref('')

/** 同步主表选中行到右侧明细（子表由 *-panel watch 自动 reload） */
function syncMasterSelection(record: ReceivableVoucherHeaderRowRecord | null) {
  selecmedMasterRow.value = record
  selecmedMasterKey.value = record ? getReceivableVoucherHeaderId(record) : ''
}

/**
 * 左右主子表：主表行选中
 * @param record 主表行
 */
function handleMasterSelect(record: Record<string, unknown>) {
  const row = adaptGeneratedRecord<ReceivableVoucherHeaderRowRecord>(record)
  const key = getReceivableVoucherHeaderId(row)
  selecmedRowKeys.value = [key]
  selecmedRows.value = [row]
  selecmedRow.value = row
  syncMasterSelection(row)
}

/**
 * 主表分页变更（v-model 已同步页码与 pageSize）
 * @param _page 页码
 * @param _pageSize 每页条数
 */
function handleMasterPaginationChange(_page: number, _pageSize: number) {
  loadData()
}

/** 加载主表详情并回填当前页 dataSource */
async function loadReceivableVoucherHeaderDetail(record: ReceivableVoucherHeaderRowRecord): Promise<ReceivableVoucherHeader | null> {
  const id = getReceivableVoucherHeaderId(record)
  if (!id) {
    return null
  }
  try {
    const detail = await getReceivableVoucherHeaderById(id)
    const index = dataSource.value.findIndex((row) => getReceivableVoucherHeaderId(row) === id)
    if (index !== -1) {
      dataSource.value[index] = { ...dataSource.value[index], ...detail } as ReceivableVoucherHeader
    }
    return detail
  } catch (error: unknown) {
    message.error(readErrorMessage(error, t('common.feedback.load.data.failed')))
    return null
  }
}

/** 表格列定义（i18n 随 locale 变化） */
const columns = computed<TableColumnsType>(() => [
  {
    title: t('common.page.entity.id'),
    dataIndex: 'receivableVoucherHeaderId',
    key: 'receivableVoucherHeaderId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'receivableVoucherHeaderId') ?? ''
  },
  {
    title: pi.label('receivableVoucherCode'),
    dataIndex: 'receivableVoucherCode',
    key: 'receivableVoucherCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'receivableVoucherCode') ?? ''
  },
  {
    title: pi.label('lineNumber'),
    dataIndex: 'lineNumber',
    key: 'lineNumber',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'lineNumber') ?? ''
  },
  {
    title: pi.label('customerCode'),
    dataIndex: 'customerCode',
    key: 'customerCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'customerCode') ?? ''
  },
  {
    title: pi.label('referenceCode'),
    dataIndex: 'referenceCode',
    key: 'referenceCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'referenceCode') ?? ''
  },
  {
    title: pi.label('receivableVoucherType'),
    dataIndex: 'receivableVoucherType',
    key: 'receivableVoucherType',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('controllingAreaCode'),
    dataIndex: 'controllingAreaCode',
    key: 'controllingAreaCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'controllingAreaCode') ?? ''
  },
  {
    title: pi.label('periodCode'),
    dataIndex: 'periodCode',
    key: 'periodCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'periodCode') ?? ''
  },
  {
    title: pi.label('documentDate'),
    dataIndex: 'documentDate',
    key: 'documentDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'documentDate') ?? ''
  },
  {
    title: pi.label('postingDate'),
    dataIndex: 'postingDate',
    key: 'postingDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'postingDate') ?? ''
  },
  {
    title: pi.label('debitCreditIndicator'),
    dataIndex: 'debitCreditIndicator',
    key: 'debitCreditIndicator',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('amount'),
    dataIndex: 'amount',
    key: 'amount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'amount') ?? ''
  },
  {
    title: pi.label('baseCurrencyCode'),
    dataIndex: 'baseCurrencyCode',
    key: 'baseCurrencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('voucherAmount'),
    dataIndex: 'voucherAmount',
    key: 'voucherAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'voucherAmount') ?? ''
  },
  {
    title: pi.label('voucherCurrencyCode'),
    dataIndex: 'voucherCurrencyCode',
    key: 'voucherCurrencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('taxCode'),
    dataIndex: 'taxCode',
    key: 'taxCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'taxCode') ?? ''
  },
  {
    title: pi.label('taxAmount'),
    dataIndex: 'taxAmount',
    key: 'taxAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'taxAmount') ?? ''
  },
  {
    title: pi.label('valuationDifference'),
    dataIndex: 'valuationDifference',
    key: 'valuationDifference',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'valuationDifference') ?? ''
  },
  {
    title: pi.label('headerText'),
    dataIndex: 'headerText',
    key: 'headerText',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'headerText') ?? ''
  },
  {
    title: pi.label('accountTitleCode'),
    dataIndex: 'accountTitleCode',
    key: 'accountTitleCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'accountTitleCode') ?? ''
  },
  {
    title: pi.label('accountTitleName'),
    dataIndex: 'accountTitleName',
    key: 'accountTitleName',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'accountTitleName') ?? ''
  },
  {
    title: pi.label('generalLedgerAmount'),
    dataIndex: 'generalLedgerAmount',
    key: 'generalLedgerAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'generalLedgerAmount') ?? ''
  },
  {
    title: pi.label('generalLedgerCurrencyCode'),
    dataIndex: 'generalLedgerCurrencyCode',
    key: 'generalLedgerCurrencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('paymentTerms'),
    dataIndex: 'paymentTerms',
    key: 'paymentTerms',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('paymentMethod'),
    dataIndex: 'paymentMethod',
    key: 'paymentMethod',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('invoiceReferenceCode'),
    dataIndex: 'invoiceReferenceCode',
    key: 'invoiceReferenceCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'invoiceReferenceCode') ?? ''
  },
  {
    title: pi.label('invoiceReferenceLineNumber'),
    dataIndex: 'invoiceReferenceLineNumber',
    key: 'invoiceReferenceLineNumber',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'invoiceReferenceLineNumber') ?? ''
  },
  {
    title: pi.label('billingVoucherCode'),
    dataIndex: 'billingVoucherCode',
    key: 'billingVoucherCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'billingVoucherCode') ?? ''
  },
  {
    title: pi.label('isReversePosting'),
    dataIndex: 'isReversePosting',
    key: 'isReversePosting',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('assignment'),
    dataIndex: 'assignment',
    key: 'assignment',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getReceivableVoucherHeaderField(record, 'assignment') ?? ''
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'accounting:financial:receivable:voucher:update',
        onClick: (record: ReceivableVoucherHeaderRowRecord) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'accounting:financial:receivable:voucher:delete',
        onClick: (record: ReceivableVoucherHeaderRowRecord) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getReceivableVoucherHeaderId = (record: ReceivableVoucherHeaderRowRecord): string => {
  return readRecordId(record, entityIdName)
}
/**
 * 读取行字段值
 * @param record 行数据
 * @param field 字段名
 */
const getReceivableVoucherHeaderField = (record: Record<string, unknown>, field: string): unknown => record?.[field]
/**
 * 供 TaktDictTag 等组件使用的标量字典值
 * @param record 行数据
 * @param field 字段名
 */
const getReceivableVoucherHeaderDictValue = (
  record: ReceivableVoucherHeaderRowRecord,
  field: string,
): string | number | undefined => {
  const value = readRecordField(record, field)
  if (value === null || value === undefined) return undefined
  if (typeof value === 'string' || typeof value === 'number') return value
  return String(value)
}



/** 行选择配置 */
const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: ReceivableVoucherHeaderRowRecord[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
    if (rows.length === 1 && rows[0]) {
      syncMasterSelection(rows[0])
    } else if (rows.length === 0) {
      syncMasterSelection(null)
    }
  },
  onSelect: (record: ReceivableVoucherHeaderRowRecord, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
      syncMasterSelection(record)
    } else if (selecmedRow.value && getReceivableVoucherHeaderId(selecmedRow.value) === getReceivableVoucherHeaderId(record)) {
      selecmedRow.value = null
      syncMasterSelection(null)
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: ReceivableVoucherHeaderRowRecord[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
    syncMasterSelection(selecmedRow.value)
  }
}))

/** 加载分页列表 */
async function loadData() {
  loading.value = true
  try {
    if (!hasAnyListQueryFilter()) {
      dataSource.value = []
      total.value = 0
      return
    }
    const res = await getReceivableVoucherHeaderList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[ReceivableVoucherHeader] 加载数据失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.load.data.failed')))
    dataSource.value = []
    total.value = 0
  } finally {
    loading.value = false
  }
}

/** 租户/公司切换时由 bootstrap 发出 table:refresh，自动重载列表 */
useTableRefresh(loadData)

/** 快捷查询 */
function handleSearch() {
  currentPage.value = getTaktDefaultPageIndex()
  loadData()
}

/** 重置查询条件并刷新列表 */
function handleReset() {
  queryKeyword.value = ''
  resetListPeriod()
  advancedQueryForm.value = {
  cultureCode: '',
  receivableVoucherCode: '',
  lineNumber: undefined as number | undefined,
  customerCode: '',
  referenceCode: '',
  receivableVoucherType: '',
  controllingAreaCode: '',
  periodCode: '',
  documentDateStart: '',
  documentDateEnd: '',
  postingDateStart: '',
  postingDateEnd: '',
  debitCreditIndicator: '',
  amount: undefined as number | undefined,
  baseCurrencyCode: '',
  voucherAmount: undefined as number | undefined,
  voucherCurrencyCode: '',
  taxCode: '',
  taxAmount: undefined as number | undefined,
  valuationDifference: undefined as number | undefined,
  headerText: '',
  accountTitleCode: '',
  accountTitleName: '',
  generalLedgerAmount: undefined as number | undefined,
  generalLedgerCurrencyCode: '',
  paymentTerms: '',
  paymentMethod: '',
  invoiceReferenceCode: '',
  invoiceReferenceLineNumber: undefined as number | undefined,
  billingVoucherCode: '',
  isReversePosting: undefined as number | undefined,
  assignment: '',
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
  }
  currentPage.value = getTaktDefaultPageIndex()
  loadData()
}

/** 打开新增弹窗 */
function handleCreate() {
  formTitle.value = t('common.dialog.title.create', { entity: pi.self() })
  formData.value = null
  formVisible.value = true
  nextTick(() => formRef.value?.resetFields())
}
/** 打开编辑弹窗（主子表：先拉详情含子表） */
async function handleEdit(record: ReceivableVoucherHeaderRowRecord) {
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await loadReceivableVoucherHeaderDetail(record)
    formData.value = detail ? { ...detail } : { ...record }
    formVisible.value = true
  } finally {
    formLoading.value = false
  }
}

/** 工具栏编辑：打开当前单选行 */
function handleUpdate() {
  if (selecmedRow.value) {
    void handleEdit(selecmedRow.value)
  } else {
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.edit'), entity: pi.self() }))
  }
}
/** 提交新增/编辑表单 */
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
    const payload = refInst.getValues?.() ?? copyUnknownRecord(formData.value)
    const id = readRecordId(formData.value, entityIdName)
    if (id) {
      await updateReceivableVoucherHeader(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createReceivableVoucherHeader(adaptGeneratedRecord(payload))
      message.success(t('common.feedback.created', { target: pi.self() }))
    }
    formVisible.value = false
    formData.value = null
  nextTick(() => formRef.value?.resetFields())
    if (selecmedMasterKey.value) {
  receivableVoucherLinePanelRef.value?.reload?.()
    }
    loadData()
  } finally {
    formLoading.value = false
  }
}

/** 关闭新增/编辑弹窗（不提交） */
function handleFormCancel() {
  formVisible.value = false
  formData.value = null
  nextTick(() => formRef.value?.resetFields())
}
/** 打开导入对话框 */
function handleImport() {
  importVisible.value = true
}

/** 下载导入模板 Excel */
async function handleDownloadTemplate(sheetName?: string, fileName?: string): Promise<Blob> {
  const res = await getReceivableVoucherHeaderTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importReceivableVoucherHeader(file, sheetName)
  return normalizeImportResult(raw)
}

/** 导入完成回调：刷新列表；全部成功时延迟关闭对话框 */
function handleImportSuccess(result: TaktImportResult) {
  loadData()

      if (selecmedMasterKey.value) {
    receivableVoucherLinePanelRef.value?.reload?.()
      }
  if (result.fail === 0 && result.success > 0) {
    setTimeout(() => { importVisible.value = false }, 2000)
  }
}

/** 关闭导入对话框 */
function handleImportCancel() {
  importVisible.value = false
}
/** 导出当前查询条件下的 Excel */
async function handleExport() {
  try {
    loading.value = true
    if (!hasAnyListQueryFilter()) {
      return
    }
    const exportMeta = await exportReceivableVoucherHeader(
      buildListQuery({ pageIndex: 1, pageSize: 100000 }),
      excelNames.sheet,
      workbookNames.exportFileBase
    )
    const ts = new Date()
    const pad = (n: number, w = 2) => String(n).padStart(w, '0')
    const fallbackBase = `${workbookNames.exportFileBase}_${ts.getFullYear()}${pad(ts.getMonth() + 1)}${pad(ts.getDate())}${pad(ts.getHours())}${pad(ts.getMinutes())}${pad(ts.getSeconds())}`
    const download = readExportDownload(exportMeta)
    const fileName = resolveExportDownloadFileName({
      contentDisposition: download.contentDisposition,
      contentType: download.contentType,
      fallbackBase
    })
    const blob = download.blob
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
    logger.error('[ReceivableVoucherHeader] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: pi.self() })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: ReceivableVoucherHeaderRowRecord) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: pi.self(), name: t('common.tip.this.target', { target: pi.self() }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deleteReceivableVoucherHeaderById(id)
      message.success(t('common.feedback.deleted', { target: pi.self() }))
      selecmedRowKeys.value = []
      selecmedRows.value = []
      selecmedRow.value = null
      syncMasterSelection(null)
      loadData()
    }
  })
}
/** 批量删除选中行 */
/**
 * 应收凭证核销
 */
async function handleClearReceivable() {
  if (selecmedRowKeys.value.length !== 1) {
    return
  }
  const id = String(selecmedRowKeys.value[0])
  Modal.confirm({
    title: t('accounting.financial.receivable-voucher.page.clearReceivableConfirmTitle'),
    content: t('accounting.financial.receivable-voucher.page.clearReceivableConfirmContent'),
    okText: t('common.page.button.confirm'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      clearReceivableLoading.value = true
      try {
        await clearReceivableVoucher(id)
        message.success(t('accounting.financial.receivable-voucher.page.clearReceivableSuccess'))
        await loadData()
      } finally {
        clearReceivableLoading.value = false
      }
    },
  })
}

async function handleDelete() {
  if (selecmedRows.value.length === 0) {
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.delete'), entity: pi.self() }))
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', { entity: pi.self(), count: selecmedRows.value.length }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const ids = readRecordIdList(selecmedRows.value, entityIdName)
      await deleteReceivableVoucherHeaderBatch(ids)
      message.success(t('common.feedback.deleted', { target: pi.self() }))
      selecmedRowKeys.value = []
      selecmedRows.value = []
      selecmedRow.value = null
      syncMasterSelection(null)
      loadData()
    }
  })
}
/** 打开高级查询抽屉 */
function handleAdvancedQuery() {
  advancedQueryVisible.value = true
}

/** 高级查询提交：关闭抽屉并重置分页 */
function handleAdvancedQuerySubmit() {
  advancedQueryVisible.value = false
  currentPage.value = getTaktDefaultPageIndex()
  loadData()
}

function handleAdvancedQueryReset() {
  advancedQueryForm.value = {
  cultureCode: '',
  receivableVoucherCode: '',
  lineNumber: undefined as number | undefined,
  customerCode: '',
  referenceCode: '',
  receivableVoucherType: '',
  controllingAreaCode: '',
  periodCode: '',
  documentDateStart: '',
  documentDateEnd: '',
  postingDateStart: '',
  postingDateEnd: '',
  debitCreditIndicator: '',
  amount: undefined as number | undefined,
  baseCurrencyCode: '',
  voucherAmount: undefined as number | undefined,
  voucherCurrencyCode: '',
  taxCode: '',
  taxAmount: undefined as number | undefined,
  valuationDifference: undefined as number | undefined,
  headerText: '',
  accountTitleCode: '',
  accountTitleName: '',
  generalLedgerAmount: undefined as number | undefined,
  generalLedgerCurrencyCode: '',
  paymentTerms: '',
  paymentMethod: '',
  invoiceReferenceCode: '',
  invoiceReferenceLineNumber: undefined as number | undefined,
  billingVoucherCode: '',
  isReversePosting: undefined as number | undefined,
  assignment: '',
  createdAtStart: '',
  createdAtEnd: '',
  extField: '',
  remark: '',
  }
}

/** 打开列设置抽屉 */
function handleColumnSetting() {
  columnSettingVisible.value = true
}

/** 列设置：更新可见列 key */
function handleColumnKeysChange(keys: string[]) {
  visibleColumnKeys.value = keys
}

/** 列设置：恢复默认可见列 */
function handleColumnSettingReset() {
  visibleColumnKeys.value = []
}

/** 刷新列表 */
function handleRefresh() {
  loadData()
}

/** 表格 change 占位 */
function handleTableChange() {}
/** 列宽拖拽回调占位 */
function handleResizeColumn() {}
</script>
