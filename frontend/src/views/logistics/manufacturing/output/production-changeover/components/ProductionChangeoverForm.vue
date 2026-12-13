<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/output/production-changeover/components -->
<!-- 文件名称：ProductionChangeoverForm.vue -->
<!-- 功能描述：生产切换记录维护表单。新增时按切换类别摊开全部班组一次录入；编辑仍为单班组。defineExpose 提供 validate、getValues、resetFields -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
    :disabled="loading || isMasterProdDateLocked"
  >
    <a-alert
      v-if="isMasterProdDateLocked"
      type="warning"
      show-icon
      class="mb-3 shrink-0"
      :message="prodDateLockedAlertMessage"
    />
    <div
      v-if="isCreateBatch"
      class="flex flex-col gap-4"
    >
      <a-row :gutter="24">
        <a-col :span="12">
          <a-form-item
            :label="pi.label('plantCode')"
            name="plantCode"
          >
            <a-input
              v-model:value="formState.plantCode"
              :placeholder="pi.ph('plantCode')"
              show-count
              :maxlength="4"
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
        <a-col :span="12">
          <a-form-item
            :label="pi.label('prodCategory')"
            name="prodCategory"
          >
            <TaktSelect
              v-model:value="formState.prodCategory"
              dict-type="logistics_manufacturing_prod_category"
              :placeholder="pi.ph('prodCategory')"
            />
          </a-form-item>
        </a-col>
        <a-col :span="12">
          <a-form-item
            :label="pi.label('changeoverCategory')"
            name="changeoverCategory"
          >
            <TaktSelect
              v-model:value="formState.changeoverCategory"
              dict-type="logistics_manufacturing_changeover_category"
              :placeholder="pi.ph('changeoverCategory')"
            />
          </a-form-item>
        </a-col>
        <a-col :span="12">
          <a-form-item
            :label="pi.label('prodDate')"
            name="prodDate"
          >
            <a-date-picker
              v-model:value="formState.prodDate"
              :placeholder="pi.ph('prodDate')"
              value-format="YYYY-MM-DD"
              style="width: 100%"
              :disabled-date="prodDatePickerDisabledDate"
            />
          </a-form-item>
        </a-col>
      </a-row>
      <a-alert
        v-if="gridError"
        type="error"
        show-icon
        :message="gridError"
      />
      <a-spin :spinning="teamGridLoading">
        <a-table
          :columns="matrixColumns"
          :data-source="matrixRows"
          :pagination="false"
          :scroll="{ x: 'max-content' }"
          row-key="key"
          bordered
          size="middle"
        >
          <template #bodyCell="{ column, record }">
            <template v-if="column.dataIndex === 'label'">
              {{ record.label }}
            </template>
            <TaktSelect
              v-else-if="record.kind === 'order' && teamEntries[String(column.dataIndex)]"
              v-model:value="teamEntries[String(column.dataIndex)][record.key]"
              api-url="TaktProductionOrders/options"
              :api-params="orderOptionsParams"
              :placeholder="t('common.page.form.placeholder.select')"
              allow-clear
              class="min-w-40"
              @change="onTeamOrderChange(String(column.dataIndex), record.key)"
            />
            <a-input
              v-else-if="record.kind === 'model' && teamEntries[String(column.dataIndex)]"
              :value="teamEntries[String(column.dataIndex)][record.key]"
              disabled
            />
            <a-input-number
              v-else-if="record.kind === 'number' && teamEntries[String(column.dataIndex)]"
              v-model:value="teamEntries[String(column.dataIndex)][record.key]"
              class="w-full"
              :min="0"
            />
            <a-input-number
              v-else-if="record.kind === 'fixed' && teamEntries[String(column.dataIndex)]"
              :value="readSopMinutes(String(column.dataIndex))"
              class="w-full"
              disabled
            />
            <a-input-number
              v-else-if="record.kind === 'total' && teamEntries[String(column.dataIndex)]"
              :value="teamEntries[String(column.dataIndex)][record.key]"
              class="w-full"
              disabled
            />
          </template>
        </a-table>
      </a-spin>
      <a-row :gutter="24">
        <a-col :span="12">
          <a-form-item
            :label="t('common.page.entity.culturecode')"
            name="cultureCode"
          >
            <a-input
              v-model:value="formState.cultureCode"
              disabled
              :placeholder="t('common.page.form.placeholder.input')"
            />
          </a-form-item>
        </a-col>
        <a-col :span="24">
          <a-form-item
            name="extField"
            class="takt-form-item-ext-field"
          >
            <template #label>
              <span class="takt-form-ext-field-label">
                <a-tooltip
                  :title="t('common.page.entity.extfieldhint')"
                  placement="top"
                >
                  <span class="takt-form-label-hint-icon"><RiQuestionLine class="takt-remix-icon" /></span>
                </a-tooltip>
                <span>{{ pi.label('extField') }}</span>
              </span>
            </template>
            <a-textarea
              v-model:value="formState.extField"
              :placeholder="t('common.page.form.placeholder.extfield')"
              :rows="3"
              show-count
              :maxlength="400"
              allow-clear
            />
          </a-form-item>
        </a-col>
        <a-col :span="24">
          <a-form-item
            :label="pi.label('remark')"
            name="remark"
          >
            <a-textarea
              v-model:value="formState.remark"
              :placeholder="pi.ph('remark')"
              :rows="3"
              show-count
              :maxlength="400"
              allow-clear
            />
          </a-form-item>
        </a-col>
      </a-row>
    </div>
    <a-tabs
      v-else
      v-model:active-key="activeTab"
      class="production-changeover-form-tabs"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/3)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('plantCode')"
                name="plantCode"
              >
                <a-input
                  v-model:value="formState.plantCode"
                  :placeholder="pi.ph('plantCode')"
                  show-count
                  :maxlength="4"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('prodCategory')"
                name="prodCategory"
              >
                <TaktSelect
                  v-model:value="formState.prodCategory"
                  dict-type="logistics_manufacturing_prod_category"
                  :placeholder="pi.ph('prodCategory')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('changeoverCategory')"
                name="changeoverCategory"
              >
                <TaktSelect
                  v-model:value="formState.changeoverCategory"
                  dict-type="logistics_manufacturing_changeover_category"
                  :placeholder="pi.ph('changeoverCategory')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('prodDate')"
                name="prodDate"
              >
                <a-date-picker
                  v-model:value="formState.prodDate"
                  :placeholder="pi.ph('prodDate')"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                  :disabled-date="prodDatePickerDisabledDate"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('TeamCode')"
                name="TeamCode"
              >
                <TaktSelect
                  v-model:value="formState.TeamCode"
                  api-url="TaktProductionTeams/options"
                  :api-params="teamOptionsParams"
                  :placeholder="pi.ph('TeamCode')"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('currentProdOrderCode')"
                name="currentProdOrderCode"
              >
                <TaktSelect
                  v-model:value="formState.currentProdOrderCode"
                  api-url="TaktProductionOrders/options"
                  :placeholder="pi.ph('currentProdOrderCode')"
                  :disabled="!!formData?.productionChangeoverId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('currentModelCode')"
                name="currentModelCode"
              >
                <a-input
                  v-model:value="formState.currentModelCode"
                  :placeholder="pi.ph('currentModelCode')"
                  show-count
                  :maxlength="20"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('changeoverProdOrderCode')"
                name="changeoverProdOrderCode"
              >
                <TaktSelect
                  v-model:value="formState.changeoverProdOrderCode"
                  api-url="TaktProductionOrders/options"
                  :placeholder="pi.ph('changeoverProdOrderCode')"
                  :disabled="!!formData?.productionChangeoverId"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('changeoverModelCode')"
                name="changeoverModelCode"
              >
                <a-input
                  v-model:value="formState.changeoverModelCode"
                  :placeholder="pi.ph('changeoverModelCode')"
                  show-count
                  :maxlength="20"
                  disabled
                />
              </a-form-item>
            </a-col>
</a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-1"
        :tab="t('common.page.form.tabs.basicinfo') + ' (2/3)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="pi.label('changeoverCount')"
                name="changeoverCount"
              >
                <a-input-number
                  v-model:value="formState.changeoverCount"
                  :placeholder="pi.ph('changeoverCount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('changeoverTime')"
                name="changeoverTime"
              >
                <a-input-number
                  v-model:value="formState.changeoverTime"
                  :placeholder="pi.ph('changeoverTime')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('totalChangeoverTime')"
                name="totalChangeoverTime"
              >
                <a-input-number
                  :value="editTotalChangeoverTime"
                  :placeholder="pi.ph('totalChangeoverTime')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col
              v-if="isAssyChangeover"
              :span="12"
            >
              <a-form-item
                :label="pi.label('instrumentSetupTime')"
                name="instrumentSetupTime"
              >
                <a-input-number
                  v-model:value="formState.instrumentSetupTime"
                  :placeholder="pi.ph('instrumentSetupTime')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="pi.label('personCount')"
                name="personCount"
              >
                <a-input-number
                  v-model:value="formState.personCount"
                  :placeholder="pi.ph('personCount')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col
              v-if="!isAssyChangeover"
              :span="12"
            >
              <a-form-item
                :label="pi.label('readSopTime')"
                name="readSopTime"
              >
                <a-input-number
                  :value="readSopMinutes(editTeamCode())"
                  :placeholder="pi.ph('readSopTime')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col
              v-if="isAssyChangeover"
              :span="12"
            >
              <a-form-item
                :label="pi.label('learningTime')"
                name="learningTime"
              >
                <a-input-number
                  v-model:value="formState.learningTime"
                  :placeholder="pi.ph('learningTime')"
                  style="width: 100%"
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
                <a-form-item
                  :label="t('common.page.entity.culturecode')"
                  name="cultureCode"
                >
                  <a-input
                    v-model:value="formState.cultureCode"
                    disabled
                    :placeholder="t('common.page.form.placeholder.input')"
                  />
                </a-form-item>
              </a-col>
            <a-col
              v-if="isAssyChangeover"
              :span="12"
            >
              <a-form-item
                :label="pi.label('totalLearningTime')"
                name="totalLearningTime"
              >
                <a-input-number
                  :value="editTotalLearningTime"
                  :placeholder="pi.ph('totalLearningTime')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col
              v-if="!isAssyChangeover"
              :span="12"
            >
              <a-form-item
                :label="pi.label('totalSopTime')"
                name="totalSopTime"
              >
                <a-input-number
                  :value="editTotalSopTime"
                  :placeholder="pi.ph('totalSopTime')"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-2"
        :tab="t('common.page.form.tabs.basicinfo') + ' (3/3)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="24">
              <a-form-item
                name="extField"
                class="takt-form-item-ext-field"
              >
                <template #label>
                  <span class="takt-form-ext-field-label">
                    <a-tooltip
                      :title="t('common.page.entity.extfieldhint')"
                      placement="top"
                    >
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
              <a-form-item
                :label="pi.label('remark')"
                name="remark"
              >
                <a-textarea
                  v-model:value="formState.remark"
                  :placeholder="pi.ph('remark')"
                  :rows="4"
                  show-count
                  :maxlength="400"
                  allow-clear
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
    </a-tabs>
  </a-form>
</template>

<script setup lang="ts">
/**
 * 生产切换记录实体维护表单 · 由 generate-vue-crud-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/output/production-changeover/components
 */
import { useI18n } from 'vue-i18n'
import { copyUnknownRecord } from '@/utils/taktExternalNormalize'
import type { Rule } from 'ant-design-vue/es/form'
import { message } from 'ant-design-vue'
import type { TableColumnType } from 'ant-design-vue'
import { teamCategoryForChangeover, useProductionChangeoverI18n } from '../composables/useProductionChangeoverI18n'
import { getProductionTeamOptions } from '@/api/logistics/manufacturing/mps/productionTeam.api'
import type { ProductionChangeoverCreate } from '@/types/logistics/manufacturing/output/productionChangeover.types'
import { RiQuestionLine } from '@remixicon/vue'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useUserStore } from '@/stores/identity/useUserStore'
import { getProductionOrderByCode } from '@/api/logistics/manufacturing/aps/productionOrder.api'
import { getModelDestinationByMaterial } from '@/api/logistics/materials/modelDestination.api'
import {
  isOutputProdDateLocked,
  isOutputProdDateSelectable,
  outputProdDatePickerDisabledDate,
  resolveDefaultOutputProdDateYmd,
} from '../../composables/taktOutputProdDateEditLock'
import { useOutputProdDateI18n } from '../../composables/useOutputProdDateI18n'

/** 实体字段 i18n */
const pi = useProductionChangeoverI18n()
const prodDateI18n = useOutputProdDateI18n()

/** i18n 翻译函数 */
const { t } = useI18n()

/** Pinia：租户上下文 */
const tenantStore = useTenantStore()
/** Pinia：用户上下文 */
const userStore = useUserStore()

/**
 * 上下文隔离字段：租户 / 公司 / 公司默认语言（登录或公司切换注入，表单只读）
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
    target.plantCode = tenantStore.currentCompanyRelatedPlant || ''
  }

}
/** 表单内容区高度 class（多 Tab 大表单固定 10 行高度） */
const formContentClass = 'takt-form-content-rows-10'
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: Partial<ProductionChangeoverCreate & { productionChangeoverId?: string }> | null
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
/** 当前切换类别对应的班组分类（ASSY→A 组立，PCBA→P） */
const teamCategoryForChangeoverValue = computed(() => teamCategoryForChangeover(formState.changeoverCategory))
/** 班组下拉参数；未选切换类别时 teamCategory 为空，不拉全量班组 */
const teamOptionsParams = computed(() => ({
  teamCategory: teamCategoryForChangeoverValue.value,
}))

/** 新增态：按切换类别一次录入全部班组；编辑态仍是单条记录 */
const isCreateBatch = computed(() => !props.formData?.productionChangeoverId)
/** 班组列加载中 */
const teamGridLoading = ref(false)
/** 班组矩阵校验提示 */
const gridError = ref('')
/** 当前类别下的班组列 */
const teamColumns = ref<{ teamCode: string; teamName: string }[]>([])

/** 单个班组的录入格 */
interface TeamGridEntry {
  currentProdOrderCode?: string
  currentModelCode?: string
  changeoverProdOrderCode?: string
  changeoverModelCode?: string
  changeoverCount?: number
  changeoverTime?: number
  instrumentSetupTime?: number
  totalChangeoverTime?: number
  readSopTime?: number
  learningTime?: number
  personCount?: number
  totalLearningTime?: number
  totalSopTime?: number
  [key: string]: string | number | undefined
}

/** 班组编码 → 录入内容 */
const teamEntries = reactive<Record<string, TeamGridEntry>>({})

/** 组立才录入仪设与学习；PCBA 只保留切换与 SOP */
const isAssyChangeover = computed(() => String(formState.changeoverCategory ?? '').trim() === 'ASSY')

/** 矩阵行：工单与切换两边都有；仪设、学习仅组立，SOP 仅 PCBA。读取合计以便输入后刷新 */
const matrixRows = computed(() => {
  for (const column of teamColumns.value) {
    const entry = teamEntries[column.teamCode]
    if (!entry) {
      continue
    }
    void entry.totalChangeoverTime
    void entry.totalLearningTime
    void entry.totalSopTime
  }
  const rows: { key: string; label: string; kind: string }[] = [
    { key: 'currentProdOrderCode', label: pi.label('currentProdOrderCode'), kind: 'order' },
    { key: 'currentModelCode', label: pi.label('currentModelCode'), kind: 'model' },
    { key: 'changeoverProdOrderCode', label: pi.label('changeoverProdOrderCode'), kind: 'order' },
    { key: 'changeoverModelCode', label: pi.label('changeoverModelCode'), kind: 'model' },
    { key: 'changeoverCount', label: pi.label('changeoverCount'), kind: 'number' },
    { key: 'changeoverTime', label: pi.label('changeoverTime'), kind: 'number' },
  ]
  if (isAssyChangeover.value) {
    rows.push({ key: 'instrumentSetupTime', label: pi.label('instrumentSetupTime'), kind: 'number' })
  }
  rows.push({ key: 'totalChangeoverTime', label: pi.label('totalChangeoverTime'), kind: 'total' })
  if (!isAssyChangeover.value) {
    rows.push({ key: 'readSopTime', label: pi.label('readSopTime'), kind: 'fixed' })
  }
  if (isAssyChangeover.value) {
    rows.push({ key: 'learningTime', label: pi.label('learningTime'), kind: 'number' })
  }
  rows.push({ key: 'personCount', label: pi.label('personCount'), kind: 'number' })
  if (isAssyChangeover.value) {
    rows.push({ key: 'totalLearningTime', label: pi.label('totalLearningTime'), kind: 'total' })
  } else {
    rows.push({ key: 'totalSopTime', label: pi.label('totalSopTime'), kind: 'total' })
  }
  return rows
})

/** 矩阵列：左侧字段名，其余为当前类别的全部班组 */
const matrixColumns = computed<TableColumnType[]>(() => [
  { title: pi.label('TeamCode'), dataIndex: 'label', fixed: 'left', width: 140 },
  ...teamColumns.value.map((column) => ({
    title: column.teamName,
    dataIndex: column.teamCode,
    width: 180,
  })),
])

/** 工单下拉按当前工厂过滤 */
const orderOptionsParams = computed(() => {
  const plantCode = String(formState.plantCode ?? '').trim()
  return plantCode ? { plantCode } : undefined
})

/** 手插、修正的读取 SOP 时间固定分钟数，其它班组默认 0 */
const READ_SOP_TIME_MINUTES = 6

/**
 * MI、RWC 才固定读取 SOP 时间，其余为 0
 * @param teamCode 班组编码
 * @returns {boolean} 是 MI 或 RWC 时为 true
 */
function isManualSopTeam(teamCode: unknown): boolean {
  const code = String(teamCode ?? '').trim().toUpperCase()
  return code === 'MI' || code === 'RWC'
}

/**
 * 该班组的读取 SOP 时间
 * @param teamCode 班组编码
 * @returns {number} MI、RWC 为 6，其余为 0
 */
function readSopMinutes(teamCode: unknown): number {
  return isManualSopTeam(teamCode) ? READ_SOP_TIME_MINUTES : 0
}

/** 次数与时间字段，新增默认 0；读取 SOP 时间不在此列 */
const TEAM_MEASURE_FIELDS = [
  'changeoverCount',
  'changeoverTime',
  'instrumentSetupTime',
  'learningTime',
  'personCount',
] as const

/**
 * 新建班组录入格，数量默认 0，读取 SOP 时间先按 0，装列时再按班组改
 * @returns {TeamGridEntry} 空工单与默认数量
 */
function createEmptyTeamEntry(): TeamGridEntry {
  return {
    changeoverCount: 0,
    changeoverTime: 0,
    instrumentSetupTime: 0,
    readSopTime: 0,
    learningTime: 0,
    personCount: 0,
  }
}

/**
 * 该班组是否已开始填写
 * @param entry 班组录入格
 * @returns {boolean} 已填工单、机种或任一非 0 数量时为 true
 */
function isTeamEntryTouched(entry: TeamGridEntry | undefined): boolean {
  if (!entry) {
    return false
  }
  if (String(entry.currentProdOrderCode ?? '').trim()) {
    return true
  }
  if (String(entry.changeoverProdOrderCode ?? '').trim()) {
    return true
  }
  if (String(entry.currentModelCode ?? '').trim()) {
    return true
  }
  if (String(entry.changeoverModelCode ?? '').trim()) {
    return true
  }
  return TEAM_MEASURE_FIELDS.some((field) => {
    const value = entry[field]
    return typeof value === 'number' && value !== 0
  })
}

/**
 * 按工单回填该班组机种
 * @param teamCode 班组编码
 * @param field 当前工单或切换后工单
 */
async function backfillTeamModel(teamCode: string, field: string) {
  const entry = teamEntries[teamCode]
  if (!entry) {
    return
  }
  const isCurrent = field === 'currentProdOrderCode'
  const orderCode = String(isCurrent ? entry.currentProdOrderCode : entry.changeoverProdOrderCode ?? '').trim()
  const modelField = isCurrent ? 'currentModelCode' : 'changeoverModelCode'
  if (!orderCode) {
    entry[modelField] = ''
    return
  }
  try {
    const order = await getProductionOrderByCode(orderCode)
    if (isCurrent && order.plantCode && !String(formState.plantCode ?? '').trim()) {
      formState.plantCode = order.plantCode
    }
    if (!order.materialCode) {
      return
    }
    const model = await getModelDestinationByMaterial(order.materialCode)
    if (model?.modelCode) {
      entry[modelField] = model.modelCode
    }
  } catch {
    // 工单不存在时保留用户已填内容
  }
}

/**
 * 工单变更后回填机种
 * @param teamCode 班组编码
 * @param field 矩阵行字段
 */
function onTeamOrderChange(teamCode: string, field: string) {
  if (field !== 'currentProdOrderCode' && field !== 'changeoverProdOrderCode') {
    return
  }
  void backfillTeamModel(teamCode, field)
}

/** int32 上限，与后端 int 列一致 */
const MINUTES_MAX = 2147483647

/**
 * 分钟或次数转为非负整数
 * @param value 输入值
 * @returns {number} 0 到 int32 上限
 */
function finiteMinutes(value: unknown): number {
  const num = typeof value === 'number' ? value : Number(value)
  if (!Number.isFinite(num) || num <= 0) {
    return 0
  }
  return Math.min(Math.trunc(num), MINUTES_MAX)
}

/**
 * 两个数量相乘，结果不超过 int32
 * @param left 左值
 * @param right 右值
 * @returns {number} 乘积
 */
function productMinutes(left: unknown, right: unknown): number {
  const total = finiteMinutes(left) * finiteMinutes(right)
  if (!Number.isFinite(total)) {
    return 0
  }
  return Math.min(total, MINUTES_MAX)
}

/**
 * SMT、AI 的切换总时间只取切换时间，不乘人数
 * @param teamCode 班组编码
 * @returns {boolean} 是 SMT 或 AI 时为 true
 */
function isMachineChangeoverTeam(teamCode: unknown): boolean {
  const code = String(teamCode ?? '').trim().toUpperCase()
  return code === 'SMT' || code === 'AI'
}

/**
 * 切换总时间。SMT、AI = 切换时间；MI、RWC 与组立 = 人数 × 切换时间
 * @param time 切换时间
 * @param personCount 人数
 * @param teamCode 班组编码
 * @returns {number} 分钟
 */
function calcTotalChangeover(time: unknown, personCount: unknown, teamCode: unknown): number {
  if (isMachineChangeoverTeam(teamCode)) {
    return finiteMinutes(time)
  }
  return productMinutes(personCount, time)
}

/** 编辑记录上的班组编码 */
function editTeamCode(): string {
  return String(formState.TeamCode ?? formState.teamCode ?? '')
}

/**
 * 学习总时间 = 学习时间 × 人数
 * @param learningTime 学习时间
 * @param personCount 人数
 * @returns {number} 分钟
 */
function calcTotalLearning(learningTime: unknown, personCount: unknown): number {
  return productMinutes(personCount, learningTime)
}

/**
 * SOP 总时间 = 人数 × 该班组读取 SOP 时间
 * @param personCount 人数
 * @param teamCode 班组编码
 * @returns {number} 分钟
 */
function calcTotalSop(personCount: unknown, teamCode: unknown): number {
  return productMinutes(readSopMinutes(teamCode), personCount)
}

/** 编辑态切换总时间 */
const editTotalChangeoverTime = computed(() =>
  calcTotalChangeover(formState.changeoverTime, formState.personCount, editTeamCode()),
)
/** 编辑态学习总时间，仅组立 */
const editTotalLearningTime = computed(() => (
  isAssyChangeover.value
    ? calcTotalLearning(formState.learningTime, formState.personCount)
    : 0
))
/** 编辑态 SOP 总时间，仅 PCBA */
const editTotalSopTime = computed(() => (
  isAssyChangeover.value ? 0 : calcTotalSop(formState.personCount, editTeamCode())
))

/** 总时间写回表单，供编辑态校验与提交 */
watch(
  [editTotalChangeoverTime, editTotalLearningTime, editTotalSopTime],
  ([changeover, learning, sop]) => {
    formState.totalChangeoverTime = changeover
    formState.totalLearningTime = learning
    formState.totalSopTime = sop
  },
  { immediate: true },
)

/**
 * 把班组合计写回录入格。SMT、AI 的切换总时间等于切换时间
 * @param teamCode 班组编码
 * @param entry 班组录入格
 */
function writeTeamTotals(teamCode: string, entry: TeamGridEntry) {
  const totalChangeover = calcTotalChangeover(entry.changeoverTime, entry.personCount, teamCode)
  const totalLearning = isAssyChangeover.value
    ? calcTotalLearning(entry.learningTime, entry.personCount)
    : 0
  const totalSop = isAssyChangeover.value ? 0 : calcTotalSop(entry.personCount, teamCode)
  if (entry.totalChangeoverTime !== totalChangeover) {
    entry.totalChangeoverTime = totalChangeover
  }
  if (entry.totalLearningTime !== totalLearning) {
    entry.totalLearningTime = totalLearning
  }
  if (entry.totalSopTime !== totalSop) {
    entry.totalSopTime = totalSop
  }
}

/** 矩阵输入变化后刷新只读合计 */
watch(
  teamEntries,
  () => {
    for (const teamCode of Object.keys(teamEntries)) {
      const entry = teamEntries[teamCode]
      if (entry) {
        writeTeamTotals(teamCode, entry)
      }
    }
  },
  { deep: true, immediate: true },
)

/**
 * 矩阵里某个班组的总时间
 * @param teamCode 班组编码
 * @param field 总时间字段
 * @returns {number} 分钟
 */
function teamCalculatedTotal(teamCode: string, field: string): number {
  const entry = teamEntries[teamCode]
  if (!entry) {
    return 0
  }
  if (field === 'totalChangeoverTime') {
    return calcTotalChangeover(entry.changeoverTime, entry.personCount, teamCode)
  }
  if (field === 'totalLearningTime') {
    if (!isAssyChangeover.value) {
      return 0
    }
    return calcTotalLearning(entry.learningTime, entry.personCount)
  }
  if (field === 'totalSopTime') {
    if (isAssyChangeover.value) {
      return 0
    }
    return calcTotalSop(entry.personCount, teamCode)
  }
  return 0
}

/** PCBA 切换只记工艺合计，不拆具体线别：SMT → AI → MI → RWC */
const PCBA_TEAM_COLUMNS = [
  { teamCode: 'SMT', teamName: 'SMT' },
  { teamCode: 'AI', teamName: 'AI' },
  { teamCode: 'MI', teamName: 'MI' },
  { teamCode: 'RWC', teamName: 'RWC' },
] as const
/** 组立切换只展开 1班、8班、加工班 */
const ASSY_TEAM_COLUMNS = [
  { teamCode: '1', teamName: '1班' },
  { teamCode: '8', teamName: '8班' },
  { teamCode: 'SUB', teamName: '加工班' },
] as const

/** 班组列请求序号，丢弃过期响应 */
let teamGridRequestSeq = 0

/** 按切换类别加载全部班组列 */
async function loadTeamGrid() {
  if (!isCreateBatch.value) {
    return
  }
  const requestSeq = ++teamGridRequestSeq
  const category = teamCategoryForChangeoverValue.value
  if (!category) {
    teamColumns.value = []
    teamGridLoading.value = false
    return
  }
  teamGridLoading.value = true
  try {
    const plantCode = String(formState.plantCode ?? '').trim()
    const options = await getProductionTeamOptions(plantCode || undefined, undefined, category)
    if (requestSeq !== teamGridRequestSeq) {
      return
    }
    const fixedColumns = category === 'P'
      ? PCBA_TEAM_COLUMNS
      : category === 'A'
        ? ASSY_TEAM_COLUMNS
        : undefined
    const columns: { teamCode: string; teamName: string }[] = []
    if (fixedColumns) {
      for (const column of fixedColumns) {
        columns.push({ teamCode: column.teamCode, teamName: column.teamName })
        if (!teamEntries[column.teamCode]) {
          teamEntries[column.teamCode] = createEmptyTeamEntry()
        }
        teamEntries[column.teamCode].readSopTime = readSopMinutes(column.teamCode)
      }
    } else {
      for (const option of options) {
        const teamCode = String(option.dictValue ?? '').trim()
        if (!teamCode) {
          continue
        }
        const rawLabel = String(option.dictLabel ?? teamCode)
        const splitAt = rawLabel.indexOf('-')
        const teamName = splitAt >= 0 ? rawLabel.slice(splitAt + 1).trim() : rawLabel
        columns.push({ teamCode, teamName: teamName || teamCode })
        if (!teamEntries[teamCode]) {
          teamEntries[teamCode] = createEmptyTeamEntry()
        }
        teamEntries[teamCode].readSopTime = readSopMinutes(teamCode)
      }
    }
    const visibleColumns = columns
    const alive = new Set(visibleColumns.map((column) => column.teamCode))
    for (const teamCode of Object.keys(teamEntries)) {
      if (!alive.has(teamCode)) {
        delete teamEntries[teamCode]
      }
    }
    teamColumns.value = visibleColumns
  } finally {
    if (requestSeq === teamGridRequestSeq) {
      teamGridLoading.value = false
    }
  }
}

/** 切换类别或工厂变化后重拉班组列；类别切换时丢掉上一类的录入 */
watch(
  () => [teamCategoryForChangeoverValue.value, String(formState.plantCode ?? '').trim()] as const,
  (next, prev) => {
    const [category] = next
    const prevCategory = prev?.[0] ?? ''
    if (prevCategory && category !== prevCategory) {
      formState.TeamCode = undefined
      for (const teamCode of Object.keys(teamEntries)) {
        delete teamEntries[teamCode]
      }
    }
    if (isCreateBatch.value) {
      void loadTeamGrid()
    }
  },
)

/** 主表生产日期是否已锁定 */
const isMasterProdDateLocked = computed(() =>
  isOutputProdDateLocked(String(formState.prodDate ?? '').trim().slice(0, 10)),
)
/** 锁定提示文案 */
const prodDateLockedAlertMessage = computed(() =>
  prodDateI18n.prodDateLockedMessage(String(formState.prodDate ?? '').trim().slice(0, 10)),
)
/** 生产日期不可选已锁定/跨月/未来日期 */
function prodDatePickerDisabledDate(current: Parameters<typeof outputProdDatePickerDisabledDate>[0]) {
  return outputProdDatePickerDisabledDate(current)
}

/** 表单字段默认值（新增默认生产类别常规生产 FPP、切换类别 PCBA） */
function applyFormDefaults(target: Record<string, unknown>) {
  if (!target.prodDate) {
    target.prodDate = resolveDefaultOutputProdDateYmd()
  }
  if (!String(target.prodCategory ?? '').trim()) {
    target.prodCategory = 'FPP'
  }
  if (!String(target.changeoverCategory ?? '').trim()) {
    target.changeoverCategory = 'PCBA'
  }
  for (const field of TEAM_MEASURE_FIELDS) {
    const value = target[field]
    if (value === undefined || value === null || value === '') {
      target[field] = 0
    }
  }
  const teamCode = String(target.TeamCode ?? target.teamCode ?? '')
  target.readSopTime = readSopMinutes(teamCode)
}

/** Pinia：字典缓存（TaktSelect dict-type 渲染前预热，避免选项空白） */
const dictLineStore = useDictLineStore()

/** 表单挂载时预加载全量字典 */
onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
})

/** 编辑态灌入 formData；新增态恢复默认值（须含 productionChangeoverId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.productionChangeoverId) {
      const next = copyUnknownRecord(val)
      Object.keys(formState).forEach((k) => delete formState[k])

      Object.assign(formState, next)
      formState.readSopTime = readSopMinutes(String(formState.TeamCode ?? formState.teamCode ?? ''))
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

/** 按当前/切换后工单回填工厂与机种（仅新增态） */
async function backfillFromProductionOrders() {
  if (props.formData?.productionChangeoverId) {
    return
  }
  const currentCode = String(formState.currentProdOrderCode ?? '').trim()
  if (currentCode) {
    try {
      const currentOrder = await getProductionOrderByCode(currentCode)
      if (currentOrder.plantCode) {
        formState.plantCode = currentOrder.plantCode
      }
      if (currentOrder.materialCode) {
        const model = await getModelDestinationByMaterial(currentOrder.materialCode)
        if (model?.modelCode) {
          formState.currentModelCode = model.modelCode
        }
      }
    } catch {
      // 工单不存在时保留用户已填内容
    }
  }
  const changeoverCode = String(formState.changeoverProdOrderCode ?? '').trim()
  if (changeoverCode) {
    try {
      const changeoverOrder = await getProductionOrderByCode(changeoverCode)
      if (changeoverOrder.materialCode) {
        const model = await getModelDestinationByMaterial(changeoverOrder.materialCode)
        if (model?.modelCode) {
          formState.changeoverModelCode = model.modelCode
        }
      }
    } catch {
      // 工单不存在时保留用户已填内容
    }
  }
}

watch(
  () => [formState.currentProdOrderCode, formState.changeoverProdOrderCode] as const,
  () => {
    void backfillFromProductionOrders()
  }
)

/** 公司/租户切换时，新增态表单同步隔离字段 */
watch(
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture] as const,
  () => {
    if (!props.formData?.productionChangeoverId) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐；新增矩阵只校验公共头） */
const rules = computed<Record<string, Rule[]>>(() => {
  const all: Record<string, Rule[]> = {
  plantCode: [
    {
      required: true,
      message: pi.ph('plantCode'),
      trigger: 'change'
    }
  ],
  prodCategory: [
    {
      required: true,
      message: pi.ph('prodCategory'),
      trigger: 'change'
    }
  ],
  changeoverCategory: [
    {
      required: true,
      message: pi.ph('changeoverCategory'),
      trigger: 'change'
    }
  ],
  prodDate: [
    {
      required: true,
      message: pi.ph('prodDate'),
      trigger: 'change'
    },
    {
      validator: async (_rule, value) => {
        const ymd = String(value ?? '').trim().slice(0, 10)
        if (!ymd) {
          return Promise.resolve()
        }
        if (isOutputProdDateLocked(ymd)) {
          return Promise.reject(prodDateI18n.prodDateLockedMessage(ymd))
        }
        if (!isOutputProdDateSelectable(ymd)) {
          return Promise.reject(prodDateI18n.prodDateOutOfRangeMessage())
        }
        return Promise.resolve()
      },
      trigger: 'change',
    }],
  changeoverCount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('changeoverCount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('changeoverCount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  changeoverTime: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('changeoverTime'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('changeoverTime'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  instrumentSetupTime: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('instrumentSetupTime'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('instrumentSetupTime'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalChangeoverTime: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalChangeoverTime'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalChangeoverTime'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  readSopTime: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('readSopTime'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('readSopTime'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  learningTime: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('learningTime'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('learningTime'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  personCount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('personCount'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('personCount'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalLearningTime: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalLearningTime'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalLearningTime'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  totalSopTime: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(pi.ph('totalSopTime'))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(pi.ph('totalSopTime'))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  }
  if (!isCreateBatch.value) {
    if (isAssyChangeover.value) {
      delete all.readSopTime
      delete all.totalSopTime
    } else {
      delete all.instrumentSetupTime
      delete all.learningTime
      delete all.totalLearningTime
    }
    return all
  }
  return {
    plantCode: all.plantCode ?? [],
    prodCategory: all.prodCategory ?? [],
    changeoverCategory: all.changeoverCategory ?? [],
    prodDate: all.prodDate ?? [],
  }
})

/**
 * 已填工单时补机种。工单和机种可空，不要求成套填写
 * @returns {Promise<string>} 空串表示可以提交
 */
async function inspectTeamGrid(): Promise<string> {
  const touched = teamColumns.value.filter((column) => isTeamEntryTouched(teamEntries[column.teamCode]))
  await Promise.all(touched.map(async (column) => {
    const entry = teamEntries[column.teamCode]
    if (!entry) {
      return
    }
    if (String(entry.currentProdOrderCode ?? '').trim() && !String(entry.currentModelCode ?? '').trim()) {
      await backfillTeamModel(column.teamCode, 'currentProdOrderCode')
    }
    if (String(entry.changeoverProdOrderCode ?? '').trim() && !String(entry.changeoverModelCode ?? '').trim()) {
      await backfillTeamModel(column.teamCode, 'changeoverProdOrderCode')
    }
  }))
  if (touched.length === 0) {
    return t('logistics.manufacturing.output.production-changeover.page.batch.fillOne')
  }
  return ''
}

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  if (isMasterProdDateLocked.value) {
    throw new Error(prodDateLockedAlertMessage.value)
  }
  gridError.value = ''
  await formRef.value?.validate()
  if (!isCreateBatch.value) {
    return formState
  }
  const issue = await inspectTeamGrid()
  if (issue) {
    gridError.value = issue
    message.warning(issue)
    throw new Error(issue)
  }
  return formState
}

/**
 * 把数量格转成整数，未填按 0
 * @param value 输入值
 * @returns {number} 整数
 */
function readMeasure(value: number | undefined): number {
  if (typeof value === 'number' && Number.isFinite(value)) {
    return value
  }
  return 0
}

/**
 * 组装一个班组的新增 DTO
 * @param teamCode 班组编码
 * @param entry 该班组录入格
 * @returns {Record<string, unknown>} 与单条 Create DTO 相同的字段
 */
function buildTeamPayload(teamCode: string, entry: TeamGridEntry): Record<string, unknown> {
  return {
    tenantCode: formState.tenantCode,
    companyCode: formState.companyCode,
    cultureCode: formState.cultureCode,
    plantCode: formState.plantCode,
    prodCategory: formState.prodCategory,
    changeoverCategory: formState.changeoverCategory,
    prodDate: formState.prodDate,
    TeamCode: teamCode,
    currentProdOrderCode: String(entry.currentProdOrderCode ?? '').trim(),
    currentModelCode: String(entry.currentModelCode ?? '').trim(),
    changeoverProdOrderCode: String(entry.changeoverProdOrderCode ?? '').trim(),
    changeoverModelCode: String(entry.changeoverModelCode ?? '').trim(),
    changeoverCount: readMeasure(entry.changeoverCount),
    changeoverTime: readMeasure(entry.changeoverTime),
    instrumentSetupTime: isAssyChangeover.value ? readMeasure(entry.instrumentSetupTime) : 0,
    totalChangeoverTime: teamCalculatedTotal(teamCode, 'totalChangeoverTime'),
    readSopTime: isAssyChangeover.value ? 0 : readSopMinutes(teamCode),
    learningTime: isAssyChangeover.value ? readMeasure(entry.learningTime) : 0,
    personCount: readMeasure(entry.personCount),
    totalLearningTime: isAssyChangeover.value ? teamCalculatedTotal(teamCode, 'totalLearningTime') : 0,
    totalSopTime: isAssyChangeover.value ? 0 : teamCalculatedTotal(teamCode, 'totalSopTime'),
    extField: formState.extField,
    remark: formState.remark,
  }
}

/** 映射为 Create/Update DTO；新增返回已填写班组的数组 */
function getValues(): Record<string, unknown> | Record<string, unknown>[] {
  if (isCreateBatch.value) {
    return teamColumns.value
      .filter((column) => isTeamEntryTouched(teamEntries[column.teamCode]))
      .map((column) => buildTeamPayload(column.teamCode, teamEntries[column.teamCode] ?? {}))
  }
  const payload = { ...formState }
  if ('changeoverCount' in payload) {
    const rawchangeoverCount = payload.changeoverCount
    payload.changeoverCount = typeof rawchangeoverCount === 'number' ? rawchangeoverCount : Number(rawchangeoverCount)
  }
  if ('changeoverTime' in payload) {
    const rawchangeoverTime = payload.changeoverTime
    payload.changeoverTime = typeof rawchangeoverTime === 'number' ? rawchangeoverTime : Number(rawchangeoverTime)
  }
  if ('instrumentSetupTime' in payload) {
    const rawinstrumentSetupTime = payload.instrumentSetupTime
    payload.instrumentSetupTime = typeof rawinstrumentSetupTime === 'number' ? rawinstrumentSetupTime : Number(rawinstrumentSetupTime)
  }
  if ('totalChangeoverTime' in payload) {
    const rawtotalChangeoverTime = payload.totalChangeoverTime
    payload.totalChangeoverTime = typeof rawtotalChangeoverTime === 'number' ? rawtotalChangeoverTime : Number(rawtotalChangeoverTime)
  }
  if (isAssyChangeover.value) {
    payload.readSopTime = 0
    payload.totalSopTime = 0
  } else {
    payload.instrumentSetupTime = 0
    payload.learningTime = 0
    payload.totalLearningTime = 0
    payload.readSopTime = readSopMinutes(editTeamCode())
  }
  if ('learningTime' in payload) {
    const rawlearningTime = payload.learningTime
    payload.learningTime = typeof rawlearningTime === 'number' ? rawlearningTime : Number(rawlearningTime)
  }
  if ('personCount' in payload) {
    const rawpersonCount = payload.personCount
    payload.personCount = typeof rawpersonCount === 'number' ? rawpersonCount : Number(rawpersonCount)
  }
  if ('totalLearningTime' in payload) {
    const rawtotalLearningTime = payload.totalLearningTime
    payload.totalLearningTime = typeof rawtotalLearningTime === 'number' ? rawtotalLearningTime : Number(rawtotalLearningTime)
  }
  if ('totalSopTime' in payload) {
    const rawtotalSopTime = payload.totalSopTime
    payload.totalSopTime = typeof rawtotalSopTime === 'number' ? rawtotalSopTime : Number(rawtotalSopTime)
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  return payload
}

/** 重置表单与子表行（弹窗未 destroy 时父级 nextTick 也会调用） */
function resetFields() {
  Object.keys(formState).forEach((k) => delete formState[k])
  for (const teamCode of Object.keys(teamEntries)) {
    delete teamEntries[teamCode]
  }
  teamColumns.value = []
  gridError.value = ''
  if (props.formData && typeof props.formData === 'object') {
    Object.assign(formState, props.formData)
  }
  applyFormDefaults(formState)
  if (!props.formData?.productionChangeoverId) {
    applyScopeDefaults(formState, true)
  }

  activeTab.value = 'tab-0'
  formRef.value?.clearValidate()
  if (isCreateBatch.value) {
    void loadTeamGrid()
  }
}

defineExpose({ validate, getValues, resetFields })
</script>

<style scoped lang="css">
:deep(.ant-tabs-content-holder) {
  min-height: 50vh;
}

:deep(.ant-tabs-tabpane) {
  min-height: 50vh;
}
</style>
