<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/mrp/production-plan/components -->
<!-- 文件名称：ProductionPlanHeaderForm.vue -->
<!-- 功能描述：生产计划实体维护弹窗内嵌表单（上主下从级联保存）。由 generate-vue-header-line-from-api.cjs 根据 types/api 自动生成；defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form production-plan-form flex flex-col min-h-0 overflow-visible"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <div :class="formContentClass">
      <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item :label="pi.label('plannedProductionTime')" name="plannedProductionTime">
                <a-input-number
                  v-model:value="formState.plannedProductionTime"
                  :placeholder="pi.ph('plannedProductionTime')"
                  :min="0"
                  :precision="0"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item :label="pi.label('minOrderQuantity')" name="minOrderQuantity">
                <a-input-number
                  v-model:value="formState.minOrderQuantity"
                  :placeholder="pi.ph('minOrderQuantity')"
                  :min="0"
                  :precision="0"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
              <a-col :span="24">
          <a-form-item :label="pi.label('plantCode')" name="plantCode">
            <a-input
              v-model:value="formState.plantCode"
              :placeholder="pi.ph('plantCode')"
              disabled
            />
          </a-form-item>
        </a-col>
              <a-col :span="24">
          <a-form-item :label="pi.label('tenantCode')" name="tenantCode">
            <a-input
              v-model:value="formState.tenantCode"
              :placeholder="pi.ph('tenantCode')"
              disabled
            />
          </a-form-item>
        </a-col>
              <a-col :span="24">
          <a-form-item :label="pi.label('companyCode')" name="companyCode">
            <TaktSelect
              v-model:value="formState.companyCode"
              api-url="TaktCompanies/options"
              :placeholder="pi.ph('companyCode')"
              disabled
            />
          </a-form-item>
        </a-col>
              <a-col :span="24">
          <a-form-item :label="pi.label('cultureCode')" name="cultureCode">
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
    <!-- 下：子表 items -->
    <TaktEditableTable
      ref="productionPlanLineTableRef"
      v-model="childProductionPlanLineRows"
      :columns="productionPlanLineFormColumns"
      :title="productionPlanLinePi.self()"
      :add-button-entity="productionPlanLinePi.self()"
      id-field="productionPlanLineId"
      :default-row="createDefaultProductionPlanLineRow"
      :disabled="loading"
      :enable-vertical-scroll="false"
      section-border
      class="w-full min-w-0"
    >    </TaktEditableTable>
  </a-form>
</template>

<script setup lang="ts">
import { RiQuestionLine } from '@remixicon/vue'
/**
 * Takt生产计划实体维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/mrp/production-plan/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord, readUnknownRecordList } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { useProductionPlanHeaderI18n } from '../composables/useProductionPlanHeaderI18n'

/** 实体字段 i18n */
const pi = useProductionPlanHeaderI18n()

import type { ProductionPlanHeaderCreate } from '@/types/logistics/manufacturing/mrp/productionPlanHeader.types'

/** i18n 翻译函数 */
const { t } = useI18n()
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["plannedProductionTime","minOrderQuantity","plantCode","tenantCode","companyCode","cultureCode","extField","remark","approvalStatus","flowInstanceId","initiatorId","initiatedAt","approvalOpinion","approvedBy","approvedAt"]

import type { TaktEditableTableColumn } from '@/components/business/TaktEditableTable/types'
import { useProductionPlanLineI18n } from '../composables/useProductionPlanLineI18n'

const productionPlanLinePi = useProductionPlanLineI18n()

const childProductionPlanLineRows = ref<Record<string, unknown>[]>([])
const productionPlanLineTableRef = ref<{
  getRows: () => Record<string, unknown>[]
  validate: () => Promise<unknown>
  resetRows: () => void
} | null>(null)

/** 子表 productionPlanLine 可编辑列 */
const productionPlanLineFormColumns = computed<TaktEditableTableColumn[]>(() => [
,
])

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: Partial<ProductionPlanHeaderCreate & { productionPlanHeaderId?: string }> | null | undefined) {
  const rows_productionPlanHeaderItem = readUnknownRecordList(copyUnknownRecord(val).items)
  childProductionPlanLineRows.value = rows_productionPlanHeaderItem
}

function createDefaultProductionPlanLineRow(): Record<string, unknown> {
  return {

  }
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  const masterId = props.formData?.productionPlanHeaderId ?? ''
  const isUpdate = Boolean(masterId)
  return {
    ...formState,
    items: productionPlanLineTableRef.value?.getRows?.() ?? childProductionPlanLineRows.value.map((rest) => ({
      ...rest,
      tenantCode: tenantStore.tenantCode,
      companyCode: tenantStore.companyCode,
      cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
      productionPlanHeaderId: masterId,
    })),
  }
}

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<ProductionPlanHeaderCreate & { productionPlanHeaderId?: string }> | null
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
  target.plannedProductionTime = 0
  target.minOrderQuantity = 0
}

/** 编辑态灌入 formData；新增态恢复默认值（须含 productionPlanHeaderId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.productionPlanHeaderId) {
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
  await productionPlanLineTableRef.value?.validate?.()
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, unknown> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('sortOrder' in payload) delete payload.sortOrder

  if (props.formData?.productionPlanHeaderId) {
    payload.productionPlanHeaderId = props.formData.productionPlanHeaderId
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
  if (!props.formData?.productionPlanHeaderId) {
    applyScopeDefaults(formState, true)
  }
  childProductionPlanLineRows.value = []
  productionPlanLineTableRef.value?.resetRows?.()
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

