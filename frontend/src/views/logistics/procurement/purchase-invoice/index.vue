<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/procurement/purchase-invoice -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：采购发票主表实体管理页面，含查询、增删改，由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成 -->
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
      :master-row-key="getPurchaseInvoiceHeaderId"
      :master-row-selection="rowSelection"
      master-id-column-key="purchaseInvoiceHeaderId"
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
      create-permission="logistics:procurement:purchase:invoice:create"
      update-permission="logistics:procurement:purchase:invoice:update"
      delete-permission="logistics:procurement:purchase:invoice:delete"
      import-permission="logistics:procurement:purchase:invoice:import"
      export-permission="logistics:procurement:purchase:invoice:export"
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
              v-permission="'logistics:procurement:purchase:invoice:run'"
              class="takt-button-run"
              :disabled="selecmedRowKeys.length !== 1"
              :loading="threeWayMatchLoading"
              @click="handleThreeWayMatch"
            >
              {{ t('logistics.procurement.purchase-invoice.page.threeWayMatch') }}
            </a-button>
            <a-button
              v-permission="'logistics:procurement:purchase:invoice:generate'"
              class="takt-button-generate"
              :disabled="selecmedRowKeys.length !== 1"
              :loading="createPayableLoading"
              @click="handleCreatePayable"
            >
              {{ t('logistics.procurement.purchase-invoice.page.createPayable') }}
            </a-button>
          </template>
        </TaktToolsBar>
      </template>
      <!-- 字典/开关列渲染 -->
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'documentType'">
          <TaktDictTag
            :value="getPurchaseInvoiceHeaderDictValue(record, 'documentType')"
            dict-type="logistics_purchase_invoice_document_type"
          />
        </template>
        <template v-else-if="column.key === 'transactionEventType'">
          <TaktDictTag
            :value="getPurchaseInvoiceHeaderDictValue(record, 'transactionEventType')"
            dict-type="logistics_purchase_invoice_transaction_event_type"
          />
        </template>
        <template v-else-if="column.key === 'currencyCode'">
          <TaktDictTag
            :value="getPurchaseInvoiceHeaderDictValue(record, 'currencyCode')"
            dict-type="accounting_financial_currency_code"
          />
        </template>
        <template v-else-if="column.key === 'supplyingCountry'">
          <TaktDictTag
            :value="getPurchaseInvoiceHeaderDictValue(record, 'supplyingCountry')"
            dict-type="sys_country_code"
          />
        </template>
      </template>
      <template #detail>
        <PurchaseInvoiceLinePanel
          ref="purchaseInvoiceLinePanelRef"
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
      <PurchaseInvoiceHeaderForm
        :key="formData?.purchaseInvoiceHeaderId ?? 'create'"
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
      :storage-key="'takt-query-fields-logistics-procurement-purchase-invoice'"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('purchaseInvoiceCode')">
      <a-form-item :label="pi.queryLabel('purchaseInvoiceCode')">
        <a-input
          v-model:value="advancedQueryForm.purchaseInvoiceCode"
          :placeholder="pi.queryPh('purchaseInvoiceCode', 'required')"
          show-count
          :maxlength="10"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('fiscalYear')">
      <a-form-item :label="pi.queryLabel('fiscalYear')">
        <a-input
          v-model:value="advancedQueryForm.fiscalYear"
          :placeholder="pi.queryPh('fiscalYear', 'required')"
          show-count
          :maxlength="4"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('documentType')">
      <a-form-item :label="pi.queryLabel('documentType')">
        <TaktSelect
          v-model:value="advancedQueryForm.documentType"
          dict-type="logistics_purchase_invoice_document_type"
          :placeholder="pi.queryPh('documentType', 'select')"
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
      <div v-show="isFieldVisible('transactionEventType')">
      <a-form-item :label="pi.queryLabel('transactionEventType')">
        <TaktSelect
          v-model:value="advancedQueryForm.transactionEventType"
          dict-type="logistics_purchase_invoice_transaction_event_type"
          :placeholder="pi.queryPh('transactionEventType', 'select')"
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
          :maxlength="16"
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
      <div v-show="isFieldVisible('currencyCode')">
      <a-form-item :label="pi.queryLabel('currencyCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.currencyCode"
          dict-type="accounting_financial_currency_code"
          :placeholder="pi.queryPh('currencyCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('exchangeRate')">
      <a-form-item :label="pi.queryLabel('exchangeRate')">
        <a-input-number
          v-model:value="advancedQueryForm.exchangeRate"
          :placeholder="pi.queryPh('exchangeRate', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('grossAmount')">
      <a-form-item :label="pi.queryLabel('grossAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.grossAmount"
          :placeholder="pi.queryPh('grossAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('vatAmount')">
      <a-form-item :label="pi.queryLabel('vatAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.vatAmount"
          :placeholder="pi.queryPh('vatAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('taxJurisdictionCode')">
      <a-form-item :label="pi.queryLabel('taxJurisdictionCode')">
        <a-input
          v-model:value="advancedQueryForm.taxJurisdictionCode"
          :placeholder="pi.queryPh('taxJurisdictionCode', 'required')"
          show-count
          :maxlength="15"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('cashDiscountDays1')">
      <a-form-item :label="pi.queryLabel('cashDiscountDays1')">
        <a-input-number
          v-model:value="advancedQueryForm.cashDiscountDays1"
          :placeholder="pi.queryPh('cashDiscountDays1', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('invoiceFlag')">
      <a-form-item :label="pi.queryLabel('invoiceFlag')">
        <a-input
          v-model:value="advancedQueryForm.invoiceFlag"
          :placeholder="pi.queryPh('invoiceFlag', 'required')"
          show-count
          :maxlength="1"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('headerText')">
      <a-form-item :label="pi.queryLabel('headerText')">
        <a-input
          v-model:value="advancedQueryForm.headerText"
          :placeholder="pi.queryPh('headerText', 'required')"
          show-count
          :maxlength="25"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('reversalDocumentCode')">
      <a-form-item :label="pi.queryLabel('reversalDocumentCode')">
        <a-input
          v-model:value="advancedQueryForm.reversalDocumentCode"
          :placeholder="pi.queryPh('reversalDocumentCode', 'required')"
          show-count
          :maxlength="10"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('reversalFiscalYear')">
      <a-form-item :label="pi.queryLabel('reversalFiscalYear')">
        <a-input
          v-model:value="advancedQueryForm.reversalFiscalYear"
          :placeholder="pi.queryPh('reversalFiscalYear', 'required')"
          show-count
          :maxlength="4"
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
      <div v-show="isFieldVisible('supplyingCountry')">
      <a-form-item :label="pi.queryLabel('supplyingCountry')">
        <TaktSelect
          v-model:value="advancedQueryForm.supplyingCountry"
          dict-type="sys_country_code"
          :placeholder="pi.queryPh('supplyingCountry', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('taxExchangeRate')">
      <a-form-item :label="pi.queryLabel('taxExchangeRate')">
        <a-input-number
          v-model:value="advancedQueryForm.taxExchangeRate"
          :placeholder="pi.queryPh('taxExchangeRate', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('baselineDateStart')">
      <a-form-item :label="pi.queryLabel('baselineDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.baselineDateStart"
          :placeholder="pi.queryPh('baselineDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('baselineDateEnd')">
      <a-form-item :label="pi.queryLabel('baselineDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.baselineDateEnd"
          :placeholder="pi.queryPh('baselineDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('exchangeRateDateStart')">
      <a-form-item :label="pi.queryLabel('exchangeRateDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.exchangeRateDateStart"
          :placeholder="pi.queryPh('exchangeRateDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('exchangeRateDateEnd')">
      <a-form-item :label="pi.queryLabel('exchangeRateDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.exchangeRateDateEnd"
          :placeholder="pi.queryPh('exchangeRateDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('transactionCode')">
      <a-form-item :label="pi.queryLabel('transactionCode')">
        <a-input
          v-model:value="advancedQueryForm.transactionCode"
          :placeholder="pi.queryPh('transactionCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('postedBy')">
      <a-form-item :label="pi.queryLabel('postedBy')">
        <a-input
          v-model:value="advancedQueryForm.postedBy"
          :placeholder="pi.queryPh('postedBy', 'required')"
          show-count
          :maxlength="6"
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

    <TaktModal
      v-model:open="threeWayMatchVisible"
      :title="t('logistics.procurement.purchase-invoice.page.threeWayMatchTitle')"
      :footer="null"
      :width="960"
    >
      <p class="mb-2">
        {{ t('logistics.procurement.purchase-invoice.page.threeWayMatchStatus') }}:
        {{ threeWayMatchResult?.matchStatus }}
      </p>
      <a-table
        size="small"
        :pagination="false"
        :columns="threeWayMatchColumns"
        :data-source="threeWayMatchResult?.lines ?? []"
        row-key="lineNumber"
      />
    </TaktModal>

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
        :entity-i18n-key="PURCHASEINVOICEHEADER_SELF_I18N_KEY"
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
      :id-column-key="'purchaseInvoiceHeaderId'"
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
 * Takt采购发票主表实体管理页 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/procurement/purchase-invoice
 */
import { message, Modal } from 'ant-design-vue'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readRecordField, readRecordId, readRecordIdList, readTemplateBlob, readExportDownload } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { useListPeriodQuery } from '@/composables/useListPeriodQuery'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import PurchaseInvoiceHeaderForm from './components/PurchaseInvoiceHeaderForm.vue'
import PurchaseInvoiceLinePanel from './components/PurchaseInvoiceLinePanel.vue'
import { providePurchaseInvoiceHeaderMasterContext, type PurchaseInvoiceHeaderRowRecord } from './composables/usePurchaseInvoiceHeaderMasterContext'
import { getPurchaseInvoiceHeaderList, getPurchaseInvoiceHeaderById, createPurchaseInvoiceHeader, updatePurchaseInvoiceHeader, deletePurchaseInvoiceHeaderById, deletePurchaseInvoiceHeaderBatch, getPurchaseInvoiceHeaderTemplate, importPurchaseInvoiceHeader, exportPurchaseInvoiceHeader } from '@/api/logistics/procurement/purchaseInvoiceHeader.api'
import { getPurchaseInvoiceLineList } from '@/api/logistics/procurement/purchaseInvoiceLine.api'
import {
  matchThreeWay,
  createPayableFromPurchaseInvoice,
  type ThreeWayMatchResult,
} from '@/api/logistics/procurement/procurementChain.api'
import type { PurchaseInvoiceHeader, PurchaseInvoiceHeaderQuery } from '@/types/logistics/procurement/purchaseInvoiceHeader.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { taktExcelEntityNames, taktHeaderLineWorkbookNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'

import {
  usePurchaseInvoiceHeaderI18n,
  PURCHASEINVOICEHEADER_LIST_FIELDS,
  PURCHASEINVOICEHEADER_QUERY_STRING_FIELDS,
  PURCHASEINVOICEHEADER_QUERY_FIELDS,
  PURCHASEINVOICEHEADER_SELF_I18N_KEY,
} from './composables/usePurchaseInvoiceI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = usePurchaseInvoiceHeaderI18n()

/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktPurchaseInvoiceHeader')
/** 主子表工作簿：文件名去掉 Header；模板主表 sheet 带 Tpl */
const workbookNames = taktHeaderLineWorkbookNames('TaktPurchaseInvoiceHeader')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<PurchaseInvoiceHeader[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<PurchaseInvoiceHeaderRowRecord | null>(null)
/** 表格多选行 */
const selecmedRows = ref<PurchaseInvoiceHeaderRowRecord[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])
/** 三单匹配 loading */
const threeWayMatchLoading = ref(false)
/** 三单匹配弹窗 */
const threeWayMatchVisible = ref(false)
/** 三单匹配结果 */
const threeWayMatchResult = ref<ThreeWayMatchResult | null>(null)
/** 生成应付 loading */
const createPayableLoading = ref(false)
/** 三单匹配表格列 */
const threeWayMatchColumns = computed(() => [
  { title: t('logistics.procurement.purchase-invoice.page.colLine'), dataIndex: 'lineNumber', key: 'lineNumber', width: 72 },
  { title: t('logistics.procurement.purchase-invoice.page.colMaterial'), dataIndex: 'materialCode', key: 'materialCode', width: 120 },
  { title: t('logistics.procurement.purchase-invoice.page.colPoQty'), dataIndex: 'poQuantity', key: 'poQuantity', width: 100 },
  { title: t('logistics.procurement.purchase-invoice.page.colGrQty'), dataIndex: 'goodsReceiptQuantity', key: 'goodsReceiptQuantity', width: 100 },
  { title: t('logistics.procurement.purchase-invoice.page.colInvQty'), dataIndex: 'invoiceQuantity', key: 'invoiceQuantity', width: 100 },
  { title: t('logistics.procurement.purchase-invoice.page.colPoAmt'), dataIndex: 'poAmount', key: 'poAmount', width: 100 },
  { title: t('logistics.procurement.purchase-invoice.page.colInvAmt'), dataIndex: 'invoiceAmount', key: 'invoiceAmount', width: 100 },
  { title: t('logistics.procurement.purchase-invoice.page.colQtyVar'), dataIndex: 'qtyVariance', key: 'qtyVariance', width: 90 },
  { title: t('logistics.procurement.purchase-invoice.page.colAmtVar'), dataIndex: 'amountVariance', key: 'amountVariance', width: 90 },
  { title: t('logistics.procurement.purchase-invoice.page.colStatus'), dataIndex: 'lineMatchStatus', key: 'lineMatchStatus', width: 110 },
])

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<PurchaseInvoiceHeader> | null>(null)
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
  for (const key of PURCHASEINVOICEHEADER_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.exchangeRate !== undefined && form.exchangeRate !== null) {
    return true
  }
  if (form.grossAmount !== undefined && form.grossAmount !== null) {
    return true
  }
  if (form.vatAmount !== undefined && form.vatAmount !== null) {
    return true
  }
  if (form.cashDiscountDays1 !== undefined && form.cashDiscountDays1 !== null) {
    return true
  }
  if (form.taxExchangeRate !== undefined && form.taxExchangeRate !== null) {
    return true
  }
  return false
}

/**
 * 创建空的高级查询表单（无默认填充；无参时列表保持空）
 * @returns {Record<string, unknown>} 高级查询初始模型
 */
function createEmptyAdvancedQueryForm() {
  const form = Object.fromEntries(PURCHASEINVOICEHEADER_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof PURCHASEINVOICEHEADER_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    exchangeRate: undefined as number | undefined,
    grossAmount: undefined as number | undefined,
    vatAmount: undefined as number | undefined,
    cashDiscountDays1: undefined as number | undefined,
    taxExchangeRate: undefined as number | undefined,  }
}
/** 高级查询表单模型 */
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() =>
  PURCHASEINVOICEHEADER_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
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
const entityIdName = 'purchaseInvoiceHeaderId'
/** 工具栏「编辑」是否禁用（须恰好选中一行） */
const updateDisabled = computed(() => selecmedRows.value.length !== 1)
/** 工具栏「删除」是否禁用（未选中任何行） */
const deleteDisabled = computed(() => selecmedRows.value.length === 0)

/** 查询栏期间（默认当前月；baselineDate） */
const {
  range: listPeriodRange,
  limit: listPeriodLimit,
  reset: resetListPeriod,
  hasPeriod: hasListPeriod,
  applyDateRange: applyListPeriodDate,
} = useListPeriodQuery()

/** 将查询栏期间写入 baselineDateStart / baselineDateEnd */
function applyListPeriod(query: object): void {
  applyListPeriodDate(query, 'baselineDateStart', 'baselineDateEnd')
}

/** Pinia：字典缓存（列表/查询 dict-type 渲染前预热） */
const dictLineStore = useDictLineStore()
/** 主表选中行上下文（右侧明细面板读取） */
const { selecmedMasterRow } = providePurchaseInvoiceHeaderMasterContext(listPeriodRange)
const purchaseInvoiceLinePanelRef = ref<InstanceType<typeof PurchaseInvoiceLinePanel> | null>(null)

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400；无参不补默认）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {PurchaseInvoiceHeaderQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<PurchaseInvoiceHeaderQuery>): PurchaseInvoiceHeaderQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: PurchaseInvoiceHeaderQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof PurchaseInvoiceHeaderQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of PURCHASEINVOICEHEADER_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.exchangeRate !== undefined && form.exchangeRate !== null) {
    query.exchangeRate = form.exchangeRate
  }
  if (form.grossAmount !== undefined && form.grossAmount !== null) {
    query.grossAmount = form.grossAmount
  }
  if (form.vatAmount !== undefined && form.vatAmount !== null) {
    query.vatAmount = form.vatAmount
  }
  if (form.cashDiscountDays1 !== undefined && form.cashDiscountDays1 !== null) {
    query.cashDiscountDays1 = form.cashDiscountDays1
  }
  if (form.taxExchangeRate !== undefined && form.taxExchangeRate !== null) {
    query.taxExchangeRate = form.taxExchangeRate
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
function syncMasterSelection(record: PurchaseInvoiceHeaderRowRecord | null) {
  selecmedMasterRow.value = record
  selecmedMasterKey.value = record ? getPurchaseInvoiceHeaderId(record) : ''
}

/**
 * 左右主子表：主表行选中
 * @param record 主表行
 */
function handleMasterSelect(record: Record<string, unknown>) {
  const row = adaptGeneratedRecord<PurchaseInvoiceHeaderRowRecord>(record)
  const key = getPurchaseInvoiceHeaderId(row)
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
async function loadPurchaseInvoiceHeaderDetail(record: PurchaseInvoiceHeaderRowRecord): Promise<PurchaseInvoiceHeader | null> {
  const id = getPurchaseInvoiceHeaderId(record)
  if (!id) {
    return null
  }
  try {
    const detail = await getPurchaseInvoiceHeaderById(id)
    const index = dataSource.value.findIndex((row) => getPurchaseInvoiceHeaderId(row) === id)
    if (index !== -1) {
      dataSource.value[index] = { ...dataSource.value[index], ...detail } as PurchaseInvoiceHeader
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
    dataIndex: 'purchaseInvoiceHeaderId',
    key: 'purchaseInvoiceHeaderId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'purchaseInvoiceHeaderId') ?? ''
  },
  {
    title: pi.label('purchaseInvoiceCode'),
    dataIndex: 'purchaseInvoiceCode',
    key: 'purchaseInvoiceCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'purchaseInvoiceCode') ?? ''
  },
  {
    title: pi.label('fiscalYear'),
    dataIndex: 'fiscalYear',
    key: 'fiscalYear',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'fiscalYear') ?? ''
  },
  {
    title: pi.label('documentType'),
    dataIndex: 'documentType',
    key: 'documentType',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('documentDate'),
    dataIndex: 'documentDate',
    key: 'documentDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'documentDate') ?? ''
  },
  {
    title: pi.label('postingDate'),
    dataIndex: 'postingDate',
    key: 'postingDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'postingDate') ?? ''
  },
  {
    title: pi.label('transactionEventType'),
    dataIndex: 'transactionEventType',
    key: 'transactionEventType',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('referenceCode'),
    dataIndex: 'referenceCode',
    key: 'referenceCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'referenceCode') ?? ''
  },
  {
    title: pi.label('supplierCode'),
    dataIndex: 'supplierCode',
    key: 'supplierCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'supplierCode') ?? ''
  },
  {
    title: pi.label('currencyCode'),
    dataIndex: 'currencyCode',
    key: 'currencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('exchangeRate'),
    dataIndex: 'exchangeRate',
    key: 'exchangeRate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'exchangeRate') ?? ''
  },
  {
    title: pi.label('grossAmount'),
    dataIndex: 'grossAmount',
    key: 'grossAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'grossAmount') ?? ''
  },
  {
    title: pi.label('vatAmount'),
    dataIndex: 'vatAmount',
    key: 'vatAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'vatAmount') ?? ''
  },
  {
    title: pi.label('taxJurisdictionCode'),
    dataIndex: 'taxJurisdictionCode',
    key: 'taxJurisdictionCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'taxJurisdictionCode') ?? ''
  },
  {
    title: pi.label('cashDiscountDays1'),
    dataIndex: 'cashDiscountDays1',
    key: 'cashDiscountDays1',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'cashDiscountDays1') ?? ''
  },
  {
    title: pi.label('invoiceFlag'),
    dataIndex: 'invoiceFlag',
    key: 'invoiceFlag',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'invoiceFlag') ?? ''
  },
  {
    title: pi.label('headerText'),
    dataIndex: 'headerText',
    key: 'headerText',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'headerText') ?? ''
  },
  {
    title: pi.label('reversalDocumentCode'),
    dataIndex: 'reversalDocumentCode',
    key: 'reversalDocumentCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'reversalDocumentCode') ?? ''
  },
  {
    title: pi.label('reversalFiscalYear'),
    dataIndex: 'reversalFiscalYear',
    key: 'reversalFiscalYear',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'reversalFiscalYear') ?? ''
  },
  {
    title: pi.label('taxCode'),
    dataIndex: 'taxCode',
    key: 'taxCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'taxCode') ?? ''
  },
  {
    title: pi.label('supplyingCountry'),
    dataIndex: 'supplyingCountry',
    key: 'supplyingCountry',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('taxExchangeRate'),
    dataIndex: 'taxExchangeRate',
    key: 'taxExchangeRate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'taxExchangeRate') ?? ''
  },
  {
    title: pi.label('baselineDate'),
    dataIndex: 'baselineDate',
    key: 'baselineDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'baselineDate') ?? ''
  },
  {
    title: pi.label('exchangeRateDate'),
    dataIndex: 'exchangeRateDate',
    key: 'exchangeRateDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'exchangeRateDate') ?? ''
  },
  {
    title: pi.label('transactionCode'),
    dataIndex: 'transactionCode',
    key: 'transactionCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'transactionCode') ?? ''
  },
  {
    title: pi.label('postedBy'),
    dataIndex: 'postedBy',
    key: 'postedBy',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getPurchaseInvoiceHeaderField(record, 'postedBy') ?? ''
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:procurement:purchase:invoice:update',
        onClick: (record: PurchaseInvoiceHeaderRowRecord) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:procurement:purchase:invoice:delete',
        onClick: (record: PurchaseInvoiceHeaderRowRecord) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getPurchaseInvoiceHeaderId = (record: PurchaseInvoiceHeaderRowRecord): string => {
  return readRecordId(record, entityIdName)
}
/**
 * 读取行字段值
 * @param record 行数据
 * @param field 字段名
 */
const getPurchaseInvoiceHeaderField = (record: Record<string, unknown>, field: string): unknown => record?.[field]
/**
 * 供 TaktDictTag 等组件使用的标量字典值
 * @param record 行数据
 * @param field 字段名
 */
const getPurchaseInvoiceHeaderDictValue = (
  record: PurchaseInvoiceHeaderRowRecord,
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
  onChange: (keys: (string | number)[], rows: PurchaseInvoiceHeaderRowRecord[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
    if (rows.length === 1 && rows[0]) {
      syncMasterSelection(rows[0])
    } else if (rows.length === 0) {
      syncMasterSelection(null)
    }
  },
  onSelect: (record: PurchaseInvoiceHeaderRowRecord, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
      syncMasterSelection(record)
    } else if (selecmedRow.value && getPurchaseInvoiceHeaderId(selecmedRow.value) === getPurchaseInvoiceHeaderId(record)) {
      selecmedRow.value = null
      syncMasterSelection(null)
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: PurchaseInvoiceHeaderRowRecord[]) => {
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
    const res = await getPurchaseInvoiceHeaderList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[PurchaseInvoiceHeader] 加载数据失败', { error })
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
  purchaseInvoiceCode: '',
  fiscalYear: '',
  documentType: '',
  documentDateStart: '',
  documentDateEnd: '',
  postingDateStart: '',
  postingDateEnd: '',
  transactionEventType: '',
  referenceCode: '',
  supplierCode: '',
  currencyCode: '',
  exchangeRate: undefined as number | undefined,
  grossAmount: undefined as number | undefined,
  vatAmount: undefined as number | undefined,
  taxJurisdictionCode: '',
  cashDiscountDays1: undefined as number | undefined,
  invoiceFlag: '',
  headerText: '',
  reversalDocumentCode: '',
  reversalFiscalYear: '',
  taxCode: '',
  supplyingCountry: '',
  taxExchangeRate: undefined as number | undefined,
  baselineDateStart: '',
  baselineDateEnd: '',
  exchangeRateDateStart: '',
  exchangeRateDateEnd: '',
  transactionCode: '',
  postedBy: '',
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
async function handleEdit(record: PurchaseInvoiceHeaderRowRecord) {
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await loadPurchaseInvoiceHeaderDetail(record)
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
      await updatePurchaseInvoiceHeader(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createPurchaseInvoiceHeader(adaptGeneratedRecord(payload))
      message.success(t('common.feedback.created', { target: pi.self() }))
    }
    formVisible.value = false
    formData.value = null
  nextTick(() => formRef.value?.resetFields())
    if (selecmedMasterKey.value) {
  purchaseInvoiceLinePanelRef.value?.reload?.()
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
  const res = await getPurchaseInvoiceHeaderTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importPurchaseInvoiceHeader(file, sheetName)
  return normalizeImportResult(raw)
}

/** 导入完成回调：刷新列表；全部成功时延迟关闭对话框 */
function handleImportSuccess(result: TaktImportResult) {
  loadData()

      if (selecmedMasterKey.value) {
    purchaseInvoiceLinePanelRef.value?.reload?.()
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
    const exportMeta = await exportPurchaseInvoiceHeader(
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
    logger.error('[PurchaseInvoiceHeader] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: pi.self() })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: PurchaseInvoiceHeaderRowRecord) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: pi.self(), name: t('common.tip.this.target', { target: pi.self() }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deletePurchaseInvoiceHeaderById(id)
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
 * 解析发票关联的采购订单编码（行优先，其次抬头参照）
 * @param invoiceId 发票主键
 * @returns {Promise<string>} 采购订单编码
 */
async function resolvePurchaseOrderCodeForInvoice(invoiceId: string): Promise<string> {
  const lineResult = await getPurchaseInvoiceLineList({
    purchaseInvoiceHeaderId: invoiceId,
    pageIndex: 1,
    pageSize: 50,
  } as never)
  const lines = lineResult?.data ?? []
  const fromLine = lines.map((x) => x.purchaseOrderCode).find((x) => !!x?.trim())
  if (fromLine?.trim()) {
    return fromLine.trim()
  }
  const refCode = String(readRecordField(selecmedRow.value ?? {}, 'referenceCode') ?? '').trim()
  return refCode
}

/**
 * 三单匹配：打开只读结果 Modal
 */
async function handleThreeWayMatch() {
  if (selecmedRowKeys.value.length !== 1) {
    return
  }
  const invoiceId = String(selecmedRowKeys.value[0])
  threeWayMatchLoading.value = true
  try {
    const poCode = await resolvePurchaseOrderCodeForInvoice(invoiceId)
    if (!poCode) {
      message.warning(t('logistics.procurement.purchase-invoice.page.threeWayMatchNeedPo'))
      return
    }
    threeWayMatchResult.value = await matchThreeWay(poCode)
    threeWayMatchVisible.value = true
  } finally {
    threeWayMatchLoading.value = false
  }
}

/**
 * 发票生成应付凭证
 */
async function handleCreatePayable() {
  if (selecmedRowKeys.value.length !== 1) {
    return
  }
  const invoiceId = String(selecmedRowKeys.value[0])
  Modal.confirm({
    title: t('logistics.procurement.purchase-invoice.page.createPayableConfirmTitle'),
    content: t('logistics.procurement.purchase-invoice.page.createPayableConfirmContent'),
    okText: t('common.page.button.confirm'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      createPayableLoading.value = true
      try {
        await createPayableFromPurchaseInvoice(invoiceId)
        message.success(t('logistics.procurement.purchase-invoice.page.createPayableSuccess'))
        await loadData()
      } finally {
        createPayableLoading.value = false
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
      await deletePurchaseInvoiceHeaderBatch(ids)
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
  purchaseInvoiceCode: '',
  fiscalYear: '',
  documentType: '',
  documentDateStart: '',
  documentDateEnd: '',
  postingDateStart: '',
  postingDateEnd: '',
  transactionEventType: '',
  referenceCode: '',
  supplierCode: '',
  currencyCode: '',
  exchangeRate: undefined as number | undefined,
  grossAmount: undefined as number | undefined,
  vatAmount: undefined as number | undefined,
  taxJurisdictionCode: '',
  cashDiscountDays1: undefined as number | undefined,
  invoiceFlag: '',
  headerText: '',
  reversalDocumentCode: '',
  reversalFiscalYear: '',
  taxCode: '',
  supplyingCountry: '',
  taxExchangeRate: undefined as number | undefined,
  baselineDateStart: '',
  baselineDateEnd: '',
  exchangeRateDateStart: '',
  exchangeRateDateEnd: '',
  transactionCode: '',
  postedBy: '',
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
