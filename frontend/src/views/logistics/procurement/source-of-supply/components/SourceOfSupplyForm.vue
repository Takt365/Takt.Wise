<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/procurement/source-of-supply/components -->
<!-- 文件名称：SourceOfSupplyForm.vue -->
<!-- 功能描述：货源清单实体维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
      class="source-of-supply-form-tabs"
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
                :label="pi.label('materialCode')"
                name="materialCode"
              >
                <TaktSelect
                  v-model:value="formState.materialCode"
                  api-url="TaktMaterialPlants/options"
                  :placeholder="pi.ph('materialCode')"
                  :disabled="!!formData?.sourceOfSupplyId"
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
                  :disabled="!!formData?.sourceOfSupplyId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('fixedSupplier')"
                name="fixedSupplier"
              >
                <TaktSelect
                  v-model:value="formState.fixedSupplier"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('fixedSupplier')"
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
                :label="pi.label('purchasingOrganization')"
                name="purchasingOrganization"
              >
                <TaktSelect
                  v-model:value="formState.purchasingOrganization"
                  api-url="TaktPlants/options"
                  :placeholder="pi.ph('purchasingOrganization')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('purchasingDocumentCategory')"
                name="purchasingDocumentCategory"
              >
                <a-input
                  v-model:value="formState.purchasingDocumentCategory"
                  :placeholder="pi.ph('purchasingDocumentCategory')"
                  show-count
                  :maxlength="1"
                  allow-clear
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
                :label="pi.label('controlIndicator')"
                name="controlIndicator"
              >
                <TaktSelect
                  v-model:value="formState.controlIndicator"
                  dict-type="logistics_procurement_control_indicator"
                  :placeholder="pi.ph('controlIndicator')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialPlanning')"
                name="materialPlanning"
              >
                <TaktSelect
                  v-model:value="formState.materialPlanning"
                  dict-type="logistics_procurement_material_planning"
                  :placeholder="pi.ph('materialPlanning')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('orderUnit')"
                name="orderUnit"
              >
                <TaktSelect
                  v-model:value="formState.orderUnit"
                  dict-type="logistics_materials_unit_of_measure_code"
                  :placeholder="pi.ph('orderUnit')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('logicalSystem')"
                name="logicalSystem"
              >
                <a-input
                  v-model:value="formState.logicalSystem"
                  :placeholder="pi.ph('logicalSystem')"
                  show-count
                  :maxlength="10"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('specialStock')"
                name="specialStock"
              >
                <TaktSelect
                  v-model:value="formState.specialStock"
                  dict-type="logistics_materials_special_stock_type"
                  :placeholder="pi.ph('specialStock')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('centralContractCode')"
                name="centralContractCode"
              >
                <a-input
                  v-model:value="formState.centralContractCode"
                  :placeholder="pi.ph('centralContractCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.sourceOfSupplyId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('centralContractItem')"
                name="centralContractItem"
              >
                <a-input
                  v-model:value="formState.centralContractItem"
                  :placeholder="pi.ph('centralContractItem')"
                  show-count
                  :maxlength="5"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('fixedSupplyingPlant')"
                name="fixedSupplyingPlant"
              >
                <TaktSelect
                  v-model:value="formState.fixedSupplyingPlant"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('fixedSupplyingPlant')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('mpnMaterialCode')"
                name="mpnMaterialCode"
              >
                <a-input
                  v-model:value="formState.mpnMaterialCode"
                  :placeholder="pi.ph('mpnMaterialCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.sourceOfSupplyId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('isBlocked')"
                name="isBlocked"
              >
                <TaktSelect
                  v-model:value="formState.isBlocked"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('isBlocked')"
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
                :label="pi.label('agreementCode')"
                name="agreementCode"
              >
                <a-input
                  v-model:value="formState.agreementCode"
                  :placeholder="pi.ph('agreementCode')"
                  show-count
                  :maxlength="20"
                  allow-clear
                  :disabled="!!formData?.sourceOfSupplyId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('agreementItem')"
                name="agreementItem"
              >
                <a-input
                  v-model:value="formState.agreementItem"
                  :placeholder="pi.ph('agreementItem')"
                  show-count
                  :maxlength="5"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('fixedAgreementTerms')"
                name="fixedAgreementTerms"
              >
                <TaktSelect
                  v-model:value="formState.fixedAgreementTerms"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('fixedAgreementTerms')"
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
 * Takt货源清单实体维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/procurement/source-of-supply/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useSourceOfSupplyI18n } from '../composables/useSourceOfSupplyI18n'

/** 实体字段 i18n */
const pi = useSourceOfSupplyI18n()
import type { SourceOfSupplyCreate } from '@/types/logistics/procurement/sourceOfSupply.types'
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
  formData?: Partial<SourceOfSupplyCreate & { sourceOfSupplyId?: string }> | null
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
  validTo: '9999-12-31',
  lineNumber: 0,
  fixedSupplier: 0,
  controlIndicator: 0,
  materialPlanning: 0,
  specialStock: " ",
  fixedSupplyingPlant: 0,
  isBlocked: 0,
  fixedAgreementTerms: 0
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



/** 编辑态灌入 formData；新增态恢复默认值（须含 sourceOfSupplyId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.sourceOfSupplyId) {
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
    if (!props.formData?.sourceOfSupplyId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  materialCode: [
    {
      required: true,
      message: pi.ph('materialCode'),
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
  supplierCode: [
    {
      required: true,
      message: pi.ph('supplierCode'),
      trigger: 'change'
    }
  ],
  fixedSupplier: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('fixedSupplier'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('fixedSupplier'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  validFrom: [
    {
      required: true,
      message: pi.ph('validFrom'),
      trigger: 'change'
    }
  ],
  validTo: [
    {
      required: true,
      message: pi.ph('validTo'),
      trigger: 'change'
    }
  ],
  controlIndicator: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('controlIndicator'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('controlIndicator'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  materialPlanning: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('materialPlanning'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('materialPlanning'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  fixedSupplyingPlant: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('fixedSupplyingPlant'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('fixedSupplyingPlant'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  isBlocked: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('isBlocked'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('isBlocked'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  fixedAgreementTerms: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('fixedAgreementTerms'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('fixedAgreementTerms'))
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
  if ('fixedSupplier' in payload) {
    const rawfixedSupplier = payload.fixedSupplier
    if (rawfixedSupplier === undefined || rawfixedSupplier === null || rawfixedSupplier === '') {
      delete payload.fixedSupplier
    } else {
      const numfixedSupplier = typeof rawfixedSupplier === 'number' ? rawfixedSupplier : Number(rawfixedSupplier)
      if (Number.isFinite(numfixedSupplier)) payload.fixedSupplier = numfixedSupplier
      else delete payload.fixedSupplier
    }
  }
  if ('controlIndicator' in payload) {
    const rawcontrolIndicator = payload.controlIndicator
    if (rawcontrolIndicator === undefined || rawcontrolIndicator === null || rawcontrolIndicator === '') {
      delete payload.controlIndicator
    } else {
      const numcontrolIndicator = typeof rawcontrolIndicator === 'number' ? rawcontrolIndicator : Number(rawcontrolIndicator)
      if (Number.isFinite(numcontrolIndicator)) payload.controlIndicator = numcontrolIndicator
      else delete payload.controlIndicator
    }
  }
  if ('materialPlanning' in payload) {
    const rawmaterialPlanning = payload.materialPlanning
    if (rawmaterialPlanning === undefined || rawmaterialPlanning === null || rawmaterialPlanning === '') {
      delete payload.materialPlanning
    } else {
      const nummaterialPlanning = typeof rawmaterialPlanning === 'number' ? rawmaterialPlanning : Number(rawmaterialPlanning)
      if (Number.isFinite(nummaterialPlanning)) payload.materialPlanning = nummaterialPlanning
      else delete payload.materialPlanning
    }
  }
  if ('fixedSupplyingPlant' in payload) {
    const rawfixedSupplyingPlant = payload.fixedSupplyingPlant
    if (rawfixedSupplyingPlant === undefined || rawfixedSupplyingPlant === null || rawfixedSupplyingPlant === '') {
      delete payload.fixedSupplyingPlant
    } else {
      const numfixedSupplyingPlant = typeof rawfixedSupplyingPlant === 'number' ? rawfixedSupplyingPlant : Number(rawfixedSupplyingPlant)
      if (Number.isFinite(numfixedSupplyingPlant)) payload.fixedSupplyingPlant = numfixedSupplyingPlant
      else delete payload.fixedSupplyingPlant
    }
  }
  if ('isBlocked' in payload) {
    const rawisBlocked = payload.isBlocked
    if (rawisBlocked === undefined || rawisBlocked === null || rawisBlocked === '') {
      delete payload.isBlocked
    } else {
      const numisBlocked = typeof rawisBlocked === 'number' ? rawisBlocked : Number(rawisBlocked)
      if (Number.isFinite(numisBlocked)) payload.isBlocked = numisBlocked
      else delete payload.isBlocked
    }
  }
  if ('fixedAgreementTerms' in payload) {
    const rawfixedAgreementTerms = payload.fixedAgreementTerms
    if (rawfixedAgreementTerms === undefined || rawfixedAgreementTerms === null || rawfixedAgreementTerms === '') {
      delete payload.fixedAgreementTerms
    } else {
      const numfixedAgreementTerms = typeof rawfixedAgreementTerms === 'number' ? rawfixedAgreementTerms : Number(rawfixedAgreementTerms)
      if (Number.isFinite(numfixedAgreementTerms)) payload.fixedAgreementTerms = numfixedAgreementTerms
      else delete payload.fixedAgreementTerms
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.sourceOfSupplyId) {
    payload.sourceOfSupplyId = props.formData.sourceOfSupplyId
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
  applyScopeDefaults(formState, !props.formData?.sourceOfSupplyId)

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
