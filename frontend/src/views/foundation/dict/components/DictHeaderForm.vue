<!-- ======================================== -->
<!-- 项目名称：节拍智控·TaktWise  -->
<!-- 命名空间：@/views/routine/dict/type/components -->
<!-- 文件名称：DictHeaderForm.vue -->
<!-- 创建时间：2025-01-20 -->
<!-- 创建人：Takt365(Cursor AI) -->
<!-- 功能描述：字典类型表单组件，包含主表和子表（字典数据） -->
<!--  -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="dict-type-form">
    <a-tabs v-model:active-key="activeTab">
      <!-- 主表：字典类型信息 -->
      <a-tab-pane
        key="main"
        :tab="t('common.page.form.tabs.basicinfo')"
      >
        <a-form
          ref="mainFormRef"
          class="takt-generated-form"
          :model="mainFormState"
          :rules="mainFormRules"
          layout="horizontal"
          label-align="right"
        >
          <a-form-item
            :label="t('entity.dictheader.code')"
            name="dictHeaderCode"
          >
            <a-input
              v-model:value="mainFormState.dictHeaderCode"
              :maxlength="140"
              :placeholder="t('common.page.form.placeholder.required', { field: t('entity.dictheader.code') })"
              :disabled="!!props.formData?.dictHeaderId"
            />
          </a-form-item>

          <a-form-item
            :label="t('entity.dictheader.name')"
            name="dictHeaderName"
          >
            <a-input
              v-model:value="mainFormState.dictHeaderName"
              :placeholder="t('common.page.form.placeholder.required', { field: t('entity.dictheader.name') })"
            />
          </a-form-item>

          <a-form-item
            :label="t('entity.dictheader.datasource')"
            name="dataSource"
          >
            <TaktSelect
              v-model:value="mainFormState.dataSource"
              dict-type="sys_data_source"
              :placeholder="t('common.page.form.placeholder.select', { field: t('entity.dictheader.datasource') })"
              allow-clear
            />
          </a-form-item>

          <a-form-item
            v-if="mainFormState.dataSource === 1"
            :label="t('entity.dictheader.dictscript')"
            name="dictScript"
          >
            <a-textarea
              v-model:value="mainFormState.dictScript"
              :placeholder="t('common.page.form.placeholder.required', { field: t('entity.dictheader.dictscript') })"
              :rows="4"
            />
          </a-form-item>

          <a-form-item
            :label="t('entity.dictheader.isbuiltin')"
            name="isBuiltIn"
          >
            <TaktSelect
              v-model:value="mainFormState.isBuiltIn"
              dict-type="sys_yes_no"
              :placeholder="t('common.page.form.placeholder.select', { field: t('entity.dictheader.isbuiltin') })"
              allow-clear
            />
          </a-form-item>

          <a-form-item
            :label="t('entity.dictheader.dictstatus')"
            name="dictStatus"
          >
            <TaktSelect
              v-model:value="mainFormState.dictStatus"
              dict-type="sys_normal_disable"
              :placeholder="t('common.page.form.placeholder.select', { field: t('entity.dictheader.dictstatus') })"
              allow-clear
            />
          </a-form-item>

          <a-form-item
            :label="t('common.page.entity.tenantcode')"
            name="tenantCode"
          >
            <a-input
              v-model:value="mainFormState.tenantCode"
              disabled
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
              v-model:value="mainFormState.extField"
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
              v-model:value="mainFormState.remark"
              :placeholder="t('common.page.form.placeholder.optional', { field: t('common.page.entity.remark') })"
              :rows="3"
            />
          </a-form-item>
        </a-form>
      </a-tab-pane>

      <!-- 子表：字典数据列表 -->
      <a-tab-pane
        key="data"
        :tab="t('entity.dictheader.dictdatalist')"
      >
        <div class="dict-data-toolbar">
          <a-button
            type="primary"
            @click="handleAddDictData"
          >
            <template #icon>
              <PlusOutlined />
            </template>
            {{ t('common.page.button.createrow') }}
          </a-button>
        </div>

        <a-table
          :columns="dictLineColumns"
          :data-source="lines"
          :pagination="false"
          row-key="dictLineId"
          size="small"
        >
          <template #bodyCell="{ column, record, index }">
            <!-- 字典类型ID - 只读 -->
            <template v-if="column.key === 'dictHeaderId'">
              <span style="color: #999">{{ record.dictHeaderId || '-' }}</span>
            </template>
            <!-- 字典类型编码 - 只读 -->
            <template v-else-if="column.key === 'dictHeaderCode'">
              <span>{{ record.dictHeaderCode }}</span>
            </template>
            <!-- 字典标签 - 可编辑 -->
            <template v-else-if="column.key === 'dictLabel'">
              <a-input
                v-if="editingKey === `${record.dictLineId || index}-dictLabel`"
                v-model:value="editingRecord.dictLabel"
                :maxlength="40"
                size="small"
                @blur="handleSaveCell(record, index, 'dictLabel')"
                @press-enter="handleSaveCell(record, index, 'dictLabel')"
                @keydown.esc="handleCancelEdit"
              />
              <span
                v-else
                style="cursor: pointer; padding: 4px 8px; display: inline-block; min-height: 24px; width: 100%"
                @click="handleStartEdit(record, index, 'dictLabel')"
              >
                {{ record.dictLabel || '-' }}
              </span>
            </template>
            <!-- 字典国际化键 - 可编辑 -->
            <template v-else-if="column.key === 'i18nKey'">
              <a-input
                v-if="editingKey === `${record.dictLineId || index}-i18nKey`"
                v-model:value="editingRecord.i18nKey"
                :maxlength="140"
                size="small"
                @blur="handleSaveCell(record, index, 'i18nKey')"
                @press-enter="handleSaveCell(record, index, 'i18nKey')"
                @keydown.esc="handleCancelEdit"
              />
              <span
                v-else
                style="cursor: pointer; padding: 4px 8px; display: inline-block; min-height: 24px; width: 100%"
                @click="handleStartEdit(record, index, 'i18nKey')"
              >
                {{ record.i18nKey || '-' }}
              </span>
            </template>
            <!-- 字典值 - 可编辑 -->
            <template v-else-if="column.key === 'dictValue'">
              <a-input
                v-if="editingKey === `${record.dictLineId || index}-dictValue`"
                v-model:value="editingRecord.dictValue"
                :maxlength="40"
                size="small"
                @blur="handleSaveCell(record, index, 'dictValue')"
                @press-enter="handleSaveCell(record, index, 'dictValue')"
                @keydown.esc="handleCancelEdit"
              />
              <span
                v-else
                style="cursor: pointer; padding: 4px 8px; display: inline-block; min-height: 24px; width: 100%"
                @click="handleStartEdit(record, index, 'dictValue')"
              >
                {{ record.dictValue || '-' }}
              </span>
            </template>
            <!-- CSS类名 - 可编辑 -->
            <template v-else-if="column.key === 'cssClass'">
              <a-input-number
                v-if="editingKey === `${record.dictLineId || index}-cssClass`"
                v-model:value="editingRecord.cssClass"
                :min="0"
                size="small"
                style="width: 100%"
                @blur="handleSaveCell(record, index, 'cssClass')"
                @press-enter="handleSaveCell(record, index, 'cssClass')"
                @keydown.esc="handleCancelEdit"
              />
              <span
                v-else
                style="cursor: pointer; padding: 4px 8px; display: inline-block; min-height: 24px; width: 100%"
                @click="handleStartEdit(record, index, 'cssClass')"
              >
                {{ record.cssClass ?? 0 }}
              </span>
            </template>
            <!-- 列表类名 - 可编辑 -->
            <template v-else-if="column.key === 'listClass'">
              <a-input-number
                v-if="editingKey === `${record.dictLineId || index}-listClass`"
                v-model:value="editingRecord.listClass"
                :min="0"
                size="small"
                style="width: 100%"
                @blur="handleSaveCell(record, index, 'listClass')"
                @press-enter="handleSaveCell(record, index, 'listClass')"
                @keydown.esc="handleCancelEdit"
              />
              <span
                v-else
                style="cursor: pointer; padding: 4px 8px; display: inline-block; min-height: 24px; width: 100%"
                @click="handleStartEdit(record, index, 'listClass')"
              >
                {{ record.listClass ?? 0 }}
              </span>
            </template>
            <!-- 扩展标签 - 可编辑 -->
            <template v-else-if="column.key === 'extLabel'">
              <a-input
                v-if="editingKey === `${record.dictLineId || index}-extLabel`"
                v-model:value="editingRecord.extLabel"
                :maxlength="140"
                size="small"
                @blur="handleSaveCell(record, index, 'extLabel')"
                @press-enter="handleSaveCell(record, index, 'extLabel')"
                @keydown.esc="handleCancelEdit"
              />
              <span
                v-else
                style="cursor: pointer; padding: 4px 8px; display: inline-block; min-height: 24px; width: 100%"
                @click="handleStartEdit(record, index, 'extLabel')"
              >
                {{ record.extLabel || '-' }}
              </span>
            </template>
            <!-- 扩展值 - 可编辑 -->
            <template v-else-if="column.key === 'extValue'">
              <a-input
                v-if="editingKey === `${record.dictLineId || index}-extValue`"
                v-model:value="editingRecord.extValue"
                :maxlength="140"
                size="small"
                @blur="handleSaveCell(record, index, 'extValue')"
                @press-enter="handleSaveCell(record, index, 'extValue')"
                @keydown.esc="handleCancelEdit"
              />
              <span
                v-else
                style="cursor: pointer; padding: 4px 8px; display: inline-block; min-height: 24px; width: 100%"
                @click="handleStartEdit(record, index, 'extValue')"
              >
                {{ record.extValue || '-' }}
              </span>
            </template>
            <!-- 操作列 -->
            <template v-else-if="column.key === 'action'">
              <a-button
                type="link"
                danger
                size="small"
                @click="handleRemoveDictData(index)"
              >
                {{ t('common.page.button.delete') }}
              </a-button>
            </template>
          </template>
        </a-table>
      </a-tab-pane>
    </a-tabs>
  </div>
</template>

<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { RiQuestionLine } from '@remixicon/vue'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { adaptGeneratedRecord } from '@/utils/taktExternalNormalize'
import { PlusOutlined } from '@ant-design/icons-vue'
import type { Rule } from 'ant-design-vue/es/form'
import type { TableColumnsType } from 'ant-design-vue'
import type { DictHeader, DictHeaderCreate, DictHeaderUpdate } from '@/types/foundation/dictHeader.types'
import type { DictLine } from '@/types/foundation/dictLine.types'

const { t } = useI18n()
const tenantStore = useTenantStore()

/** 主表表单状态：`DictHeaderCreate` 中 `dictScript`/`remark` 为可选时推断为 `string | undefined`，与 `a-textarea` 在 exactOptionalPropertyTypes 下要求的 `value: string | number` 不兼容，故在此收窄为必填 `string`（空串表示无内容）。 */
type DictHeaderMainFormState = Omit<DictHeaderCreate, 'dictScript' | 'remark' | 'extField'> & {
  dictScript: string
  remark: string
  extField: string
  dictHeaderId?: string
}

/** 子表行内可编辑列（与模板 bodyCell 分支一致） */
type DictLineEditableField =
  | 'dictLabel'
  | 'i18nKey'
  | 'dictValue'
  | 'cssClass'
  | 'listClass'
  | 'extLabel'
  | 'extValue'

/** 子表行内编辑缓冲区：禁止 `Partial<DictLine>`，否则 `v-model` 与 exactOptionalPropertyTypes 不兼容 */
type DictLineInlineEditState = {
  dictLabel: string
  i18nKey: string
  dictValue: string
  cssClass: number
  listClass: number
  extLabel: string
  extValue: string
}

function dictLineToInlineEditState(r: DictLine): DictLineInlineEditState {
  return {
    dictLabel: r.dictLabel ?? '',
    i18nKey: r.i18nKey ?? '',
    dictValue: r.dictValue ?? '',
    cssClass: r.cssClass ?? 0,
    listClass: r.listClass ?? 0,
    extLabel: r.extLabel ?? '',
    extValue: r.extValue ?? ''
  }
}

function emptyDictLineInlineEditState(): DictLineInlineEditState {
  return {
    dictLabel: '',
    i18nKey: '',
    dictValue: '',
    cssClass: 0,
    listClass: 0,
    extLabel: '',
    extValue: ''
  }
}

// ========================================
// Props & Emits
// ========================================

interface Props {
  formData?: DictHeader | null
  loading?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  formData: null,
  loading: false
})

// ========================================
// 数据定义
// ========================================

const activeTab = ref('main')
const mainFormRef = ref()
const lines = ref<DictLine[]>([])

// 行内编辑状态
const editingKey = ref<string>('')
const editingRecord = ref<DictLineInlineEditState>(emptyDictLineInlineEditState())
const editingIndex = ref<number>(-1)

const mainFormState = reactive<DictHeaderMainFormState>({
  dictHeaderCode: '',
  dictHeaderName: '',
  dataSource: 0,
  dictScript: '',
  isBuiltIn: 1,
  dictStatus: 1,
  tenantCode: '',
  extField: '',
  remark: ''
})

const mainFormRules = computed<Record<string, Rule[]>>(() => ({
  dictHeaderCode: [
    { required: true, message: t('common.page.form.placeholder.required', { field: t('entity.dictheader.code') }), trigger: 'blur' }
  ],
  dictHeaderName: [
    { required: true, message: t('common.page.form.placeholder.required', { field: t('entity.dictheader.name') }), trigger: 'blur' }
  ],
  dataSource: [
    { required: true, message: t('common.page.form.placeholder.select', { field: t('entity.dictheader.datasource') }), trigger: 'change' }
  ],
  dictScript: [
    {
      validator: (_rule, value) => {
        if (mainFormState.dataSource === 1 && !value) {
          return Promise.reject(t('common.page.form.placeholder.required', { field: t('entity.dictheader.dictscript') }))
        }
        return Promise.resolve()
      },
      trigger: 'blur'
    }
  ]
}))

// 字典数据子表列定义（与 DictLine 接口字段顺序一致；列标题与后端 entity.dictline 种子对齐）
const dictLineColumns = computed<TableColumnsType>(() => [
  {
    title: t('entity.dictline.dicttypeid'),
    dataIndex: 'dictHeaderId',
    key: 'dictHeaderId',
    width: 120
  },
  {
    title: t('entity.dictline.dicttypecode'),
    dataIndex: 'dictHeaderCode',
    key: 'dictHeaderCode',
    width: 150
  },
  {
    title: t('entity.dictline.dictlabel'),
    dataIndex: 'dictLabel',
    key: 'dictLabel',
    width: 150
  },
  {
    title: t('entity.dictline.i18nkey'),
    dataIndex: 'i18nKey',
    key: 'i18nKey',
    width: 200,
    ellipsis: true
  },
  {
    title: t('entity.dictline.dictvalue'),
    dataIndex: 'dictValue',
    key: 'dictValue',
    width: 150
  },
  {
    title: t('entity.dictline.cssclass'),
    dataIndex: 'cssClass',
    key: 'cssClass',
    width: 100
  },
  {
    title: t('entity.dictline.listclass'),
    dataIndex: 'listClass',
    key: 'listClass',
    width: 100
  },
  {
    title: t('entity.dictline.extlabel'),
    dataIndex: 'extLabel',
    key: 'extLabel',
    width: 150,
    ellipsis: true
  },
  {
    title: t('entity.dictline.extvalue'),
    dataIndex: 'extValue',
    key: 'extValue',
    width: 150,
    ellipsis: true
  },
  {
    title: t('common.action.operation'),
    key: 'action',
    width: 80,
    fixed: 'right'
  }
])

// ========================================
// 方法定义
// ========================================

// 监听 formData 变化
watch(
  () => props.formData,
  (newData) => {
    if (newData) {
      // 编辑模式：填充主表数据（按 DictHeader 接口字段顺序）
      Object.assign(mainFormState, {
        dictHeaderId: newData.dictHeaderId,
        dictHeaderCode: newData.dictHeaderCode || '',
        dictHeaderName: newData.dictHeaderName || '',
        dataSource: newData.dataSource ?? 0,
        dictScript: newData.dictScript || '',
        isBuiltIn: newData.isBuiltIn ?? 1,
        dictStatus: newData.dictStatus ?? 1,
        tenantCode: newData.tenantCode || tenantStore.tenantCode || '',
        extField: newData.extField || '',
        remark: newData.remark || ''
      })

      // 填充子表数据
      lines.value = ((newData.lines ?? []) as DictLine[]).map(item => ({ ...item }))
    } else {
      // 新增模式：重置表单（按 DictHeader 接口字段顺序）
      Object.assign(mainFormState, {
        dictHeaderId: undefined,
        dictHeaderCode: '',
        dictHeaderName: '',
        dataSource: 0,
        dictScript: '',
        isBuiltIn: 1,
        dictStatus: 1,
        tenantCode: tenantStore.tenantCode || '',
        extField: '',
        remark: ''
      })
      lines.value = []
    }
  },
  { immediate: true, deep: true }
)

// 新增字典数据（按 DictLine 接口字段顺序）
const handleAddDictData = () => {
  lines.value.push({
    dictLineId: `temp_${Date.now()}_${Math.random()}`,
    dictHeaderId: '',
    dictHeaderCode: mainFormState.dictHeaderCode || '',
    cultureCode: 'mul',
    tenantCode: '',
    dictLabel: '',
    i18nKey: '',
    dictValue: '',
    cssClass: 0,
    listClass: 0,
    isDefault: 0,
    extLabel: '',
    extValue: ''
  } as DictLine)
}

// 删除字典数据
const handleRemoveDictData = (index: number) => {
  lines.value.splice(index, 1)
}

// 表单验证
const validate = async () => {
  await mainFormRef.value?.validate()
  
  // 验证子表数据
  for (let i = 0; i < lines.value.length; i++) {
    const item = lines.value[i]
    if (!item) continue
    if (!item.dictLabel || !item.dictValue) {
      throw new Error(
        t('common.data.invalid.row', {
          row: i + 1,
          reason: t('common.validation.required', { field: t('entity.dictline.dictlabel') + t('common.tip.or') + t('entity.dictline.dictvalue') })
        })
      )
    }
  }
}

// 获取表单数据（按 DictHeader 和 DictLine 接口字段顺序）
const getFormData = (): DictHeaderCreate | DictHeaderUpdate => {
  const baseData: any = {
    dictHeaderCode: mainFormState.dictHeaderCode,
    dictHeaderName: mainFormState.dictHeaderName,
    dataSource: mainFormState.dataSource,
    dictScript: mainFormState.dictScript || undefined,
    isBuiltIn: mainFormState.isBuiltIn,
    dictStatus: mainFormState.dictStatus,
    tenantCode: mainFormState.tenantCode || tenantStore.tenantCode || '',
    extField: mainFormState.extField || undefined,
    remark: mainFormState.remark || undefined,
    lines: lines.value
      .filter(item => item.dictLabel && item.dictValue) // 过滤空数据
      .map(item => ({
        dictHeaderId: item.dictHeaderId || '',
        dictHeaderCode: mainFormState.dictHeaderCode,
        dictLabel: item.dictLabel,
        i18nKey: item.i18nKey || '',
        dictValue: item.dictValue,
        cssClass: item.cssClass ?? 0,
        listClass: item.listClass ?? 0,
        isDefault: item.isDefault ?? 0,
        extLabel: item.extLabel || undefined,
        extValue: item.extValue || undefined,
        remark: item.remark || undefined
      }))
  }
  
  if (mainFormState.dictHeaderId) {
    baseData.dictHeaderId = mainFormState.dictHeaderId
  }
  
  return baseData
}

// ========================================
// 行内编辑方法
// ========================================

// 开始编辑单元格（表格 bodyCell 的 record 推断为 Record，此处收窄为 DictLine）
const handleStartEdit = (record: Record<string, unknown>, index: number, field: DictLineEditableField) => {
  const row = adaptGeneratedRecord<DictLine>(record)
  const key = `${row.dictLineId || index}-${field}`
  editingKey.value = key
  editingIndex.value = index
  editingRecord.value = dictLineToInlineEditState(row)
}

// 保存单元格（表单中的子表，直接更新本地数据，不需要调用API）
const handleSaveCell = (record: Record<string, unknown>, index: number, field: DictLineEditableField) => {
  const row = adaptGeneratedRecord<DictLine>(record)
  const key = `${row.dictLineId || index}-${field}`
  if (editingKey.value !== key) return

  const newValue = editingRecord.value[field]

  // 验证必填字段
  if ((field === 'dictLabel' || field === 'dictValue') && !newValue) {
    handleCancelEdit()
    return
  }

  // 更新本地数据
  if (index >= 0 && index < lines.value.length) {
    const cur = lines.value[index]
    if (!cur) return
    lines.value[index] = {
      ...cur,
      [field]: newValue
    } as DictLine
  }

  // 清除编辑状态
  handleCancelEdit()
}

// 取消编辑
const handleCancelEdit = () => {
  editingKey.value = ''
  editingRecord.value = emptyDictLineInlineEditState()
  editingIndex.value = -1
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
.dict-type-form {
  .dict-data-toolbar {
    margin-bottom: 16px;
  }
}
</style>
