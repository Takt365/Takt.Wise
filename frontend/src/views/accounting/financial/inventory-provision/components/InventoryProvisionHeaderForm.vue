<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/accounting/financial/inventory-provision/components -->
<!-- 文件名称：InventoryProvisionHeaderForm.vue -->
<!-- 功能描述：存货跌价准备计提单据主表维护弹窗内嵌表单（上主下从各占约 1/2 级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form inventory-provision-form flex h-full min-h-0 flex-col overflow-hidden"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <!-- 上：主表（弹窗视口约 1/2） -->
    <div class="inventory-provision-form__master min-h-0 flex-1 overflow-hidden">
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="inventory-provision-form-tabs"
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
                :label="t('common.page.form.numberingRule')"
                name="numberingRuleCode"
              >
                <TaktSelect
                  v-model:value="formState.numberingRuleCode"
                  api-url="TaktNumberings/options"
                  :api-params="{ documentType: '存货跌价准备' }"
                  :placeholder="t('common.page.form.placeholder.selectonly')"
                  :disabled="!!formData?.inventoryProvisionHeaderId || loading"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('inventoryProvisionCode')"
                name="inventoryProvisionCode"
              >
                <a-input
                  v-model:value="formState.inventoryProvisionCode"
                  :placeholder="t('common.page.form.numberingCodePreview')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('inventoryProvisionTitle')"
                name="inventoryProvisionTitle"
              >
                <a-input
                  v-model:value="formState.inventoryProvisionTitle"
                  :placeholder="pi.ph('inventoryProvisionTitle')"
                  show-count
                  :maxlength="200"
                  allow-clear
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
                  :disabled="!!formData?.inventoryProvisionHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('provisionDate')"
                name="provisionDate"
              >
                <a-date-picker
                  v-model:value="formState.provisionDate"
                  :placeholder="pi.ph('provisionDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('measurementBasis')"
                name="measurementBasis"
              >
                <TaktSelect
                  v-model:value="formState.measurementBasis"
                  dict-type="accounting_financial_inventory_provision_basis"
                  :placeholder="pi.ph('measurementBasis')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('provisionScope')"
                name="provisionScope"
              >
                <TaktSelect
                  v-model:value="formState.provisionScope"
                  dict-type="logistics_materials_inventory_reserve_scope"
                  :placeholder="pi.ph('provisionScope')"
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
                  :disabled="!!formData?.inventoryProvisionHeaderId"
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
                :label="pi.label('totalExtendedCost')"
                name="totalExtendedCost"
              >
                <a-input-number
                  v-model:value="formState.totalExtendedCost"
                  :placeholder="pi.ph('totalExtendedCost')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalAgingReserve')"
                name="totalAgingReserve"
              >
                <a-input-number
                  v-model:value="formState.totalAgingReserve"
                  :placeholder="pi.ph('totalAgingReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalNrvReserve')"
                name="totalNrvReserve"
              >
                <a-input-number
                  v-model:value="formState.totalNrvReserve"
                  :placeholder="pi.ph('totalNrvReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalFinalReserve')"
                name="totalFinalReserve"
              >
                <a-input-number
                  v-model:value="formState.totalFinalReserve"
                  :placeholder="pi.ph('totalFinalReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalAdjustmentsReserve')"
                name="totalAdjustmentsReserve"
              >
                <a-input-number
                  v-model:value="formState.totalAdjustmentsReserve"
                  :placeholder="pi.ph('totalAdjustmentsReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalBStockReserve')"
                name="totalBStockReserve"
              >
                <a-input-number
                  v-model:value="formState.totalBStockReserve"
                  :placeholder="pi.ph('totalBStockReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalCStockReserve')"
                name="totalCStockReserve"
              >
                <a-input-number
                  v-model:value="formState.totalCStockReserve"
                  :placeholder="pi.ph('totalCStockReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalReserve')"
                name="totalReserve"
              >
                <a-input-number
                  v-model:value="formState.totalReserve"
                  :placeholder="pi.ph('totalReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalCurrentReserve')"
                name="totalCurrentReserve"
              >
                <a-input-number
                  v-model:value="formState.totalCurrentReserve"
                  :placeholder="pi.ph('totalCurrentReserve')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalAddReserveRequired')"
                name="totalAddReserveRequired"
              >
                <a-input-number
                  v-model:value="formState.totalAddReserveRequired"
                  :placeholder="pi.ph('totalAddReserveRequired')"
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
                :label="pi.label('inventoryProvisionStatus')"
                name="inventoryProvisionStatus"
              >
                <TaktSelect
                  v-model:value="formState.inventoryProvisionStatus"
                  dict-type="sys_approval_status"
                  :placeholder="pi.ph('inventoryProvisionStatus')"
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
            <a-col :span="24">
              <a-form-item :label="pi.label('approvalStatus')" name="approvalStatus">
                <TaktSelect
                  v-model:value="formState.approvalStatus"
                  dict-type="sys_approval_status"
                  :placeholder="pi.ph('approvalStatus')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('flowInstanceId')" name="flowInstanceId">
                <a-input
                  v-model:value="formState.flowInstanceId"
                  :placeholder="pi.ph('flowInstanceId')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('initiatorId')" name="initiatorId">
                <a-input
                  v-model:value="formState.initiatorId"
                  :placeholder="pi.ph('initiatorId')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('initiatedAt')" name="initiatedAt">
                <a-date-picker
                  v-model:value="formState.initiatedAt"
                  class="w-full"
                  show-time
                  value-format="YYYY-MM-DD HH:mm:ss"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('approvalOpinion')" name="approvalOpinion">
                <a-textarea
                  v-model:value="formState.approvalOpinion"
                  :placeholder="pi.ph('approvalOpinion')"
                  :rows="4"
                  show-count
                  :maxlength="500"
                  allow-clear
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('approvedBy')" name="approvedBy">
                <a-input
                  v-model:value="formState.approvedBy"
                  :placeholder="pi.ph('approvedBy')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item :label="pi.label('approvedAt')" name="approvedAt">
                <a-date-picker
                  v-model:value="formState.approvedAt"
                  class="w-full"
                  show-time
                  value-format="YYYY-MM-DD HH:mm:ss"
                  disabled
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
      class="inventory-provision-form__detail flex min-h-0 flex-1 flex-col overflow-hidden"
    >
    <TaktEditableTable
      ref="inventoryProvisionLineTableRef"
      v-model="childInventoryProvisionLineRows"
      :columns="inventoryProvisionLineFormColumns"
      :title="inventoryProvisionLinePi.self()"
      :add-button-entity="inventoryProvisionLinePi.self()"
      id-field="inventoryProvisionLineId"
      :default-row="createDefaultInventoryProvisionLineRow"
      :disabled="loading"
      :enable-vertical-scroll="true"
      :virtual="false"
      :scroll="{ y: detailScrollYPx }"
      section-border
      class="w-full min-h-0 min-w-0 flex-1"
    >
      <template #cell-materialCode="{ record }">
        <TaktSelect
          v-model:value="record.materialCode"
          api-url="TaktMaterialPlants/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="inventoryProvisionLinePi.queryPh('materialCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-valuation="{ record }">
        <TaktSelect
          v-model:value="record.valuation"
          dict-type="logistics_materials_valuation_class"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="inventoryProvisionLinePi.ph('valuation')"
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
          :placeholder="inventoryProvisionLinePi.ph('isObsolete')"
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
 * 存货跌价准备计提单据主表维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/accounting/financial/inventory-provision/components
 */

import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useInventoryProvisionHeaderI18n } from '../composables/useInventoryProvisionI18n'

/** 实体字段 i18n */
const pi = useInventoryProvisionHeaderI18n()

import type { InventoryProvisionHeaderCreate } from '@/types/accounting/financial/inventoryProvisionHeader.types'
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
const formFields = ["plantCode","numberingRuleCode","inventoryProvisionCode","inventoryProvisionTitle","periodCode","provisionDate","measurementBasis","provisionScope","currencyCode","totalExtendedCost","totalAgingReserve","totalNrvReserve","totalFinalReserve","totalAdjustmentsReserve","totalBStockReserve","totalCStockReserve","totalReserve","totalCurrentReserve","totalAddReserveRequired","inventoryProvisionStatus","tenantCode","companyCode","cultureCode","extField","remark","approvalStatus","flowInstanceId","initiatorId","initiatedAt","approvalOpinion","approvedBy","approvedAt"]


import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { resolveNextDetailLineNumber } from '@/utils/taktSequence'
import { useInventoryProvisionLineI18n } from '../composables/useInventoryProvisionLineI18n'

const inventoryProvisionLinePi = useInventoryProvisionLineI18n()

/** 弹窗/表格内 TaktSelect 下拉挂载容器（避免 overflow 裁剪与表头列错位） */
function getSelectPopupContainer(triggerNode?: HTMLElement): HTMLElement {
  return triggerNode?.ownerDocument?.body ?? document.body
}

const childInventoryProvisionLineRows = ref<Record<string, unknown>[]>([])
const inventoryProvisionLineTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 是否已持久化的子表行 */
function isPersistedInventoryProvisionLineRow(row: Record<string, unknown>): boolean {
  const id = row.inventoryProvisionLineId
  if (id == null || id === '') {
    return false
  }
  return String(id) !== '0'
}

/** 分配下一可用子表行号（含作废行，仅据当前表格行递增） */
function allocateNextInventoryProvisionLineLineNumber(): number {
  const rows = inventoryProvisionLineTableRef.value?.getRows?.() ?? childInventoryProvisionLineRows.value
  return resolveNextDetailLineNumber(0, rows)
}

/** 子表 inventoryProvisionLine 可编辑列 */
const inventoryProvisionLineFormColumns = computed<TaktEditableTableColumn[]>(() => [
  {
    key: 'lineNumber',
    title: inventoryProvisionLinePi.label('lineNumber'),
    width: 140,
  },
  {
    key: 'itemType',
    title: inventoryProvisionLinePi.label('itemType'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: inventoryProvisionLinePi.ph('itemType'),
  },
  {
    key: 'division',
    title: inventoryProvisionLinePi.label('division'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: inventoryProvisionLinePi.ph('division'),
  },
  {
    key: 'category',
    title: inventoryProvisionLinePi.label('category'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: inventoryProvisionLinePi.ph('category'),
  },
  {
    key: 'modelGroup',
    title: inventoryProvisionLinePi.label('modelGroup'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: inventoryProvisionLinePi.ph('modelGroup'),
  },
  {
    key: 'materialCode',
    title: inventoryProvisionLinePi.label('materialCode'),
    width: 140,
  },
  {
    key: 'modelCode',
    title: inventoryProvisionLinePi.label('modelCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: inventoryProvisionLinePi.ph('modelCode'),
  },
  {
    key: 'valuation',
    title: inventoryProvisionLinePi.label('valuation'),
    width: 140,
  },
  {
    key: 'unitCode',
    title: inventoryProvisionLinePi.label('unitCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: inventoryProvisionLinePi.ph('unitCode'),
  },
  {
    key: 'stockQuantity',
    title: inventoryProvisionLinePi.label('stockQuantity'),
    width: 140,
  },
  {
    key: 'unitCost',
    title: inventoryProvisionLinePi.label('unitCost'),
    width: 140,
  },
  {
    key: 'extendedCost',
    title: inventoryProvisionLinePi.label('extendedCost'),
    width: 140,
  },
  {
    key: 'sellablePrice',
    title: inventoryProvisionLinePi.label('sellablePrice'),
    width: 140,
  },
  {
    key: 'normalQty',
    title: inventoryProvisionLinePi.label('normalQty'),
    width: 140,
  },
  {
    key: 'bStockQty',
    title: inventoryProvisionLinePi.label('bStockQty'),
    width: 140,
  },
  {
    key: 'bReserveRatio',
    title: inventoryProvisionLinePi.label('bReserveRatio'),
    width: 140,
  },
  {
    key: 'cStockQty',
    title: inventoryProvisionLinePi.label('cStockQty'),
    width: 140,
  },
  {
    key: 'cReserveRatio',
    title: inventoryProvisionLinePi.label('cReserveRatio'),
    width: 140,
  },
  {
    key: 'agingReserve',
    title: inventoryProvisionLinePi.label('agingReserve'),
    width: 140,
  },
  {
    key: 'nrvReserve',
    title: inventoryProvisionLinePi.label('nrvReserve'),
    width: 140,
  },
  {
    key: 'finalReserve',
    title: inventoryProvisionLinePi.label('finalReserve'),
    width: 140,
  },
  {
    key: 'adjustmentsReserve',
    title: inventoryProvisionLinePi.label('adjustmentsReserve'),
    width: 140,
  },
  {
    key: 'bStockReserve',
    title: inventoryProvisionLinePi.label('bStockReserve'),
    width: 140,
  },
  {
    key: 'cStockReserve',
    title: inventoryProvisionLinePi.label('cStockReserve'),
    width: 140,
  },
  {
    key: 'totalReserve',
    title: inventoryProvisionLinePi.label('totalReserve'),
    width: 140,
  },
  {
    key: 'currentReserve',
    title: inventoryProvisionLinePi.label('currentReserve'),
    width: 140,
  },
  {
    key: 'addReserveRequired',
    title: inventoryProvisionLinePi.label('addReserveRequired'),
    width: 140,
  },
  {
    key: 'aStockQty1Year',
    title: inventoryProvisionLinePi.label('aStockQty1Year'),
    width: 140,
  },
  {
    key: 'aStockQty2Year',
    title: inventoryProvisionLinePi.label('aStockQty2Year'),
    width: 140,
  },
  {
    key: 'aStockQty3Year',
    title: inventoryProvisionLinePi.label('aStockQty3Year'),
    width: 140,
  },
  {
    key: 'aStockQty4Year',
    title: inventoryProvisionLinePi.label('aStockQty4Year'),
    width: 140,
  },
  {
    key: 'aStockQty5Year',
    title: inventoryProvisionLinePi.label('aStockQty5Year'),
    width: 140,
  },
  {
    key: 'aStockQty6Year',
    title: inventoryProvisionLinePi.label('aStockQty6Year'),
    width: 140,
  },
  {
    key: 'aStockQty7Year',
    title: inventoryProvisionLinePi.label('aStockQty7Year'),
    width: 140,
  },
  {
    key: 'aStockQty8Year',
    title: inventoryProvisionLinePi.label('aStockQty8Year'),
    width: 140,
  },
  {
    key: 'aStockQty9Year',
    title: inventoryProvisionLinePi.label('aStockQty9Year'),
    width: 140,
  },
  {
    key: 'aStockQty10Year',
    title: inventoryProvisionLinePi.label('aStockQty10Year'),
    width: 140,
  },
  {
    key: 'reserveAmount',
    title: inventoryProvisionLinePi.label('reserveAmount'),
    width: 140,
  },
  {
    key: 'aBalance1Year',
    title: inventoryProvisionLinePi.label('aBalance1Year'),
    width: 140,
  },
  {
    key: 'aBalance2Year',
    title: inventoryProvisionLinePi.label('aBalance2Year'),
    width: 140,
  },
  {
    key: 'aBalance3Year',
    title: inventoryProvisionLinePi.label('aBalance3Year'),
    width: 140,
  },
  {
    key: 'aBalance4Year',
    title: inventoryProvisionLinePi.label('aBalance4Year'),
    width: 140,
  },
  {
    key: 'aBalance5Year',
    title: inventoryProvisionLinePi.label('aBalance5Year'),
    width: 140,
  },
  {
    key: 'aBalance6Year',
    title: inventoryProvisionLinePi.label('aBalance6Year'),
    width: 140,
  },
  {
    key: 'aBalance7Year',
    title: inventoryProvisionLinePi.label('aBalance7Year'),
    width: 140,
  },
  {
    key: 'aBalance8Year',
    title: inventoryProvisionLinePi.label('aBalance8Year'),
    width: 140,
  },
  {
    key: 'aBalance9Year',
    title: inventoryProvisionLinePi.label('aBalance9Year'),
    width: 140,
  },
  {
    key: 'aBalance10Year',
    title: inventoryProvisionLinePi.label('aBalance10Year'),
    width: 140,
  },
  {
    key: 'bBalance',
    title: inventoryProvisionLinePi.label('bBalance'),
    width: 140,
  },
  {
    key: 'cBalance',
    title: inventoryProvisionLinePi.label('cBalance'),
    width: 140,
  },
  {
    key: 'isObsolete',
    title: inventoryProvisionLinePi.label('isObsolete'),
    width: 140,
  },
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<InventoryProvisionHeaderCreate & { inventoryProvisionHeaderId?: string }> | null | undefined) {
  const rows_inventoryProvisionLine = readUnknownRecordList(copyUnknownRecord(val).lines)
  childInventoryProvisionLineRows.value = rows_inventoryProvisionLine
}

function createDefaultInventoryProvisionLineRow(): Record<string, unknown> {
  return {
    lineNumber: allocateNextInventoryProvisionLineLineNumber(),
    itemType: '',
    division: '',
    category: '',
    modelGroup: '',
    materialCode: '',
    modelCode: '',
    valuation: '',
    unitCode: '',
    stockQuantity: 0,
    unitCost: 0,
    extendedCost: 0,
    sellablePrice: 0,
    normalQty: 0,
    bStockQty: 0,
    bReserveRatio: 0,
    cStockQty: 0,
    cReserveRatio: 0,
    agingReserve: 0,
    nrvReserve: 0,
    finalReserve: 0,
    adjustmentsReserve: 0,
    bStockReserve: 0,
    cStockReserve: 0,
    totalReserve: 0,
    currentReserve: 0,
    addReserveRequired: 0,
    aStockQty1Year: 0,
    aStockQty2Year: 0,
    aStockQty3Year: 0,
    aStockQty4Year: 0,
    aStockQty5Year: 0,
    aStockQty6Year: 0,
    aStockQty7Year: 0,
    aStockQty8Year: 0,
    aStockQty9Year: 0,
    aStockQty10Year: 0,
    reserveAmount: 0,
    aBalance1Year: 0,
    aBalance2Year: 0,
    aBalance3Year: 0,
    aBalance4Year: 0,
    aBalance5Year: 0,
    aBalance6Year: 0,
    aBalance7Year: 0,
    aBalance8Year: 0,
    aBalance9Year: 0,
    aBalance10Year: 0,
    bBalance: 0,
    cBalance: 0,
    isObsolete: 0,
  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.inventoryProvisionHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    lines: inventoryProvisionLineTableRef.value?.getRows?.() ?? childInventoryProvisionLineRows.value.map((row) => {
      const normalized = {
        ...row,
        tenantCode: tenantStore.tenantCode,
        companyCode: tenantStore.companyCode,
        cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
        plantCode: String(formState.plantCode ?? '').trim() || tenantStore.currentCompanyRelatedPlant || userStore.userInfo?.relatedPlant || '',
        // 新增态外键须为 0；空串会导致 long 绑定 ModelState 400
        inventoryProvisionHeaderId: isUpdate ? masterId : 0,
      }
      if (isUpdate && isPersistedInventoryProvisionLineRow(row)) {
        normalized.inventoryProvisionLineId = row.inventoryProvisionLineId
      } else {
        delete normalized.inventoryProvisionLineId
      }
      return normalized
    }),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<InventoryProvisionHeaderCreate & { inventoryProvisionHeaderId?: string }> | null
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
  measurementBasis: 1,
  provisionScope: 1,
  currencyCode: "CNY",
  inventoryProvisionStatus: 0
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
const isEditMode = computed(() => !!props.formData?.inventoryProvisionHeaderId)

useTaktFormNumbering({
  formState,
  isEdit: isEditMode,
  businessCodeField: 'inventoryProvisionCode',
})

/** 编辑态灌入 formData；新增态恢复默认值（须含 inventoryProvisionHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.inventoryProvisionHeaderId) {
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
    if (!props.formData?.inventoryProvisionHeaderId) {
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
  inventoryProvisionCode: [{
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
  inventoryProvisionTitle: [
    {
      required: true,
      message: pi.ph('inventoryProvisionTitle'),
      trigger: 'blur'
    }
  ],
  periodCode: [
    {
      required: true,
      message: pi.ph('periodCode'),
      trigger: 'blur'
    }
  ],
  provisionDate: [
    {
      required: true,
      message: pi.ph('provisionDate'),
      trigger: 'change'
    }
  ],
  measurementBasis: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('measurementBasis'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('measurementBasis'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  provisionScope: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('provisionScope'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('provisionScope'))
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
  totalExtendedCost: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalExtendedCost'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalExtendedCost'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalAgingReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalAgingReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalAgingReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalNrvReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalNrvReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalNrvReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalFinalReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalFinalReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalFinalReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalAdjustmentsReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalAdjustmentsReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalAdjustmentsReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalBStockReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalBStockReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalBStockReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalCStockReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalCStockReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalCStockReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalCurrentReserve: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalCurrentReserve'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalCurrentReserve'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalAddReserveRequired: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalAddReserveRequired'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalAddReserveRequired'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  inventoryProvisionStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('inventoryProvisionStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('inventoryProvisionStatus'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  await inventoryProvisionLineTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('measurementBasis' in payload) {
    const rawmeasurementBasis = payload.measurementBasis
    if (rawmeasurementBasis === undefined || rawmeasurementBasis === null || rawmeasurementBasis === '') {
      delete payload.measurementBasis
    } else {
      const nummeasurementBasis = typeof rawmeasurementBasis === 'number' ? rawmeasurementBasis : Number(rawmeasurementBasis)
      if (Number.isFinite(nummeasurementBasis)) payload.measurementBasis = nummeasurementBasis
      else delete payload.measurementBasis
    }
  }
  if ('provisionScope' in payload) {
    const rawprovisionScope = payload.provisionScope
    if (rawprovisionScope === undefined || rawprovisionScope === null || rawprovisionScope === '') {
      delete payload.provisionScope
    } else {
      const numprovisionScope = typeof rawprovisionScope === 'number' ? rawprovisionScope : Number(rawprovisionScope)
      if (Number.isFinite(numprovisionScope)) payload.provisionScope = numprovisionScope
      else delete payload.provisionScope
    }
  }
  if ('totalExtendedCost' in payload) {
    const rawtotalExtendedCost = payload.totalExtendedCost
    if (rawtotalExtendedCost === undefined || rawtotalExtendedCost === null || rawtotalExtendedCost === '') {
      delete payload.totalExtendedCost
    } else {
      const numtotalExtendedCost = typeof rawtotalExtendedCost === 'number' ? rawtotalExtendedCost : Number(rawtotalExtendedCost)
      if (Number.isFinite(numtotalExtendedCost)) payload.totalExtendedCost = numtotalExtendedCost
      else delete payload.totalExtendedCost
    }
  }
  if ('totalAgingReserve' in payload) {
    const rawtotalAgingReserve = payload.totalAgingReserve
    if (rawtotalAgingReserve === undefined || rawtotalAgingReserve === null || rawtotalAgingReserve === '') {
      delete payload.totalAgingReserve
    } else {
      const numtotalAgingReserve = typeof rawtotalAgingReserve === 'number' ? rawtotalAgingReserve : Number(rawtotalAgingReserve)
      if (Number.isFinite(numtotalAgingReserve)) payload.totalAgingReserve = numtotalAgingReserve
      else delete payload.totalAgingReserve
    }
  }
  if ('totalNrvReserve' in payload) {
    const rawtotalNrvReserve = payload.totalNrvReserve
    if (rawtotalNrvReserve === undefined || rawtotalNrvReserve === null || rawtotalNrvReserve === '') {
      delete payload.totalNrvReserve
    } else {
      const numtotalNrvReserve = typeof rawtotalNrvReserve === 'number' ? rawtotalNrvReserve : Number(rawtotalNrvReserve)
      if (Number.isFinite(numtotalNrvReserve)) payload.totalNrvReserve = numtotalNrvReserve
      else delete payload.totalNrvReserve
    }
  }
  if ('totalFinalReserve' in payload) {
    const rawtotalFinalReserve = payload.totalFinalReserve
    if (rawtotalFinalReserve === undefined || rawtotalFinalReserve === null || rawtotalFinalReserve === '') {
      delete payload.totalFinalReserve
    } else {
      const numtotalFinalReserve = typeof rawtotalFinalReserve === 'number' ? rawtotalFinalReserve : Number(rawtotalFinalReserve)
      if (Number.isFinite(numtotalFinalReserve)) payload.totalFinalReserve = numtotalFinalReserve
      else delete payload.totalFinalReserve
    }
  }
  if ('totalAdjustmentsReserve' in payload) {
    const rawtotalAdjustmentsReserve = payload.totalAdjustmentsReserve
    if (rawtotalAdjustmentsReserve === undefined || rawtotalAdjustmentsReserve === null || rawtotalAdjustmentsReserve === '') {
      delete payload.totalAdjustmentsReserve
    } else {
      const numtotalAdjustmentsReserve = typeof rawtotalAdjustmentsReserve === 'number' ? rawtotalAdjustmentsReserve : Number(rawtotalAdjustmentsReserve)
      if (Number.isFinite(numtotalAdjustmentsReserve)) payload.totalAdjustmentsReserve = numtotalAdjustmentsReserve
      else delete payload.totalAdjustmentsReserve
    }
  }
  if ('totalBStockReserve' in payload) {
    const rawtotalBStockReserve = payload.totalBStockReserve
    if (rawtotalBStockReserve === undefined || rawtotalBStockReserve === null || rawtotalBStockReserve === '') {
      delete payload.totalBStockReserve
    } else {
      const numtotalBStockReserve = typeof rawtotalBStockReserve === 'number' ? rawtotalBStockReserve : Number(rawtotalBStockReserve)
      if (Number.isFinite(numtotalBStockReserve)) payload.totalBStockReserve = numtotalBStockReserve
      else delete payload.totalBStockReserve
    }
  }
  if ('totalCStockReserve' in payload) {
    const rawtotalCStockReserve = payload.totalCStockReserve
    if (rawtotalCStockReserve === undefined || rawtotalCStockReserve === null || rawtotalCStockReserve === '') {
      delete payload.totalCStockReserve
    } else {
      const numtotalCStockReserve = typeof rawtotalCStockReserve === 'number' ? rawtotalCStockReserve : Number(rawtotalCStockReserve)
      if (Number.isFinite(numtotalCStockReserve)) payload.totalCStockReserve = numtotalCStockReserve
      else delete payload.totalCStockReserve
    }
  }
  if ('totalReserve' in payload) {
    const rawtotalReserve = payload.totalReserve
    if (rawtotalReserve === undefined || rawtotalReserve === null || rawtotalReserve === '') {
      delete payload.totalReserve
    } else {
      const numtotalReserve = typeof rawtotalReserve === 'number' ? rawtotalReserve : Number(rawtotalReserve)
      if (Number.isFinite(numtotalReserve)) payload.totalReserve = numtotalReserve
      else delete payload.totalReserve
    }
  }
  if ('totalCurrentReserve' in payload) {
    const rawtotalCurrentReserve = payload.totalCurrentReserve
    if (rawtotalCurrentReserve === undefined || rawtotalCurrentReserve === null || rawtotalCurrentReserve === '') {
      delete payload.totalCurrentReserve
    } else {
      const numtotalCurrentReserve = typeof rawtotalCurrentReserve === 'number' ? rawtotalCurrentReserve : Number(rawtotalCurrentReserve)
      if (Number.isFinite(numtotalCurrentReserve)) payload.totalCurrentReserve = numtotalCurrentReserve
      else delete payload.totalCurrentReserve
    }
  }
  if ('totalAddReserveRequired' in payload) {
    const rawtotalAddReserveRequired = payload.totalAddReserveRequired
    if (rawtotalAddReserveRequired === undefined || rawtotalAddReserveRequired === null || rawtotalAddReserveRequired === '') {
      delete payload.totalAddReserveRequired
    } else {
      const numtotalAddReserveRequired = typeof rawtotalAddReserveRequired === 'number' ? rawtotalAddReserveRequired : Number(rawtotalAddReserveRequired)
      if (Number.isFinite(numtotalAddReserveRequired)) payload.totalAddReserveRequired = numtotalAddReserveRequired
      else delete payload.totalAddReserveRequired
    }
  }
  if ('inventoryProvisionStatus' in payload) {
    const rawinventoryProvisionStatus = payload.inventoryProvisionStatus
    if (rawinventoryProvisionStatus === undefined || rawinventoryProvisionStatus === null || rawinventoryProvisionStatus === '') {
      delete payload.inventoryProvisionStatus
    } else {
      const numinventoryProvisionStatus = typeof rawinventoryProvisionStatus === 'number' ? rawinventoryProvisionStatus : Number(rawinventoryProvisionStatus)
      if (Number.isFinite(numinventoryProvisionStatus)) payload.inventoryProvisionStatus = numinventoryProvisionStatus
      else delete payload.inventoryProvisionStatus
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.inventoryProvisionHeaderId) {
    payload.inventoryProvisionHeaderId = props.formData.inventoryProvisionHeaderId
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
  if (!props.formData?.inventoryProvisionHeaderId) {
    applyScopeDefaults(formState, true)
  }
  childInventoryProvisionLineRows.value = []
  inventoryProvisionLineTableRef.value?.resetRows?.()
  activeTab.value = 'tab-0'
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

<style scoped lang="css">
/* 上主下从各占弹窗 body 约 1/2；主表区内部滚动，子表用 scroll.y */
.inventory-provision-form__master {
  display: flex;
  flex-direction: column;
  min-height: 0;
}

/* 无 Tabs 时主表半区直接滚动 */
.inventory-provision-form__master > div {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.inventory-provision-form__master :deep(.inventory-provision-form-tabs.ant-tabs) {
  display: flex;
  flex: 1 1 auto;
  flex-direction: column;
  min-height: 0;
  height: 100%;
}

.inventory-provision-form__master :deep(.ant-tabs-nav) {
  flex-shrink: 0;
  margin-bottom: 8px;
}

.inventory-provision-form__master :deep(.ant-tabs-content-holder) {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.inventory-provision-form__master :deep(.ant-tabs-content),
.inventory-provision-form__master :deep(.ant-tabs-tabpane) {
  height: 100%;
}
</style>
