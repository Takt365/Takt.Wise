<!-- ======================================== -->
<!-- 项目名称：节拍智控·TaktWise  -->
<!-- 命名空间：@/views/foundation/i18n/components -->
<!-- 文件名称：CultureLineTransposedForm.vue -->
<!-- 创建时间：2026-01-29 -->
<!-- 创建人：Takt365(Cursor AI) -->
<!-- 功能描述：翻译转置表单，用于创建/编辑一个 i18n 键下的所有语言翻译 -->
<!--  -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="cultureLine-transposed-form">
    <a-form
      ref="formRef"
      class="takt-generated-form"
      :model="formState"
      :rules="formRules"
      layout="horizontal"
      label-align="right"
    >
      <a-form-item
        :label="t('entity.cultureLine.i18nkey')"
        name="i18nKey"
      >
        <a-input
          v-model:value="formState.i18nKey"
          :placeholder="t('common.page.form.placeholder.input', { field: t('entity.cultureLine.i18nkey') })"
          :disabled="isEdit"
        />
      </a-form-item>
      <a-form-item
        :label="t('entity.cultureLine.resourcetype')"
        name="resourceType"
      >
        <TaktSelect
          v-model:value="formState.resourceType"
          dict-type="sys_resource_type"
          allow-clear
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.cultureLine.resourcetype') })"
          :disabled="props.loading"
        />
      </a-form-item>
      <a-form-item
        :label="t('entity.cultureLine.resourcegroup')"
        name="resourceGroup"
      >
        <TaktTreeSelect
          v-model:value="formState.resourceGroup"
          api-url="TaktMenus/tree-options"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.cultureLine.resourcegroup') })"
          allow-clear
          :field-names="{ label: 'dictLabel', value: 'dictValue' }"
          :disabled="props.loading"
        />
      </a-form-item>
      <a-divider orientation="left">
        {{ t('entity.cultureheader.translationlist') }}
      </a-divider>
      <a-form-item
        v-for="culture in cultureHeaderList"
        :key="culture.cultureCode"
        :label="culture.label"
        :name="['translations', culture.cultureCode]"
      >
        <a-input
          :value="formState.translations[culture.cultureCode] ?? ''"
          @update:value="(val) => { formState.translations[culture.cultureCode] = val }"
          :placeholder="t('common.page.form.placeholder.required', { field: culture.label })"
        />
      </a-form-item>
      <a-form-item
        :label="t('common.page.entity.remark')"
        name="remark"
      >
        <a-textarea
          v-model:value="formState.remark"
          :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.remark') })"
          :rows="2"
        />
      </a-form-item>
    </a-form>
  </div>
</template>

<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import type { Rule } from 'ant-design-vue/es/form'
import { getCultureOptions } from '@/api/foundation/cultureHeader.api'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import type { CultureLine } from '@/types/foundation/cultureLine.types'

/** 区域文化选项（转置表单按语言列展开） */
interface CultureOptionItem {
  cultureHeaderId: string
  cultureCode: string
  label: string
}

/** 转置表单 getFormData 返回值 */
export interface CultureLineTransposedFormData {
  i18nKey: string
  resourceType: string
  resourceGroup: string
  remark: string
  translations: Record<string, string>
  cultureLineIds: Record<string, string>
  cultureHeaderIds: Record<string, string>
}

interface Props {
  /** 编辑模式下，传入该 i18n 键下的所有翻译 */
  formData?: CultureLine[] | null
  /** 提交 loading */
  loading?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  formData: null,
  loading: false
})

const { t } = useI18n()
/** 字典缓存（sys_resource_type 等） */
const dictLineStore = useDictLineStore()

/** 表单 ref */
const formRef = ref()
/** 区域文化列表 */
const cultureHeaderList = ref<CultureOptionItem[]>([])
/** 区域文化列表 loading */
const cultureHeaderListLoading = ref(false)

/** 表单绑定状态 */
const formState = reactive<CultureLineTransposedFormData>({
  i18nKey: '',
  resourceType: 'frontend',
  resourceGroup: '',
  remark: '',
  translations: {},
  cultureLineIds: {},
  cultureHeaderIds: {}
})

/** 是否编辑模式 */
const isEdit = computed(() => Boolean(props.formData && props.formData.length > 0))

/** 校验规则 */
const formRules = computed<Record<string, Rule[]>>(() => ({
  i18nKey: [{ required: true, message: t('common.page.form.placeholder.required', { field: t('entity.cultureLine.i18nkey') }), trigger: 'blur' }],
  resourceType: [{ required: true, message: t('common.page.form.placeholder.select', { field: t('entity.cultureLine.resourcetype') }), trigger: 'change' }],
  resourceGroup: [{ required: true, message: t('common.page.form.placeholder.select', { field: t('entity.cultureLine.resourcegroup') }), trigger: 'change' }]
}))

/**
 * 解析资源类别（字典 sys_resource_type：frontend/backend）
 * @param value 原始值
 * @returns {string} 资源类别
 */
function parseResourceType(value: unknown): string {
  const text = value == null ? '' : String(value).trim()
  return text || 'frontend'
}

/**
 * 解析资源分组
 * @param value 原始值
 * @returns {string} 资源分组
 */
function parseResourceGroup(value: unknown): string {
  if (value == null) return ''
  return String(value).trim()
}

/**
 * 初始化各语言翻译输入槽位
 * @returns {void}
 */
function initCultureLineSlots() {
  cultureHeaderList.value.forEach((culture) => {
    if (!(culture.cultureCode in formState.translations)) {
      formState.translations[culture.cultureCode] = ''
    }
    if (!(culture.cultureCode in formState.cultureHeaderIds)) {
      formState.cultureHeaderIds[culture.cultureCode] = culture.cultureHeaderId
    }
  })
}

/**
 * 加载区域文化列表
 * @returns {Promise<void>}
 */
async function loadCultureList() {
  try {
    cultureHeaderListLoading.value = true
    const listRaw = (await getCultureOptions()) as unknown[]
    cultureHeaderList.value = listRaw.map((x) => {
      const r = x as Record<string, unknown>
      return {
        cultureHeaderId: String(r['extValue'] ?? ''),
        cultureCode: String(r['dictValue'] ?? ''),
        label: `${String(r['dictLabel'] ?? '')} (${String(r['extLabel'] ?? r['dictValue'] ?? '')})`
      }
    })
    initCultureLineSlots()
  } finally {
    cultureHeaderListLoading.value = false
  }
}

watch(
  () => props.formData,
  (v) => {
    if (v && v.length > 0) {
      const first = v[0]!
      formState.i18nKey = first.i18nKey ?? ''
      formState.resourceType = parseResourceType(first.resourceType)
      formState.resourceGroup = parseResourceGroup(first.resourceGroup)
      formState.remark = first.remark ?? ''
      formState.translations = {}
      formState.cultureLineIds = {}
      formState.cultureHeaderIds = {}
      v.forEach((tr) => {
        if (tr.cultureCode) {
          formState.translations[tr.cultureCode] = tr.cultureLineText ?? ''
          formState.cultureLineIds[tr.cultureCode] = tr.cultureLineId ?? ''
          formState.cultureHeaderIds[tr.cultureCode] = tr.cultureHeaderId ?? ''
        }
      })
      cultureHeaderList.value.forEach((culture) => {
        if (!(culture.cultureCode in formState.translations)) {
          formState.translations[culture.cultureCode] = ''
          formState.cultureHeaderIds[culture.cultureCode] = culture.cultureHeaderId
        }
      })
    } else {
      formState.i18nKey = ''
      formState.resourceType = 'frontend'
      formState.resourceGroup = ''
      formState.remark = ''
      formState.translations = {}
      formState.cultureLineIds = {}
      formState.cultureHeaderIds = {}
      initCultureLineSlots()
    }
  },
  { immediate: true, deep: true }
)

onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
  loadCultureList()
})

/**
 * 校验表单
 * @returns {Promise<void>}
 */
async function validate() {
  await formRef.value?.validate()
}

/**
 * 获取提交数据
 * @returns {CultureLineTransposedFormData} 转置表单数据
 */
function getFormData(): CultureLineTransposedFormData {
  return {
    i18nKey: formState.i18nKey,
    resourceType: formState.resourceType,
    resourceGroup: formState.resourceGroup,
    remark: formState.remark,
    translations: { ...formState.translations },
    cultureLineIds: { ...formState.cultureLineIds },
    cultureHeaderIds: { ...formState.cultureHeaderIds }
  }
}

defineExpose({ validate, getFormData })
</script>

<style scoped lang="css">
.cultureLine-transposed-form {
  padding: 0;
  max-height: 60vh;
  overflow-y: auto;
}
</style>
