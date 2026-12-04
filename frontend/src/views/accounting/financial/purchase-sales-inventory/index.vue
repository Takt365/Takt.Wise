<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/purchase-sales-inventory -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：进销存表管理页面，含查询、增删改，由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成 -->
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

    <!-- 工具栏 -->
    <TaktToolsBar
      create-permission="accounting:financial:purchase:sales:inventory:create"
      update-permission="accounting:financial:purchase:sales:inventory:update"
      delete-permission="accounting:financial:purchase:sales:inventory:delete"
      import-permission="accounting:financial:purchase:sales:inventory:import"
      export-permission="accounting:financial:purchase:sales:inventory:export"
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
      :id-column-key="'purchaseSalesInventoryId'"
      table-mode="single"
      :data-source="dataSource"
      :loading="loading"
      :stripe="true"
      :virtual="true"
      :row-key="getPurchaseSalesInventoryId"
      :row-selection="rowSelection"
      :custom-row="onClickRow"

      @change="handleTableChange"
      @resize-column="handleResizeColumn"
    >
      <!-- 字典/开关列渲染 -->
      <template #bodyCell="{ column, record }">
        <template v-if="column.key === 'psiStatus'">
          <a-switch
            :checked="getPurchaseSalesInventoryDictValue(record, 'psiStatus') === 1"
            :checked-children="t('common.page.button.enable')" :un-checked-children="t('common.page.button.disable')"
            @change="(checked: unknown) => handlePsiStatusChange(record, Boolean(checked))"
          />
        </template>
        <template v-else-if="column.key === 'valuation'">
          <TaktDictTag
            :value="getPurchaseSalesInventoryDictValue(record, 'valuation')"
            dict-type="logistics_materials_valuation_class"
          />
        </template>
        <template v-else-if="column.key === 'currencyCode'">
          <TaktDictTag
            :value="getPurchaseSalesInventoryDictValue(record, 'currencyCode')"
            dict-type="accounting_financial_currency_code"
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
      <PurchaseSalesInventoryForm
        :key="formData?.purchaseSalesInventoryId ?? 'create'"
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
      :storage-key="'takt-query-fields-accounting-financial-purchase-sales-inventory'"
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
      <div v-show="isFieldVisible('unitCode')">
      <a-form-item :label="pi.queryLabel('unitCode')">
        <a-input
          v-model:value="advancedQueryForm.unitCode"
          :placeholder="pi.queryPh('unitCode', 'required')"
          show-count
          :maxlength="40"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('warehouseCode')">
      <a-form-item :label="pi.queryLabel('warehouseCode')">
        <TaktSelect
          v-model:value="advancedQueryForm.warehouseCode"
          api-url="TaktWarehouseHeaders/options"
          :placeholder="pi.queryPh('warehouseCode', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('warehouseDescription')">
      <a-form-item :label="pi.queryLabel('warehouseDescription')">
        <a-textarea
          v-model:value="advancedQueryForm.warehouseDescription"
          :placeholder="pi.queryPh('warehouseDescription', 'optional')"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('binLocation')">
      <a-form-item :label="pi.queryLabel('binLocation')">
        <TaktSelect
          v-model:value="advancedQueryForm.binLocation"
          api-url="TaktWarehouseBinLocations/options"
          :placeholder="pi.queryPh('binLocation', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('profitCenter')">
      <a-form-item :label="pi.queryLabel('profitCenter')">
        <TaktSelect
          v-model:value="advancedQueryForm.profitCenter"
          api-url="TaktProfitCenters/options"
          :placeholder="pi.queryPh('profitCenter', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('valuation')">
      <a-form-item :label="pi.queryLabel('valuation')">
        <TaktSelect
          v-model:value="advancedQueryForm.valuation"
          dict-type="logistics_materials_valuation_class"
          :placeholder="pi.queryPh('valuation', 'select')"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('valuationDescription')">
      <a-form-item :label="pi.queryLabel('valuationDescription')">
        <a-textarea
          v-model:value="advancedQueryForm.valuationDescription"
          :placeholder="pi.queryPh('valuationDescription', 'optional')"
          :rows="2"
          allow-clear
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('openingQty')">
      <a-form-item :label="pi.queryLabel('openingQty')">
        <a-input-number
          v-model:value="advancedQueryForm.openingQty"
          :placeholder="pi.queryPh('openingQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('openingAmount')">
      <a-form-item :label="pi.queryLabel('openingAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.openingAmount"
          :placeholder="pi.queryPh('openingAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('inboundQty')">
      <a-form-item :label="pi.queryLabel('inboundQty')">
        <a-input-number
          v-model:value="advancedQueryForm.inboundQty"
          :placeholder="pi.queryPh('inboundQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('inboundAmount')">
      <a-form-item :label="pi.queryLabel('inboundAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.inboundAmount"
          :placeholder="pi.queryPh('inboundAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('outboundQty')">
      <a-form-item :label="pi.queryLabel('outboundQty')">
        <a-input-number
          v-model:value="advancedQueryForm.outboundQty"
          :placeholder="pi.queryPh('outboundQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('outboundAmount')">
      <a-form-item :label="pi.queryLabel('outboundAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.outboundAmount"
          :placeholder="pi.queryPh('outboundAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('salesQty')">
      <a-form-item :label="pi.queryLabel('salesQty')">
        <a-input-number
          v-model:value="advancedQueryForm.salesQty"
          :placeholder="pi.queryPh('salesQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('salesAmount')">
      <a-form-item :label="pi.queryLabel('salesAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.salesAmount"
          :placeholder="pi.queryPh('salesAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('salesReturnQty')">
      <a-form-item :label="pi.queryLabel('salesReturnQty')">
        <a-input-number
          v-model:value="advancedQueryForm.salesReturnQty"
          :placeholder="pi.queryPh('salesReturnQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('salesReturnAmount')">
      <a-form-item :label="pi.queryLabel('salesReturnAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.salesReturnAmount"
          :placeholder="pi.queryPh('salesReturnAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('issueQty')">
      <a-form-item :label="pi.queryLabel('issueQty')">
        <a-input-number
          v-model:value="advancedQueryForm.issueQty"
          :placeholder="pi.queryPh('issueQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('issueAmount')">
      <a-form-item :label="pi.queryLabel('issueAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.issueAmount"
          :placeholder="pi.queryPh('issueAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('issueReturnQty')">
      <a-form-item :label="pi.queryLabel('issueReturnQty')">
        <a-input-number
          v-model:value="advancedQueryForm.issueReturnQty"
          :placeholder="pi.queryPh('issueReturnQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('issueReturnAmount')">
      <a-form-item :label="pi.queryLabel('issueReturnAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.issueReturnAmount"
          :placeholder="pi.queryPh('issueReturnAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('transferInQty')">
      <a-form-item :label="pi.queryLabel('transferInQty')">
        <a-input-number
          v-model:value="advancedQueryForm.transferInQty"
          :placeholder="pi.queryPh('transferInQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('transferInAmount')">
      <a-form-item :label="pi.queryLabel('transferInAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.transferInAmount"
          :placeholder="pi.queryPh('transferInAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('transferOutQty')">
      <a-form-item :label="pi.queryLabel('transferOutQty')">
        <a-input-number
          v-model:value="advancedQueryForm.transferOutQty"
          :placeholder="pi.queryPh('transferOutQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('transferOutAmount')">
      <a-form-item :label="pi.queryLabel('transferOutAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.transferOutAmount"
          :placeholder="pi.queryPh('transferOutAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('adjustInQty')">
      <a-form-item :label="pi.queryLabel('adjustInQty')">
        <a-input-number
          v-model:value="advancedQueryForm.adjustInQty"
          :placeholder="pi.queryPh('adjustInQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('adjustInAmount')">
      <a-form-item :label="pi.queryLabel('adjustInAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.adjustInAmount"
          :placeholder="pi.queryPh('adjustInAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('adjustOutQty')">
      <a-form-item :label="pi.queryLabel('adjustOutQty')">
        <a-input-number
          v-model:value="advancedQueryForm.adjustOutQty"
          :placeholder="pi.queryPh('adjustOutQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('adjustOutAmount')">
      <a-form-item :label="pi.queryLabel('adjustOutAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.adjustOutAmount"
          :placeholder="pi.queryPh('adjustOutAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('closingQty')">
      <a-form-item :label="pi.queryLabel('closingQty')">
        <a-input-number
          v-model:value="advancedQueryForm.closingQty"
          :placeholder="pi.queryPh('closingQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('closingAmount')">
      <a-form-item :label="pi.queryLabel('closingAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.closingAmount"
          :placeholder="pi.queryPh('closingAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netInboundQty')">
      <a-form-item :label="pi.queryLabel('netInboundQty')">
        <a-input-number
          v-model:value="advancedQueryForm.netInboundQty"
          :placeholder="pi.queryPh('netInboundQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netInboundAmount')">
      <a-form-item :label="pi.queryLabel('netInboundAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.netInboundAmount"
          :placeholder="pi.queryPh('netInboundAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netSalesQty')">
      <a-form-item :label="pi.queryLabel('netSalesQty')">
        <a-input-number
          v-model:value="advancedQueryForm.netSalesQty"
          :placeholder="pi.queryPh('netSalesQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netSalesAmount')">
      <a-form-item :label="pi.queryLabel('netSalesAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.netSalesAmount"
          :placeholder="pi.queryPh('netSalesAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netIssueQty')">
      <a-form-item :label="pi.queryLabel('netIssueQty')">
        <a-input-number
          v-model:value="advancedQueryForm.netIssueQty"
          :placeholder="pi.queryPh('netIssueQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netIssueAmount')">
      <a-form-item :label="pi.queryLabel('netIssueAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.netIssueAmount"
          :placeholder="pi.queryPh('netIssueAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netTransferQty')">
      <a-form-item :label="pi.queryLabel('netTransferQty')">
        <a-input-number
          v-model:value="advancedQueryForm.netTransferQty"
          :placeholder="pi.queryPh('netTransferQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netTransferAmount')">
      <a-form-item :label="pi.queryLabel('netTransferAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.netTransferAmount"
          :placeholder="pi.queryPh('netTransferAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netAdjustQty')">
      <a-form-item :label="pi.queryLabel('netAdjustQty')">
        <a-input-number
          v-model:value="advancedQueryForm.netAdjustQty"
          :placeholder="pi.queryPh('netAdjustQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netAdjustAmount')">
      <a-form-item :label="pi.queryLabel('netAdjustAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.netAdjustAmount"
          :placeholder="pi.queryPh('netAdjustAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netInventoryQty')">
      <a-form-item :label="pi.queryLabel('netInventoryQty')">
        <a-input-number
          v-model:value="advancedQueryForm.netInventoryQty"
          :placeholder="pi.queryPh('netInventoryQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netInventoryAmount')">
      <a-form-item :label="pi.queryLabel('netInventoryAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.netInventoryAmount"
          :placeholder="pi.queryPh('netInventoryAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netPurchaseQty')">
      <a-form-item :label="pi.queryLabel('netPurchaseQty')">
        <a-input-number
          v-model:value="advancedQueryForm.netPurchaseQty"
          :placeholder="pi.queryPh('netPurchaseQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('netPurchaseAmount')">
      <a-form-item :label="pi.queryLabel('netPurchaseAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.netPurchaseAmount"
          :placeholder="pi.queryPh('netPurchaseAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchaseInboundQty')">
      <a-form-item :label="pi.queryLabel('purchaseInboundQty')">
        <a-input-number
          v-model:value="advancedQueryForm.purchaseInboundQty"
          :placeholder="pi.queryPh('purchaseInboundQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchaseInboundAmount')">
      <a-form-item :label="pi.queryLabel('purchaseInboundAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.purchaseInboundAmount"
          :placeholder="pi.queryPh('purchaseInboundAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('productionInboundQty')">
      <a-form-item :label="pi.queryLabel('productionInboundQty')">
        <a-input-number
          v-model:value="advancedQueryForm.productionInboundQty"
          :placeholder="pi.queryPh('productionInboundQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('productionInboundAmount')">
      <a-form-item :label="pi.queryLabel('productionInboundAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.productionInboundAmount"
          :placeholder="pi.queryPh('productionInboundAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('stockIssueQty')">
      <a-form-item :label="pi.queryLabel('stockIssueQty')">
        <a-input-number
          v-model:value="advancedQueryForm.stockIssueQty"
          :placeholder="pi.queryPh('stockIssueQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('stockIssueAmount')">
      <a-form-item :label="pi.queryLabel('stockIssueAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.stockIssueAmount"
          :placeholder="pi.queryPh('stockIssueAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('productionIssueQty')">
      <a-form-item :label="pi.queryLabel('productionIssueQty')">
        <a-input-number
          v-model:value="advancedQueryForm.productionIssueQty"
          :placeholder="pi.queryPh('productionIssueQty', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('productionIssueAmount')">
      <a-form-item :label="pi.queryLabel('productionIssueAmount')">
        <a-input-number
          v-model:value="advancedQueryForm.productionIssueAmount"
          :placeholder="pi.queryPh('productionIssueAmount', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('purchaseVariance')">
      <a-form-item :label="pi.queryLabel('purchaseVariance')">
        <a-input-number
          v-model:value="advancedQueryForm.purchaseVariance"
          :placeholder="pi.queryPh('purchaseVariance', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('productionVariance')">
      <a-form-item :label="pi.queryLabel('productionVariance')">
        <a-input-number
          v-model:value="advancedQueryForm.productionVariance"
          :placeholder="pi.queryPh('productionVariance', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('salesVariance')">
      <a-form-item :label="pi.queryLabel('salesVariance')">
        <a-input-number
          v-model:value="advancedQueryForm.salesVariance"
          :placeholder="pi.queryPh('salesVariance', 'required')"
          style="width: 100%"
        />
      </a-form-item>
      </div>
      <div v-show="isFieldVisible('otherVariance')">
      <a-form-item :label="pi.queryLabel('otherVariance')">
        <a-input-number
          v-model:value="advancedQueryForm.otherVariance"
          :placeholder="pi.queryPh('otherVariance', 'required')"
          style="width: 100%"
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
      <div v-show="isFieldVisible('psiStatus')">
      <a-form-item :label="pi.queryLabel('psiStatus')">
        <TaktSelect
          v-model:value="advancedQueryForm.psiStatus"
          dict-type="sys_normal_disable"
          :placeholder="pi.queryPh('psiStatus', 'select')"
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
        :entity-i18n-key="PURCHASESALESINVENTORY_SELF_I18N_KEY"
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
      :id-column-key="'purchaseSalesInventoryId'"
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
 * 进销存表管理页 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/accounting/financial/purchase-sales-inventory
 */
import { message, Modal } from 'ant-design-vue'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readRecordField, readRecordId, readRecordIdList, readTemplateBlob, readExportDownload } from '@/utils/taktExternalNormalize'
import type { TableColumnsType } from 'ant-design-vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { useI18n } from 'vue-i18n'
import { useListPeriodQuery } from '@/composables/useListPeriodQuery'
import { ensureTaktPaginationConfigAsync, getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import PurchaseSalesInventoryForm from './components/PurchaseSalesInventoryForm.vue'
import { getPurchaseSalesInventoryList, getPurchaseSalesInventoryById, createPurchaseSalesInventory, updatePurchaseSalesInventory, deletePurchaseSalesInventoryById, deletePurchaseSalesInventoryBatch, getPurchaseSalesInventoryTemplate, importPurchaseSalesInventory, exportPurchaseSalesInventory, updatePurchaseSalesInventoryStatus } from '@/api/accounting/financial/purchaseSalesInventory.api'
import type { PurchaseSalesInventory, PurchaseSalesInventoryQuery } from '@/types/accounting/financial/purchaseSalesInventory.types'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { taktExcelEntityNames } from '@/utils/naming'
import { resolveExportDownloadFileName } from '@/utils/exportDownloadName'
import { normalizeImportResult, type TaktImportResult } from '@/utils/taktImportResult'
import { RiEditLine, RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'

import {
  usePurchaseSalesInventoryI18n,
  PURCHASESALESINVENTORY_LIST_FIELDS,
  PURCHASESALESINVENTORY_QUERY_STRING_FIELDS,
  PURCHASESALESINVENTORY_QUERY_FIELDS,
  PURCHASESALESINVENTORY_SELF_I18N_KEY,
} from './composables/usePurchaseSalesInventoryI18n'

/** 实体字段 i18n（标签/占位符统一入口） */
const pi = usePurchaseSalesInventoryI18n()
/** 表格行类型（TaktSingleTable slot record 与 dataSource 行兼容） */
type PurchaseSalesInventoryRowRecord = PurchaseSalesInventory | Record<string, unknown>
/** i18n 翻译函数 */
const { t } = useI18n()
/** Excel 导入/导出默认 sheet 名与文件名前缀 */
const excelNames = taktExcelEntityNames('TaktPurchaseSalesInventory')
/** 列表快捷查询占位文案 */
const searchPlaceholder = computed(
  () => t('common.page.form.placeholder.search', { keyword: pi.self() })
)

/** 快捷查询关键字 */
const queryKeyword = ref('')
/** 列表 loading */
const loading = ref(false)
/** 分页列表数据 */
const dataSource = ref<PurchaseSalesInventory[]>([])
/** 当前页码 */
const currentPage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const pageSize = ref(getTaktDefaultPageSize())
/** 分页 total */
const total = ref(0)
/** 工具栏单选时当前行 */
const selecmedRow = ref<PurchaseSalesInventoryRowRecord | null>(null)
/** 表格多选行 */
const selecmedRows = ref<PurchaseSalesInventoryRowRecord[]>([])
/** 表格多选 row-key 集合 */
const selecmedRowKeys = ref<(string | number)[]>([])

/** 新增/编辑弹窗是否打开 */
const formVisible = ref(false)
/** 弹窗标题（新增/编辑） */
const formTitle = ref('')
/** 传入内嵌表单的编辑数据 */
const formData = ref<Partial<PurchaseSalesInventory> | null>(null)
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
  for (const key of PURCHASESALESINVENTORY_QUERY_STRING_FIELDS) {
    if (String(form[key] ?? '').trim().length > 0) {
      return true
    }
  }
  if (form.openingQty !== undefined && form.openingQty !== null) {
    return true
  }
  if (form.openingAmount !== undefined && form.openingAmount !== null) {
    return true
  }
  if (form.inboundQty !== undefined && form.inboundQty !== null) {
    return true
  }
  if (form.inboundAmount !== undefined && form.inboundAmount !== null) {
    return true
  }
  if (form.outboundQty !== undefined && form.outboundQty !== null) {
    return true
  }
  if (form.outboundAmount !== undefined && form.outboundAmount !== null) {
    return true
  }
  if (form.salesQty !== undefined && form.salesQty !== null) {
    return true
  }
  if (form.salesAmount !== undefined && form.salesAmount !== null) {
    return true
  }
  if (form.salesReturnQty !== undefined && form.salesReturnQty !== null) {
    return true
  }
  if (form.salesReturnAmount !== undefined && form.salesReturnAmount !== null) {
    return true
  }
  if (form.issueQty !== undefined && form.issueQty !== null) {
    return true
  }
  if (form.issueAmount !== undefined && form.issueAmount !== null) {
    return true
  }
  if (form.issueReturnQty !== undefined && form.issueReturnQty !== null) {
    return true
  }
  if (form.issueReturnAmount !== undefined && form.issueReturnAmount !== null) {
    return true
  }
  if (form.transferInQty !== undefined && form.transferInQty !== null) {
    return true
  }
  if (form.transferInAmount !== undefined && form.transferInAmount !== null) {
    return true
  }
  if (form.transferOutQty !== undefined && form.transferOutQty !== null) {
    return true
  }
  if (form.transferOutAmount !== undefined && form.transferOutAmount !== null) {
    return true
  }
  if (form.adjustInQty !== undefined && form.adjustInQty !== null) {
    return true
  }
  if (form.adjustInAmount !== undefined && form.adjustInAmount !== null) {
    return true
  }
  if (form.adjustOutQty !== undefined && form.adjustOutQty !== null) {
    return true
  }
  if (form.adjustOutAmount !== undefined && form.adjustOutAmount !== null) {
    return true
  }
  if (form.closingQty !== undefined && form.closingQty !== null) {
    return true
  }
  if (form.closingAmount !== undefined && form.closingAmount !== null) {
    return true
  }
  if (form.netInboundQty !== undefined && form.netInboundQty !== null) {
    return true
  }
  if (form.netInboundAmount !== undefined && form.netInboundAmount !== null) {
    return true
  }
  if (form.netSalesQty !== undefined && form.netSalesQty !== null) {
    return true
  }
  if (form.netSalesAmount !== undefined && form.netSalesAmount !== null) {
    return true
  }
  if (form.netIssueQty !== undefined && form.netIssueQty !== null) {
    return true
  }
  if (form.netIssueAmount !== undefined && form.netIssueAmount !== null) {
    return true
  }
  if (form.netTransferQty !== undefined && form.netTransferQty !== null) {
    return true
  }
  if (form.netTransferAmount !== undefined && form.netTransferAmount !== null) {
    return true
  }
  if (form.netAdjustQty !== undefined && form.netAdjustQty !== null) {
    return true
  }
  if (form.netAdjustAmount !== undefined && form.netAdjustAmount !== null) {
    return true
  }
  if (form.netInventoryQty !== undefined && form.netInventoryQty !== null) {
    return true
  }
  if (form.netInventoryAmount !== undefined && form.netInventoryAmount !== null) {
    return true
  }
  if (form.netPurchaseQty !== undefined && form.netPurchaseQty !== null) {
    return true
  }
  if (form.netPurchaseAmount !== undefined && form.netPurchaseAmount !== null) {
    return true
  }
  if (form.purchaseInboundQty !== undefined && form.purchaseInboundQty !== null) {
    return true
  }
  if (form.purchaseInboundAmount !== undefined && form.purchaseInboundAmount !== null) {
    return true
  }
  if (form.productionInboundQty !== undefined && form.productionInboundQty !== null) {
    return true
  }
  if (form.productionInboundAmount !== undefined && form.productionInboundAmount !== null) {
    return true
  }
  if (form.stockIssueQty !== undefined && form.stockIssueQty !== null) {
    return true
  }
  if (form.stockIssueAmount !== undefined && form.stockIssueAmount !== null) {
    return true
  }
  if (form.productionIssueQty !== undefined && form.productionIssueQty !== null) {
    return true
  }
  if (form.productionIssueAmount !== undefined && form.productionIssueAmount !== null) {
    return true
  }
  if (form.purchaseVariance !== undefined && form.purchaseVariance !== null) {
    return true
  }
  if (form.productionVariance !== undefined && form.productionVariance !== null) {
    return true
  }
  if (form.salesVariance !== undefined && form.salesVariance !== null) {
    return true
  }
  if (form.otherVariance !== undefined && form.otherVariance !== null) {
    return true
  }
  if (form.psiStatus !== undefined && form.psiStatus !== null) {
    return true
  }
  return false
}

/**
 * 创建空的高级查询表单（无默认填充；无参时列表保持空）
 * @returns {Record<string, unknown>} 高级查询初始模型
 */
function createEmptyAdvancedQueryForm() {
  const form = Object.fromEntries(PURCHASESALESINVENTORY_QUERY_STRING_FIELDS.map((key) => [key, ''])) as Record<
    (typeof PURCHASESALESINVENTORY_QUERY_STRING_FIELDS)[number],
    string
  >
  return {
    ...form,
    openingQty: undefined as number | undefined,
    openingAmount: undefined as number | undefined,
    inboundQty: undefined as number | undefined,
    inboundAmount: undefined as number | undefined,
    outboundQty: undefined as number | undefined,
    outboundAmount: undefined as number | undefined,
    salesQty: undefined as number | undefined,
    salesAmount: undefined as number | undefined,
    salesReturnQty: undefined as number | undefined,
    salesReturnAmount: undefined as number | undefined,
    issueQty: undefined as number | undefined,
    issueAmount: undefined as number | undefined,
    issueReturnQty: undefined as number | undefined,
    issueReturnAmount: undefined as number | undefined,
    transferInQty: undefined as number | undefined,
    transferInAmount: undefined as number | undefined,
    transferOutQty: undefined as number | undefined,
    transferOutAmount: undefined as number | undefined,
    adjustInQty: undefined as number | undefined,
    adjustInAmount: undefined as number | undefined,
    adjustOutQty: undefined as number | undefined,
    adjustOutAmount: undefined as number | undefined,
    closingQty: undefined as number | undefined,
    closingAmount: undefined as number | undefined,
    netInboundQty: undefined as number | undefined,
    netInboundAmount: undefined as number | undefined,
    netSalesQty: undefined as number | undefined,
    netSalesAmount: undefined as number | undefined,
    netIssueQty: undefined as number | undefined,
    netIssueAmount: undefined as number | undefined,
    netTransferQty: undefined as number | undefined,
    netTransferAmount: undefined as number | undefined,
    netAdjustQty: undefined as number | undefined,
    netAdjustAmount: undefined as number | undefined,
    netInventoryQty: undefined as number | undefined,
    netInventoryAmount: undefined as number | undefined,
    netPurchaseQty: undefined as number | undefined,
    netPurchaseAmount: undefined as number | undefined,
    purchaseInboundQty: undefined as number | undefined,
    purchaseInboundAmount: undefined as number | undefined,
    productionInboundQty: undefined as number | undefined,
    productionInboundAmount: undefined as number | undefined,
    stockIssueQty: undefined as number | undefined,
    stockIssueAmount: undefined as number | undefined,
    productionIssueQty: undefined as number | undefined,
    productionIssueAmount: undefined as number | undefined,
    purchaseVariance: undefined as number | undefined,
    productionVariance: undefined as number | undefined,
    salesVariance: undefined as number | undefined,
    otherVariance: undefined as number | undefined,
    psiStatus: undefined as number | undefined,  }
}
/** 高级查询表单模型 */
const advancedQueryForm = ref(createEmptyAdvancedQueryForm())
/** 高级查询字段元数据（列显隐配置） */
const queryFieldsMeta = computed(() =>
  PURCHASESALESINVENTORY_QUERY_FIELDS.map((key) => ({ key, label: pi.queryLabel(key) })),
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
const entityIdName = 'purchaseSalesInventoryId'
/** 工具栏「编辑」是否禁用（须恰好选中一行） */
const updateDisabled = computed(() => selecmedRows.value.length !== 1)
/** 工具栏「删除」是否禁用（未选中任何行） */
const deleteDisabled = computed(() => selecmedRows.value.length === 0)

/** 查询栏期间（默认当前月；创建日期） */
const {
  range: listPeriodRange,
  limit: listPeriodLimit,
  reset: resetListPeriod,
  hasPeriod: hasListPeriod,
  applyDateRange: applyListPeriodDate,
} = useListPeriodQuery()

/** 将查询栏期间写入 createdAtStart / createdAtEnd */
function applyListPeriod(query: object): void {
  applyListPeriodDate(query, 'createdAtStart', 'createdAtEnd')
}

/** Pinia：字典缓存（列表/查询 dict-type 渲染前预热） */
const dictLineStore = useDictLineStore()


/**
 * 构建列表/导出查询参数（空字符串与未填数值/日期不下发，避免后端 DateTime? 模型绑定 400；无参不补默认）
 * @param overrides 覆盖分页或导出上限等字段
 * @returns {PurchaseSalesInventoryQuery} 查询 DTO
 */
function buildListQuery(overrides?: Partial<PurchaseSalesInventoryQuery>): PurchaseSalesInventoryQuery {
  const form = advancedQueryForm.value
  const kw = (queryKeyword.value ?? '').trim()
  const query: PurchaseSalesInventoryQuery = {
    pageIndex: currentPage.value,
    pageSize: pageSize.value,
    ...overrides,
  }
  if (kw.length > 0) {
    query.keyWords = kw
  }
  const assignTrimmed = (key: keyof PurchaseSalesInventoryQuery, value: string | undefined) => {
    const v = (value ?? '').trim()
    if (v.length > 0) {
      query[key] = v as never
    }
  }
  for (const key of PURCHASESALESINVENTORY_QUERY_STRING_FIELDS) {
    assignTrimmed(key, form[key])
  }
  if (form.openingQty !== undefined && form.openingQty !== null) {
    query.openingQty = form.openingQty
  }
  if (form.openingAmount !== undefined && form.openingAmount !== null) {
    query.openingAmount = form.openingAmount
  }
  if (form.inboundQty !== undefined && form.inboundQty !== null) {
    query.inboundQty = form.inboundQty
  }
  if (form.inboundAmount !== undefined && form.inboundAmount !== null) {
    query.inboundAmount = form.inboundAmount
  }
  if (form.outboundQty !== undefined && form.outboundQty !== null) {
    query.outboundQty = form.outboundQty
  }
  if (form.outboundAmount !== undefined && form.outboundAmount !== null) {
    query.outboundAmount = form.outboundAmount
  }
  if (form.salesQty !== undefined && form.salesQty !== null) {
    query.salesQty = form.salesQty
  }
  if (form.salesAmount !== undefined && form.salesAmount !== null) {
    query.salesAmount = form.salesAmount
  }
  if (form.salesReturnQty !== undefined && form.salesReturnQty !== null) {
    query.salesReturnQty = form.salesReturnQty
  }
  if (form.salesReturnAmount !== undefined && form.salesReturnAmount !== null) {
    query.salesReturnAmount = form.salesReturnAmount
  }
  if (form.issueQty !== undefined && form.issueQty !== null) {
    query.issueQty = form.issueQty
  }
  if (form.issueAmount !== undefined && form.issueAmount !== null) {
    query.issueAmount = form.issueAmount
  }
  if (form.issueReturnQty !== undefined && form.issueReturnQty !== null) {
    query.issueReturnQty = form.issueReturnQty
  }
  if (form.issueReturnAmount !== undefined && form.issueReturnAmount !== null) {
    query.issueReturnAmount = form.issueReturnAmount
  }
  if (form.transferInQty !== undefined && form.transferInQty !== null) {
    query.transferInQty = form.transferInQty
  }
  if (form.transferInAmount !== undefined && form.transferInAmount !== null) {
    query.transferInAmount = form.transferInAmount
  }
  if (form.transferOutQty !== undefined && form.transferOutQty !== null) {
    query.transferOutQty = form.transferOutQty
  }
  if (form.transferOutAmount !== undefined && form.transferOutAmount !== null) {
    query.transferOutAmount = form.transferOutAmount
  }
  if (form.adjustInQty !== undefined && form.adjustInQty !== null) {
    query.adjustInQty = form.adjustInQty
  }
  if (form.adjustInAmount !== undefined && form.adjustInAmount !== null) {
    query.adjustInAmount = form.adjustInAmount
  }
  if (form.adjustOutQty !== undefined && form.adjustOutQty !== null) {
    query.adjustOutQty = form.adjustOutQty
  }
  if (form.adjustOutAmount !== undefined && form.adjustOutAmount !== null) {
    query.adjustOutAmount = form.adjustOutAmount
  }
  if (form.closingQty !== undefined && form.closingQty !== null) {
    query.closingQty = form.closingQty
  }
  if (form.closingAmount !== undefined && form.closingAmount !== null) {
    query.closingAmount = form.closingAmount
  }
  if (form.netInboundQty !== undefined && form.netInboundQty !== null) {
    query.netInboundQty = form.netInboundQty
  }
  if (form.netInboundAmount !== undefined && form.netInboundAmount !== null) {
    query.netInboundAmount = form.netInboundAmount
  }
  if (form.netSalesQty !== undefined && form.netSalesQty !== null) {
    query.netSalesQty = form.netSalesQty
  }
  if (form.netSalesAmount !== undefined && form.netSalesAmount !== null) {
    query.netSalesAmount = form.netSalesAmount
  }
  if (form.netIssueQty !== undefined && form.netIssueQty !== null) {
    query.netIssueQty = form.netIssueQty
  }
  if (form.netIssueAmount !== undefined && form.netIssueAmount !== null) {
    query.netIssueAmount = form.netIssueAmount
  }
  if (form.netTransferQty !== undefined && form.netTransferQty !== null) {
    query.netTransferQty = form.netTransferQty
  }
  if (form.netTransferAmount !== undefined && form.netTransferAmount !== null) {
    query.netTransferAmount = form.netTransferAmount
  }
  if (form.netAdjustQty !== undefined && form.netAdjustQty !== null) {
    query.netAdjustQty = form.netAdjustQty
  }
  if (form.netAdjustAmount !== undefined && form.netAdjustAmount !== null) {
    query.netAdjustAmount = form.netAdjustAmount
  }
  if (form.netInventoryQty !== undefined && form.netInventoryQty !== null) {
    query.netInventoryQty = form.netInventoryQty
  }
  if (form.netInventoryAmount !== undefined && form.netInventoryAmount !== null) {
    query.netInventoryAmount = form.netInventoryAmount
  }
  if (form.netPurchaseQty !== undefined && form.netPurchaseQty !== null) {
    query.netPurchaseQty = form.netPurchaseQty
  }
  if (form.netPurchaseAmount !== undefined && form.netPurchaseAmount !== null) {
    query.netPurchaseAmount = form.netPurchaseAmount
  }
  if (form.purchaseInboundQty !== undefined && form.purchaseInboundQty !== null) {
    query.purchaseInboundQty = form.purchaseInboundQty
  }
  if (form.purchaseInboundAmount !== undefined && form.purchaseInboundAmount !== null) {
    query.purchaseInboundAmount = form.purchaseInboundAmount
  }
  if (form.productionInboundQty !== undefined && form.productionInboundQty !== null) {
    query.productionInboundQty = form.productionInboundQty
  }
  if (form.productionInboundAmount !== undefined && form.productionInboundAmount !== null) {
    query.productionInboundAmount = form.productionInboundAmount
  }
  if (form.stockIssueQty !== undefined && form.stockIssueQty !== null) {
    query.stockIssueQty = form.stockIssueQty
  }
  if (form.stockIssueAmount !== undefined && form.stockIssueAmount !== null) {
    query.stockIssueAmount = form.stockIssueAmount
  }
  if (form.productionIssueQty !== undefined && form.productionIssueQty !== null) {
    query.productionIssueQty = form.productionIssueQty
  }
  if (form.productionIssueAmount !== undefined && form.productionIssueAmount !== null) {
    query.productionIssueAmount = form.productionIssueAmount
  }
  if (form.purchaseVariance !== undefined && form.purchaseVariance !== null) {
    query.purchaseVariance = form.purchaseVariance
  }
  if (form.productionVariance !== undefined && form.productionVariance !== null) {
    query.productionVariance = form.productionVariance
  }
  if (form.salesVariance !== undefined && form.salesVariance !== null) {
    query.salesVariance = form.salesVariance
  }
  if (form.otherVariance !== undefined && form.otherVariance !== null) {
    query.otherVariance = form.otherVariance
  }
  if (form.psiStatus !== undefined && form.psiStatus !== null) {
    query.psiStatus = form.psiStatus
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
function buildPurchaseSalesInventoryListColumn(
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
  buildPurchaseSalesInventoryListColumn('purchaseSalesInventoryId', t('common.page.entity.id'), { width: 80, fixed: 'left' }),
  ...PURCHASESALESINVENTORY_LIST_FIELDS.map((key) => buildPurchaseSalesInventoryListColumn(key, pi.label(key))),
  CreateActionColumn({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'accounting:financial:purchase:sales:inventory:update',
        onClick: (record: PurchaseSalesInventoryRowRecord) => handleEdit(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'accounting:financial:purchase:sales:inventory:delete',
        onClick: (record: PurchaseSalesInventoryRowRecord) => handleDeleteOne(record)
      }
    ]
  })
])

/** 表格 row-key（优先实体主键字段） */
const getPurchaseSalesInventoryId = (record: PurchaseSalesInventoryRowRecord): string => {
  return readRecordId(record, entityIdName)
}
/**
 * 供 TaktDictTag 等组件使用的标量字典值
 * @param record 行数据
 * @param field 字段名
 */
const getPurchaseSalesInventoryDictValue = (
  record: PurchaseSalesInventoryRowRecord,
  field: string,
): string | number | undefined => {
  const value = readRecordField(record, field)
  if (value === null || value === undefined) return undefined
  if (typeof value === 'string' || typeof value === 'number') return value
  return String(value)
}

/** 将行字段/字典值转为有限 number */
const toPurchaseSalesInventoryNumber = (value: string | number | undefined | null): number => {
  if (typeof value === 'number' && Number.isFinite(value)) return value
  const num = Number(value ?? 0)
  return Number.isFinite(num) ? num : 0
}



/** 行选择配置 */
const rowSelection = computed(() => ({
  selecmedRowKeys: selecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: PurchaseSalesInventoryRowRecord[]) => {
    selecmedRowKeys.value = keys
    selecmedRows.value = rows
    selecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: PurchaseSalesInventoryRowRecord, selecmed: boolean) => {
    if (selecmed) {
      selecmedRow.value = record
    } else if (selecmedRow.value && getPurchaseSalesInventoryId(selecmedRow.value) === getPurchaseSalesInventoryId(record)) {
      selecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, selecmedRowsData: PurchaseSalesInventoryRowRecord[]) => {
    selecmedRow.value = selecmed && selecmedRowsData.length === 1 ? (selecmedRowsData[0] ?? null) : null
  }
}))

/** 行点击切换选中（与 rowSelection 联动） */
const onClickRow = (record: PurchaseSalesInventoryRowRecord) => ({
  onClick: () => {
    const key = getPurchaseSalesInventoryId(record)
    const index = selecmedRowKeys.value.indexOf(key)
    if (index > -1) {
      selecmedRowKeys.value.splice(index, 1)
    } else {
      selecmedRowKeys.value.push(key)
    }
    selecmedRows.value = dataSource.value.filter((item) => selecmedRowKeys.value.includes(getPurchaseSalesInventoryId(item)))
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
    const res = await getPurchaseSalesInventoryList(buildListQuery())
    dataSource.value = res.data ?? []
    total.value = res.total ?? 0
  } catch (error: unknown) {
    logger.error('[PurchaseSalesInventory] 加载数据失败', { error })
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
async function handleEdit(record: PurchaseSalesInventoryRowRecord) {
  const id = getPurchaseSalesInventoryId(record)
  if (!id) {
    return
  }
  formTitle.value = t('common.dialog.title.edit', { entity: pi.self() })
  formLoading.value = true
  try {
    const detail = await getPurchaseSalesInventoryById(id)
    formData.value = detail ?? ({ ...record } as Partial<PurchaseSalesInventory>)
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
      await updatePurchaseSalesInventory(id, adaptGeneratedRecord(payload))
      message.success(t('common.feedback.updated', { target: pi.self() }))
    } else {
      await createPurchaseSalesInventory(adaptGeneratedRecord(payload))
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
  const res = await getPurchaseSalesInventoryTemplate(sheetName, fileName)
  return readTemplateBlob(res)
}

/** 上传并导入 Excel 文件（归一化后端 SuccessCount/successCount） */
async function handleImportFile(file: File, sheetName?: string): Promise<TaktImportResult> {
  const raw = await importPurchaseSalesInventory(file, sheetName)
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
    const exportMeta = await exportPurchaseSalesInventory(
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
    logger.error('[PurchaseSalesInventory] 导出失败', { error })
    message.error(readErrorMessage(error, t('common.feedback.export.failed', { target: pi.self() })))
  } finally {
    loading.value = false
  }
}
/** 删除单行 */
async function handleDeleteOne(record: PurchaseSalesInventoryRowRecord) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', { entity: pi.self(), name: t('common.tip.this.target', { target: pi.self() }) }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: async () => {
      const id = readRecordId(record, entityIdName)
      if (!id) return
      await deletePurchaseSalesInventoryById(id)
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
      await deletePurchaseSalesInventoryBatch(ids)
      message.success(t('common.feedback.deleted', { target: pi.self() }))
      loadData()
    }
  })
}
/**
 * 行内状态切换
 * @param record 当前行
 * @param checked 是否启用
 */
async function handlePsiStatusChange(record: PurchaseSalesInventoryRowRecord, checked: boolean) {
  const newVal = checked ? 1 : 0
  const oldVal = toPurchaseSalesInventoryNumber(getPurchaseSalesInventoryDictValue(record, 'psiStatus'))
  const id = getPurchaseSalesInventoryId(record)
  const row = dataSource.value.find((item) => getPurchaseSalesInventoryId(item) === id)
  if (row) {
    row.psiStatus = newVal
  }
  try {
    await updatePurchaseSalesInventoryStatus({ purchaseSalesInventoryId: id, psiStatus: newVal })
    message.success(t('common.feedback.updated'))
    
  } catch (error: unknown) {
    if (row) {
      row.psiStatus = oldVal
    }
    message.error(t('common.feedback.failed'))
  }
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
