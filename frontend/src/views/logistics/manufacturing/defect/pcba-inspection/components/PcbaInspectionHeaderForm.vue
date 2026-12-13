<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/defect/pcba-inspection/components -->
<!-- 文件名称：PcbaInspectionHeaderForm.vue -->
<!-- 功能描述：PCBA检查日报实体 不良率维护弹窗内嵌表单（上主下从级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form pcba-inspection-form flex flex-col min-h-0 overflow-visible"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <div :class="formContentClass">
      <a-row :gutter="24">

              <a-col :span="24">
          <a-form-item :label="t('common.page.entity.plantcode')" name="plantCode">
            <a-input
              v-model:value="formState.plantCode"
              :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.plantcode') })"
              disabled
            />
          </a-form-item>
        </a-col>
              <a-col :span="24">
          <a-form-item :label="t('common.page.entity.tenantcode')" name="tenantCode">
            <a-input
              v-model:value="formState.tenantCode"
              :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.tenantcode') })"
              disabled
            />
          </a-form-item>
        </a-col>
              <a-col :span="24">
          <a-form-item :label="t('common.page.entity.companycode')" name="companyCode">
            <TaktSelect
              v-model:value="formState.companyCode"
              api-url="TaktCompanies/options"
              :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.companycode') })"
              disabled
            />
          </a-form-item>
        </a-col>
              <a-col :span="24">
          <a-form-item :label="t('common.page.entity.culturecode')" name="cultureCode">
            <TaktSelect
              v-model:value="formState.cultureCode"
              dict-type="sys_culture_code"
              :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.culturecode') })"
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
                <span>{{ t('common.page.entity.extfield') }}</span>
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
          <a-form-item :label="t('common.page.entity.remark')" name="remark">
            <a-textarea
              v-model:value="formState.remark"
              :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.remark') })"
              :rows="4"
              show-count
              :maxlength="500"
              allow-clear
            />
          </a-form-item>
        </a-col>
      </a-row>
    </div>
    <!-- 下：子表 pcbaInspectionDetails -->
    <TaktEditableTable
      ref="pcbaInspectionLineTableRef"
      v-model="childPcbaInspectionLineRows"
      :columns="pcbaInspectionLineFormColumns"
      :title="pcbaInspectionLinePi.self()"
      :add-button-entity="pcbaInspectionLinePi.self()"
      id-field="pcbaInspectionLineId"
      :default-row="createDefaultPcbaInspectionLineRow"
      :disabled="loading"
      :enable-vertical-scroll="false"
      section-border
      class="w-full min-w-0"
    >
      <template #cell-pcbaBoardType="{ record }">
        <TaktSelect
          v-model:value="record.pcbaBoardType"
          dict-type="logistics_manufacturing_pcba_function"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaInspectionLinePi.ph('pcbaBoardType')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-visualInspectionLine="{ record }">
        <TaktSelect
          v-model:value="record.visualInspectionLine"
          dict-type="logistics_manufacturing_visual_inspection_line_category"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaInspectionLinePi.ph('visualInspectionLine')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-aoiLine="{ record }">
        <TaktSelect
          v-model:value="record.aoiLine"
          dict-type="logistics_manufacturing_aoi_inspection_line_category"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaInspectionLinePi.ph('aoiLine')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-shiftNo="{ record }">
        <TaktSelect
          v-model:value="record.shiftNo"
          dict-type="logistics_manufacturing_shift_category"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaInspectionLinePi.ph('shiftNo')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-inspectorName="{ record }">
        <TaktSelect
          v-model:value="record.inspectorName"
          api-url="TaktEmployeeHeaders/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaInspectionLinePi.queryPh('inspectorName', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-inspectionStatus="{ record }">
        <TaktSelect
          v-model:value="record.inspectionStatus"
          dict-type="logistics_manufacturing_pcba_inspection_status"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaInspectionLinePi.ph('inspectionStatus')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-TeamCode="{ record }">
        <TaktSelect
          v-model:value="record.TeamCode"
          api-url="TaktProductionTeams/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaInspectionLinePi.queryPh('TeamCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-defectLocation="{ record }">
        <TaktSelect
          v-model:value="record.defectLocation"
          dict-type="logistics_manufacturing_pcb_location_category"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaInspectionLinePi.ph('defectLocation')"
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
          :placeholder="pcbaInspectionLinePi.ph('isObsolete')"
          :disabled="loading"
          allow-clear
        />
      </template>
    </TaktEditableTable>
  </a-form>
</template>

<script setup lang="ts">
import { RiQuestionLine } from '@remixicon/vue'
/**
 * PCBA检查日报实体 不良率维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/defect/pcba-inspection/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { usePcbaInspectionHeaderI18n } from '../composables/usePcbaInspectionHeaderI18n'

/** 实体字段 i18n */
const pi = usePcbaInspectionHeaderI18n()

import type { PcbaInspectionHeaderCreate } from '@/types/logistics/manufacturing/defect/pcbaInspectionHeader.types'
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
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = []

import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { resolveNextDetailLineNumber } from '@/utils/taktSequence'
import { usePcbaInspectionLineI18n } from '../composables/usePcbaInspectionLineI18n'

const pcbaInspectionLinePi = usePcbaInspectionLineI18n()

/** 弹窗/表格内 TaktSelect 下拉挂载容器（避免 overflow 裁剪与表头列错位） */
function getSelectPopupContainer(triggerNode?: HTMLElement): HTMLElement {
  return triggerNode?.ownerDocument?.body ?? document.body
}

const childPcbaInspectionLineRows = ref<Record<string, unknown>[]>([])
const pcbaInspectionLineTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 是否已持久化的子表行 */
function isPersistedPcbaInspectionLineRow(row: Record<string, unknown>): boolean {
  const id = row.pcbaInspectionLineId
  if (id == null || id === '') {
    return false
  }
  return String(id) !== '0'
}

/** 分配下一可用子表行号（含作废行，仅据当前表格行递增） */
function allocateNextPcbaInspectionLineNumber(): number {
  const rows = pcbaInspectionLineTableRef.value?.getRows?.() ?? childPcbaInspectionLineRows.value
  return resolveNextDetailLineNumber(0, rows)
}

/** 子表 pcbaInspectionLine 可编辑列 */
const pcbaInspectionLineFormColumns = computed<TaktEditableTableColumn[]>(() => [
  {
    key: 'lineNumber',
    title: pcbaInspectionLinePi.label('lineNumber'),
    width: 140,
  },
  {
    key: 'pcbaBoardType',
    title: pcbaInspectionLinePi.label('pcbaBoardType'),
    width: 140,
  },
  {
    key: 'visualInspectionLine',
    title: pcbaInspectionLinePi.label('visualInspectionLine'),
    width: 140,
  },
  {
    key: 'aoiLine',
    title: pcbaInspectionLinePi.label('aoiLine'),
    width: 140,
  },
  {
    key: 'bSideAssemblyDate',
    title: pcbaInspectionLinePi.label('bSideAssemblyDate'),
    editor: 'datePicker',
    valueFormat: 'YYYY-MM-DD',
    width: 140,
  },
  {
    key: 'tSideAssemblyDate',
    title: pcbaInspectionLinePi.label('tSideAssemblyDate'),
    editor: 'datePicker',
    valueFormat: 'YYYY-MM-DD',
    width: 140,
  },
  {
    key: 'shiftNo',
    title: pcbaInspectionLinePi.label('shiftNo'),
    width: 140,
  },
  {
    key: 'inspectorName',
    title: pcbaInspectionLinePi.label('inspectorName'),
    width: 140,
  },
  {
    key: 'dailyCompletedQty',
    title: pcbaInspectionLinePi.label('dailyCompletedQty'),
    width: 140,
  },
  {
    key: 'inspectionQty',
    title: pcbaInspectionLinePi.label('inspectionQty'),
    width: 140,
  },
  {
    key: 'inspectionStatus',
    title: pcbaInspectionLinePi.label('inspectionStatus'),
    width: 140,
  },
  {
    key: 'TeamCode',
    title: pcbaInspectionLinePi.label('TeamCode'),
    width: 140,
  },
  {
    key: 'inspectionWorkHours',
    title: pcbaInspectionLinePi.label('inspectionWorkHours'),
    width: 140,
  },
  {
    key: 'aoiWorkHours',
    title: pcbaInspectionLinePi.label('aoiWorkHours'),
    width: 140,
  },
  {
    key: 'defectQty',
    title: pcbaInspectionLinePi.label('defectQty'),
    width: 140,
  },
  {
    key: 'handPlacement',
    title: pcbaInspectionLinePi.label('handPlacement'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: pcbaInspectionLinePi.ph('handPlacement'),
  },
  {
    key: 'serialNumber',
    title: pcbaInspectionLinePi.label('serialNumber'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: pcbaInspectionLinePi.ph('serialNumber'),
  },
  {
    key: 'content',
    title: pcbaInspectionLinePi.label('content'),
    editor: 'textarea',
    rows: 1,
    placeholder: pcbaInspectionLinePi.ph('content'),
    width: 180,
  },
  {
    key: 'defectLocation',
    title: pcbaInspectionLinePi.label('defectLocation'),
    width: 140,
  },
  {
    key: 'isObsolete',
    title: pcbaInspectionLinePi.label('isObsolete'),
    width: 140,
  },
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<PcbaInspectionHeaderCreate & { pcbaInspectionHeaderId?: string }> | null | undefined) {
  const rows_pcbaInspectionHeaderDetail = readUnknownRecordList(copyUnknownRecord(val).pcbaInspectionDetails)
  childPcbaInspectionLineRows.value = rows_pcbaInspectionHeaderDetail
}

function createDefaultPcbaInspectionLineRow(): Record<string, unknown> {
  return {
    lineNumber: allocateNextPcbaInspectionLineNumber(),
    pcbaBoardType: '',
    visualInspectionLine: '',
    aoiLine: '',
    bSideAssemblyDate: '',
    tSideAssemblyDate: '',
    shiftNo: 0,
    inspectorName: '',
    dailyCompletedQty: 0,
    inspectionQty: 0,
    inspectionStatus: 0,
    TeamCode: '',
    inspectionWorkHours: 0,
    aoiWorkHours: 0,
    defectQty: 0,
    handPlacement: '',
    serialNumber: '',
    content: '',
    defectLocation: '',
    isObsolete: 0,
  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.pcbaInspectionHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    pcbaInspectionDetails: pcbaInspectionLineTableRef.value?.getRows?.() ?? childPcbaInspectionLineRows.value.map((row) => {
      const normalized = {
        ...row,
        tenantCode: tenantStore.tenantCode,
        companyCode: tenantStore.companyCode,
        cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
        pcbaInspectionHeaderId: masterId,
      }
      if (isUpdate && isPersistedPcbaInspectionLineRow(row)) {
        normalized.pcbaInspectionLineId = row.pcbaInspectionLineId
      } else {
        delete normalized.pcbaInspectionLineId
      }
      return normalized
    }),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<PcbaInspectionHeaderCreate & { pcbaInspectionHeaderId?: string }> | null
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

/** 编辑态灌入 formData；新增态恢复默认值（须含 pcbaInspectionHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.pcbaInspectionHeaderId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])
    delete next.pcbaInspectionDetails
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
    if (!props.formData?.pcbaInspectionHeaderId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({

}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  await pcbaInspectionLineTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('sortOrder' in payload) delete payload.sortOrder

  if (props.formData?.pcbaInspectionHeaderId) {
    payload.pcbaInspectionHeaderId = props.formData.pcbaInspectionHeaderId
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
  if (!props.formData?.pcbaInspectionHeaderId) {
    applyScopeDefaults(formState, true)
  }
  childPcbaInspectionLineRows.value = []
  pcbaInspectionLineTableRef.value?.resetRows?.()
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

