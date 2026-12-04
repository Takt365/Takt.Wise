<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/mrp/material-requirements-planning/components -->
<!-- 文件名称：MrpRunWizard.vue -->
<!-- 功能描述：MRP 运算向导（选 MPS → 参数 → 运算 → 预览 → 发布）；defineExpose: open -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <TaktModal
    v-model:open="visible"
    :title="t('logistics.manufacturing.mrp.page.wizard.title')"
    width="960px"
    :confirm-loading="submitLoading"
    :ok-text="okText"
    :ok-button-props="{ disabled: okDisabled }"
    @ok="handleOk"
    @cancel="handleCancel"
  >
    <a-steps :current="currentStep" class="mb-6" size="small">
      <a-step :title="t('logistics.manufacturing.mrp.page.wizard.step.mps')" />
      <a-step :title="t('logistics.manufacturing.mrp.page.wizard.step.options')" />
      <a-step :title="t('logistics.manufacturing.mrp.page.wizard.step.run')" />
      <a-step :title="t('logistics.manufacturing.mrp.page.wizard.step.preview')" />
      <a-step :title="t('logistics.manufacturing.mrp.page.wizard.step.publish')" />
    </a-steps>

    <div v-if="currentStep === 0">
      <a-form layout="horizontal" :label-col="{ span: 6 }" :wrapper-col="{ span: 16 }">
        <a-form-item :label="t('entity.materialrequirementsplanningheader.masterproductionscheduleid')">
          <TaktSelect
            v-model:value="wizardState.masterProductionScheduleHeaderId"
            api-url="TaktMasterProductionScheduleHeaderHeaders/options"
            :placeholder="t('common.page.form.placeholder.select')"
            allow-clear
          />
        </a-form-item>
      </a-form>
      <a-typography-text type="secondary">
        {{ t('logistics.manufacturing.mrp.page.wizard.mpsHint') }}
      </a-typography-text>
    </div>

    <div v-else-if="currentStep === 1">
      <a-form layout="horizontal" :label-col="{ span: 8 }" :wrapper-col="{ span: 14 }">
        <a-form-item :label="t('logistics.manufacturing.mrp.page.wizard.bomType')">
          <TaktSelect
            v-model:value="wizardState.options.bomType"
            dict-type="logistics_manufacturing_bom_type"
            :placeholder="t('common.page.form.placeholder.select')"
          />
        </a-form-item>
        <a-form-item :label="t('logistics.manufacturing.mrp.page.wizard.maxBomLevel')">
          <a-input-number v-model:value="wizardState.options.maxBomLevel" :min="1" :max="30" class="w-full" />
        </a-form-item>
        <a-form-item :label="t('logistics.manufacturing.mrp.page.wizard.includePo')">
          <a-switch v-model:checked="wizardState.options.includeOpenPurchaseOrders" />
        </a-form-item>
        <a-form-item :label="t('logistics.manufacturing.mrp.page.wizard.includePlanned')">
          <a-switch v-model:checked="wizardState.options.includePlannedOrders" />
        </a-form-item>
      </a-form>
    </div>

    <div v-else-if="currentStep === 2" class="py-8 text-center">
      <a-spin v-if="submitLoading" />
      <a-typography-text v-else>
        {{ t('logistics.manufacturing.mrp.page.wizard.runReady') }}
      </a-typography-text>
    </div>

    <div v-else-if="currentStep === 3">
      <a-table
        size="middle"
        :loading="previewLoading"
        :columns="previewColumns"
        :data-source="previewItems"
        :pagination="{ pageSize: 8 }"
        row-key="materialRequirementsPlanningLineId"
        :scroll="{ x: 900 }"
      />
    </div>

    <div v-else class="py-8 text-center">
      <a-typography-text>
        {{ t('logistics.manufacturing.mrp.page.wizard.publishHint') }}
      </a-typography-text>
    </div>
  </TaktModal>
</template>

<script setup lang="ts">
import { message } from 'ant-design-vue'
import type { TableColumnsType } from 'ant-design-vue'
import { useI18n } from 'vue-i18n'
import { publishMrp, runMrp } from '@/api/logistics/manufacturing/mrp/manufacturingPlanningFlow.api'
import { getMaterialRequirementsPlanningHeaderById, updateMaterialRequirementsPlanningHeader } from '@/api/logistics/manufacturing/mrp/materialRequirementsPlanningHeader.api'
import { getMaterialRequirementsPlanningLineList } from '@/api/logistics/manufacturing/mrp/materialRequirementsPlanningLine.api'
import { getMrpParameterList } from '@/api/logistics/manufacturing/mrp/parameter.api'
import type { MaterialRequirementsPlanningLine } from '@/types/logistics/manufacturing/mrp/materialRequirementsPlanningLine.types'
import type { MrpRunOptions } from '@/types/logistics/manufacturing/mrp/manufacturingPlanningFlow.types'

const emit = defineEmits<{
  completed: []
}>()

const { t } = useI18n()

/** 弹窗可见 */
const visible = ref(false)
/** 当前步骤 */
const currentStep = ref(0)
/** 提交 loading */
const submitLoading = ref(false)
/** 预览 loading */
const previewLoading = ref(false)
/** 当前 MRP 头 ID */
const mrpId = ref<string>('')
/** 预览明细 */
const previewItems = ref<MaterialRequirementsPlanningLine[]>([])

/** 向导表单状态 */
const wizardState = reactive<{
  masterProductionScheduleHeaderId?: string
  options: Required<MrpRunOptions>
}>({
  masterProductionScheduleHeaderId: undefined,
  options: {
    bomType: 2,
    maxBomLevel: 20,
    includeOpenPurchaseOrders: true,
    includePlannedOrders: true,
  },
})

/** 预览列 */
const previewColumns = computed<TableColumnsType<MaterialRequirementsPlanningLine>>(() => [
  { title: t('entity.materialrequirementsplanningline.materialcode'), dataIndex: 'materialCode', key: 'materialCode', width: 120 },
  { title: t('entity.materialrequirementsplanningline.plannedbatch'), dataIndex: 'plannedBatch', key: 'plannedBatch', width: 140 },
  { title: t('entity.materialrequirementsplanningline.grossrequirement'), dataIndex: 'grossRequirement', key: 'grossRequirement', width: 100 },
  { title: t('entity.materialrequirementsplanningline.onhandquantity'), dataIndex: 'onHandQuantity', key: 'onHandQuantity', width: 100 },
  { title: t('entity.materialrequirementsplanningline.scheduledreceipts'), dataIndex: 'scheduledReceipts', key: 'scheduledReceipts', width: 100 },
  { title: t('entity.materialrequirementsplanningline.netrequirement'), dataIndex: 'netRequirement', key: 'netRequirement', width: 100 },
  { title: t('entity.materialrequirementsplanningline.projectedonhand'), dataIndex: 'projectedOnHand', key: 'projectedOnHand', width: 100 }])

/** 确认按钮文案 */
const okText = computed(() => {
  if (currentStep.value === 2) return t('common.page.button.run')
  if (currentStep.value === 4) return t('common.page.button.publish')
  return t('common.page.button.next')
})

/** 确认按钮禁用 */
const okDisabled = computed(() => {
  if (currentStep.value === 0) return !wizardState.masterProductionScheduleHeaderId
  return false
})

/**
 * 按工厂加载默认 MRP 参数（无默认则保留向导内置值）
 * @param plantCode 工厂
 */
async function applyDefaultParameter(plantCode?: string) {
  const plant = plantCode?.trim()
  if (!plant) return
  try {
    const page = await getMrpParameterList({
      plantCode: plant,
      isDefault: 1,
      parameterStatus: 1,
      pageIndex: 1,
      pageSize: 1,
    })
    const row = page?.data?.[0]
    if (!row) return
    wizardState.options = {
      bomType: Number(row.bomType ?? 2),
      maxBomLevel: Number(row.maxBomLevel ?? 20),
      includeOpenPurchaseOrders: Number(row.includeOpenPurchaseOrders ?? 1) === 1,
      includePlannedOrders: Number(row.includePlannedOrders ?? 1) === 1,
    }
  } catch {
    // 无参数表或未建表时保持向导默认值
  }
}

/**
 * 打开向导
 * @param record MRP 头记录
 */
async function open(record: {
  materialRequirementsPlanningHeaderId: string
  masterProductionScheduleHeaderId?: string
  plantCode?: string
}) {
  mrpId.value = record.materialRequirementsPlanningHeaderId
  wizardState.masterProductionScheduleHeaderId = record.masterProductionScheduleHeaderId
  wizardState.options = {
    bomType: 2,
    maxBomLevel: 20,
    includeOpenPurchaseOrders: true,
    includePlannedOrders: true,
  }
  currentStep.value = 0
  previewItems.value = []
  visible.value = true
  let plant = record.plantCode
  if (!plant && mrpId.value) {
    try {
      const detail = await getMaterialRequirementsPlanningHeaderById(mrpId.value)
      plant = detail?.plantCode
    } catch {
      plant = undefined
    }
  }
  await applyDefaultParameter(plant)
}

/**
 * 加载预览明细
 */
async function loadPreviewItems() {
  if (!mrpId.value) return
  previewLoading.value = true
  try {
    const result = await getMaterialRequirementsPlanningLineList({
      materialRequirementsPlanningHeaderId: mrpId.value,
      pageIndex: 1,
      pageSize: 200,
    })
    previewItems.value = result.data ?? []
  } finally {
    previewLoading.value = false
  }
}

/**
 * 向导确认
 */
async function handleOk() {
  if (currentStep.value === 0) {
    if (!mrpId.value || !wizardState.masterProductionScheduleHeaderId) return
    submitLoading.value = true
    try {
      const detail = await getMaterialRequirementsPlanningHeaderById(mrpId.value)
      await updateMaterialRequirementsPlanningHeader(mrpId.value, {
        ...detail,
        masterProductionScheduleHeaderId: wizardState.masterProductionScheduleHeaderId,
      } as any)
      currentStep.value = 1
    } finally {
      submitLoading.value = false
    }
    return
  }
  if (currentStep.value === 1) {
    currentStep.value = 2
    return
  }
  if (currentStep.value === 2) {
    submitLoading.value = true
    try {
      await runMrp({
        materialRequirementsPlanningHeaderId: mrpId.value,
        options: { ...wizardState.options },
      })
      message.success(t('logistics.manufacturing.mrp.page.wizard.runSuccess'))
      currentStep.value = 3
      await loadPreviewItems()
    } finally {
      submitLoading.value = false
    }
    return
  }
  if (currentStep.value === 3) {
    currentStep.value = 4
    return
  }
  submitLoading.value = true
  try {
    await publishMrp(mrpId.value)
    message.success(t('logistics.manufacturing.mrp.page.wizard.publishSuccess'))
    visible.value = false
    emit('completed')
  } finally {
    submitLoading.value = false
  }
}

/** 取消向导 */
function handleCancel() {
  visible.value = false
}

defineExpose({ open })
</script>
