<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/payable-voucher/components -->
<!-- 文件名称：PayableVoucherHeaderForm.vue -->
<!-- 功能描述：应付凭证主表维护弹窗内嵌表单（上主下从各占约 1/2 级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form payable-voucher-form flex h-full min-h-0 flex-col overflow-hidden"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <!-- 上：主表（弹窗视口约 1/2） -->
    <div class="payable-voucher-form__master min-h-0 flex-1 overflow-hidden">
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="payable-voucher-form-tabs"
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
                  :api-params="{ documentType: '应付凭证' }"
                  :placeholder="t('common.page.form.placeholder.selectonly')"
                  :disabled="!!formData?.payableVoucherHeaderId || loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('payableVoucherCode')"
                name="payableVoucherCode"
              >
                <a-input
                  v-model:value="formState.payableVoucherCode"
                  :placeholder="t('common.page.form.numberingCodePreview')"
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
                  :placeholder="pi.ph('lineNumber')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('supplierCode')"
                name="supplierCode"
              >
                <TaktSelect
                  v-model:value="formState.supplierCode"
                  api-url="TaktSuppliers/options"
                  :placeholder="pi.ph('supplierCode')"
                  :disabled="!!formData?.payableVoucherHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('referenceCode')"
                name="referenceCode"
              >
                <a-input
                  v-model:value="formState.referenceCode"
                  :placeholder="pi.ph('referenceCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.payableVoucherHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('payableVoucherType')"
                name="payableVoucherType"
              >
                <TaktSelect
                  v-model:value="formState.payableVoucherType"
                  dict-type="logistics_accounting_document_type"
                  :placeholder="pi.ph('payableVoucherType')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('controllingAreaCode')"
                name="controllingAreaCode"
              >
                <TaktSelect
                  v-model:value="formState.controllingAreaCode"
                  api-url="TaktCompanies/options"
                  :placeholder="pi.ph('controllingAreaCode')"
                  :disabled="!!formData?.payableVoucherHeaderId"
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
                  :disabled="!!formData?.payableVoucherHeaderId"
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
                :label="pi.label('documentDate')"
                name="documentDate"
              >
                <a-date-picker
                  v-model:value="formState.documentDate"
                  :placeholder="pi.ph('documentDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('postingDate')"
                name="postingDate"
              >
                <a-date-picker
                  v-model:value="formState.postingDate"
                  :placeholder="pi.ph('postingDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('debitCreditIndicator')"
                name="debitCreditIndicator"
              >
                <TaktSelect
                  v-model:value="formState.debitCreditIndicator"
                  dict-type="logistics_accounting_debit_credit"
                  :placeholder="pi.ph('debitCreditIndicator')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('amount')"
                name="amount"
              >
                <a-input-number
                  v-model:value="formState.amount"
                  :placeholder="pi.ph('amount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('baseCurrencyCode')"
                name="baseCurrencyCode"
              >
                <TaktSelect
                  v-model:value="formState.baseCurrencyCode"
                  dict-type="accounting_financial_currency_code"
                  :placeholder="pi.ph('baseCurrencyCode')"
                  :disabled="!!formData?.payableVoucherHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('voucherAmount')"
                name="voucherAmount"
              >
                <a-input-number
                  v-model:value="formState.voucherAmount"
                  :placeholder="pi.ph('voucherAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('voucherCurrencyCode')"
                name="voucherCurrencyCode"
              >
                <TaktSelect
                  v-model:value="formState.voucherCurrencyCode"
                  dict-type="accounting_financial_currency_code"
                  :placeholder="pi.ph('voucherCurrencyCode')"
                  :disabled="!!formData?.payableVoucherHeaderId"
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
                  :disabled="!!formData?.payableVoucherHeaderId"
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
            <a-col :span="12">
              <a-form-item
                :label="pi.label('headerText')"
                name="headerText"
              >
                <a-input
                  v-model:value="formState.headerText"
                  :placeholder="pi.ph('headerText')"
                  show-count
                  :maxlength="200"
                  allow-clear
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
            <a-col :span="24">
              <a-form-item
                :label="pi.label('accountTitleCode')"
                name="accountTitleCode"
              >
                <TaktSelect
                  v-model:value="formState.accountTitleCode"
                  api-url="TaktAccountTitles/options"
                  :placeholder="pi.ph('accountTitleCode')"
                  :disabled="!!formData?.payableVoucherHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('accountTitleName')"
                name="accountTitleName"
              >
                <a-input
                  v-model:value="formState.accountTitleName"
                  :placeholder="pi.ph('accountTitleName')"
                  show-count
                  :maxlength="200"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('generalLedgerAmount')"
                name="generalLedgerAmount"
              >
                <a-input-number
                  v-model:value="formState.generalLedgerAmount"
                  :placeholder="pi.ph('generalLedgerAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('generalLedgerCurrencyCode')"
                name="generalLedgerCurrencyCode"
              >
                <TaktSelect
                  v-model:value="formState.generalLedgerCurrencyCode"
                  dict-type="accounting_financial_currency_code"
                  :placeholder="pi.ph('generalLedgerCurrencyCode')"
                  :disabled="!!formData?.payableVoucherHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('paymentTerms')"
                name="paymentTerms"
              >
                <TaktSelect
                  v-model:value="formState.paymentTerms"
                  dict-type="accounting_payment_terms"
                  :placeholder="pi.ph('paymentTerms')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('paymentMethod')"
                name="paymentMethod"
              >
                <TaktSelect
                  v-model:value="formState.paymentMethod"
                  dict-type="accounting_payment_method"
                  :placeholder="pi.ph('paymentMethod')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('isVoucherArchived')"
                name="isVoucherArchived"
              >
                <TaktSelect
                  v-model:value="formState.isVoucherArchived"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('isVoucherArchived')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('isReversePosting')"
                name="isReversePosting"
              >
                <TaktSelect
                  v-model:value="formState.isReversePosting"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('isReversePosting')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('assignment')"
                name="assignment"
              >
                <a-input
                  v-model:value="formState.assignment"
                  :placeholder="pi.ph('assignment')"
                  show-count
                  :maxlength="40"
                  allow-clear
                />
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
    </div>
    <!-- 下：子表（弹窗视口约 1/2） -->
    <div
      ref="detailHostRef"
      class="payable-voucher-form__detail flex min-h-0 flex-1 flex-col overflow-hidden"
    >
    <TaktEditableTable
      ref="payableVoucherLineTableRef"
      v-model="childPayableVoucherLineRows"
      :columns="payableVoucherLineFormColumns"
      :title="payableVoucherLinePi.self()"
      :add-button-entity="payableVoucherLinePi.self()"
      id-field="payableVoucherLineId"
      :default-row="createDefaultPayableVoucherLineRow"
      :disabled="loading"
      :enable-vertical-scroll="true"
      :virtual="false"
      :scroll="{ y: detailScrollYPx }"
      section-border
      class="w-full min-h-0 min-w-0 flex-1"
    >
      <template #cell-supplierCode="{ record }">
        <TaktSelect
          v-model:value="record.supplierCode"
          api-url="TaktSuppliers/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="payableVoucherLinePi.queryPh('supplierCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-payableVoucherType="{ record }">
        <TaktSelect
          v-model:value="record.payableVoucherType"
          dict-type="logistics_accounting_document_type"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="payableVoucherLinePi.ph('payableVoucherType')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-debitCreditIndicator="{ record }">
        <TaktSelect
          v-model:value="record.debitCreditIndicator"
          dict-type="logistics_accounting_debit_credit"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="payableVoucherLinePi.ph('debitCreditIndicator')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-baseCurrencyCode="{ record }">
        <TaktSelect
          v-model:value="record.baseCurrencyCode"
          dict-type="accounting_financial_currency_code"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="payableVoucherLinePi.ph('baseCurrencyCode')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-voucherCurrencyCode="{ record }">
        <TaktSelect
          v-model:value="record.voucherCurrencyCode"
          dict-type="accounting_financial_currency_code"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="payableVoucherLinePi.ph('voucherCurrencyCode')"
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
          :placeholder="payableVoucherLinePi.queryPh('taxCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-accountTitleCode="{ record }">
        <TaktSelect
          v-model:value="record.accountTitleCode"
          api-url="TaktAccountTitles/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="payableVoucherLinePi.queryPh('accountTitleCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-generalLedgerCurrencyCode="{ record }">
        <TaktSelect
          v-model:value="record.generalLedgerCurrencyCode"
          dict-type="accounting_financial_currency_code"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="payableVoucherLinePi.ph('generalLedgerCurrencyCode')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-paymentTerms="{ record }">
        <TaktSelect
          v-model:value="record.paymentTerms"
          dict-type="accounting_payment_terms"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="payableVoucherLinePi.ph('paymentTerms')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-paymentMethod="{ record }">
        <TaktSelect
          v-model:value="record.paymentMethod"
          dict-type="accounting_payment_method"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="payableVoucherLinePi.ph('paymentMethod')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-isVoucherArchived="{ record }">
        <TaktSelect
          v-model:value="record.isVoucherArchived"
          dict-type="sys_yes_no"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="payableVoucherLinePi.ph('isVoucherArchived')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-costCenterCode="{ record }">
        <TaktSelect
          v-model:value="record.costCenterCode"
          api-url="TaktCostCenters/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="payableVoucherLinePi.queryPh('costCenterCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-profitCenterCode="{ record }">
        <TaktSelect
          v-model:value="record.profitCenterCode"
          api-url="TaktProfitCenters/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="payableVoucherLinePi.queryPh('profitCenterCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-isReversePosting="{ record }">
        <TaktSelect
          v-model:value="record.isReversePosting"
          dict-type="sys_yes_no"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="payableVoucherLinePi.ph('isReversePosting')"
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
          :placeholder="payableVoucherLinePi.ph('isObsolete')"
          :disabled="loading"
          allow-clear
        />
      </template>
    </TaktEditableTable>
    </div>
  </a-form>
</template>

<script setup lang="ts">
/**
 * 应付凭证主表维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/accounting/financial/payable-voucher/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { usePayableVoucherHeaderI18n } from '../composables/usePayableVoucherI18n'

/** 实体字段 i18n */
const pi = usePayableVoucherHeaderI18n()

import type { PayableVoucherHeaderCreate } from '@/types/accounting/financial/payableVoucherHeader.types'
import { RiQuestionLine } from '@remixicon/vue'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { useTaktFormNumbering } from '@/composables/useTaktFormNumbering'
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
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["tenantCode","companyCode","cultureCode","plantCode","numberingRuleCode","payableVoucherCode","lineNumber","supplierCode","referenceCode","payableVoucherType","controllingAreaCode","periodCode","documentDate","postingDate","debitCreditIndicator","amount","baseCurrencyCode","voucherAmount","voucherCurrencyCode","taxCode","taxAmount","headerText","accountTitleCode","accountTitleName","generalLedgerAmount","generalLedgerCurrencyCode","paymentTerms","paymentMethod","isVoucherArchived","isReversePosting","assignment","extField","remark"]


import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { resolveNextDetailLineNumber } from '@/utils/taktSequence'
import { usePayableVoucherLineI18n } from '../composables/usePayableVoucherLineI18n'

const payableVoucherLinePi = usePayableVoucherLineI18n()

/** 弹窗/表格内 TaktSelect 下拉挂载容器（避免 overflow 裁剪与表头列错位） */
function getSelectPopupContainer(triggerNode?: HTMLElement): HTMLElement {
  return triggerNode?.ownerDocument?.body ?? document.body
}

const childPayableVoucherLineRows = ref<Record<string, unknown>[]>([])
const payableVoucherLineTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 是否已持久化的子表行 */
function isPersistedPayableVoucherLineRow(row: Record<string, unknown>): boolean {
  const id = row.payableVoucherLineId
  if (id == null || id === '') {
    return false
  }
  return String(id) !== '0'
}

/** 分配下一可用子表行号（含作废行，仅据当前表格行递增） */
function allocateNextPayableVoucherLineLineNumber(): number {
  const rows = payableVoucherLineTableRef.value?.getRows?.() ?? childPayableVoucherLineRows.value
  return resolveNextDetailLineNumber(0, rows)
}

/** 子表 payableVoucherLine 可编辑列 */
const payableVoucherLineFormColumns = computed<TaktEditableTableColumn[]>(() => [
  {
    key: 'payableVoucherCode',
    title: payableVoucherLinePi.label('payableVoucherCode'),
    editor: 'input',
    width: 140,
  },
  {
    key: 'lineNumber',
    title: payableVoucherLinePi.label('lineNumber'),
    width: 140,
  },
  {
    key: 'supplierCode',
    title: payableVoucherLinePi.label('supplierCode'),
    width: 140,
  },
  {
    key: 'clearingDate',
    title: payableVoucherLinePi.label('clearingDate'),
    editor: 'datePicker',
    valueFormat: 'YYYY-MM-DD',
    width: 140,
  },
  {
    key: 'clearingVoucherCode',
    title: payableVoucherLinePi.label('clearingVoucherCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: payableVoucherLinePi.ph('clearingVoucherCode'),
  },
  {
    key: 'assignment',
    title: payableVoucherLinePi.label('assignment'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: payableVoucherLinePi.ph('assignment'),
  },
  {
    key: 'referenceCode',
    title: payableVoucherLinePi.label('referenceCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: payableVoucherLinePi.ph('referenceCode'),
  },
  {
    key: 'payableVoucherType',
    title: payableVoucherLinePi.label('payableVoucherType'),
    width: 140,
  },
  {
    key: 'debitCreditIndicator',
    title: payableVoucherLinePi.label('debitCreditIndicator'),
    width: 140,
  },
  {
    key: 'amount',
    title: payableVoucherLinePi.label('amount'),
    width: 140,
  },
  {
    key: 'baseCurrencyCode',
    title: payableVoucherLinePi.label('baseCurrencyCode'),
    width: 140,
  },
  {
    key: 'voucherAmount',
    title: payableVoucherLinePi.label('voucherAmount'),
    width: 140,
  },
  {
    key: 'voucherCurrencyCode',
    title: payableVoucherLinePi.label('voucherCurrencyCode'),
    width: 140,
  },
  {
    key: 'taxCode',
    title: payableVoucherLinePi.label('taxCode'),
    width: 140,
  },
  {
    key: 'taxAmount',
    title: payableVoucherLinePi.label('taxAmount'),
    width: 140,
  },
  {
    key: 'lineText',
    title: payableVoucherLinePi.label('lineText'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: payableVoucherLinePi.ph('lineText'),
  },
  {
    key: 'accountTitleCode',
    title: payableVoucherLinePi.label('accountTitleCode'),
    width: 140,
  },
  {
    key: 'generalLedgerAmount',
    title: payableVoucherLinePi.label('generalLedgerAmount'),
    width: 140,
  },
  {
    key: 'generalLedgerCurrencyCode',
    title: payableVoucherLinePi.label('generalLedgerCurrencyCode'),
    width: 140,
  },
  {
    key: 'paymentTerms',
    title: payableVoucherLinePi.label('paymentTerms'),
    width: 140,
  },
  {
    key: 'paymentMethod',
    title: payableVoucherLinePi.label('paymentMethod'),
    width: 140,
  },
  {
    key: 'invoiceReferenceCode',
    title: payableVoucherLinePi.label('invoiceReferenceCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: payableVoucherLinePi.ph('invoiceReferenceCode'),
  },
  {
    key: 'invoiceReferenceLineNumber',
    title: payableVoucherLinePi.label('invoiceReferenceLineNumber'),
    width: 140,
  },
  {
    key: 'isVoucherArchived',
    title: payableVoucherLinePi.label('isVoucherArchived'),
    width: 140,
  },
  {
    key: 'costCenterCode',
    title: payableVoucherLinePi.label('costCenterCode'),
    width: 140,
  },
  {
    key: 'profitCenterCode',
    title: payableVoucherLinePi.label('profitCenterCode'),
    width: 140,
  },
  {
    key: 'isReversePosting',
    title: payableVoucherLinePi.label('isReversePosting'),
    width: 140,
  },
  {
    key: 'isObsolete',
    title: payableVoucherLinePi.label('isObsolete'),
    width: 140,
  },
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<PayableVoucherHeaderCreate & { payableVoucherHeaderId?: string }> | null | undefined) {
  const rows_payableVoucherLine = readUnknownRecordList(copyUnknownRecord(val).payableVoucherLines)
  childPayableVoucherLineRows.value = rows_payableVoucherLine
}

function createDefaultPayableVoucherLineRow(): Record<string, unknown> {
  return {
    payableVoucherCode: '',
    lineNumber: allocateNextPayableVoucherLineLineNumber(),
    supplierCode: '',
    clearingDate: '',
    clearingVoucherCode: '',
    assignment: '',
    referenceCode: '',
    payableVoucherType: '',
    debitCreditIndicator: '',
    amount: 0,
    baseCurrencyCode: '',
    voucherAmount: 0,
    voucherCurrencyCode: '',
    taxCode: '',
    taxAmount: 0,
    lineText: '',
    accountTitleCode: '',
    generalLedgerAmount: 0,
    generalLedgerCurrencyCode: '',
    paymentTerms: '',
    paymentMethod: '',
    invoiceReferenceCode: '',
    invoiceReferenceLineNumber: 0,
    isVoucherArchived: 0,
    costCenterCode: '',
    profitCenterCode: '',
    isReversePosting: 0,
    isObsolete: 0,
  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.payableVoucherHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    payableVoucherLines: payableVoucherLineTableRef.value?.getRows?.() ?? childPayableVoucherLineRows.value.map((row) => {
      const normalized = {
        ...row,
        tenantCode: tenantStore.tenantCode,
        companyCode: tenantStore.companyCode,
        cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
        plantCode: String(formState.plantCode ?? '').trim() || tenantStore.currentCompanyRelatedPlant || userStore.userInfo?.relatedPlant || '',
        // 新增态外键须为 0；空串会导致 long 绑定 ModelState 400
        payableVoucherHeaderId: isUpdate ? masterId : 0,
      }
      if (isUpdate && isPersistedPayableVoucherLineRow(row)) {
        normalized.payableVoucherLineId = row.payableVoucherLineId
      } else {
        delete normalized.payableVoucherLineId
      }
      return normalized
    }),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<PayableVoucherHeaderCreate & { payableVoucherHeaderId?: string }> | null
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

import {
  TAKT_TABLE_HEADER_FALLBACK_PX,
  TAKT_TABLE_SCROLL_Y_MIN,
  TAKT_TABLE_SUMMARY_ROW_HEIGHT_PX,
} from '@/utils/tableScroll'

/** 子表半区宿主（弹窗视口约 1/2） */
const detailHostRef = ref<HTMLElement | null>(null)
/** 子表 scroll.y（半区内扣除标题/表头/汇总） */
const detailScrollYPx = ref(TAKT_TABLE_SCROLL_Y_MIN)
let detailHostResizeObserver: ResizeObserver | null = null

/**
 * 按子表半区实测 scroll.y
 */
function recalcDetailScrollYPx(): void {
  const host = detailHostRef.value
  if (host == null || host.clientHeight <= 0) {
    return
  }
  const tableRoot = host.querySelector('.takt-editable-table') as HTMLElement | null
  const toolbar = tableRoot?.querySelector(':scope > .mb-2') as HTMLElement | null
  const toolbarH = toolbar?.offsetHeight ?? 0
  const sectionPad = 12
  const next = Math.floor(
    host.clientHeight
      - toolbarH
      - sectionPad
      - TAKT_TABLE_HEADER_FALLBACK_PX
      - TAKT_TABLE_SUMMARY_ROW_HEIGHT_PX,
  )
  detailScrollYPx.value = Math.max(TAKT_TABLE_SCROLL_Y_MIN, next)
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

/** 表单字段默认值（字典 IsDefault=1，来自 TaktDictLineSeedData） */
const FORM_FIELD_DEFAULTS: Record<string, string | number> = {
  debitCreditIndicator: "S",
  baseCurrencyCode: "CNY",
  voucherCurrencyCode: "CNY",
  generalLedgerCurrencyCode: "CNY",
  paymentTerms: "PREPAYSHIP",
  paymentMethod: "H"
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


/** 是否编辑态（编码规则取号仅新增） */
const isEditMode = computed(() => !!props.formData?.payableVoucherHeaderId)

useTaktFormNumbering({
  formState,
  isEdit: isEditMode,
  businessCodeField: 'payableVoucherCode',
})

/** 编辑态灌入 formData；新增态恢复默认值（须含 payableVoucherHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.payableVoucherHeaderId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])
    delete next.payableVoucherLines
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
      applyScopeDefaults(formState, true)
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


/** 公司/租户切换时，新增态表单同步隔离字段 */
watch(
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture, tenantStore.currentCompanyRelatedPlant] as const,
  () => {
    if (!props.formData?.payableVoucherHeaderId) {
      applyScopeDefaults(formState, true)
    }
  },
)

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
  payableVoucherCode: [{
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
  payableVoucherType: [
    {
      required: true,
      message: pi.ph('payableVoucherType'),
      trigger: 'change'
    }
  ],
  periodCode: [
    {
      required: true,
      message: pi.ph('periodCode'),
      trigger: 'blur'
    }
  ],
  documentDate: [
    {
      required: true,
      message: pi.ph('documentDate'),
      trigger: 'change'
    }
  ],
  postingDate: [
    {
      required: true,
      message: pi.ph('postingDate'),
      trigger: 'change'
    }
  ],
  amount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('amount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('amount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  baseCurrencyCode: [
    {
      required: true,
      message: pi.ph('baseCurrencyCode'),
      trigger: 'change'
    }
  ],
  voucherAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('voucherAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('voucherAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  voucherCurrencyCode: [
    {
      required: true,
      message: pi.ph('voucherCurrencyCode'),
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
  generalLedgerAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('generalLedgerAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('generalLedgerAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  generalLedgerCurrencyCode: [
    {
      required: true,
      message: pi.ph('generalLedgerCurrencyCode'),
      trigger: 'change'
    }
  ],
  isVoucherArchived: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('isVoucherArchived'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('isVoucherArchived'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  isReversePosting: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('isReversePosting'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('isReversePosting'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  await payableVoucherLineTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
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
  if ('amount' in payload) {
    const rawamount = payload.amount
    if (rawamount === undefined || rawamount === null || rawamount === '') {
      delete payload.amount
    } else {
      const numamount = typeof rawamount === 'number' ? rawamount : Number(rawamount)
      if (Number.isFinite(numamount)) payload.amount = numamount
      else delete payload.amount
    }
  }
  if ('voucherAmount' in payload) {
    const rawvoucherAmount = payload.voucherAmount
    if (rawvoucherAmount === undefined || rawvoucherAmount === null || rawvoucherAmount === '') {
      delete payload.voucherAmount
    } else {
      const numvoucherAmount = typeof rawvoucherAmount === 'number' ? rawvoucherAmount : Number(rawvoucherAmount)
      if (Number.isFinite(numvoucherAmount)) payload.voucherAmount = numvoucherAmount
      else delete payload.voucherAmount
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
  if ('generalLedgerAmount' in payload) {
    const rawgeneralLedgerAmount = payload.generalLedgerAmount
    if (rawgeneralLedgerAmount === undefined || rawgeneralLedgerAmount === null || rawgeneralLedgerAmount === '') {
      delete payload.generalLedgerAmount
    } else {
      const numgeneralLedgerAmount = typeof rawgeneralLedgerAmount === 'number' ? rawgeneralLedgerAmount : Number(rawgeneralLedgerAmount)
      if (Number.isFinite(numgeneralLedgerAmount)) payload.generalLedgerAmount = numgeneralLedgerAmount
      else delete payload.generalLedgerAmount
    }
  }
  if ('isVoucherArchived' in payload) {
    const rawisVoucherArchived = payload.isVoucherArchived
    if (rawisVoucherArchived === undefined || rawisVoucherArchived === null || rawisVoucherArchived === '') {
      delete payload.isVoucherArchived
    } else {
      const numisVoucherArchived = typeof rawisVoucherArchived === 'number' ? rawisVoucherArchived : Number(rawisVoucherArchived)
      if (Number.isFinite(numisVoucherArchived)) payload.isVoucherArchived = numisVoucherArchived
      else delete payload.isVoucherArchived
    }
  }
  if ('isReversePosting' in payload) {
    const rawisReversePosting = payload.isReversePosting
    if (rawisReversePosting === undefined || rawisReversePosting === null || rawisReversePosting === '') {
      delete payload.isReversePosting
    } else {
      const numisReversePosting = typeof rawisReversePosting === 'number' ? rawisReversePosting : Number(rawisReversePosting)
      if (Number.isFinite(numisReversePosting)) payload.isReversePosting = numisReversePosting
      else delete payload.isReversePosting
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.payableVoucherHeaderId) {
    payload.payableVoucherHeaderId = props.formData.payableVoucherHeaderId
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
  applyScopeDefaults(formState, !props.formData?.payableVoucherHeaderId)
  childPayableVoucherLineRows.value = []
  payableVoucherLineTableRef.value?.resetRows?.()
  activeTab.value = 'tab-0'
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

<style scoped lang="css">
/* 上主下从各占弹窗 body 约 1/2；主表区内部滚动，子表用 scroll.y */
.payable-voucher-form__master {
  display: flex;
  flex-direction: column;
  min-height: 0;
}

/* 无 Tabs 时主表半区直接滚动 */
.payable-voucher-form__master > div {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.payable-voucher-form__master :deep(.payable-voucher-form-tabs.ant-tabs) {
  display: flex;
  flex: 1 1 auto;
  flex-direction: column;
  min-height: 0;
  height: 100%;
}

.payable-voucher-form__master :deep(.ant-tabs-nav) {
  flex-shrink: 0;
  margin-bottom: 8px;
}

.payable-voucher-form__master :deep(.ant-tabs-content-holder) {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.payable-voucher-form__master :deep(.ant-tabs-content),
.payable-voucher-form__master :deep(.ant-tabs-tabpane) {
  height: 100%;
}
</style>
