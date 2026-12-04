<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/profit-center-voucher/components -->
<!-- 文件名称：ProfitCenterVoucherForm.vue -->
<!-- 功能描述：利润中心凭证 一行对应一个工厂、一张凭证的一个序号维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
      class="profit-center-voucher-form-tabs"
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
                  :disabled="!!formData?.profitCenterVoucherId"
                />
              </a-form-item>
            </a-col>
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
                :label="pi.label('profitCenterVoucherCode')"
                name="profitCenterVoucherCode"
              >
                <a-input
                  v-model:value="formState.profitCenterVoucherCode"
                  :placeholder="pi.ph('profitCenterVoucherCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.profitCenterVoucherId"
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
                :label="pi.label('customerCode')"
                name="customerCode"
              >
                <TaktSelect
                  v-model:value="formState.customerCode"
                  api-url="TaktCustomers/options"
                  :placeholder="pi.ph('customerCode')"
                  allow-clear
                  :disabled="!!formData?.profitCenterVoucherId"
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
                :label="pi.label('supplierCode')"
                name="supplierCode"
              >
                <TaktSelect
                  v-model:value="formState.supplierCode"
                  api-url="TaktSuppliers/options"
                  :placeholder="pi.ph('supplierCode')"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('supplierName1')"
                name="supplierName1"
              >
                <a-input
                  v-model:value="formState.supplierName1"
                  :placeholder="pi.ph('supplierName1')"
                  show-count
                  :maxlength="140"
                  disabled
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
                  :disabled="!!formData?.profitCenterVoucherId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('profitCenterName')"
                name="profitCenterName"
              >
                <a-input
                  v-model:value="formState.profitCenterName"
                  :placeholder="pi.ph('profitCenterName')"
                  show-count
                  :maxlength="100"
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
                  :placeholder="pi.ph('modelCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.profitCenterVoucherId"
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
                  :disabled="!!formData?.profitCenterVoucherId"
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
                :label="pi.label('transactionQuantity')"
                name="transactionQuantity"
              >
                <a-input-number
                  v-model:value="formState.transactionQuantity"
                  :placeholder="pi.ph('transactionQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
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
                :label="pi.label('transactionCurrencyCode')"
                name="transactionCurrencyCode"
              >
                <TaktSelect
                  v-model:value="formState.transactionCurrencyCode"
                  dict-type="accounting_financial_currency_code"
                  :placeholder="pi.ph('transactionCurrencyCode')"
                  :disabled="!!formData?.profitCenterVoucherId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('transactionAmount')"
                name="transactionAmount"
              >
                <a-input-number
                  v-model:value="formState.transactionAmount"
                  :placeholder="pi.ph('transactionAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('referenceVoucherCode')"
                name="referenceVoucherCode"
              >
                <a-input
                  v-model:value="formState.referenceVoucherCode"
                  :placeholder="pi.ph('referenceVoucherCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.profitCenterVoucherId"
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
                :label="pi.label('referenceLineNumber')"
                name="referenceLineNumber"
              >
                <a-input-number
                  v-model:value="formState.referenceLineNumber"
                  :placeholder="pi.ph('referenceLineNumber')"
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
                :label="pi.label('accountTitleCode')"
                name="accountTitleCode"
              >
                <TaktSelect
                  v-model:value="formState.accountTitleCode"
                  api-url="TaktAccountTitles/options"
                  :placeholder="pi.ph('accountTitleCode')"
                  :disabled="!!formData?.profitCenterVoucherId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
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
            <a-col :span="12">
              <a-form-item
                :label="pi.label('profitCenterVoucherType')"
                name="profitCenterVoucherType"
              >
                <TaktSelect
                  v-model:value="formState.profitCenterVoucherType"
                  dict-type="logistics_accounting_document_type"
                  :placeholder="pi.ph('profitCenterVoucherType')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('profitCenterVoucherName')"
                name="profitCenterVoucherName"
              >
                <a-input
                  v-model:value="formState.profitCenterVoucherName"
                  :placeholder="pi.ph('profitCenterVoucherName')"
                  show-count
                  :maxlength="40"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('prodOrderType')"
                name="prodOrderType"
              >
                <TaktSelect
                  v-model:value="formState.prodOrderType"
                  dict-type="logistics_manufacturing_prod_order_type"
                  :placeholder="pi.ph('prodOrderType')"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('prodOrderCode')"
                name="prodOrderCode"
              >
                <TaktSelect
                  v-model:value="formState.prodOrderCode"
                  api-url="TaktProductionOrders/options"
                  :placeholder="pi.ph('prodOrderCode')"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialType')"
                name="materialType"
              >
                <TaktSelect
                  v-model:value="formState.materialType"
                  dict-type="logistics_materials_material_type"
                  :placeholder="pi.ph('materialType')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('movementType')"
                name="movementType"
              >
                <TaktSelect
                  v-model:value="formState.movementType"
                  dict-type="logistics_materials_movement_type"
                  :placeholder="pi.ph('movementType')"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('purchaseOrderCode')"
                name="purchaseOrderCode"
              >
                <TaktSelect
                  v-model:value="formState.purchaseOrderCode"
                  api-url="TaktPurchaseOrderHeaders/options"
                  :placeholder="pi.ph('purchaseOrderCode')"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('purchaseOrderLineNumber')"
                name="purchaseOrderLineNumber"
              >
                <a-input-number
                  v-model:value="formState.purchaseOrderLineNumber"
                  :placeholder="pi.ph('purchaseOrderLineNumber')"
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
            <a-col :span="24">
              <a-form-item
                :label="pi.label('salesOrderCode')"
                name="salesOrderCode"
              >
                <TaktSelect
                  v-model:value="formState.salesOrderCode"
                  api-url="TaktSalesOrderHeaders/options"
                  :placeholder="pi.ph('salesOrderCode')"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('salesOrderLineNumber')"
                name="salesOrderLineNumber"
              >
                <a-input-number
                  v-model:value="formState.salesOrderLineNumber"
                  :placeholder="pi.ph('salesOrderLineNumber')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('postedBy')"
                name="postedBy"
              >
                <a-input
                  v-model:value="formState.postedBy"
                  :placeholder="pi.ph('postedBy')"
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
        key="tab-4"
        :tab="t('common.page.form.tabs.basicinfo') + ' (5/5)'"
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
 * 利润中心凭证 一行对应一个工厂、一张凭证的一个序号维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/accounting/financial/profit-center-voucher/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useProfitCenterVoucherI18n } from '../composables/useProfitCenterVoucherI18n'

/** 实体字段 i18n */
const pi = useProfitCenterVoucherI18n()
import type { ProfitCenterVoucherCreate } from '@/types/accounting/financial/profitCenterVoucher.types'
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
  formData?: Partial<ProfitCenterVoucherCreate & { profitCenterVoucherId?: string }> | null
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
  materialType: "ROH",
  baseUnit: "PC",
  transactionCurrencyCode: "CNY",
  debitCreditIndicator: "S",
  lineNumber: 0,
  transactionQuantity: 0,
  transactionAmount: 0,
  referenceLineNumber: 0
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



/** 编辑态灌入 formData；新增态恢复默认值（须含 profitCenterVoucherId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.profitCenterVoucherId) {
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
    if (!props.formData?.profitCenterVoucherId) {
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
  documentDate: [
    {
      required: true,
      message: pi.ph('documentDate'),
      trigger: 'change'
    }
  ],
  profitCenterVoucherCode: [
    {
      required: true,
      message: pi.ph('profitCenterVoucherCode'),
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
  materialType: [
    {
      required: true,
      message: pi.ph('materialType'),
      trigger: 'change'
    }
  ],
  modelCode: [
    {
      required: true,
      message: pi.ph('modelCode'),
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
  profitCenterCode: [
    {
      required: true,
      message: pi.ph('profitCenterCode'),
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
  transactionQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('transactionQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('transactionQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  baseUnit: [
    {
      required: true,
      message: pi.ph('baseUnit'),
      trigger: 'change'
    }
  ],
  transactionCurrencyCode: [
    {
      required: true,
      message: pi.ph('transactionCurrencyCode'),
      trigger: 'change'
    }
  ],
  transactionAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('transactionAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('transactionAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  referenceVoucherCode: [
    {
      required: true,
      message: pi.ph('referenceVoucherCode'),
      trigger: 'blur'
    }
  ],
  referenceLineNumber: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('referenceLineNumber'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('referenceLineNumber'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  profitCenterVoucherType: [
    {
      required: true,
      message: pi.ph('profitCenterVoucherType'),
      trigger: 'change'
    }
  ],
  debitCreditIndicator: [
    {
      required: true,
      message: pi.ph('debitCreditIndicator'),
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
  postedBy: [
    {
      required: true,
      message: pi.ph('postedBy'),
      trigger: 'blur'
    }
  ],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  return formState
}

/** 映射为 Create/Update DTO */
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
  if ('transactionQuantity' in payload) {
    const rawtransactionQuantity = payload.transactionQuantity
    if (rawtransactionQuantity === undefined || rawtransactionQuantity === null || rawtransactionQuantity === '') {
      delete payload.transactionQuantity
    } else {
      const numtransactionQuantity = typeof rawtransactionQuantity === 'number' ? rawtransactionQuantity : Number(rawtransactionQuantity)
      if (Number.isFinite(numtransactionQuantity)) payload.transactionQuantity = numtransactionQuantity
      else delete payload.transactionQuantity
    }
  }
  if ('transactionAmount' in payload) {
    const rawtransactionAmount = payload.transactionAmount
    if (rawtransactionAmount === undefined || rawtransactionAmount === null || rawtransactionAmount === '') {
      delete payload.transactionAmount
    } else {
      const numtransactionAmount = typeof rawtransactionAmount === 'number' ? rawtransactionAmount : Number(rawtransactionAmount)
      if (Number.isFinite(numtransactionAmount)) payload.transactionAmount = numtransactionAmount
      else delete payload.transactionAmount
    }
  }
  if ('referenceLineNumber' in payload) {
    const rawreferenceLineNumber = payload.referenceLineNumber
    if (rawreferenceLineNumber === undefined || rawreferenceLineNumber === null || rawreferenceLineNumber === '') {
      delete payload.referenceLineNumber
    } else {
      const numreferenceLineNumber = typeof rawreferenceLineNumber === 'number' ? rawreferenceLineNumber : Number(rawreferenceLineNumber)
      if (Number.isFinite(numreferenceLineNumber)) payload.referenceLineNumber = numreferenceLineNumber
      else delete payload.referenceLineNumber
    }
  }
  if ('purchaseOrderLineNumber' in payload) {
    const rawpurchaseOrderLineNumber = payload.purchaseOrderLineNumber
    if (rawpurchaseOrderLineNumber === undefined || rawpurchaseOrderLineNumber === null || rawpurchaseOrderLineNumber === '') {
      delete payload.purchaseOrderLineNumber
    } else {
      const numpurchaseOrderLineNumber = typeof rawpurchaseOrderLineNumber === 'number' ? rawpurchaseOrderLineNumber : Number(rawpurchaseOrderLineNumber)
      if (Number.isFinite(numpurchaseOrderLineNumber)) payload.purchaseOrderLineNumber = numpurchaseOrderLineNumber
      else delete payload.purchaseOrderLineNumber
    }
  }
  if ('salesOrderLineNumber' in payload) {
    const rawsalesOrderLineNumber = payload.salesOrderLineNumber
    if (rawsalesOrderLineNumber === undefined || rawsalesOrderLineNumber === null || rawsalesOrderLineNumber === '') {
      delete payload.salesOrderLineNumber
    } else {
      const numsalesOrderLineNumber = typeof rawsalesOrderLineNumber === 'number' ? rawsalesOrderLineNumber : Number(rawsalesOrderLineNumber)
      if (Number.isFinite(numsalesOrderLineNumber)) payload.salesOrderLineNumber = numsalesOrderLineNumber
      else delete payload.salesOrderLineNumber
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.profitCenterVoucherId) {
    payload.profitCenterVoucherId = props.formData.profitCenterVoucherId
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
  applyScopeDefaults(formState, !props.formData?.profitCenterVoucherId)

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
