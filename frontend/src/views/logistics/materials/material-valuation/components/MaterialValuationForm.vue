<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/materials/material-valuation/components -->
<!-- 文件名称：MaterialValuationForm.vue -->
<!-- 功能描述：物料评估实体 <para>业务唯一键维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
      class="material-valuation-form-tabs"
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
                :label="pi.label('periodCode')"
                name="periodCode"
              >
                <a-input
                  v-model:value="formState.periodCode"
                  :placeholder="pi.ph('periodCode')"
                  show-count
                  :maxlength="7"
                  allow-clear
                  :disabled="!!formData?.materialValuationId"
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
                  :disabled="!!formData?.materialValuationId"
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
                  show-count
                  :maxlength="40"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalStock')"
                name="totalStock"
              >
                <a-input-number
                  v-model:value="formState.totalStock"
                  :placeholder="pi.ph('totalStock')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalValue')"
                name="totalValue"
              >
                <a-input-number
                  v-model:value="formState.totalValue"
                  :placeholder="pi.ph('totalValue')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('priceControl')"
                name="priceControl"
              >
                <TaktSelect
                  v-model:value="formState.priceControl"
                  dict-type="logistics_materials_price_control"
                  :placeholder="pi.ph('priceControl')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('movingAveragePrice')"
                name="movingAveragePrice"
              >
                <a-input-number
                  v-model:value="formState.movingAveragePrice"
                  :placeholder="pi.ph('movingAveragePrice')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('standardPrice')"
                name="standardPrice"
              >
                <a-input-number
                  v-model:value="formState.standardPrice"
                  :placeholder="pi.ph('standardPrice')"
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
                :label="pi.label('priceUnit')"
                name="priceUnit"
              >
                <TaktSelect
                  v-model:value="formState.priceUnit"
                  dict-type="logistics_materials_price_unit_param"
                  :placeholder="pi.ph('priceUnit')"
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
                  :disabled="!!formData?.materialValuationId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('valuationCategory')"
                name="valuationCategory"
              >
                <TaktSelect
                  v-model:value="formState.valuationCategory"
                  dict-type="logistics_materials_valuation_class"
                  :placeholder="pi.ph('valuationCategory')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('priorPeriodTotalStock')"
                name="priorPeriodTotalStock"
              >
                <a-input-number
                  v-model:value="formState.priorPeriodTotalStock"
                  :placeholder="pi.ph('priorPeriodTotalStock')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('priorPeriodTotalValue')"
                name="priorPeriodTotalValue"
              >
                <a-input-number
                  v-model:value="formState.priorPeriodTotalValue"
                  :placeholder="pi.ph('priorPeriodTotalValue')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('priorPeriodPriceControl')"
                name="priorPeriodPriceControl"
              >
                <TaktSelect
                  v-model:value="formState.priorPeriodPriceControl"
                  dict-type="logistics_materials_price_control"
                  :placeholder="pi.ph('priorPeriodPriceControl')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('priorPeriodMovingAveragePrice')"
                name="priorPeriodMovingAveragePrice"
              >
                <a-input-number
                  v-model:value="formState.priorPeriodMovingAveragePrice"
                  :placeholder="pi.ph('priorPeriodMovingAveragePrice')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('priorPeriodStandardPrice')"
                name="priorPeriodStandardPrice"
              >
                <a-input-number
                  v-model:value="formState.priorPeriodStandardPrice"
                  :placeholder="pi.ph('priorPeriodStandardPrice')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('priorPeriodPriceUnit')"
                name="priorPeriodPriceUnit"
              >
                <TaktSelect
                  v-model:value="formState.priorPeriodPriceUnit"
                  dict-type="logistics_materials_price_unit_param"
                  :placeholder="pi.ph('priorPeriodPriceUnit')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('priorPeriodValuationCategory')"
                name="priorPeriodValuationCategory"
              >
                <TaktSelect
                  v-model:value="formState.priorPeriodValuationCategory"
                  dict-type="logistics_materials_valuation_class"
                  :placeholder="pi.ph('priorPeriodValuationCategory')"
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
                :label="pi.label('priorYearTotalStock')"
                name="priorYearTotalStock"
              >
                <a-input-number
                  v-model:value="formState.priorYearTotalStock"
                  :placeholder="pi.ph('priorYearTotalStock')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('priorYearTotalValue')"
                name="priorYearTotalValue"
              >
                <a-input-number
                  v-model:value="formState.priorYearTotalValue"
                  :placeholder="pi.ph('priorYearTotalValue')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('priorYearPriceControl')"
                name="priorYearPriceControl"
              >
                <TaktSelect
                  v-model:value="formState.priorYearPriceControl"
                  dict-type="logistics_materials_price_control"
                  :placeholder="pi.ph('priorYearPriceControl')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('priorYearMovingAveragePrice')"
                name="priorYearMovingAveragePrice"
              >
                <a-input-number
                  v-model:value="formState.priorYearMovingAveragePrice"
                  :placeholder="pi.ph('priorYearMovingAveragePrice')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('priorYearStandardPrice')"
                name="priorYearStandardPrice"
              >
                <a-input-number
                  v-model:value="formState.priorYearStandardPrice"
                  :placeholder="pi.ph('priorYearStandardPrice')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('priorYearPriceUnit')"
                name="priorYearPriceUnit"
              >
                <TaktSelect
                  v-model:value="formState.priorYearPriceUnit"
                  dict-type="logistics_materials_price_unit_param"
                  :placeholder="pi.ph('priorYearPriceUnit')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('priorYearValuationCategory')"
                name="priorYearValuationCategory"
              >
                <TaktSelect
                  v-model:value="formState.priorYearValuationCategory"
                  dict-type="logistics_materials_valuation_class"
                  :placeholder="pi.ph('priorYearValuationCategory')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('lastPriceChangeDate')"
                name="lastPriceChangeDate"
              >
                <a-date-picker
                  v-model:value="formState.lastPriceChangeDate"
                  :placeholder="pi.ph('lastPriceChangeDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('productCostingCode')"
                name="productCostingCode"
              >
                <a-input
                  v-model:value="formState.productCostingCode"
                  :placeholder="pi.ph('productCostingCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.materialValuationId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('costEstimateCode')"
                name="costEstimateCode"
              >
                <a-input
                  v-model:value="formState.costEstimateCode"
                  :placeholder="pi.ph('costEstimateCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.materialValuationId"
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
  </a-form>
</template>

<script setup lang="ts">
/**
 * 物料评估实体 <para>业务唯一键维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/materials/material-valuation/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useMaterialValuationI18n } from '../composables/useMaterialValuationI18n'

/** 实体字段 i18n */
const pi = useMaterialValuationI18n()
import type { MaterialValuationCreate } from '@/types/logistics/materials/materialValuation.types'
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
  formData?: Partial<MaterialValuationCreate & { materialValuationId?: string }> | null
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
  priceControl: "V",
  priceUnit: 1000,
  currencyCode: "CNY",
  priorPeriodPriceControl: "V",
  priorPeriodPriceUnit: 1000,
  priorYearPriceControl: "V",
  priorYearPriceUnit: 1000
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



/** 编辑态灌入 formData；新增态恢复默认值（须含 materialValuationId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.materialValuationId) {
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
    if (!props.formData?.materialValuationId) {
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
  totalStock: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalStock'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalStock'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalValue: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalValue'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalValue'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  priceControl: [
    {
      required: true,
      message: pi.ph('priceControl'),
      trigger: 'change'
    }
  ],
  movingAveragePrice: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('movingAveragePrice'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('movingAveragePrice'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  standardPrice: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('standardPrice'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('standardPrice'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  priceUnit: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('priceUnit'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('priceUnit'))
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
  valuationCategory: [
    {
      required: true,
      message: pi.ph('valuationCategory'),
      trigger: 'change'
    }
  ],
  priorPeriodTotalStock: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('priorPeriodTotalStock'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('priorPeriodTotalStock'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  priorPeriodTotalValue: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('priorPeriodTotalValue'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('priorPeriodTotalValue'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  priorPeriodMovingAveragePrice: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('priorPeriodMovingAveragePrice'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('priorPeriodMovingAveragePrice'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  priorPeriodStandardPrice: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('priorPeriodStandardPrice'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('priorPeriodStandardPrice'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  priorPeriodPriceUnit: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('priorPeriodPriceUnit'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('priorPeriodPriceUnit'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  priorYearTotalStock: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('priorYearTotalStock'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('priorYearTotalStock'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  priorYearTotalValue: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('priorYearTotalValue'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('priorYearTotalValue'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  priorYearMovingAveragePrice: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('priorYearMovingAveragePrice'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('priorYearMovingAveragePrice'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  priorYearStandardPrice: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('priorYearStandardPrice'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('priorYearStandardPrice'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  priorYearPriceUnit: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('priorYearPriceUnit'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('priorYearPriceUnit'))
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
  if ('totalStock' in payload) {
    const rawtotalStock = payload.totalStock
    if (rawtotalStock === undefined || rawtotalStock === null || rawtotalStock === '') {
      delete payload.totalStock
    } else {
      const numtotalStock = typeof rawtotalStock === 'number' ? rawtotalStock : Number(rawtotalStock)
      if (Number.isFinite(numtotalStock)) payload.totalStock = numtotalStock
      else delete payload.totalStock
    }
  }
  if ('totalValue' in payload) {
    const rawtotalValue = payload.totalValue
    if (rawtotalValue === undefined || rawtotalValue === null || rawtotalValue === '') {
      delete payload.totalValue
    } else {
      const numtotalValue = typeof rawtotalValue === 'number' ? rawtotalValue : Number(rawtotalValue)
      if (Number.isFinite(numtotalValue)) payload.totalValue = numtotalValue
      else delete payload.totalValue
    }
  }
  if ('movingAveragePrice' in payload) {
    const rawmovingAveragePrice = payload.movingAveragePrice
    if (rawmovingAveragePrice === undefined || rawmovingAveragePrice === null || rawmovingAveragePrice === '') {
      delete payload.movingAveragePrice
    } else {
      const nummovingAveragePrice = typeof rawmovingAveragePrice === 'number' ? rawmovingAveragePrice : Number(rawmovingAveragePrice)
      if (Number.isFinite(nummovingAveragePrice)) payload.movingAveragePrice = nummovingAveragePrice
      else delete payload.movingAveragePrice
    }
  }
  if ('standardPrice' in payload) {
    const rawstandardPrice = payload.standardPrice
    if (rawstandardPrice === undefined || rawstandardPrice === null || rawstandardPrice === '') {
      delete payload.standardPrice
    } else {
      const numstandardPrice = typeof rawstandardPrice === 'number' ? rawstandardPrice : Number(rawstandardPrice)
      if (Number.isFinite(numstandardPrice)) payload.standardPrice = numstandardPrice
      else delete payload.standardPrice
    }
  }
  if ('priceUnit' in payload) {
    const rawpriceUnit = payload.priceUnit
    if (rawpriceUnit === undefined || rawpriceUnit === null || rawpriceUnit === '') {
      delete payload.priceUnit
    } else {
      const numpriceUnit = typeof rawpriceUnit === 'number' ? rawpriceUnit : Number(rawpriceUnit)
      if (Number.isFinite(numpriceUnit)) payload.priceUnit = numpriceUnit
      else delete payload.priceUnit
    }
  }
  if ('priorPeriodTotalStock' in payload) {
    const rawpriorPeriodTotalStock = payload.priorPeriodTotalStock
    if (rawpriorPeriodTotalStock === undefined || rawpriorPeriodTotalStock === null || rawpriorPeriodTotalStock === '') {
      delete payload.priorPeriodTotalStock
    } else {
      const numpriorPeriodTotalStock = typeof rawpriorPeriodTotalStock === 'number' ? rawpriorPeriodTotalStock : Number(rawpriorPeriodTotalStock)
      if (Number.isFinite(numpriorPeriodTotalStock)) payload.priorPeriodTotalStock = numpriorPeriodTotalStock
      else delete payload.priorPeriodTotalStock
    }
  }
  if ('priorPeriodTotalValue' in payload) {
    const rawpriorPeriodTotalValue = payload.priorPeriodTotalValue
    if (rawpriorPeriodTotalValue === undefined || rawpriorPeriodTotalValue === null || rawpriorPeriodTotalValue === '') {
      delete payload.priorPeriodTotalValue
    } else {
      const numpriorPeriodTotalValue = typeof rawpriorPeriodTotalValue === 'number' ? rawpriorPeriodTotalValue : Number(rawpriorPeriodTotalValue)
      if (Number.isFinite(numpriorPeriodTotalValue)) payload.priorPeriodTotalValue = numpriorPeriodTotalValue
      else delete payload.priorPeriodTotalValue
    }
  }
  if ('priorPeriodMovingAveragePrice' in payload) {
    const rawpriorPeriodMovingAveragePrice = payload.priorPeriodMovingAveragePrice
    if (rawpriorPeriodMovingAveragePrice === undefined || rawpriorPeriodMovingAveragePrice === null || rawpriorPeriodMovingAveragePrice === '') {
      delete payload.priorPeriodMovingAveragePrice
    } else {
      const numpriorPeriodMovingAveragePrice = typeof rawpriorPeriodMovingAveragePrice === 'number' ? rawpriorPeriodMovingAveragePrice : Number(rawpriorPeriodMovingAveragePrice)
      if (Number.isFinite(numpriorPeriodMovingAveragePrice)) payload.priorPeriodMovingAveragePrice = numpriorPeriodMovingAveragePrice
      else delete payload.priorPeriodMovingAveragePrice
    }
  }
  if ('priorPeriodStandardPrice' in payload) {
    const rawpriorPeriodStandardPrice = payload.priorPeriodStandardPrice
    if (rawpriorPeriodStandardPrice === undefined || rawpriorPeriodStandardPrice === null || rawpriorPeriodStandardPrice === '') {
      delete payload.priorPeriodStandardPrice
    } else {
      const numpriorPeriodStandardPrice = typeof rawpriorPeriodStandardPrice === 'number' ? rawpriorPeriodStandardPrice : Number(rawpriorPeriodStandardPrice)
      if (Number.isFinite(numpriorPeriodStandardPrice)) payload.priorPeriodStandardPrice = numpriorPeriodStandardPrice
      else delete payload.priorPeriodStandardPrice
    }
  }
  if ('priorPeriodPriceUnit' in payload) {
    const rawpriorPeriodPriceUnit = payload.priorPeriodPriceUnit
    if (rawpriorPeriodPriceUnit === undefined || rawpriorPeriodPriceUnit === null || rawpriorPeriodPriceUnit === '') {
      delete payload.priorPeriodPriceUnit
    } else {
      const numpriorPeriodPriceUnit = typeof rawpriorPeriodPriceUnit === 'number' ? rawpriorPeriodPriceUnit : Number(rawpriorPeriodPriceUnit)
      if (Number.isFinite(numpriorPeriodPriceUnit)) payload.priorPeriodPriceUnit = numpriorPeriodPriceUnit
      else delete payload.priorPeriodPriceUnit
    }
  }
  if ('priorYearTotalStock' in payload) {
    const rawpriorYearTotalStock = payload.priorYearTotalStock
    if (rawpriorYearTotalStock === undefined || rawpriorYearTotalStock === null || rawpriorYearTotalStock === '') {
      delete payload.priorYearTotalStock
    } else {
      const numpriorYearTotalStock = typeof rawpriorYearTotalStock === 'number' ? rawpriorYearTotalStock : Number(rawpriorYearTotalStock)
      if (Number.isFinite(numpriorYearTotalStock)) payload.priorYearTotalStock = numpriorYearTotalStock
      else delete payload.priorYearTotalStock
    }
  }
  if ('priorYearTotalValue' in payload) {
    const rawpriorYearTotalValue = payload.priorYearTotalValue
    if (rawpriorYearTotalValue === undefined || rawpriorYearTotalValue === null || rawpriorYearTotalValue === '') {
      delete payload.priorYearTotalValue
    } else {
      const numpriorYearTotalValue = typeof rawpriorYearTotalValue === 'number' ? rawpriorYearTotalValue : Number(rawpriorYearTotalValue)
      if (Number.isFinite(numpriorYearTotalValue)) payload.priorYearTotalValue = numpriorYearTotalValue
      else delete payload.priorYearTotalValue
    }
  }
  if ('priorYearMovingAveragePrice' in payload) {
    const rawpriorYearMovingAveragePrice = payload.priorYearMovingAveragePrice
    if (rawpriorYearMovingAveragePrice === undefined || rawpriorYearMovingAveragePrice === null || rawpriorYearMovingAveragePrice === '') {
      delete payload.priorYearMovingAveragePrice
    } else {
      const numpriorYearMovingAveragePrice = typeof rawpriorYearMovingAveragePrice === 'number' ? rawpriorYearMovingAveragePrice : Number(rawpriorYearMovingAveragePrice)
      if (Number.isFinite(numpriorYearMovingAveragePrice)) payload.priorYearMovingAveragePrice = numpriorYearMovingAveragePrice
      else delete payload.priorYearMovingAveragePrice
    }
  }
  if ('priorYearStandardPrice' in payload) {
    const rawpriorYearStandardPrice = payload.priorYearStandardPrice
    if (rawpriorYearStandardPrice === undefined || rawpriorYearStandardPrice === null || rawpriorYearStandardPrice === '') {
      delete payload.priorYearStandardPrice
    } else {
      const numpriorYearStandardPrice = typeof rawpriorYearStandardPrice === 'number' ? rawpriorYearStandardPrice : Number(rawpriorYearStandardPrice)
      if (Number.isFinite(numpriorYearStandardPrice)) payload.priorYearStandardPrice = numpriorYearStandardPrice
      else delete payload.priorYearStandardPrice
    }
  }
  if ('priorYearPriceUnit' in payload) {
    const rawpriorYearPriceUnit = payload.priorYearPriceUnit
    if (rawpriorYearPriceUnit === undefined || rawpriorYearPriceUnit === null || rawpriorYearPriceUnit === '') {
      delete payload.priorYearPriceUnit
    } else {
      const numpriorYearPriceUnit = typeof rawpriorYearPriceUnit === 'number' ? rawpriorYearPriceUnit : Number(rawpriorYearPriceUnit)
      if (Number.isFinite(numpriorYearPriceUnit)) payload.priorYearPriceUnit = numpriorYearPriceUnit
      else delete payload.priorYearPriceUnit
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.materialValuationId) {
    payload.materialValuationId = props.formData.materialValuationId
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
  applyScopeDefaults(formState, !props.formData?.materialValuationId)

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
