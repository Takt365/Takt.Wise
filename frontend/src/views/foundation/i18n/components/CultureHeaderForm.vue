<!-- ======================================== -->
<!-- 项目名称：节拍智控·TaktWise  -->
<!-- 命名空间：@/views/foundation/i18n/components -->
<!-- 文件名称：CultureHeaderForm.vue -->
<!-- 创建时间：2025-01-20 -->
<!-- 创建人：Takt365(Cursor AI) -->
<!-- 功能描述：区域文化表单（新增/编辑）；defineExpose validate、getFormData、resetFields -->
<!--  -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="culture-form">
    <a-form
      ref="formRef"
      class="takt-generated-form"
      :model="formState"
      :rules="formRules"
      layout="horizontal"
      label-align="right"
    >
      <a-form-item
        :label="t('common.page.entity.tenantcode')"
        name="tenantCode"
      >
        <a-input
          v-model:value="formState.tenantCode"
          disabled
        />
      </a-form-item>
      <a-form-item
        :label="t('entity.cultureheader.code')"
        name="cultureCode"
      >
        <TaktSelect
          v-model:value="formState.cultureCode"
          dict-type="sys_culture_code"
          allow-clear
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.cultureheader.code') })"
          :disabled="props.loading || !!formState.cultureHeaderId"
        />
      </a-form-item>
      <a-form-item
        :label="t('entity.cultureheader.nativename')"
        name="nativeName"
      >
        <a-input
          v-model:value="formState.nativeName"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.cultureheader.nativename') })"
          :maxlength="40"
          :disabled="props.loading || !!formState.cultureHeaderId"
        />
      </a-form-item>
      <a-form-item
        :label="t('entity.cultureheader.icon')"
        name="icon"
      >
        <a-input
          v-model:value="formState.icon"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.cultureheader.icon') })"
          :disabled="props.loading"
        />
      </a-form-item>
      <a-form-item
        :label="t('entity.cultureheader.isdefault')"
        name="isDefault"
      >
        <TaktSelect
          v-model:value="formState.isDefault"
          dict-type="sys_yes_no"
          allow-clear
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.cultureheader.isdefault') })"
          :disabled="props.loading"
        />
      </a-form-item>
      <a-form-item
        name="extField"
        class="takt-form-item-ext-field"
      >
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
          :disabled="props.loading"
        />
      </a-form-item>
      <a-form-item
        :label="t('common.page.entity.remark')"
        name="remark"
      >
        <a-textarea
          v-model:value="formState.remark"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.remark') })"
          :rows="3"
          :disabled="props.loading"
        />
      </a-form-item>
    </a-form>
  </div>
</template>

<script setup lang="ts">
import { RiQuestionLine } from '@remixicon/vue'
import { useI18n } from 'vue-i18n'
import type { Rule } from 'ant-design-vue/es/form'
import type { CultureHeader, CultureHeaderCreate, CultureHeaderUpdate } from '@/types/foundation/cultureHeader.types'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'

const SYS_CULTURE_CODE_DICT = 'sys_culture_code'

type CultureHeaderFormState = Omit<CultureHeaderCreate, 'icon' | 'remark' | 'lines' | 'ExtField' | 'extField' | 'sortOrder'> & {
  cultureHeaderId?: string
  icon: string
  remark: string
  extField: string
  tenantCode: string
}

interface Props {
  /** 编辑模式下的区域文化数据 */
  formData?: CultureHeader | null
  /** 提交 loading */
  loading?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  formData: null,
  loading: false
})

const { t } = useI18n()
/** 当前租户编码（Create DTO 必填，与请求头 X-Tenant-Code 一致） */
const tenantStore = useTenantStore()
/** 字典缓存（cultureCode → nativeName 取自 DictLabel） */
const dictLineStore = useDictLineStore()

/** 表单 ref */
const formRef = ref()
/** 表单绑定状态 */
const formState = reactive<CultureHeaderFormState>(createEmptyFormState())

/** 校验规则 */
const formRules = computed<Record<string, Rule[]>>(() => ({
  cultureCode: [
    { required: true, message: t('common.page.form.placeholder.select', { field: t('entity.cultureheader.code') }), trigger: 'change' }
  ],
  nativeName: [
    { required: true, message: t('common.page.form.placeholder.required', { field: t('entity.cultureheader.nativename') }), trigger: 'blur' }
  ]
}))

/**
 * 空表单初始态
 * @returns {CultureHeaderFormState} 初始状态
 */
function createEmptyFormState(): CultureHeaderFormState {
  return {
    tenantCode: tenantStore.tenantCode || '',
    cultureCode: '',
    nativeName: '',
    icon: '',
    isDefault: 1,
    extField: '',
    remark: ''
  }
}

/**
 * 将 CultureHeader DTO 灌入表单
 * @param data 区域文化 DTO；为空则重置
 */
function applyFormData(data: CultureHeader | null | undefined) {
  if (data) {
    Object.assign(formState, {
      cultureHeaderId: data.cultureHeaderId,
      tenantCode: data.tenantCode || tenantStore.tenantCode || '',
      cultureCode: data.cultureCode || '',
      nativeName: data.nativeName || '',
      icon: data.icon || '',
      isDefault: data.isDefault ?? 1,
      extField: data.extField || '',
      remark: data.remark || ''
    })
  } else {
    Object.assign(formState, createEmptyFormState(), { cultureHeaderId: undefined })
  }
}

watch(
  () => props.formData,
  (newData) => {
    applyFormData(newData)
  },
  { immediate: true, deep: true }
)

/**
 * 新增时选择区域编码：NativeName 与 sys_culture_code.DictLabel 对齐（本族语 + 地区缩写）
 * @param code BCP47 区域编码
 */
function applyNativeNameFromCultureDict(code: string | undefined) {
  if (!code?.trim() || formState.cultureHeaderId) {
    return
  }
  const option = dictLineStore.getDictOption(code, SYS_CULTURE_CODE_DICT)
  const nativeLabel = option?.dictLabel?.trim()
  if (nativeLabel) {
    formState.nativeName = nativeLabel
  }
}

watch(
  () => formState.cultureCode,
  (code) => {
    applyNativeNameFromCultureDict(code)
  }
)

onMounted(async () => {
  await dictLineStore.loadAllDictLineAsync()
  applyNativeNameFromCultureDict(formState.cultureCode)
})

/**
 * 校验表单
 * @returns {Promise<void>}
 */
async function validate() {
  await formRef.value?.validate()
}

/**
 * 重置表单
 * @returns {void}
 */
function resetFields() {
  formRef.value?.resetFields()
  applyFormData(props.formData)
}

/**
 * 获取提交 DTO（CultureHeaderCreate / CultureHeaderUpdate）
 * @returns {CultureHeaderCreate | CultureHeaderUpdate} 区域文化 DTO
 */
function getFormData(): CultureHeaderCreate | CultureHeaderUpdate {
  const tenantCode = tenantStore.tenantCode?.trim() || ''
  const base = {
    tenantCode,
    cultureCode: formState.cultureCode,
    nativeName: formState.nativeName,
    icon: formState.icon || undefined,
    isDefault: formState.isDefault,
    extField: formState.extField || undefined,
    remark: formState.remark || undefined
  } as CultureHeaderCreate
  if (formState.cultureHeaderId) {
    return { ...base, cultureHeaderId: formState.cultureHeaderId } as CultureHeaderUpdate
  }
  return base
}

defineExpose({
  validate,
  getFormData,
  resetFields
})
</script>
