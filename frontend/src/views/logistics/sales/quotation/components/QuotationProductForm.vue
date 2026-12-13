<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/sales/quotation/components -->
<!-- 文件名称：QuotationItemForm.vue -->
<!-- 功能描述：销售报价实体子表 salesQuotationProduct 独立 CRUD 弹窗表单；defineExpose validate/getValues/resetFields。由 generate-vue-master-detail-from-api.cjs 生成，风格与主表 *-form 一致 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form quotation-item-form flex flex-col min-h-0"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <a-tabs
      v-model:active-key="activeTab"
      class="quotation-item-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/4)'"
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
                :label="pi.label('lineNumber')"
                name="lineNumber"
              >
                <a-input-number
                  v-model:value="formState.lineNumber"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('modelCode')"
                name="modelCode"
              >
                <a-input
                  v-model:value="formState.modelCode"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialCode')"
                name="materialCode"
              >
                <TaktSelect
                  :key="materialPlantOptionKey"
                  v-model:value="formState.materialCode"
                  api-url="TaktMaterialPlants/options"
                  :api-params="materialPlantOptionParams"
                  :placeholder="pi.ph('materialCode')"
                  show-search
                  allow-clear
                  @change="handleMaterialChange"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialDescription')"
                name="materialDescription"
              >
                <a-input
                  v-model:value="formState.materialDescription"
                  :placeholder="pi.ph('materialDescription')"
                  show-count
                  :maxlength="40"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialSpecification')"
                name="materialSpecification"
              >
                <a-input
                  v-model:value="formState.materialSpecification"
                  :placeholder="pi.ph('materialSpecification')"
                  :maxlength="70"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('stdMinutes')"
                name="stdMinutes"
              >
                <a-input-number
                  v-model:value="formState.stdMinutes"
                  :placeholder="pi.ph('stdMinutes')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('stdShorts')"
                name="stdShorts"
              >
                <a-input-number
                  v-model:value="formState.stdShorts"
                  :placeholder="pi.ph('stdShorts')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('hsCode')"
                name="hsCode"
              >
                <a-input
                  v-model:value="formState.hsCode"
                  :placeholder="pi.ph('hsCode')"
                  :maxlength="20"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('salesUnit')"
                name="salesUnit"
              >
                <a-input
                  v-model:value="formState.salesUnit"
                  :placeholder="pi.ph('salesUnit')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('quotationQuantity')"
                name="quotationQuantity"
              >
                <a-input-number
                  v-model:value="formState.quotationQuantity"
                  :placeholder="pi.ph('quotationQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('salesPerUnit')"
                name="salesPerUnit"
              >
                <TaktSelect
                  v-model:value="formState.salesPerUnit"
                  dict-type="logistics_materials_price_unit_param"
                  :placeholder="pi.ph('salesPerUnit')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('quotationUnitPrice')"
                name="quotationUnitPrice"
              >
                <a-input-number
                  v-model:value="formState.quotationUnitPrice"
                  :placeholder="pi.ph('quotationUnitPrice')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('quotationUnitPriceMoving')" name="quotationUnitPriceMoving">
                <a-input-number v-model:value="formState.quotationUnitPriceMoving" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('quotationUnitPriceStandard')" name="quotationUnitPriceStandard">
                <a-input-number v-model:value="formState.quotationUnitPriceStandard" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('quotationUnitPricePurchase')" name="quotationUnitPricePurchase">
                <a-input-number v-model:value="formState.quotationUnitPricePurchase" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('packagingCost')"
                name="packagingCost"
              >
                <a-input-number
                  v-model:value="formState.packagingCost"
                  :placeholder="pi.ph('packagingCost')"
                  :min="0"
                  :precision="5"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('transportationCost')"
                name="transportationCost"
              >
                <a-input-number
                  v-model:value="formState.transportationCost"
                  :placeholder="pi.ph('transportationCost')"
                  :min="0"
                  :precision="5"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('customsCost')"
                name="customsCost"
              >
                <a-input-number
                  v-model:value="formState.customsCost"
                  :placeholder="pi.ph('customsCost')"
                  :min="0"
                  :precision="5"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('toolingCost')"
                name="toolingCost"
              >
                <a-input-number
                  v-model:value="formState.toolingCost"
                  :placeholder="pi.ph('toolingCost')"
                  :min="0"
                  :precision="5"
                  disabled
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('developmentCost')"
                name="developmentCost"
              >
                <a-input-number
                  v-model:value="formState.developmentCost"
                  :placeholder="pi.ph('developmentCost')"
                  :min="0"
                  :precision="5"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('managementCost')"
                name="managementCost"
              >
                <a-input-number
                  v-model:value="formState.managementCost"
                  :placeholder="pi.ph('managementCost')"
                  :min="0"
                  :precision="5"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('riskCost')"
                name="riskCost"
              >
                <a-input-number
                  v-model:value="formState.riskCost"
                  :placeholder="pi.ph('riskCost')"
                  :min="0"
                  :precision="5"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('discountRate')"
                name="discountRate"
              >
                <TaktSelect
                  v-model:value="formState.discountRate"
                  dict-type="logistics_sales_discount_rate_param"
                  :placeholder="pi.ph('discountRate')"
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
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-1"
        :tab="t('common.page.form.tabs.basicinfo') + ' (2/4)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('taxIncludedAmount')"
                name="taxIncludedAmount"
              >
                <a-input-number
                  v-model:value="formState.taxIncludedAmount"
                  disabled
                  :precision="5"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('untaxedAmount')"
                name="untaxedAmount"
              >
                <a-input-number
                  v-model:value="formState.untaxedAmount"
                  disabled
                  :precision="5"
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
                  disabled
                  :precision="5"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('quotationAmountMoving')" name="quotationAmountMoving">
                <a-input-number v-model:value="formState.quotationAmountMoving" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('quotationAmountStandard')" name="quotationAmountStandard">
                <a-input-number v-model:value="formState.quotationAmountStandard" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('quotationAmountPurchase')" name="quotationAmountPurchase">
                <a-input-number v-model:value="formState.quotationAmountPurchase" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('grossWeight')"
                name="grossWeight"
              >
                <a-input-number
                  v-model:value="formState.grossWeight"
                  :placeholder="pi.ph('grossWeight')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netWeight')"
                name="netWeight"
              >
                <a-input-number
                  v-model:value="formState.netWeight"
                  :placeholder="pi.ph('netWeight')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('weightUnit')"
                name="weightUnit"
              >
                <a-input
                  v-model:value="formState.weightUnit"
                  :placeholder="pi.ph('weightUnit')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('volume')"
                name="volume"
              >
                <a-input-number
                  v-model:value="formState.volume"
                  :placeholder="pi.ph('volume')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('volumeUnit')"
                name="volumeUnit"
              >
                <a-input
                  v-model:value="formState.volumeUnit"
                  :placeholder="pi.ph('volumeUnit')"
                  disabled
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-2"
        :tab="t('common.page.form.tabs.basicinfo') + ' (3/4)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('profitCenterCode')"
                name="profitCenterCode"
              >
                <a-input
                  v-model:value="formState.profitCenterCode"
                  :placeholder="pi.ph('profitCenterCode')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('isObsolete')"
                name="isObsolete"
              >
                <TaktSelect
                  v-model:value="formState.isObsolete"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('isObsolete')"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-cost"
        :tab="t('logistics.sales.quotation.page.tabCost')"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item :label="pi.label('materialCostMoving')" name="materialCostMoving">
                <a-input-number v-model:value="formState.materialCostMoving" :precision="5" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('materialCostStandard')" name="materialCostStandard">
                <a-input-number v-model:value="formState.materialCostStandard" :precision="5" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('materialCostPurchase')" name="materialCostPurchase">
                <a-input-number v-model:value="formState.materialCostPurchase" :precision="5" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('laborCost')" name="laborCost">
                <a-input-number v-model:value="formState.laborCost" :precision="5" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('manufacturingCost')" name="manufacturingCost">
                <a-input-number v-model:value="formState.manufacturingCost" :precision="5" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('unitCostMoving')" name="unitCostMoving">
                <a-input-number v-model:value="formState.unitCostMoving" :precision="5" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('unitCostStandard')" name="unitCostStandard">
                <a-input-number v-model:value="formState.unitCostStandard" :precision="5" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('unitCostPurchase')" name="unitCostPurchase">
                <a-input-number v-model:value="formState.unitCostPurchase" :precision="5" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('profitRate')" name="profitRate">
                <a-input-number v-model:value="formState.profitRate" :min="0" :precision="5" style="width: 100%" />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('profitAmountMoving')" name="profitAmountMoving">
                <a-input-number v-model:value="formState.profitAmountMoving" :precision="5" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('profitAmountStandard')" name="profitAmountStandard">
                <a-input-number v-model:value="formState.profitAmountStandard" :precision="5" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('profitAmountPurchase')" name="profitAmountPurchase">
                <a-input-number v-model:value="formState.profitAmountPurchase" :precision="5" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('suggestedUnitPriceMoving')" name="suggestedUnitPriceMoving">
                <a-input-number v-model:value="formState.suggestedUnitPriceMoving" :precision="5" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('suggestedUnitPriceStandard')" name="suggestedUnitPriceStandard">
                <a-input-number v-model:value="formState.suggestedUnitPriceStandard" :precision="5" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('suggestedUnitPricePurchase')" name="suggestedUnitPricePurchase">
                <a-input-number v-model:value="formState.suggestedUnitPricePurchase" :precision="5" style="width: 100%" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('costingDate')" name="costingDate">
                <a-date-picker
                  v-model:value="formState.costingDate"
                  :placeholder="pi.ph('costingDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('isPriceOverridden')" name="isPriceOverridden">
                <TaktSelect v-model:value="formState.isPriceOverridden" dict-type="sys_yes_no" :placeholder="pi.ph('isPriceOverridden')" disabled />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('taxCode')" name="taxCode">
                <TaktSelect v-model:value="formState.taxCode" dict-type="accounting_tax_code" :placeholder="pi.ph('taxCode')" disabled />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-3"
        :tab="t('common.page.form.tabs.basicinfo') + ' (4/4)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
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
            <a-col :span="12">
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
          </a-row>
        </div>
      </a-tab-pane>
    </a-tabs>
  </a-form>
</template>

<script setup lang="ts">
/**
 * Takt销售报价实体子表 salesQuotationProduct 维护表单 · 由 generate-vue-master-detail-from-api.cjs 生成
 * @module views/logistics/sales/quotation/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useSalesQuotationProductI18n } from '../composables/useQuotationProductI18n'

/** 实体字段 i18n */
const pi = useSalesQuotationProductI18n()

import type { SalesQuotationProductCreate } from '@/types/logistics/sales/quotationProduct.types'
import { calculateSalesQuotationRounding, previewSalesQuotationMaterialBreakdown } from '@/api/logistics/sales/quotationHeader.api'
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
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["plantCode","lineNumber","modelCode","materialCode","materialDescription","materialSpecification","hsCode","salesUnit","quotationQuantity","salesPerUnit","quotationUnitPrice","quotationUnitPriceMoving","quotationUnitPriceStandard","quotationUnitPricePurchase","stdMinutes","stdShorts","materialCostMoving","materialCostStandard","materialCostPurchase","laborCost","manufacturingCost","packagingCost","transportationCost","customsCost","toolingCost","developmentCost","managementCost","riskCost","unitCostMoving","unitCostStandard","unitCostPurchase","profitRate","profitAmountMoving","profitAmountStandard","profitAmountPurchase","suggestedUnitPriceMoving","suggestedUnitPriceStandard","suggestedUnitPricePurchase","costingDate","isPriceOverridden","discountRate","discountAmount","taxCode","taxIncludedAmount","untaxedAmount","taxAmount","quotationAmountMoving","quotationAmountStandard","quotationAmountPurchase","grossWeight","netWeight","weightUnit","volume","volumeUnit","profitCenterCode","isObsolete","tenantCode","companyCode","cultureCode"]

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<SalesQuotationProductCreate & { salesQuotationProductId?: string }> | null
  /** 父级提交 loading，禁用表单项 */
  loading?: boolean
  /** 主表选中行 Id（Create/Update 提交时写入外键） */
  masterId?: string
  /** 主表选中行快照（冗余 {主表}Code/Name、plantCode 等，供 Stamp 前前端回填） */
  masterRow?: Record<string, unknown> | null
}

const props = withDefaults(defineProps<Props>(), {
  formData: null,
  loading: false,
  masterId: '',
  masterRow: null,
})

/** a-form 实例 ref */
const formRef = ref()
/** 表单双向绑定模型 */
const formState = reactive<Record<string, unknown>>({})
/** 表单字段默认值（字典 IsDefault=1，来自 TaktDictLineSeedData） */
const FORM_FIELD_DEFAULTS: Record<string, string | number> = {
  salesUnit: 'PC',
  salesPerUnit: 0,
  discountRate: 0,
  packagingCost: 0,
  transportationCost: 0,
  customsCost: 0,
  toolingCost: 0,
  developmentCost: 0,
  managementCost: 0,
  riskCost: 0,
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
}

/** 金额计算序号，丢弃过期响应 */
let salesQuotationProductAmountSeq = 0

/**
 * 按主表税码计算本行折扣、未税、税费、含税和三套报价金额
 * @returns {Promise<void>}
 */
async function applySalesQuotationProductAmounts() {
  const taxCode = String(props.masterRow?.taxCode ?? '').trim()
  const salesQuotationHeaderId = String(props.masterId ?? '')
  if (!taxCode && !salesQuotationHeaderId) {
    return
  }
  const current = ++salesQuotationProductAmountSeq
  try {
    const result = await calculateSalesQuotationRounding({
      taxCode,
      salesQuotationHeaderId,
      discountAmount: Number(props.masterRow?.discountAmount ?? 0),
      lines: [{
        quotationQuantity: Number(formState.quotationQuantity ?? 0),
        salesPerUnit: Number(formState.salesPerUnit ?? 1000),
        quotationUnitPrice: Number(formState.quotationUnitPrice ?? 0),
        quotationUnitPriceMoving: Number(formState.quotationUnitPriceMoving ?? 0),
        quotationUnitPriceStandard: Number(formState.quotationUnitPriceStandard ?? 0),
        quotationUnitPricePurchase: Number(formState.quotationUnitPricePurchase ?? 0),
        discountRate: Number(formState.discountRate ?? 0),
        discountAmount: Number(formState.discountAmount ?? 0),
        isObsolete: Number(formState.isObsolete ?? 0),
      }],
    })
    if (current !== salesQuotationProductAmountSeq) {
      return
    }
    const line = result.lines[0]
    if (!line) {
      return
    }
    formState.taxCode = taxCode || formState.taxCode
    formState.discountAmount = line.discountAmount
    formState.untaxedAmount = line.untaxedAmount
    formState.taxAmount = line.taxAmount
    formState.taxIncludedAmount = line.taxIncludedAmount
    formState.quotationAmountMoving = line.quotationAmountMoving
    formState.quotationAmountStandard = line.quotationAmountStandard
    formState.quotationAmountPurchase = line.quotationAmountPurchase
  } catch {
    // 税码未配置时保留原值，保存时由后端提示
  }
}

watch(
  () => [
    formState.quotationQuantity,
    formState.salesPerUnit,
    formState.quotationUnitPrice,
    formState.quotationUnitPriceMoving,
    formState.quotationUnitPriceStandard,
    formState.quotationUnitPricePurchase,
    formState.discountRate,
    formState.discountAmount,
    formState.isObsolete,
    props.masterId,
    props.masterRow?.taxCode,
    props.masterRow?.discountAmount,
  ],
  () => {
    void applySalesQuotationProductAmounts()
  },
)

/**
 * 新增成品行：报价数量 1，核算日期为当天
 * @param target 成品行表单
 */
function applyProductLineDefaults(target: Record<string, unknown>): void {
  target.lineNumber = 10
  target.quotationQuantity = 1
  target.costingDate = formatLocalDate(new Date())
}

/** Pinia：字典缓存（TaktSelect dict-type 渲染前预热，避免选项空白） */
const dictLineStore = useDictLineStore()

/** 表单挂载时预加载全量字典 */
onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
})

/** 编辑态灌入 formData；新增态恢复默认值（须含 salesQuotationProductId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.salesQuotationProductId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])

      Object.assign(formState, next)
      formRef.value?.clearValidate()
    } else {
      Object.keys(formState).forEach((k) => delete formState[k])
      if (val && typeof val === 'object' && Object.keys(val).length > 0) {
        Object.assign(formState, val)
      }
      applyFormDefaults(formState)
      applyProductLineDefaults(formState)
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
    if (!props.formData?.salesQuotationProductId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  lineNumber: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('lineNumber'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('lineNumber'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  materialCode: [
    {
      required: true,
      message: pi.ph('materialCode'),
      trigger: 'change'
    }
  ],
  materialDescription: [
    {
      required: true,
      message: pi.ph('materialDescription'),
      trigger: 'change',
    },
  ],
  hsCode: [
    {
      required: true,
      message: pi.ph('hsCode'),
      trigger: 'blur'
    },
    {
      max: 20,
      message: pi.ph('hsCode'),
      trigger: 'blur'
    }
  ],
  salesUnit: [
    {
      required: true,
      message: pi.ph('salesUnit'),
      trigger: 'change'
    }
  ],
  quotationQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('quotationQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('quotationQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  salesPerUnit: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('salesPerUnit'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('salesPerUnit'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  quotationUnitPrice: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('quotationUnitPrice'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('quotationUnitPrice'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  discountRate: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('discountRate'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('discountRate'))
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
  taxIncludedAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('taxIncludedAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('taxIncludedAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  untaxedAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('untaxedAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('untaxedAmount'))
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
  isObsolete: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('isObsolete'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('isObsolete'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
/**
 * 物料编码变更时回填描述、规格、海关、单位、工时点数、重量体积和利润中心
 * @param value 物料编码
 * @param option TaktSelect 选项
 */
async function handleMaterialChange(
  value: string | number | (string | number)[] | undefined,
  option: { label?: string; dictLabel?: string; extLabel?: string } | { label?: string; dictLabel?: string; extLabel?: string }[] | null,
): Promise<void> {
  const opt = Array.isArray(option) ? option[0] : option
  const materialCode = String(value ?? formState.materialCode ?? '').trim()
  formState.materialDescription = materialOptionDescription(materialCode, opt)
  if (!materialCode) {
    formState.materialSpecification = ''
    formState.hsCode = ''
    formState.salesUnit = 'PC'
    formState.stdMinutes = 0
    formState.stdShorts = 0
    formState.grossWeight = 0
    formState.netWeight = 0
    formState.weightUnit = ''
    formState.volume = 0
    formState.volumeUnit = ''
    formState.profitCenterCode = ''
    return
  }
  const plantCode = resolveProductPlantCode()
  if (!plantCode) {
    return
  }
  const master = props.masterRow
  const breakdown = await previewSalesQuotationMaterialBreakdown({
    materialCode,
    plantCode,
    laborHourRate: Number(master?.laborHourRate ?? master?.LaborHourRate ?? 0) || 0,
    manufacturingHourRate: Number(master?.manufacturingHourRate ?? master?.ManufacturingHourRate ?? 0) || 0,
  })
  const description = String(breakdown?.materialDescription ?? '').trim()
  if (description) {
    formState.materialDescription = description
  }
  formState.materialSpecification = breakdown?.materialSpecification ?? ''
  formState.hsCode = breakdown?.hsCode ?? ''
  const salesUnit = String(breakdown?.salesUnit ?? '').trim()
  if (salesUnit) {
    formState.salesUnit = salesUnit
  }
  formState.stdMinutes = breakdown?.stdMinutes ?? 0
  formState.stdShorts = breakdown?.stdShorts ?? 0
  formState.grossWeight = breakdown?.grossWeight ?? 0
  formState.netWeight = breakdown?.netWeight ?? 0
  formState.weightUnit = breakdown?.weightUnit ?? ''
  formState.volume = breakdown?.volume ?? 0
  formState.volumeUnit = breakdown?.volumeUnit ?? ''
  formState.profitCenterCode = breakdown?.profitCenterCode ?? ''
}

/**
 * 报价行工厂：本行、主表、当前公司关联工厂
 * @returns 工厂代码
 */
function resolveProductPlantCode(): string {
  const master = props.masterRow
  return String(
    formState.plantCode
      || master?.plantCode
      || master?.PlantCode
      || tenantStore.currentCompanyRelatedPlant
      || '',
  ).trim()
}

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

/** 工厂物料选项参数（按报价工厂过滤） */
const materialPlantOptionParams = computed(() => {
  const plant = resolveProductPlantCode()
  return plant ? { plantCode: plant } : undefined
})

/** 工厂变化时重拉物料 */
const materialPlantOptionKey = computed(() => materialPlantOptionParams.value?.plantCode ?? '')

async function validate() {
  await formRef.value?.validate()
  return formState
}

/** 映射为 Create/Update DTO（含主表外键 salesQuotationHeaderId） */
function getValues(): Record<string, unknown> {
  const payload = { ...formState }
  if ('lineNumber' in payload) {
    const rawlineNumber = payload.lineNumber
    if (rawlineNumber === undefined || rawlineNumber === null || rawlineNumber === '') {
      delete payload.lineNumber
    } else {
      const numlineNumber = typeof rawlineNumber === 'number' ? rawlineNumber : Number(rawlineNumber)
      if (Number.isFinite(numlineNumber)) payload.lineNumber = numlineNumber
      else delete payload.lineNumber
    }
  }
  if ('quotationQuantity' in payload) {
    const rawquotationQuantity = payload.quotationQuantity
    if (rawquotationQuantity === undefined || rawquotationQuantity === null || rawquotationQuantity === '') {
      delete payload.quotationQuantity
    } else {
      const numquotationQuantity = typeof rawquotationQuantity === 'number' ? rawquotationQuantity : Number(rawquotationQuantity)
      if (Number.isFinite(numquotationQuantity)) payload.quotationQuantity = numquotationQuantity
      else delete payload.quotationQuantity
    }
  }
  if ('salesPerUnit' in payload) {
    const rawsalesPerUnit = payload.salesPerUnit
    if (rawsalesPerUnit === undefined || rawsalesPerUnit === null || rawsalesPerUnit === '') {
      delete payload.salesPerUnit
    } else {
      const numsalesPerUnit = typeof rawsalesPerUnit === 'number' ? rawsalesPerUnit : Number(rawsalesPerUnit)
      if (Number.isFinite(numsalesPerUnit)) payload.salesPerUnit = numsalesPerUnit
      else delete payload.salesPerUnit
    }
  }
  if ('quotationUnitPrice' in payload) {
    const rawquotationUnitPrice = payload.quotationUnitPrice
    if (rawquotationUnitPrice === undefined || rawquotationUnitPrice === null || rawquotationUnitPrice === '') {
      delete payload.quotationUnitPrice
    } else {
      const numquotationUnitPrice = typeof rawquotationUnitPrice === 'number' ? rawquotationUnitPrice : Number(rawquotationUnitPrice)
      if (Number.isFinite(numquotationUnitPrice)) payload.quotationUnitPrice = numquotationUnitPrice
      else delete payload.quotationUnitPrice
    }
  }
  if ('discountRate' in payload) {
    const rawdiscountRate = payload.discountRate
    if (rawdiscountRate === undefined || rawdiscountRate === null || rawdiscountRate === '') {
      delete payload.discountRate
    } else {
      const numdiscountRate = typeof rawdiscountRate === 'number' ? rawdiscountRate : Number(rawdiscountRate)
      if (Number.isFinite(numdiscountRate)) payload.discountRate = numdiscountRate
      else delete payload.discountRate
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
  if ('taxIncludedAmount' in payload) {
    const rawtaxIncludedAmount = payload.taxIncludedAmount
    if (rawtaxIncludedAmount === undefined || rawtaxIncludedAmount === null || rawtaxIncludedAmount === '') {
      delete payload.taxIncludedAmount
    } else {
      const numtaxIncludedAmount = typeof rawtaxIncludedAmount === 'number' ? rawtaxIncludedAmount : Number(rawtaxIncludedAmount)
      if (Number.isFinite(numtaxIncludedAmount)) payload.taxIncludedAmount = numtaxIncludedAmount
      else delete payload.taxIncludedAmount
    }
  }
  if ('untaxedAmount' in payload) {
    const rawuntaxedAmount = payload.untaxedAmount
    if (rawuntaxedAmount === undefined || rawuntaxedAmount === null || rawuntaxedAmount === '') {
      delete payload.untaxedAmount
    } else {
      const numuntaxedAmount = typeof rawuntaxedAmount === 'number' ? rawuntaxedAmount : Number(rawuntaxedAmount)
      if (Number.isFinite(numuntaxedAmount)) payload.untaxedAmount = numuntaxedAmount
      else delete payload.untaxedAmount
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
  for (const amountKey of ['quotationAmountMoving', 'quotationAmountStandard', 'quotationAmountPurchase'] as const) {
    if (!(amountKey in payload)) continue
    const rawAmount = payload[amountKey]
    if (rawAmount === undefined || rawAmount === null || rawAmount === '') {
      delete payload[amountKey]
    } else {
      const numAmount = typeof rawAmount === 'number' ? rawAmount : Number(rawAmount)
      if (Number.isFinite(numAmount)) payload[amountKey] = numAmount
      else delete payload[amountKey]
    }
  }
  if ('grossWeight' in payload) {
    const rawgrossWeight = payload.grossWeight
    if (rawgrossWeight === undefined || rawgrossWeight === null || rawgrossWeight === '') {
      delete payload.grossWeight
    } else {
      const numgrossWeight = typeof rawgrossWeight === 'number' ? rawgrossWeight : Number(rawgrossWeight)
      if (Number.isFinite(numgrossWeight)) payload.grossWeight = numgrossWeight
      else delete payload.grossWeight
    }
  }
  if ('netWeight' in payload) {
    const rawnetWeight = payload.netWeight
    if (rawnetWeight === undefined || rawnetWeight === null || rawnetWeight === '') {
      delete payload.netWeight
    } else {
      const numnetWeight = typeof rawnetWeight === 'number' ? rawnetWeight : Number(rawnetWeight)
      if (Number.isFinite(numnetWeight)) payload.netWeight = numnetWeight
      else delete payload.netWeight
    }
  }
  if ('volume' in payload) {
    const rawvolume = payload.volume
    if (rawvolume === undefined || rawvolume === null || rawvolume === '') {
      delete payload.volume
    } else {
      const numvolume = typeof rawvolume === 'number' ? rawvolume : Number(rawvolume)
      if (Number.isFinite(numvolume)) payload.volume = numvolume
      else delete payload.volume
    }
  }
  if ('isObsolete' in payload) {
    const rawisObsolete = payload.isObsolete
    if (rawisObsolete === undefined || rawisObsolete === null || rawisObsolete === '') {
      delete payload.isObsolete
    } else {
      const numisObsolete = typeof rawisObsolete === 'number' ? rawisObsolete : Number(rawisObsolete)
      if (Number.isFinite(numisObsolete)) payload.isObsolete = numisObsolete
      else delete payload.isObsolete
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.salesQuotationProductId) {
    payload.salesQuotationProductId = props.formData.salesQuotationProductId
    delete payload.numberingRuleCode
  }
  payload.salesQuotationHeaderId = props.masterId
  // 主表冗余码/名：左侧选中行回填（后端 Stamp 仍按主表 FK 兜底；不限人事）
  const masterRow = props.masterRow as Record<string, unknown> | null | undefined
  if (masterRow) {
    const masterCode = masterRow.salesQuotationCode ?? masterRow.SalesQuotationCode
    if (masterCode != null && masterCode !== '' && !payload.salesQuotationCode) {
      payload.salesQuotationCode = masterCode
    }
    const masterPlant = masterRow.plantCode ?? masterRow.PlantCode
    if (masterPlant != null && masterPlant !== '' && !payload.plantCode) {
      payload.plantCode = masterPlant
    }
    const masterCulture = masterRow.cultureCode ?? masterRow.CultureCode
    if (masterCulture != null && masterCulture !== '' && !payload.cultureCode) {
      payload.cultureCode = masterCulture
    }
  }
  return payload
}

/** 重置表单（弹窗未 destroy 时父级 nextTick 也会调用） */
function resetFields() {
  Object.keys(formState).forEach((k) => delete formState[k])
  if (props.formData && typeof props.formData === 'object') {
    Object.assign(formState, props.formData)
  }
  applyFormDefaults(formState)
  if (!props.formData?.salesQuotationProductId) {
    applyProductLineDefaults(formState)
  }
  if (!props.formData?.salesQuotationProductId) {
    applyScopeDefaults(formState, true)
  }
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
