<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/sales/billing -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：销售开票主表实体管理页面，含查询、增删改，由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成 -->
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
      :master-row-key="getSalesBillingHeaderId"
      :master-row-selection="rowSelection"
      master-id-column-key="salesBillingHeaderId"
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
      create-permission="logistics:sales:billing:create"
      update-permission="logistics:sales:billing:update"
      delete-permission="logistics:sales:billing:delete"
      import-permission="logistics:sales:billing:import"
      export-permission="logistics:sales:billing:export"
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
              v-permission="'logistics:sales:billing:generate'"
              class="takt-button-generate"
              :disabled="selecmedRowKeys.length !== 1"
              :loading="createReceivableLoading"
              @click="handleCreateReceivable"
            >
              {{ t('logistics.sales.billing.page.createReceivable') }}
            </a-button>
          </template>
        </TaktToolsBar>
      </template>
      <!-- 字典/开关列渲染 -->
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'currencyCode'">
          <TaktDictTag
            :value="getSalesBillingHeaderDictValue(record, 'currencyCode')"
            dict-type="accounting_financial_currency_code"
          />
        </template>
        <template v-else-if="column.key === 'shippingConditions'">
          <TaktDictTag
            :value="getSalesBillingHeaderDictValue(record, 'shippingConditions')"
            dict-type="logistics_sales_shipping_conditions"
          />
        </template>
        <template v-else-if="column.key === 'countryCode'">
          <TaktDictTag
            :value="getSalesBillingHeaderDictValue(record, 'countryCode')"
            dict-type="sys_country_code"
          />
        </template>
        <template v-else-if="column.key === 'statisticsCurrencyCode'">
          <TaktDictTag
            :value="getSalesBillingHeaderDictValue(record, 'statisticsCurrencyCode')"
            dict-type="accounting_financial_currency_code"
          />
        </template>
        <template v-else-if="column.key === 'taxDepartureCountry'">
          <TaktDictTag
            :value="getSalesBillingHeaderDictValue(record, 'taxDepartureCountry')"
            dict-type="sys_country_code"
          />
        </template>
      </template>
      <template #detail>
        <SalesBillingLinePanel
          ref="salesBillingLinePanelRef"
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
      <SalesBillingHeaderForm
        :key="formData?.salesBillingHeaderId ?? 'create'"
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
      :storage-key="'takt-query-fields-logistics-sales-billing'"
      :form-model="advancedQueryForm"
      @submit="handleAdvancedQuerySubmit"
      @reset="handleAdvancedQueryReset"
    >
      <template #default="{ isFieldVisible }">
      <div v-show="isFieldVisible('billingDocumentCode')">
      <a-form-item :label="pi.queryLabel('billingDocumentCode')">
        <a-input
          v-model:value="advancedQueryForm.billingDocumentCode"
          :placeholder="pi.queryPh('billingDocumentCode', 'required')"
          show-count
          :maxlength="10"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('billingType')">
      <a-form-item :label="pi.queryLabel('billingType')">
        <a-input
          v-model:value="advancedQueryForm.billingType"
          :placeholder="pi.queryPh('billingType', 'required')"
          show-count
          :maxlength="4"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('billingCategory')">
      <a-form-item :label="pi.queryLabel('billingCategory')">
        <a-input
          v-model:value="advancedQueryForm.billingCategory"
          :placeholder="pi.queryPh('billingCategory', 'required')"
          show-count
          :maxlength="1"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('documentCategory')">
      <a-form-item :label="pi.queryLabel('documentCategory')">
        <a-input
          v-model:value="advancedQueryForm.documentCategory"
          :placeholder="pi.queryPh('documentCategory', 'required')"
          show-count
          :maxlength="1"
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
      <div v-show="isFieldVisible('salesOrganization')">
      <a-form-item :label="pi.queryLabel('salesOrganization')">
        <a-input
          v-model:value="advancedQueryForm.salesOrganization"
          :placeholder="pi.queryPh('salesOrganization', 'required')"
          show-count
          :maxlength="4"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('distributionChannel')">
      <a-form-item :label="pi.queryLabel('distributionChannel')">
        <a-input
          v-model:value="advancedQueryForm.distributionChannel"
          :placeholder="pi.queryPh('distributionChannel', 'required')"
          show-count
          :maxlength="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('pricingProcedure')">
      <a-form-item :label="pi.queryLabel('pricingProcedure')">
        <a-input
          v-model:value="advancedQueryForm.pricingProcedure"
          :placeholder="pi.queryPh('pricingProcedure', 'required')"
          show-count
          :maxlength="6"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('conditionCode')">
      <a-form-item :label="pi.queryLabel('conditionCode')">
        <a-input
          v-model:value="advancedQueryForm.conditionCode"
          :placeholder="pi.queryPh('conditionCode', 'required')"
          show-count
          :maxlength="10"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('shippingConditions')">
      <a-form-item :label="pi.queryLabel('shippingConditions')">
        <TaktSelect
          v-model:value="advancedQueryForm.shippingConditions"
          dict-type="logistics_sales_shipping_conditions"
          :placeholder="pi.queryPh('shippingConditions', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('billingDateStart')">
      <a-form-item :label="pi.queryLabel('billingDateStart')">
        <a-date-picker
          v-model:value="advancedQueryForm.billingDateStart"
          :placeholder="pi.queryPh('billingDateStart', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('billingDateEnd')">
      <a-form-item :label="pi.queryLabel('billingDateEnd')">
        <a-date-picker
          v-model:value="advancedQueryForm.billingDateEnd"
          :placeholder="pi.queryPh('billingDateEnd', 'select')"
          value-format="YYYY-MM-DD"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('customerGroup')">
      <a-form-item :label="pi.queryLabel('customerGroup')">
        <a-input
          v-model:value="advancedQueryForm.customerGroup"
          :placeholder="pi.queryPh('customerGroup', 'required')"
          show-count
          :maxlength="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('incoterms1')">
      <a-form-item :label="pi.queryLabel('incoterms1')">
        <a-input
          v-model:value="advancedQueryForm.incoterms1"
          :placeholder="pi.queryPh('incoterms1', 'required')"
          show-count
          :maxlength="3"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('incoterms2')">
      <a-form-item :label="pi.queryLabel('incoterms2')">
        <a-input
          v-model:value="advancedQueryForm.incoterms2"
          :placeholder="pi.queryPh('incoterms2', 'required')"
          show-count
          :maxlength="28"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('postingStatus')">
      <a-form-item :label="pi.queryLabel('postingStatus')">
        <a-input
          v-model:value="advancedQueryForm.postingStatus"
          :placeholder="pi.queryPh('postingStatus', 'required')"
          show-count
          :maxlength="1"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('accountingExchangeRate')">
      <a-form-item :label="pi.queryLabel('accountingExchangeRate')">
        <a-input-number
          v-model:value="advancedQueryForm.accountingExchangeRate"
          :placeholder="pi.queryPh('accountingExchangeRate', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('paymentTerms')">
      <a-form-item :label="pi.queryLabel('paymentTerms')">
        <a-input
          v-model:value="advancedQueryForm.paymentTerms"
          :placeholder="pi.queryPh('paymentTerms', 'required')"
          show-count
          :maxlength="4"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('accountAssignmentGroup')">
      <a-form-item :label="pi.queryLabel('accountAssignmentGroup')">
        <a-input
          v-model:value="advancedQueryForm.accountAssignmentGroup"
          :placeholder="pi.queryPh('accountAssignmentGroup', 'required')"
          show-count
          :maxlength="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('countryCode')">
      <a-form-item :label="pi.queryLabel('countryCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.countryCode"
          dict-type="sys_country_code"
          :placeholder="pi.queryPh('countryCode', 'select')"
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
      <div v-show="isFieldVisible('payerCode')">
      <a-form-item :label="pi.queryLabel('payerCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.payerCode"
          api-url="TaktCustomers/options"
          :placeholder="pi.queryPh('payerCode', 'select')"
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
      <div v-show="isFieldVisible('statisticsCurrencyCode')">
      <a-form-item :label="pi.queryLabel('statisticsCurrencyCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.statisticsCurrencyCode"
          dict-type="accounting_financial_currency_code"
          :placeholder="pi.queryPh('statisticsCurrencyCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('foreignTradeCode')">
      <a-form-item :label="pi.queryLabel('foreignTradeCode')">
        <a-input
          v-model:value="advancedQueryForm.foreignTradeCode"
          :placeholder="pi.queryPh('foreignTradeCode', 'required')"
          show-count
          :maxlength="10"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('cancelledBillingDocument')">
      <a-form-item :label="pi.queryLabel('cancelledBillingDocument')">
        <a-input
          v-model:value="advancedQueryForm.cancelledBillingDocument"
          :placeholder="pi.queryPh('cancelledBillingDocument', 'required')"
          show-count
          :maxlength="10"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('invoiceListType')">
      <a-form-item :label="pi.queryLabel('invoiceListType')">
        <a-input
          v-model:value="advancedQueryForm.invoiceListType"
          :placeholder="pi.queryPh('invoiceListType', 'required')"
          show-count
          :maxlength="4"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('division')">
      <a-form-item :label="pi.queryLabel('division')">
        <a-input
          v-model:value="advancedQueryForm.division"
          :placeholder="pi.queryPh('division', 'required')"
          show-count
          :maxlength="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('pricingHierarchyType')">
      <a-form-item :label="pi.queryLabel('pricingHierarchyType')">
        <a-input
          v-model:value="advancedQueryForm.pricingHierarchyType"
          :placeholder="pi.queryPh('pricingHierarchyType', 'required')"
          show-count
          :maxlength="1"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('tradingPartner')">
      <a-form-item :label="pi.queryLabel('tradingPartner')">
        <a-input
          v-model:value="advancedQueryForm.tradingPartner"
          :placeholder="pi.queryPh('tradingPartner', 'required')"
          show-count
          :maxlength="6"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('taxDepartureCountry')">
      <a-form-item :label="pi.queryLabel('taxDepartureCountry')">
        <TaktSelect
          v-model:value="advancedQueryForm.taxDepartureCountry"
          dict-type="sys_country_code"
          :placeholder="pi.queryPh('taxDepartureCountry', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('organizationSalesTaxNumber')">
      <a-form-item :label="pi.queryLabel('organizationSalesTaxNumber')">
        <a-input
          v-model:value="advancedQueryForm.organizationSalesTaxNumber"
          :placeholder="pi.queryPh('organizationSalesTaxNumber', 'required')"
          show-count
          :maxlength="20"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('countrySalesTaxNumber')">
      <a-form-item :label="pi.queryLabel('countrySalesTaxNumber')">
        <a-input
          v-model:value="advancedQueryForm.countrySalesTaxNumber"
          :placeholder="pi.queryPh('countrySalesTaxNumber', 'required')"
          show-count
          :maxlength="20"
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
      <div v-show="isFieldVisible('cancelledFlag')">
      <a-form-item :label="pi.queryLabel('cancelledFlag')">
        <a-input
          v-model:value="advancedQueryForm.cancelledFlag"
          :placeholder="pi.queryPh('cancelledFlag', 'required')"
          show-count
          :maxlength="1"
          allow-clear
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
      <div v-show="isFieldVisible('paymentReference')">
      <a-form-item :label="pi.queryLabel('paymentReference')">
        <a-input
          v-model:value="advancedQueryForm.paymentReference"
          :placeholder="pi.queryPh('paymentReference', 'required')"
          show-count
          :maxlength="30"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('reversalReason')">
      <a-form-item :label="pi.queryLabel('reversalReason')">
        <a-input
          v-model:value="advancedQueryForm.reversalReason"
          :placeholder="pi.queryPh('reversalReason', 'required')"
          show-count
          :maxlength="2"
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
        :entity-i18n-key="SALESBILLINGHEADER_SELF_I18N_KEY"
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
      :id-column-key="'salesBillingHeaderId'"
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
 * Takt销售开票主表实体管理页 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/sales/billing
 */
import { message, Modal } from 'ant-design-vue'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readRecordField, readRecordId, readRecordIdList, readTemplateBlob, readExportDownload } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { useListPeriodQuery } from '@/composables/useListPeriodQuery'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import SalesBillingHeaderForm from './components/SalesBillingHeaderForm.vue'
import SalesBillingLinePanel from './components/SalesBillingLinePanel.vue'
import { provideSalesBillingHeaderMasterContext, type SalesBillingHeaderRowRecord } from './composables/useSalesBillingHeaderMasterContext'
import { getSalesBillingHeaderList, getSalesBillingHeaderById, createSalesBillingHeader, updateSalesBillingHeader, deleteSalesBillingHeaderById, deleteSalesBillingHeaderBatch, getSalesBillingHeaderTemplate, importSalesBillingHeader, exportSalesBillingHeader, updateSalesBillingHeaderStatus } from '@/api/logistics/sales/billingHeader.api'
import { createReceivableFromBilling } from '@/api/logistics/sales/salesChain.api'
import type { SalesBillingHeader, SalesBillingHeaderQuery } from '@/types/logistics/sales/billingHeader.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { taktExcelEntityNames, taktHeaderLineWorkbookNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'

import {
  useSalesBillingHeaderI18n,
  SALESBILLINGHEADER_LIST_FIELDS,
  SALESBILLINGHEADER_QUERY_STRING_FIELDS,
  SALESBILLINGHEADER_QUERY_FIELDS,
  SALESBILLINGHEADER_SELF_I18N_KEY,
} from './composables/useBillingI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = useSalesBillingHeaderI18n()

/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktSalesBillingHeader')
/** 主子表工作簿：文件名去掉 Header；模板主表 sheet 带 Tpl */
const workbookNames = taktHeaderLineWorkbookNames('TaktSalesBillingHeader')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<SalesBillingHeader[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<SalesBillingHeaderRowRecord | null>(null)
/** 表格多选行 */
const selecmedRows = ref<SalesBillingHeaderRowRecord[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])
/** 生成应收 loading */
const createReceivableLoading = ref(false)

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<SalesBillingHeader> | null>(null)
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
  for (const key of SALESBILLINGHEADER_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.accountingExchangeRate !== undefined && form.accountingExchangeRate !== null) {
    return true
  }
  if (form.netAmount !== undefined && form.netAmount !== null) {
    return true
  }
  return false
}

/**
 * 创建空的高级查询表单（无默认填充；无参时列表保持空）
 * @returns {Record<string, unknown>} 高级查询初始模型
 */
function createEmptyAdvancedQueryForm() {
  const form = Object.fromEntries(SALESBILLINGHEADER_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof SALESBILLINGHEADER_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    accountingExchangeRate: undefined as number | undefined,
    netAmount: undefined as number | undefined,  }
}
/** 高级查询表单模型 */
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() =>
  SALESBILLINGHEADER_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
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
const entityIdName = 'salesBillingHeaderId'
/** 工具栏「编辑」是否禁用（须恰好选中一行） */
const updateDisabled = computed(() => selecmedRows.value.length !== 1)
/** 工具栏「删除」是否禁用（未选中任何行） */
const deleteDisabled = computed(() => selecmedRows.value.length === 0)

/** 查询栏期间（默认当前月；billingDate） */
const {
  range: listPeriodRange,
  limit: listPeriodLimit,
  reset: resetListPeriod,
  hasPeriod: hasListPeriod,
  applyDateRange: applyListPeriodDate,
} = useListPeriodQuery()

/** 将查询栏期间写入 billingDateStart / billingDateEnd */
function applyListPeriod(query: object): void {
  applyListPeriodDate(query, 'billingDateStart', 'billingDateEnd')
}

/** Pinia：字典缓存（列表/查询 dict-type 渲染前预热） */
const dictLineStore = useDictLineStore()
/** 主表选中行上下文（右侧明细面板读取） */
const { selecmedMasterRow } = provideSalesBillingHeaderMasterContext(listPeriodRange)
const salesBillingLinePanelRef = ref<InstanceType<typeof SalesBillingLinePanel> | null>(null)

/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400；无参不补默认）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {SalesBillingHeaderQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<SalesBillingHeaderQuery>): SalesBillingHeaderQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: SalesBillingHeaderQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof SalesBillingHeaderQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of SALESBILLINGHEADER_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.accountingExchangeRate !== undefined && form.accountingExchangeRate !== null) {
    query.accountingExchangeRate = form.accountingExchangeRate
  }
  if (form.netAmount !== undefined && form.netAmount !== null) {
    query.netAmount = form.netAmount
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
function syncMasterSelection(record: SalesBillingHeaderRowRecord | null) {
  selecmedMasterRow.value = record
  selecmedMasterKey.value = record ? getSalesBillingHeaderId(record) : ''
}

/**
 * 左右主子表：主表行选中
 * @param record 主表行
 */
function handleMasterSelect(record: Record<string, unknown>) {
  const row = adaptGeneratedRecord<SalesBillingHeaderRowRecord>(record)
  const key = getSalesBillingHeaderId(row)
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
async function loadSalesBillingHeaderDetail(record: SalesBillingHeaderRowRecord): Promise<SalesBillingHeader | null> {
  const id = getSalesBillingHeaderId(record)
  if (!id) {
    return null
  }
  try {
    const detail = await getSalesBillingHeaderById(id)
    const index = dataSource.value.findIndex((row) => getSalesBillingHeaderId(row) === id)
    if (index !== -1) {
      dataSource.value[index] = { ...dataSource.value[index], ...detail } as SalesBillingHeader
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
    dataIndex: 'salesBillingHeaderId',
    key: 'salesBillingHeaderId',
    width: 80,
    resizable: true,
    ellipsis: true,
    fixed: 'left',
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'salesBillingHeaderId') ?? ''
  },
  {
    title: pi.label('billingDocumentCode'),
    dataIndex: 'billingDocumentCode',
    key: 'billingDocumentCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'billingDocumentCode') ?? ''
  },
  {
    title: pi.label('billingType'),
    dataIndex: 'billingType',
    key: 'billingType',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'billingType') ?? ''
  },
  {
    title: pi.label('billingCategory'),
    dataIndex: 'billingCategory',
    key: 'billingCategory',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'billingCategory') ?? ''
  },
  {
    title: pi.label('documentCategory'),
    dataIndex: 'documentCategory',
    key: 'documentCategory',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'documentCategory') ?? ''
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
    title: pi.label('salesOrganization'),
    dataIndex: 'salesOrganization',
    key: 'salesOrganization',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'salesOrganization') ?? ''
  },
  {
    title: pi.label('distributionChannel'),
    dataIndex: 'distributionChannel',
    key: 'distributionChannel',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'distributionChannel') ?? ''
  },
  {
    title: pi.label('pricingProcedure'),
    dataIndex: 'pricingProcedure',
    key: 'pricingProcedure',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'pricingProcedure') ?? ''
  },
  {
    title: pi.label('conditionCode'),
    dataIndex: 'conditionCode',
    key: 'conditionCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'conditionCode') ?? ''
  },
  {
    title: pi.label('shippingConditions'),
    dataIndex: 'shippingConditions',
    key: 'shippingConditions',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('billingDate'),
    dataIndex: 'billingDate',
    key: 'billingDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'billingDate') ?? ''
  },
  {
    title: pi.label('customerGroup'),
    dataIndex: 'customerGroup',
    key: 'customerGroup',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'customerGroup') ?? ''
  },
  {
    title: pi.label('incoterms1'),
    dataIndex: 'incoterms1',
    key: 'incoterms1',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'incoterms1') ?? ''
  },
  {
    title: pi.label('incoterms2'),
    dataIndex: 'incoterms2',
    key: 'incoterms2',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'incoterms2') ?? ''
  },
  {
    title: pi.label('postingStatus'),
    dataIndex: 'postingStatus',
    key: 'postingStatus',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'postingStatus') ?? ''
  },
  {
    title: pi.label('accountingExchangeRate'),
    dataIndex: 'accountingExchangeRate',
    key: 'accountingExchangeRate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'accountingExchangeRate') ?? ''
  },
  {
    title: pi.label('paymentTerms'),
    dataIndex: 'paymentTerms',
    key: 'paymentTerms',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'paymentTerms') ?? ''
  },
  {
    title: pi.label('accountAssignmentGroup'),
    dataIndex: 'accountAssignmentGroup',
    key: 'accountAssignmentGroup',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'accountAssignmentGroup') ?? ''
  },
  {
    title: pi.label('countryCode'),
    dataIndex: 'countryCode',
    key: 'countryCode',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('netAmount'),
    dataIndex: 'netAmount',
    key: 'netAmount',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'netAmount') ?? ''
  },
  {
    title: pi.label('payerCode'),
    dataIndex: 'payerCode',
    key: 'payerCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'payerCode') ?? ''
  },
  {
    title: pi.label('customerCode'),
    dataIndex: 'customerCode',
    key: 'customerCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'customerCode') ?? ''
  },
  {
    title: pi.label('statisticsCurrencyCode'),
    dataIndex: 'statisticsCurrencyCode',
    key: 'statisticsCurrencyCode',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('foreignTradeCode'),
    dataIndex: 'foreignTradeCode',
    key: 'foreignTradeCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'foreignTradeCode') ?? ''
  },
  {
    title: pi.label('cancelledBillingDocument'),
    dataIndex: 'cancelledBillingDocument',
    key: 'cancelledBillingDocument',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'cancelledBillingDocument') ?? ''
  },
  {
    title: pi.label('invoiceListType'),
    dataIndex: 'invoiceListType',
    key: 'invoiceListType',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'invoiceListType') ?? ''
  },
  {
    title: pi.label('division'),
    dataIndex: 'division',
    key: 'division',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'division') ?? ''
  },
  {
    title: pi.label('pricingHierarchyType'),
    dataIndex: 'pricingHierarchyType',
    key: 'pricingHierarchyType',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'pricingHierarchyType') ?? ''
  },
  {
    title: pi.label('tradingPartner'),
    dataIndex: 'tradingPartner',
    key: 'tradingPartner',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'tradingPartner') ?? ''
  },
  {
    title: pi.label('taxDepartureCountry'),
    dataIndex: 'taxDepartureCountry',
    key: 'taxDepartureCountry',
    width: 120,
    resizable: true,
    ellipsis: true,
  },
  {
    title: pi.label('organizationSalesTaxNumber'),
    dataIndex: 'organizationSalesTaxNumber',
    key: 'organizationSalesTaxNumber',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'organizationSalesTaxNumber') ?? ''
  },
  {
    title: pi.label('countrySalesTaxNumber'),
    dataIndex: 'countrySalesTaxNumber',
    key: 'countrySalesTaxNumber',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'countrySalesTaxNumber') ?? ''
  },
  {
    title: pi.label('referenceCode'),
    dataIndex: 'referenceCode',
    key: 'referenceCode',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'referenceCode') ?? ''
  },
  {
    title: pi.label('cancelledFlag'),
    dataIndex: 'cancelledFlag',
    key: 'cancelledFlag',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'cancelledFlag') ?? ''
  },
  {
    title: pi.label('exchangeRateDate'),
    dataIndex: 'exchangeRateDate',
    key: 'exchangeRateDate',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'exchangeRateDate') ?? ''
  },
  {
    title: pi.label('paymentReference'),
    dataIndex: 'paymentReference',
    key: 'paymentReference',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'paymentReference') ?? ''
  },
  {
    title: pi.label('reversalReason'),
    dataIndex: 'reversalReason',
    key: 'reversalReason',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'reversalReason') ?? ''
  },
  {
    title: pi.label('postedBy'),
    dataIndex: 'postedBy',
    key: 'postedBy',
    width: 120,
    resizable: true,
    ellipsis: true,
    customRender: ({ record }: { record: Record<string, unknown> }) => getSalesBillingHeaderField(record, 'postedBy') ?? ''
  },
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'logistics:sales:billing:update',
        onClick: (record: SalesBillingHeaderRowRecord) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:sales:billing:delete',
        onClick: (record: SalesBillingHeaderRowRecord) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getSalesBillingHeaderId = (record: SalesBillingHeaderRowRecord): string => {
  return readRecordId(record, entityIdName)
}
/**
 * 读取行字段值
 * @param record 行数据
 * @param field 字段名
 */
const getSalesBillingHeaderField = (record: Record<string, unknown>, field: string): unknown => record?.[field]
/**
 * 供 TaktDictTag 等组件使用的标量字典值
 * @param record 行数据
 * @param field 字段名
 */
const getSalesBillingHeaderDictValue = (
  record: SalesBillingHeaderRowRecord,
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
  onChange: (keys: (string | number)[], rows: SalesBillingHeaderRowRecord[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
    if (rows.length === 1 && rows[0]) {
      syncMasterSelection(rows[0])
    } else if (rows.length === 0) {
      syncMasterSelection(null)
    }
  },
  onSelect: (record: SalesBillingHeaderRowRecord, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
      syncMasterSelection(record)
    } else if (selecmedRow.value && getSalesBillingHeaderId(selecmedRow.value) === getSalesBillingHeaderId(record)) {
      selecmedRow.value = null
      syncMasterSelection(null)
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: SalesBillingHeaderRowRecord[]) => {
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
    const res = await getSalesBillingHeaderList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[SalesBillingHeader] 加载数据失败', { error })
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
  billingDocumentCode: '',
  billingType: '',
  billingCategory: '',
  documentCategory: '',
  currencyCode: '',
  salesOrganization: '',
  distributionChannel: '',
  pricingProcedure: '',
  conditionCode: '',
  shippingConditions: '',
  billingDateStart: '',
  billingDateEnd: '',
  customerGroup: '',
  incoterms1: '',
  incoterms2: '',
  postingStatus: '',
  accountingExchangeRate: undefined as number | undefined,
  paymentTerms: '',
  accountAssignmentGroup: '',
  countryCode: '',
  netAmount: undefined as number | undefined,
  payerCode: '',
  customerCode: '',
  statisticsCurrencyCode: '',
  foreignTradeCode: '',
  cancelledBillingDocument: '',
  invoiceListType: '',
  division: '',
  pricingHierarchyType: '',
  tradingPartner: '',
  taxDepartureCountry: '',
  organizationSalesTaxNumber: '',
  countrySalesTaxNumber: '',
  referenceCode: '',
  cancelledFlag: '',
  exchangeRateDateStart: '',
  exchangeRateDateEnd: '',
  paymentReference: '',
  reversalReason: '',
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
async function handleEdit(record: SalesBillingHeaderRowRecord) {
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await loadSalesBillingHeaderDetail(record)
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
      await updateSalesBillingHeader(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createSalesBillingHeader(adaptGeneratedRecord(payload))
      message.success(t('common.feedback.created', { target: pi.self() }))
    }
    formVisible.value = false
    formData.value = null
  nextTick(() => formRef.value?.resetFields())
    if (selecmedMasterKey.value) {
  salesBillingLinePanelRef.value?.reload?.()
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
  const res = await getSalesBillingHeaderTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importSalesBillingHeader(file, sheetName)
  return normalizeImportResult(raw)
}

/** 导入完成回调：刷新列表；全部成功时延迟关闭对话框 */
function handleImportSuccess(result: TaktImportResult) {
  loadData()

      if (selecmedMasterKey.value) {
    salesBillingLinePanelRef.value?.reload?.()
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
    const exportMeta = await exportSalesBillingHeader(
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
    logger.error('[SalesBillingHeader] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: pi.self() })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: SalesBillingHeaderRowRecord) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: pi.self(), name: t('common.tip.this.target', { target: pi.self() }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deleteSalesBillingHeaderById(id)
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
 * 销售开票生成应收
 */
async function handleCreateReceivable() {
  if (selecmedRowKeys.value.length !== 1) {
    return
  }
  const id = String(selecmedRowKeys.value[0])
  Modal.confirm({
    title: t('logistics.sales.billing.page.createReceivableConfirmTitle'),
    content: t('logistics.sales.billing.page.createReceivableConfirmContent'),
    okText: t('common.page.button.confirm'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      createReceivableLoading.value = true
      try {
        await createReceivableFromBilling(id)
        message.success(t('logistics.sales.billing.page.createReceivableSuccess'))
        await loadData()
      } finally {
        createReceivableLoading.value = false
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
      await deleteSalesBillingHeaderBatch(ids)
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
  billingDocumentCode: '',
  billingType: '',
  billingCategory: '',
  documentCategory: '',
  currencyCode: '',
  salesOrganization: '',
  distributionChannel: '',
  pricingProcedure: '',
  conditionCode: '',
  shippingConditions: '',
  billingDateStart: '',
  billingDateEnd: '',
  customerGroup: '',
  incoterms1: '',
  incoterms2: '',
  postingStatus: '',
  accountingExchangeRate: undefined as number | undefined,
  paymentTerms: '',
  accountAssignmentGroup: '',
  countryCode: '',
  netAmount: undefined as number | undefined,
  payerCode: '',
  customerCode: '',
  statisticsCurrencyCode: '',
  foreignTradeCode: '',
  cancelledBillingDocument: '',
  invoiceListType: '',
  division: '',
  pricingHierarchyType: '',
  tradingPartner: '',
  taxDepartureCountry: '',
  organizationSalesTaxNumber: '',
  countrySalesTaxNumber: '',
  referenceCode: '',
  cancelledFlag: '',
  exchangeRateDateStart: '',
  exchangeRateDateEnd: '',
  paymentReference: '',
  reversalReason: '',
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
