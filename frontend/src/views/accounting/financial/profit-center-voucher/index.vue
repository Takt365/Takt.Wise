<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/profit-center-voucher -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：利润中心凭证 一行对应一个工厂、一张凭证的一个序号管理页面，含查询、增删改，由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="p-4">
    <!-- 查询栏 -->
    <TaktQueryBar
      v-model="queryKeyword"
      :placeholder="searchPlaceholder"
      :loading="loading"
      @search="handleSearch"
      @reset="handleReset"
    >
      <template #leading>
        <a-range-picker
          picker="month"
          format="YYYY-MM"
          value-format="YYYY-MM"
          :placeholder="[t('common.page.form.periodRange'), t('common.page.form.periodRange')]"
          v-model:value="listPeriodRange"
          :disabled-date="listPeriodLimit.disabledDate"
          @calendar-change="listPeriodLimit.onCalendarChange"
          @open-change="listPeriodLimit.onOpenChange"
        />
      </template>
    </TaktQueryBar>

    <!-- 工具栏 -->
    <TaktToolsBar
      create-permission="accounting:financial:profit:center:voucher:create"
      update-permission="accounting:financial:profit:center:voucher:update"
      delete-permission="accounting:financial:profit:center:voucher:delete"
      import-permission="accounting:financial:profit:center:voucher:import"
      export-permission="accounting:financial:profit:center:voucher:export"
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
    />

    <!-- 表格 -->
    <TaktSingleTable
      entity-scope="company"
      :columns="columns"
      :visible-column-keys="visibleColumnKeys"
      :id-column-key="'profitCenterVoucherId'"
      table-mode="single"
      :data-source="dataSource"
      :loading="loading"
      :stripe="true"
      :virtual="true"
      :row-key="getProfitCenterVoucherId"
      :row-selection="rowSelection"
      :custom-row="onClickRow"

      @change="handleTableChange"
      @resize-column="handleResizeColumn"
    >
      <!-- 字典/开关列渲染 -->
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'baseUnit'">
          <TaktDictTag
            :value="getProfitCenterVoucherDictValue(record, 'baseUnit')"
            dict-type="logistics_materials_unit_of_measure_code"
          />
        </template>
        <template v-else-if="column.key === 'transactionCurrencyCode'">
          <TaktDictTag
            :value="getProfitCenterVoucherDictValue(record, 'transactionCurrencyCode')"
            dict-type="accounting_financial_currency_code"
          />
        </template>
        <template v-else-if="column.key === 'debitCreditIndicator'">
          <TaktDictTag
            :value="getProfitCenterVoucherDictValue(record, 'debitCreditIndicator')"
            dict-type="logistics_accounting_debit_credit"
          />
        </template>
        <template v-else-if="column.key === 'profitCenterVoucherType'">
          <TaktDictTag
            :value="getProfitCenterVoucherDictValue(record, 'profitCenterVoucherType')"
            dict-type="logistics_accounting_document_type"
          />
        </template>
        <template v-else-if="column.key === 'prodOrderType'">
          <TaktDictTag
            :value="getProfitCenterVoucherDictValue(record, 'prodOrderType')"
            dict-type="logistics_manufacturing_prod_order_type"
          />
        </template>
        <template v-else-if="column.key === 'materialType'">
          <TaktDictTag
            :value="getProfitCenterVoucherDictValue(record, 'materialType')"
            dict-type="logistics_materials_material_type"
          />
        </template>
        <template v-else-if="column.key === 'movementType'">
          <TaktDictTag
            :value="getProfitCenterVoucherDictValue(record, 'movementType')"
            dict-type="logistics_materials_movement_type"
          />
        </template>
      </template>

    </TaktSingleTable>

    <!-- 分页（服务端分页，外置 TaktPagination） -->
    <TaktPagination
      v-model:current="currentPage"
      v-model:page-size="pageSize"
      :total="total"
      @change="handlePaginationChange"
      @show-size-change="handlePaginationSizeChange"
    />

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
      <ProfitCenterVoucherForm
        :key="formData?.profitCenterVoucherId ?? 'create'"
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
      :storage-key="'takt-query-fields-accounting-financial-profit-center-voucher'"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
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
      <div v-show="isFieldVisible('profitCenterVoucherCode')">
      <a-form-item :label="pi.queryLabel('profitCenterVoucherCode')">
        <a-input
          v-model:value="advancedQueryForm.profitCenterVoucherCode"
          :placeholder="pi.queryPh('profitCenterVoucherCode', 'required')"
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
      <div v-show="isFieldVisible('customerName1')">
      <a-form-item :label="pi.queryLabel('customerName1')">
        <a-input
          v-model:value="advancedQueryForm.customerName1"
          :placeholder="pi.queryPh('customerName1', 'required')"
          show-count
          :maxlength="140"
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
      <div v-show="isFieldVisible('supplierName1')">
      <a-form-item :label="pi.queryLabel('supplierName1')">
        <a-input
          v-model:value="advancedQueryForm.supplierName1"
          :placeholder="pi.queryPh('supplierName1', 'required')"
          show-count
          :maxlength="140"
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
      <div v-show="isFieldVisible('profitCenterName')">
      <a-form-item :label="pi.queryLabel('profitCenterName')">
        <a-input
          v-model:value="advancedQueryForm.profitCenterName"
          :placeholder="pi.queryPh('profitCenterName', 'required')"
          show-count
          :maxlength="100"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('modelCode')">
      <a-form-item :label="pi.queryLabel('modelCode')">
        <a-input
          v-model:value="advancedQueryForm.modelCode"
          :placeholder="pi.queryPh('modelCode', 'required')"
          show-count
          :maxlength="40"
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
      <div v-show="isFieldVisible('transactionQuantity')">
      <a-form-item :label="pi.queryLabel('transactionQuantity')">
        <a-input-number
          v-model:value="advancedQueryForm.transactionQuantity"
          :placeholder="pi.queryPh('transactionQuantity', 'required')"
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
      <div v-show="isFieldVisible('transactionCurrencyCode')">
      <a-form-item :label="pi.queryLabel('transactionCurrencyCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.transactionCurrencyCode"
          dict-type="accounting_financial_currency_code"
          :placeholder="pi.queryPh('transactionCurrencyCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('transactionAmount')">
      <a-form-item :label="pi.queryLabel('transactionAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.transactionAmount"
          :placeholder="pi.queryPh('transactionAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('referenceVoucherCode')">
      <a-form-item :label="pi.queryLabel('referenceVoucherCode')">
        <a-input
          v-model:value="advancedQueryForm.referenceVoucherCode"
          :placeholder="pi.queryPh('referenceVoucherCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('referenceLineNumber')">
      <a-form-item :label="pi.queryLabel('referenceLineNumber')">
        <a-input-number
          v-model:value="advancedQueryForm.referenceLineNumber"
          :placeholder="pi.queryPh('referenceLineNumber', 'required')"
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
      <div v-show="isFieldVisible('profitCenterVoucherType')">
      <a-form-item :label="pi.queryLabel('profitCenterVoucherType')">
        <TaktSelect
          v-model:value="advancedQueryForm.profitCenterVoucherType"
          dict-type="logistics_accounting_document_type"
          :placeholder="pi.queryPh('profitCenterVoucherType', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('profitCenterVoucherName')">
      <a-form-item :label="pi.queryLabel('profitCenterVoucherName')">
        <a-input
          v-model:value="advancedQueryForm.profitCenterVoucherName"
          :placeholder="pi.queryPh('profitCenterVoucherName', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('prodOrderType')">
      <a-form-item :label="pi.queryLabel('prodOrderType')">
        <TaktSelect
          v-model:value="advancedQueryForm.prodOrderType"
          dict-type="logistics_manufacturing_prod_order_type"
          :placeholder="pi.queryPh('prodOrderType', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('prodOrderCode')">
      <a-form-item :label="pi.queryLabel('prodOrderCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.prodOrderCode"
          api-url="TaktProductionOrders/options"
          :placeholder="pi.queryPh('prodOrderCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('materialType')">
      <a-form-item :label="pi.queryLabel('materialType')">
        <TaktSelect
          v-model:value="advancedQueryForm.materialType"
          dict-type="logistics_materials_material_type"
          :placeholder="pi.queryPh('materialType', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('movementType')">
      <a-form-item :label="pi.queryLabel('movementType')">
        <TaktSelect
          v-model:value="advancedQueryForm.movementType"
          dict-type="logistics_materials_movement_type"
          :placeholder="pi.queryPh('movementType', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchaseOrderCode')">
      <a-form-item :label="pi.queryLabel('purchaseOrderCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.purchaseOrderCode"
          api-url="TaktPurchaseOrderHeaders/options"
          :placeholder="pi.queryPh('purchaseOrderCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchaseOrderLineNumber')">
      <a-form-item :label="pi.queryLabel('purchaseOrderLineNumber')">
        <a-input-number
          v-model:value="advancedQueryForm.purchaseOrderLineNumber"
          :placeholder="pi.queryPh('purchaseOrderLineNumber', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('salesOrderCode')">
      <a-form-item :label="pi.queryLabel('salesOrderCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.salesOrderCode"
          api-url="TaktSalesOrderHeaders/options"
          :placeholder="pi.queryPh('salesOrderCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('salesOrderLineNumber')">
      <a-form-item :label="pi.queryLabel('salesOrderLineNumber')">
        <a-input-number
          v-model:value="advancedQueryForm.salesOrderLineNumber"
          :placeholder="pi.queryPh('salesOrderLineNumber', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('postedBy')">
      <a-form-item :label="pi.queryLabel('postedBy')">
        <a-input
          v-model:value="advancedQueryForm.postedBy"
          :placeholder="pi.queryPh('postedBy', 'required')"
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
        :entity-i18n-key="PROFITCENTERVOUCHER_SELF_I18N_KEY"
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
    <!-- 列设置抽屉 -->
    <TaktColumnDrawer
      v-model:open="columnSettingVisible"
      :columns="columns"
      :checked-keys="visibleColumnKeys"
      :id-column-key="'profitCenterVoucherId'"
      :action-column-key="'action'"
      entity-scope="company"
      table-mode="single"
      @update:checked-keys="handleColumnKeysChange"
      @reset="handleColumnSettingReset"
    />
  </div>
</template>

<script setup lang="ts">
/**
 * 利润中心凭证 一行对应一个工厂、一张凭证的一个序号管理页 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/accounting/financial/profit-center-voucher
 */
import { message, Modal } from 'ant-design-vue'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { useListPeriodQuery } from '@/composables/useListPeriodQuery'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import ProfitCenterVoucherForm from './components/ProfitCenterVoucherForm.vue'
import { getProfitCenterVoucherList, getProfitCenterVoucherById, createProfitCenterVoucher, updateProfitCenterVoucher, deleteProfitCenterVoucherById, deleteProfitCenterVoucherBatch, getProfitCenterVoucherTemplate, importProfitCenterVoucher, exportProfitCenterVoucher } from '@/api/accounting/financial/profitCenterVoucher.api'
import type { ProfitCenterVoucher, ProfitCenterVoucherQuery } from '@/types/accounting/financial/profitCenterVoucher.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { taktExcelEntityNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import { readRecordId, readErrorMessage, readRecordField, copyUnknownRecord, adaptGeneratedRecord, readRecordIdList, readExportDownload, readTemplateBlob } from '@/utils/taktExternalNormalize'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'

import {
  useProfitCenterVoucherI18n,
  PROFITCENTERVOUCHER_LIST_FIELDS,
  PROFITCENTERVOUCHER_QUERY_STRING_FIELDS,
  PROFITCENTERVOUCHER_QUERY_FIELDS,
  PROFITCENTERVOUCHER_SELF_I18N_KEY,
} from './composables/useProfitCenterVoucherI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = useProfitCenterVoucherI18n()
/** 表格行类型（TaktSingleTable slot record 与 dataSource 行兼容） */
type ProfitCenterVoucherRowRecord = ProfitCenterVoucher | Record<string, unknown>
/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktProfitCenterVoucher')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<ProfitCenterVoucher[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<ProfitCenterVoucherRowRecord | null>(null)
/** 表格多选行 */
const selecmedRows = ref<ProfitCenterVoucherRowRecord[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<ProfitCenterVoucher> | null>(null)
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
  for (const key of PROFITCENTERVOUCHER_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    return true
  }
  if (form.transactionQuantity !== undefined && form.transactionQuantity !== null) {
    return true
  }
  if (form.transactionAmount !== undefined && form.transactionAmount !== null) {
    return true
  }
  if (form.referenceLineNumber !== undefined && form.referenceLineNumber !== null) {
    return true
  }
  if (form.purchaseOrderLineNumber !== undefined && form.purchaseOrderLineNumber !== null) {
    return true
  }
  if (form.salesOrderLineNumber !== undefined && form.salesOrderLineNumber !== null) {
    return true
  }
  return false
}

/**
 * 创建空的高级查询表单（无默认填充；无参时列表保持空）
 * @returns {Record<string, unknown>} 高级查询初始模型
 */
function createEmptyAdvancedQueryForm() {
  const form = Object.fromEntries(PROFITCENTERVOUCHER_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof PROFITCENTERVOUCHER_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    lineNumber: undefined as number | undefined,
    transactionQuantity: undefined as number | undefined,
    transactionAmount: undefined as number | undefined,
    referenceLineNumber: undefined as number | undefined,
    purchaseOrderLineNumber: undefined as number | undefined,
    salesOrderLineNumber: undefined as number | undefined,  }
}
/** 高级查询表单模型 */
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() =>
  PROFITCENTERVOUCHER_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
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
const entityIdName = 'profitCenterVoucherId'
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


/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400；无参不补默认）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {ProfitCenterVoucherQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<ProfitCenterVoucherQuery>): ProfitCenterVoucherQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: ProfitCenterVoucherQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof ProfitCenterVoucherQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of PROFITCENTERVOUCHER_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.lineNumber !== undefined && form.lineNumber !== null) {
    query.lineNumber = form.lineNumber
  }
  if (form.transactionQuantity !== undefined && form.transactionQuantity !== null) {
    query.transactionQuantity = form.transactionQuantity
  }
  if (form.transactionAmount !== undefined && form.transactionAmount !== null) {
    query.transactionAmount = form.transactionAmount
  }
  if (form.referenceLineNumber !== undefined && form.referenceLineNumber !== null) {
    query.referenceLineNumber = form.referenceLineNumber
  }
  if (form.purchaseOrderLineNumber !== undefined && form.purchaseOrderLineNumber !== null) {
    query.purchaseOrderLineNumber = form.purchaseOrderLineNumber
  }
  if (form.salesOrderLineNumber !== undefined && form.salesOrderLineNumber !== null) {
    query.salesOrderLineNumber = form.salesOrderLineNumber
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


/**
 * 构建列表标准文本列
 * @param key 列 key / dataIndex
 * @param title 列标题
 * @param options 宽度与固定列
 */
function buildProfitCenterVoucherListColumn(
  key: string,
  title: string,
  options?: { width?: number; fixed?: 'left' },
) {
  return {
    title,
    dataIndex: key,
    key,
    width: options?.width ?? 120,
    resizable: true,
    ellipsis: true,
    ...(options?.fixed ? { fixed: options.fixed } : {}),
  }
}

/** 表格列定义（i18n 随 locale 变化） */
const columns = computed<TableColumnsType>(() => [
  buildProfitCenterVoucherListColumn('profitCenterVoucherId', t('common.page.entity.id'), { width: 80, fixed: 'left' }),
  ...PROFITCENTERVOUCHER_LIST_FIELDS.map((key) => buildProfitCenterVoucherListColumn(key, pi.label(key))),
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'accounting:financial:profit:center:voucher:update',
        onClick: (record: ProfitCenterVoucherRowRecord) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'accounting:financial:profit:center:voucher:delete',
        onClick: (record: ProfitCenterVoucherRowRecord) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getProfitCenterVoucherId = (record: ProfitCenterVoucherRowRecord): string => readRecordId(record, entityIdName)
/**
 * 供 TaktDictTag 等组件使用的标量字典值
 * @param record 行数据
 * @param field 字段名
 */
const getProfitCenterVoucherDictValue = (
  record: ProfitCenterVoucherRowRecord,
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
  onChange: (keys: (string | number)[], rows: ProfitCenterVoucherRowRecord[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: ProfitCenterVoucherRowRecord, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (selecmedRow.value && getProfitCenterVoucherId(selecmedRow.value) === getProfitCenterVoucherId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: ProfitCenterVoucherRowRecord[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  }
}))

/** 行点击切换选中（与 rowSelection 联动） */
const onClickRow = (record: ProfitCenterVoucherRowRecord) => ({
  onClick: () => {
    const key = getProfitCenterVoucherId(record)
    const index = selecmedRowKeys.value.indexOf(key)
    if (index > -1) {
      selecmedRowKeys.value.splice(index, 1)
    } else {
      selecmedRowKeys.value.push(key)
    }
    selecmedRows.value = dataSource.value.filter((item) => selecmedRowKeys.value.includes(getProfitCenterVoucherId(item)))
    selecmedRow.value = selecmedRowKeys.value.length === 1 ? (selecmedRows.value[0] ?? null) : null
    if (rowSelection.value.onChange) {
      rowSelection.value.onChange(selecmedRowKeys.value, selecmedRows.value)
    }
  }
})

/** 加载分页列表 */
async function loadData() {
  loading.value = true
  try {
    if (!hasAnyListQueryFilter()) {
      dataSource.value = []
      total.value = 0
      return
    }
    const res = await getProfitCenterVoucherList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[ProfitCenterVoucher] 加载数据失败', { error })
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
  advancedQueryForm.value = createEmptyAdvancedQueryForm()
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
/** 打开编辑弹窗（拉取详情，避免列表列裁剪字段） */
async function handleEdit(record: ProfitCenterVoucherRowRecord) {
  const id = getProfitCenterVoucherId(record)
  if (!id) {
    return
  }
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await getProfitCenterVoucherById(id)
    formData.value = detail ?? ({ ...record } as Partial<ProfitCenterVoucher>)
    formVisible.value = true
  } catch (error: unknown) {
    message.error(t('common.feedback.load.data.failed'))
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
      await updateProfitCenterVoucher(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createProfitCenterVoucher(adaptGeneratedRecord(payload))
      message.success(t('common.feedback.created', { target: pi.self() }))
    }
    formVisible.value = false
    formData.value = null
  nextTick(() => formRef.value?.resetFields())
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
  const res = await getProfitCenterVoucherTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importProfitCenterVoucher(file, sheetName)
  return normalizeImportResult(raw)
}

/** 导入完成回调：刷新列表；全部成功时延迟关闭对话框 */
function handleImportSuccess(result: TaktImportResult) {
  loadData()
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
    const exportMeta = await exportProfitCenterVoucher(
      buildListQuery({ pageIndex: 1, pageSize: 100000 }),
      excelNames.sheet,
      excelNames.fileBase
    )
    const ts = new Date()
    const pad = (n: number, w = 2) => String(n).padStart(w, '0')
    const fallbackBase = `${excelNames.fileBase}_${ts.getFullYear()}${pad(ts.getMonth() + 1)}${pad(ts.getDate())}${pad(ts.getHours())}${pad(ts.getMinutes())}${pad(ts.getSeconds())}`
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
    logger.error('[ProfitCenterVoucher] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: pi.self() })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: ProfitCenterVoucherRowRecord) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: pi.self(), name: t('common.tip.this.target', { target: pi.self() }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deleteProfitCenterVoucherById(id)
      message.success(t('common.feedback.deleted', { target: pi.self() }))
      loadData()
    }
  })
}
/** 批量删除选中行 */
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
      if (ids.length === 0) return
      await deleteProfitCenterVoucherBatch(ids)
      message.success(t('common.feedback.deleted', { target: pi.self() }))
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
  advancedQueryForm.value = createEmptyAdvancedQueryForm()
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
/** 分页页码变更 */
function handlePaginationChange(page: number, size: number) {
  currentPage.value = page
  pageSize.value = size
  loadData()
}

/** 分页每页条数变更（重置到第 1 页） */
function handlePaginationSizeChange(_current: number, size: number) {
  currentPage.value = getTaktDefaultPageIndex()
  pageSize.value = size
  loadData()
}
</script>
