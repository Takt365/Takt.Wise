<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/defect/pcba-repair/components -->
<!-- 文件名称：PcbaRepairHeaderForm.vue -->
<!-- 功能描述：PCBA改修日报实体 不良率维护弹窗内嵌表单（上主下从级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form pcba-repair-form flex flex-col min-h-0 overflow-visible"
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
    <!-- 下：子表 pcbaRepairDetails -->
    <TaktEditableTable
      ref="pcbaRepairLineTableRef"
      v-model="childPcbaRepairLineRows"
      :columns="pcbaRepairLineFormColumns"
      :title="pcbaRepairLinePi.self()"
      :add-button-entity="pcbaRepairLinePi.self()"
      id-field="pcbaRepairLineId"
      :default-row="createDefaultPcbaRepairLineRow"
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
          :placeholder="pcbaRepairLinePi.ph('pcbaBoardType')"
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
          :placeholder="pcbaRepairLinePi.queryPh('TeamCode', 'select')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-defectEngineering="{ record }">
        <TaktSelect
          v-model:value="record.defectEngineering"
          dict-type="logistics_manufacturing_defect_category"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaRepairLinePi.ph('defectEngineering')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-defectResponsibility="{ record }">
        <TaktSelect
          v-model:value="record.defectResponsibility"
          dict-type="logistics_manufacturing_defect_responsibility_category"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaRepairLinePi.ph('defectResponsibility')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-defectNature="{ record }">
        <TaktSelect
          v-model:value="record.defectNature"
          dict-type="logistics_manufacturing_defect_nature"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaRepairLinePi.ph('defectNature')"
          :disabled="loading"
          allow-clear
        />
      </template>
      <template #cell-repairOperator="{ record }">
        <TaktSelect
          v-model:value="record.repairOperator"
          api-url="TaktEmployeeHeaders/options"
          class="w-full"
          :get-popup-container="getSelectPopupContainer"
          :placeholder="pcbaRepairLinePi.queryPh('repairOperator', 'select')"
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
          :placeholder="pcbaRepairLinePi.ph('isObsolete')"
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
 * PCBA改修日报实体 不良率维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/defect/pcba-repair/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { usePcbaRepairHeaderI18n } from '../composables/usePcbaRepairHeaderI18n'

/** 实体字段 i18n */
const pi = usePcbaRepairHeaderI18n()

import type { PcbaRepairHeaderCreate } from '@/types/logistics/manufacturing/defect/pcbaRepairHeader.types'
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
import { usePcbaRepairLineI18n } from '../composables/usePcbaRepairLineI18n'

const pcbaRepairLinePi = usePcbaRepairLineI18n()

/** 弹窗/表格内 TaktSelect 下拉挂载容器（避免 overflow 裁剪与表头列错位） */
function getSelectPopupContainer(triggerNode?: HTMLElement): HTMLElement {
  return triggerNode?.ownerDocument?.body ?? document.body
}

const childPcbaRepairLineRows = ref<Record<string, unknown>[]>([])
const pcbaRepairLineTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 是否已持久化的子表行 */
function isPersistedPcbaRepairLineRow(row: Record<string, unknown>): boolean {
  const id = row.pcbaRepairLineId
  if (id == null || id === '') {
    return false
  }
  return String(id) !== '0'
}

/** 分配下一可用子表行号（含作废行，仅据当前表格行递增） */
function allocateNextPcbaRepairLineNumber(): number {
  const rows = pcbaRepairLineTableRef.value?.getRows?.() ?? childPcbaRepairLineRows.value
  return resolveNextDetailLineNumber(0, rows)
}

/** 子表 pcbaRepairLine 可编辑列 */
const pcbaRepairLineFormColumns = computed<TaktEditableTableColumn[]>(() => [
  {
    key: 'lineNumber',
    title: pcbaRepairLinePi.label('lineNumber'),
    width: 140,
  },
  {
    key: 'pcbaBoardType',
    title: pcbaRepairLinePi.label('pcbaBoardType'),
    width: 140,
  },
  {
    key: 'prodActualQty',
    title: pcbaRepairLinePi.label('prodActualQty'),
    width: 140,
  },
  {
    key: 'TeamCode',
    title: pcbaRepairLinePi.label('TeamCode'),
    width: 140,
  },
  {
    key: 'cardCode',
    title: pcbaRepairLinePi.label('cardCode'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: pcbaRepairLinePi.ph('cardCode'),
  },
  {
    key: 'defectSymptom',
    title: pcbaRepairLinePi.label('defectSymptom'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: pcbaRepairLinePi.ph('defectSymptom'),
  },
  {
    key: 'defectEngineering',
    title: pcbaRepairLinePi.label('defectEngineering'),
    width: 140,
  },
  {
    key: 'defectReason',
    title: pcbaRepairLinePi.label('defectReason'),
    editor: 'input',
    width: 140, allowClear: true, placeholder: pcbaRepairLinePi.ph('defectReason'),
  },
  {
    key: 'defectQty',
    title: pcbaRepairLinePi.label('defectQty'),
    width: 140,
  },
  {
    key: 'defectResponsibility',
    title: pcbaRepairLinePi.label('defectResponsibility'),
    width: 140,
  },
  {
    key: 'defectNature',
    title: pcbaRepairLinePi.label('defectNature'),
    width: 140,
  },
  {
    key: 'repairOperator',
    title: pcbaRepairLinePi.label('repairOperator'),
    width: 140,
  },
  {
    key: 'isObsolete',
    title: pcbaRepairLinePi.label('isObsolete'),
    width: 140,
  },
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<PcbaRepairHeaderCreate & { pcbaRepairHeaderId?: string }> | null | undefined) {
  const rows_pcbaRepairHeaderDetail = readUnknownRecordList(copyUnknownRecord(val).pcbaRepairDetails)
  childPcbaRepairLineRows.value = rows_pcbaRepairHeaderDetail
}

function createDefaultPcbaRepairLineRow(): Record<string, unknown> {
  return {
    lineNumber: allocateNextPcbaRepairLineNumber(),
    pcbaBoardType: '',
    prodActualQty: 0,
    TeamCode: '',
    cardCode: '',
    defectSymptom: '',
    defectEngineering: '',
    defectReason: '',
    defectQty: 0,
    defectResponsibility: '',
    defectNature: '',
    repairOperator: '',
    isObsolete: 0,
  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.pcbaRepairHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    pcbaRepairDetails: pcbaRepairLineTableRef.value?.getRows?.() ?? childPcbaRepairLineRows.value.map((row) => {
      const normalized = {
        ...row,
        tenantCode: tenantStore.tenantCode,
        companyCode: tenantStore.companyCode,
        cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
        pcbaRepairHeaderId: masterId,
      }
      if (isUpdate && isPersistedPcbaRepairLineRow(row)) {
        normalized.pcbaRepairLineId = row.pcbaRepairLineId
      } else {
        delete normalized.pcbaRepairLineId
      }
      return normalized
    }),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<PcbaRepairHeaderCreate & { pcbaRepairHeaderId?: string }> | null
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

/** 编辑态灌入 formData；新增态恢复默认值（须含 pcbaRepairHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.pcbaRepairHeaderId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])
    delete next.pcbaRepairDetails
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
    if (!props.formData?.pcbaRepairHeaderId) {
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
  await pcbaRepairLineTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('sortOrder' in payload) delete payload.sortOrder

  if (props.formData?.pcbaRepairHeaderId) {
    payload.pcbaRepairHeaderId = props.formData.pcbaRepairHeaderId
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
  if (!props.formData?.pcbaRepairHeaderId) {
    applyScopeDefaults(formState, true)
  }
  childPcbaRepairLineRows.value = []
  pcbaRepairLineTableRef.value?.resetRows?.()
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

