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
                  :disabled-date="disabledQuotationDate"
                  style="width: 100%"
                  @change="onQuotationDateChange"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="t('logistics.sales.quotation.page.validityPeriod')"
                name="validFrom"
              >
                <a-range-picker
                  v-model:value="validityRange"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                  :placeholder="validityRangePlaceholders"
                  @change="onValidityRangeChange"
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
                :label="pi.label('minOrderQuantity')"
                name="minOrderQuantity"
              >
                <a-input-number
                  v-model:value="formState.minOrderQuantity"
                  :placeholder="pi.ph('minOrderQuantity')"
                  :min="0"
                  :precision="0"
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
                  disabled
                  :precision="4"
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
                  dict-type="accounting_tax_code"
                  :placeholder="pi.ph('taxCode')"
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
                  disabled
                  :precision="2"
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
    <!-- 下：四个子表。产品行随主表保存；构成/工序由重算写入；模具装备按成品行另存 -->
    <div
      ref="detailHostRef"
      class="quotation-form__detail flex min-h-0 flex-1 flex-col overflow-hidden"
    >
    <a-spin
      :spinning="detailAreaSpinning"
      :tip="detailAreaSpinTip"
      class="flex min-h-0 flex-1 flex-col"
    >
    <a-tabs
      v-model:active-key="detailTab"
      class="quotation-form-detail-tabs"
      @change="handleDetailTabChange"
    >
      <a-tab-pane
        key="product"
        :tab="t('logistics.sales.quotation.page.productSectionTitle')"
      >
    <div
      v-if="detailTab === 'product'"
      class="flex h-full min-h-0 flex-col"
    >
    <div class="mb-2 flex shrink-0 items-center gap-2">
      <span class="shrink-0 text-sm text-text">{{ t('logistics.sales.quotation.page.modelCode') }}</span>
      <TaktSelect
        v-model:value="selectedModelCode"
        class="w-64"
        api-url="TaktBomMaterialCosts/model-options"
        :api-params="modelOptionParams"
        :get-popup-container="getSelectPopupContainer"
        :disabled="loading || modelBreakdownLoading || !modelOptionParams"
        allow-clear
        show-search
        @change="handleModelChange"
      />
    </div>
    <div class="quotation-form__detail-table-wrap min-h-0 flex-1 overflow-hidden">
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
      class="h-full w-full min-h-0 min-w-0"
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
          dict-type="accounting_tax_code"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="salesQuotationProductPi.ph('taxCode')"
          disabled
        />
      </template>
    </TaktEditableTable>
    </div>
    </div>
      </a-tab-pane>
      <a-tab-pane
        key="component"
        :tab="t('logistics.sales.quotation.page.tabComponents')"
        :force-render="false"
      >
        <div
          v-if="detailTab === 'component'"
          class="flex h-full min-h-0 flex-col"
        >
          <div
            v-if="!hasModelSelected"
            class="flex h-full min-h-[160px] items-center justify-center"
          >
            <a-empty :description="t('logistics.sales.quotation.page.selectModelToQuote')" />
          </div>
          <div
            v-else
            class="flex h-full min-h-0 flex-col gap-2"
          >
            <div class="flex shrink-0 justify-end">
              <a-button
                :disabled="componentExportDisabled"
                :loading="componentExporting"
                @click="handleExportComponentBom"
              >
                {{ t('common.page.button.export') }}
              </a-button>
            </div>
            <div class="quotation-form__detail-table-wrap min-h-0 flex-1 overflow-hidden">
              <TaktSingleTable
                class="h-full min-h-0"
                entity-scope="company"
                :columns="componentColumns"
                :visible-column-keys="componentVisibleColumnKeys"
                :data-source="componentPageRows"
                :loading="detailBreakdownLoading"
                :stripe="true"
                :virtual="true"
                :row-key="componentRowKeyAsRecord"
                :show-row-selection="false"
                :include-audit-fields="false"
                scroll-layout="editable"
                :scroll="{ x: 2800, y: detailScrollYPx }"
                table-mode="single"
                :show-pagination="true"
                v-model:current="componentPageIndex"
                v-model:page-size="componentPageSize"
                :total="componentTotal"
                @pagination-change="handleComponentPaginationChange"
              />
            </div>
          </div>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="operation"
        :tab="t('logistics.sales.quotation.page.tabOperations')"
        :force-render="false"
      >
        <div
          v-if="detailTab === 'operation'"
          class="flex h-full min-h-0 flex-col"
        >
          <div
            v-if="!hasModelSelected"
            class="flex h-full min-h-[160px] items-center justify-center"
          >
            <a-empty :description="t('logistics.sales.quotation.page.selectModelToQuote')" />
          </div>
          <div
            v-else
            class="quotation-form__detail-table-wrap min-h-0 flex-1 overflow-hidden"
          >
            <TaktSingleTable
              class="h-full min-h-0"
              entity-scope="company"
              :columns="operationColumns"
              :visible-column-keys="operationVisibleColumnKeys"
              :data-source="operationPageRows"
              :loading="detailBreakdownLoading"
              :stripe="true"
              :virtual="true"
              :row-key="operationRowKeyAsRecord"
              :show-row-selection="false"
              :include-audit-fields="false"
              scroll-layout="editable"
              :scroll="{ x: 780, y: detailScrollYPx }"
              table-mode="single"
              :show-pagination="true"
              v-model:current="operationPageIndex"
              v-model:page-size="operationPageSize"
              :total="operationTotal"
            />
          </div>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tooling"
        :tab="t('logistics.sales.quotation.page.tabToolings')"
        :force-render="false"
      >
        <div
          v-if="detailTab === 'tooling'"
          class="flex h-full min-h-0 flex-col"
        >
          <div
            v-if="!hasModelSelected"
            class="flex h-full min-h-[160px] items-center justify-center"
          >
            <a-empty :description="t('logistics.sales.quotation.page.selectModelToQuote')" />
          </div>
          <div
            v-else
            class="quotation-form__detail-table-wrap min-h-0 flex-1 overflow-hidden"
          >
            <TaktSingleTable
              class="h-full min-h-0"
              entity-scope="company"
              :columns="toolingColumns"
              :visible-column-keys="toolingVisibleColumnKeys"
              :data-source="toolingPageRows"
              :loading="detailBreakdownLoading"
              :stripe="true"
              :virtual="true"
              :row-key="toolingRowKeyAsRecord"
              :show-row-selection="false"
              :include-audit-fields="false"
              scroll-layout="editable"
              :scroll="{ x: 1060, y: detailScrollYPx }"
              table-mode="single"
              :show-pagination="true"
              v-model:current="toolingPageIndex"
              v-model:page-size="toolingPageSize"
              :total="toolingTotal"
            />
          </div>
        </div>
      </a-tab-pane>
    </a-tabs>
    </a-spin>
    </div>
  </a-form>
</template>

<script setup lang="ts">
/**
 * Takt销售报价实体维护表单 · 由 generate-vue-master-detail-from-api.cjs 根据 types/api 生成
 * @module views/logistics/sales/quotation/components
 */
import { useI18n } from 'vue-i18n'
import { adaptGeneratedRecord, copyUnknownRecord, readErrorMessage, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import type { Dayjs } from 'dayjs'
import dayjs from 'dayjs'
import { useSalesQuotationI18n } from '../composables/useQuotationI18n'
import { useTaktFormNumbering } from '@/composables/useTaktFormNumbering'

/** 实体字段 i18n */
const pi = useSalesQuotationI18n()

import type { TableColumnsType } from 'ant-design-vue'
import { InputNumber } from 'ant-design-vue'
import type { SalesQuotationHeaderCreate } from '@/types/logistics/sales/quotationHeader.types'
import { calculateSalesQuotationRounding, previewSalesQuotationMaterialBreakdown, previewSalesQuotationModelBreakdown } from '@/api/logistics/sales/quotationHeader.api'
import { getModelDestinationOptionsByMaterial } from '@/api/logistics/materials/modelDestination.api'
import type { SalesQuotationComponent } from '@/types/logistics/sales/quotationComponent.types'
import type { SalesQuotationMaterialBreakdown, SalesQuotationModelBreakdown } from '@/types/logistics/sales/quotationHeader.types'
import type { SalesQuotationTooling } from '@/types/logistics/sales/quotationTooling.types'
import type { SalesQuotationOperation } from '@/types/logistics/sales/quotationOperation.types'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import { RiDeleteBinLine, RiQuestionLine } from '@remixicon/vue'
import { getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { exportQuotationBomPageXlsx } from '@/utils/taktQuotationBomExport'
import { message } from 'ant-design-vue'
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
 * 上下文隔离字段：租户 / 公司 / CultureCode / PlantCode（登录或公司切换注入；只读）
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
/** 机种（TaktBomMaterialCosts/model-options）；选中后带出全部成品并一次查全部 BOM 成本明细 */
const selectedModelCode = ref<string | undefined>(undefined)
/** 已经按该机种展开过，避免回填时重复请求 */
const appliedModelCode = ref('')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["plantCode","salesQuotationCode","customerCode","customerName1","quotationDate","validFrom","validTo","plannedDeliveryTime","minOrderQuantity","salesGroup","salesQuotationType","pricingProcedure","pricingConditionCode","totalQuantity","discountAmount","currencyCode","taxCode","taxAmount","quotationAmountMoving","totalAmountMoving","actualAmountMoving","quotationAmountStandard","totalAmountStandard","actualAmountStandard","quotationAmountPurchase","totalAmountPurchase","actualAmountPurchase","laborHourRate","manufacturingHourRate","hasSalesOrder","quotationStatus","tenantCode","companyCode","cultureCode","extField","remark"]

import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { useSalesQuotationProductI18n } from '../composables/useQuotationProductI18n'

const salesQuotationProductPi = useSalesQuotationProductI18n()

/** 弹窗/表格内 TaktSelect 下拉挂载容器（避免 overflow 裁剪） */
function getSelectPopupContainer(triggerNode?: HTMLElement): HTMLElement {
  return triggerNode?.ownerDocument?.body ?? document.body
}

const childSalesQuotationProductRows = ref<Record<string, unknown>[]>([])
/**
 * 构成当前页（服务端分页；禁止一次绑 10万+ 到 a-table）。
 * shallowRef：禁止 deep reactive。
 */
const componentRows = shallowRef<SalesQuotationComponent[]>([])
/** 构成总行数（整树） */
const componentTotal = ref(0)
/** 构成页码（从 1） */
const componentPageIndex = ref(getTaktDefaultPageIndex())
/** 构成每页大小 */
const componentPageSize = ref(getTaktDefaultPageSize())
/** 构成导出中 */
const componentExporting = ref(false)
/** 工序（量小，一次带出） */
const operationRows = shallowRef<SalesQuotationOperation[]>([])
/** 工序页码 */
const operationPageIndex = ref(getTaktDefaultPageIndex())
/** 工序每页大小 */
const operationPageSize = ref(getTaktDefaultPageSize())
/** 详情带回的模具装备 */
const toolingRows = ref<SalesQuotationTooling[]>([])
/** 模具装备页码 */
const toolingPageIndex = ref(getTaktDefaultPageIndex())
/** 模具装备每页大小 */
const toolingPageSize = ref(getTaktDefaultPageSize())
/** 选机种仅拉成品行时的 loading */
const modelBreakdownLoading = ref(false)
/** 切到构成/工序/模具装备后再拉/绑定明细的 loading（须先亮再拉数） */
const detailBreakdownLoading = ref(false)
/** 构成导出禁用 */
const componentExportDisabled = computed(
  () => detailBreakdownLoading.value || componentRows.value.length === 0,
)
/** 工序/模具装备是否已随明细拉取 */
const modelBomDetailsLoaded = ref(false)
/** 表单会话号：取消/reset 递增，作废进行中异步，避免关窗后仍把 loading 写回 */
let formSessionSeq = 0
/** 明细区统一加载态（标签先切换，加载器立刻可见） */
const detailAreaSpinning = computed(() => modelBreakdownLoading.value || detailBreakdownLoading.value)
/** 明细区加载提示 */
const detailAreaSpinTip = computed(() => {
  if (detailBreakdownLoading.value) {
    return t('logistics.sales.quotation.page.detailLoading')
  }
  if (modelBreakdownLoading.value) {
    return t('logistics.sales.quotation.page.modelLoading')
  }
  return undefined
})
/** 已带出或加载过模具装备清单的成品行，保存时按当前行提交，避免重算把删掉的模具装备加回 */
const toolingManagedOwnerKeys = ref(new Set<string>())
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
  productFormColumn('toolingCost', 110, true),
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
 * 从成品行同步机种展示（详情回填；构成/工序不按成品过滤）
 */
function syncModelFromProducts(): void {
  const row = childSalesQuotationProductRows.value[0]
  if (!row) {
    return
  }
  const modelCode = String(row.modelCode ?? '').trim()
  appliedModelCode.value = modelCode
  selectedModelCode.value = modelCode || undefined
}

/**
 * 组件标识文案（0=非采购件F不判定；1=共通；2=专用）
 * @param value 组件标识
 * @returns 文案
 */
function formatComponentShare(value: unknown): string {
  const share = Number(value)
  if (share === 1) {
    return t('logistics.sales.quotation.page.componentShareCommon')
  }
  if (share === 2) {
    return t('logistics.sales.quotation.page.componentShareDedicated')
  }
  return ''
}

/**
 * 给构成、工序、模具装备补上所属成品物料，便于同时看多个 BOM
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
    `${row.salesQuotationProductId ?? ''}-${row.bomLevel ?? ''}-${row.bomItemCode ?? ''}-${row.lineNumber}-${row.componentCode ?? ''}`,
  )
}

/**
 * 构成 row-key（TaktSingleTable）
 * @param record 行
 * @returns 键
 */
function componentRowKeyAsRecord(record: Record<string, unknown>): string {
  return componentRowKey(adaptGeneratedRecord<SalesQuotationComponent>(record))
}

/** 构成当前页（服务端已分页，直接绑定） */
const componentPageRows = computed(
  () => readUnknownRecordList(componentRows.value),
)

/**
 * 导出构成当前页
 */
function handleExportComponentBom(): void {
  if (componentExportDisabled.value) {
    return
  }
  componentExporting.value = true
  try {
    exportQuotationBomPageXlsx(
      String(selectedModelCode.value ?? ''),
      componentRows.value,
      {
        productMaterialCode: t('logistics.sales.quotation.page.productMaterialCode'),
        lineNumber: salesQuotationProductPi.label('lineNumber'),
        bomLevel: t('logistics.sales.quotation.page.bomLevel'),
        bomItemCode: t('logistics.sales.quotation.page.bomItemCode'),
        componentCode: t('logistics.sales.quotation.page.componentCode'),
        componentShare: t('logistics.sales.quotation.page.componentShare'),
        componentShareCommon: t('logistics.sales.quotation.page.componentShareCommon'),
        componentShareDedicated: t('logistics.sales.quotation.page.componentShareDedicated'),
        componentDescription: t('logistics.sales.quotation.page.componentDescription'),
        componentQuantity: t('logistics.sales.quotation.page.componentQuantity'),
        scrapRate: t('logistics.sales.quotation.page.scrapRate'),
        actualComponentQuantity: t('logistics.sales.quotation.page.actualComponentQuantity'),
        movingAveragePrice: t('logistics.sales.quotation.page.movingAveragePrice'),
        standardPrice: t('logistics.sales.quotation.page.standardPrice'),
        netPurchasePrice: t('logistics.sales.quotation.page.netPurchasePrice'),
      },
    )
    message.success(t('logistics.sales.quotation.page.componentExportSuccess'))
  } catch (error: unknown) {
    message.error(readErrorMessage(error, t('logistics.sales.quotation.page.componentExportFailed')))
  } finally {
    componentExporting.value = false
  }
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
 * 模具装备行键
 * @param row 模具装备行
 * @returns 行键
 */
function toolingRowKey(row: SalesQuotationTooling): string {
  return persistedOrFallbackKey(
    row.salesQuotationToolingId,
    `${row.salesQuotationProductId ?? ''}-${row.lineNumber}-${row.toolingCode ?? ''}`,
  )
}

/**
 * 从当前预览中去掉一条模具装备。保存后重算不再按 BOM 把该行加回。
 * @param record 模具装备行
 */
function handleRemovePreviewTooling(record: SalesQuotationTooling): void {
  const key = toolingRowKey(record)
  toolingRows.value = toolingRows.value.filter((row) => toolingRowKey(row) !== key)
}

/**
 * 模具装备单价/金额/摊销输入
 * @param record 行
 * @param field 字段
 * @returns VNode
 */
function renderToolingNumberCell(
  record: SalesQuotationTooling,
  field: 'toolingUnitPrice' | 'toolingAmount' | 'amortizationQuantity' | 'unitToolingCost',
) {
  return h(InputNumber, {
    value: clampToolingPrice(record[field]),
    min: 0,
    precision: 5,
    class: 'w-full',
    onChange: (value: number | string | null) => {
      record[field] = clampToolingPrice(value)
    },
  })
}

/** 去重后的模具装备全量 */
const filteredToolings = computed(() => toolingRows.value)
/** 工序总行数 */
const operationTotal = computed(() => operationRows.value.length)
/** 模具装备总行数 */
const toolingTotal = computed(() => filteredToolings.value.length)
/** 工序当前页 */
const operationPageRows = computed(() => {
  const size = Math.max(1, operationPageSize.value)
  const start = (operationPageIndex.value - 1) * size
  return readUnknownRecordList(operationRows.value.slice(start, start + size))
})
/** 模具装备当前页 */
const toolingPageRows = computed(() => {
  const size = Math.max(1, toolingPageSize.value)
  const start = (toolingPageIndex.value - 1) * size
  return readUnknownRecordList(filteredToolings.value.slice(start, start + size))
})

/**
 * 工序 row-key（TaktSingleTable）
 * @param record 行
 * @returns 键
 */
function operationRowKeyAsRecord(record: Record<string, unknown>): string {
  return operationRowKey(adaptGeneratedRecord<SalesQuotationOperation>(record))
}

/**
 * 模具装备 row-key（TaktSingleTable）
 * @param record 行
 * @returns 键
 */
function toolingRowKeyAsRecord(record: Record<string, unknown>): string {
  return toolingRowKey(adaptGeneratedRecord<SalesQuotationTooling>(record))
}

/** 构成列（成本重算写入，表单只读；顺序与 TaktSalesQuotationComponent 业务列一致） */
const componentColumns = computed<TableColumnsType>(() => [
  { title: t('logistics.sales.quotation.page.productMaterialCode'), dataIndex: 'productMaterialCode', key: 'productMaterialCode', width: 140 },
  { title: salesQuotationProductPi.label('lineNumber'), dataIndex: 'lineNumber', key: 'lineNumber', width: 80 },
  { title: t('logistics.sales.quotation.page.bomLevel'), dataIndex: 'bomLevel', key: 'bomLevel', width: 80 },
  { title: t('logistics.sales.quotation.page.bomItemCode'), dataIndex: 'bomItemCode', key: 'bomItemCode', width: 100 },
  { title: t('logistics.sales.quotation.page.componentCode'), dataIndex: 'componentCode', key: 'componentCode', width: 180 },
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
/** 构成列可见键 */
const componentVisibleColumnKeys = computed(() =>
  componentColumns.value.map((col) => String(col.key ?? '')).filter(Boolean),
)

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
  { title: t('entity.salesquotationoperation.costingdate'), dataIndex: 'costingDate', key: 'costingDate', width: 120 },
])
/** 工序列可见键 */
const operationVisibleColumnKeys = computed(() =>
  operationColumns.value.map((col) => String(col.key ?? '')).filter(Boolean),
)

/** 模具装备列（按成品行维护；删除用 CreateActionColumn） */
const toolingColumns = computed<TableColumnsType>(() => [
  { title: t('logistics.sales.quotation.page.productMaterialCode'), dataIndex: 'productMaterialCode', key: 'productMaterialCode', width: 140 },
  { title: salesQuotationProductPi.label('lineNumber'), dataIndex: 'lineNumber', key: 'lineNumber', width: 80 },
  { title: t('logistics.sales.quotation.page.toolingCode'), dataIndex: 'toolingCode', key: 'toolingCode', width: 120 },
  { title: t('logistics.sales.quotation.page.toolingDescription'), dataIndex: 'toolingDescription', key: 'toolingDescription', width: 160 },
  { title: t('logistics.sales.quotation.page.toolingQuantity'), dataIndex: 'toolingQuantity', key: 'toolingQuantity', width: 100 },
  {
    title: t('logistics.sales.quotation.page.toolingUnitPrice'),
    dataIndex: 'toolingUnitPrice',
    key: 'toolingUnitPrice',
    width: 110,
    customRender: ({ record }) => renderToolingNumberCell(record as SalesQuotationTooling, 'toolingUnitPrice'),
  },
  {
    title: t('logistics.sales.quotation.page.toolingAmount'),
    dataIndex: 'toolingAmount',
    key: 'toolingAmount',
    width: 110,
    customRender: ({ record }) => renderToolingNumberCell(record as SalesQuotationTooling, 'toolingAmount'),
  },
  {
    title: t('logistics.sales.quotation.page.amortizationQuantity'),
    dataIndex: 'amortizationQuantity',
    key: 'amortizationQuantity',
    width: 110,
    customRender: ({ record }) => renderToolingNumberCell(record as SalesQuotationTooling, 'amortizationQuantity'),
  },
  {
    title: t('logistics.sales.quotation.page.unitToolingCost'),
    dataIndex: 'unitToolingCost',
    key: 'unitToolingCost',
    width: 110,
    customRender: ({ record }) => renderToolingNumberCell(record as SalesQuotationTooling, 'unitToolingCost'),
  },
  { title: t('entity.salesquotationtooling.costingdate'), dataIndex: 'costingDate', key: 'costingDate', width: 120 },
  CreateActionColumn<SalesQuotationTooling>({
    width: 80,
    actions: [
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'logistics:sales:quotation:update',
        onClick: (record) => handleRemovePreviewTooling(record),
      },
    ],
  }),
])
/** 模具装备列可见键 */
const toolingVisibleColumnKeys = computed(() =>
  toolingColumns.value.map((col) => String(col.key ?? '')).filter(Boolean),
)

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<SalesQuotationHeaderCreate & { salesQuotationHeaderId?: string }> | null | undefined) {
  const source = val as (Partial<SalesQuotationHeaderCreate> & {
    items?: Record<string, unknown>[]
    components?: SalesQuotationComponent[]
    operations?: SalesQuotationOperation[]
    toolings?: SalesQuotationTooling[]
  }) | null | undefined
  childSalesQuotationProductRows.value = singleSalesQuotationProductRow(source?.items)
  const loadedComponents = stampProductMaterial(source?.components ?? [])
  componentRows.value = loadedComponents
  componentTotal.value = loadedComponents.length
  componentPageIndex.value = getTaktDefaultPageIndex()
  operationRows.value = stampProductMaterial(source?.operations ?? [])
  operationPageIndex.value = getTaktDefaultPageIndex()
  toolingRows.value = stampProductMaterial(
    (source?.toolings ?? []).map((row) => ({ ...row, toolingQuantity: 1 })),
  )
  toolingPageIndex.value = getTaktDefaultPageIndex()
  modelBomDetailsLoaded.value = (source?.components?.length ?? 0) > 0
    || (source?.operations?.length ?? 0) > 0
    || (source?.toolings?.length ?? 0) > 0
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
  for (const row of toolingRows.value) {
    const owner = String(row.salesQuotationProductId ?? '').trim()
    if (owner && owner !== '0') {
      managed.add(owner)
    }
  }
  toolingManagedOwnerKeys.value = managed
  syncModelFromProducts()
}

/**
 * 开启新表单会话（取消/重置时调用）
 * @returns 当前会话号
 */
function beginFormSession(): number {
  formSessionSeq += 1
  return formSessionSeq
}

/**
 * 异步回调是否仍属当前会话
 * @param session 发起时的会话号
 * @returns 是否有效
 */
function isFormSessionActive(session: number): boolean {
  return session === formSessionSeq
}

/**
 * 立刻关掉机种/明细/导出 loading（关窗、重置用）
 */
function stopAllFormLoading(): void {
  modelBreakdownLoading.value = false
  detailBreakdownLoading.value = false
  componentExporting.value = false
}

/**
 * 清空构成/工序/模具装备内存与分页
 */
function clearModelBomDetails(): void {
  componentRows.value = []
  componentTotal.value = 0
  componentPageIndex.value = getTaktDefaultPageIndex()
  operationRows.value = []
  operationPageIndex.value = getTaktDefaultPageIndex()
  toolingRows.value = []
  toolingPageIndex.value = getTaktDefaultPageIndex()
  toolingManagedOwnerKeys.value = new Set()
  modelBomDetailsLoaded.value = false
  detailBreakdownLoading.value = false
}

/**
 * 当前是否已选机种（未选则构成/工序/模具装备只展示空态提示，禁止拉数）
 * @returns 是否已选
 */
function hasSelectedModelCode(): boolean {
  return String(selectedModelCode.value ?? '').trim().length > 0
}

/** 模板用：是否已选机种 */
const hasModelSelected = computed(() => hasSelectedModelCode())

/**
 * 等浏览器先画出标签页与加载器
 * @returns {Promise<void>}
 */
function yieldForTabPaint(): Promise<void> {
  return new Promise((resolve) => {
    requestAnimationFrame(() => {
      requestAnimationFrame(() => resolve())
    })
  })
}

/**
 * 成品行 → 归属键 / 物料编码映射
 * @returns 行号映射
 */
function buildProductLineMaps(): {
  productByLine: Map<number, Record<string, unknown>>
  ownerByLine: Map<number, string>
} {
  const productByLine = new Map<number, Record<string, unknown>>()
  const ownerByLine = new Map<number, string>()
  for (const product of childSalesQuotationProductRows.value) {
    const line = Number(product.lineNumber)
    productByLine.set(line, product)
    ownerByLine.set(line, salesQuotationProductOwnerKey(product) || `line-${line}`)
  }
  return { productByLine, ownerByLine }
}

/**
 * 写入构成当前页（服务端已排序分页）
 * @param breakdown 机种分解当前页
 */
function applyComponentPage(breakdown: SalesQuotationModelBreakdown): void {
  const { productByLine, ownerByLine } = buildProductLineMaps()
  componentRows.value = (breakdown.components ?? []).map((row) => {
    const line = Number(row.productLineNumber ?? 0)
    return {
      ...row,
      salesQuotationProductId: ownerByLine.get(line) ?? '',
      productMaterialCode: String(productByLine.get(line)?.materialCode ?? ''),
    }
  })
  componentTotal.value = Number(breakdown.componentTotal ?? componentRows.value.length)
  componentPageIndex.value = breakdown.componentPageIndex ?? componentPageIndex.value
  componentPageSize.value = breakdown.componentPageSize ?? componentPageSize.value
}

/**
 * 首次明细：工序/模具装备一次写入
 * @param breakdown 含工序/模具装备的分解
 */
function applyOperationsAndToolings(breakdown: SalesQuotationModelBreakdown): void {
  const { productByLine, ownerByLine } = buildProductLineMaps()
  operationRows.value = (breakdown.operations ?? []).map((row) => {
    const line = Number(row.productLineNumber ?? 0)
    return {
      ...row,
      salesQuotationProductId: ownerByLine.get(line) ?? '',
      productMaterialCode: String(productByLine.get(line)?.materialCode ?? ''),
    }
  })
  toolingRows.value = (breakdown.toolings ?? []).map((row) => {
    const line = Number(row.productLineNumber ?? 0)
    return {
      ...row,
      toolingQuantity: 1,
      salesQuotationProductId: ownerByLine.get(line) ?? ownerByLine.values().next().value ?? '',
      productMaterialCode: String(productByLine.get(line)?.materialCode ?? ''),
    }
  })
  toolingManagedOwnerKeys.value = new Set(ownerByLine.values())
  modelBomDetailsLoaded.value = true
}

/**
 * 拉取构成指定页（及首次工序/模具装备）
 * @param pageIndex 页码
 * @param pageSize 每页大小
 */
async function loadModelBomDetailsPage(pageIndex: number, pageSize: number): Promise<void> {
  const session = formSessionSeq
  const modelCode = String(selectedModelCode.value ?? '').trim()
  const plantCode = String(formState.plantCode || tenantStore.currentCompanyRelatedPlant || '').trim()
  if (!modelCode || !plantCode) {
    clearModelBomDetails()
    return
  }
  detailBreakdownLoading.value = true
  try {
    await nextTick()
    await yieldForTabPaint()
    if (!isFormSessionActive(session)) {
      return
    }
    const breakdown = await previewSalesQuotationModelBreakdown({
      modelCode,
      plantCode,
      laborHourRate: Number(formState.laborHourRate ?? 0) || 0,
      manufacturingHourRate: Number(formState.manufacturingHourRate ?? 0) || 0,
      includeBomDetails: true,
      componentPageIndex: pageIndex,
      componentPageSize: pageSize,
      shareJudgmentOnly: false,
    })
    if (!isFormSessionActive(session)) {
      return
    }
    if (!modelBomDetailsLoaded.value) {
      applyOperationsAndToolings(breakdown)
    }
    applyComponentPage(breakdown)
  } finally {
    if (isFormSessionActive(session)) {
      detailBreakdownLoading.value = false
    }
  }
}

/**
 * 标签已切过去之后：有机种才按页拉 BOM；无机种直接空表
 * @returns {Promise<void>}
 */
async function ensureModelBomDetailsLoaded(): Promise<void> {
  const tab = detailTab.value
  if (tab !== 'component' && tab !== 'operation' && tab !== 'tooling') {
    detailBreakdownLoading.value = false
    return
  }
  if (!hasSelectedModelCode()) {
    clearModelBomDetails()
    return
  }
  if (tab === 'component') {
    await loadModelBomDetailsPage(componentPageIndex.value, componentPageSize.value)
    return
  }
  if (modelBomDetailsLoaded.value) {
    detailBreakdownLoading.value = false
    return
  }
  await loadModelBomDetailsPage(getTaktDefaultPageIndex(), componentPageSize.value)
}

/**
 * 构成表翻页/改每页大小 → 服务端再取一页（GetList 口径）
 * @param page 页码
 * @param pageSize 每页大小
 */
function handleComponentPaginationChange(page: number, pageSize: number): void {
  if (!hasSelectedModelCode()) {
    clearModelBomDetails()
    return
  }
  const session = formSessionSeq
  componentPageIndex.value = page
  componentPageSize.value = pageSize
  detailBreakdownLoading.value = true
  window.setTimeout(() => {
    if (!isFormSessionActive(session)) {
      return
    }
    void loadModelBomDetailsPage(page, pageSize)
  }, 0)
}

/**
 * 明细标签切换：无机种只展示空表；有机种再亮加载器并按页刷数
 * @param key 标签 key
 */
function handleDetailTabChange(key: string | number): void {
  const tab = String(key)
  scheduleRecalcDetailScrollYPx()
  if (tab !== 'component' && tab !== 'operation' && tab !== 'tooling') {
    detailBreakdownLoading.value = false
    return
  }
  if (!hasSelectedModelCode()) {
    clearModelBomDetails()
    scheduleRecalcDetailScrollYPx()
    return
  }
  const session = formSessionSeq
  detailBreakdownLoading.value = true
  window.setTimeout(() => {
    if (!isFormSessionActive(session)) {
      return
    }
    void ensureModelBomDetailsLoaded().finally(() => {
      if (isFormSessionActive(session)) {
        scheduleRecalcDetailScrollYPx()
      }
    })
  }, 0)
}

/**
 * 选中机种后：只拉成品/半成品行；构成/工序/模具装备等切到对应标签再刷新。
 * @param value 机种编码
 */
async function handleModelChange(value: string | number | (string | number)[] | undefined): Promise<void> {
  const modelCode = String(Array.isArray(value) ? value[0] : value ?? '').trim()
  if (modelCode === appliedModelCode.value) {
    return
  }
  const session = formSessionSeq
  const previousModelCode = appliedModelCode.value
  appliedModelCode.value = modelCode
  selectedModelCode.value = modelCode || undefined
  clearModelBomDetails()
  if (!modelCode) {
    childSalesQuotationProductRows.value = []
    modelBreakdownLoading.value = false
    return
  }
  const plantCode = String(formState.plantCode || tenantStore.currentCompanyRelatedPlant || '').trim()
  if (!plantCode) {
    appliedModelCode.value = previousModelCode
    selectedModelCode.value = previousModelCode || undefined
    return
  }
  modelBreakdownLoading.value = true
  try {
    const breakdown = await previewSalesQuotationModelBreakdown({
      modelCode,
      plantCode,
      laborHourRate: Number(formState.laborHourRate ?? 0) || 0,
      manufacturingHourRate: Number(formState.manufacturingHourRate ?? 0) || 0,
      includeBomDetails: false,
    })
    if (!isFormSessionActive(session)) {
      return
    }
    const products = (breakdown.products ?? []).map((product) => ({
      ...product,
      previewOwnerKey: `line-${product.lineNumber}`,
      quotationQuantity: product.quotationQuantity || 1,
      isObsolete: product.isObsolete ?? 0,
    }))
    childSalesQuotationProductRows.value = products as Record<string, unknown>[]
    syncModelFromProducts()
    if (detailTab.value === 'component' || detailTab.value === 'operation' || detailTab.value === 'tooling') {
      await ensureModelBomDetailsLoaded()
    }
  } catch (error) {
    if (isFormSessionActive(session)) {
      appliedModelCode.value = previousModelCode
      selectedModelCode.value = previousModelCode || undefined
    }
    throw error
  } finally {
    if (isFormSessionActive(session)) {
      modelBreakdownLoading.value = false
    }
  }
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
 * 用预览结果替换某一成品行的构成、工序、模具装备
 * @param ownerKey 成品行归属键
 * @param components 构成
 * @param operations 工序
 * @param toolings 模具装备
 */
function replaceOwnedBreakdown(
  ownerKey: string,
  components: SalesQuotationComponent[],
  operations: SalesQuotationOperation[],
  toolings: SalesQuotationTooling[],
): void {
  const stamp = <T extends { salesQuotationProductId?: string }>(rows: T[]): T[] =>
    rows.map((row) => ({ ...row, salesQuotationProductId: ownerKey }))
  toolingManagedOwnerKeys.value.add(ownerKey)
  const nextComponents = stampProductMaterial([
    ...componentRows.value.filter((row) => row.salesQuotationProductId !== ownerKey),
    ...stamp(components),
  ])
  componentRows.value = nextComponents
  componentTotal.value = nextComponents.length
  operationRows.value = stampProductMaterial([
    ...operationRows.value.filter((row) => row.salesQuotationProductId !== ownerKey),
    ...stamp(operations),
  ])
  toolingRows.value = stampProductMaterial([
    ...toolingRows.value.filter((row) => row.salesQuotationProductId !== ownerKey),
    ...stamp(toolings).map((row) => ({ ...row, toolingQuantity: 1 })),
  ])
  modelBomDetailsLoaded.value = true
  detailTab.value = 'component'
}

/**
 * 成品行物料变更：回填描述，并带出上月 BOM、标准工时与模具装备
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
    breakdown?.toolings ?? [],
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
    toolingCost: 0,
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
    costingDate: formatLocalDate(new Date()),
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
 * 模具装备价格不允许负数
 * @param value 输入值
 * @returns {number} 不小于 0 的数值
 */
function clampToolingPrice(value: unknown): number {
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
  delete master.toolings
  const productRows = salesQuotationProductTableRef.value?.getRows?.() ?? childSalesQuotationProductRows.value
  const ownerToLine = new Map<string, number>()
  for (const row of productRows) {
    const owner = salesQuotationProductOwnerKey(row)
    const line = Number(row.lineNumber ?? 0)
    if (owner && Number.isFinite(line) && line > 0) {
      ownerToLine.set(owner, line)
    }
  }
  const submittedToolingLineNumbers = [...ownerToLine.entries()]
    .filter(([owner]) => toolingManagedOwnerKeys.value.has(owner))
    .map(([, line]) => line)
  const toolings = toolingRows.value.flatMap((row) => {
    const line = ownerToLine.get(String(row.salesQuotationProductId ?? '')) ?? 0
    const code = String(row.toolingCode ?? '').trim()
    if (!submittedToolingLineNumbers.includes(line) || line <= 0 || !code) {
      return []
    }
    return [{
      productLineNumber: line,
      lineNumber: Number(row.lineNumber ?? 0) || 0,
      toolingCode: code,
      toolingDescription: row.toolingDescription ?? '',
      toolingUnitPrice: clampToolingPrice(row.toolingUnitPrice),
      toolingAmount: clampToolingPrice(row.toolingAmount),
      amortizationQuantity: clampToolingPrice(row.amortizationQuantity),
      unitToolingCost: clampToolingPrice(row.unitToolingCost),
      costingDate: row.costingDate || undefined,
    }]
  })
  return {
    ...master,
    toolings,
    submittedToolingLineNumbers,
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
const formState = reactive<Record<string, unknown>>({})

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

import {
  TAKT_TABLE_HEADER_FALLBACK_PX,
  TAKT_TABLE_SCROLL_Y_MIN,
  TAKT_TABLE_SUMMARY_ROW_HEIGHT_PX,
  measureConstrainedTableScrollY,
} from '@/utils/tableScroll'

/** 子表半区宿主（弹窗视口约 1/2） */
const detailHostRef = ref<HTMLElement | null>(null)
/** 成品行表 scroll.y（只在成品标签测量，换标签不改） */
const productScrollYPx = ref(TAKT_TABLE_SCROLL_Y_MIN)
/** 构成/工序/模具装备 scroll.y（只在对应标签测量，换标签不改成品表） */
const detailScrollYPx = ref(TAKT_TABLE_SCROLL_Y_MIN)
let detailHostResizeObserver: ResizeObserver | null = null

/**
 * 按当前可见标签的 `.quotation-form__detail-table-wrap` 实测 scroll.y。
 * 构成/工序/模具装备须预留内置分页高度，禁止用半区总高硬减固定常数（会裁掉分页）。
 */
function recalcDetailScrollYPx(): void {
  const host = detailHostRef.value
  if (host == null || host.clientHeight <= 0) {
    return
  }
  const isProduct = detailTab.value === 'product'
  const wrap = host.querySelector('.quotation-form__detail-table-wrap') as HTMLElement | null
  if (wrap == null || wrap.clientHeight <= 0) {
    return
  }
  let next: number
  if (isProduct) {
    const tableRoot = wrap.querySelector('.takt-editable-table') as HTMLElement | null
    const toolbar = tableRoot?.querySelector(':scope > .mb-2') as HTMLElement | null
    const chrome =
      12
      + (toolbar?.offsetHeight ?? 0)
      + TAKT_TABLE_HEADER_FALLBACK_PX
      + TAKT_TABLE_SUMMARY_ROW_HEIGHT_PX
    next = Math.max(TAKT_TABLE_SCROLL_Y_MIN, Math.floor(wrap.clientHeight - chrome))
  } else {
    const measured = measureConstrainedTableScrollY(wrap, { reservePagination: true })
    if (measured <= 0) {
      return
    }
    next = Math.max(TAKT_TABLE_SCROLL_Y_MIN, measured)
  }
  const target = isProduct ? productScrollYPx : detailScrollYPx
  if (Math.abs(next - target.value) < 8) {
    return
  }
  target.value = next
}

/**
 * 标签/机种切换后等 DOM 与 flex 限高完成再测（双 nextTick）
 */
function scheduleRecalcDetailScrollYPx(): void {
  void nextTick(() => {
    void nextTick(() => {
      recalcDetailScrollYPx()
    })
  })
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
  scheduleRecalcDetailScrollYPx()
  void nextTick(() => {
    bindDetailHostResizeObserver()
  })
  if (typeof window !== 'undefined') {
    window.addEventListener('resize', recalcDetailScrollYPx)
  }
})

watch([detailTab, hasModelSelected], () => {
  scheduleRecalcDetailScrollYPx()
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
  validTo: '9999-12-31',
  salesQuotationType: 0,
  pricingProcedure: 'Z10010',
  currencyCode: 'CNY',
  taxCode: 'J2',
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

/** 金额计算序号，丢弃过期响应 */
let salesQuotationAmountSeq = 0

/**
 * 调用销售报价金额接口，回填总数量、税费总金额、三套报价金额及明细金额
 * @returns {Promise<void>}
 */
async function applySalesQuotationAmounts() {
  const taxCode = String(formState.taxCode ?? '').trim()
  if (!taxCode) {
    return
  }
  const rows = salesQuotationProductTableRef.value?.getRows?.() ?? childSalesQuotationProductRows.value
  const current = ++salesQuotationAmountSeq
  try {
    const result = await calculateSalesQuotationRounding({
      taxCode,
      discountAmount: Number(formState.discountAmount ?? 0),
      lines: rows.map((row) => ({
        quotationQuantity: Number(row.quotationQuantity ?? 0),
        salesPerUnit: Number(row.salesPerUnit ?? 1000),
        quotationUnitPrice: Number(row.quotationUnitPrice ?? 0),
        quotationUnitPriceMoving: Number(row.quotationUnitPriceMoving ?? 0),
        quotationUnitPriceStandard: Number(row.quotationUnitPriceStandard ?? 0),
        quotationUnitPricePurchase: Number(row.quotationUnitPricePurchase ?? 0),
        discountRate: Number(row.discountRate ?? 0),
        discountAmount: Number(row.discountAmount ?? 0),
        isObsolete: Number(row.isObsolete ?? 0),
      })),
    })
    if (current !== salesQuotationAmountSeq) {
      return
    }
    formState.totalQuantity = result.totalQuantity
    formState.taxAmount = result.taxAmount
    formState.totalAmountMoving = result.totalAmountMoving
    formState.actualAmountMoving = result.actualAmountMoving
    formState.totalAmountStandard = result.totalAmountStandard
    formState.actualAmountStandard = result.actualAmountStandard
    formState.totalAmountPurchase = result.totalAmountPurchase
    formState.actualAmountPurchase = result.actualAmountPurchase
    result.lines.forEach((line, index) => {
      const row = rows[index]
      if (!row) {
        return
      }
      row.taxCode = taxCode
      row.discountAmount = line.discountAmount
      row.untaxedAmount = line.untaxedAmount
      row.taxAmount = line.taxAmount
      row.taxIncludedAmount = line.taxIncludedAmount
      row.quotationAmountMoving = line.quotationAmountMoving
      row.quotationAmountStandard = line.quotationAmountStandard
      row.quotationAmountPurchase = line.quotationAmountPurchase
    })
  } catch {
    // 税码未配置时保留原值，保存时由后端提示
  }
}

watch(
  () => {
    const rows = salesQuotationProductTableRef.value?.getRows?.() ?? childSalesQuotationProductRows.value
    return [
      formState.taxCode,
      formState.discountAmount,
      rows.map((row) => [
        row.quotationQuantity,
        row.salesPerUnit,
        row.quotationUnitPrice,
        row.quotationUnitPriceMoving,
        row.quotationUnitPriceStandard,
        row.quotationUnitPricePurchase,
        row.discountRate,
        row.discountAmount,
        row.isObsolete,
      ].join(',')).join('|'),
    ]
  },
  () => {
    void applySalesQuotationAmounts()
  },
)

/**
 * 报价日期 disabledDate：不可选今天之前的日期（Ant Design：(currentDate: dayjs) => boolean）
 * @param currentDate 当前格日期
 * @returns 是否禁用
 */
function disabledQuotationDate(currentDate: Dayjs): boolean {
  if (!currentDate) {
    return false
  }
  return currentDate.isBefore(dayjs().startOf('day'), 'day')
}

/**
 * 起止日期占位（起、止）
 */
const validityRangePlaceholders = computed(() => [pi.ph('validFrom'), pi.ph('validTo')] as [string, string])

/**
 * 有效起始日/有效截止日 ↔ RangePicker（提交仍拆成 validFrom / validTo）
 */
const validityRange = computed({
  get(): [string, string] | undefined {
    const from = formState.validFrom != null && formState.validFrom !== '' ? String(formState.validFrom) : ''
    const to = formState.validTo != null && formState.validTo !== '' ? String(formState.validTo) : ''
    if (!from && !to) {
      return undefined
    }
    return [from || to, to || from]
  },
  set(v: [string, string] | null | undefined) {
    if (!v || !Array.isArray(v) || v.length < 2 || (!v[0] && !v[1])) {
      applyValidityPeriodFromQuotationDate(formState.quotationDate as string | undefined)
      return
    }
    formState.validFrom = String(v[0] || v[1])
    formState.validTo = String(v[1] || v[0])
  },
})

/**
 * RangePicker change：写回 validFrom / validTo（清空则按报价日期重算，禁止空值）
 * @param dates 起止日期（value-format 字符串）或清空
 */
function onValidityRangeChange(dates: [string, string] | [Dayjs, Dayjs] | null): void {
  if (!dates || dates.length < 2) {
    applyValidityPeriodFromQuotationDate(formState.quotationDate as string | undefined)
    return
  }
  const start = typeof dates[0] === 'string' ? dates[0] : dates[0]?.format?.('YYYY-MM-DD')
  const end = typeof dates[1] === 'string' ? dates[1] : dates[1]?.format?.('YYYY-MM-DD')
  if (!start || !end) {
    applyValidityPeriodFromQuotationDate(formState.quotationDate as string | undefined)
    return
  }
  formState.validFrom = String(start)
  formState.validTo = String(end)
}

/**
 * 按报价日期回填有效期限：起始=报价日，截止=9999-12-31
 * @param quotationDate 报价日期（YYYY-MM-DD 或可解析值）
 */
function applyValidityPeriodFromQuotationDate(quotationDate: string | Dayjs | Date | null | undefined): void {
  const start =
    quotationDate === undefined || quotationDate === null || quotationDate === ''
      ? dayjs().startOf('day')
      : dayjs(quotationDate)
  formState.validFrom = (start.isValid() ? start : dayjs().startOf('day')).format('YYYY-MM-DD')
  formState.validTo = '9999-12-31'
}

/**
 * 报价日期变更：回填有效起始=报价日，截止默认 9999-12-31
 * @param value 选中的报价日期
 */
function onQuotationDateChange(value: string | Dayjs | null): void {
  applyValidityPeriodFromQuotationDate(value)
}

/**
 * 新增报价：报价日期为当天，有效截止默认 9999-12-31，计划交货时间 30 天
 * @param target 主表表单
 */
function applyQuotationHeaderDateDefaults(target: Record<string, unknown>): void {
  const today = dayjs().startOf('day')
  target.quotationDate = today.format('YYYY-MM-DD')
  target.validFrom = today.format('YYYY-MM-DD')
  target.validTo = '9999-12-31'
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
    beginFormSession()
    stopAllFormLoading()
    if (val?.salesQuotationHeaderId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])
      delete next.items
      delete next.components
      delete next.operations
      delete next.toolings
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
      applyScopeDefaults(formState, true)
      previewCreateNumberingCodes()
      clearModelBomDetails()
      selectedModelCode.value = undefined
      appliedModelCode.value = ''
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
    scheduleRecalcDetailScrollYPx()
    void nextTick(() => {
      bindDetailHostResizeObserver()
    })
  },
)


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
      trigger: 'change',
    },
    {
      validator: async (_rule, value) => {
        if (value === undefined || value === null || value === '') {
          return Promise.resolve()
        }
        const picked = dayjs(String(value))
        if (!picked.isValid() || picked.isBefore(dayjs().startOf('day'), 'day')) {
          return Promise.reject(pi.ph('quotationDate'))
        }
        return Promise.resolve()
      },
      trigger: 'change',
    },
  ],
  validFrom: [
    {
      required: true,
      message: pi.ph('validFrom'),
      trigger: 'change',
    },
    {
      validator: async () => {
        const from = formState.validFrom
        const to = formState.validTo
        if (from === undefined || from === null || from === '' || to === undefined || to === null || to === '') {
          return Promise.reject(pi.ph('validFrom'))
        }
        const start = dayjs(String(from))
        const end = dayjs(String(to))
        if (!start.isValid() || !end.isValid() || end.isBefore(start, 'day')) {
          return Promise.reject(pi.ph('validTo'))
        }
        return Promise.resolve()
      },
      trigger: 'change',
    },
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
function getValues(): Record<string, unknown> {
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
    delete payload.costingDate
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

/** 重置表单与子表行（弹窗取消/再次打开必须清 loading 并作废进行中请求） */
function resetFields() {
  beginFormSession()
  stopAllFormLoading()
  Object.keys(formState).forEach((k) => delete formState[k])
  if (props.formData && typeof props.formData === 'object') {
    Object.assign(formState, props.formData)
  }
  applyFormDefaults(formState)
  if (!props.formData?.salesQuotationHeaderId) {
    applyQuotationHeaderDateDefaults(formState)
    previewCreateNumberingCodes()
  }
  if (!props.formData?.salesQuotationHeaderId) {
    applyScopeDefaults(formState, true)
  }
  clearModelBomDetails()
  selectedModelCode.value = undefined
  appliedModelCode.value = ''
  salesQuotationProductTableRef.value?.resetRows?.()
  const loadedItems = (props.formData as { items?: Record<string, unknown>[] } | null)?.items
  childSalesQuotationProductRows.value = props.formData?.salesQuotationHeaderId
    ? singleSalesQuotationProductRow(loadedItems)
    : []
  syncModelFromProducts()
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

/* a-spin 须把半区高度传到 tabs，否则 table-wrap.clientHeight=0 / scroll.y 过大裁切分页 */
.quotation-form__detail :deep(.ant-spin-nested-loading),
.quotation-form__detail :deep(.ant-spin-container) {
  display: flex;
  flex: 1 1 auto;
  flex-direction: column;
  min-height: 0;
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

/* content-holder 用 flex:1，禁止与 nav 叠 height:100% 撑破半区 */
.quotation-form__detail :deep(.ant-tabs-content-holder) {
  flex: 1 1 auto;
  min-height: 0;
  overflow: hidden;
}

.quotation-form__detail :deep(.ant-tabs-content) {
  height: 100%;
}

.quotation-form__detail :deep(.ant-tabs-tabpane) {
  height: 100%;
  min-height: 0;
  overflow: hidden;
}
</style>
