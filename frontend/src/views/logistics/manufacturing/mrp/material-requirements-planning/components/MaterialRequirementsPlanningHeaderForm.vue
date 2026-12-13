<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/mrp/material-requirements-planning/components -->
<!-- 文件名称：MaterialRequirementsPlanningHeaderForm.vue -->
<!-- 功能描述：物料需求计划 MRP 头表维护弹窗内嵌表单（上主下从级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form material-requirements-planning-form flex flex-col min-h-0 overflow-visible"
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
              <a-col :span="24">
          <a-form-item :label="t('common.page.entity.approvalstatus')" name="approvalStatus">
            <TaktSelect
              v-model:value="formState.approvalStatus"
              dict-type="sys_approval_status"
              :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.approvalstatus') })"
              disabled
            />
          </a-form-item>
        </a-col>
              <a-col :span="24">
          <a-form-item :label="t('common.page.entity.flowinstanceid')" name="flowInstanceId">
            <a-input
              v-model:value="formState.flowInstanceId"
              :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.flowinstanceid') })"
              disabled
            />
          </a-form-item>
        </a-col>
              <a-col :span="24">
          <a-form-item :label="t('common.page.entity.initiatorid')" name="initiatorId">
            <a-input
              v-model:value="formState.initiatorId"
              :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.initiatorid') })"
              disabled
            />
          </a-form-item>
        </a-col>
              <a-col :span="24">
          <a-form-item :label="t('common.page.entity.initiatedat')" name="initiatedAt">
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
          <a-form-item :label="t('common.page.entity.approvalopinion')" name="approvalOpinion">
            <a-textarea
              v-model:value="formState.approvalOpinion"
              :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.approvalopinion') })"
              :rows="4"
              show-count
              :maxlength="500"
              allow-clear
              disabled
            />
          </a-form-item>
        </a-col>
              <a-col :span="24">
          <a-form-item :label="t('common.page.entity.approvedby')" name="approvedBy">
            <a-input
              v-model:value="formState.approvedBy"
              :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.approvedby') })"
              disabled
            />
          </a-form-item>
        </a-col>
              <a-col :span="24">
          <a-form-item :label="t('common.page.entity.approvedat')" name="approvedAt">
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
    <!-- 下：子表 items -->
    <TaktEditableTable
      ref="materialRequirementsPlanningLineTableRef"
      v-model="childMaterialRequirementsPlanningLineRows"
      :columns="materialRequirementsPlanningLineFormColumns"
      :title="materialRequirementsPlanningLinePi.self()"
      :add-button-entity="materialRequirementsPlanningLinePi.self()"
      id-field="materialRequirementsPlanningLineId"
      :default-row="createDefaultMaterialRequirementsPlanningLineRow"
      :disabled="loading"
      :enable-vertical-scroll="false"
      section-border
      class="w-full min-w-0"
    >    </TaktEditableTable>
  </a-form>
</template>

<script setup lang="ts">
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useUserStore } from '@/stores/identity/useUserStore'
import { RiQuestionLine } from '@remixicon/vue'
/**
 * 物料需求计划 MRP 头表维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/mrp/material-requirements-planning/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useMaterialRequirementsPlanningHeaderI18n } from '../composables/useMaterialRequirementsPlanningHeaderI18n'

/** 实体字段 i18n */
const pi = useMaterialRequirementsPlanningHeaderI18n()

import type { MaterialRequirementsPlanningHeaderCreate } from '@/types/logistics/manufacturing/mrp/materialRequirementsPlanningHeader.types'

/** i18n 翻译函数 */
const { t } = useI18n()
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = []

import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { useMaterialRequirementsPlanningLineI18n } from '../composables/useMaterialRequirementsPlanningLineI18n'

const materialRequirementsPlanningLinePi = useMaterialRequirementsPlanningLineI18n()

const childMaterialRequirementsPlanningLineRows = ref<Record<string, unknown>[]>([])
const materialRequirementsPlanningLineTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 子表 materialRequirementsPlanningLine 可编辑列 */
const materialRequirementsPlanningLineFormColumns = computed<TaktEditableTableColumn[]>(() => [
,
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<MaterialRequirementsPlanningHeaderCreate & { materialRequirementsPlanningHeaderId?: string }> | null | undefined) {
  const rows_materialRequirementsPlanningHeaderItem = readUnknownRecordList(copyUnknownRecord(val).items)
  childMaterialRequirementsPlanningLineRows.value = rows_materialRequirementsPlanningHeaderItem
}

function createDefaultMaterialRequirementsPlanningLineRow(): Record<string, unknown> {
  return {

  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.materialRequirementsPlanningHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    items: materialRequirementsPlanningLineTableRef.value?.getRows?.() ?? childMaterialRequirementsPlanningLineRows.value.map((rest) => ({
      ...rest,
      tenantCode: tenantStore.tenantCode,
      companyCode: tenantStore.companyCode,
      cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
      materialRequirementsPlanningHeaderId: masterId,
    })),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<MaterialRequirementsPlanningHeaderCreate & { materialRequirementsPlanningHeaderId?: string }> | null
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
const tenantStore = useTenantStore()
const userStore = useUserStore()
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

/** 编辑态灌入 formData；新增态恢复默认值（须含 materialRequirementsPlanningHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.materialRequirementsPlanningHeaderId) {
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

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({

}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  await formRef.value?.validate()
  await materialRequirementsPlanningLineTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('sortOrder' in payload) delete payload.sortOrder

  if (props.formData?.materialRequirementsPlanningHeaderId) {
    payload.materialRequirementsPlanningHeaderId = props.formData.materialRequirementsPlanningHeaderId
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
  if (!props.formData?.materialRequirementsPlanningHeaderId) {
    applyScopeDefaults(formState, true)
  }
  childMaterialRequirementsPlanningLineRows.value = []
  materialRequirementsPlanningLineTableRef.value?.resetRows?.()
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

