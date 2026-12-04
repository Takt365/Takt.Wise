<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/purchase-sales-inventory/components -->
<!-- 文件名称：PurchaseSalesInventoryForm.vue -->
<!-- 功能描述：进销存表维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="purchase-sales-inventory-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/8)'"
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
                :label="pi.label('periodCode')"
                name="periodCode"
              >
                <a-input
                  v-model:value="formState.periodCode"
                  :placeholder="pi.ph('periodCode')"
                  show-count
                  :maxlength="7"
                  allow-clear
                  :disabled="!!formData?.purchaseSalesInventoryId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialCode')"
                name="materialCode"
              >
                <TaktSelect
                  v-model:value="formState.materialCode"
                  api-url="TaktMaterialPlants/options"
                  :placeholder="pi.ph('materialCode')"
                  :disabled="!!formData?.purchaseSalesInventoryId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('materialDescription')"
                name="materialDescription"
              >
                <a-textarea
                  v-model:value="formState.materialDescription"
                  :placeholder="pi.ph('materialDescription')"
                  :rows="2"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('unitCode')"
                name="unitCode"
              >
                <a-input
                  v-model:value="formState.unitCode"
                  :placeholder="pi.ph('unitCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.purchaseSalesInventoryId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('warehouseCode')"
                name="warehouseCode"
              >
                <TaktSelect
                  v-model:value="formState.warehouseCode"
                  api-url="TaktWarehouseHeaders/options"
                  :placeholder="pi.ph('warehouseCode')"
                  :disabled="!!formData?.purchaseSalesInventoryId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('warehouseDescription')"
                name="warehouseDescription"
              >
                <a-textarea
                  v-model:value="formState.warehouseDescription"
                  :placeholder="pi.ph('warehouseDescription')"
                  :rows="2"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('binLocation')"
                name="binLocation"
              >
                <TaktSelect
                  v-model:value="formState.binLocation"
                  api-url="TaktWarehouseBinLocations/options"
                  :placeholder="pi.ph('binLocation')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('profitCenter')"
                name="profitCenter"
              >
                <TaktSelect
                  v-model:value="formState.profitCenter"
                  api-url="TaktProfitCenters/options"
                  :placeholder="pi.ph('profitCenter')"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-1"
        :tab="t('common.page.form.tabs.basicinfo') + ' (2/8)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('valuation')"
                name="valuation"
              >
                <TaktSelect
                  v-model:value="formState.valuation"
                  dict-type="logistics_materials_valuation_class"
                  :placeholder="pi.ph('valuation')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('valuationDescription')"
                name="valuationDescription"
              >
                <a-textarea
                  v-model:value="formState.valuationDescription"
                  :placeholder="pi.ph('valuationDescription')"
                  :rows="2"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('openingQty')"
                name="openingQty"
              >
                <a-input-number
                  v-model:value="formState.openingQty"
                  :placeholder="pi.ph('openingQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('openingAmount')"
                name="openingAmount"
              >
                <a-input-number
                  v-model:value="formState.openingAmount"
                  :placeholder="pi.ph('openingAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('inboundQty')"
                name="inboundQty"
              >
                <a-input-number
                  v-model:value="formState.inboundQty"
                  :placeholder="pi.ph('inboundQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('inboundAmount')"
                name="inboundAmount"
              >
                <a-input-number
                  v-model:value="formState.inboundAmount"
                  :placeholder="pi.ph('inboundAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('outboundQty')"
                name="outboundQty"
              >
                <a-input-number
                  v-model:value="formState.outboundQty"
                  :placeholder="pi.ph('outboundQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('outboundAmount')"
                name="outboundAmount"
              >
                <a-input-number
                  v-model:value="formState.outboundAmount"
                  :placeholder="pi.ph('outboundAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('salesQty')"
                name="salesQty"
              >
                <a-input-number
                  v-model:value="formState.salesQty"
                  :placeholder="pi.ph('salesQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('salesAmount')"
                name="salesAmount"
              >
                <a-input-number
                  v-model:value="formState.salesAmount"
                  :placeholder="pi.ph('salesAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-2"
        :tab="t('common.page.form.tabs.basicinfo') + ' (3/8)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('salesReturnQty')"
                name="salesReturnQty"
              >
                <a-input-number
                  v-model:value="formState.salesReturnQty"
                  :placeholder="pi.ph('salesReturnQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('salesReturnAmount')"
                name="salesReturnAmount"
              >
                <a-input-number
                  v-model:value="formState.salesReturnAmount"
                  :placeholder="pi.ph('salesReturnAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('issueQty')"
                name="issueQty"
              >
                <a-input-number
                  v-model:value="formState.issueQty"
                  :placeholder="pi.ph('issueQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('issueAmount')"
                name="issueAmount"
              >
                <a-input-number
                  v-model:value="formState.issueAmount"
                  :placeholder="pi.ph('issueAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('issueReturnQty')"
                name="issueReturnQty"
              >
                <a-input-number
                  v-model:value="formState.issueReturnQty"
                  :placeholder="pi.ph('issueReturnQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('issueReturnAmount')"
                name="issueReturnAmount"
              >
                <a-input-number
                  v-model:value="formState.issueReturnAmount"
                  :placeholder="pi.ph('issueReturnAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('transferInQty')"
                name="transferInQty"
              >
                <a-input-number
                  v-model:value="formState.transferInQty"
                  :placeholder="pi.ph('transferInQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('transferInAmount')"
                name="transferInAmount"
              >
                <a-input-number
                  v-model:value="formState.transferInAmount"
                  :placeholder="pi.ph('transferInAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('transferOutQty')"
                name="transferOutQty"
              >
                <a-input-number
                  v-model:value="formState.transferOutQty"
                  :placeholder="pi.ph('transferOutQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('transferOutAmount')"
                name="transferOutAmount"
              >
                <a-input-number
                  v-model:value="formState.transferOutAmount"
                  :placeholder="pi.ph('transferOutAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-3"
        :tab="t('common.page.form.tabs.basicinfo') + ' (4/8)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('adjustInQty')"
                name="adjustInQty"
              >
                <a-input-number
                  v-model:value="formState.adjustInQty"
                  :placeholder="pi.ph('adjustInQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('adjustInAmount')"
                name="adjustInAmount"
              >
                <a-input-number
                  v-model:value="formState.adjustInAmount"
                  :placeholder="pi.ph('adjustInAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('adjustOutQty')"
                name="adjustOutQty"
              >
                <a-input-number
                  v-model:value="formState.adjustOutQty"
                  :placeholder="pi.ph('adjustOutQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('adjustOutAmount')"
                name="adjustOutAmount"
              >
                <a-input-number
                  v-model:value="formState.adjustOutAmount"
                  :placeholder="pi.ph('adjustOutAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('closingQty')"
                name="closingQty"
              >
                <a-input-number
                  v-model:value="formState.closingQty"
                  :placeholder="pi.ph('closingQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('closingAmount')"
                name="closingAmount"
              >
                <a-input-number
                  v-model:value="formState.closingAmount"
                  :placeholder="pi.ph('closingAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netInboundQty')"
                name="netInboundQty"
              >
                <a-input-number
                  v-model:value="formState.netInboundQty"
                  :placeholder="pi.ph('netInboundQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netInboundAmount')"
                name="netInboundAmount"
              >
                <a-input-number
                  v-model:value="formState.netInboundAmount"
                  :placeholder="pi.ph('netInboundAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netSalesQty')"
                name="netSalesQty"
              >
                <a-input-number
                  v-model:value="formState.netSalesQty"
                  :placeholder="pi.ph('netSalesQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netSalesAmount')"
                name="netSalesAmount"
              >
                <a-input-number
                  v-model:value="formState.netSalesAmount"
                  :placeholder="pi.ph('netSalesAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-4"
        :tab="t('common.page.form.tabs.basicinfo') + ' (5/8)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netIssueQty')"
                name="netIssueQty"
              >
                <a-input-number
                  v-model:value="formState.netIssueQty"
                  :placeholder="pi.ph('netIssueQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netIssueAmount')"
                name="netIssueAmount"
              >
                <a-input-number
                  v-model:value="formState.netIssueAmount"
                  :placeholder="pi.ph('netIssueAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netTransferQty')"
                name="netTransferQty"
              >
                <a-input-number
                  v-model:value="formState.netTransferQty"
                  :placeholder="pi.ph('netTransferQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netTransferAmount')"
                name="netTransferAmount"
              >
                <a-input-number
                  v-model:value="formState.netTransferAmount"
                  :placeholder="pi.ph('netTransferAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netAdjustQty')"
                name="netAdjustQty"
              >
                <a-input-number
                  v-model:value="formState.netAdjustQty"
                  :placeholder="pi.ph('netAdjustQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netAdjustAmount')"
                name="netAdjustAmount"
              >
                <a-input-number
                  v-model:value="formState.netAdjustAmount"
                  :placeholder="pi.ph('netAdjustAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netInventoryQty')"
                name="netInventoryQty"
              >
                <a-input-number
                  v-model:value="formState.netInventoryQty"
                  :placeholder="pi.ph('netInventoryQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netInventoryAmount')"
                name="netInventoryAmount"
              >
                <a-input-number
                  v-model:value="formState.netInventoryAmount"
                  :placeholder="pi.ph('netInventoryAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netPurchaseQty')"
                name="netPurchaseQty"
              >
                <a-input-number
                  v-model:value="formState.netPurchaseQty"
                  :placeholder="pi.ph('netPurchaseQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netPurchaseAmount')"
                name="netPurchaseAmount"
              >
                <a-input-number
                  v-model:value="formState.netPurchaseAmount"
                  :placeholder="pi.ph('netPurchaseAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-5"
        :tab="t('common.page.form.tabs.basicinfo') + ' (6/8)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('purchaseInboundQty')"
                name="purchaseInboundQty"
              >
                <a-input-number
                  v-model:value="formState.purchaseInboundQty"
                  :placeholder="pi.ph('purchaseInboundQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('purchaseInboundAmount')"
                name="purchaseInboundAmount"
              >
                <a-input-number
                  v-model:value="formState.purchaseInboundAmount"
                  :placeholder="pi.ph('purchaseInboundAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('productionInboundQty')"
                name="productionInboundQty"
              >
                <a-input-number
                  v-model:value="formState.productionInboundQty"
                  :placeholder="pi.ph('productionInboundQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('productionInboundAmount')"
                name="productionInboundAmount"
              >
                <a-input-number
                  v-model:value="formState.productionInboundAmount"
                  :placeholder="pi.ph('productionInboundAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('stockIssueQty')"
                name="stockIssueQty"
              >
                <a-input-number
                  v-model:value="formState.stockIssueQty"
                  :placeholder="pi.ph('stockIssueQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('stockIssueAmount')"
                name="stockIssueAmount"
              >
                <a-input-number
                  v-model:value="formState.stockIssueAmount"
                  :placeholder="pi.ph('stockIssueAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('productionIssueQty')"
                name="productionIssueQty"
              >
                <a-input-number
                  v-model:value="formState.productionIssueQty"
                  :placeholder="pi.ph('productionIssueQty')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('productionIssueAmount')"
                name="productionIssueAmount"
              >
                <a-input-number
                  v-model:value="formState.productionIssueAmount"
                  :placeholder="pi.ph('productionIssueAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('purchaseVariance')"
                name="purchaseVariance"
              >
                <a-input-number
                  v-model:value="formState.purchaseVariance"
                  :placeholder="pi.ph('purchaseVariance')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('productionVariance')"
                name="productionVariance"
              >
                <a-input-number
                  v-model:value="formState.productionVariance"
                  :placeholder="pi.ph('productionVariance')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-6"
        :tab="t('common.page.form.tabs.basicinfo') + ' (7/8)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="24">
              <a-form-item
                :label="pi.label('salesVariance')"
                name="salesVariance"
              >
                <a-input-number
                  v-model:value="formState.salesVariance"
                  :placeholder="pi.ph('salesVariance')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('otherVariance')"
                name="otherVariance"
              >
                <a-input-number
                  v-model:value="formState.otherVariance"
                  :placeholder="pi.ph('otherVariance')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('currencyCode')"
                name="currencyCode"
              >
                <TaktSelect
                  v-model:value="formState.currencyCode"
                  dict-type="accounting_financial_currency_code"
                  :placeholder="pi.ph('currencyCode')"
                  :disabled="!!formData?.purchaseSalesInventoryId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('psiStatus')"
                name="psiStatus"
              >
                <TaktSelect
                  v-model:value="formState.psiStatus"
                  dict-type="sys_normal_disable"
                  :placeholder="pi.ph('psiStatus')"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-7"
        :tab="t('common.page.form.tabs.basicinfo') + ' (8/8)'"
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
    </TaktFormTabs>
  </a-form>
</template>

<script setup lang="ts">
/**
 * 进销存表维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/accounting/financial/purchase-sales-inventory/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { usePurchaseSalesInventoryI18n } from '../composables/usePurchaseSalesInventoryI18n'

/** 实体字段 i18n */
const pi = usePurchaseSalesInventoryI18n()
import type { PurchaseSalesInventoryCreate } from '@/types/accounting/financial/purchaseSalesInventory.types'
import { RiQuestionLine } from '@remixicon/vue'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useUserStore } from '@/stores/identity/useUserStore'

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
/** 表单内容区高度 class（多 Tab 大表单固定 10 行高度） */
const formContentClass = 'takt-form-content-rows-10'
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')


/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<PurchaseSalesInventoryCreate & { purchaseSalesInventoryId?: string }> | null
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
/** 表单字段默认值（字典 IsDefault=1，来自 TaktDictLineSeedData） */
const FORM_FIELD_DEFAULTS: Record<string, string | number> = {
  currencyCode: "CNY"
}

/** 写入表单默认值（新增 / resetFields / 弹窗再次打开时） */
function applyFormDefaults(target: Record<string, unknown>) {
  Object.assign(target, FORM_FIELD_DEFAULTS)
}

/** Pinia：字典缓存（TaktSelect dict-type 渲染前预热，避免选项空白） */
const dictLineStore = useDictLineStore()

/** 表单挂载时预加载全量字典 */
onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
})



/** 编辑态灌入 formData；新增态恢复默认值（须含 purchaseSalesInventoryId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.purchaseSalesInventoryId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])

      applyScopeDefaults(next)
      Object.assign(formState, next)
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
  },
  { immediate: true }
)

/** 公司/租户切换时，新增态表单同步隔离字段 */
watch(
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture, tenantStore.currentCompanyRelatedPlant] as const,
  () => {
    if (!props.formData?.purchaseSalesInventoryId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  periodCode: [
    {
      required: true,
      message: pi.ph('periodCode'),
      trigger: 'blur'
    }
  ],
  materialCode: [
    {
      required: true,
      message: pi.ph('materialCode'),
      trigger: 'change'
    }
  ],
  warehouseCode: [
    {
      required: true,
      message: pi.ph('warehouseCode'),
      trigger: 'change'
    }
  ],
  valuation: [
    {
      required: true,
      message: pi.ph('valuation'),
      trigger: 'change'
    }
  ],
  openingQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('openingQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('openingQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  openingAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('openingAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('openingAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  inboundQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('inboundQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('inboundQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  inboundAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('inboundAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('inboundAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  outboundQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('outboundQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('outboundQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  outboundAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('outboundAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('outboundAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  salesQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('salesQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('salesQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  salesAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('salesAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('salesAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  salesReturnQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('salesReturnQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('salesReturnQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  salesReturnAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('salesReturnAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('salesReturnAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  issueQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('issueQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('issueQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  issueAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('issueAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('issueAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  issueReturnQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('issueReturnQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('issueReturnQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  issueReturnAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('issueReturnAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('issueReturnAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  transferInQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('transferInQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('transferInQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  transferInAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('transferInAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('transferInAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  transferOutQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('transferOutQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('transferOutQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  transferOutAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('transferOutAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('transferOutAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  adjustInQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('adjustInQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('adjustInQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  adjustInAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('adjustInAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('adjustInAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  adjustOutQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('adjustOutQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('adjustOutQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  adjustOutAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('adjustOutAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('adjustOutAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  closingQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('closingQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('closingQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  closingAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('closingAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('closingAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netInboundQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netInboundQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netInboundQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netInboundAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netInboundAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netInboundAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netSalesQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netSalesQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netSalesQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netSalesAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netSalesAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netSalesAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netIssueQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netIssueQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netIssueQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netIssueAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netIssueAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netIssueAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netTransferQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netTransferQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netTransferQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netTransferAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netTransferAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netTransferAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netAdjustQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netAdjustQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netAdjustQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netAdjustAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netAdjustAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netAdjustAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netInventoryQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netInventoryQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netInventoryQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netInventoryAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netInventoryAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netInventoryAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netPurchaseQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netPurchaseQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netPurchaseQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netPurchaseAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netPurchaseAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netPurchaseAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  purchaseInboundQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('purchaseInboundQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('purchaseInboundQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  purchaseInboundAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('purchaseInboundAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('purchaseInboundAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  productionInboundQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('productionInboundQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('productionInboundQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  productionInboundAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('productionInboundAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('productionInboundAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  stockIssueQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('stockIssueQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('stockIssueQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  stockIssueAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('stockIssueAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('stockIssueAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  productionIssueQty: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('productionIssueQty'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('productionIssueQty'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  productionIssueAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('productionIssueAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('productionIssueAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  purchaseVariance: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('purchaseVariance'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('purchaseVariance'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  productionVariance: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('productionVariance'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('productionVariance'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  salesVariance: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('salesVariance'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('salesVariance'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  otherVariance: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('otherVariance'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('otherVariance'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  currencyCode: [
    {
      required: true,
      message: pi.ph('currencyCode'),
      trigger: 'change'
    }
  ],
  psiStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('psiStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('psiStatus'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = { ...formState }
  if ('openingQty' in payload) {
    const rawopeningQty = payload.openingQty
    if (rawopeningQty === undefined || rawopeningQty === null || rawopeningQty === '') {
      delete payload.openingQty
    } else {
      const numopeningQty = typeof rawopeningQty === 'number' ? rawopeningQty : Number(rawopeningQty)
      if (Number.isFinite(numopeningQty)) payload.openingQty = numopeningQty
      else delete payload.openingQty
    }
  }
  if ('openingAmount' in payload) {
    const rawopeningAmount = payload.openingAmount
    if (rawopeningAmount === undefined || rawopeningAmount === null || rawopeningAmount === '') {
      delete payload.openingAmount
    } else {
      const numopeningAmount = typeof rawopeningAmount === 'number' ? rawopeningAmount : Number(rawopeningAmount)
      if (Number.isFinite(numopeningAmount)) payload.openingAmount = numopeningAmount
      else delete payload.openingAmount
    }
  }
  if ('inboundQty' in payload) {
    const rawinboundQty = payload.inboundQty
    if (rawinboundQty === undefined || rawinboundQty === null || rawinboundQty === '') {
      delete payload.inboundQty
    } else {
      const numinboundQty = typeof rawinboundQty === 'number' ? rawinboundQty : Number(rawinboundQty)
      if (Number.isFinite(numinboundQty)) payload.inboundQty = numinboundQty
      else delete payload.inboundQty
    }
  }
  if ('inboundAmount' in payload) {
    const rawinboundAmount = payload.inboundAmount
    if (rawinboundAmount === undefined || rawinboundAmount === null || rawinboundAmount === '') {
      delete payload.inboundAmount
    } else {
      const numinboundAmount = typeof rawinboundAmount === 'number' ? rawinboundAmount : Number(rawinboundAmount)
      if (Number.isFinite(numinboundAmount)) payload.inboundAmount = numinboundAmount
      else delete payload.inboundAmount
    }
  }
  if ('outboundQty' in payload) {
    const rawoutboundQty = payload.outboundQty
    if (rawoutboundQty === undefined || rawoutboundQty === null || rawoutboundQty === '') {
      delete payload.outboundQty
    } else {
      const numoutboundQty = typeof rawoutboundQty === 'number' ? rawoutboundQty : Number(rawoutboundQty)
      if (Number.isFinite(numoutboundQty)) payload.outboundQty = numoutboundQty
      else delete payload.outboundQty
    }
  }
  if ('outboundAmount' in payload) {
    const rawoutboundAmount = payload.outboundAmount
    if (rawoutboundAmount === undefined || rawoutboundAmount === null || rawoutboundAmount === '') {
      delete payload.outboundAmount
    } else {
      const numoutboundAmount = typeof rawoutboundAmount === 'number' ? rawoutboundAmount : Number(rawoutboundAmount)
      if (Number.isFinite(numoutboundAmount)) payload.outboundAmount = numoutboundAmount
      else delete payload.outboundAmount
    }
  }
  if ('salesQty' in payload) {
    const rawsalesQty = payload.salesQty
    if (rawsalesQty === undefined || rawsalesQty === null || rawsalesQty === '') {
      delete payload.salesQty
    } else {
      const numsalesQty = typeof rawsalesQty === 'number' ? rawsalesQty : Number(rawsalesQty)
      if (Number.isFinite(numsalesQty)) payload.salesQty = numsalesQty
      else delete payload.salesQty
    }
  }
  if ('salesAmount' in payload) {
    const rawsalesAmount = payload.salesAmount
    if (rawsalesAmount === undefined || rawsalesAmount === null || rawsalesAmount === '') {
      delete payload.salesAmount
    } else {
      const numsalesAmount = typeof rawsalesAmount === 'number' ? rawsalesAmount : Number(rawsalesAmount)
      if (Number.isFinite(numsalesAmount)) payload.salesAmount = numsalesAmount
      else delete payload.salesAmount
    }
  }
  if ('salesReturnQty' in payload) {
    const rawsalesReturnQty = payload.salesReturnQty
    if (rawsalesReturnQty === undefined || rawsalesReturnQty === null || rawsalesReturnQty === '') {
      delete payload.salesReturnQty
    } else {
      const numsalesReturnQty = typeof rawsalesReturnQty === 'number' ? rawsalesReturnQty : Number(rawsalesReturnQty)
      if (Number.isFinite(numsalesReturnQty)) payload.salesReturnQty = numsalesReturnQty
      else delete payload.salesReturnQty
    }
  }
  if ('salesReturnAmount' in payload) {
    const rawsalesReturnAmount = payload.salesReturnAmount
    if (rawsalesReturnAmount === undefined || rawsalesReturnAmount === null || rawsalesReturnAmount === '') {
      delete payload.salesReturnAmount
    } else {
      const numsalesReturnAmount = typeof rawsalesReturnAmount === 'number' ? rawsalesReturnAmount : Number(rawsalesReturnAmount)
      if (Number.isFinite(numsalesReturnAmount)) payload.salesReturnAmount = numsalesReturnAmount
      else delete payload.salesReturnAmount
    }
  }
  if ('issueQty' in payload) {
    const rawissueQty = payload.issueQty
    if (rawissueQty === undefined || rawissueQty === null || rawissueQty === '') {
      delete payload.issueQty
    } else {
      const numissueQty = typeof rawissueQty === 'number' ? rawissueQty : Number(rawissueQty)
      if (Number.isFinite(numissueQty)) payload.issueQty = numissueQty
      else delete payload.issueQty
    }
  }
  if ('issueAmount' in payload) {
    const rawissueAmount = payload.issueAmount
    if (rawissueAmount === undefined || rawissueAmount === null || rawissueAmount === '') {
      delete payload.issueAmount
    } else {
      const numissueAmount = typeof rawissueAmount === 'number' ? rawissueAmount : Number(rawissueAmount)
      if (Number.isFinite(numissueAmount)) payload.issueAmount = numissueAmount
      else delete payload.issueAmount
    }
  }
  if ('issueReturnQty' in payload) {
    const rawissueReturnQty = payload.issueReturnQty
    if (rawissueReturnQty === undefined || rawissueReturnQty === null || rawissueReturnQty === '') {
      delete payload.issueReturnQty
    } else {
      const numissueReturnQty = typeof rawissueReturnQty === 'number' ? rawissueReturnQty : Number(rawissueReturnQty)
      if (Number.isFinite(numissueReturnQty)) payload.issueReturnQty = numissueReturnQty
      else delete payload.issueReturnQty
    }
  }
  if ('issueReturnAmount' in payload) {
    const rawissueReturnAmount = payload.issueReturnAmount
    if (rawissueReturnAmount === undefined || rawissueReturnAmount === null || rawissueReturnAmount === '') {
      delete payload.issueReturnAmount
    } else {
      const numissueReturnAmount = typeof rawissueReturnAmount === 'number' ? rawissueReturnAmount : Number(rawissueReturnAmount)
      if (Number.isFinite(numissueReturnAmount)) payload.issueReturnAmount = numissueReturnAmount
      else delete payload.issueReturnAmount
    }
  }
  if ('transferInQty' in payload) {
    const rawtransferInQty = payload.transferInQty
    if (rawtransferInQty === undefined || rawtransferInQty === null || rawtransferInQty === '') {
      delete payload.transferInQty
    } else {
      const numtransferInQty = typeof rawtransferInQty === 'number' ? rawtransferInQty : Number(rawtransferInQty)
      if (Number.isFinite(numtransferInQty)) payload.transferInQty = numtransferInQty
      else delete payload.transferInQty
    }
  }
  if ('transferInAmount' in payload) {
    const rawtransferInAmount = payload.transferInAmount
    if (rawtransferInAmount === undefined || rawtransferInAmount === null || rawtransferInAmount === '') {
      delete payload.transferInAmount
    } else {
      const numtransferInAmount = typeof rawtransferInAmount === 'number' ? rawtransferInAmount : Number(rawtransferInAmount)
      if (Number.isFinite(numtransferInAmount)) payload.transferInAmount = numtransferInAmount
      else delete payload.transferInAmount
    }
  }
  if ('transferOutQty' in payload) {
    const rawtransferOutQty = payload.transferOutQty
    if (rawtransferOutQty === undefined || rawtransferOutQty === null || rawtransferOutQty === '') {
      delete payload.transferOutQty
    } else {
      const numtransferOutQty = typeof rawtransferOutQty === 'number' ? rawtransferOutQty : Number(rawtransferOutQty)
      if (Number.isFinite(numtransferOutQty)) payload.transferOutQty = numtransferOutQty
      else delete payload.transferOutQty
    }
  }
  if ('transferOutAmount' in payload) {
    const rawtransferOutAmount = payload.transferOutAmount
    if (rawtransferOutAmount === undefined || rawtransferOutAmount === null || rawtransferOutAmount === '') {
      delete payload.transferOutAmount
    } else {
      const numtransferOutAmount = typeof rawtransferOutAmount === 'number' ? rawtransferOutAmount : Number(rawtransferOutAmount)
      if (Number.isFinite(numtransferOutAmount)) payload.transferOutAmount = numtransferOutAmount
      else delete payload.transferOutAmount
    }
  }
  if ('adjustInQty' in payload) {
    const rawadjustInQty = payload.adjustInQty
    if (rawadjustInQty === undefined || rawadjustInQty === null || rawadjustInQty === '') {
      delete payload.adjustInQty
    } else {
      const numadjustInQty = typeof rawadjustInQty === 'number' ? rawadjustInQty : Number(rawadjustInQty)
      if (Number.isFinite(numadjustInQty)) payload.adjustInQty = numadjustInQty
      else delete payload.adjustInQty
    }
  }
  if ('adjustInAmount' in payload) {
    const rawadjustInAmount = payload.adjustInAmount
    if (rawadjustInAmount === undefined || rawadjustInAmount === null || rawadjustInAmount === '') {
      delete payload.adjustInAmount
    } else {
      const numadjustInAmount = typeof rawadjustInAmount === 'number' ? rawadjustInAmount : Number(rawadjustInAmount)
      if (Number.isFinite(numadjustInAmount)) payload.adjustInAmount = numadjustInAmount
      else delete payload.adjustInAmount
    }
  }
  if ('adjustOutQty' in payload) {
    const rawadjustOutQty = payload.adjustOutQty
    if (rawadjustOutQty === undefined || rawadjustOutQty === null || rawadjustOutQty === '') {
      delete payload.adjustOutQty
    } else {
      const numadjustOutQty = typeof rawadjustOutQty === 'number' ? rawadjustOutQty : Number(rawadjustOutQty)
      if (Number.isFinite(numadjustOutQty)) payload.adjustOutQty = numadjustOutQty
      else delete payload.adjustOutQty
    }
  }
  if ('adjustOutAmount' in payload) {
    const rawadjustOutAmount = payload.adjustOutAmount
    if (rawadjustOutAmount === undefined || rawadjustOutAmount === null || rawadjustOutAmount === '') {
      delete payload.adjustOutAmount
    } else {
      const numadjustOutAmount = typeof rawadjustOutAmount === 'number' ? rawadjustOutAmount : Number(rawadjustOutAmount)
      if (Number.isFinite(numadjustOutAmount)) payload.adjustOutAmount = numadjustOutAmount
      else delete payload.adjustOutAmount
    }
  }
  if ('closingQty' in payload) {
    const rawclosingQty = payload.closingQty
    if (rawclosingQty === undefined || rawclosingQty === null || rawclosingQty === '') {
      delete payload.closingQty
    } else {
      const numclosingQty = typeof rawclosingQty === 'number' ? rawclosingQty : Number(rawclosingQty)
      if (Number.isFinite(numclosingQty)) payload.closingQty = numclosingQty
      else delete payload.closingQty
    }
  }
  if ('closingAmount' in payload) {
    const rawclosingAmount = payload.closingAmount
    if (rawclosingAmount === undefined || rawclosingAmount === null || rawclosingAmount === '') {
      delete payload.closingAmount
    } else {
      const numclosingAmount = typeof rawclosingAmount === 'number' ? rawclosingAmount : Number(rawclosingAmount)
      if (Number.isFinite(numclosingAmount)) payload.closingAmount = numclosingAmount
      else delete payload.closingAmount
    }
  }
  if ('netInboundQty' in payload) {
    const rawnetInboundQty = payload.netInboundQty
    if (rawnetInboundQty === undefined || rawnetInboundQty === null || rawnetInboundQty === '') {
      delete payload.netInboundQty
    } else {
      const numnetInboundQty = typeof rawnetInboundQty === 'number' ? rawnetInboundQty : Number(rawnetInboundQty)
      if (Number.isFinite(numnetInboundQty)) payload.netInboundQty = numnetInboundQty
      else delete payload.netInboundQty
    }
  }
  if ('netInboundAmount' in payload) {
    const rawnetInboundAmount = payload.netInboundAmount
    if (rawnetInboundAmount === undefined || rawnetInboundAmount === null || rawnetInboundAmount === '') {
      delete payload.netInboundAmount
    } else {
      const numnetInboundAmount = typeof rawnetInboundAmount === 'number' ? rawnetInboundAmount : Number(rawnetInboundAmount)
      if (Number.isFinite(numnetInboundAmount)) payload.netInboundAmount = numnetInboundAmount
      else delete payload.netInboundAmount
    }
  }
  if ('netSalesQty' in payload) {
    const rawnetSalesQty = payload.netSalesQty
    if (rawnetSalesQty === undefined || rawnetSalesQty === null || rawnetSalesQty === '') {
      delete payload.netSalesQty
    } else {
      const numnetSalesQty = typeof rawnetSalesQty === 'number' ? rawnetSalesQty : Number(rawnetSalesQty)
      if (Number.isFinite(numnetSalesQty)) payload.netSalesQty = numnetSalesQty
      else delete payload.netSalesQty
    }
  }
  if ('netSalesAmount' in payload) {
    const rawnetSalesAmount = payload.netSalesAmount
    if (rawnetSalesAmount === undefined || rawnetSalesAmount === null || rawnetSalesAmount === '') {
      delete payload.netSalesAmount
    } else {
      const numnetSalesAmount = typeof rawnetSalesAmount === 'number' ? rawnetSalesAmount : Number(rawnetSalesAmount)
      if (Number.isFinite(numnetSalesAmount)) payload.netSalesAmount = numnetSalesAmount
      else delete payload.netSalesAmount
    }
  }
  if ('netIssueQty' in payload) {
    const rawnetIssueQty = payload.netIssueQty
    if (rawnetIssueQty === undefined || rawnetIssueQty === null || rawnetIssueQty === '') {
      delete payload.netIssueQty
    } else {
      const numnetIssueQty = typeof rawnetIssueQty === 'number' ? rawnetIssueQty : Number(rawnetIssueQty)
      if (Number.isFinite(numnetIssueQty)) payload.netIssueQty = numnetIssueQty
      else delete payload.netIssueQty
    }
  }
  if ('netIssueAmount' in payload) {
    const rawnetIssueAmount = payload.netIssueAmount
    if (rawnetIssueAmount === undefined || rawnetIssueAmount === null || rawnetIssueAmount === '') {
      delete payload.netIssueAmount
    } else {
      const numnetIssueAmount = typeof rawnetIssueAmount === 'number' ? rawnetIssueAmount : Number(rawnetIssueAmount)
      if (Number.isFinite(numnetIssueAmount)) payload.netIssueAmount = numnetIssueAmount
      else delete payload.netIssueAmount
    }
  }
  if ('netTransferQty' in payload) {
    const rawnetTransferQty = payload.netTransferQty
    if (rawnetTransferQty === undefined || rawnetTransferQty === null || rawnetTransferQty === '') {
      delete payload.netTransferQty
    } else {
      const numnetTransferQty = typeof rawnetTransferQty === 'number' ? rawnetTransferQty : Number(rawnetTransferQty)
      if (Number.isFinite(numnetTransferQty)) payload.netTransferQty = numnetTransferQty
      else delete payload.netTransferQty
    }
  }
  if ('netTransferAmount' in payload) {
    const rawnetTransferAmount = payload.netTransferAmount
    if (rawnetTransferAmount === undefined || rawnetTransferAmount === null || rawnetTransferAmount === '') {
      delete payload.netTransferAmount
    } else {
      const numnetTransferAmount = typeof rawnetTransferAmount === 'number' ? rawnetTransferAmount : Number(rawnetTransferAmount)
      if (Number.isFinite(numnetTransferAmount)) payload.netTransferAmount = numnetTransferAmount
      else delete payload.netTransferAmount
    }
  }
  if ('netAdjustQty' in payload) {
    const rawnetAdjustQty = payload.netAdjustQty
    if (rawnetAdjustQty === undefined || rawnetAdjustQty === null || rawnetAdjustQty === '') {
      delete payload.netAdjustQty
    } else {
      const numnetAdjustQty = typeof rawnetAdjustQty === 'number' ? rawnetAdjustQty : Number(rawnetAdjustQty)
      if (Number.isFinite(numnetAdjustQty)) payload.netAdjustQty = numnetAdjustQty
      else delete payload.netAdjustQty
    }
  }
  if ('netAdjustAmount' in payload) {
    const rawnetAdjustAmount = payload.netAdjustAmount
    if (rawnetAdjustAmount === undefined || rawnetAdjustAmount === null || rawnetAdjustAmount === '') {
      delete payload.netAdjustAmount
    } else {
      const numnetAdjustAmount = typeof rawnetAdjustAmount === 'number' ? rawnetAdjustAmount : Number(rawnetAdjustAmount)
      if (Number.isFinite(numnetAdjustAmount)) payload.netAdjustAmount = numnetAdjustAmount
      else delete payload.netAdjustAmount
    }
  }
  if ('netInventoryQty' in payload) {
    const rawnetInventoryQty = payload.netInventoryQty
    if (rawnetInventoryQty === undefined || rawnetInventoryQty === null || rawnetInventoryQty === '') {
      delete payload.netInventoryQty
    } else {
      const numnetInventoryQty = typeof rawnetInventoryQty === 'number' ? rawnetInventoryQty : Number(rawnetInventoryQty)
      if (Number.isFinite(numnetInventoryQty)) payload.netInventoryQty = numnetInventoryQty
      else delete payload.netInventoryQty
    }
  }
  if ('netInventoryAmount' in payload) {
    const rawnetInventoryAmount = payload.netInventoryAmount
    if (rawnetInventoryAmount === undefined || rawnetInventoryAmount === null || rawnetInventoryAmount === '') {
      delete payload.netInventoryAmount
    } else {
      const numnetInventoryAmount = typeof rawnetInventoryAmount === 'number' ? rawnetInventoryAmount : Number(rawnetInventoryAmount)
      if (Number.isFinite(numnetInventoryAmount)) payload.netInventoryAmount = numnetInventoryAmount
      else delete payload.netInventoryAmount
    }
  }
  if ('netPurchaseQty' in payload) {
    const rawnetPurchaseQty = payload.netPurchaseQty
    if (rawnetPurchaseQty === undefined || rawnetPurchaseQty === null || rawnetPurchaseQty === '') {
      delete payload.netPurchaseQty
    } else {
      const numnetPurchaseQty = typeof rawnetPurchaseQty === 'number' ? rawnetPurchaseQty : Number(rawnetPurchaseQty)
      if (Number.isFinite(numnetPurchaseQty)) payload.netPurchaseQty = numnetPurchaseQty
      else delete payload.netPurchaseQty
    }
  }
  if ('netPurchaseAmount' in payload) {
    const rawnetPurchaseAmount = payload.netPurchaseAmount
    if (rawnetPurchaseAmount === undefined || rawnetPurchaseAmount === null || rawnetPurchaseAmount === '') {
      delete payload.netPurchaseAmount
    } else {
      const numnetPurchaseAmount = typeof rawnetPurchaseAmount === 'number' ? rawnetPurchaseAmount : Number(rawnetPurchaseAmount)
      if (Number.isFinite(numnetPurchaseAmount)) payload.netPurchaseAmount = numnetPurchaseAmount
      else delete payload.netPurchaseAmount
    }
  }
  if ('purchaseInboundQty' in payload) {
    const rawpurchaseInboundQty = payload.purchaseInboundQty
    if (rawpurchaseInboundQty === undefined || rawpurchaseInboundQty === null || rawpurchaseInboundQty === '') {
      delete payload.purchaseInboundQty
    } else {
      const numpurchaseInboundQty = typeof rawpurchaseInboundQty === 'number' ? rawpurchaseInboundQty : Number(rawpurchaseInboundQty)
      if (Number.isFinite(numpurchaseInboundQty)) payload.purchaseInboundQty = numpurchaseInboundQty
      else delete payload.purchaseInboundQty
    }
  }
  if ('purchaseInboundAmount' in payload) {
    const rawpurchaseInboundAmount = payload.purchaseInboundAmount
    if (rawpurchaseInboundAmount === undefined || rawpurchaseInboundAmount === null || rawpurchaseInboundAmount === '') {
      delete payload.purchaseInboundAmount
    } else {
      const numpurchaseInboundAmount = typeof rawpurchaseInboundAmount === 'number' ? rawpurchaseInboundAmount : Number(rawpurchaseInboundAmount)
      if (Number.isFinite(numpurchaseInboundAmount)) payload.purchaseInboundAmount = numpurchaseInboundAmount
      else delete payload.purchaseInboundAmount
    }
  }
  if ('productionInboundQty' in payload) {
    const rawproductionInboundQty = payload.productionInboundQty
    if (rawproductionInboundQty === undefined || rawproductionInboundQty === null || rawproductionInboundQty === '') {
      delete payload.productionInboundQty
    } else {
      const numproductionInboundQty = typeof rawproductionInboundQty === 'number' ? rawproductionInboundQty : Number(rawproductionInboundQty)
      if (Number.isFinite(numproductionInboundQty)) payload.productionInboundQty = numproductionInboundQty
      else delete payload.productionInboundQty
    }
  }
  if ('productionInboundAmount' in payload) {
    const rawproductionInboundAmount = payload.productionInboundAmount
    if (rawproductionInboundAmount === undefined || rawproductionInboundAmount === null || rawproductionInboundAmount === '') {
      delete payload.productionInboundAmount
    } else {
      const numproductionInboundAmount = typeof rawproductionInboundAmount === 'number' ? rawproductionInboundAmount : Number(rawproductionInboundAmount)
      if (Number.isFinite(numproductionInboundAmount)) payload.productionInboundAmount = numproductionInboundAmount
      else delete payload.productionInboundAmount
    }
  }
  if ('stockIssueQty' in payload) {
    const rawstockIssueQty = payload.stockIssueQty
    if (rawstockIssueQty === undefined || rawstockIssueQty === null || rawstockIssueQty === '') {
      delete payload.stockIssueQty
    } else {
      const numstockIssueQty = typeof rawstockIssueQty === 'number' ? rawstockIssueQty : Number(rawstockIssueQty)
      if (Number.isFinite(numstockIssueQty)) payload.stockIssueQty = numstockIssueQty
      else delete payload.stockIssueQty
    }
  }
  if ('stockIssueAmount' in payload) {
    const rawstockIssueAmount = payload.stockIssueAmount
    if (rawstockIssueAmount === undefined || rawstockIssueAmount === null || rawstockIssueAmount === '') {
      delete payload.stockIssueAmount
    } else {
      const numstockIssueAmount = typeof rawstockIssueAmount === 'number' ? rawstockIssueAmount : Number(rawstockIssueAmount)
      if (Number.isFinite(numstockIssueAmount)) payload.stockIssueAmount = numstockIssueAmount
      else delete payload.stockIssueAmount
    }
  }
  if ('productionIssueQty' in payload) {
    const rawproductionIssueQty = payload.productionIssueQty
    if (rawproductionIssueQty === undefined || rawproductionIssueQty === null || rawproductionIssueQty === '') {
      delete payload.productionIssueQty
    } else {
      const numproductionIssueQty = typeof rawproductionIssueQty === 'number' ? rawproductionIssueQty : Number(rawproductionIssueQty)
      if (Number.isFinite(numproductionIssueQty)) payload.productionIssueQty = numproductionIssueQty
      else delete payload.productionIssueQty
    }
  }
  if ('productionIssueAmount' in payload) {
    const rawproductionIssueAmount = payload.productionIssueAmount
    if (rawproductionIssueAmount === undefined || rawproductionIssueAmount === null || rawproductionIssueAmount === '') {
      delete payload.productionIssueAmount
    } else {
      const numproductionIssueAmount = typeof rawproductionIssueAmount === 'number' ? rawproductionIssueAmount : Number(rawproductionIssueAmount)
      if (Number.isFinite(numproductionIssueAmount)) payload.productionIssueAmount = numproductionIssueAmount
      else delete payload.productionIssueAmount
    }
  }
  if ('purchaseVariance' in payload) {
    const rawpurchaseVariance = payload.purchaseVariance
    if (rawpurchaseVariance === undefined || rawpurchaseVariance === null || rawpurchaseVariance === '') {
      delete payload.purchaseVariance
    } else {
      const numpurchaseVariance = typeof rawpurchaseVariance === 'number' ? rawpurchaseVariance : Number(rawpurchaseVariance)
      if (Number.isFinite(numpurchaseVariance)) payload.purchaseVariance = numpurchaseVariance
      else delete payload.purchaseVariance
    }
  }
  if ('productionVariance' in payload) {
    const rawproductionVariance = payload.productionVariance
    if (rawproductionVariance === undefined || rawproductionVariance === null || rawproductionVariance === '') {
      delete payload.productionVariance
    } else {
      const numproductionVariance = typeof rawproductionVariance === 'number' ? rawproductionVariance : Number(rawproductionVariance)
      if (Number.isFinite(numproductionVariance)) payload.productionVariance = numproductionVariance
      else delete payload.productionVariance
    }
  }
  if ('salesVariance' in payload) {
    const rawsalesVariance = payload.salesVariance
    if (rawsalesVariance === undefined || rawsalesVariance === null || rawsalesVariance === '') {
      delete payload.salesVariance
    } else {
      const numsalesVariance = typeof rawsalesVariance === 'number' ? rawsalesVariance : Number(rawsalesVariance)
      if (Number.isFinite(numsalesVariance)) payload.salesVariance = numsalesVariance
      else delete payload.salesVariance
    }
  }
  if ('otherVariance' in payload) {
    const rawotherVariance = payload.otherVariance
    if (rawotherVariance === undefined || rawotherVariance === null || rawotherVariance === '') {
      delete payload.otherVariance
    } else {
      const numotherVariance = typeof rawotherVariance === 'number' ? rawotherVariance : Number(rawotherVariance)
      if (Number.isFinite(numotherVariance)) payload.otherVariance = numotherVariance
      else delete payload.otherVariance
    }
  }
  if ('psiStatus' in payload) {
    const rawpsiStatus = payload.psiStatus
    if (rawpsiStatus === undefined || rawpsiStatus === null || rawpsiStatus === '') {
      delete payload.psiStatus
    } else {
      const numpsiStatus = typeof rawpsiStatus === 'number' ? rawpsiStatus : Number(rawpsiStatus)
      if (Number.isFinite(numpsiStatus)) payload.psiStatus = numpsiStatus
      else delete payload.psiStatus
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.purchaseSalesInventoryId) {
    payload.purchaseSalesInventoryId = props.formData.purchaseSalesInventoryId
    delete payload.numberingRuleCode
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
  applyScopeDefaults(formState, !props.formData?.purchaseSalesInventoryId)

  activeTab.value = 'tab-0'
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

<style scoped lang="css">
:deep(.ant-tabs-content-holder) {
  min-height: 50vh;
}

:deep(.ant-tabs-tabpane) {
  min-height: 50vh;
}
</style>
