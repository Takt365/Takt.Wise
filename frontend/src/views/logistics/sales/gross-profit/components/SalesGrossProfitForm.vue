<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/sales/gross-profit/components -->
<!-- 文件名称：SalesGrossProfitForm.vue -->
<!-- 功能描述：销售毛利表 一行对应一个工厂、一个会计期间、一个成品物料维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
      class="gross-profit-form-tabs"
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
                  :disabled="!!formData?.salesGrossProfitId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialCode')"
                name="materialCode"
              >
                <a-input
                  v-model:value="formState.materialCode"
                  :placeholder="pi.ph('materialCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.salesGrossProfitId"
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
                  :disabled="!!formData?.salesGrossProfitId"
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
                :label="pi.label('discontinuedStatus')"
                name="discontinuedStatus"
              >
                <TaktSelect
                  v-model:value="formState.discontinuedStatus"
                  dict-type="logistics_discontinued_status"
                  :placeholder="pi.ph('discontinuedStatus')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('originalFobAmount')"
                name="originalFobAmount"
              >
                <a-input-number
                  v-model:value="formState.originalFobAmount"
                  :placeholder="pi.ph('originalFobAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('originalCurrencyCode')"
                name="originalCurrencyCode"
              >
                <TaktSelect
                  v-model:value="formState.originalCurrencyCode"
                  dict-type="accounting_financial_currency_code"
                  :placeholder="pi.ph('originalCurrencyCode')"
                  :disabled="!!formData?.salesGrossProfitId"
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
                :label="pi.label('localFobAmount')"
                name="localFobAmount"
              >
                <a-input-number
                  v-model:value="formState.localFobAmount"
                  :placeholder="pi.ph('localFobAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('localCurrencyCode')"
                name="localCurrencyCode"
              >
                <TaktSelect
                  v-model:value="formState.localCurrencyCode"
                  dict-type="accounting_financial_currency_code"
                  :placeholder="pi.ph('localCurrencyCode')"
                  :disabled="!!formData?.salesGrossProfitId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('localMovingPrice')"
                name="localMovingPrice"
              >
                <a-input-number
                  v-model:value="formState.localMovingPrice"
                  :placeholder="pi.ph('localMovingPrice')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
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
                :label="pi.label('exchangeRate')"
                name="exchangeRate"
              >
                <a-input-number
                  v-model:value="formState.exchangeRate"
                  :placeholder="pi.ph('exchangeRate')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('localGrossProfitAmount')"
                name="localGrossProfitAmount"
              >
                <a-input-number
                  v-model:value="formState.localGrossProfitAmount"
                  :placeholder="pi.ph('localGrossProfitAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('localGrossProfitRate')"
                name="localGrossProfitRate"
              >
                <a-input-number
                  v-model:value="formState.localGrossProfitRate"
                  :placeholder="pi.ph('localGrossProfitRate')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('originalFobLocalAmount')"
                name="originalFobLocalAmount"
              >
                <a-input-number
                  v-model:value="formState.originalFobLocalAmount"
                  :placeholder="pi.ph('originalFobLocalAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('originalGrossProfitAmount')"
                name="originalGrossProfitAmount"
              >
                <a-input-number
                  v-model:value="formState.originalGrossProfitAmount"
                  :placeholder="pi.ph('originalGrossProfitAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('originalGrossProfitRate')"
                name="originalGrossProfitRate"
              >
                <a-input-number
                  v-model:value="formState.originalGrossProfitRate"
                  :placeholder="pi.ph('originalGrossProfitRate')"
                  style="width: 100%"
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
                :label="pi.label('combinedGrossProfitAmount')"
                name="combinedGrossProfitAmount"
              >
                <a-input-number
                  v-model:value="formState.combinedGrossProfitAmount"
                  :placeholder="pi.ph('combinedGrossProfitAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('combinedGrossProfitRate')"
                name="combinedGrossProfitRate"
              >
                <a-input-number
                  v-model:value="formState.combinedGrossProfitRate"
                  :placeholder="pi.ph('combinedGrossProfitRate')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('previousGrossProfitAmount')"
                name="previousGrossProfitAmount"
              >
                <a-input-number
                  v-model:value="formState.previousGrossProfitAmount"
                  :placeholder="pi.ph('previousGrossProfitAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('periodChangeAmount')"
                name="periodChangeAmount"
              >
                <a-input-number
                  v-model:value="formState.periodChangeAmount"
                  :placeholder="pi.ph('periodChangeAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('bomCost')"
                name="bomCost"
              >
                <a-input-number
                  v-model:value="formState.bomCost"
                  :placeholder="pi.ph('bomCost')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('currentMonthFcQuantity')"
                name="currentMonthFcQuantity"
              >
                <a-input-number
                  v-model:value="formState.currentMonthFcQuantity"
                  :placeholder="pi.ph('currentMonthFcQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('remainingFcQuantity')"
                name="remainingFcQuantity"
              >
                <a-input-number
                  v-model:value="formState.remainingFcQuantity"
                  :placeholder="pi.ph('remainingFcQuantity')"
                  style="width: 100%"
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
 * 销售毛利表 一行对应一个工厂、一个会计期间、一个成品物料维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/sales/gross-profit/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useSalesGrossProfitI18n } from '../composables/useGrossProfitI18n'

/** 实体字段 i18n */
const pi = useSalesGrossProfitI18n()
import type { SalesGrossProfitCreate } from '@/types/logistics/sales/grossProfit.types'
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
  formData?: Partial<SalesGrossProfitCreate & { salesGrossProfitId?: string }> | null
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
  originalCurrencyCode: "CNY",
  localCurrencyCode: "CNY",
  priceUnit: 1000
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



/** 编辑态灌入 formData；新增态恢复默认值（须含 salesGrossProfitId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.salesGrossProfitId) {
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
    if (!props.formData?.salesGrossProfitId) {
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
      trigger: 'blur'
    }
  ],
  materialDescription: [
    {
      required: true,
      message: pi.ph('materialDescription'),
      trigger: 'blur'
    }
  ],
  modelCode: [
    {
      required: true,
      message: pi.ph('modelCode'),
      trigger: 'blur'
    }
  ],
  materialType: [
    {
      required: true,
      message: pi.ph('materialType'),
      trigger: 'change'
    }
  ],
  discontinuedStatus: [
    {
      required: true,
      message: pi.ph('discontinuedStatus'),
      trigger: 'change'
    }
  ],
  originalFobAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('originalFobAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('originalFobAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  originalCurrencyCode: [
    {
      required: true,
      message: pi.ph('originalCurrencyCode'),
      trigger: 'change'
    }
  ],
  localFobAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('localFobAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('localFobAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  localCurrencyCode: [
    {
      required: true,
      message: pi.ph('localCurrencyCode'),
      trigger: 'change'
    }
  ],
  localMovingPrice: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('localMovingPrice'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('localMovingPrice'))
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
  exchangeRate: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('exchangeRate'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('exchangeRate'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  localGrossProfitAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('localGrossProfitAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('localGrossProfitAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  localGrossProfitRate: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('localGrossProfitRate'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('localGrossProfitRate'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  originalFobLocalAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('originalFobLocalAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('originalFobLocalAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  originalGrossProfitAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('originalGrossProfitAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('originalGrossProfitAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  originalGrossProfitRate: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('originalGrossProfitRate'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('originalGrossProfitRate'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  combinedGrossProfitAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('combinedGrossProfitAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('combinedGrossProfitAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  combinedGrossProfitRate: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('combinedGrossProfitRate'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('combinedGrossProfitRate'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  previousGrossProfitAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('previousGrossProfitAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('previousGrossProfitAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  periodChangeAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('periodChangeAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('periodChangeAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  bomCost: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('bomCost'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('bomCost'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  currentMonthFcQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('currentMonthFcQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('currentMonthFcQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  remainingFcQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('remainingFcQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('remainingFcQuantity'))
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
  if ('originalFobAmount' in payload) {
    const raworiginalFobAmount = payload.originalFobAmount
    if (raworiginalFobAmount === undefined || raworiginalFobAmount === null || raworiginalFobAmount === '') {
      delete payload.originalFobAmount
    } else {
      const numoriginalFobAmount = typeof raworiginalFobAmount === 'number' ? raworiginalFobAmount : Number(raworiginalFobAmount)
      if (Number.isFinite(numoriginalFobAmount)) payload.originalFobAmount = numoriginalFobAmount
      else delete payload.originalFobAmount
    }
  }
  if ('localFobAmount' in payload) {
    const rawlocalFobAmount = payload.localFobAmount
    if (rawlocalFobAmount === undefined || rawlocalFobAmount === null || rawlocalFobAmount === '') {
      delete payload.localFobAmount
    } else {
      const numlocalFobAmount = typeof rawlocalFobAmount === 'number' ? rawlocalFobAmount : Number(rawlocalFobAmount)
      if (Number.isFinite(numlocalFobAmount)) payload.localFobAmount = numlocalFobAmount
      else delete payload.localFobAmount
    }
  }
  if ('localMovingPrice' in payload) {
    const rawlocalMovingPrice = payload.localMovingPrice
    if (rawlocalMovingPrice === undefined || rawlocalMovingPrice === null || rawlocalMovingPrice === '') {
      delete payload.localMovingPrice
    } else {
      const numlocalMovingPrice = typeof rawlocalMovingPrice === 'number' ? rawlocalMovingPrice : Number(rawlocalMovingPrice)
      if (Number.isFinite(numlocalMovingPrice)) payload.localMovingPrice = numlocalMovingPrice
      else delete payload.localMovingPrice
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
  if ('exchangeRate' in payload) {
    const rawexchangeRate = payload.exchangeRate
    if (rawexchangeRate === undefined || rawexchangeRate === null || rawexchangeRate === '') {
      delete payload.exchangeRate
    } else {
      const numexchangeRate = typeof rawexchangeRate === 'number' ? rawexchangeRate : Number(rawexchangeRate)
      if (Number.isFinite(numexchangeRate)) payload.exchangeRate = numexchangeRate
      else delete payload.exchangeRate
    }
  }
  if ('localGrossProfitAmount' in payload) {
    const rawlocalGrossProfitAmount = payload.localGrossProfitAmount
    if (rawlocalGrossProfitAmount === undefined || rawlocalGrossProfitAmount === null || rawlocalGrossProfitAmount === '') {
      delete payload.localGrossProfitAmount
    } else {
      const numlocalGrossProfitAmount = typeof rawlocalGrossProfitAmount === 'number' ? rawlocalGrossProfitAmount : Number(rawlocalGrossProfitAmount)
      if (Number.isFinite(numlocalGrossProfitAmount)) payload.localGrossProfitAmount = numlocalGrossProfitAmount
      else delete payload.localGrossProfitAmount
    }
  }
  if ('localGrossProfitRate' in payload) {
    const rawlocalGrossProfitRate = payload.localGrossProfitRate
    if (rawlocalGrossProfitRate === undefined || rawlocalGrossProfitRate === null || rawlocalGrossProfitRate === '') {
      delete payload.localGrossProfitRate
    } else {
      const numlocalGrossProfitRate = typeof rawlocalGrossProfitRate === 'number' ? rawlocalGrossProfitRate : Number(rawlocalGrossProfitRate)
      if (Number.isFinite(numlocalGrossProfitRate)) payload.localGrossProfitRate = numlocalGrossProfitRate
      else delete payload.localGrossProfitRate
    }
  }
  if ('originalFobLocalAmount' in payload) {
    const raworiginalFobLocalAmount = payload.originalFobLocalAmount
    if (raworiginalFobLocalAmount === undefined || raworiginalFobLocalAmount === null || raworiginalFobLocalAmount === '') {
      delete payload.originalFobLocalAmount
    } else {
      const numoriginalFobLocalAmount = typeof raworiginalFobLocalAmount === 'number' ? raworiginalFobLocalAmount : Number(raworiginalFobLocalAmount)
      if (Number.isFinite(numoriginalFobLocalAmount)) payload.originalFobLocalAmount = numoriginalFobLocalAmount
      else delete payload.originalFobLocalAmount
    }
  }
  if ('originalGrossProfitAmount' in payload) {
    const raworiginalGrossProfitAmount = payload.originalGrossProfitAmount
    if (raworiginalGrossProfitAmount === undefined || raworiginalGrossProfitAmount === null || raworiginalGrossProfitAmount === '') {
      delete payload.originalGrossProfitAmount
    } else {
      const numoriginalGrossProfitAmount = typeof raworiginalGrossProfitAmount === 'number' ? raworiginalGrossProfitAmount : Number(raworiginalGrossProfitAmount)
      if (Number.isFinite(numoriginalGrossProfitAmount)) payload.originalGrossProfitAmount = numoriginalGrossProfitAmount
      else delete payload.originalGrossProfitAmount
    }
  }
  if ('originalGrossProfitRate' in payload) {
    const raworiginalGrossProfitRate = payload.originalGrossProfitRate
    if (raworiginalGrossProfitRate === undefined || raworiginalGrossProfitRate === null || raworiginalGrossProfitRate === '') {
      delete payload.originalGrossProfitRate
    } else {
      const numoriginalGrossProfitRate = typeof raworiginalGrossProfitRate === 'number' ? raworiginalGrossProfitRate : Number(raworiginalGrossProfitRate)
      if (Number.isFinite(numoriginalGrossProfitRate)) payload.originalGrossProfitRate = numoriginalGrossProfitRate
      else delete payload.originalGrossProfitRate
    }
  }
  if ('combinedGrossProfitAmount' in payload) {
    const rawcombinedGrossProfitAmount = payload.combinedGrossProfitAmount
    if (rawcombinedGrossProfitAmount === undefined || rawcombinedGrossProfitAmount === null || rawcombinedGrossProfitAmount === '') {
      delete payload.combinedGrossProfitAmount
    } else {
      const numcombinedGrossProfitAmount = typeof rawcombinedGrossProfitAmount === 'number' ? rawcombinedGrossProfitAmount : Number(rawcombinedGrossProfitAmount)
      if (Number.isFinite(numcombinedGrossProfitAmount)) payload.combinedGrossProfitAmount = numcombinedGrossProfitAmount
      else delete payload.combinedGrossProfitAmount
    }
  }
  if ('combinedGrossProfitRate' in payload) {
    const rawcombinedGrossProfitRate = payload.combinedGrossProfitRate
    if (rawcombinedGrossProfitRate === undefined || rawcombinedGrossProfitRate === null || rawcombinedGrossProfitRate === '') {
      delete payload.combinedGrossProfitRate
    } else {
      const numcombinedGrossProfitRate = typeof rawcombinedGrossProfitRate === 'number' ? rawcombinedGrossProfitRate : Number(rawcombinedGrossProfitRate)
      if (Number.isFinite(numcombinedGrossProfitRate)) payload.combinedGrossProfitRate = numcombinedGrossProfitRate
      else delete payload.combinedGrossProfitRate
    }
  }
  if ('previousGrossProfitAmount' in payload) {
    const rawpreviousGrossProfitAmount = payload.previousGrossProfitAmount
    if (rawpreviousGrossProfitAmount === undefined || rawpreviousGrossProfitAmount === null || rawpreviousGrossProfitAmount === '') {
      delete payload.previousGrossProfitAmount
    } else {
      const numpreviousGrossProfitAmount = typeof rawpreviousGrossProfitAmount === 'number' ? rawpreviousGrossProfitAmount : Number(rawpreviousGrossProfitAmount)
      if (Number.isFinite(numpreviousGrossProfitAmount)) payload.previousGrossProfitAmount = numpreviousGrossProfitAmount
      else delete payload.previousGrossProfitAmount
    }
  }
  if ('periodChangeAmount' in payload) {
    const rawperiodChangeAmount = payload.periodChangeAmount
    if (rawperiodChangeAmount === undefined || rawperiodChangeAmount === null || rawperiodChangeAmount === '') {
      delete payload.periodChangeAmount
    } else {
      const numperiodChangeAmount = typeof rawperiodChangeAmount === 'number' ? rawperiodChangeAmount : Number(rawperiodChangeAmount)
      if (Number.isFinite(numperiodChangeAmount)) payload.periodChangeAmount = numperiodChangeAmount
      else delete payload.periodChangeAmount
    }
  }
  if ('bomCost' in payload) {
    const rawbomCost = payload.bomCost
    if (rawbomCost === undefined || rawbomCost === null || rawbomCost === '') {
      delete payload.bomCost
    } else {
      const numbomCost = typeof rawbomCost === 'number' ? rawbomCost : Number(rawbomCost)
      if (Number.isFinite(numbomCost)) payload.bomCost = numbomCost
      else delete payload.bomCost
    }
  }
  if ('currentMonthFcQuantity' in payload) {
    const rawcurrentMonthFcQuantity = payload.currentMonthFcQuantity
    if (rawcurrentMonthFcQuantity === undefined || rawcurrentMonthFcQuantity === null || rawcurrentMonthFcQuantity === '') {
      delete payload.currentMonthFcQuantity
    } else {
      const numcurrentMonthFcQuantity = typeof rawcurrentMonthFcQuantity === 'number' ? rawcurrentMonthFcQuantity : Number(rawcurrentMonthFcQuantity)
      if (Number.isFinite(numcurrentMonthFcQuantity)) payload.currentMonthFcQuantity = numcurrentMonthFcQuantity
      else delete payload.currentMonthFcQuantity
    }
  }
  if ('remainingFcQuantity' in payload) {
    const rawremainingFcQuantity = payload.remainingFcQuantity
    if (rawremainingFcQuantity === undefined || rawremainingFcQuantity === null || rawremainingFcQuantity === '') {
      delete payload.remainingFcQuantity
    } else {
      const numremainingFcQuantity = typeof rawremainingFcQuantity === 'number' ? rawremainingFcQuantity : Number(rawremainingFcQuantity)
      if (Number.isFinite(numremainingFcQuantity)) payload.remainingFcQuantity = numremainingFcQuantity
      else delete payload.remainingFcQuantity
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.salesGrossProfitId) {
    payload.salesGrossProfitId = props.formData.salesGrossProfitId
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
  applyScopeDefaults(formState, !props.formData?.salesGrossProfitId)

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
