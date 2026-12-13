<!-- ======================================== -->
<!-- 项目名称：节拍智控·TaktWise  -->
<!-- 命名空间：@/views/routine/dict/components -->
<!-- 文件名称：DictLineForm.vue -->
<!-- 创建时间：2025-01-20 -->
<!-- 创建人：Takt365(Cursor AI) -->
<!-- 功能描述：字典数据表单组件 -->
<!--  -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="dict-data-form">
    <a-form
      ref="formRef"
      class="takt-generated-form"
      :model="formState"
      :rules="formRulesComputed"
      layout="horizontal"
      label-align="right"
    >
      <!-- 表单字段顺序与 DictLine 接口字段顺序一致 -->
      <a-form-item
        :label="t('entity.dictline.dicttypecode')"
        name="dictHeaderCode"
      >
        <a-input
          v-model:value="formState.dictHeaderCode"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.dictheader.code') })"
          :disabled="true"
        />
      </a-form-item>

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
        :label="t('entity.dictline.culturecode')"
        name="cultureCode"
      >
        <TaktSelect
          v-model:value="formState.cultureCode"
          dict-type="sys_culture_code"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.dictline.culturecode') })"
          disabled
        />
      </a-form-item>

      <a-form-item
        :label="t('entity.dictline.dictlabel')"
        name="dictLabel"
      >
        <a-input
          v-model:value="formState.dictLabel"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.dictline.dictlabel') })"
          :maxlength="40"
        />
      </a-form-item>

      <a-form-item
        :label="t('entity.dictline.i18nkey')"
        name="i18nKey"
      >
        <a-input
          v-model:value="formState.i18nKey"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.dictline.i18nkey') })"
          :maxlength="140"
        />
      </a-form-item>

      <a-form-item
        :label="t('entity.dictline.dictvalue')"
        name="dictValue"
      >
        <a-input
          v-model:value="formState.dictValue"
          :placeholder="t('common.page.form.placeholder.required', { field: t('entity.dictline.dictvalue') })"
          :maxlength="40"
        />
      </a-form-item>

      <a-form-item
        :label="t('entity.dictline.cssclass')"
        name="cssClass"
      >
        <a-input-number
          v-model:value="formState.cssClass"
          :min="0"
          :placeholder="t('common.page.form.placeholder.input', { field: t('entity.dictline.cssclass') })"
          style="width: 100%"
        />
      </a-form-item>

      <a-form-item
        :label="t('entity.dictline.listclass')"
        name="listClass"
      >
        <a-input-number
          v-model:value="formState.listClass"
          :min="0"
          :placeholder="t('common.page.form.placeholder.input', { field: t('entity.dictline.listclass') })"
          style="width: 100%"
        />
      </a-form-item>

      <a-form-item
        :label="t('entity.dictline.extlabel')"
        name="extLabel"
      >
        <a-input
          v-model:value="formState.extLabel"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.dictline.extlabel') })"
          :maxlength="140"
        />
      </a-form-item>

      <a-form-item
        :label="t('entity.dictline.extvalue')"
        name="extValue"
      >
        <a-input
          v-model:value="formState.extValue"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('entity.dictline.extvalue') })"
          :maxlength="140"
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
        />
      </a-form-item>
    </a-form>
  </div>
</template>

<script setup lang="ts">
import { RiQuestionLine } from '@remixicon/vue'
import { useI18n } from 'vue-i18n'
import type { Rule } from 'ant-design-vue/es/form'
import type { DictLine, DictLineCreate, DictLineUpdate } from '@/types/foundation/dictLine.types'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useUserStore } from '@/stores/identity/useUserStore'

const { t } = useI18n()
const tenantStore = useTenantStore()
const userStore = useUserStore()

/** 弹窗表单：`DictLineCreate` 中 `extLabel`/`extValue`/`remark` 为可选时与 `a-input`/`a-textarea` 在 exactOptionalPropertyTypes 下不兼容，此处收窄为必填 `string`（空串表示未填）。 */
type DictLineFormState = Omit<DictLineCreate, 'extLabel' | 'extValue' | 'remark' | 'extField'> & {
  extLabel: string
  extValue: string
  extField: string
  remark: string
  dictLineId?: string
}

// ========================================
// Props & Emits
// ========================================

interface Props {
  formData?: DictLine | null
  dictHeaderCode?: string
  dictHeaderId?: string
  loading?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  formData: null,
  dictHeaderCode: '',
  dictHeaderId: '',
  loading: false
})

// ========================================
// 数据定义
// ========================================

const formRef = ref()

/** 表单状态（与 DictLine 接口字段顺序一致） */
const formState = reactive<DictLineFormState>({
  tenantCode: '',
  cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
  dictHeaderId: '',
  dictHeaderCode: '',
  dictLabel: '',
  dictValue: '',
  i18nKey: '',
  extLabel: '',
  extValue: '',
  extField: '',
  cssClass: 0,
  listClass: 0,
  isDefault: 0,
  remark: ''
})

const formRulesComputed = computed<Record<string, Rule[]>>(() => ({
  cultureCode: [
    { required: true, message: t('common.page.form.placeholder.required', { field: t('entity.dictline.culturecode') }), trigger: 'change' }
  ],
  dictLabel: [
    { required: true, message: t('common.page.form.placeholder.required', { field: t('entity.dictline.dictlabel') }), trigger: 'blur' }
  ],
  dictValue: [
    { required: true, message: t('common.page.form.placeholder.required', { field: t('entity.dictline.dictvalue') }), trigger: 'blur' }
  ]
}))

// ========================================
// 方法定义
// ========================================

/** 监听 formData 变化，同步编辑/新增表单 */
watch(
  () => props.formData,
  (newData) => {
    if (newData) {
      Object.assign(formState, {
        dictLineId: newData.dictLineId,
        tenantCode: newData.tenantCode || tenantStore.tenantCode,
        cultureCode: newData.cultureCode || '',
        dictHeaderId: newData.dictHeaderId || props.dictHeaderId,
        dictHeaderCode: newData.dictHeaderCode || props.dictHeaderCode,
        dictLabel: newData.dictLabel || '',
        i18nKey: newData.i18nKey || '',
        dictValue: newData.dictValue || '',
        cssClass: newData.cssClass ?? 0,
        listClass: newData.listClass ?? 0,
        isDefault: newData.isDefault ?? 0,
        extLabel: newData.extLabel || '',
        extValue: newData.extValue || '',
        extField: newData.extField || '',
        remark: newData.remark || ''
      })
    } else {
      Object.assign(formState, {
        dictLineId: undefined,
        tenantCode: tenantStore.tenantCode,
        cultureCode: userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '',
        dictHeaderId: props.dictHeaderId || '',
        dictHeaderCode: props.dictHeaderCode || '',
        dictLabel: '',
        i18nKey: '',
        dictValue: '',
        cssClass: 0,
        listClass: 0,
        isDefault: 0,
        extLabel: '',
        extValue: '',
        extField: '',
        remark: ''
      })
    }
  },
  { immediate: true, deep: true }
)

/** 监听 dictHeaderCode 和 dictHeaderId 变化（新增模式） */
watch(
  () => [props.dictHeaderCode, props.dictHeaderId],
  ([newCode, newId]) => {
    if (!props.formData) {
      formState.dictHeaderCode = newCode || ''
      formState.dictHeaderId = newId || ''
    }
  },
  { immediate: true }
)

/** 表单验证 */
const validate = async () => {
  await formRef.value?.validate()
}

/**
 * 获取表单数据（按 DictLine 接口字段顺序）
 * @returns {DictLineCreate | DictLineUpdate} 提交载荷
 */
const getFormData = (): DictLineCreate | DictLineUpdate => {
  const baseData: DictLineCreate & { dictLineId?: string } = {
    tenantCode: formState.tenantCode || tenantStore.tenantCode,
    cultureCode: formState.cultureCode || userStore.userInfo?.companyDefaultCulture || userStore.userInfo?.cultureCode || '',
    dictHeaderId: formState.dictHeaderId,
    dictHeaderCode: formState.dictHeaderCode,
    dictLabel: formState.dictLabel,
    i18nKey: formState.i18nKey,
    dictValue: formState.dictValue,
    cssClass: formState.cssClass,
    listClass: formState.listClass,
    isDefault: formState.isDefault,
    extLabel: formState.extLabel || undefined,
    extValue: formState.extValue || undefined,
    extField: formState.extField || undefined,
    remark: formState.remark || undefined
  }
  if (formState.dictLineId) {
    baseData.dictLineId = formState.dictLineId
  }
  return baseData
}

// ========================================
// 暴露方法
// ========================================

defineExpose({
  validate,
  getFormData
})
</script>

<style scoped lang="css">
.dict-data-form {
  padding: 16px 0;
}
</style>
