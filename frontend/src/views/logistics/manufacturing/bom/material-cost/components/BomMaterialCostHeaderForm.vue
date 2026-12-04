<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/bom/material-cost/components -->
<!-- 文件名称：BomMaterialCostHeaderForm.vue -->
<!-- 功能描述：BOM 物料成本汇总表维护弹窗内嵌表单（上主下从各占约 1/2 级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form material-cost-form flex h-full min-h-0 flex-col overflow-hidden"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <!-- 上：主表（弹窗视口约 1/2） -->
    <div class="material-cost-form__master min-h-0 flex-1 overflow-hidden">
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="material-cost-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/3)'"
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
                :label="pi.label('modelCode')"
                name="modelCode"
              >
                <a-input
                  v-model:value="formState.modelCode"
                  :placeholder="pi.ph('modelCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.bomMaterialCostHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('modelMonthlyAverageCost')"
                name="modelMonthlyAverageCost"
              >
                <a-input-number
                  v-model:value="formState.modelMonthlyAverageCost"
                  :placeholder="pi.ph('modelMonthlyAverageCost')"
                  style="width: 100%"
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
                :label="pi.label('productCode')"
                name="productCode"
              >
                <TaktSelect
                  v-model:value="formState.productCode"
                  dict-type="logistics_materials_material_type"
                  :placeholder="pi.ph('productCode')"
                  :disabled="!!formData?.bomMaterialCostHeaderId"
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
                :label="pi.label('productMonthlyCost')"
                name="productMonthlyCost"
              >
                <a-input-number
                  v-model:value="formState.productMonthlyCost"
                  :placeholder="pi.ph('productMonthlyCost')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('productMonthlyCalculation')"
                name="productMonthlyCalculation"
              >
                <a-input-number
                  v-model:value="formState.productMonthlyCalculation"
                  :placeholder="pi.ph('productMonthlyCalculation')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('latestPurchaseCost')"
                name="latestPurchaseCost"
              >
                <a-input-number
                  v-model:value="formState.latestPurchaseCost"
                  :placeholder="pi.ph('latestPurchaseCost')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-1"
        :tab="t('common.page.form.tabs.basicinfo') + ' (2/3)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="24">
              <a-form-item
                :label="pi.label('standardCost')"
                name="standardCost"
              >
                <a-input-number
                  v-model:value="formState.standardCost"
                  :placeholder="pi.ph('standardCost')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('currencyCode')"
                name="currencyCode"
              >
                <TaktSelect
                  v-model:value="formState.currencyCode"
                  dict-type="accounting_financial_currency_code"
                  :placeholder="pi.ph('currencyCode')"
                  :disabled="!!formData?.bomMaterialCostHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('periodCode')"
                name="periodCode"
              >
                <a-date-picker
                  v-model:value="formState.periodCode"
                  :placeholder="pi.ph('periodCode')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                  :disabled="!!formData?.bomMaterialCostHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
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
        key="tab-2"
        :tab="t('common.page.form.tabs.basicinfo') + ' (3/3)'"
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
      class="material-cost-form__detail flex min-h-0 flex-1 flex-col overflow-hidden"
    >
    <TaktEditableTable
      ref="bomMaterialCostLineTableRef"
      v-model="childBomMaterialCostLineRows"
      :columns="bomMaterialCostLineFormColumns"
      :title="bomMaterialCostLinePi.self()"
      :add-button-entity="bomMaterialCostLinePi.self()"
      id-field="bomMaterialCostLineId"
      :default-row="createDefaultBomMaterialCostLineRow"
      :disabled="loading"
      :enable-vertical-scroll="true"
      :virtual="false"
      :scroll="{ y: detailScrollYPx }"
      section-border
      class="w-full min-h-0 min-w-0 flex-1"
    >
      <template #cell-productCode="{ record }">
        <TaktSelect
          v-model:value="record.productCode"
          api-url="TaktMaterialPlants/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="bomMaterialCostLinePi.queryPh('productCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-componentCode="{ record }">
        <TaktSelect
          v-model:value="record.componentCode"
          api-url="TaktMaterialPlants/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="bomMaterialCostLinePi.queryPh('componentCode', 'select')"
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
          :placeholder="bomMaterialCostLinePi.queryPh('profitCenterCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-movingPriceCurrencyCode="{ record }">
        <TaktSelect
          v-model:value="record.movingPriceCurrencyCode"
          dict-type="accounting_financial_currency_code"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="bomMaterialCostLinePi.ph('movingPriceCurrencyCode')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-standardCurrencyCode="{ record }">
        <TaktSelect
          v-model:value="record.standardCurrencyCode"
          dict-type="accounting_financial_currency_code"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="bomMaterialCostLinePi.ph('standardCurrencyCode')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-supplierCode="{ record }">
        <TaktSelect
          v-model:value="record.supplierCode"
          api-url="TaktSuppliers/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="bomMaterialCostLinePi.queryPh('supplierCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-purchaseGroup="{ record }">
        <TaktSelect
          v-model:value="record.purchaseGroup"
          api-url="TaktPurchaseGroups/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="bomMaterialCostLinePi.queryPh('purchaseGroup', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-purchaseCurrencyCode="{ record }">
        <TaktSelect
          v-model:value="record.purchaseCurrencyCode"
          dict-type="accounting_financial_currency_code"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="bomMaterialCostLinePi.ph('purchaseCurrencyCode')"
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
 * BOM 物料成本汇总表维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/bom/material-cost/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useBomMaterialCostHeaderI18n } from '../composables/useMaterialCostI18n'

/** 实体字段 i18n */
const pi = useBomMaterialCostHeaderI18n()

import type { BomMaterialCostHeaderCreate } from '@/types/logistics/manufacturing/bom/materialCostHeader.types'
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
/** 表单内容区高度 class（字段多时 tab-10 行） */
const formContentClass = computed(() => (formFields.length > 10 ? 'takt-form-content-rows-10' : 'takt-form-content-rows-5'))
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["tenantCode","companyCode","cultureCode","plantCode","modelCode","modelMonthlyAverageCost","materialType","productCode","productDescription","productMonthlyCost","productMonthlyCalculation","latestPurchaseCost","standardCost","currencyCode","periodCode","costingDate","extField","remark"]


import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { resolveMaxLineNumber, resolveNextDetailLineNumber } from '@/utils/taktSequence'
import { useBomMaterialCostLineI18n } from '../composables/useMaterialCostLineI18n'

const bomMaterialCostLinePi = useBomMaterialCostLineI18n()

/** 弹窗/表格内 TaktSelect 下拉挂载容器（避免 overflow 裁剪与表头列错位） */
function getSelectPopupContainer(triggerNode?: HTMLElement): HTMLElement {
  return triggerNode?.ownerDocument?.body ?? document.body
}

const childBomMaterialCostLineRows = ref<Record<string, unknown>[]>([])
/** 后端已占用子表最大行号（与 maxBomMaterialCostLineLineNumber 对齐） */
const maxBomMaterialCostLineLineNumber = ref(0)
const bomMaterialCostLineTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 是否已持久化的子表行 */
function isPersistedBomMaterialCostLineRow(row: Record<string, unknown>): boolean {
  const id = row.bomMaterialCostLineId
  if (id == null || id === '') {
    return false
  }
  return String(id) !== '0'
}

/** 同步已占用最大行号 */
function syncMaxBomMaterialCostLineLineNumber(rows?: readonly Record<string, unknown>[]) {
  const sourceRows = rows ?? (bomMaterialCostLineTableRef.value?.getRows?.() ?? childBomMaterialCostLineRows.value)
  const rowMax = resolveMaxLineNumber(sourceRows.map((row) => Number(row.lineNumber) || 0))
  maxBomMaterialCostLineLineNumber.value = Math.max(maxBomMaterialCostLineLineNumber.value, rowMax)
}

/** 分配下一可用子表行号 */
function allocateNextBomMaterialCostLineLineNumber(): number {
  const rows = bomMaterialCostLineTableRef.value?.getRows?.() ?? childBomMaterialCostLineRows.value
  const next = resolveNextDetailLineNumber(maxBomMaterialCostLineLineNumber.value, rows)
  maxBomMaterialCostLineLineNumber.value = next
  return next
}

/** 子表 bomMaterialCostLine 可编辑列 */
const bomMaterialCostLineFormColumns = computed<TaktEditableTableColumn[]>(() => [
  {
    key: 'bomLevel',
    title: bomMaterialCostLinePi.label('bomLevel'),
    editor: 'input',
    width: 140,
  },
  {
    key: 'bomItemCode',
    title: bomMaterialCostLinePi.label('bomItemCode'),
    editor: 'input',
    width: 140,
  },
  {
    key: 'productCode',
    title: bomMaterialCostLinePi.label('productCode'),
    width: 140,
  },
  {
    key: 'lineNumber',
    title: bomMaterialCostLinePi.label('lineNumber'),
    width: 140,
  },
  {
    key: 'productDescription',
    title: bomMaterialCostLinePi.label('productDescription'),
    editor: 'textarea',
    rows: 1,
    placeholder: bomMaterialCostLinePi.ph('productDescription'),
    width: 180,
  },
  {
    key: 'componentCode',
    title: bomMaterialCostLinePi.label('componentCode'),
    width: 140,
  },
  {
    key: 'componentDescription',
    title: bomMaterialCostLinePi.label('componentDescription'),
    editor: 'textarea',
    rows: 1,
    placeholder: bomMaterialCostLinePi.ph('componentDescription'),
    width: 180,
  },
  {
    key: 'componentQuantity',
    title: bomMaterialCostLinePi.label('componentQuantity'),
    width: 140,
  },
  {
    key: 'batchIndicator',
    title: bomMaterialCostLinePi.label('batchIndicator'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: bomMaterialCostLinePi.ph('batchIndicator'),
  },
  {
    key: 'productionRelated',
    title: bomMaterialCostLinePi.label('productionRelated'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: bomMaterialCostLinePi.ph('productionRelated'),
  },
  {
    key: 'pcbSectIndicator',
    title: bomMaterialCostLinePi.label('pcbSectIndicator'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: bomMaterialCostLinePi.ph('pcbSectIndicator'),
  },
  {
    key: 'purchaseType',
    title: bomMaterialCostLinePi.label('purchaseType'),
    editor: 'input',
    width: 140,
  },
  {
    key: 'specialProcurementType',
    title: bomMaterialCostLinePi.label('specialProcurementType'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: bomMaterialCostLinePi.ph('specialProcurementType'),
  },
  {
    key: 'profitCenterCode',
    title: bomMaterialCostLinePi.label('profitCenterCode'),
    width: 140,
  },
  {
    key: 'movingAveragePrice',
    title: bomMaterialCostLinePi.label('movingAveragePrice'),
    width: 140,
  },
  {
    key: 'movingPriceUnit',
    title: bomMaterialCostLinePi.label('movingPriceUnit'),
    width: 140,
  },
  {
    key: 'movingPriceCurrencyCode',
    title: bomMaterialCostLinePi.label('movingPriceCurrencyCode'),
    width: 140,
  },
  {
    key: 'standardPrice',
    title: bomMaterialCostLinePi.label('standardPrice'),
    width: 140,
  },
  {
    key: 'standardPriceUnit',
    title: bomMaterialCostLinePi.label('standardPriceUnit'),
    width: 140,
  },
  {
    key: 'standardCurrencyCode',
    title: bomMaterialCostLinePi.label('standardCurrencyCode'),
    width: 140,
  },
  {
    key: 'purchaseOrganization',
    title: bomMaterialCostLinePi.label('purchaseOrganization'),
    editor: 'input',
    width: 140,
  },
  {
    key: 'supplierCode',
    title: bomMaterialCostLinePi.label('supplierCode'),
    width: 140,
  },
  {
    key: 'purchaseGroup',
    title: bomMaterialCostLinePi.label('purchaseGroup'),
    width: 140,
  },
  {
    key: 'netPurchasePrice',
    title: bomMaterialCostLinePi.label('netPurchasePrice'),
    width: 140,
  },
  {
    key: 'purchasePriceUnit',
    title: bomMaterialCostLinePi.label('purchasePriceUnit'),
    width: 140,
  },
  {
    key: 'purchaseCurrencyCode',
    title: bomMaterialCostLinePi.label('purchaseCurrencyCode'),
    width: 140,
  },
  {
    key: 'periodCode',
    title: bomMaterialCostLinePi.label('periodCode'),
    editor: 'datePicker',
    valueFormat: 'YYYY-MM-DD',
    width: 140,
  },
  {
    key: 'costingDate',
    title: bomMaterialCostLinePi.label('costingDate'),
    editor: 'datePicker',
    valueFormat: 'YYYY-MM-DD',
    width: 140,
  },
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<BomMaterialCostHeaderCreate & { bomMaterialCostHeaderId?: string }> | null | undefined) {
  const rows_bomMaterialCostLine = readUnknownRecordList(copyUnknownRecord(val).lines)
  maxBomMaterialCostLineLineNumber.value = Number((val as { maxBomMaterialCostLineLineNumber?: number })?.maxBomMaterialCostLineLineNumber) || 0
  childBomMaterialCostLineRows.value = rows_bomMaterialCostLine
  syncMaxBomMaterialCostLineLineNumber(rows_bomMaterialCostLine)
}

function createDefaultBomMaterialCostLineRow(): Record<string, unknown> {
  return {
    bomLevel: '',
    bomItemCode: '',
    productCode: '',
    lineNumber: allocateNextBomMaterialCostLineLineNumber(),
    productDescription: '',
    componentCode: '',
    componentDescription: '',
    componentQuantity: 0,
    batchIndicator: '',
    productionRelated: '',
    pcbSectIndicator: '',
    purchaseType: '',
    specialProcurementType: '',
    profitCenterCode: '',
    movingAveragePrice: 0,
    movingPriceUnit: 0,
    movingPriceCurrencyCode: '',
    standardPrice: 0,
    standardPriceUnit: 0,
    standardCurrencyCode: '',
    purchaseOrganization: '',
    supplierCode: '',
    purchaseGroup: '',
    netPurchasePrice: 0,
    purchasePriceUnit: 0,
    purchaseCurrencyCode: '',
    periodCode: '',
    costingDate: '',
  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.bomMaterialCostHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    lines: bomMaterialCostLineTableRef.value?.getRows?.() ?? childBomMaterialCostLineRows.value.map((row) => {
      const normalized = {
        ...row,
        tenantCode: tenantStore.tenantCode,
        companyCode: tenantStore.companyCode,
        cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
        plantCode: String(formState.plantCode ?? '').trim() || tenantStore.currentCompanyRelatedPlant || userStore.userInfo?.relatedPlant || '',
        // 新增态外键须为 0；空串会导致 long 绑定 ModelState 400
        bomMaterialCostHeaderId: isUpdate ? masterId : 0,
      }
      if (isUpdate && isPersistedBomMaterialCostLineRow(row)) {
        normalized.bomMaterialCostLineId = row.bomMaterialCostLineId
      } else {
        delete normalized.bomMaterialCostLineId
      }
      return normalized
    }),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<BomMaterialCostHeaderCreate & { bomMaterialCostHeaderId?: string }> | null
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
  materialType: "ROH",
  productCode: "ROH",
  currencyCode: "CNY"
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



/** 编辑态灌入 formData；新增态恢复默认值（须含 bomMaterialCostHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.bomMaterialCostHeaderId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])
    delete next.lines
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
    if (!props.formData?.bomMaterialCostHeaderId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  modelCode: [
    {
      required: true,
      message: pi.ph('modelCode'),
      trigger: 'blur'
    }
  ],
  modelMonthlyAverageCost: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('modelMonthlyAverageCost'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('modelMonthlyAverageCost'))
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
  productCode: [
    {
      required: true,
      message: pi.ph('productCode'),
      trigger: 'change'
    }
  ],
  productDescription: [
    {
      required: true,
      message: pi.ph('productDescription'),
      trigger: 'blur'
    }
  ],
  productMonthlyCost: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('productMonthlyCost'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('productMonthlyCost'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  productMonthlyCalculation: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('productMonthlyCalculation'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('productMonthlyCalculation'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  latestPurchaseCost: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('latestPurchaseCost'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('latestPurchaseCost'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  standardCost: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('standardCost'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('standardCost'))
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
  await bomMaterialCostLineTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('modelMonthlyAverageCost' in payload) {
    const rawmodelMonthlyAverageCost = payload.modelMonthlyAverageCost
    if (rawmodelMonthlyAverageCost === undefined || rawmodelMonthlyAverageCost === null || rawmodelMonthlyAverageCost === '') {
      delete payload.modelMonthlyAverageCost
    } else {
      const nummodelMonthlyAverageCost = typeof rawmodelMonthlyAverageCost === 'number' ? rawmodelMonthlyAverageCost : Number(rawmodelMonthlyAverageCost)
      if (Number.isFinite(nummodelMonthlyAverageCost)) payload.modelMonthlyAverageCost = nummodelMonthlyAverageCost
      else delete payload.modelMonthlyAverageCost
    }
  }
  if ('productMonthlyCost' in payload) {
    const rawproductMonthlyCost = payload.productMonthlyCost
    if (rawproductMonthlyCost === undefined || rawproductMonthlyCost === null || rawproductMonthlyCost === '') {
      delete payload.productMonthlyCost
    } else {
      const numproductMonthlyCost = typeof rawproductMonthlyCost === 'number' ? rawproductMonthlyCost : Number(rawproductMonthlyCost)
      if (Number.isFinite(numproductMonthlyCost)) payload.productMonthlyCost = numproductMonthlyCost
      else delete payload.productMonthlyCost
    }
  }
  if ('productMonthlyCalculation' in payload) {
    const rawproductMonthlyCalculation = payload.productMonthlyCalculation
    if (rawproductMonthlyCalculation === undefined || rawproductMonthlyCalculation === null || rawproductMonthlyCalculation === '') {
      delete payload.productMonthlyCalculation
    } else {
      const numproductMonthlyCalculation = typeof rawproductMonthlyCalculation === 'number' ? rawproductMonthlyCalculation : Number(rawproductMonthlyCalculation)
      if (Number.isFinite(numproductMonthlyCalculation)) payload.productMonthlyCalculation = numproductMonthlyCalculation
      else delete payload.productMonthlyCalculation
    }
  }
  if ('latestPurchaseCost' in payload) {
    const rawlatestPurchaseCost = payload.latestPurchaseCost
    if (rawlatestPurchaseCost === undefined || rawlatestPurchaseCost === null || rawlatestPurchaseCost === '') {
      delete payload.latestPurchaseCost
    } else {
      const numlatestPurchaseCost = typeof rawlatestPurchaseCost === 'number' ? rawlatestPurchaseCost : Number(rawlatestPurchaseCost)
      if (Number.isFinite(numlatestPurchaseCost)) payload.latestPurchaseCost = numlatestPurchaseCost
      else delete payload.latestPurchaseCost
    }
  }
  if ('standardCost' in payload) {
    const rawstandardCost = payload.standardCost
    if (rawstandardCost === undefined || rawstandardCost === null || rawstandardCost === '') {
      delete payload.standardCost
    } else {
      const numstandardCost = typeof rawstandardCost === 'number' ? rawstandardCost : Number(rawstandardCost)
      if (Number.isFinite(numstandardCost)) payload.standardCost = numstandardCost
      else delete payload.standardCost
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.bomMaterialCostHeaderId) {
    payload.bomMaterialCostHeaderId = props.formData.bomMaterialCostHeaderId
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
  applyScopeDefaults(formState, !props.formData?.bomMaterialCostHeaderId)
  childBomMaterialCostLineRows.value = []
  bomMaterialCostLineTableRef.value?.resetRows?.()
  maxBomMaterialCostLineLineNumber.value = 0
  activeTab.value = 'tab-0'
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

<style scoped lang="css">
/* 上主下从各占弹窗 body 约 1/2；主表区内部滚动，子表用 scroll.y */
.material-cost-form__master {
  display: flex;
  flex-direction: column;
  min-height: 0;
}

/* 无 Tabs 时主表半区直接滚动 */
.material-cost-form__master > div {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.material-cost-form__master :deep(.material-cost-form-tabs.ant-tabs) {
  display: flex;
  flex: 1 1 auto;
  flex-direction: column;
  min-height: 0;
  height: 100%;
}

.material-cost-form__master :deep(.ant-tabs-nav) {
  flex-shrink: 0;
  margin-bottom: 8px;
}

.material-cost-form__master :deep(.ant-tabs-content-holder) {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.material-cost-form__master :deep(.ant-tabs-content),
.material-cost-form__master :deep(.ant-tabs-tabpane) {
  height: 100%;
}
</style>
