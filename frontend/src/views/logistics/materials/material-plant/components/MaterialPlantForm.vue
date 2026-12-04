<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/materials/material-plant/components -->
<!-- 文件名称：MaterialPlantForm.vue -->
<!-- 功能描述：工厂物料实体 <para>业务唯一键维护弹窗内嵌表单。由 generate-vue-crud-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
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
      class="material-plant-form-tabs"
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
                :label="pi.label('materialCode')"
                name="materialCode"
              >
                <TaktSelect
                  v-model:value="formState.materialCode"
                  api-url="TaktGeneralMaterials/options"
                  :placeholder="pi.ph('materialCode')"
                  :disabled="!!formData?.materialPlantId"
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
                  show-count
                  :maxlength="70"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('industrySector')"
                name="industrySector"
              >
                <TaktSelect
                  v-model:value="formState.industrySector"
                  dict-type="logistics_materials_industry_sector"
                  :placeholder="pi.ph('industrySector')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialHierarchy')"
                name="materialHierarchy"
              >
                <a-input
                  v-model:value="formState.materialHierarchy"
                  :placeholder="pi.ph('materialHierarchy')"
                  show-count
                  :maxlength="200"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialGroup')"
                name="materialGroup"
              >
                <TaktSelect
                  v-model:value="formState.materialGroup"
                  api-url="TaktMaterialGroups/options"
                  :placeholder="pi.ph('materialGroup')"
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
                :label="pi.label('purchaseType')"
                name="purchaseType"
              >
                <TaktSelect
                  v-model:value="formState.purchaseType"
                  dict-type="logistics_procurement_type"
                  :placeholder="pi.ph('purchaseType')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('specialProcurement')"
                name="specialProcurement"
              >
                <TaktSelect
                  v-model:value="formState.specialProcurement"
                  dict-type="logistics_procurement_special_procurement_type"
                  :placeholder="pi.ph('specialProcurement')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('isBulk')"
                name="isBulk"
              >
                <TaktSelect
                  v-model:value="formState.isBulk"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('isBulk')"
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
                :label="pi.label('roundingValue')"
                name="roundingValue"
              >
                <a-input-number
                  v-model:value="formState.roundingValue"
                  :placeholder="pi.ph('roundingValue')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('plannedDeliveryTimeDays')"
                name="plannedDeliveryTimeDays"
              >
                <a-input-number
                  v-model:value="formState.plannedDeliveryTimeDays"
                  :placeholder="pi.ph('plannedDeliveryTimeDays')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('inHouseProductionDays')"
                name="inHouseProductionDays"
              >
                <a-input-number
                  v-model:value="formState.inHouseProductionDays"
                  :placeholder="pi.ph('inHouseProductionDays')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('manufacturer')"
                name="manufacturer"
              >
                <TaktSelect
                  v-model:value="formState.manufacturer"
                  api-url="TaktSuppliers/options"
                  :placeholder="pi.ph('manufacturer')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('manufacturerMaterialCode')"
                name="manufacturerMaterialCode"
              >
                <TaktSelect
                  v-model:value="formState.manufacturerMaterialCode"
                  api-url="TaktManufacturerMaterials/options"
                  :placeholder="pi.ph('manufacturerMaterialCode')"
                  :disabled="!!formData?.materialPlantId"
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
                :label="pi.label('currencyCode')"
                name="currencyCode"
              >
                <TaktSelect
                  v-model:value="formState.currencyCode"
                  dict-type="accounting_financial_currency_code"
                  :placeholder="pi.ph('currencyCode')"
                  :disabled="!!formData?.materialPlantId"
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
                :label="pi.label('valuation')"
                name="valuation"
              >
                <TaktSelect
                  v-model:value="formState.valuation"
                  dict-type="logistics_materials_valuation_class"
                  :placeholder="pi.ph('valuation')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('movingPrice')"
                name="movingPrice"
              >
                <a-input-number
                  v-model:value="formState.movingPrice"
                  :placeholder="pi.ph('movingPrice')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('differenceCode')"
                name="differenceCode"
              >
                <a-input
                  v-model:value="formState.differenceCode"
                  :placeholder="pi.ph('differenceCode')"
                  show-count
                  :maxlength="6"
                  allow-clear
                  :disabled="!!formData?.materialPlantId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('profitCenter')"
                name="profitCenter"
              >
                <TaktSelect
                  v-model:value="formState.profitCenter"
                  api-url="TaktProfitCenters/options"
                  :placeholder="pi.ph('profitCenter')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('currentStock')"
                name="currentStock"
              >
                <a-input-number
                  v-model:value="formState.currentStock"
                  :placeholder="pi.ph('currentStock')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('productionWarehouseCode')"
                name="productionWarehouseCode"
              >
                <TaktSelect
                  v-model:value="formState.productionWarehouseCode"
                  api-url="TaktWarehouseHeaders/options"
                  :placeholder="pi.ph('productionWarehouseCode')"
                  :disabled="!!formData?.materialPlantId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('purchasingWarehouseCode')"
                name="purchasingWarehouseCode"
              >
                <TaktSelect
                  v-model:value="formState.purchasingWarehouseCode"
                  api-url="TaktWarehouseHeaders/options"
                  :placeholder="pi.ph('purchasingWarehouseCode')"
                  :disabled="!!formData?.materialPlantId"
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
                :label="pi.label('binLocation')"
                name="binLocation"
              >
                <TaktSelect
                  v-model:value="formState.binLocation"
                  api-url="TaktWarehouseBinLocations/options"
                  :placeholder="pi.ph('binLocation')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('requiresInspection')"
                name="requiresInspection"
              >
                <TaktSelect
                  v-model:value="formState.requiresInspection"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('requiresInspection')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('isBatch')"
                name="isBatch"
              >
                <TaktSelect
                  v-model:value="formState.isBatch"
                  dict-type="sys_yes_no"
                  :placeholder="pi.ph('isBatch')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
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
            <a-col :span="24">
              <a-form-item
                :label="pi.label('materialStatus')"
                name="materialStatus"
              >
                <TaktSelect
                  v-model:value="formState.materialStatus"
                  dict-type="sys_normal_disable"
                  :placeholder="pi.ph('materialStatus')"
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
 * Takt工厂物料实体 <para>业务唯一键维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/materials/material-plant/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useMaterialPlantI18n } from '../composables/useMaterialPlantI18n'

/** 实体字段 i18n */
const pi = useMaterialPlantI18n()
import type { MaterialPlantCreate } from '@/types/logistics/materials/materialPlant.types'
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
  formData?: Partial<MaterialPlantCreate & { materialPlantId?: string }> | null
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
  purchaseType: "F",
  currencyCode: "CNY",
  priceControl: "V",
  priceUnit: 1000,
  materialStatus: 1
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



/** 编辑态灌入 formData；新增态恢复默认值（须含 materialPlantId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.materialPlantId) {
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
    if (!props.formData?.materialPlantId) {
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
  industrySector: [
    {
      required: true,
      message: pi.ph('industrySector'),
      trigger: 'change'
    }
  ],
  materialGroup: [
    {
      required: true,
      message: pi.ph('materialGroup'),
      trigger: 'change'
    }
  ],
  materialType: [
    {
      required: true,
      message: pi.ph('materialType'),
      trigger: 'change'
    }
  ],
  baseUnit: [
    {
      required: true,
      message: pi.ph('baseUnit'),
      trigger: 'change'
    }
  ],
  purchaseGroup: [
    {
      required: true,
      message: pi.ph('purchaseGroup'),
      trigger: 'change'
    }
  ],
  purchaseType: [
    {
      required: true,
      message: pi.ph('purchaseType'),
      trigger: 'change'
    }
  ],
  specialProcurement: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('specialProcurement'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('specialProcurement'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  isBulk: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('isBulk'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('isBulk'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  minOrderQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('minOrderQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('minOrderQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  roundingValue: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('roundingValue'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('roundingValue'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  plannedDeliveryTimeDays: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('plannedDeliveryTimeDays'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('plannedDeliveryTimeDays'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  inHouseProductionDays: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('inHouseProductionDays'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('inHouseProductionDays'))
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
  priceControl: [
    {
      required: true,
      message: pi.ph('priceControl'),
      trigger: 'change'
    }
  ],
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
  valuation: [
    {
      required: true,
      message: pi.ph('valuation'),
      trigger: 'change'
    }
  ],
  movingPrice: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('movingPrice'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('movingPrice'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  profitCenter: [
    {
      required: true,
      message: pi.ph('profitCenter'),
      trigger: 'change'
    }
  ],
  currentStock: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('currentStock'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('currentStock'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  productionWarehouseCode: [
    {
      required: true,
      message: pi.ph('productionWarehouseCode'),
      trigger: 'change'
    }
  ],
  purchasingWarehouseCode: [
    {
      required: true,
      message: pi.ph('purchasingWarehouseCode'),
      trigger: 'change'
    }
  ],
  binLocation: [
    {
      required: true,
      message: pi.ph('binLocation'),
      trigger: 'change'
    }
  ],
  requiresInspection: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('requiresInspection'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('requiresInspection'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  isBatch: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('isBatch'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('isBatch'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  discontinuedStatus: [
    {
      required: true,
      message: pi.ph('discontinuedStatus'),
      trigger: 'change'
    }
  ],
  materialStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('materialStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('materialStatus'))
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
  if ('specialProcurement' in payload) {
    const rawspecialProcurement = payload.specialProcurement
    if (rawspecialProcurement === undefined || rawspecialProcurement === null || rawspecialProcurement === '') {
      delete payload.specialProcurement
    } else {
      const numspecialProcurement = typeof rawspecialProcurement === 'number' ? rawspecialProcurement : Number(rawspecialProcurement)
      if (Number.isFinite(numspecialProcurement)) payload.specialProcurement = numspecialProcurement
      else delete payload.specialProcurement
    }
  }
  if ('isBulk' in payload) {
    const rawisBulk = payload.isBulk
    if (rawisBulk === undefined || rawisBulk === null || rawisBulk === '') {
      delete payload.isBulk
    } else {
      const numisBulk = typeof rawisBulk === 'number' ? rawisBulk : Number(rawisBulk)
      if (Number.isFinite(numisBulk)) payload.isBulk = numisBulk
      else delete payload.isBulk
    }
  }
  if ('minOrderQuantity' in payload) {
    const rawminOrderQuantity = payload.minOrderQuantity
    if (rawminOrderQuantity === undefined || rawminOrderQuantity === null || rawminOrderQuantity === '') {
      delete payload.minOrderQuantity
    } else {
      const numminOrderQuantity = typeof rawminOrderQuantity === 'number' ? rawminOrderQuantity : Number(rawminOrderQuantity)
      if (Number.isFinite(numminOrderQuantity)) payload.minOrderQuantity = numminOrderQuantity
      else delete payload.minOrderQuantity
    }
  }
  if ('roundingValue' in payload) {
    const rawroundingValue = payload.roundingValue
    if (rawroundingValue === undefined || rawroundingValue === null || rawroundingValue === '') {
      delete payload.roundingValue
    } else {
      const numroundingValue = typeof rawroundingValue === 'number' ? rawroundingValue : Number(rawroundingValue)
      if (Number.isFinite(numroundingValue)) payload.roundingValue = numroundingValue
      else delete payload.roundingValue
    }
  }
  if ('plannedDeliveryTimeDays' in payload) {
    const rawplannedDeliveryTimeDays = payload.plannedDeliveryTimeDays
    if (rawplannedDeliveryTimeDays === undefined || rawplannedDeliveryTimeDays === null || rawplannedDeliveryTimeDays === '') {
      delete payload.plannedDeliveryTimeDays
    } else {
      const numplannedDeliveryTimeDays = typeof rawplannedDeliveryTimeDays === 'number' ? rawplannedDeliveryTimeDays : Number(rawplannedDeliveryTimeDays)
      if (Number.isFinite(numplannedDeliveryTimeDays)) payload.plannedDeliveryTimeDays = numplannedDeliveryTimeDays
      else delete payload.plannedDeliveryTimeDays
    }
  }
  if ('inHouseProductionDays' in payload) {
    const rawinHouseProductionDays = payload.inHouseProductionDays
    if (rawinHouseProductionDays === undefined || rawinHouseProductionDays === null || rawinHouseProductionDays === '') {
      delete payload.inHouseProductionDays
    } else {
      const numinHouseProductionDays = typeof rawinHouseProductionDays === 'number' ? rawinHouseProductionDays : Number(rawinHouseProductionDays)
      if (Number.isFinite(numinHouseProductionDays)) payload.inHouseProductionDays = numinHouseProductionDays
      else delete payload.inHouseProductionDays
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
  if ('movingPrice' in payload) {
    const rawmovingPrice = payload.movingPrice
    if (rawmovingPrice === undefined || rawmovingPrice === null || rawmovingPrice === '') {
      delete payload.movingPrice
    } else {
      const nummovingPrice = typeof rawmovingPrice === 'number' ? rawmovingPrice : Number(rawmovingPrice)
      if (Number.isFinite(nummovingPrice)) payload.movingPrice = nummovingPrice
      else delete payload.movingPrice
    }
  }
  if ('currentStock' in payload) {
    const rawcurrentStock = payload.currentStock
    if (rawcurrentStock === undefined || rawcurrentStock === null || rawcurrentStock === '') {
      delete payload.currentStock
    } else {
      const numcurrentStock = typeof rawcurrentStock === 'number' ? rawcurrentStock : Number(rawcurrentStock)
      if (Number.isFinite(numcurrentStock)) payload.currentStock = numcurrentStock
      else delete payload.currentStock
    }
  }
  if ('requiresInspection' in payload) {
    const rawrequiresInspection = payload.requiresInspection
    if (rawrequiresInspection === undefined || rawrequiresInspection === null || rawrequiresInspection === '') {
      delete payload.requiresInspection
    } else {
      const numrequiresInspection = typeof rawrequiresInspection === 'number' ? rawrequiresInspection : Number(rawrequiresInspection)
      if (Number.isFinite(numrequiresInspection)) payload.requiresInspection = numrequiresInspection
      else delete payload.requiresInspection
    }
  }
  if ('isBatch' in payload) {
    const rawisBatch = payload.isBatch
    if (rawisBatch === undefined || rawisBatch === null || rawisBatch === '') {
      delete payload.isBatch
    } else {
      const numisBatch = typeof rawisBatch === 'number' ? rawisBatch : Number(rawisBatch)
      if (Number.isFinite(numisBatch)) payload.isBatch = numisBatch
      else delete payload.isBatch
    }
  }
  if ('materialStatus' in payload) {
    const rawmaterialStatus = payload.materialStatus
    if (rawmaterialStatus === undefined || rawmaterialStatus === null || rawmaterialStatus === '') {
      delete payload.materialStatus
    } else {
      const nummaterialStatus = typeof rawmaterialStatus === 'number' ? rawmaterialStatus : Number(rawmaterialStatus)
      if (Number.isFinite(nummaterialStatus)) payload.materialStatus = nummaterialStatus
      else delete payload.materialStatus
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.materialPlantId) {
    payload.materialPlantId = props.formData.materialPlantId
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
  applyScopeDefaults(formState, !props.formData?.materialPlantId)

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
