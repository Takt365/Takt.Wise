<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/materials/material-document/components -->
<!-- 文件名称：MaterialDocumentHeaderForm.vue -->
<!-- 功能描述：物料凭证主表实体维护弹窗内嵌表单（上主下从各占约 1/2 级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form material-document-form flex h-full min-h-0 flex-col overflow-hidden"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <!-- 上：主表（弹窗视口约 1/2） -->
    <div class="material-document-form__master min-h-0 flex-1 overflow-hidden">
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="material-document-form-tabs"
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
                :label="t('common.page.form.numberingRule')"
                name="numberingRuleCode"
              >
                <TaktSelect
                  v-model:value="formState.numberingRuleCode"
                  api-url="TaktNumberings/options"
                  :api-params="{ documentType: '物料凭证' }"
                  :placeholder="t('common.page.form.placeholder.selectonly')"
                  :disabled="!!formData?.materialDocumentHeaderId || loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialDocumentCode')"
                name="materialDocumentCode"
              >
                <a-input
                  v-model:value="formState.materialDocumentCode"
                  :placeholder="t('common.page.form.numberingCodePreview')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialDocumentYear')"
                name="materialDocumentYear"
              >
                <a-input
                  v-model:value="formState.materialDocumentYear"
                  :placeholder="pi.ph('materialDocumentYear')"
                  show-count
                  :maxlength="4"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('transactionEventType')"
                name="transactionEventType"
              >
                <TaktSelect
                  v-model:value="formState.transactionEventType"
                  dict-type="logistics_material_document_transaction_event_type"
                  :placeholder="pi.ph('transactionEventType')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('documentType')"
                name="documentType"
              >
                <TaktSelect
                  v-model:value="formState.documentType"
                  dict-type="logistics_material_document_type"
                  :placeholder="pi.ph('documentType')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('revaluationType')"
                name="revaluationType"
              >
                <a-input
                  v-model:value="formState.revaluationType"
                  :placeholder="pi.ph('revaluationType')"
                  show-count
                  :maxlength="2"
                  allow-clear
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
                :label="pi.label('referenceCode')"
                name="referenceCode"
              >
                <a-input
                  v-model:value="formState.referenceCode"
                  :placeholder="pi.ph('referenceCode')"
                  show-count
                  :maxlength="16"
                  allow-clear
                  :disabled="!!formData?.materialDocumentHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('headerText')"
                name="headerText"
              >
                <a-input
                  v-model:value="formState.headerText"
                  :placeholder="pi.ph('headerText')"
                  show-count
                  :maxlength="25"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('billOfLadingCode')"
                name="billOfLadingCode"
              >
                <a-input
                  v-model:value="formState.billOfLadingCode"
                  :placeholder="pi.ph('billOfLadingCode')"
                  show-count
                  :maxlength="16"
                  allow-clear
                  :disabled="!!formData?.materialDocumentHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('deliveryCode')"
                name="deliveryCode"
              >
                <a-input
                  v-model:value="formState.deliveryCode"
                  :placeholder="pi.ph('deliveryCode')"
                  show-count
                  :maxlength="10"
                  allow-clear
                  :disabled="!!formData?.materialDocumentHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('transactionCode')"
                name="transactionCode"
              >
                <a-input
                  v-model:value="formState.transactionCode"
                  :placeholder="pi.ph('transactionCode')"
                  show-count
                  :maxlength="40"
                  allow-clear
                  :disabled="!!formData?.materialDocumentHeaderId"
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
                  :maxlength="6"
                  allow-clear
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
      class="material-document-form__detail flex min-h-0 flex-1 flex-col overflow-hidden"
    >
    <TaktEditableTable
      ref="materialDocumentLineTableRef"
      v-model="childMaterialDocumentLineRows"
      :columns="materialDocumentLineFormColumns"
      :title="materialDocumentLinePi.self()"
      :add-button-entity="materialDocumentLinePi.self()"
      id-field="materialDocumentLineId"
      :default-row="createDefaultMaterialDocumentLineRow"
      :disabled="loading"
      :enable-vertical-scroll="true"
      :virtual="false"
      :scroll="{ y: detailScrollYPx }"
      section-border
      class="w-full min-h-0 min-w-0 flex-1"
    >
      <template #cell-movementType="{ record }">
        <TaktSelect
          v-model:value="record.movementType"
          dict-type="logistics_materials_movement_type"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="materialDocumentLinePi.ph('movementType')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-materialCode="{ record }">
        <TaktSelect
          v-model:value="record.materialCode"
          api-url="TaktMaterialPlants/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="materialDocumentLinePi.queryPh('materialCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-warehouseCode="{ record }">
        <TaktSelect
          v-model:value="record.warehouseCode"
          api-url="TaktWarehouseHeaders/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="materialDocumentLinePi.queryPh('warehouseCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-stockType="{ record }">
        <TaktSelect
          v-model:value="record.stockType"
          dict-type="logistics_stock_type"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="materialDocumentLinePi.ph('stockType')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-specialStock="{ record }">
        <TaktSelect
          v-model:value="record.specialStock"
          dict-type="logistics_materials_special_stock_type"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="materialDocumentLinePi.ph('specialStock')"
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
          :placeholder="materialDocumentLinePi.queryPh('supplierCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-customerCode="{ record }">
        <TaktSelect
          v-model:value="record.customerCode"
          api-url="TaktCustomers/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="materialDocumentLinePi.queryPh('customerCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-currencyCode="{ record }">
        <TaktSelect
          v-model:value="record.currencyCode"
          dict-type="accounting_financial_currency_code"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="materialDocumentLinePi.ph('currencyCode')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-baseUnit="{ record }">
        <TaktSelect
          v-model:value="record.baseUnit"
          dict-type="logistics_materials_unit_of_measure_code"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="materialDocumentLinePi.ph('baseUnit')"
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
          :placeholder="materialDocumentLinePi.queryPh('profitCenterCode', 'select')"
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
          :placeholder="materialDocumentLinePi.ph('isObsolete')"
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
 * Takt物料凭证主表实体维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/materials/material-document/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useMaterialDocumentHeaderI18n } from '../composables/useMaterialDocumentI18n'

/** 实体字段 i18n */
const pi = useMaterialDocumentHeaderI18n()

import type { MaterialDocumentHeaderCreate } from '@/types/logistics/materials/materialDocumentHeader.types'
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
const formFields = ["plantCode","numberingRuleCode","materialDocumentCode","materialDocumentYear","transactionEventType","documentType","revaluationType","documentDate","postingDate","referenceCode","headerText","billOfLadingCode","deliveryCode","transactionCode","postedBy","tenantCode","companyCode","cultureCode","extField","remark"]


import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { resolveNextDetailLineNumber } from '@/utils/taktSequence'
import { useMaterialDocumentLineI18n } from '../composables/useMaterialDocumentLineI18n'

const materialDocumentLinePi = useMaterialDocumentLineI18n()

/** 弹窗/表格内 TaktSelect 下拉挂载容器（避免 overflow 裁剪与表头列错位） */
function getSelectPopupContainer(triggerNode?: HTMLElement): HTMLElement {
  return triggerNode?.ownerDocument?.body ?? document.body
}

const childMaterialDocumentLineRows = ref<Record<string, unknown>[]>([])
const materialDocumentLineTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 是否已持久化的子表行 */
function isPersistedMaterialDocumentLineRow(row: Record<string, unknown>): boolean {
  const id = row.materialDocumentLineId
  if (id == null || id === '') {
    return false
  }
  return String(id) !== '0'
}

/** 分配下一可用子表行号（含作废行，仅据当前表格行递增） */
function allocateNextMaterialDocumentLineLineNumber(): number {
  const rows = materialDocumentLineTableRef.value?.getRows?.() ?? childMaterialDocumentLineRows.value
  return resolveNextDetailLineNumber(0, rows)
}

/** 子表 materialDocumentLine 可编辑列 */
const materialDocumentLineFormColumns = computed<TaktEditableTableColumn[]>(() => [
  {
    key: 'lineNumber',
    title: materialDocumentLinePi.label('lineNumber'),
    width: 140,
  },
  {
    key: 'lineId',
    title: materialDocumentLinePi.label('lineId'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('lineId'),
  },
  {
    key: 'parentLineId',
    title: materialDocumentLinePi.label('parentLineId'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('parentLineId'),
  },
  {
    key: 'lineDepth',
    title: materialDocumentLinePi.label('lineDepth'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('lineDepth'),
  },
  {
    key: 'movementType',
    title: materialDocumentLinePi.label('movementType'),
    width: 140,
  },
  {
    key: 'autoCreatedFlag',
    title: materialDocumentLinePi.label('autoCreatedFlag'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('autoCreatedFlag'),
  },
  {
    key: 'materialCode',
    title: materialDocumentLinePi.label('materialCode'),
    width: 140,
  },
  {
    key: 'warehouseCode',
    title: materialDocumentLinePi.label('warehouseCode'),
    width: 140,
  },
  {
    key: 'prodBatch',
    title: materialDocumentLinePi.label('prodBatch'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('prodBatch'),
  },
  {
    key: 'stockType',
    title: materialDocumentLinePi.label('stockType'),
    width: 140,
  },
  {
    key: 'restrictedStockFlag',
    title: materialDocumentLinePi.label('restrictedStockFlag'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('restrictedStockFlag'),
  },
  {
    key: 'specialStock',
    title: materialDocumentLinePi.label('specialStock'),
    width: 140,
  },
  {
    key: 'supplierCode',
    title: materialDocumentLinePi.label('supplierCode'),
    width: 140,
  },
  {
    key: 'customerCode',
    title: materialDocumentLinePi.label('customerCode'),
    width: 140,
  },
  {
    key: 'debitCreditIndicator',
    title: materialDocumentLinePi.label('debitCreditIndicator'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('debitCreditIndicator'),
  },
  {
    key: 'currencyCode',
    title: materialDocumentLinePi.label('currencyCode'),
    width: 140,
  },
  {
    key: 'localCurrencyAmount',
    title: materialDocumentLinePi.label('localCurrencyAmount'),
    width: 140,
  },
  {
    key: 'alternativeAmount',
    title: materialDocumentLinePi.label('alternativeAmount'),
    width: 140,
  },
  {
    key: 'quantity',
    title: materialDocumentLinePi.label('quantity'),
    width: 140,
  },
  {
    key: 'baseUnit',
    title: materialDocumentLinePi.label('baseUnit'),
    width: 140,
  },
  {
    key: 'entryQuantity',
    title: materialDocumentLinePi.label('entryQuantity'),
    width: 140,
  },
  {
    key: 'entryUnit',
    title: materialDocumentLinePi.label('entryUnit'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('entryUnit'),
  },
  {
    key: 'poPriceQuantity',
    title: materialDocumentLinePi.label('poPriceQuantity'),
    width: 140,
  },
  {
    key: 'poPriceUnit',
    title: materialDocumentLinePi.label('poPriceUnit'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('poPriceUnit'),
  },
  {
    key: 'purchaseOrderCode',
    title: materialDocumentLinePi.label('purchaseOrderCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('purchaseOrderCode'),
  },
  {
    key: 'purchaseOrderLine',
    title: materialDocumentLinePi.label('purchaseOrderLine'),
    width: 140,
  },
  {
    key: 'referenceDocumentYear',
    title: materialDocumentLinePi.label('referenceDocumentYear'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('referenceDocumentYear'),
  },
  {
    key: 'referenceDocumentCode',
    title: materialDocumentLinePi.label('referenceDocumentCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('referenceDocumentCode'),
  },
  {
    key: 'referenceDocumentItem',
    title: materialDocumentLinePi.label('referenceDocumentItem'),
    width: 140,
  },
  {
    key: 'originalMaterialDocumentYear',
    title: materialDocumentLinePi.label('originalMaterialDocumentYear'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('originalMaterialDocumentYear'),
  },
  {
    key: 'originalMaterialDocumentCode',
    title: materialDocumentLinePi.label('originalMaterialDocumentCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('originalMaterialDocumentCode'),
  },
  {
    key: 'originalLineNumber',
    title: materialDocumentLinePi.label('originalLineNumber'),
    width: 140,
  },
  {
    key: 'deliveryCompletedFlag',
    title: materialDocumentLinePi.label('deliveryCompletedFlag'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('deliveryCompletedFlag'),
  },
  {
    key: 'itemText',
    title: materialDocumentLinePi.label('itemText'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('itemText'),
  },
  {
    key: 'equipmentCode',
    title: materialDocumentLinePi.label('equipmentCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('equipmentCode'),
  },
  {
    key: 'goodsRecipient',
    title: materialDocumentLinePi.label('goodsRecipient'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('goodsRecipient'),
  },
  {
    key: 'unloadingPoint',
    title: materialDocumentLinePi.label('unloadingPoint'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('unloadingPoint'),
  },
  {
    key: 'businessAreaCode',
    title: materialDocumentLinePi.label('businessAreaCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('businessAreaCode'),
  },
  {
    key: 'controllingAreaCode',
    title: materialDocumentLinePi.label('controllingAreaCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('controllingAreaCode'),
  },
  {
    key: 'tradingPartnerBusinessArea',
    title: materialDocumentLinePi.label('tradingPartnerBusinessArea'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('tradingPartnerBusinessArea'),
  },
  {
    key: 'productionOrderCode',
    title: materialDocumentLinePi.label('productionOrderCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('productionOrderCode'),
  },
  {
    key: 'assetCode',
    title: materialDocumentLinePi.label('assetCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('assetCode'),
  },
  {
    key: 'assetSubCode',
    title: materialDocumentLinePi.label('assetSubCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('assetSubCode'),
  },
  {
    key: 'fiscalYear',
    title: materialDocumentLinePi.label('fiscalYear'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('fiscalYear'),
  },
  {
    key: 'postToPreviousPeriodFlag',
    title: materialDocumentLinePi.label('postToPreviousPeriodFlag'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('postToPreviousPeriodFlag'),
  },
  {
    key: 'postToPreviousYearFlag',
    title: materialDocumentLinePi.label('postToPreviousYearFlag'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('postToPreviousYearFlag'),
  },
  {
    key: 'accountingDocumentCode',
    title: materialDocumentLinePi.label('accountingDocumentCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('accountingDocumentCode'),
  },
  {
    key: 'accountingDocumentItem',
    title: materialDocumentLinePi.label('accountingDocumentItem'),
    width: 140,
  },
  {
    key: 'revaluationDocumentCode',
    title: materialDocumentLinePi.label('revaluationDocumentCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('revaluationDocumentCode'),
  },
  {
    key: 'revaluationDocumentItem',
    title: materialDocumentLinePi.label('revaluationDocumentItem'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('revaluationDocumentItem'),
  },
  {
    key: 'reservationCode',
    title: materialDocumentLinePi.label('reservationCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('reservationCode'),
  },
  {
    key: 'reservationItem',
    title: materialDocumentLinePi.label('reservationItem'),
    width: 140,
  },
  {
    key: 'finalIssueFlag',
    title: materialDocumentLinePi.label('finalIssueFlag'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('finalIssueFlag'),
  },
  {
    key: 'reservationQuantity',
    title: materialDocumentLinePi.label('reservationQuantity'),
    width: 140,
  },
  {
    key: 'receivingMaterialCode',
    title: materialDocumentLinePi.label('receivingMaterialCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('receivingMaterialCode'),
  },
  {
    key: 'receivingPlantCode',
    title: materialDocumentLinePi.label('receivingPlantCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('receivingPlantCode'),
  },
  {
    key: 'receivingWarehouseCode',
    title: materialDocumentLinePi.label('receivingWarehouseCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('receivingWarehouseCode'),
  },
  {
    key: 'profitCenterCode',
    title: materialDocumentLinePi.label('profitCenterCode'),
    width: 140,
  },
  {
    key: 'valuatedStockQuantity',
    title: materialDocumentLinePi.label('valuatedStockQuantity'),
    width: 140,
  },
  {
    key: 'totalValuatedStockValue',
    title: materialDocumentLinePi.label('totalValuatedStockValue'),
    width: 140,
  },
  {
    key: 'priceControl',
    title: materialDocumentLinePi.label('priceControl'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('priceControl'),
  },
  {
    key: 'manufacturerPartMaterialCode',
    title: materialDocumentLinePi.label('manufacturerPartMaterialCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('manufacturerPartMaterialCode'),
  },
  {
    key: 'mkpfReferenceCode',
    title: materialDocumentLinePi.label('mkpfReferenceCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('mkpfReferenceCode'),
  },
  {
    key: 'imDeliveryCode',
    title: materialDocumentLinePi.label('imDeliveryCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: materialDocumentLinePi.ph('imDeliveryCode'),
  },
  {
    key: 'imDeliveryItem',
    title: materialDocumentLinePi.label('imDeliveryItem'),
    width: 140,
  },
  {
    key: 'isObsolete',
    title: materialDocumentLinePi.label('isObsolete'),
    width: 140,
  },
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<MaterialDocumentHeaderCreate & { materialDocumentHeaderId?: string }> | null | undefined) {
  const rows_materialDocumentLine = readUnknownRecordList(copyUnknownRecord(val).lines)
  childMaterialDocumentLineRows.value = rows_materialDocumentLine
}

function createDefaultMaterialDocumentLineRow(): Record<string, unknown> {
  return {
    lineNumber: allocateNextMaterialDocumentLineLineNumber(),
    lineId: '',
    parentLineId: '',
    lineDepth: '',
    movementType: '',
    autoCreatedFlag: '',
    materialCode: '',
    warehouseCode: '',
    prodBatch: '',
    stockType: '',
    restrictedStockFlag: '',
    specialStock: '',
    supplierCode: '',
    customerCode: '',
    debitCreditIndicator: '',
    currencyCode: '',
    localCurrencyAmount: 0,
    alternativeAmount: 0,
    quantity: 0,
    baseUnit: '',
    entryQuantity: 0,
    entryUnit: '',
    poPriceQuantity: 0,
    poPriceUnit: '',
    purchaseOrderCode: '',
    purchaseOrderLine: 0,
    referenceDocumentYear: '',
    referenceDocumentCode: '',
    referenceDocumentItem: 0,
    originalMaterialDocumentYear: '',
    originalMaterialDocumentCode: '',
    originalLineNumber: 0,
    deliveryCompletedFlag: '',
    itemText: '',
    equipmentCode: '',
    goodsRecipient: '',
    unloadingPoint: '',
    businessAreaCode: '',
    controllingAreaCode: '',
    tradingPartnerBusinessArea: '',
    productionOrderCode: '',
    assetCode: '',
    assetSubCode: '',
    fiscalYear: '',
    postToPreviousPeriodFlag: '',
    postToPreviousYearFlag: '',
    accountingDocumentCode: '',
    accountingDocumentItem: 0,
    revaluationDocumentCode: '',
    revaluationDocumentItem: '',
    reservationCode: '',
    reservationItem: 0,
    finalIssueFlag: '',
    reservationQuantity: 0,
    receivingMaterialCode: '',
    receivingPlantCode: '',
    receivingWarehouseCode: '',
    profitCenterCode: '',
    valuatedStockQuantity: 0,
    totalValuatedStockValue: 0,
    priceControl: '',
    manufacturerPartMaterialCode: '',
    mkpfReferenceCode: '',
    imDeliveryCode: '',
    imDeliveryItem: 0,
    isObsolete: 0,
  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.materialDocumentHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    lines: materialDocumentLineTableRef.value?.getRows?.() ?? childMaterialDocumentLineRows.value.map((row) => {
      const normalized = {
        ...row,
        tenantCode: tenantStore.tenantCode,
        companyCode: tenantStore.companyCode,
        cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
        plantCode: String(formState.plantCode ?? '').trim() || tenantStore.currentCompanyRelatedPlant || userStore.userInfo?.relatedPlant || '',
        // 新增态外键须为 0；空串会导致 long 绑定 ModelState 400
        materialDocumentHeaderId: isUpdate ? masterId : 0,
      }
      if (isUpdate && isPersistedMaterialDocumentLineRow(row)) {
        normalized.materialDocumentLineId = row.materialDocumentLineId
      } else {
        delete normalized.materialDocumentLineId
      }
      return normalized
    }),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<MaterialDocumentHeaderCreate & { materialDocumentHeaderId?: string }> | null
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

/** 表单字段默认值（无字典默认项） */
function applyFormDefaults(target: Record<string, unknown>) {
  if (!target.tenantCode) target.tenantCode = tenantStore.tenantCode
  if (!target.companyCode) target.companyCode = tenantStore.companyCode
  if (!target.cultureCode) target.cultureCode = userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? ''
  if (!target.plantCode) {
    const nextPlant = tenantStore.currentCompanyRelatedPlant || ''
    if (nextPlant) target.plantCode = nextPlant
  }
  if (!target.relatedPlant) {
    const nextPlant = tenantStore.currentCompanyRelatedPlant || ''
    if (nextPlant) target.relatedPlant = nextPlant
  }
}

/** Pinia：字典缓存（TaktSelect dict-type 渲染前预热，避免选项空白） */
const dictLineStore = useDictLineStore()

/** 表单挂载时预加载全量字典 */
onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
})


/** 是否编辑态（编码规则取号仅新增） */
const isEditMode = computed(() => !!props.formData?.materialDocumentHeaderId)

useTaktFormNumbering({
  formState,
  isEdit: isEditMode,
  businessCodeField: 'materialDocumentCode',
})

/** 编辑态灌入 formData；新增态恢复默认值（须含 materialDocumentHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.materialDocumentHeaderId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])
    delete next.lines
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
    if (!props.formData?.materialDocumentHeaderId) {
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
  materialDocumentCode: [{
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
  materialDocumentYear: [
    {
      required: true,
      message: pi.ph('materialDocumentYear'),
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
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  await materialDocumentLineTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.materialDocumentHeaderId) {
    payload.materialDocumentHeaderId = props.formData.materialDocumentHeaderId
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
  if (!props.formData?.materialDocumentHeaderId) {
    applyScopeDefaults(formState, true)
  }
  childMaterialDocumentLineRows.value = []
  materialDocumentLineTableRef.value?.resetRows?.()
  activeTab.value = 'tab-0'
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

<style scoped lang="css">
/* 上主下从各占弹窗 body 约 1/2；主表区内部滚动，子表用 scroll.y */
.material-document-form__master {
  display: flex;
  flex-direction: column;
  min-height: 0;
}

/* 无 Tabs 时主表半区直接滚动 */
.material-document-form__master > div {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.material-document-form__master :deep(.material-document-form-tabs.ant-tabs) {
  display: flex;
  flex: 1 1 auto;
  flex-direction: column;
  min-height: 0;
  height: 100%;
}

.material-document-form__master :deep(.ant-tabs-nav) {
  flex-shrink: 0;
  margin-bottom: 8px;
}

.material-document-form__master :deep(.ant-tabs-content-holder) {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.material-document-form__master :deep(.ant-tabs-content),
.material-document-form__master :deep(.ant-tabs-tabpane) {
  height: 100%;
}
</style>
