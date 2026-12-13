<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/bom/material-cost/components -->
<!-- 文件名称：BomMaterialCostLineForm.vue -->
<!-- 功能描述：BOM 物料成本汇总表子表 bomMaterialCostLine 独立 CRUD 弹窗表单；defineExpose validate/getValues/resetFields。由 generate-vue-header-line-from-api.cjs 生成，风格与主表 *Form 一致 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form material-cost-line-form flex flex-col min-h-0"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="material-cost-line-form-tabs"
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
                :label="pi.label('bomLevel')"
                name="bomLevel"
              >
                <a-input
                  v-model:value="formState.bomLevel"
                  :placeholder="pi.ph('bomLevel')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('bomItemCode')"
                name="bomItemCode"
              >
                <a-input
                  v-model:value="formState.bomItemCode"
                  :placeholder="pi.ph('bomItemCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.bomMaterialCostLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('productCode')"
                name="productCode"
              >
                <TaktSelect
                  v-model:value="formState.productCode"
                  api-url="TaktMaterialPlants/options"
                  :placeholder="pi.ph('productCode')"
                  :disabled="!!formData?.bomMaterialCostLineId"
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
            <a-col :span="24">
              <a-form-item
                :label="pi.label('productDescription')"
                name="productDescription"
              >
                <a-textarea
                  v-model:value="formState.productDescription"
                  :placeholder="pi.ph('productDescription')"
                  :rows="2"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('componentCode')"
                name="componentCode"
              >
                <TaktSelect
                  v-model:value="formState.componentCode"
                  api-url="TaktMaterialPlants/options"
                  :placeholder="pi.ph('componentCode')"
                  :disabled="!!formData?.bomMaterialCostLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('componentDescription')"
                name="componentDescription"
              >
                <a-textarea
                  v-model:value="formState.componentDescription"
                  :placeholder="pi.ph('componentDescription')"
                  :rows="2"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('componentQuantity')"
                name="componentQuantity"
              >
                <a-input-number
                  v-model:value="formState.componentQuantity"
                  :placeholder="pi.ph('componentQuantity')"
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
                :label="pi.label('batchIndicator')"
                name="batchIndicator"
              >
                <a-input
                  v-model:value="formState.batchIndicator"
                  :placeholder="pi.ph('batchIndicator')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('productionRelated')"
                name="productionRelated"
              >
                <a-input
                  v-model:value="formState.productionRelated"
                  :placeholder="pi.ph('productionRelated')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('pcbSectIndicator')"
                name="pcbSectIndicator"
              >
                <a-input
                  v-model:value="formState.pcbSectIndicator"
                  :placeholder="pi.ph('pcbSectIndicator')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('purchaseType')"
                name="purchaseType"
              >
                <a-input
                  v-model:value="formState.purchaseType"
                  :placeholder="pi.ph('purchaseType')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('specialProcurementType')"
                name="specialProcurementType"
              >
                <a-input
                  v-model:value="formState.specialProcurementType"
                  :placeholder="pi.ph('specialProcurementType')"
                  show-count
                  :maxlength="20"
                  allow-clear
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
                  :disabled="!!formData?.bomMaterialCostLineId"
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
                :label="pi.label('movingPriceUnit')"
                name="movingPriceUnit"
              >
                <a-input-number
                  v-model:value="formState.movingPriceUnit"
                  :placeholder="pi.ph('movingPriceUnit')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('movingPriceCurrencyCode')"
                name="movingPriceCurrencyCode"
              >
                <TaktSelect
                  v-model:value="formState.movingPriceCurrencyCode"
                  dict-type="accounting_financial_currency_code"
                  :placeholder="pi.ph('movingPriceCurrencyCode')"
                  :disabled="!!formData?.bomMaterialCostLineId"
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
        key="tab-2"
        :tab="t('common.page.form.tabs.basicinfo') + ' (3/4)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('standardPriceUnit')"
                name="standardPriceUnit"
              >
                <a-input-number
                  v-model:value="formState.standardPriceUnit"
                  :placeholder="pi.ph('standardPriceUnit')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('standardCurrencyCode')"
                name="standardCurrencyCode"
              >
                <TaktSelect
                  v-model:value="formState.standardCurrencyCode"
                  dict-type="accounting_financial_currency_code"
                  :placeholder="pi.ph('standardCurrencyCode')"
                  :disabled="!!formData?.bomMaterialCostLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('purchaseOrganization')"
                name="purchaseOrganization"
              >
                <a-input
                  v-model:value="formState.purchaseOrganization"
                  :placeholder="pi.ph('purchaseOrganization')"
                  show-count
                  :maxlength="20"
                  allow-clear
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
                  :disabled="!!formData?.bomMaterialCostLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('purchaseGroup')"
                name="purchaseGroup"
              >
                <TaktSelect
                  v-model:value="formState.purchaseGroup"
                  api-url="TaktPurchaseGroups/options"
                  :placeholder="pi.ph('purchaseGroup')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('netPurchasePrice')"
                name="netPurchasePrice"
              >
                <a-input-number
                  v-model:value="formState.netPurchasePrice"
                  :placeholder="pi.ph('netPurchasePrice')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('purchasePriceUnit')"
                name="purchasePriceUnit"
              >
                <a-input-number
                  v-model:value="formState.purchasePriceUnit"
                  :placeholder="pi.ph('purchasePriceUnit')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('purchaseCurrencyCode')"
                name="purchaseCurrencyCode"
              >
                <TaktSelect
                  v-model:value="formState.purchaseCurrencyCode"
                  dict-type="accounting_financial_currency_code"
                  :placeholder="pi.ph('purchaseCurrencyCode')"
                  :disabled="!!formData?.bomMaterialCostLineId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('periodCode')"
                name="periodCode"
              >
                <a-date-picker
                  v-model:value="formState.periodCode"
                  :placeholder="pi.ph('periodCode')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                  :disabled="!!formData?.bomMaterialCostLineId"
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
 * BOM 物料成本汇总表子表 bomMaterialCostLine 维护表单 · 由 generate-vue-header-line-from-api.cjs 生成
 * @module views/logistics/manufacturing/bom/material-cost/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useBomMaterialCostLineI18n } from '../composables/useMaterialCostLineI18n'

/** 实体字段 i18n */
const pi = useBomMaterialCostLineI18n()

import type { BomMaterialCostLineCreate } from '@/types/logistics/manufacturing/bom/materialCostLine.types'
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
const formFields = ["plantCode","bomLevel","bomItemCode","productCode","lineNumber","productDescription","componentCode","componentDescription","componentQuantity","batchIndicator","productionRelated","pcbSectIndicator","purchaseType","specialProcurementType","profitCenterCode","movingAveragePrice","movingPriceUnit","movingPriceCurrencyCode","standardPrice","standardPriceUnit","standardCurrencyCode","purchaseOrganization","supplierCode","purchaseGroup","netPurchasePrice","purchasePriceUnit","purchaseCurrencyCode","periodCode","costingDate","tenantCode","companyCode","cultureCode","extField","remark"]



/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<BomMaterialCostLineCreate & { bomMaterialCostLineId?: string }> | null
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
  movingPriceCurrencyCode: "CNY",
  standardCurrencyCode: "CNY",
  purchaseCurrencyCode: "CNY"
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



/** 编辑态灌入 formData；新增态恢复默认值（须含 bomMaterialCostLineId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.bomMaterialCostLineId) {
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
    if (!props.formData?.bomMaterialCostLineId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  bomLevel: [
    {
      required: true,
      message: pi.ph('bomLevel'),
      trigger: 'blur'
    }
  ],
  bomItemCode: [
    {
      required: true,
      message: pi.ph('bomItemCode'),
      trigger: 'blur'
    }
  ],
  productCode: [
    {
      required: true,
      message: pi.ph('productCode'),
      trigger: 'change'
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
  productDescription: [
    {
      required: true,
      message: pi.ph('productDescription'),
      trigger: 'blur'
    }
  ],
  componentCode: [
    {
      required: true,
      message: pi.ph('componentCode'),
      trigger: 'change'
    }
  ],
  componentDescription: [
    {
      required: true,
      message: pi.ph('componentDescription'),
      trigger: 'blur'
    }
  ],
  componentQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('componentQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('componentQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  purchaseType: [
    {
      required: true,
      message: pi.ph('purchaseType'),
      trigger: 'blur'
    }
  ],
  profitCenterCode: [
    {
      required: true,
      message: pi.ph('profitCenterCode'),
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
  movingPriceUnit: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('movingPriceUnit'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('movingPriceUnit'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  movingPriceCurrencyCode: [
    {
      required: true,
      message: pi.ph('movingPriceCurrencyCode'),
      trigger: 'change'
    }
  ],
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
  standardPriceUnit: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('standardPriceUnit'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('standardPriceUnit'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  standardCurrencyCode: [
    {
      required: true,
      message: pi.ph('standardCurrencyCode'),
      trigger: 'change'
    }
  ],
  purchaseOrganization: [
    {
      required: true,
      message: pi.ph('purchaseOrganization'),
      trigger: 'blur'
    }
  ],
  purchaseGroup: [
    {
      required: true,
      message: pi.ph('purchaseGroup'),
      trigger: 'change'
    }
  ],
  supplierCode: [
    {
      required: true,
      message: pi.ph('supplierCode'),
      trigger: 'change'
    }
  ],
  netPurchasePrice: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('netPurchasePrice'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('netPurchasePrice'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  purchasePriceUnit: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('purchasePriceUnit'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('purchasePriceUnit'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  purchaseCurrencyCode: [
    {
      required: true,
      message: pi.ph('purchaseCurrencyCode'),
      trigger: 'change'
    }
  ],
  periodCode: [
    {
      required: true,
      message: pi.ph('periodCode'),
      trigger: 'change'
    }
  ],
  costingDate: [
    {
      required: true,
      message: pi.ph('costingDate'),
      trigger: 'change'
    }
  ],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  return formState
}

/** 映射为 Create/Update DTO（含主表外键 bomMaterialCostHeaderId） */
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
  if ('componentQuantity' in payload) {
    const rawcomponentQuantity = payload.componentQuantity
    if (rawcomponentQuantity === undefined || rawcomponentQuantity === null || rawcomponentQuantity === '') {
      delete payload.componentQuantity
    } else {
      const numcomponentQuantity = typeof rawcomponentQuantity === 'number' ? rawcomponentQuantity : Number(rawcomponentQuantity)
      if (Number.isFinite(numcomponentQuantity)) payload.componentQuantity = numcomponentQuantity
      else delete payload.componentQuantity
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
  if ('movingPriceUnit' in payload) {
    const rawmovingPriceUnit = payload.movingPriceUnit
    if (rawmovingPriceUnit === undefined || rawmovingPriceUnit === null || rawmovingPriceUnit === '') {
      delete payload.movingPriceUnit
    } else {
      const nummovingPriceUnit = typeof rawmovingPriceUnit === 'number' ? rawmovingPriceUnit : Number(rawmovingPriceUnit)
      if (Number.isFinite(nummovingPriceUnit)) payload.movingPriceUnit = nummovingPriceUnit
      else delete payload.movingPriceUnit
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
  if ('standardPriceUnit' in payload) {
    const rawstandardPriceUnit = payload.standardPriceUnit
    if (rawstandardPriceUnit === undefined || rawstandardPriceUnit === null || rawstandardPriceUnit === '') {
      delete payload.standardPriceUnit
    } else {
      const numstandardPriceUnit = typeof rawstandardPriceUnit === 'number' ? rawstandardPriceUnit : Number(rawstandardPriceUnit)
      if (Number.isFinite(numstandardPriceUnit)) payload.standardPriceUnit = numstandardPriceUnit
      else delete payload.standardPriceUnit
    }
  }
  if ('netPurchasePrice' in payload) {
    const rawnetPurchasePrice = payload.netPurchasePrice
    if (rawnetPurchasePrice === undefined || rawnetPurchasePrice === null || rawnetPurchasePrice === '') {
      delete payload.netPurchasePrice
    } else {
      const numnetPurchasePrice = typeof rawnetPurchasePrice === 'number' ? rawnetPurchasePrice : Number(rawnetPurchasePrice)
      if (Number.isFinite(numnetPurchasePrice)) payload.netPurchasePrice = numnetPurchasePrice
      else delete payload.netPurchasePrice
    }
  }
  if ('purchasePriceUnit' in payload) {
    const rawpurchasePriceUnit = payload.purchasePriceUnit
    if (rawpurchasePriceUnit === undefined || rawpurchasePriceUnit === null || rawpurchasePriceUnit === '') {
      delete payload.purchasePriceUnit
    } else {
      const numpurchasePriceUnit = typeof rawpurchasePriceUnit === 'number' ? rawpurchasePriceUnit : Number(rawpurchasePriceUnit)
      if (Number.isFinite(numpurchasePriceUnit)) payload.purchasePriceUnit = numpurchasePriceUnit
      else delete payload.purchasePriceUnit
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.bomMaterialCostLineId) {
    payload.bomMaterialCostLineId = props.formData.bomMaterialCostLineId
    delete payload.numberingRuleCode
  }
  payload.bomMaterialCostHeaderId = props.masterId
  // 主表冗余码/名：左侧选中行回填（后端 Stamp 仍按主表 FK 兜底；不限人事）
  const masterRow = props.masterRow as Record<string, unknown> | null | undefined
  if (masterRow) {
    const masterCode = masterRow.bomMaterialCostHeaderCode ?? masterRow.BomMaterialCostHeaderCode
    const masterName = masterRow.bomMaterialCostHeaderName ?? masterRow.BomMaterialCostHeaderName
    if (masterCode != null && masterCode !== '' && !payload.bomMaterialCostHeaderCode) {
      payload.bomMaterialCostHeaderCode = masterCode
    }
    if (masterName != null && masterName !== '' && !payload.bomMaterialCostHeaderName) {
      payload.bomMaterialCostHeaderName = masterName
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
  if (!props.formData?.bomMaterialCostLineId) {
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
