<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/sales/quotation/components -->
<!-- 文件名称：QuotationForm.vue -->
<!-- 功能描述：销售报价实体维护弹窗内嵌表单（上主下从各占约 1/2 级联保存）。由 generate-vue-master-detail-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form quotation-form flex h-full min-h-0 flex-col overflow-hidden"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <!-- 上：主表（弹窗视口约 1/2） -->
    <div class="quotation-form__master min-h-0 flex-1 overflow-hidden">
    <a-tabs
      v-model:active-key="activeTab"
      class="quotation-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('logistics.sales.quotation.page.tabHeader')"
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
                :label="t('common.page.form.numberingRule')"
                name="numberingRuleCode"
              >
                <TaktSelect
                  v-model:value="formState.numberingRuleCode"
                  api-url="TaktNumberings/options"
                  :api-params="{ documentType: '销售报价', keyword: '销售报价编码' }"
                  :placeholder="t('common.page.form.placeholder.selectonly')"
                  :disabled="!!formData?.salesQuotationHeaderId || loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('salesQuotationCode')"
                name="salesQuotationCode"
              >
                <a-input
                  v-model:value="formState.salesQuotationCode"
                  :placeholder="t('common.page.form.numberingCodePreview')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('customerCode')"
                name="customerCode"
              >
                <TaktSelect
                  v-model:value="formState.customerCode"
                  api-url="TaktCustomers/options"
                  :placeholder="pi.ph('customerCode')"
                  :disabled="!!formData?.salesQuotationHeaderId"
                  @change="handleCustomerChange"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('customerName1')"
                name="customerName1"
              >
                <a-input
                  v-model:value="formState.customerName1"
                  :placeholder="pi.ph('customerName1')"
                  show-count
                  :maxlength="140"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('quotationDate')"
                name="quotationDate"
              >
                <a-date-picker
                  v-model:value="formState.quotationDate"
                  :placeholder="pi.ph('quotationDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('validFrom')"
                name="validFrom"
              >
                <a-date-picker
                  v-model:value="formState.validFrom"
                  :placeholder="pi.ph('validFrom')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('validTo')"
                name="validTo"
              >
                <a-date-picker
                  v-model:value="formState.validTo"
                  :placeholder="pi.ph('validTo')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('plannedDeliveryTime')"
                name="plannedDeliveryTime"
              >
                <a-input-number
                  v-model:value="formState.plannedDeliveryTime"
                  :placeholder="pi.ph('plannedDeliveryTime')"
                  :min="0"
                  :precision="0"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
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
                :label="t('common.page.form.numberingRule')"
                name="numberingRuleCode"
              >
                <TaktSelect
                  v-model:value="formState.numberingRuleCode"
                  api-url="TaktNumberings/options"
                  :api-params="{ documentType: '销售报价', keyword: '销售报价编码' }"
                  :placeholder="t('common.page.form.placeholder.selectonly')"
                  :disabled="!!formData?.salesQuotationHeaderId || loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('salesQuotationCode')"
                name="salesQuotationCode"
              >
                <a-input
                  v-model:value="formState.salesQuotationCode"
                  :placeholder="t('common.page.form.numberingCodePreview')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('customerCode')"
                name="customerCode"
              >
                <TaktSelect
                  v-model:value="formState.customerCode"
                  api-url="TaktCustomers/options"
                  :placeholder="pi.ph('customerCode')"
                  :disabled="!!formData?.salesQuotationHeaderId"
                  @change="handleCustomerChange"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('customerName1')"
                name="customerName1"
              >
                <a-input
                  v-model:value="formState.customerName1"
                  :placeholder="pi.ph('customerName1')"
                  show-count
                  :maxlength="140"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('quotationDate')"
                name="quotationDate"
              >
                <a-date-picker
                  v-model:value="formState.quotationDate"
                  :placeholder="pi.ph('quotationDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('validFrom')"
                name="validFrom"
              >
                <a-date-picker
                  v-model:value="formState.validFrom"
                  :placeholder="pi.ph('validFrom')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('validTo')"
                name="validTo"
              >
                <a-date-picker
                  v-model:value="formState.validTo"
                  :placeholder="pi.ph('validTo')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('minOrderQuantity')"
                name="minOrderQuantity"
              >
                <a-input-number
                  v-model:value="formState.minOrderQuantity"
                  :placeholder="pi.ph('minOrderQuantity')"
                  :min="0"
                  :precision="4"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('salesGroup')"
                name="salesGroup"
              >
                <TaktSelect
                  v-model:value="formState.salesGroup"
                  api-url="TaktSalesGroups/options"
                  :placeholder="pi.ph('salesGroup')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('salesQuotationType')"
                name="salesQuotationType"
              >
                <TaktSelect
                  v-model:value="formState.salesQuotationType"
                  dict-type="logistics_order_type"
                  dict-group="2"
                  :placeholder="pi.ph('salesQuotationType')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('pricingProcedure')"
                name="pricingProcedure"
              >
                <TaktSelect
                  v-model:value="formState.pricingProcedure"
                  dict-type="logistics_pricing_procedure"
                  dict-group="V"
                  :placeholder="pi.ph('pricingProcedure')"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-1"
        :tab="t('logistics.sales.quotation.page.tabPrice')"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="t('common.page.form.numberingRule')"
                name="pricingConditionNumberingRuleCode"
              >
                <TaktSelect
                  v-model:value="formState.pricingConditionNumberingRuleCode"
                  api-url="TaktNumberings/options"
                  :api-params="{ documentType: '销售报价', keyword: '定价条件编码' }"
                  :placeholder="t('common.page.form.placeholder.selectonly')"
                  :disabled="!!formData?.salesQuotationHeaderId || loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('pricingConditionCode')"
                name="pricingConditionCode"
              >
                <a-input
                  v-model:value="formState.pricingConditionCode"
                  :placeholder="t('common.page.form.numberingCodePreview')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalQuantity')"
                name="totalQuantity"
              >
                <a-input-number
                  v-model:value="formState.totalQuantity"
                  :placeholder="pi.ph('totalQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('discountAmount')"
                name="discountAmount"
              >
                <a-input-number
                  v-model:value="formState.discountAmount"
                  :placeholder="pi.ph('discountAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('currencyCode')"
                name="currencyCode"
              >
                <TaktSelect
                  v-model:value="formState.currencyCode"
                  dict-type="accounting_financial_currency_code"
                  :placeholder="pi.ph('currencyCode')"
                  :disabled="!!formData?.salesQuotationHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('taxCode')"
                name="taxCode"
              >
                <TaktSelect
                  v-model:value="formState.taxCode"
                  api-url="TaktTaxCodes/options"
                  :placeholder="pi.ph('taxCode')"
                  :disabled="!!formData?.salesQuotationHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('taxRate')"
                name="taxRate"
              >
                <a-input-number
                  v-model:value="formState.taxRate"
                  :placeholder="pi.ph('taxRate')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('taxAmount')"
                name="taxAmount"
              >
                <a-input-number
                  v-model:value="formState.taxAmount"
                  :placeholder="pi.ph('taxAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-2"
        :tab="t('logistics.sales.quotation.page.tabCost')"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item :label="pi.label('quotationAmountMoving')" name="quotationAmountMoving">
                <a-input-number v-model:value="formState.quotationAmountMoving" class="w-full" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('quotationAmountStandard')" name="quotationAmountStandard">
                <a-input-number v-model:value="formState.quotationAmountStandard" class="w-full" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('quotationAmountPurchase')" name="quotationAmountPurchase">
                <a-input-number v-model:value="formState.quotationAmountPurchase" class="w-full" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('totalAmountMoving')" name="totalAmountMoving">
                <a-input-number v-model:value="formState.totalAmountMoving" class="w-full" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('actualAmountMoving')" name="actualAmountMoving">
                <a-input-number v-model:value="formState.actualAmountMoving" class="w-full" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('totalAmountStandard')" name="totalAmountStandard">
                <a-input-number v-model:value="formState.totalAmountStandard" class="w-full" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('actualAmountStandard')" name="actualAmountStandard">
                <a-input-number v-model:value="formState.actualAmountStandard" class="w-full" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('totalAmountPurchase')" name="totalAmountPurchase">
                <a-input-number v-model:value="formState.totalAmountPurchase" class="w-full" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('actualAmountPurchase')" name="actualAmountPurchase">
                <a-input-number v-model:value="formState.actualAmountPurchase" class="w-full" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('laborHourRate')"
                name="laborHourRate"
              >
                <a-input-number
                  v-model:value="formState.laborHourRate"
                  :placeholder="pi.ph('laborHourRate')"
                  :min="0"
                  :precision="4"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('manufacturingHourRate')"
                name="manufacturingHourRate"
              >
                <a-input-number
                  v-model:value="formState.manufacturingHourRate"
                  :placeholder="pi.ph('manufacturingHourRate')"
                  :min="0"
                  :precision="4"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('costingDate')"
                name="costingDate"
              >
                <a-date-picker
                  v-model:value="formState.costingDate"
                  :placeholder="pi.ph('costingDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('hasSalesOrder')"
                name="hasSalesOrder"
              >
                <TaktSelect
                  v-model:value="formState.hasSalesOrder"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('hasSalesOrder')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('quotationStatus')"
                name="quotationStatus"
              >
                <TaktSelect
                  v-model:value="formState.quotationStatus"
                  dict-type="logistics_order_status"
                  dict-group="2"
                  :placeholder="pi.ph('quotationStatus')"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-3"
        :tab="t('logistics.sales.quotation.page.tabScope')"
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
    <!-- 下：四个子表。产品行随主表保存；构成/工序由重算写入；模具按成品行另存 -->
    <div
      ref="detailHostRef"
      class="quotation-form__detail flex min-h-0 flex-1 flex-col overflow-hidden"
    >
    <a-tabs
      v-model:active-key="detailTab"
      class="quotation-form-detail-tabs"
    >
      <a-tab-pane
        key="product"
        :tab="t('logistics.sales.quotation.page.productSectionTitle')"
      >
    <div class="mb-2 flex items-center gap-2">
      <span class="shrink-0 text-sm text-text">{{ t('logistics.sales.quotation.page.modelCode') }}</span>
      <TaktSelect
        v-model:value="selectedModelCode"
        class="w-64"
        api-url="TaktBomMaterialCosts/model-options"
        :api-params="modelOptionParams"
        :get-popup-container="getSelectPopupContainer"
        :disabled="loading || !modelOptionParams"
        allow-clear
        show-search
        @change="handleModelChange"
      />
      <span class="shrink-0 text-sm text-text">{{ t('logistics.sales.quotation.page.productCode') }}</span>
      <TaktSelect
        v-model:value="selectedProductCode"
        class="w-72"
        api-url="TaktBomMaterialCosts/product-options"
        :api-params="productOptionParams"
        :get-popup-container="getSelectPopupContainer"
        :disabled="loading || !productOptionParams"
        allow-clear
        show-search
        @change="handleLinkedProductChange"
      />
    </div>
    <TaktEditableTable
      ref="salesQuotationProductTableRef"
      v-model="childSalesQuotationProductRows"
      :columns="salesQuotationProductFormColumns"
      id-field="salesQuotationProductId"
      :default-row="createDefaultSalesQuotationProductRow"
      :show-add="false"
      :show-delete="false"
      :show-toolbar="false"
      :disabled="loading"
      :enable-vertical-scroll="true"
      :scroll="{ y: productScrollYPx }"
      section-border
      class="w-full min-h-0 min-w-0 flex-1"
    >
      <template #cell-materialDescription="{ record }">
        <a-input
          v-model:value="record.materialDescription"
          class="w-full"
          :maxlength="40"
          disabled
        />
      </template>
      <template #cell-hsCode="{ record }">
        <a-input
          v-model:value="record.hsCode"
          class="w-full"
          :maxlength="20"
          disabled
        />
      </template>
      <template #cell-salesPerUnit="{ record }">
        <TaktSelect
          v-model:value="record.salesPerUnit"
          dict-type="logistics_materials_price_unit_param"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="salesQuotationProductPi.ph('salesPerUnit')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-discountRate="{ record }">
        <TaktSelect
          v-model:value="record.discountRate"
          dict-type="logistics_sales_discount_rate_param"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="salesQuotationProductPi.ph('discountRate')"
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
          :placeholder="salesQuotationProductPi.ph('isObsolete')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-taxCode="{ record }">
        <TaktSelect
          v-model:value="record.taxCode"
          api-url="TaktTaxCodes/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="salesQuotationProductPi.ph('taxCode')"
          :disabled="loading"
          allow-clear
        />
      </template>
    </TaktEditableTable>
      </a-tab-pane>
      <a-tab-pane
        key="component"
        :tab="t('logistics.sales.quotation.page.tabComponents')"
      >
        <div class="flex h-full min-h-0 flex-col gap-2">
          <div class="flex justify-end">
            <a-button
              :disabled="componentTreeProducts.length === 0"
              @click="componentTreeVisible = true"
            >
              {{ t('common.page.button.detail') }}
            </a-button>
          </div>
          <a-table
            class="min-h-0 flex-1"
            size="small"
            virtual
            :pagination="false"
            :columns="componentColumns"
            :data-source="filteredComponents"
            :row-key="componentRowKey"
            :scroll="{ x: 2800, y: detailScrollYPx }"
            :locale="{ emptyText: t('logistics.sales.quotation.page.componentsEmpty') }"
          />
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="operation"
        :tab="t('logistics.sales.quotation.page.tabOperations')"
      >
        <div class="flex h-full min-h-0 flex-col gap-2">
          <a-table
            class="min-h-0 flex-1"
            size="small"
            virtual
            :pagination="false"
            :columns="operationColumns"
            :data-source="filteredOperations"
            :row-key="operationRowKey"
            :scroll="{ x: 980, y: detailScrollYPx }"
            :locale="{ emptyText: t('logistics.sales.quotation.page.operationsEmpty') }"
          />
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="mold"
        :tab="t('logistics.sales.quotation.page.tabMolds')"
      >
        <div class="flex h-full min-h-0 flex-col gap-2">
          <a-table
            class="min-h-0 flex-1"
            size="small"
            virtual
            :pagination="false"
            :columns="moldColumns"
            :data-source="filteredMolds"
            :row-key="moldRowKey"
            :scroll="{ x: 1060, y: detailScrollYPx }"
            :locale="{ emptyText: t('logistics.sales.quotation.page.moldsEmpty') }"
          >
            <template #bodyCell="{ column, record, text }">
              <template v-if="column.key === 'moldUnitPrice'">
                <a-input-number
                  :value="clampMoldPrice(record.moldUnitPrice)"
                  :min="0"
                  :precision="5"
                  class="w-full"
                  @change="(value: number | string | null) => { record.moldUnitPrice = clampMoldPrice(value) }"
                />
              </template>
              <template v-else-if="column.key === 'moldAmount'">
                <a-input-number
                  :value="clampMoldPrice(record.moldAmount)"
                  :min="0"
                  :precision="5"
                  class="w-full"
                  @change="(value: number | string | null) => { record.moldAmount = clampMoldPrice(value) }"
                />
              </template>
              <template v-else-if="column.key === 'unitMoldCost'">
                <a-input-number
                  :value="clampMoldPrice(record.unitMoldCost)"
                  :min="0"
                  :precision="5"
                  class="w-full"
                  @change="(value: number | string | null) => { record.unitMoldCost = clampMoldPrice(value) }"
                />
              </template>
              <template v-else-if="column.key === 'action'">
                <a-button
                  type="link"
                  danger
                  size="small"
                  @click="handleRemovePreviewMold(record as SalesQuotationMold)"
                >
                  {{ t('common.page.button.delete') }}
                </a-button>
              </template>
              <template v-else>
                {{ text }}
              </template>
            </template>
          </a-table>
        </div>
      </a-tab-pane>
    </a-tabs>
    </div>
    <QuotationComponentTree
      v-model:open="componentTreeVisible"
      :products="componentTreeProducts"
      :components="componentRows"
    />
  </a-form>
</template>

<script setup lang="ts">
/**
 * Takt销售报价实体维护表单 · 由 generate-vue-master-detail-from-api.cjs 根据 types/api 生成
 * @module views/logistics/sales/quotation/components
 */
import { useI18n } from 'vue-i18n'
import type { Rule } from 'ant-design-vue/es/form'
import { useSalesQuotationI18n } from '../composables/useQuotationI18n'
import { useTaktFormNumbering } from '@/composables/useTaktFormNumbering'

/** 实体字段 i18n */
const pi = useSalesQuotationI18n()

import type { TableColumnsType } from 'ant-design-vue'
import type { SalesQuotationHeaderCreate } from '@/types/logistics/sales/quotationHeader.types'
import { previewSalesQuotationMaterialBreakdown, previewSalesQuotationModelBreakdown } from '@/api/logistics/sales/quotationHeader.api'
import { getModelDestinationOptionsByMaterial } from '@/api/logistics/materials/modelDestination.api'
import type { SalesQuotationComponent } from '@/types/logistics/sales/quotationComponent.types'
import QuotationComponentTree from './QuotationComponentTree.vue'
import type { SalesQuotationMaterialBreakdown, SalesQuotationModelBreakdown } from '@/types/logistics/sales/quotationHeader.types'
import type { SalesQuotationMold } from '@/types/logistics/sales/quotationMold.types'
import type { SalesQuotationOperation } from '@/types/logistics/sales/quotationOperation.types'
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
/** 表单内容区高度 class（字段多时 tab-10 行） */
const formContentClass = computed(() => (formFields.length > 10 ? 'takt-form-content-rows-10' : 'takt-form-content-rows-5'))
/** 当前激活的主表 Tab key */
const activeTab = ref('tab-0')
/** 当前激活的子表 Tab */
const detailTab = ref('product')
/** 构成/工序/模具所挂的成品行 */
const selectedProductId = ref<string | undefined>(undefined)
/** 机种（TaktBomMaterialCosts/model-options） */
const selectedModelCode = ref<string | undefined>(undefined)
/** 产品（TaktBomMaterialCosts/product-options，随机种联动） */
const selectedProductCode = ref<string | undefined>(undefined)
/** 已经按该机种展开过，避免回填时重复请求 */
const appliedModelCode = ref('')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["tenantCode","companyCode","cultureCode","plantCode","salesQuotationCode","customerCode","customerName1","quotationDate","validFrom","validTo","plannedDeliveryTime","minOrderQuantity","salesGroup","salesQuotationType","pricingProcedure","pricingConditionCode","totalQuantity","discountAmount","currencyCode","taxCode","taxRate","taxAmount","quotationAmountMoving","totalAmountMoving","actualAmountMoving","quotationAmountStandard","totalAmountStandard","actualAmountStandard","quotationAmountPurchase","totalAmountPurchase","actualAmountPurchase","laborHourRate","manufacturingHourRate","costingDate","hasSalesOrder","quotationStatus","extField","remark"]

import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { useSalesQuotationProductI18n } from '../composables/useQuotationProductI18n'

const salesQuotationProductPi = useSalesQuotationProductI18n()

/** 弹窗/表格内 TaktSelect 下拉挂载容器（避免 overflow 裁剪与表头列错位） */
function getSelectPopupContainer(triggerNode?: HTMLElement): HTMLElement {
  return triggerNode?.ownerDocument?.body ?? document.body
}

const childSalesQuotationProductRows = ref<Record<string, unknown>[]>([])
/** 详情带回的构成组件 */
const componentRows = ref<SalesQuotationComponent[]>([])
/** 详情带回的工序 */
const operationRows = ref<SalesQuotationOperation[]>([])
/** 详情带回的模具 */
const moldRows = ref<SalesQuotationMold[]>([])
/** 已带出或加载过模具清单的成品行，保存时按当前行提交，避免重算把删掉的模具加回 */
const moldManagedOwnerKeys = ref(new Set<string>())
const salesQuotationProductTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 是否已持久化的子表行 */
function isPersistedSalesQuotationProductRow(row: Record<string, unknown>): boolean {
  const id = row.salesQuotationProductId
  if (id == null || id === '') {
    return false
  }
  return String(id) !== '0'
}

/** 子表 salesQuotationProduct 可编辑列（对齐 TaktSalesQuotationProduct 必填/手输字段） */
/**
 * 成品行表单列，顺序与 TaktSalesQuotationProduct 业务列一致
 * @param key 字段名
 * @param width 列宽
 * @param readonly 重算回填列只读
 * @param extra 日期等编辑器
 * @returns 可编辑表列
 */
function productFormColumn(
  key: string,
  width: number,
  readonly = false,
  extra?: Partial<TaktEditableTableColumn>,
): TaktEditableTableColumn {
  return {
    key,
    title: salesQuotationProductPi.label(key),
    width,
    readonly,
    ...extra,
  }
}

const salesQuotationProductFormColumns = computed<TaktEditableTableColumn[]>(() => [
  productFormColumn('lineNumber', 80, true),
  productFormColumn('modelCode', 140, true),
  productFormColumn('materialCode', 140, true),
  productFormColumn('materialDescription', 160, true),
  productFormColumn('materialSpecification', 160, true),
  productFormColumn('hsCode', 120, true),
  productFormColumn('salesUnit', 120, true),
  productFormColumn('quotationQuantity', 120),
  productFormColumn('salesPerUnit', 120),
  productFormColumn('quotationUnitPrice', 130),
  productFormColumn('quotationUnitPriceMoving', 140, true),
  productFormColumn('quotationUnitPriceStandard', 140, true),
  productFormColumn('quotationUnitPricePurchase', 140, true),
  productFormColumn('stdMinutes', 110, true),
  productFormColumn('stdShorts', 110, true),
  productFormColumn('materialCostMoving', 120, true),
  productFormColumn('materialCostStandard', 120, true),
  productFormColumn('materialCostPurchase', 120, true),
  productFormColumn('laborCost', 110, true),
  productFormColumn('manufacturingCost', 120, true),
  productFormColumn('packagingCost', 110),
  productFormColumn('transportationCost', 110),
  productFormColumn('customsCost', 110),
  productFormColumn('moldCost', 110, true),
  productFormColumn('developmentCost', 110),
  productFormColumn('managementCost', 110),
  productFormColumn('riskCost', 110),
  productFormColumn('unitCostMoving', 120, true),
  productFormColumn('unitCostStandard', 120, true),
  productFormColumn('unitCostPurchase', 120, true),
  productFormColumn('profitRate', 100),
  productFormColumn('profitAmountMoving', 120, true),
  productFormColumn('profitAmountStandard', 120, true),
  productFormColumn('profitAmountPurchase', 120, true),
  productFormColumn('suggestedUnitPriceMoving', 130, true),
  productFormColumn('suggestedUnitPriceStandard', 130, true),
  productFormColumn('suggestedUnitPricePurchase', 130, true),
  productFormColumn('costingDate', 140, false, { editor: 'datePicker', valueFormat: 'YYYY-MM-DD' }),
  productFormColumn('isPriceOverridden', 110, true),
  productFormColumn('discountRate', 120),
  productFormColumn('discountAmount', 120),
  productFormColumn('taxCode', 110),
  productFormColumn('taxIncludedAmount', 120, true),
  productFormColumn('untaxedAmount', 120, true),
  productFormColumn('taxAmount', 110, true),
  productFormColumn('quotationAmountMoving', 130, true),
  productFormColumn('quotationAmountStandard', 130, true),
  productFormColumn('quotationAmountPurchase', 130, true),
  productFormColumn('pricingDate', 140, false, { editor: 'datePicker', valueFormat: 'YYYY-MM-DD' }),
  productFormColumn('grossWeight', 110, true),
  productFormColumn('netWeight', 110, true),
  productFormColumn('weightUnit', 100, true),
  productFormColumn('volume', 110, true),
  productFormColumn('volumeUnit', 100, true),
  productFormColumn('profitCenterCode', 140, true),
  productFormColumn('isObsolete', 100),
])

/**
 * 成品行归属键：已保存用行 Id，未保存用行号
 * @param row 成品行
 * @returns {string} 归属键
 */
function salesQuotationProductOwnerKey(row: Record<string, unknown>): string {
  const id = String(row.salesQuotationProductId ?? '').trim()
  if (id && id !== '0') {
    return id
  }
  const existing = String(row.previewOwnerKey ?? '').trim()
  if (existing) {
    return existing
  }
  const line = String(row.lineNumber ?? '').trim()
  const key = line ? `line-${line}` : ''
  if (key) {
    row.previewOwnerKey = key
  }
  return key
}

/**
 * 成品/半成品行按行号排列。行数由机种在上月成本头中的产品数决定。
 * @param items 已有成品行
 * @returns 全部成品行
 */
function singleSalesQuotationProductRow(items: Record<string, unknown>[] | undefined): Record<string, unknown>[] {
  return [...(items ?? [])].sort((a, b) => Number(a.lineNumber ?? 0) - Number(b.lineNumber ?? 0))
}

/**
 * 构成、工序、模具始终对应该唯一成品行
 */
function bindSingleProductSelection(): void {
  const row = childSalesQuotationProductRows.value[0]
  selectedProductId.value = row ? salesQuotationProductOwnerKey(row) || undefined : undefined
  if (!row) {
    return
  }
  const modelCode = String(row.modelCode ?? '').trim()
  appliedModelCode.value = modelCode
  selectedModelCode.value = modelCode || undefined
}

/**
 * 组件标识文案
 * @param value 1 共通，2 专用
 * @returns 文案
 */
function formatComponentShare(value: unknown): string {
  return Number(value) === 1
    ? t('logistics.sales.quotation.page.componentShareCommon')
    : t('logistics.sales.quotation.page.componentShareDedicated')
}

/**
 * 给组件、工序补上所属成品物料，便于同时看多个 BOM
 * @param rows 子表行
 * @returns 带成品物料的行
 */
function stampProductMaterial<T extends { salesQuotationProductId?: string; productLineNumber?: number; productMaterialCode?: string }>(
  rows: T[],
): T[] {
  const byOwner = new Map<string, string>()
  for (const product of childSalesQuotationProductRows.value) {
    const material = String(product.materialCode ?? '')
    const owner = salesQuotationProductOwnerKey(product)
    const line = String(product.lineNumber ?? '')
    if (owner) {
      byOwner.set(owner, material)
    }
    if (line) {
      byOwner.set(`line-${line}`, material)
    }
  }
  return rows.map((row) => ({
    ...row,
    productMaterialCode: row.productMaterialCode
      || byOwner.get(String(row.salesQuotationProductId ?? ''))
      || byOwner.get(`line-${row.productLineNumber ?? ''}`)
      || '',
  }))
}

/**
 * 预览行主键为 0 时改用行号+编码，避免重复 key 让表格反复重排
 * @param id 持久化主键
 * @param fallback 未保存时的稳定键
 * @returns 行键
 */
function persistedOrFallbackKey(id: unknown, fallback: string): string {
  const text = String(id ?? '').trim()
  if (text && text !== '0') {
    return text
  }
  return fallback
}

/**
 * 构成行键
 * @param row 构成行
 * @returns 行键
 */
function componentRowKey(row: SalesQuotationComponent): string {
  return persistedOrFallbackKey(
    row.salesQuotationComponentId,
    `${row.salesQuotationProductId ?? ''}-${row.lineNumber}-${row.componentCode ?? ''}`,
  )
}

/**
 * 工序行键
 * @param row 工序行
 * @returns 行键
 */
function operationRowKey(row: SalesQuotationOperation): string {
  return persistedOrFallbackKey(
    row.salesQuotationOperationId,
    `${row.salesQuotationProductId ?? ''}-${row.lineNumber}-${row.workCenter ?? ''}`,
  )
}

/**
 * 模具行键
 * @param row 模具行
 * @returns 行键
 */
function moldRowKey(row: SalesQuotationMold): string {
  return persistedOrFallbackKey(
    row.salesQuotationMoldId,
    `${row.salesQuotationProductId ?? ''}-${row.lineNumber}-${row.moldCode ?? ''}`,
  )
}

/**
 * 从当前预览中去掉一条模具。保存后重算不再按 BOM 把该行加回。
 * @param record 模具行
 */
function handleRemovePreviewMold(record: SalesQuotationMold): void {
  const key = moldRowKey(record)
  moldRows.value = moldRows.value.filter((row) => moldRowKey(row) !== key)
}

/** 组件树详情是否打开 */
const componentTreeVisible = ref(false)

/** 详情列：一行成品一列 */
const componentTreeProducts = computed(() => childSalesQuotationProductRows.value.map((row) => ({
  ownerKey: salesQuotationProductOwnerKey(row),
  lineNumber: Number(row.lineNumber ?? 0),
  materialCode: String(row.materialCode ?? ''),
  materialDescription: String(row.materialDescription ?? ''),
})))

/** 全部成品的构成组件 */
const filteredComponents = computed(() => componentRows.value)

/** 全部成品的工序 */
const filteredOperations = computed(() => operationRows.value)

/** 去重后的模具 */
const filteredMolds = computed(() => moldRows.value)

/** 构成列（成本重算写入，表单只读；顺序与 TaktSalesQuotationComponent 业务列一致） */
const componentColumns = computed<TableColumnsType>(() => [
  { title: t('logistics.sales.quotation.page.productMaterialCode'), dataIndex: 'productMaterialCode', key: 'productMaterialCode', width: 140 },
  { title: salesQuotationProductPi.label('lineNumber'), dataIndex: 'lineNumber', key: 'lineNumber', width: 80 },
  { title: t('logistics.sales.quotation.page.bomLevel'), dataIndex: 'bomLevel', key: 'bomLevel', width: 80 },
  { title: t('logistics.sales.quotation.page.componentCode'), dataIndex: 'componentCode', key: 'componentCode', width: 120 },
  { title: t('logistics.sales.quotation.page.componentShare'), dataIndex: 'componentShareType', key: 'componentShareType', width: 90, customRender: ({ text }) => formatComponentShare(text) },
  { title: t('logistics.sales.quotation.page.componentDescription'), dataIndex: 'componentDescription', key: 'componentDescription', width: 160 },
  { title: t('logistics.sales.quotation.page.componentQuantity'), dataIndex: 'componentQuantity', key: 'componentQuantity', width: 100 },
  { title: t('logistics.sales.quotation.page.scrapRate'), dataIndex: 'scrapRate', key: 'scrapRate', width: 90 },
  { title: t('logistics.sales.quotation.page.actualComponentQuantity'), dataIndex: 'actualComponentQuantity', key: 'actualComponentQuantity', width: 120 },
  { title: t('logistics.sales.quotation.page.batchIndicator'), dataIndex: 'batchIndicator', key: 'batchIndicator', width: 90 },
  { title: t('logistics.sales.quotation.page.productionRelated'), dataIndex: 'productionRelated', key: 'productionRelated', width: 90 },
  { title: t('logistics.sales.quotation.page.pcbSectIndicator'), dataIndex: 'pcbSectIndicator', key: 'pcbSectIndicator', width: 100 },
  { title: t('logistics.sales.quotation.page.purchaseType'), dataIndex: 'purchaseType', key: 'purchaseType', width: 90 },
  { title: t('logistics.sales.quotation.page.specialProcurementType'), dataIndex: 'specialProcurementType', key: 'specialProcurementType', width: 110 },
  { title: t('logistics.sales.quotation.page.profitCenterCode'), dataIndex: 'profitCenterCode', key: 'profitCenterCode', width: 100 },
  { title: t('logistics.sales.quotation.page.supplierCode'), dataIndex: 'supplierCode', key: 'supplierCode', width: 110 },
  { title: t('logistics.sales.quotation.page.purchaseGroup'), dataIndex: 'purchaseGroup', key: 'purchaseGroup', width: 100 },
  { title: t('logistics.sales.quotation.page.movingAveragePrice'), dataIndex: 'movingAveragePrice', key: 'movingAveragePrice', width: 110 },
  { title: t('logistics.sales.quotation.page.movingPriceUnit'), dataIndex: 'movingPriceUnit', key: 'movingPriceUnit', width: 100 },
  { title: t('logistics.sales.quotation.page.standardPrice'), dataIndex: 'standardPrice', key: 'standardPrice', width: 110 },
  { title: t('logistics.sales.quotation.page.standardPriceUnit'), dataIndex: 'standardPriceUnit', key: 'standardPriceUnit', width: 110 },
  { title: t('logistics.sales.quotation.page.netPurchasePrice'), dataIndex: 'netPurchasePrice', key: 'netPurchasePrice', width: 110 },
  { title: t('logistics.sales.quotation.page.purchasePriceUnit'), dataIndex: 'purchasePriceUnit', key: 'purchasePriceUnit', width: 100 },
  { title: t('logistics.sales.quotation.page.materialCostMoving'), dataIndex: 'componentMaterialCostMoving', key: 'componentMaterialCostMoving', width: 120 },
  { title: t('logistics.sales.quotation.page.materialCostStandard'), dataIndex: 'componentMaterialCostStandard', key: 'componentMaterialCostStandard', width: 120 },
  { title: t('logistics.sales.quotation.page.materialCostPurchase'), dataIndex: 'componentMaterialCostPurchase', key: 'componentMaterialCostPurchase', width: 120 },
])

/** 工序列（成本重算写入，表单只读） */
const operationColumns = computed<TableColumnsType>(() => [
  { title: t('logistics.sales.quotation.page.productMaterialCode'), dataIndex: 'productMaterialCode', key: 'productMaterialCode', width: 140 },
  { title: salesQuotationProductPi.label('lineNumber'), dataIndex: 'lineNumber', key: 'lineNumber', width: 80 },
  { title: t('logistics.sales.quotation.page.routingCode'), dataIndex: 'routingCode', key: 'routingCode', width: 110 },
  { title: t('logistics.sales.quotation.page.workCenter'), dataIndex: 'workCenter', key: 'workCenter', width: 120 },
  { title: t('logistics.sales.quotation.page.operationDesc'), dataIndex: 'operationDesc', key: 'operationDesc', width: 180 },
  { title: t('logistics.sales.quotation.page.standardMinutes'), dataIndex: 'standardMinutes', key: 'standardMinutes', width: 100 },
  { title: t('logistics.sales.quotation.page.standardShorts'), dataIndex: 'standardShorts', key: 'standardShorts', width: 100 },
  { title: t('logistics.sales.quotation.page.convertedMinutes'), dataIndex: 'convertedMinutes', key: 'convertedMinutes', width: 100 },
  { title: t('logistics.sales.quotation.page.laborCost'), dataIndex: 'laborCost', key: 'laborCost', width: 100 },
  { title: t('logistics.sales.quotation.page.manufacturingCost'), dataIndex: 'manufacturingCost', key: 'manufacturingCost', width: 110 },
])

/** 模具列（按成品行维护，列表页保存） */
const moldColumns = computed<TableColumnsType>(() => [
  { title: salesQuotationProductPi.label('lineNumber'), dataIndex: 'lineNumber', key: 'lineNumber', width: 80 },
  { title: t('logistics.sales.quotation.page.moldCode'), dataIndex: 'moldCode', key: 'moldCode', width: 120 },
  { title: t('logistics.sales.quotation.page.moldDescription'), dataIndex: 'moldDescription', key: 'moldDescription', width: 160 },
  { title: t('logistics.sales.quotation.page.moldQuantity'), dataIndex: 'moldQuantity', key: 'moldQuantity', width: 100 },
  { title: t('logistics.sales.quotation.page.moldUnitPrice'), dataIndex: 'moldUnitPrice', key: 'moldUnitPrice', width: 110 },
  { title: t('logistics.sales.quotation.page.moldAmount'), dataIndex: 'moldAmount', key: 'moldAmount', width: 110 },
  { title: t('logistics.sales.quotation.page.amortizationQuantity'), dataIndex: 'amortizationQuantity', key: 'amortizationQuantity', width: 110 },
  { title: t('logistics.sales.quotation.page.unitMoldCost'), dataIndex: 'unitMoldCost', key: 'unitMoldCost', width: 110 },
  { title: t('common.action.operation'), key: 'action', width: 80, fixed: 'right' },
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<SalesQuotationHeaderCreate & { salesQuotationHeaderId?: string }> | null | undefined) {
  const source = val as (Partial<SalesQuotationHeaderCreate> & {
    items?: Record<string, unknown>[]
    components?: SalesQuotationComponent[]
    operations?: SalesQuotationOperation[]
    molds?: SalesQuotationMold[]
  }) | null | undefined
  childSalesQuotationProductRows.value = singleSalesQuotationProductRow(source?.items)
  componentRows.value = stampProductMaterial(source?.components ?? [])
  operationRows.value = stampProductMaterial(source?.operations ?? [])
  moldRows.value = (source?.molds ?? []).map((row) => ({ ...row, moldQuantity: 1 }))
  const managed = new Set<string>()
  for (const row of childSalesQuotationProductRows.value) {
    if (!isPersistedSalesQuotationProductRow(row)) {
      continue
    }
    const owner = salesQuotationProductOwnerKey(row)
    if (owner) {
      managed.add(owner)
    }
  }
  for (const row of moldRows.value) {
    const owner = String(row.salesQuotationProductId ?? '').trim()
    if (owner && owner !== '0') {
      managed.add(owner)
    }
  }
  moldManagedOwnerKeys.value = managed
  bindSingleProductSelection()
}

/**
 * 选中机种后，按上月成本头的成品/半成品生成行，并带出各自 BOM、工序和去重模具
 * @param value 机种编码
 */
async function handleModelChange(value: string | number | (string | number)[] | undefined): Promise<void> {
  const modelCode = String(Array.isArray(value) ? value[0] : value ?? '').trim()
  if (modelCode === appliedModelCode.value) {
    return
  }
  selectedProductCode.value = undefined
  const previousModelCode = appliedModelCode.value
  appliedModelCode.value = modelCode
  selectedModelCode.value = modelCode || undefined
  if (!modelCode) {
    childSalesQuotationProductRows.value = []
    componentRows.value = []
    operationRows.value = []
    moldRows.value = []
    moldManagedOwnerKeys.value = new Set()
    return
  }
  const plantCode = String(formState.plantCode || tenantStore.currentCompanyRelatedPlant || '').trim()
  if (!plantCode) {
    appliedModelCode.value = previousModelCode
    selectedModelCode.value = previousModelCode || undefined
    return
  }
  let breakdown: SalesQuotationModelBreakdown
  try {
    breakdown = await previewSalesQuotationModelBreakdown({
      modelCode,
      plantCode,
      laborHourRate: Number(formState.laborHourRate ?? 0) || 0,
      manufacturingHourRate: Number(formState.manufacturingHourRate ?? 0) || 0,
    })
  } catch (error) {
    appliedModelCode.value = previousModelCode
    selectedModelCode.value = previousModelCode || undefined
    throw error
  }
  const products = (breakdown.products ?? []).map((product) => ({
    ...product,
    previewOwnerKey: `line-${product.lineNumber}`,
    quotationQuantity: product.quotationQuantity || 1,
    isObsolete: product.isObsolete ?? 0,
  }))
  childSalesQuotationProductRows.value = products as Record<string, unknown>[]
  const ownerByLine = new Map<number, string>()
  for (const product of products) {
    ownerByLine.set(Number(product.lineNumber), String(product.previewOwnerKey))
  }
  componentRows.value = (breakdown.components ?? []).map((row) => ({
    ...row,
    salesQuotationProductId: ownerByLine.get(Number(row.productLineNumber ?? 0)) ?? '',
    productMaterialCode: products.find((product) => Number(product.lineNumber) === Number(row.productLineNumber ?? 0))?.materialCode ?? '',
  }))
  operationRows.value = (breakdown.operations ?? []).map((row) => ({
    ...row,
    salesQuotationProductId: ownerByLine.get(Number(row.productLineNumber ?? 0)) ?? '',
    productMaterialCode: products.find((product) => Number(product.lineNumber) === Number(row.productLineNumber ?? 0))?.materialCode ?? '',
  }))
  moldRows.value = (breakdown.molds ?? []).map((row) => ({
    ...row,
    moldQuantity: 1,
    salesQuotationProductId: ownerByLine.get(Number(row.productLineNumber ?? 0)) ?? ownerByLine.values().next().value ?? '',
  }))
  moldManagedOwnerKeys.value = new Set(ownerByLine.values())
  bindSingleProductSelection()
}

/**
 * 选中机种下的产品后，定位到该成品行；表中还没有则按该产品补一行并带出 BOM
 * @param value 产品编码
 */
async function handleLinkedProductChange(value: string | number | (string | number)[] | undefined): Promise<void> {
  const productCode = String(Array.isArray(value) ? value[0] : value ?? '').trim()
  selectedProductCode.value = productCode || undefined
  if (!productCode) {
    return
  }
  const existing = childSalesQuotationProductRows.value.find(
    (row) => String(row.materialCode ?? '').trim().toLowerCase() === productCode.toLowerCase(),
  )
  if (existing) {
    selectedProductId.value = salesQuotationProductOwnerKey(existing) || undefined
    detailTab.value = 'component'
    return
  }
  const plantCode = String(formState.plantCode || tenantStore.currentCompanyRelatedPlant || '').trim()
  if (!plantCode) {
    return
  }
  const row = createDefaultSalesQuotationProductRow()
  const used = childSalesQuotationProductRows.value.map((item) => Number(item.lineNumber ?? 0))
  const nextLine = used.length === 0 ? 10 : Math.max(...used) + 10
  row.lineNumber = nextLine
  row.modelCode = String(selectedModelCode.value ?? '').trim()
  row.materialCode = productCode
  row.previewOwnerKey = `line-${nextLine}`
  const breakdown = await previewSalesQuotationMaterialBreakdown({
    materialCode: productCode,
    plantCode,
    laborHourRate: Number(formState.laborHourRate ?? 0) || 0,
    manufacturingHourRate: Number(formState.manufacturingHourRate ?? 0) || 0,
  })
  if (breakdown) {
    applyProductMasterFields(row, breakdown)
  }
  childSalesQuotationProductRows.value = [...childSalesQuotationProductRows.value, row]
  replaceOwnedBreakdown(
    `line-${nextLine}`,
    breakdown?.components ?? [],
    breakdown?.operations ?? [],
    breakdown?.molds ?? [],
  )
}

/**
 * 客户编码变更时回填客户名称1（冗余只读，DTO Required）
 * @param _value 选中客户编码
 * @param option TaktSelect 选项
 */
function handleCustomerChange(
  _value: string | number | (string | number)[] | undefined,
  option: { label?: string; dictLabel?: string } | { label?: string; dictLabel?: string }[] | null,
): void {
  const opt = Array.isArray(option) ? option[0] : option
  formState.customerName1 = String(opt?.label ?? opt?.dictLabel ?? '').trim()
}

/**
 * 成品行物料变更时回填物料描述（DTO Required）
 * @param record 子表行
 * @param _value 物料编码
 * @param option TaktSelect 选项
 */
/**
 * 用预览结果替换某一成品行的构成、工序、模具
 * @param ownerKey 成品行归属键
 * @param components 构成
 * @param operations 工序
 * @param molds 模具
 */
function replaceOwnedBreakdown(
  ownerKey: string,
  components: SalesQuotationComponent[],
  operations: SalesQuotationOperation[],
  molds: SalesQuotationMold[],
): void {
  const stamp = <T extends { salesQuotationProductId?: string }>(rows: T[]): T[] =>
    rows.map((row) => ({ ...row, salesQuotationProductId: ownerKey }))
  moldManagedOwnerKeys.value.add(ownerKey)
  componentRows.value = [
    ...componentRows.value.filter((row) => row.salesQuotationProductId !== ownerKey),
    ...stamp(components),
  ]
  operationRows.value = [
    ...operationRows.value.filter((row) => row.salesQuotationProductId !== ownerKey),
    ...stamp(operations),
  ]
  moldRows.value = [
    ...moldRows.value.filter((row) => row.salesQuotationProductId !== ownerKey),
    ...stamp(molds).map((row) => ({ ...row, moldQuantity: 1 })),
  ]
  selectedProductId.value = ownerKey
  detailTab.value = 'component'
}

/**
 * 成品行物料变更：回填描述，并带出上月 BOM、标准工时与模具
 * @param record 子表行
 * @param value 物料编码
 * @param option 工厂物料选项（DictValue=MaterialCode，ExtLabel=物料描述）
 */
async function handleProductMaterialChange(
  record: Record<string, unknown>,
  value: string | number | (string | number)[] | undefined,
  option: { label?: string; dictLabel?: string; extLabel?: string } | { label?: string; dictLabel?: string; extLabel?: string }[] | null,
): Promise<void> {
  const opt = Array.isArray(option) ? option[0] : option
  const materialCode = String(value ?? record.materialCode ?? '').trim()
  record.materialDescription = materialOptionDescription(materialCode, opt)
  const ownerKey = salesQuotationProductOwnerKey(record)
  if (!ownerKey || !materialCode) {
    if (ownerKey) {
      clearProductMasterFields(record)
      replaceOwnedBreakdown(ownerKey, [], [], [])
    }
    return
  }
  await applySingleModelCode(record, materialCode)
  const plantCode = String(formState.plantCode || tenantStore.currentCompanyRelatedPlant || '').trim()
  if (!plantCode) {
    return
  }
  const breakdown = await previewSalesQuotationMaterialBreakdown({
    materialCode,
    plantCode,
    laborHourRate: Number(formState.laborHourRate ?? 0) || 0,
    manufacturingHourRate: Number(formState.manufacturingHourRate ?? 0) || 0,
  })
  replaceOwnedBreakdown(
    ownerKey,
    breakdown?.components ?? [],
    breakdown?.operations ?? [],
    breakdown?.molds ?? [],
  )
  if (breakdown) {
    applyProductMasterFields(record, breakdown)
  }
}

/**
 * 物料只对应一个机种时写入该机种；多个机种留空，由行上下拉选择
 * @param target 成品行
 * @param materialCode 物料编码
 */
async function applySingleModelCode(target: Record<string, unknown>, materialCode: string): Promise<void> {
  target.modelCode = ''
  if (!materialCode) {
    return
  }
  const options = await getModelDestinationOptionsByMaterial(materialCode)
  const codes = [...new Set(options.map((item) => String(item.extValue ?? '').trim()).filter((code) => code.length > 0))]
  if (codes.length === 1) {
    target.modelCode = codes[0]
  }
}

/**
 * 清空成品行由主数据回填的字段
 * @param record 成品行
 */
function clearProductMasterFields(record: Record<string, unknown>): void {
  record.modelCode = ''
  record.materialDescription = ''
  record.materialSpecification = ''
  record.hsCode = ''
  record.salesUnit = 'PC'
  record.stdMinutes = 0
  record.stdShorts = 0
  record.grossWeight = 0
  record.netWeight = 0
  record.weightUnit = ''
  record.volume = 0
  record.volumeUnit = ''
  record.profitCenterCode = ''
}

/**
 * 把预览返回的工厂物料、包装物料、标准工时写入成品行
 * @param record 成品行
 * @param breakdown 物料预览
 */
function applyProductMasterFields(
  record: Record<string, unknown>,
  breakdown: SalesQuotationMaterialBreakdown,
): void {
  const description = String(breakdown.materialDescription ?? '').trim()
  if (description) {
    record.materialDescription = description
  }
  record.materialSpecification = breakdown.materialSpecification ?? ''
  record.hsCode = breakdown.hsCode ?? ''
  const salesUnit = String(breakdown.salesUnit ?? '').trim()
  if (salesUnit) {
    record.salesUnit = salesUnit
  }
  record.stdMinutes = breakdown.stdMinutes ?? 0
  record.stdShorts = breakdown.stdShorts ?? 0
  record.grossWeight = breakdown.grossWeight ?? 0
  record.netWeight = breakdown.netWeight ?? 0
  record.weightUnit = breakdown.weightUnit ?? ''
  record.volume = breakdown.volume ?? 0
  record.volumeUnit = breakdown.volumeUnit ?? ''
  record.profitCenterCode = breakdown.profitCenterCode ?? ''
}

function createDefaultSalesQuotationProductRow(): Record<string, unknown> {
  return {
    lineNumber: 10,
    modelCode: '',
    materialCode: '',
    materialDescription: '',
    materialSpecification: '',
    hsCode: '',
    salesUnit: 'PC',
    stdMinutes: 0,
    stdShorts: 0,
    quotationQuantity: 1,
    salesPerUnit: 0,
    quotationUnitPrice: 0,
    quotationUnitPriceMoving: 0,
    quotationUnitPriceStandard: 0,
    quotationUnitPricePurchase: 0,
    materialCostMoving: 0,
    materialCostStandard: 0,
    materialCostPurchase: 0,
    laborCost: 0,
    manufacturingCost: 0,
    packagingCost: 0,
    transportationCost: 0,
    customsCost: 0,
    moldCost: 0,
    developmentCost: 0,
    managementCost: 0,
    riskCost: 0,
    unitCostMoving: 0,
    unitCostStandard: 0,
    unitCostPurchase: 0,
    profitRate: 0,
    profitAmountMoving: 0,
    profitAmountStandard: 0,
    profitAmountPurchase: 0,
    suggestedUnitPriceMoving: 0,
    suggestedUnitPriceStandard: 0,
    suggestedUnitPricePurchase: 0,
    isPriceOverridden: 0,
    discountRate: 0,
    discountAmount: 0,
    taxIncludedAmount: 0,
    untaxedAmount: 0,
    taxAmount: 0,
    quotationAmountMoving: 0,
    quotationAmountStandard: 0,
    quotationAmountPurchase: 0,
    pricingDate: formatLocalDate(new Date()),
    grossWeight: 0,
    netWeight: 0,
    weightUnit: '',
    volume: 0,
    volumeUnit: '',
    profitCenterCode: '',
    isObsolete: 0,
  }
}

/**
 * 模具价格不允许负数
 * @param value 输入值
 * @returns {number} 不小于 0 的数值
 */
function clampMoldPrice(value: unknown): number {
  const num = Number(value ?? 0)
  if (!Number.isFinite(num) || num < 0) {
    return 0
  }
  return num
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.salesQuotationHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  const master = { ...(formState as Record<string, unknown>) }
  delete master.components
  delete master.operations
  delete master.molds
  const productRows = salesQuotationProductTableRef.value?.getRows?.() ?? childSalesQuotationProductRows.value
  const ownerToLine = new Map<string, number>()
  for (const row of productRows) {
    const owner = salesQuotationProductOwnerKey(row)
    const line = Number(row.lineNumber ?? 0)
    if (owner && Number.isFinite(line) && line > 0) {
      ownerToLine.set(owner, line)
    }
  }
  const submittedMoldLineNumbers = [...ownerToLine.entries()]
    .filter(([owner]) => moldManagedOwnerKeys.value.has(owner))
    .map(([, line]) => line)
  const molds = moldRows.value.flatMap((row) => {
    const line = ownerToLine.get(String(row.salesQuotationProductId ?? '')) ?? 0
    const code = String(row.moldCode ?? '').trim()
    if (!submittedMoldLineNumbers.includes(line) || line <= 0 || !code) {
      return []
    }
    return [{
      productLineNumber: line,
      lineNumber: Number(row.lineNumber ?? 0) || 0,
      moldCode: code,
      moldDescription: row.moldDescription ?? '',
      moldUnitPrice: clampMoldPrice(row.moldUnitPrice),
      moldAmount: clampMoldPrice(row.moldAmount),
      amortizationQuantity: clampMoldPrice(row.amortizationQuantity),
      unitMoldCost: clampMoldPrice(row.unitMoldCost),
    }]
  })
  return {
    ...master,
    molds,
    submittedMoldLineNumbers,
    items: productRows.map((row) => {
      const normalized = {
        ...row,
        tenantCode: tenantStore.tenantCode,
        companyCode: tenantStore.companyCode,
        cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
        plantCode: String(formState.plantCode ?? '').trim() || tenantStore.currentCompanyRelatedPlant || userStore.userInfo?.relatedPlant || '',
        // 新增态外键须为 0；空串会导致 long 绑定 ModelState 400
        salesQuotationHeaderId: isUpdate ? masterId : 0,
      }
      if (isUpdate && isPersistedSalesQuotationProductRow(row)) {
        normalized.salesQuotationProductId = row.salesQuotationProductId
      } else {
        delete normalized.salesQuotationProductId
      }
      delete normalized.previewOwnerKey
      return normalized
    }),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<SalesQuotationHeaderCreate & { salesQuotationHeaderId?: string }> | null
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
const formState = reactive<Record<string, any>>({})

/**
 * 从工厂物料选项取出描述（ExtLabel，或标签去掉编码前缀）
 * @param materialCode 物料编码
 * @param option 下拉选项
 * @returns 物料描述
 */
function materialOptionDescription(
  materialCode: string,
  option: { label?: string; dictLabel?: string; extLabel?: string } | null | undefined,
): string {
  const ext = String(option?.extLabel ?? '').trim()
  if (ext) {
    return ext
  }
  const label = String(option?.dictLabel ?? option?.label ?? '').trim()
  const code = materialCode.trim()
  const dashPrefix = code ? `${code} - ` : ''
  const spacePrefix = code ? `${code} ` : ''
  if (dashPrefix && label.startsWith(dashPrefix)) {
    return label.slice(dashPrefix.length).trim()
  }
  if (spacePrefix && label.startsWith(spacePrefix)) {
    return label.slice(spacePrefix.length).trim()
  }
  if (label && label !== code) {
    return label
  }
  return ''
}

/** 机种选项：成本头机种，按报价工厂过滤（不锁上月期间） */
const modelOptionParams = computed(() => {
  const plantCode = String(formState.plantCode || tenantStore.currentCompanyRelatedPlant || '').trim()
  if (!plantCode) {
    return undefined
  }
  return { plantCode }
})

/** 产品选项：须先选机种 */
const productOptionParams = computed(() => {
  const plantCode = modelOptionParams.value?.plantCode
  const modelCode = String(selectedModelCode.value ?? '').trim()
  if (!plantCode || !modelCode) {
    return undefined
  }
  return { plantCode, modelCode }
})

import {
  TAKT_TABLE_HEADER_FALLBACK_PX,
  TAKT_TABLE_SCROLL_Y_MIN,
  TAKT_TABLE_SUMMARY_ROW_HEIGHT_PX,
} from '@/utils/tableScroll'

/** 子表半区宿主（弹窗视口约 1/2） */
const detailHostRef = ref<HTMLElement | null>(null)
/** 成品行表 scroll.y（只在成品标签测量，换标签不改） */
const productScrollYPx = ref(TAKT_TABLE_SCROLL_Y_MIN)
/** 构成/工序/模具 scroll.y（只在对应标签测量，换标签不改成品表） */
const detailScrollYPx = ref(TAKT_TABLE_SCROLL_Y_MIN)
let detailHostResizeObserver: ResizeObserver | null = null

/**
 * 只测量当前标签的表体高度。隐藏标签的工具栏高度为 0，若写回同一个 scroll.y，每次切换都会重排全部已挂载表格。
 */
function recalcDetailScrollYPx(): void {
  const host = detailHostRef.value
  if (host == null || host.clientHeight <= 0) {
    return
  }
  const isProduct = detailTab.value === 'product'
  let chrome = 12 + TAKT_TABLE_HEADER_FALLBACK_PX
  if (isProduct) {
    const tableRoot = host.querySelector('.takt-editable-table') as HTMLElement | null
    const toolbar = tableRoot?.querySelector(':scope > .mb-2') as HTMLElement | null
    chrome += toolbar?.offsetHeight ?? 0
    chrome += TAKT_TABLE_SUMMARY_ROW_HEIGHT_PX
  } else {
    chrome += 40
  }
  const next = Math.max(TAKT_TABLE_SCROLL_Y_MIN, Math.floor(host.clientHeight - chrome))
  const target = isProduct ? productScrollYPx : detailScrollYPx
  if (Math.abs(next - target.value) < 8) {
    return
  }
  target.value = next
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

onMounted(() => {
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

/**
 * 表单字段默认值（报价类型默认标准报价=0）
 */
const FORM_FIELD_DEFAULTS: Record<string, string | number> = {
  salesQuotationType: 0,
  pricingProcedure: 'Z10010',
  currencyCode: 'CNY',
  taxCode: 'J2',
  taxRate: 13,
  totalQuantity: 0,
  discountAmount: 0,
  taxAmount: 0,
  quotationAmountMoving: 0,
  totalAmountMoving: 0,
  actualAmountMoving: 0,
  quotationAmountStandard: 0,
  totalAmountStandard: 0,
  actualAmountStandard: 0,
  quotationAmountPurchase: 0,
  totalAmountPurchase: 0,
  actualAmountPurchase: 0,
  laborHourRate: 0,
  manufacturingHourRate: 0,
  plannedDeliveryTime: 30,
  minOrderQuantity: 0,
  hasSalesOrder: 0,
  quotationStatus: 0,
}

/**
 * 本地日历日 yyyy-MM-DD
 * @param date 日期
 * @returns 日期字符串
 */
function formatLocalDate(date: Date): string {
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${date.getFullYear()}-${month}-${day}`
}

/** 写入表单默认值（新增 / resetFields / 弹窗再次打开时） */
function applyFormDefaults(target: Record<string, unknown>) {
  Object.assign(target, FORM_FIELD_DEFAULTS)
  target.numberingRuleCode = 'LG-SLS-QUO'
  target.pricingConditionNumberingRuleCode = 'LG-SLS-QPC'
}

/**
 * 报价日起满一个自然月的前一天（11/17 → 12/16）
 * @param date 报价日期
 * @returns 有效至
 */
function addOneMonthMinusOneDay(date: Date): Date {
  const year = date.getFullYear()
  const month = date.getMonth() + 1
  const day = date.getDate()
  const lastDay = new Date(year, month + 1, 0).getDate()
  const sameDayNextMonth = new Date(year, month, Math.min(day, lastDay))
  sameDayNextMonth.setDate(sameDayNextMonth.getDate() - 1)
  return sameDayNextMonth
}

/**
 * 新增报价：报价日期为当天，有效起始日为当天，有效截至日为下月同日前一天，计划交货时间 30 天
 * @param target 主表表单
 */
function applyQuotationHeaderDateDefaults(target: Record<string, unknown>): void {
  const today = new Date()
  target.quotationDate = formatLocalDate(today)
  target.validFrom = formatLocalDate(today)
  target.validTo = formatLocalDate(addOneMonthMinusOneDay(today))
  target.plannedDeliveryTime = 30
}

/** Pinia：字典缓存（TaktSelect dict-type 渲染前预热，避免选项空白） */
const dictLineStore = useDictLineStore()

/** 表单挂载时预加载全量字典 */
onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
})

/** 新增态预览报价编码与定价条件编码（规则值未变化时 watch 不会触发） */
let previewCreateNumberingCodes: () => void = () => {}

/** 编辑态灌入 formData；新增态恢复默认值（须含 salesQuotationHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.salesQuotationHeaderId) {
      const next = { ...val } as Record<string, unknown>
      Object.keys(formState).forEach((k) => delete formState[k])
    delete (next as any).items
      delete (next as any).components
      delete (next as any).operations
      delete (next as any).molds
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
      applyQuotationHeaderDateDefaults(formState)
      applyScopeDefaults(formState as Record<string, unknown>, true)
      previewCreateNumberingCodes()
      syncChildRowsFromFormData(undefined)
      detailTab.value = 'product'
      formRef.value?.clearValidate()
    }
  },
  { immediate: true }
)

watch(
  () => props.formData,
  () => {
    void nextTick(() => {
      recalcDetailScrollYPx()
      bindDetailHostResizeObserver()
    })
  },
)

watch(detailTab, () => {
  void nextTick(() => {
    recalcDetailScrollYPx()
  })
})

/** 公司/租户切换时，新增态表单同步隔离字段 */
watch(
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture, tenantStore.currentCompanyRelatedPlant] as const,
  () => {
    if (!props.formData?.salesQuotationHeaderId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 是否编辑态 */
const isEditMode = computed(() => !!props.formData?.salesQuotationHeaderId)

const salesQuotationNumbering = useTaktFormNumbering({
  formState,
  isEdit: isEditMode,
  businessCodeField: 'salesQuotationCode',
})
const pricingConditionNumbering = useTaktFormNumbering({
  formState,
  isEdit: isEditMode,
  businessCodeField: 'pricingConditionCode',
  ruleCodeField: 'pricingConditionNumberingRuleCode',
})
previewCreateNumberingCodes = () => {
  salesQuotationNumbering.preview()
  pricingConditionNumbering.preview()
}
if (!isEditMode.value) {
  previewCreateNumberingCodes()
}

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  numberingRuleCode: [{
    validator: async (_rule, value) => {
      if (isEditMode.value) {
        return Promise.resolve()
      }
      if (!String(value ?? '').trim()) {
        return Promise.reject(t('common.page.form.numberingRuleRequired'))
      }
      return Promise.resolve()
    },
    trigger: 'change',
  }],
  salesQuotationCode: [{
    validator: async (_rule, value) => {
      if (isEditMode.value) {
        return Promise.resolve()
      }
      if (!String(value ?? '').trim()) {
        return Promise.reject(t('common.page.form.numberingCodePreview'))
      }
      return Promise.resolve()
    },
    trigger: 'change',
  }],
  pricingConditionNumberingRuleCode: [{
    validator: async (_rule, value) => {
      if (isEditMode.value) {
        return Promise.resolve()
      }
      if (!String(value ?? '').trim()) {
        return Promise.reject(t('common.page.form.numberingRuleRequired'))
      }
      return Promise.resolve()
    },
    trigger: 'change',
  }],
  pricingConditionCode: [{
    validator: async (_rule, value) => {
      if (isEditMode.value) {
        return Promise.resolve()
      }
      if (!String(value ?? '').trim()) {
        return Promise.reject(t('common.page.form.numberingCodePreview'))
      }
      return Promise.resolve()
    },
    trigger: 'change',
  }],
  customerCode: [
    {
      required: true,
      message: pi.ph('customerCode'),
      trigger: 'change'
    }
  ],
  customerName1: [
    {
      required: true,
      message: pi.ph('customerName1'),
      trigger: 'change',
    },
  ],
  quotationDate: [
    {
      required: true,
      message: pi.ph('quotationDate'),
      trigger: 'change'
    }
  ],
  totalQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  discountAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('discountAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('discountAmount'))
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
  taxRate: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('taxRate'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('taxRate'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  taxAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('taxAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('taxAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  quotationStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('quotationStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('quotationStatus'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  await salesQuotationProductTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, any> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('totalQuantity' in payload) {
    const rawtotalQuantity = payload.totalQuantity
    if (rawtotalQuantity === undefined || rawtotalQuantity === null || rawtotalQuantity === '') {
      delete payload.totalQuantity
    } else {
      const numtotalQuantity = typeof rawtotalQuantity === 'number' ? rawtotalQuantity : Number(rawtotalQuantity)
      if (Number.isFinite(numtotalQuantity)) payload.totalQuantity = numtotalQuantity
      else delete payload.totalQuantity
    }
  }
  if ('discountAmount' in payload) {
    const rawdiscountAmount = payload.discountAmount
    if (rawdiscountAmount === undefined || rawdiscountAmount === null || rawdiscountAmount === '') {
      delete payload.discountAmount
    } else {
      const numdiscountAmount = typeof rawdiscountAmount === 'number' ? rawdiscountAmount : Number(rawdiscountAmount)
      if (Number.isFinite(numdiscountAmount)) payload.discountAmount = numdiscountAmount
      else delete payload.discountAmount
    }
  }
  if ('taxRate' in payload) {
    const rawtaxRate = payload.taxRate
    if (rawtaxRate === undefined || rawtaxRate === null || rawtaxRate === '') {
      delete payload.taxRate
    } else {
      const numtaxRate = typeof rawtaxRate === 'number' ? rawtaxRate : Number(rawtaxRate)
      if (Number.isFinite(numtaxRate)) payload.taxRate = numtaxRate
      else delete payload.taxRate
    }
  }
  if ('taxAmount' in payload) {
    const rawtaxAmount = payload.taxAmount
    if (rawtaxAmount === undefined || rawtaxAmount === null || rawtaxAmount === '') {
      delete payload.taxAmount
    } else {
      const numtaxAmount = typeof rawtaxAmount === 'number' ? rawtaxAmount : Number(rawtaxAmount)
      if (Number.isFinite(numtaxAmount)) payload.taxAmount = numtaxAmount
      else delete payload.taxAmount
    }
  }
  if ('laborHourRate' in payload) {
    const raw = payload.laborHourRate
    if (raw === undefined || raw === null || raw === '') {
      delete payload.laborHourRate
    } else {
      const num = typeof raw === 'number' ? raw : Number(raw)
      if (Number.isFinite(num)) payload.laborHourRate = num
      else delete payload.laborHourRate
    }
  }
  if ('manufacturingHourRate' in payload) {
    const raw = payload.manufacturingHourRate
    if (raw === undefined || raw === null || raw === '') {
      delete payload.manufacturingHourRate
    } else {
      const num = typeof raw === 'number' ? raw : Number(raw)
      if (Number.isFinite(num)) payload.manufacturingHourRate = num
      else delete payload.manufacturingHourRate
    }
  }
  if ('costingDate' in payload) {
    const raw = payload.costingDate
    if (raw === undefined || raw === null || raw === '') {
      delete payload.costingDate
    }
  }
  if ('quotationStatus' in payload) {
    const rawquotationStatus = payload.quotationStatus
    if (rawquotationStatus === undefined || rawquotationStatus === null || rawquotationStatus === '') {
      delete payload.quotationStatus
    } else {
      const numquotationStatus = typeof rawquotationStatus === 'number' ? rawquotationStatus : Number(rawquotationStatus)
      if (Number.isFinite(numquotationStatus)) payload.quotationStatus = numquotationStatus
      else delete payload.quotationStatus
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.salesQuotationHeaderId) {
    payload.salesQuotationHeaderId = props.formData.salesQuotationHeaderId
    delete payload.numberingRuleCode
    delete payload.pricingConditionNumberingRuleCode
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
  if (!props.formData?.salesQuotationHeaderId) {
    applyQuotationHeaderDateDefaults(formState)
    previewCreateNumberingCodes()
  }
  applyScopeDefaults(formState as Record<string, unknown>, !props.formData?.salesQuotationHeaderId)
  componentRows.value = []
  operationRows.value = []
  moldRows.value = []
  moldManagedOwnerKeys.value = new Set()
  salesQuotationProductTableRef.value?.resetRows?.()
  const loadedItems = (props.formData as { items?: Record<string, unknown>[] } | null)?.items
  childSalesQuotationProductRows.value = props.formData?.salesQuotationHeaderId
    ? singleSalesQuotationProductRow(loadedItems)
    : []
  selectedProductCode.value = undefined
  if (childSalesQuotationProductRows.value.length === 0) {
    selectedModelCode.value = undefined
    appliedModelCode.value = ''
  }
  bindSingleProductSelection()
  activeTab.value = 'tab-0'
  detailTab.value = 'product'
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

<style scoped lang="css">
/* 上主下从各占弹窗 body 约 1/2；主表区内部滚动，子表用 scroll.y */
.quotation-form__master {
  display: flex;
  flex-direction: column;
  min-height: 0;
}

/* 无 Tabs 时主表半区直接滚动 */
.quotation-form__master > div {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.quotation-form__master :deep(.quotation-form-tabs.ant-tabs) {
  display: flex;
  flex: 1 1 auto;
  flex-direction: column;
  min-height: 0;
  height: 100%;
}

.quotation-form__master :deep(.ant-tabs-nav) {
  flex-shrink: 0;
  margin-bottom: 8px;
}

.quotation-form__master :deep(.ant-tabs-content-holder) {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.quotation-form__master :deep(.ant-tabs-content),
.quotation-form__master :deep(.ant-tabs-tabpane) {
  height: 100%;
}

.quotation-form__detail :deep(.quotation-form-detail-tabs.ant-tabs) {
  display: flex;
  flex: 1 1 auto;
  flex-direction: column;
  min-height: 0;
  height: 100%;
}

.quotation-form__detail :deep(.ant-tabs-nav) {
  flex-shrink: 0;
  margin-bottom: 8px;
}

.quotation-form__detail :deep(.ant-tabs-content-holder),
.quotation-form__detail :deep(.ant-tabs-content),
.quotation-form__detail :deep(.ant-tabs-tabpane) {
  height: 100%;
  min-height: 0;
}
</style>
