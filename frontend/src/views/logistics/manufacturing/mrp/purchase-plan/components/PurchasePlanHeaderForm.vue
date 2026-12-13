<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/mrp/purchase-plan/components -->
<!-- 文件名称：PurchasePlanHeaderForm.vue -->
<!-- 功能描述：采购计划实体维护弹窗内嵌表单（上主下从级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form purchase-plan-form flex flex-col min-h-0 overflow-visible"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <a-tabs
      v-model:active-key="activeTab"
      class="purchase-plan-form-tabs"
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
                :label="pi.label('purchasePlanCode')"
                name="purchasePlanCode"
              >
                <a-input
                  v-model:value="formState.purchasePlanCode"
                  :placeholder="pi.ph('purchasePlanCode')"
                  show-count
                  :maxlength="10"
                  allow-clear
                  :disabled="!!formData?.purchasePlanHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialRequirementsPlanningHeaderId')"
                name="materialRequirementsPlanningHeaderId"
              >
                <a-input
                  v-model:value="formState.materialRequirementsPlanningHeaderId"
                  :placeholder="pi.ph('materialRequirementsPlanningHeaderId')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('materialRequirementsPlanningCode')"
                name="materialRequirementsPlanningCode"
              >
                <a-input
                  v-model:value="formState.materialRequirementsPlanningCode"
                  :placeholder="pi.ph('materialRequirementsPlanningCode')"
                  show-count
                  :maxlength="20"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('productionPlanHeaderId')"
                name="productionPlanHeaderId"
              >
                <a-input
                  v-model:value="formState.productionPlanHeaderId"
                  :placeholder="pi.ph('productionPlanHeaderId')"
                  show-count
                  :maxlength="20"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('productionPlanCode')"
                name="productionPlanCode"
              >
                <a-input
                  v-model:value="formState.productionPlanCode"
                  :placeholder="pi.ph('productionPlanCode')"
                  show-count
                  :maxlength="10"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('planDate')"
                name="planDate"
              >
                <a-date-picker
                  v-model:value="formState.planDate"
                  :placeholder="pi.ph('planDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('planPeriodStart')"
                name="planPeriodStart"
              >
                <a-date-picker
                  v-model:value="formState.planPeriodStart"
                  :placeholder="pi.ph('planPeriodStart')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('planPeriodEnd')"
                name="planPeriodEnd"
              >
                <a-date-picker
                  v-model:value="formState.planPeriodEnd"
                  :placeholder="pi.ph('planPeriodEnd')"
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
            <a-col :span="12">
              <a-form-item
                :label="pi.label('purchaseGroupCode')"
                name="purchaseGroupCode"
              >
                <TaktSelect
                  v-model:value="formState.purchaseGroupCode"
                  api-url="TaktPurchaseGroups/options"
                  :placeholder="pi.ph('purchaseGroupCode')"
                  :disabled="!!formData?.purchasePlanHeaderId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('plannerGroupCode')"
                name="plannerGroupCode"
              >
                <TaktSelect
                  v-model:value="formState.plannerGroupCode"
                  api-url="TaktApsGroups/options"
                  :api-params="{ apsGroupCategory: 1 }"
                  :placeholder="pi.ph('plannerGroupCode')"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('plannerGroupName')"
                name="plannerGroupName"
              >
                <a-input
                  v-model:value="formState.plannerGroupName"
                  :placeholder="pi.ph('plannerGroupName')"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalQuantity')"
                name="totalQuantity"
              >
                <a-input-number
                  v-model:value="formState.totalQuantity"
                  :placeholder="pi.ph('totalQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalAmount')"
                name="totalAmount"
              >
                <a-input-number
                  v-model:value="formState.totalAmount"
                  :placeholder="pi.ph('totalAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('convertedQuantity')"
                name="convertedQuantity"
              >
                <a-input-number
                  v-model:value="formState.convertedQuantity"
                  :placeholder="pi.ph('convertedQuantity')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('convertedAmount')"
                name="convertedAmount"
              >
                <a-input-number
                  v-model:value="formState.convertedAmount"
                  :placeholder="pi.ph('convertedAmount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('planStatus')"
                name="planStatus"
              >
                <TaktSelect
                  v-model:value="formState.planStatus"
                  dict-type="sys_normal_disable"
                  :placeholder="pi.ph('planStatus')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('convertedStatus')"
                name="convertedStatus"
              >
                <TaktSelect
                  v-model:value="formState.convertedStatus"
                  dict-type="sys_convert_status"
                  :placeholder="pi.ph('convertedStatus')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="pi.label('planDescription')"
                name="planDescription"
              >
                <a-textarea
                  v-model:value="formState.planDescription"
                  :placeholder="pi.ph('planDescription')"
                  :rows="2"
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
    </a-tabs>
    <!-- 下：子表 items -->
    <TaktEditableTable
      ref="purchasePlanLineTableRef"
      v-model="childPurchasePlanLineRows"
      :columns="purchasePlanLineFormColumns"
      :title="purchasePlanLinePi.self()"
      :add-button-entity="purchasePlanLinePi.self()"
      id-field="purchasePlanLineId"
      :default-row="createDefaultPurchasePlanLineRow"
      :disabled="loading"
      :enable-vertical-scroll="false"
      section-border
      class="w-full min-w-0"
    >
      <template #cell-materialCode="{ record }">
        <TaktSelect
          v-model:value="record.materialCode"
          api-url="TaktMaterialPlants/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="purchasePlanLinePi.queryPh('materialCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-planUnit="{ record }">
        <TaktSelect
          v-model:value="record.planUnit"
          dict-type="logistics_materials_unit_of_measure_code"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="purchasePlanLinePi.ph('planUnit')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-referenceSupplierCode="{ record }">
        <TaktSelect
          v-model:value="record.referenceSupplierCode"
          api-url="TaktSuppliers/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="purchasePlanLinePi.queryPh('referenceSupplierCode', 'select')"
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
          :placeholder="purchasePlanLinePi.ph('isObsolete')"
          :disabled="loading"
          allow-clear
        />
      </template>
    </TaktEditableTable>
  </a-form>
</template>

<script setup lang="ts">
/**
 * Takt采购计划实体维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/mrp/purchase-plan/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { usePurchasePlanHeaderI18n } from '../composables/usePurchasePlanHeaderI18n'

/** 实体字段 i18n */
const pi = usePurchasePlanHeaderI18n()

import type { PurchasePlanHeaderCreate } from '@/types/logistics/manufacturing/mrp/purchasePlanHeader.types'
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
const formFields = ["plantCode","purchasePlanCode","materialRequirementsPlanningHeaderId","materialRequirementsPlanningCode","productionPlanHeaderId","productionPlanCode","planDate","planPeriodStart","planPeriodEnd","purchaseGroupCode","plannerGroupCode","plannerGroupName","totalQuantity","totalAmount","convertedQuantity","convertedAmount","planStatus","convertedStatus","planDescription","tenantCode","companyCode","cultureCode","extField","remark","approvalStatus","flowInstanceId","initiatorId","initiatedAt","approvalOpinion","approvedBy","approvedAt"]

import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { resolveNextDetailLineNumber } from '@/utils/taktSequence'
import { usePurchasePlanLineI18n } from '../composables/usePurchasePlanLineI18n'

const purchasePlanLinePi = usePurchasePlanLineI18n()

/** 弹窗/表格内 TaktSelect 下拉挂载容器（避免 overflow 裁剪与表头列错位） */
function getSelectPopupContainer(triggerNode?: HTMLElement): HTMLElement {
  return triggerNode?.ownerDocument?.body ?? document.body
}

const childPurchasePlanLineRows = ref<Record<string, unknown>[]>([])
const purchasePlanLineTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 是否已持久化的子表行 */
function isPersistedPurchasePlanLineRow(row: Record<string, unknown>): boolean {
  const id = row.purchasePlanLineId
  if (id == null || id === '') {
    return false
  }
  return String(id) !== '0'
}

/** 分配下一可用子表行号（含作废行，仅据当前表格行递增） */
function allocateNextPurchasePlanLineNumber(): number {
  const rows = purchasePlanLineTableRef.value?.getRows?.() ?? childPurchasePlanLineRows.value
  return resolveNextDetailLineNumber(0, rows)
}

/** 子表 purchasePlanLine 可编辑列 */
const purchasePlanLineFormColumns = computed<TaktEditableTableColumn[]>(() => [
  {
    key: 'lineNumber',
    title: purchasePlanLinePi.label('lineNumber'),
    width: 140,
  },
  {
    key: 'productionPlanHeaderId',
    title: purchasePlanLinePi.label('productionPlanHeaderId'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: purchasePlanLinePi.ph('productionPlanHeaderId'),
  },
  {
    key: 'productionPlanCode',
    title: purchasePlanLinePi.label('productionPlanCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: purchasePlanLinePi.ph('productionPlanCode'),
  },
  {
    key: 'productionPlanLineNumber',
    title: purchasePlanLinePi.label('productionPlanLineNumber'),
    width: 140,
  },
  {
    key: 'materialRequirementsPlanningLineId',
    title: purchasePlanLinePi.label('materialRequirementsPlanningLineId'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: purchasePlanLinePi.ph('materialRequirementsPlanningLineId'),
  },
  {
    key: 'materialCode',
    title: purchasePlanLinePi.label('materialCode'),
    width: 140,
  },
  {
    key: 'planUnit',
    title: purchasePlanLinePi.label('planUnit'),
    width: 140,
  },
  {
    key: 'planQuantity',
    title: purchasePlanLinePi.label('planQuantity'),
    width: 140,
  },
  {
    key: 'plannedArrivalDate',
    title: purchasePlanLinePi.label('plannedArrivalDate'),
    editor: 'datePicker',
    valueFormat: 'YYYY-MM-DD',
    width: 140,
  },
  {
    key: 'convertedQuantity',
    title: purchasePlanLinePi.label('convertedQuantity'),
    width: 140,
  },
  {
    key: 'estimatedUnitPrice',
    title: purchasePlanLinePi.label('estimatedUnitPrice'),
    width: 140,
  },
  {
    key: 'estimatedAmount',
    title: purchasePlanLinePi.label('estimatedAmount'),
    width: 140,
  },
  {
    key: 'taxIncludedPrice',
    title: purchasePlanLinePi.label('taxIncludedPrice'),
    width: 140,
  },
  {
    key: 'untaxedPrice',
    title: purchasePlanLinePi.label('untaxedPrice'),
    width: 140,
  },
  {
    key: 'taxAmount',
    title: purchasePlanLinePi.label('taxAmount'),
    width: 140,
  },
  {
    key: 'referenceSupplierCode',
    title: purchasePlanLinePi.label('referenceSupplierCode'),
    width: 140,
  },
  {
    key: 'referenceSupplierName1',
    title: purchasePlanLinePi.label('referenceSupplierName1'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: purchasePlanLinePi.ph('referenceSupplierName1'),
  },
  {
    key: 'isObsolete',
    title: purchasePlanLinePi.label('isObsolete'),
    width: 140,
  },
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<PurchasePlanHeaderCreate & { purchasePlanHeaderId?: string }> | null | undefined) {
  const rows_purchasePlanHeaderItem = readUnknownRecordList(copyUnknownRecord(val).items)
  childPurchasePlanLineRows.value = rows_purchasePlanHeaderItem
}

function createDefaultPurchasePlanLineRow(): Record<string, unknown> {
  return {
    lineNumber: allocateNextPurchasePlanLineNumber(),
    productionPlanHeaderId: '',
    productionPlanCode: '',
    productionPlanLineNumber: 0,
    materialRequirementsPlanningLineId: '',
    materialCode: '',
    planUnit: '',
    planQuantity: 0,
    plannedArrivalDate: '',
    convertedQuantity: 0,
    estimatedUnitPrice: 0,
    estimatedAmount: 0,
    taxIncludedPrice: 0,
    untaxedPrice: 0,
    taxAmount: 0,
    referenceSupplierCode: '',
    referenceSupplierName1: '',
    isObsolete: 0,
  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.purchasePlanHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    items: purchasePlanLineTableRef.value?.getRows?.() ?? childPurchasePlanLineRows.value.map((row) => {
      const normalized = {
        ...row,
        tenantCode: tenantStore.tenantCode,
        companyCode: tenantStore.companyCode,
        cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
        purchasePlanHeaderId: masterId,
      }
      if (isUpdate && isPersistedPurchasePlanLineRow(row)) {
        normalized.purchasePlanLineId = row.purchasePlanLineId
      } else {
        delete normalized.purchasePlanLineId
      }
      return normalized
    }),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<PurchasePlanHeaderCreate & { purchasePlanHeaderId?: string }> | null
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
  planStatus: 1,
  convertedStatus: 0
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

/** 编辑态灌入 formData；新增态恢复默认值（须含 purchasePlanHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.purchasePlanHeaderId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])
    delete next.items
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

/** 公司/租户切换时，新增态表单同步隔离字段 */
watch(
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture, tenantStore.currentCompanyRelatedPlant] as const,
  () => {
    if (!props.formData?.purchasePlanHeaderId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  purchasePlanCode: [
    {
      required: true,
      message: pi.ph('purchasePlanCode'),
      trigger: 'blur'
    }
  ],
  planDate: [
    {
      required: true,
      message: pi.ph('planDate'),
      trigger: 'change'
    }
  ],
  planPeriodStart: [
    {
      required: true,
      message: pi.ph('planPeriodStart'),
      trigger: 'change'
    }
  ],
  planPeriodEnd: [
    {
      required: true,
      message: pi.ph('planPeriodEnd'),
      trigger: 'change'
    }
  ],
  totalQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  convertedQuantity: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('convertedQuantity'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('convertedQuantity'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  convertedAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('convertedAmount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('convertedAmount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  planStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('planStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('planStatus'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  convertedStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('convertedStatus'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('convertedStatus'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  await purchasePlanLineTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('totalQuantity' in payload) {
    const rawtotalQuantity = payload.totalQuantity
    if (rawtotalQuantity === undefined || rawtotalQuantity === null || rawtotalQuantity === '') {
      delete payload.totalQuantity
    } else {
      const numtotalQuantity = typeof rawtotalQuantity === 'number' ? rawtotalQuantity : Number(rawtotalQuantity)
      if (Number.isFinite(numtotalQuantity)) payload.totalQuantity = numtotalQuantity
      else delete payload.totalQuantity
    }
  }
  if ('totalAmount' in payload) {
    const rawtotalAmount = payload.totalAmount
    if (rawtotalAmount === undefined || rawtotalAmount === null || rawtotalAmount === '') {
      delete payload.totalAmount
    } else {
      const numtotalAmount = typeof rawtotalAmount === 'number' ? rawtotalAmount : Number(rawtotalAmount)
      if (Number.isFinite(numtotalAmount)) payload.totalAmount = numtotalAmount
      else delete payload.totalAmount
    }
  }
  if ('convertedQuantity' in payload) {
    const rawconvertedQuantity = payload.convertedQuantity
    if (rawconvertedQuantity === undefined || rawconvertedQuantity === null || rawconvertedQuantity === '') {
      delete payload.convertedQuantity
    } else {
      const numconvertedQuantity = typeof rawconvertedQuantity === 'number' ? rawconvertedQuantity : Number(rawconvertedQuantity)
      if (Number.isFinite(numconvertedQuantity)) payload.convertedQuantity = numconvertedQuantity
      else delete payload.convertedQuantity
    }
  }
  if ('convertedAmount' in payload) {
    const rawconvertedAmount = payload.convertedAmount
    if (rawconvertedAmount === undefined || rawconvertedAmount === null || rawconvertedAmount === '') {
      delete payload.convertedAmount
    } else {
      const numconvertedAmount = typeof rawconvertedAmount === 'number' ? rawconvertedAmount : Number(rawconvertedAmount)
      if (Number.isFinite(numconvertedAmount)) payload.convertedAmount = numconvertedAmount
      else delete payload.convertedAmount
    }
  }
  if ('planStatus' in payload) {
    const rawplanStatus = payload.planStatus
    if (rawplanStatus === undefined || rawplanStatus === null || rawplanStatus === '') {
      delete payload.planStatus
    } else {
      const numplanStatus = typeof rawplanStatus === 'number' ? rawplanStatus : Number(rawplanStatus)
      if (Number.isFinite(numplanStatus)) payload.planStatus = numplanStatus
      else delete payload.planStatus
    }
  }
  if ('convertedStatus' in payload) {
    const rawconvertedStatus = payload.convertedStatus
    if (rawconvertedStatus === undefined || rawconvertedStatus === null || rawconvertedStatus === '') {
      delete payload.convertedStatus
    } else {
      const numconvertedStatus = typeof rawconvertedStatus === 'number' ? rawconvertedStatus : Number(rawconvertedStatus)
      if (Number.isFinite(numconvertedStatus)) payload.convertedStatus = numconvertedStatus
      else delete payload.convertedStatus
    }
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if (!payload.plantCode) {
    // 只读工厂：未注入时勿提交空串触发 FluentValidation
    const scopedPlant = (typeof tenantStore !== 'undefined' && tenantStore.currentCompanyRelatedPlant) || ''
    if (scopedPlant) payload.plantCode = scopedPlant
  }

  if (props.formData?.purchasePlanHeaderId) {
    payload.purchasePlanHeaderId = props.formData.purchasePlanHeaderId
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
  if (!props.formData?.purchasePlanHeaderId) {
    applyScopeDefaults(formState, true)
  }
  childPurchasePlanLineRows.value = []
  purchasePlanLineTableRef.value?.resetRows?.()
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
