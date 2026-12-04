<!-- ======================================== -->
<!-- 项目名称：节拍智控·TaktWise  -->
<!-- 命名空间：@/views/foundation/i18n -->
<!-- 文件名称：index.vue -->
<!-- 创建时间：2025-01-20 -->
<!-- 创建人：Takt365(Cursor AI) -->
<!-- 功能描述：翻译管理（列表/转置 CRUD、导入导出、高级查询与列设置） -->
<!--  -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <div class="foundation-i18n">
    <!-- 查询栏 -->
    <TaktQueryBar
      v-model="cultureLineQueryKeyword"
      :placeholder="t('common.page.form.placeholder.search', { keyword: [t('entity.cultureline.i18nkey'), t('entity.cultureline.culturecode'), t('entity.cultureline.text')].join(t('common.tip.or')) })"
      :loading="cultureLineLoading"
      @search="handleCultureLineSearch"
      @reset="handleCultureLineReset"
    />
    <!-- 工具栏 -->
    <TaktToolsBar
      create-permission="foundation:i18n:create"
      update-permission="foundation:i18n:update"
      delete-permission="foundation:i18n:delete"
      export-permission="foundation:i18n:export"
      :left-actions="cultureLineToolbarLeftActions"
      :show-create="true"
      :show-update="true"
      :show-delete="true"
      :show-export="true"
      :show-advanced-query="true"
      :show-column-setting="true"
      :show-transpose="true"
      :show-refresh="true"
      :create-disabled="false"
      :update-disabled="!cultureLineSelecmedRow"
      :delete-disabled="cultureLineSelecmedRows.length === 0"
      :create-loading="cultureLineLoading"
      :update-loading="cultureLineLoading"
      :delete-loading="cultureLineLoading"
      :export-loading="cultureLineLoading"
      :refresh-loading="cultureLineLoading"
      @create="handleCultureLineCreate"
      @update="handleCultureLineUpdate"
      @delete="handleCultureLineDelete"
      @export="handleCultureLineExport"
      @advanced-query="handleCultureLineAdvancedQuery"
      @column-setting="handleCultureLineColumnSetting"
      @transpose="handleCultureLineTranspose"
      @refresh="handleCultureLineRefresh"
    />
    <!-- 列表模式 -->
    <div
      v-if="cultureLineViewMode === 'list'"
      class="foundation-i18n-cultureLine-table-wrap"
    >
      <TaktSingleTable
        :scroll="tableScroll"
        entity-scope="tenant-core"
        :columns="cultureLineDisplayColumns"
        :data-source="cultureLineDataSource"
        :loading="cultureLineLoading"
        :stripe="true"
        :row-key="getCultureLineListRowKey"
        :row-selection="cultureLineRowSelection"
        :pagination="false"
        @change="() => {}"
      >
        <!-- 字典列渲染 -->
        <template #bodyCell="{ column, record }">
          <template v-if="column.key === 'resourceType'">
            <TaktDictTag
              :value="getCultureLineField(record, 'resourceType')"
              dict-type="sys_resource_type"
            />
          </template>
        </template>
      </TaktSingleTable>
    </div>
    <!-- 转置模式 -->
    <div
      v-else
      class="foundation-i18n-transposed-table-wrap"
    >
      <a-table
        :columns="transposedColumns"
        :data-source="transposedTableRows"
        :row-key="getTransposedTableRowKey"
        :loading="cultureLineLoading"
        :pagination="false"
        size="small"
        bordered
        :scroll="transposedTableScroll"
      >
        <!-- 字典列渲染 -->
        <template #bodyCell="{ column, record }">
          <template v-if="column.key === 'resourceType'">
            <TaktDictTag
              :value="getCultureLineField(record, 'resourceType')"
              dict-type="sys_resource_type"
            />
          </template>
        </template>
      </a-table>
    </div>
    <!-- 分页 -->
    <TaktPagination
      v-model:current="cultureLinePage"
      v-model:page-size="cultureLinePageSize"
      :total="cultureLineTotal"
      @change="handleCultureLinePaginationChange"
      @show-size-change="handleCultureLinePageSizeChange"
    />
    <!-- 翻译表单（多语言转置） -->
    <TaktModal
      v-model:open="cultureLineTransposedFormVisible"
      :title="cultureLineTransposedFormTitle"
      :width="720"
      :confirm-loading="cultureLineTransposedFormLoading"
      @ok="handleCultureLineTransposedFormSubmit"
      @cancel="handleCultureLineTransposedFormCancel"
    >
      <CultureLineTransposedForm
        ref="cultureLineTransposedFormRef"
        :form-data="cultureLineTransposedFormData"
        :loading="cultureLineTransposedFormLoading"
      />
    </TaktModal>
    <!-- 高级查询 -->
    <TaktQueryDrawer
      v-model:open="cultureLineAdvancedVisible"
      :form-model="cultureLineAdvancedForm"
      @submit="handleCultureLineAdvancedSubmit"
      @reset="handleCultureLineAdvancedReset"
    >
      <a-form-item :label="t('entity.cultureline.i18nkey')">
        <a-input
          v-model:value="cultureLineAdvancedForm.i18nKey"
          :placeholder="t('common.page.form.placeholder.input', { field: t('entity.cultureline.i18nkey') })"
          :maxlength="140"
        />
      </a-form-item>
      <a-form-item :label="t('entity.cultureline.culturecode')">
        <a-input
          v-model:value="cultureLineAdvancedForm.cultureCode"
          :placeholder="t('common.page.form.placeholder.input', { field: t('entity.cultureline.culturecode') })"
        />
      </a-form-item>
      <a-form-item :label="t('entity.cultureline.resourcetype')">
        <TaktSelect
          v-model:value="cultureLineAdvancedForm.resourceType"
          dict-type="sys_resource_type"
          allow-clear
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.cultureline.resourcetype') })"
        />
      </a-form-item>
      <a-form-item :label="t('entity.cultureline.resourcegroup')">
        <TaktTreeSelect
          v-model:value="cultureLineAdvancedForm.resourceGroup"
          api-url="TaktMenus/tree-options"
          allow-clear
          :field-names="{ label: 'dictLabel', value: 'dictValue' }"
          :placeholder="t('common.page.form.placeholder.select', { field: t('entity.cultureline.resourcegroup') })"
        />
      </a-form-item>
    </TaktQueryDrawer>
    <!-- 列设置 -->
    <TaktColumnDrawer
      entity-scope="tenant-core"
      v-model:open="cultureLineColumnDrawerVisible"
      :columns="cultureLineListColumns"
      :checked-keys="cultureLineVisibleColumnKeys"
      :id-column-key="'cultureLineId'"
      :action-column-key="'action'"
      @update:checked-keys="handleCultureLineColumnKeysChange"
      @reset="handleCultureLineColumnSettingReset"
    />
    <!-- 区域代码列表弹窗 -->
    <CultureTable v-model:open="cultureHeaderTableVisible" />
  </div>
</template>

<script setup lang="ts">
import { message } from 'ant-design-vue'
import { useI18n } from 'vue-i18n'
import { getTaktDefaultPageIndex, getTaktDefaultPageSize, ensureTaktPaginationConfigAsync } from '@/utils/taktPaged'
import CultureLineTransposedForm from './components/CultureLineTransposedForm.vue'
import CultureTable from './components/CultureTable.vue'
import type { ToolBarAction } from '@/components/business/TaktToolsBar/index.vue'
import {
  getCultureLineList,
  getCultureLineTransposedList,
  createCultureLine,
  updateCultureLine,
  deleteCultureLineById,
  exportCultureLine
} from '@/api/foundation/cultureLine.api'
import type {
  CultureLine,
  CultureLineQuery,
  CultureLineTransposed,
  CultureLineTransposedQuery,
  CultureLineTransposedResult,
  CultureLineCreate,
  CultureLineUpdate
} from '@/types/foundation/cultureLine.types'
import { CreateActionColumn, type ActionRecord } from '@/components/business/TaktActionColumn/index'
import { RiEditLine, RiDeleteBinLine, RiGlobalLine } from '@remixicon/vue'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'

const { t } = useI18n()
/** 当前租户编码（翻译 Create/Update DTO 必填，与请求头 X-Tenant-Code 一致） */
const tenantStore = useTenantStore()
/** 字典缓存（高级查询 sys_resource_type 等） */
const dictLineStore = useDictLineStore()

/**
 * 转置弹窗标题（多语言后缀）
 * @param mode create | edit
 * @returns {string} 标题
 */
function buildTransposedFormTitle(mode: 'create' | 'edit'): string {
  const entity = t('entity.cultureline._self') + t('foundation.i18n.page.cultureLine.multilang.suffix')
  return mode === 'create'
    ? t('common.dialog.title.create', { entity })
    : t('common.dialog.title.edit', { entity })
}

const getCultureLineListRowKey = (record: unknown): string => {
  if (record == null || typeof record !== 'object') return ''
  const id = (record as Record<string, unknown>)['cultureLineId']
  return id != null && String(id) !== '' ? String(id) : ''
}

/** 供表格单元格（如 TaktDictTag）安全取行字段，安全取行字段 */
const getCultureLineField = (record: Record<string, unknown>, field: string): unknown => record?.[field]

const getTransposedTableRowKey = (record: unknown): string => {
  if (record == null || typeof record !== 'object') return ''
  const r = record as Record<string, unknown>
  return [r['i18nKey'], r['resourceType'], r['resourceGroup']].filter((x) => x != null && String(x) !== '').join('|')
}

/**
 * 从异常对象提取可展示消息
 * @param error 捕获的异常
 * @returns {string | undefined} 错误文案
 */
function getErrorMessage(error: unknown): string | undefined {
  if (error instanceof Error) return error.message
  if (typeof error === 'object' && error !== null && 'message' in error) {
    const msg = (error as { message?: unknown }).message
    return typeof msg === 'string' ? msg : undefined
  }
  return undefined
}

/**
 * 翻译高级查询：资源类别（字典 sys_resource_type：frontend/backend）
 * @param value 表单值
 * @returns {string | undefined} 资源类别
 */
function parseCultureLineResourceType(value: string | undefined): string | undefined {
  const trimmed = value?.trim()
  return trimmed ? trimmed : undefined
}

/**
 * 翻译高级查询：资源分组
 * @param value 表单值
 * @returns {string | undefined} 资源分组
 */
function parseCultureLineResourceGroup(value: string | undefined): string | undefined {
  const trimmed = value?.trim()
  return trimmed ? trimmed : undefined
}

/** 翻译高级查询抽屉表单状态 */
type CultureLineAdvancedQueryFormState = {
  KeyWords: string
  i18nKey: string
  cultureCode: string
  resourceType?: string
  resourceGroup: string
}

/** 表格 scroll.y */
const tableScroll = { y: 'calc(100vh - 300px)' } as const
/** 转置表 scroll */
const transposedTableScroll = { x: 'max-content', y: 'calc(100vh - 300px)' } as const

/** 列表 / 转置视图 */
const cultureLineViewMode = ref<'list' | 'transposed'>('list')
/** 列表 loading */
const cultureLineLoading = ref(false)
/** 查询关键字 */
const cultureLineQueryKeyword = ref('')
/** 当前页码 */
const cultureLinePage = ref(getTaktDefaultPageIndex())
/** 每页条数 */
const cultureLinePageSize = ref(getTaktDefaultPageSize())
/** 总条数 */
const cultureLineTotal = ref(0)
/** 列表数据源 */
const cultureLineDataSource = ref<CultureLine[]>([])
/** 选中行 keys */
const cultureLineSelecmedRowKeys = ref<(string | number)[]>([])
/** 选中行 */
const cultureLineSelecmedRows = ref<CultureLine[]>([])
/** 单选行（编辑） */
const cultureLineSelecmedRow = ref<CultureLine | null>(null)
/** 转置表单可见 */
const cultureLineTransposedFormVisible = ref(false)
/** 转置表单标题 */
const cultureLineTransposedFormTitle = ref(buildTransposedFormTitle('create'))
/** 转置表单提交 loading */
const cultureLineTransposedFormLoading = ref(false)
/** 转置表单数据 */
const cultureLineTransposedFormData = ref<CultureLine[] | null>(null)
/** 转置表单 ref */
const cultureLineTransposedFormRef = ref<InstanceType<typeof CultureLineTransposedForm> | null>(null)
/** 高级查询抽屉 */
const cultureLineAdvancedVisible = ref(false)
/** 高级查询表单 */
const cultureLineAdvancedForm = reactive<CultureLineAdvancedQueryFormState>({
  KeyWords: '',
  i18nKey: '',
  cultureCode: '',
  resourceType: undefined,
  resourceGroup: ''
})
/** 列设置抽屉 */
const cultureLineColumnDrawerVisible = ref(false)
/** 可见列 keys */
const cultureLineVisibleColumnKeys = ref<string[]>([])
/** 转置查询结果 */
const transposedResult = ref<CultureLineTransposedResult | null>(null)
/** 区域代码列表弹窗 */
const cultureHeaderTableVisible = ref(false)

/** 工具栏自定义按钮：区域代码（key=tables → takt-button-tables） */
const cultureLineToolbarLeftActions = computed<ToolBarAction[]>(() => [
  {
    key: 'tables',
    label: t('foundation.i18n.page.culture.button'),
    icon: RiGlobalLine,
    permission: 'foundation:i18n:list',
    onClick: () => {
      cultureHeaderTableVisible.value = true
    }
  }
])

type TransposedRow = { i18nKey: string; resourceType: string; resourceGroup: string }

/**
 * 由高级查询表单构建 CultureLine 列表查询参数
 * @param form 高级查询表单
 * @param pageIndex 页码
 * @param pageSize 每页条数
 * @param keyWords 关键字
 * @returns {CultureLineQuery} 查询参数
 */
function buildCultureLineQuery(
  form: CultureLineAdvancedQueryFormState,
  pageIndex: number,
  pageSize: number,
  keyWords?: string
): CultureLineQuery {
  const query: CultureLineQuery = {
    pageIndex,
    pageSize,
  }
  const kw = (keyWords ?? '').trim() || (form.KeyWords ?? '').trim()
  if (kw.length > 0) {
    query.keyWords = kw
  }
  if (form.i18nKey?.trim()) {
    query.i18nKey = form.i18nKey.trim()
  }
  if (form.cultureCode?.trim()) {
    query.cultureCode = form.cultureCode.trim()
  }
  const resourceType = parseCultureLineResourceType(form.resourceType)
  if (resourceType !== undefined) {
    query.resourceType = resourceType
  }
  const resourceGroup = parseCultureLineResourceGroup(form.resourceGroup)
  if (resourceGroup !== undefined) {
    query.resourceGroup = resourceGroup
  }
  return query
}

/**
 * 由高级查询表单构建 CultureLine 转置查询参数
 * @param form 高级查询表单
 * @param pageIndex 页码
 * @param pageSize 每页条数
 * @param keyWords 关键字
 * @returns {CultureLineTransposedQuery} 转置查询参数
 */
function buildCultureLineTransposedQuery(
  form: CultureLineAdvancedQueryFormState,
  pageIndex: number,
  pageSize: number,
  keyWords?: string
): CultureLineTransposedQuery {
  const query: CultureLineTransposedQuery = {
    pageIndex,
    pageSize,
  }
  const kw = (keyWords ?? '').trim() || (form.KeyWords ?? '').trim()
  if (kw.length > 0) {
    query.keyWords = kw
  }
  if (form.i18nKey?.trim()) {
    query.i18nKey = form.i18nKey.trim()
  }
  if (form.cultureCode?.trim()) {
    query.cultureCode = form.cultureCode.trim()
  }
  const resourceType = parseCultureLineResourceType(form.resourceType)
  if (resourceType !== undefined) {
    query.resourceType = resourceType
  }
  const resourceGroup = parseCultureLineResourceGroup(form.resourceGroup)
  if (resourceGroup !== undefined) {
    query.resourceGroup = resourceGroup
  }
  return query
}

/** 翻译列表列 */
const cultureLineListColumns = computed(() => [
  { title: t('common.page.entity.id'), dataIndex: 'cultureLineId', key: 'cultureLineId', width: 120 },
  { title: t('entity.cultureline.i18nkey'), dataIndex: 'i18nKey', key: 'i18nKey', width: 200 },
  { title: t('entity.cultureline.cultureheaderid'), dataIndex: 'cultureHeaderId', key: 'cultureHeaderId', width: 120 },
  { title: t('entity.cultureline.culturecode'), dataIndex: 'cultureCode', key: 'cultureCode', width: 120 },
  { title: t('entity.cultureline.text'), dataIndex: 'cultureLineText', key: 'cultureLineText', width: 240, ellipsis: true },
  { title: t('entity.cultureline.resourcetype'), dataIndex: 'resourceType', key: 'resourceType', width: 100 },
  { title: t('entity.cultureline.resourcegroup'), dataIndex: 'resourceGroup', key: 'resourceGroup', width: 120, ellipsis: true },
  CreateActionColumn<CultureLine>({
    actions: [
      {
        key: 'update',
        label: t('common.page.button.edit'),
        shape: 'plain',
        icon: RiEditLine,
        permission: 'foundation:i18n:update',
        onClick: (record: CultureLine) => handleCultureLineEditOne(record)
      },
      {
        key: 'delete',
        label: t('common.page.button.delete'),
        shape: 'plain',
        icon: RiDeleteBinLine,
        permission: 'foundation:i18n:delete',
        onClick: (record: CultureLine) => handleCultureLineDeleteOne(record)
      }
    ]
  })
])

/** 转置表列（语言列走 customRender；禁止 dataIndex 含点号，Ant Design 会按路径拆分） */
const transposedColumns = computed(() => {
  const order = transposedResult.value?.cultureCodeOrder ?? []
  const base: any[] = [
    { title: t('entity.cultureline.i18nkey'), dataIndex: 'i18nKey', key: 'i18nKey', width: 180, fixed: 'left' as const },
    { title: t('entity.cultureline.resourcetype'), dataIndex: 'resourceType', key: 'resourceType', width: 90, fixed: 'left' as const },
    { title: t('entity.cultureline.resourcegroup'), dataIndex: 'resourceGroup', key: 'resourceGroup', width: 100, fixed: 'left' as const }
  ]
  order.forEach((cultureCode) => {
    base.push({
      title: cultureCode,
      key: `lang_${cultureCode}`,
      width: 120,
      ellipsis: true,
      customRender: ({ record }: { record: Record<string, unknown> }) => {
        const translations = record.translations as Record<string, string> | undefined
        return translations?.[cultureCode] ?? ''
      },
    })
  })
  base.push(
    CreateActionColumn<ActionRecord>({
      actions: [
        {
          key: 'update',
          label: t('common.page.button.edit'),
          shape: 'plain',
          icon: RiEditLine,
          permission: 'foundation:i18n:update',
          onClick: (record: ActionRecord) => handleTransposedEdit(record as TransposedRow)
        },
        {
          key: 'delete',
          label: t('common.page.button.delete'),
          shape: 'plain',
          icon: RiDeleteBinLine,
          permission: 'foundation:i18n:delete',
          onClick: (record: ActionRecord) => handleTransposedDelete(record as TransposedRow)
        }
      ]
    })
  )
  return base
})

/** 转置表行（保留 translations 对象供语言列 customRender） */
const transposedTableRows = computed(() => {
  const list = transposedResult.value?.paged?.data ?? []
  return list.map((item: CultureLineTransposed) => ({
    i18nKey: item.i18nKey,
    resourceType: item.resourceType,
    resourceGroup: item.resourceGroup ?? '',
    translations: item.translations ?? {},
  }))
})

/** 行选择 */
const cultureLineRowSelection = computed(() => ({
  selecmedRowKeys: cultureLineSelecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: CultureLine[]) => {
    cultureLineSelecmedRowKeys.value = keys
    cultureLineSelecmedRows.value = rows
    cultureLineSelecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  }
}))

/** 列设置过滤后的可见列 */
const cultureLineDisplayColumns = computed((): any[] => {
  const keys = cultureLineVisibleColumnKeys.value || []
  const cols: any[] = cultureLineListColumns.value
  if (keys.length === 0) return cols
  const getColumnKey = (col: any): string => {
    const k = col.key || col.dataIndex || col.title
    return k ? String(k) : ''
  }
  const keysSet = new Set(keys.map((k) => String(k)))
  return cols.filter((col: any) => {
    const ck = getColumnKey(col)
    return ck && keysSet.has(ck)
  })
})

/**
 * 按当前视图模式加载列表
 */
function refreshPageData() {
  if (cultureLineViewMode.value === 'list') loadCultureLineList()
  else loadCultureLineTransposed()
}

/** 租户/公司切换时重载列表 */
useTableRefresh(refreshPageData)

/**
 * 加载翻译分页列表
 */
const loadCultureLineList = async () => {
  try {
    cultureLineLoading.value = true
    const query = buildCultureLineQuery(cultureLineAdvancedForm, cultureLinePage.value, cultureLinePageSize.value, cultureLineQueryKeyword.value || undefined)
    const result = await getCultureLineList(query)
    cultureLineDataSource.value = result?.data ?? []
    cultureLineTotal.value = result?.total ?? 0
  } catch (e) {
    logger.error('[CultureLine] 加载列表失败', undefined, e)
    message.error(getErrorMessage(e) || t('common.feedback.load.failed', { target: t('entity.cultureline._self') }))
  } finally {
    cultureLineLoading.value = false
  }
}

/**
 * 加载转置列表
 */
const loadCultureLineTransposed = async () => {
  try {
    cultureLineLoading.value = true
    const query = buildCultureLineTransposedQuery(
      cultureLineAdvancedForm,
      cultureLinePage.value,
      cultureLinePageSize.value,
      cultureLineQueryKeyword.value || undefined
    )
    const result = await getCultureLineTransposedList(query)
    transposedResult.value = result
    cultureLineTotal.value = result.paged?.total ?? 0
  } catch (e) {
    logger.error('[CultureLine] 加载转置失败', undefined, e)
    message.error(t('common.feedback.load.failed', { target: t('entity.cultureline._self') }))
  } finally {
    cultureLineLoading.value = false
  }
}

const handleCultureLineViewModeChange = () => {
  cultureLinePage.value = getTaktDefaultPageIndex()
  refreshPageData()
}

const handleCultureLineTranspose = (isTransposed: boolean) => {
  cultureLineViewMode.value = isTransposed ? 'transposed' : 'list'
  handleCultureLineViewModeChange()
}

const handleCultureLineSearch = () => {
  cultureLinePage.value = getTaktDefaultPageIndex()
  refreshPageData()
}

const handleCultureLineReset = () => {
  cultureLineQueryKeyword.value = ''
  cultureLinePage.value = getTaktDefaultPageIndex()
  Object.assign(cultureLineAdvancedForm, {
    KeyWords: '',
    i18nKey: '',
    cultureCode: '',
    resourceType: undefined,
    resourceGroup: ''
  })
  refreshPageData()
}

const handleCultureLineRefresh = () => {
  refreshPageData()
}

const handleCultureLineAdvancedQuery = () => { cultureLineAdvancedVisible.value = true }
const handleCultureLineColumnSetting = () => { cultureLineColumnDrawerVisible.value = true }
const handleCultureLineColumnKeysChange = (keys: (string | number)[]) => {
  cultureLineVisibleColumnKeys.value = keys.map((k) => String(k))
}
const handleCultureLineColumnSettingReset = () => { cultureLineVisibleColumnKeys.value = [] }
const handleCultureLineAdvancedSubmit = () => {
  cultureLineAdvancedVisible.value = false
  cultureLinePage.value = getTaktDefaultPageIndex()
  refreshPageData()
}
const handleCultureLineAdvancedReset = () => {
  Object.assign(cultureLineAdvancedForm, {
    i18nKey: '',
    cultureCode: '',
    resourceType: undefined,
    resourceGroup: ''
  })
}

const handleCultureLinePaginationChange = (page: number, size: number) => {
  cultureLinePage.value = page
  cultureLinePageSize.value = size
  refreshPageData()
}
const handleCultureLinePageSizeChange = (_current: number, size: number) => {
  cultureLinePage.value = getTaktDefaultPageIndex()
  cultureLinePageSize.value = size
  refreshPageData()
}

const handleCultureLineCreate = () => {
  cultureLineTransposedFormTitle.value = buildTransposedFormTitle('create')
  cultureLineTransposedFormData.value = null
  cultureLineTransposedFormVisible.value = true
}

const handleCultureLineUpdate = async () => {
  if (!cultureLineSelecmedRow.value) {
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.edit'), entity: t('entity.cultureline._self') }))
    return
  }
  await openTransposedEditFromRecord(cultureLineSelecmedRow.value)
}

const handleCultureLineEditOne = (record: CultureLine) => {
  openTransposedEditFromRecord(record)
}

const handleCultureLineDeleteOne = async (record: CultureLine) => {
  if (!record?.cultureLineId) {
    message.warning(t('common.validation.invalid', { field: t('common.page.entity.id') }))
    return
  }
  try {
    cultureLineLoading.value = true
    await deleteCultureLineById(record.cultureLineId)
    message.success(t('common.feedback.deleted'))
    refreshPageData()
    const k = record.cultureLineId
    cultureLineSelecmedRowKeys.value = cultureLineSelecmedRowKeys.value.filter((x) => x !== k)
    cultureLineSelecmedRows.value = cultureLineSelecmedRows.value.filter((r) => r.cultureLineId !== k)
    if (cultureLineSelecmedRow.value?.cultureLineId === k) cultureLineSelecmedRow.value = null
  } catch (e) {
    logger.error('[CultureLine] 删除失败', undefined, e)
    message.error(t('common.feedback.delete.failed'))
  } finally {
    cultureLineLoading.value = false
  }
}

const handleCultureLineDelete = async () => {
  if (cultureLineSelecmedRows.value.length === 0) {
    message.warning(t('common.tip.select.to.action', { action: t('common.page.button.delete'), entity: t('entity.cultureline._self') }))
    return
  }
  const ids = cultureLineSelecmedRows.value.map((r) => r.cultureLineId).filter(Boolean) as string[]
  try {
    cultureLineLoading.value = true
    for (const id of ids) await deleteCultureLineById(id)
    message.success(t('common.feedback.deleted'))
    refreshPageData()
    cultureLineSelecmedRowKeys.value = []
    cultureLineSelecmedRows.value = []
    cultureLineSelecmedRow.value = null
  } catch (e) {
    logger.error('[CultureLine] 删除失败', undefined, e)
    message.error(t('common.feedback.delete.failed'))
  } finally {
    cultureLineLoading.value = false
  }
}

const handleCultureLineExport = async () => {
  try {
    cultureLineLoading.value = true
    const query = buildCultureLineQuery(cultureLineAdvancedForm, 1, 100000, cultureLineQueryKeyword.value || undefined)
    const exportLabel = t('entity.cultureline._self')
    const blob = await exportCultureLine(query, undefined, exportLabel)
    const ts = new Date()
    const padNum = (n: number, w = 2) => String(n).padStart(w, '0')
    const fileName = `${exportLabel}_${ts.getFullYear()}${padNum(ts.getMonth() + 1)}${padNum(ts.getDate())}${padNum(ts.getHours())}${padNum(ts.getMinutes())}${padNum(ts.getSeconds())}.xlsx`
    const url = window.URL.createObjectURL(blob)
    const a = document.createElement('a')
    a.href = url
    a.download = fileName
    document.body.appendChild(a)
    a.click()
    document.body.removeChild(a)
    window.URL.revokeObjectURL(url)
    message.success(t('common.feedback.export.success', { target: t('entity.cultureline._self') }))
  } catch (e) {
    logger.error('[CultureLine] 导出失败', undefined, e)
    message.error(t('common.feedback.export.failed', { target: t('entity.cultureline._self') }))
  } finally {
    cultureLineLoading.value = false
  }
}

/**
 * 按 i18n 键组合加载同组翻译并打开转置编辑表单
 * @param row i18nKey + resourceType + resourceGroup
 */
async function openTransposedEditFromKey(row: TransposedRow) {
  if (!row?.i18nKey) return
  try {
    cultureLineLoading.value = true
    const q: CultureLineQuery = {
      pageIndex: 1,
      pageSize: 10000,
      i18nKey: row.i18nKey,
      resourceType: row.resourceType,
      resourceGroup: row.resourceGroup,
    }
    const { data } = await getCultureLineList(q)
    if (!data || data.length === 0) {
      message.warning(t('common.validation.not.found', { field: t('entity.cultureline.i18nkey') }))
      return
    }
    cultureLineTransposedFormTitle.value = buildTransposedFormTitle('edit')
    cultureLineTransposedFormData.value = data
    cultureLineTransposedFormVisible.value = true
  } catch (e) {
    logger.error('[CultureLine] 获取翻译失败', undefined, e)
    message.error(t('common.feedback.load.data.failed'))
  } finally {
    cultureLineLoading.value = false
  }
}

/**
 * 从列表单条记录打开转置编辑表单
 * @param record 翻译记录
 */
async function openTransposedEditFromRecord(record: CultureLine) {
  if (!record?.i18nKey) return
  await openTransposedEditFromKey({
    i18nKey: record.i18nKey,
    resourceType: record.resourceType ?? 'frontend',
    resourceGroup: record.resourceGroup ?? ''
  })
}

const handleCultureLineTransposedFormSubmit = async () => {
  if (!cultureLineTransposedFormRef.value) return
  try {
    await cultureLineTransposedFormRef.value.validate()
    cultureLineTransposedFormLoading.value = true
    const formData = cultureLineTransposedFormRef.value.getFormData()
    const { i18nKey, resourceType, resourceGroup, remark, translations, cultureLineIds, cultureHeaderIds } = formData
    const results: { success: number; fail: number } = { success: 0, fail: 0 }
    for (const [cultureCode, cultureLineText] of Object.entries(translations)) {
      if (!cultureLineText) continue
      const existingId = cultureLineIds[cultureCode]
      const cultureHeaderIdStr = String(cultureHeaderIds[cultureCode] ?? '')
      const payload: CultureLineCreate = {
        tenantCode: tenantStore.tenantCode?.trim() || '',
        i18nKey,
        cultureCode,
        cultureLineText,
        resourceType,
        cultureHeaderId: cultureHeaderIdStr,
        resourceGroup,
        remark: remark?.trim() || undefined,
      }
      try {
        if (existingId) {
          await updateCultureLine(existingId, { ...payload, cultureLineId: existingId } as CultureLineUpdate)
        } else {
          await createCultureLine(payload)
        }
        results.success++
      } catch {
        results.fail++
      }
    }
    if (results.fail > 0) {
      message.warning(
        t('common.feedback.partial.success', {
          success: results.success,
          fail: results.fail
        })
      )
    } else {
      message.success(t('common.feedback.saved'))
    }
    cultureLineTransposedFormVisible.value = false
    cultureLineTransposedFormData.value = null
    refreshPageData()
  } catch (err: any) {
    if (err?.errorFields) message.warning(t('common.feedback.failed'))
    else {
      logger.error('[CultureLine] 保存失败', undefined, err)
      message.error(t('common.feedback.failed'))
    }
  } finally {
    cultureLineTransposedFormLoading.value = false
  }
}

const handleCultureLineTransposedFormCancel = () => {
  cultureLineTransposedFormVisible.value = false
  cultureLineTransposedFormData.value = null
}

const handleTransposedEdit = (row: TransposedRow) => {
  openTransposedEditFromKey(row)
}

const handleTransposedDelete = async (row: TransposedRow) => {
  if (!row?.i18nKey) return
  try {
    cultureLineLoading.value = true
    const q: CultureLineQuery = {
      pageIndex: 1,
      pageSize: 10000,
      i18nKey: row.i18nKey,
      resourceType: row.resourceType,
      resourceGroup: row.resourceGroup,
    }
    const { data } = await getCultureLineList(q)
    const ids = (data ?? []).map((r: CultureLine) => r.cultureLineId).filter(Boolean) as string[]
    if (ids.length === 0) {
      message.warning(t('common.validation.not.found', { field: t('entity.cultureline.i18nkey') }))
      return
    }
    for (const id of ids) await deleteCultureLineById(id)
    message.success(t('common.feedback.deleted'))
    loadCultureLineTransposed()
  } catch (e) {
    logger.error('[CultureLine] 删除失败', undefined, e)
    message.error(t('common.feedback.delete.failed'))
  } finally {
    cultureLineLoading.value = false
  }
}

onMounted(async () => {
  await ensureTaktPaginationConfigAsync()
  void dictLineStore.loadAllDictLineAsync()
  cultureLinePage.value = getTaktDefaultPageIndex()
  cultureLinePageSize.value = getTaktDefaultPageSize()
  loadCultureLineList()
})
</script>

<style scoped lang="css">
.foundation-i18n {
  display: flex;
  flex-direction: column;
  min-height: 0;
  height: 100%;
}
.foundation-i18n-cultureLine-table-wrap,
.foundation-i18n-transposed-table-wrap {
  flex: 1;
  min-height: 0;
  min-width: 0;
}
</style>
