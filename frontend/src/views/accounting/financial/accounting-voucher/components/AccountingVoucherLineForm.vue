<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/accounting-voucher/components -->
<!-- 文件名称：AccountingVoucherLineForm.vue -->
<!-- 功能描述：会计凭证主表子表 accountingVoucherLine 独立 CRUD 弹窗表单；defineExpose validate/getValues/resetFields。由 generate-vue-header-line-from-api.cjs 生成，风格与主表 *Form 一致 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form voucher-line-form flex flex-col min-h-0"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="voucher-line-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/5)'"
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
                :label="pi.label('accountingVoucherCode')"
                name="accountingVoucherCode"
              >
                <a-input
                  v-model:value="formState.accountingVoucherCode"
                  :placeholder="pi.ph('accountingVoucherCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.accountingVoucherLineId"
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
                :label="pi.label('clearingDate')"
                name="clearingDate"
              >
                <a-date-picker
                  v-model:value="formState.clearingDate"
                  :placeholder="pi.ph('clearingDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('clearingEntryDate')"
                name="clearingEntryDate"
              >
                <a-date-picker
                  v-model:value="formState.clearingEntryDate"
                  :placeholder="pi.ph('clearingEntryDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('clearingVoucherCode')"
                name="clearingVoucherCode"
              >
                <a-input
                  v-model:value="formState.clearingVoucherCode"
                  :placeholder="pi.ph('clearingVoucherCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.accountingVoucherLineId"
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
                :label="pi.label('accountType')"
                name="accountType"
              >
                <TaktSelect
                  v-model:value="formState.accountType"
                  dict-type="accounting_financial_account_type"
                  :placeholder="pi.ph('accountType')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('accountTitleCode')"
                name="accountTitleCode"
              >
                <TaktSelect
                  v-model:value="formState.accountTitleCode"
                  api-url="TaktAccountTitles/options"
                  :placeholder="pi.ph('accountTitleCode')"
                  :disabled="!!formData?.accountingVoucherLineId"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-1"
        :tab="t('common.page.form.tabs.basicinfo') + ' (2/5)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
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
            <a-col :span="12">
              <a-form-item
                :label="pi.label('generalLedgerCurrencyCode')"
                name="generalLedgerCurrencyCode"
              >
                <TaktSelect
                  v-model:value="formState.generalLedgerCurrencyCode"
                  dict-type="accounting_financial_currency_code"
                  :placeholder="pi.ph('generalLedgerCurrencyCode')"
                  :disabled="!!formData?.accountingVoucherLineId"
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
                  :disabled="!!formData?.accountingVoucherLineId"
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
                  :disabled="!!formData?.accountingVoucherLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('isBs')"
                name="isBs"
              >
                <TaktSelect
                  v-model:value="formState.isBs"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('isBs')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('isPl')"
                name="isPl"
              >
                <TaktSelect
                  v-model:value="formState.isPl"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('isPl')"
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
                  :disabled="!!formData?.accountingVoucherLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('quantity')"
                name="quantity"
              >
                <a-input-number
                  v-model:value="formState.quantity"
                  :placeholder="pi.ph('quantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-2"
        :tab="t('common.page.form.tabs.basicinfo') + ' (3/5)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('baseUnit')"
                name="baseUnit"
              >
                <TaktSelect
                  v-model:value="formState.baseUnit"
                  dict-type="logistics_materials_unit_of_measure_code"
                  :placeholder="pi.ph('baseUnit')"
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
                  :disabled="!!formData?.accountingVoucherLineId"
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
                  :disabled="!!formData?.accountingVoucherLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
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
            <a-col :span="12">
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
            <a-col :span="12">
              <a-form-item
                :label="pi.label('lineText')"
                name="lineText"
              >
                <a-input
                  v-model:value="formState.lineText"
                  :placeholder="pi.ph('lineText')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('invoiceReferenceCode')"
                name="invoiceReferenceCode"
              >
                <a-input
                  v-model:value="formState.invoiceReferenceCode"
                  :placeholder="pi.ph('invoiceReferenceCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.accountingVoucherLineId"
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
                  :disabled="!!formData?.accountingVoucherLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netAmount')"
                name="netAmount"
              >
                <a-input-number
                  v-model:value="formState.netAmount"
                  :placeholder="pi.ph('netAmount')"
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
        key="tab-3"
        :tab="t('common.page.form.tabs.basicinfo') + ' (4/5)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('costCenterCode')"
                name="costCenterCode"
              >
                <TaktSelect
                  v-model:value="formState.costCenterCode"
                  api-url="TaktCostCenters/options"
                  :placeholder="pi.ph('costCenterCode')"
                  :disabled="!!formData?.accountingVoucherLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('profitCenterCode')"
                name="profitCenterCode"
              >
                <TaktSelect
                  v-model:value="formState.profitCenterCode"
                  api-url="TaktProfitCenters/options"
                  :placeholder="pi.ph('profitCenterCode')"
                  :disabled="!!formData?.accountingVoucherLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('costElementCode')"
                name="costElementCode"
              >
                <TaktSelect
                  v-model:value="formState.costElementCode"
                  api-url="TaktCostElements/options"
                  :placeholder="pi.ph('costElementCode')"
                  :disabled="!!formData?.accountingVoucherLineId"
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
        key="tab-4"
        :tab="t('common.page.form.tabs.basicinfo') + ' (5/5)'"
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
            <a-col :span="24">
              <a-form-item name="extField" class="takt-form-item-ext-field">
                <template #label>
                  <span class="takt-form-ext-field-label">
                    <a-tooltip :title="t('common.page.entity.extfieldhint')" placement="top">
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
              <a-form-item :label="pi.label('remark')" name="remark">
                <a-textarea
                  v-model:value="formState.remark"
                  :placeholder="pi.ph('remark')"
                  :rows="4"
                  show-count
                  :maxlength="500"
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
import { RiQuestionLine } from '@remixicon/vue'
/**
 * 会计凭证主表子表 accountingVoucherLine 维护表单 · 由 generate-vue-header-line-from-api.cjs 生成
 * @module views/accounting/financial/accounting-voucher/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useAccountingVoucherLineI18n } from '../composables/useVoucherLineI18n'

/** 实体字段 i18n */
const pi = useAccountingVoucherLineI18n()

import type { AccountingVoucherLineCreate } from '@/types/accounting/financial/voucherLine.types'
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
const formFields = ["plantCode","accountingVoucherCode","lineNumber","clearingDate","clearingEntryDate","clearingVoucherCode","debitCreditIndicator","accountType","accountTitleCode","generalLedgerAmount","generalLedgerCurrencyCode","voucherAmount","voucherCurrencyCode","amount","baseCurrencyCode","isBs","isPl","materialCode","quantity","baseUnit","customerCode","supplierCode","paymentTerms","paymentMethod","lineText","invoiceReferenceCode","taxCode","netAmount","taxAmount","costCenterCode","profitCenterCode","costElementCode","isObsolete","tenantCode","companyCode","cultureCode","extField","remark"]



/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<AccountingVoucherLineCreate & { accountingVoucherLineId?: string }> | null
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
  debitCreditIndicator: "S",
  generalLedgerCurrencyCode: "CNY",
  voucherCurrencyCode: "CNY",
  baseCurrencyCode: "CNY",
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



/** 编辑态灌入 formData；新增态恢复默认值（须含 accountingVoucherLineId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.accountingVoucherLineId) {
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
    if (!props.formData?.accountingVoucherLineId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  accountingVoucherCode: [
    {
      required: true,
      message: pi.ph('accountingVoucherCode'),
      trigger: 'blur'
    }
  ],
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
  debitCreditIndicator: [
    {
      required: true,
      message: pi.ph('debitCreditIndicator'),
      trigger: 'change'
    }
  ],
  accountType: [
    {
      required: true,
      message: pi.ph('accountType'),
      trigger: 'change'
    }
  ],
  accountTitleCode: [
    {
      required: true,
      message: pi.ph('accountTitleCode'),
      trigger: 'change'
    }
  ],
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
  isBs: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('isBs'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('isBs'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  isPl: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('isPl'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('isPl'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  quantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('quantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('quantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  netAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netAmount'))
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
async function validate() {
  await formRef.value?.validate()
  return formState
}

/** 映射为 Create/Update DTO（含主表外键 accountingVoucherHeaderId） */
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
  if ('isBs' in payload) {
    const rawisBs = payload.isBs
    if (rawisBs === undefined || rawisBs === null || rawisBs === '') {
      delete payload.isBs
    } else {
      const numisBs = typeof rawisBs === 'number' ? rawisBs : Number(rawisBs)
      if (Number.isFinite(numisBs)) payload.isBs = numisBs
      else delete payload.isBs
    }
  }
  if ('isPl' in payload) {
    const rawisPl = payload.isPl
    if (rawisPl === undefined || rawisPl === null || rawisPl === '') {
      delete payload.isPl
    } else {
      const numisPl = typeof rawisPl === 'number' ? rawisPl : Number(rawisPl)
      if (Number.isFinite(numisPl)) payload.isPl = numisPl
      else delete payload.isPl
    }
  }
  if ('quantity' in payload) {
    const rawquantity = payload.quantity
    if (rawquantity === undefined || rawquantity === null || rawquantity === '') {
      delete payload.quantity
    } else {
      const numquantity = typeof rawquantity === 'number' ? rawquantity : Number(rawquantity)
      if (Number.isFinite(numquantity)) payload.quantity = numquantity
      else delete payload.quantity
    }
  }
  if ('netAmount' in payload) {
    const rawnetAmount = payload.netAmount
    if (rawnetAmount === undefined || rawnetAmount === null || rawnetAmount === '') {
      delete payload.netAmount
    } else {
      const numnetAmount = typeof rawnetAmount === 'number' ? rawnetAmount : Number(rawnetAmount)
      if (Number.isFinite(numnetAmount)) payload.netAmount = numnetAmount
      else delete payload.netAmount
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

  if (props.formData?.accountingVoucherLineId) {
    payload.accountingVoucherLineId = props.formData.accountingVoucherLineId
    delete payload.numberingRuleCode
  }
  payload.accountingVoucherHeaderId = props.masterId
  // 主表冗余码/名：左侧选中行回填（后端 Stamp 仍按主表 FK 兜底；不限人事）
  const masterRow = props.masterRow as Record<string, unknown> | null | undefined
  if (masterRow) {
    const masterCode = masterRow.accountingVoucherHeaderCode ?? masterRow.AccountingVoucherHeaderCode
    const masterName = masterRow.accountingVoucherHeaderName ?? masterRow.AccountingVoucherHeaderName
    if (masterCode != null && masterCode !== '' && !payload.accountingVoucherHeaderCode) {
      payload.accountingVoucherHeaderCode = masterCode
    }
    if (masterName != null && masterName !== '' && !payload.accountingVoucherHeaderName) {
      payload.accountingVoucherHeaderName = masterName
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
  if (!props.formData?.accountingVoucherLineId) {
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
