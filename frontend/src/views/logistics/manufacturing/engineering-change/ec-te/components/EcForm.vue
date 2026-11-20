<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/logistics/manufacturing/engineering-change/ec-te/components -->
<!-- 文件名称：EcForm.vue -->
<!-- 功能描述：设变维护弹窗内嵌表单；主表仅 ecLeader/ecContent/ecStatus/remark 可编辑；实施范围单独 Tab；旧品处理独立 Tab（按明细去重旧物料选处理方式，写入 ecOldPartDisposition「旧物料:处理方式;」并回写明细）；来源导入时 ecEntryDate 只读且固定当天，设变状态默认发行；明细 Tab 客户端分页；附件 Tab 工具栏增删改（来源导入无预置行，须手工维护） -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <a-form
    ref="formRef"
    class="takt-generated-form ec-form flex h-full min-h-0 min-w-0 flex-col overflow-hidden"
    :model="formState"
    :rules="rules"
    layout="horizontal"
    label-align="right"
  >
    <TaktFormTabs
      v-model:active-key="activeTab"
      class="ec-form-tabs flex-1 min-h-0 min-w-0"
    >
      <a-tab-pane
        key="tab-0"
        :tab="t('common.page.form.tabs.basicinfo') + ' (1/2)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="12">
              <a-form-item
                :label="gi.label('tenantCode')"
                name="tenantCode"
              >
                <a-input
                  v-model:value="formState.tenantCode"
                  :placeholder="t('common.page.form.placeholder.required', { field: gi.label('tenantCode') })"
                  show-count
                  :maxlength="20"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="gi.label('companyCode')"
                name="companyCode"
              >
                <a-input
                  v-model:value="formState.companyCode"
                  :placeholder="t('common.page.form.placeholder.required', { field: gi.label('companyCode') })"
                  show-count
                  :maxlength="20"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="gi.label('cultureCode')"
                name="cultureCode"
              >
                <a-input
                  v-model:value="formState.cultureCode"
                  :placeholder="t('common.page.form.placeholder.required', { field: gi.label('cultureCode') })"
                  show-count
                  :maxlength="5"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="gi.label('plantCode')"
                name="plantCode"
              >
                <a-input
                  v-model:value="formState.plantCode"
                  :placeholder="t('common.page.form.placeholder.required', { field: gi.label('plantCode') })"
                  show-count
                  :maxlength="4"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="gi.label('ecCode')"
                name="ecNo"
              >
                <a-input
                  v-model:value="formState.ecNo"
                  :placeholder="t('common.page.form.placeholder.required', { field: gi.label('ecCode') })"
                  show-count
                  :maxlength="10"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="gi.label('ecIssueDate')"
                name="ecIssueDate"
              >
                <a-date-picker
                  v-model:value="formState.ecIssueDate"
                  :placeholder="t('common.page.form.placeholder.select', { field: gi.label('ecIssueDate') })"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="gi.label('changeStatus')"
                name="changeStatus"
              >
                <TaktSelect
                  v-model:value="formState.changeStatus"
                  dict-type="logistics_manufacturing_ec_status"
                  :placeholder="t('common.page.form.placeholder.select', { field: gi.label('changeStatus') })"
                  allow-clear
                  class="w-full"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="gi.label('ecTitle')"
                name="ecTitle"
              >
                <a-input
                  v-model:value="formState.ecTitle"
                  :placeholder="t('common.page.form.placeholder.required', { field: gi.label('ecTitle') })"
                  show-count
                  :maxlength="500"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="gi.label('ecLeader')"
                name="ecLeader"
              >
                <TaktSelect
                  v-model:value="formState.ecLeader"
                  api-url="TaktEcGroups/options"
                  :api-params="{ ecGroupCategory: 'D0710' }"
                  :placeholder="t('common.page.form.placeholder.select', { field: gi.label('ecLeader') })"
                  :disabled="loading"
                  allow-clear
                />
              </a-form-item>
            </a-col>
            <a-col :span="12">
              <a-form-item
                :label="gi.label('ecEntryDate')"
                name="ecEntryDate"
              >
                <a-date-picker
                  v-model:value="formState.ecEntryDate"
                  :placeholder="t('common.page.form.placeholder.select', { field: gi.label('ecEntryDate') })"
                  value-format="YYYY-MM-DD"
                  style="width: 100%"
                  :disabled="loading || sourceImportMode"
                  :allow-clear="!sourceImportMode"
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="gi.label('ecContent')"
                name="ecContent"
              >
                <a-textarea
                  v-model:value="formState.ecContent"
                  :placeholder="t('common.page.form.placeholder.required', { field: gi.label('ecContent') })"
                  :rows="8"
                  allow-clear
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-1"
        :tab="t('common.page.form.tabs.basicinfo') + ' (2/2)'"
        force-render
      >
        <div :class="formContentClass">
          <a-row :gutter="24">
            <a-col :span="24">
              <a-form-item
                :label="gi.label('ecLossAmount')"
                name="ecLossAmount"
              >
                <a-input-number
                  v-model:value="formState.ecLossAmount"
                  :placeholder="t('common.page.form.placeholder.required', { field: gi.label('ecLossAmount') })"
                  style="width: 100%"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="gi.label('ecStatus')"
                name="ecStatus"
              >
                <TaktSelect
                  v-model:value="formState.ecStatus"
                  dict-type="logistics_manufacturing_ec_te_status"
                  :placeholder="t('common.page.form.placeholder.select', { field: gi.label('ecStatus') })"
                  class="w-full"
                  disabled
                />
              </a-form-item>
            </a-col>
            <a-col :span="24">
              <a-form-item
                :label="gi.label('remark')"
                name="remark"
              >
                <a-textarea
                  v-model:value="formState.remark"
                  :placeholder="t('common.page.form.placeholder.optional', { field: gi.label('remark') })"
                  :rows="4"
                  show-count
                  :maxlength="400"
                  allow-clear
                  :disabled="loading"
                />
              </a-form-item>
            </a-col>
          </a-row>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-scope"
        :tab="t('logistics.manufacturing.engineering-change.ec-te.page.tabs.scope')"
        force-render
      >
        <div :class="formContentClass">
          <a-descriptions
            bordered
            :column="1"
            size="middle"
            class="w-full max-w-xl"
            :label-style="{ width: '160px' }"
          >
            <a-descriptions-item :label="gi.label('ecImplScope')">
              <a-form-item
                name="ecImplScope"
                no-style
              >
                <a-select
                  v-model:value="formState.ecImplScope"
                  :options="ecImplScopeSelectOptions"
                  variant="borderless"
                  class="w-full"
                  :disabled="loading || ecImplScopeLocked"
                  @change="handleEcImplScopeChange"
                />
              </a-form-item>
            </a-descriptions-item>
            <a-descriptions-item :label="t('logistics.manufacturing.engineering-change.ec-te.page.scopeDepts.master')">
              <a-form-item
                name="ecControlScope"
                no-style
              >
                <a-select
                  v-model:value="formState.ecControlScope"
                  :options="ecControlScopeSelectOptions"
                  variant="borderless"
                  class="w-full"
                  :disabled="loading || ecControlScopeLocked || ecImplScopeLocked"
                />
              </a-form-item>
            </a-descriptions-item>
            <a-descriptions-item
              v-for="dept in deptScopeRows"
              :key="dept.code"
              :label="t(dept.labelKey)"
            >
              {{ dept.text }}
            </a-descriptions-item>
          </a-descriptions>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-oldpart"
        :tab="t('logistics.manufacturing.engineering-change.ec-te.page.tabs.oldPart')"
        force-render
      >
        <div :class="formContentClass">
          <a-form-item
            name="ecOldPartDisposition"
            :label="gi.label('ecOldPartDisposition')"
          >
            <div
              v-if="oldPartLines.length === 0"
              class="text-text-secondary text-sm"
            >
              {{ t('logistics.manufacturing.engineering-change.ec-te.page.oldPart.empty') }}
            </div>
            <div
              v-else
              class="flex flex-col gap-2 w-full"
            >
              <a-input-group
                v-for="(line, index) in oldPartLines"
                :key="`te-old-part-${line.materialCode}-${index}`"
                compact
                class="w-full"
              >
                <a-input
                  :value="line.materialCode"
                  class="!w-[40%] text-center"
                  disabled
                />
                <a-input
                  class="!w-6 text-center"
                  style="pointer-events: none"
                  placeholder=":"
                  disabled
                />
                <TaktSelect
                  :value="line.disposition"
                  dict-type="logistics_manufacturing_ec_old_part_disposition"
                  class="!w-[calc(60%-1.5rem)]"
                  :apply-dict-default="false"
                  :placeholder="t('common.page.form.placeholder.select', { field: gi.label('ecOldPartDisposition') })"
                  :disabled="loading"
                  @update:value="(value) => onOldPartDispositionInput(index, value)"
                />
              </a-input-group>
            </div>
          </a-form-item>
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-2"
        :tab="pi.self()"
        force-render
      >
        <div
          ref="ecDetailTableHostEl"
          class="ec-form-sub-table-wrap ec-form-detail-table-wrap min-h-0 min-w-0 flex-1 overflow-hidden"
        >
          <TaktSingleTable
            class="h-full min-h-0"
            entity-scope="company"
            :columns="ecDetailTableColumns"
            :visible-column-keys="ecDetailVisibleColumnKeys"
            :data-source="ecDetailTableRows"
            :loading="loading || ecDetailRowsLoading"
            :stripe="true"
            :row-key="getEcDetailRowKey"
            :show-row-selection="false"
            :include-audit-fields="false"
            scroll-layout="editable"
            :scroll="ecDetailTableScroll"
            table-mode="single"
            :show-pagination="true"
            v-model:current="ecDetailCurrentPage"
            v-model:page-size="ecDetailPageSize"
            :total="ecDetailTableTotal"
          />
        </div>
      </a-tab-pane>
      <a-tab-pane
        key="tab-3"
        :tab="ai.self()"
        force-render
      >
        <TaktToolsBar
          create-permission="logistics:manufacturing:engineering:change:te:create"
          update-permission="logistics:manufacturing:engineering:change:te:update"
          delete-permission="logistics:manufacturing:engineering:change:te:delete"
          :show-create="true"
          :show-update="true"
          :show-delete="true"
          :show-import="false"
          :show-export="false"
          :show-expand="false"
          :show-refresh="false"
          :show-advanced-query="false"
          :show-column-setting="false"
          :show-fullscreen="false"
          :create-disabled="loading"
          :update-disabled="loading || attachmentUpdateDisabled"
          :delete-disabled="loading || attachmentDeleteDisabled"
          :create-loading="loading"
          :update-loading="loading"
          :delete-loading="loading"
          @create="handleAttachmentCreate"
          @update="handleAttachmentUpdate"
          @delete="handleAttachmentDelete"
        />
        <div
          ref="ecAttachmentTableHostEl"
          class="ec-form-sub-table-wrap ec-form-detail-table-wrap min-h-0 min-w-0 flex-1 overflow-hidden"
        >
          <TaktSingleTable
            class="h-full min-h-0"
            entity-scope="company"
            :columns="ecAttachmentTableColumns"
            :visible-column-keys="ecAttachmentVisibleColumnKeys"
            :data-source="childEcAttachmentRows"
            :loading="loading || attachmentRowsLoading"
            :stripe="true"
            :row-key="getEcAttachmentTableRowKey"
            :row-selection="attachmentRowSelection"
            :custom-row="onAttachmentClickRow"
            :show-row-selection="true"
            :include-audit-fields="false"
            scroll-layout="editable"
            :scroll="ecDetailTableScroll"
            table-mode="single"
            :show-pagination="false"
          />
        </div>
        <TaktModal
          v-model:open="attachmentFormVisible"
          :title="attachmentFormTitle"
          :width="ecTeModalWidthPx"
          :confirm-loading="attachmentFormLoading"
          @ok="handleAttachmentFormSubmit"
          @cancel="handleAttachmentFormCancel"
        >
          <EcAttachmentForm
            :key="String(attachmentFormData?.ecAttachmentId ?? attachmentFormData?.__rowKey ?? 'create')"
            ref="attachmentFormRef"
            :form-data="attachmentFormData"
            :master-id="masterEcIdForAttachment"
            :current-ec-code="currentMasterEcCode"
            :current-plant-code="String(formState.plantCode ?? '')"
            :current-culture-code="String(formState.cultureCode ?? '')"
            :sibling-doc-codes="attachmentSiblingDocCodes"
            :sibling-file-names="attachmentSiblingFileNames"
            :loading="attachmentFormLoading || loading"
          />
        </TaktModal>
      </a-tab-pane>
    </TaktFormTabs>
  </a-form>
</template>

<script setup lang="ts">
/**
 * 设变维护表单 · 由 generate-vue-header-line-from-api.cjs 根据 types/api 生成
 * @module views/logistics/manufacturing/engineering-change/ec-te/components
 */
import { useI18n } from 'vue-i18n'
import { message, Modal } from 'ant-design-vue'
import type { TableColumnsType } from 'ant-design-vue'
import type { Rule } from 'ant-design-vue/es/form'
import type { EcTeFormData } from '@/types/logistics/manufacturing/engineering-change/ecTe.types'
import { RiEditLine, RiDeleteBinLine } from '@remixicon/vue'
import { CreateActionColumn } from '@/components/business/TaktActionColumn/index'
import EcAttachmentForm from './EcAttachmentForm.vue'
import TaktDictTag from '@/components/common/TaktDictTag/index.vue'
import { useDictLineStore } from '@/stores/foundation/useDictLineStore'
import { useTenantStore } from '@/stores/identity/useTenantStore'
import { useUserStore } from '@/stores/identity/useUserStore'
import { getEcAttachmentList } from '@/api/logistics/manufacturing/engineering-change/ecAttachment.api'
import { getEcDetailList } from '@/api/logistics/manufacturing/engineering-change/ecDetail.api'
import { getTaktDefaultPageIndex, getTaktDefaultPageSize } from '@/utils/taktPaged'
import { measureHeaderLineLrTableScrollY } from '@/composables/useTaktHeaderLineLrScrollY'
import {
  computeFormHostRatioScrollYPx,
  TAKT_TABLE_SCROLL_Y_MIN,
} from '@/utils/tableScroll'
import {
  ECDETAIL_FORM_SUBTABLE_VISIBLE_COLUMN_KEYS,
  buildEcDetailTableColumns,
  useEcDetailI18n,
} from '@/views/logistics/manufacturing/engineering-change/ec-te/composables/useEcDetailI18n'
import {
  buildEcAttachmentFileName,
  getEcAttachmentDocCodeHintKey,
  isValidEcAttachmentDocCode,
} from '@/utils/taktEcAttachmentDocCode'
import { useEcAttachmentPreview } from '@/views/logistics/manufacturing/engineering-change/ec-te/composables/useEcAttachmentPreview'
import { useEcTeI18n } from '@/views/logistics/manufacturing/engineering-change/ec-te/composables/useEcTeI18n'
import { useEcAttachmentI18n } from '@/views/logistics/manufacturing/engineering-change/ec-te/composables/useEcAttachmentI18n'
import { useTaktContentModalWidth } from '@/composables/useTaktContentModalWidth'
import {
  EC_SCOPE_FORM_DEPTS,
  TaktEcScope,
  taktEcDeptDedupDisplay,
  taktEcDeptMaterialGroupHintKey,
  taktEcControlScopeChoices,
  taktNormalizeEcControlScope,
} from '@/constants/logistics/ecScope.constants'
import { translateLocaleMessage } from '@/utils/taktI18nMessage'
import { RegexPatterns } from '@/utils/regex'

/** i18n 翻译函数 */
const { t } = useI18n()
const gi = useEcTeI18n()
const ai = useEcAttachmentI18n()
const pi = useEcDetailI18n()
/** 附件弹窗宽度：与来源设变导入弹窗相同，（视口 − 左侧菜单）× 80% */
const ecTeModalWidthPx = useTaktContentModalWidth()
const {
  canPreviewAttachment,
  hasPreviewableAccessUrl,
  handleAttachmentDocCodeClick,
} = useEcAttachmentPreview()
/** 附件 DocCode 文案前缀 */
const ATTACHMENT_DOC_CODE_I18N = 'logistics.manufacturing.engineering-change.ec-te.page.attachment.docCode'

/** Pinia：租户/公司上下文 */
const tenantStore = useTenantStore()
/** Pinia：用户上下文 */
const userStore = useUserStore()

/**
 * 上下文隔离字段：租户 / 公司 / 区域文化 / 工厂（登录或公司切换注入，表单只读）
 * @param target 表单数据
 * @param force 为 true 时强制覆盖（新增态或公司切换）
 */
function applyScopeDefaults(target: Record<string, unknown>, force = false) {
  if (formFields.includes('tenantCode') && (force || !target.tenantCode)) {
    target.tenantCode = tenantStore.tenantCode
  }
  if (formFields.includes('companyCode') && (force || !target.companyCode)) {
    target.companyCode = tenantStore.companyCode
  }
  if (formFields.includes('cultureCode') && (force || !target.cultureCode)) {
    target.cultureCode = userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? ''
  }
  if (formFields.includes('plantCode') && (force || !target.plantCode)) {
    target.plantCode = tenantStore.currentCompanyRelatedPlant || ''
  }
}
/** 表单内容区高度 class（字段多时 tab-10 行） */
const formContentClass = computed(() => (formFields.length > 10 ? 'takt-form-content-rows-10' : 'takt-form-content-rows-5'))
/** 当前激活的 Tab key */
const activeTab = ref('tab-0')
/** CreateDto 字段名列表（与 formState 键对齐） */
const formFields = ["tenantCode","companyCode","cultureCode","plantCode","ecNo","ecIssueDate","changeStatus","ecTitle","ecContent","ecLeader","ecLossAmount","ecImplScope","ecControlScope","ecOldPartDisposition","ecEntryDate","ecStatus","remark"]

const childEcDetailRows = ref<Record<string, unknown>[]>([])

/** 旧品处理行（按明细旧物料去重） */
interface TeOldPartLine {
  /** 旧物料编码 */
  materialCode: string
  /** 处理方式字典值 */
  disposition: string
}

/** 旧品处理页签行（唯一旧物料） */
const oldPartLines = ref<TeOldPartLine[]>([])

/**
 * 明细旧品处理为空或非法时的默认值（字典 logistics_manufacturing_ec_old_part_disposition；5=无处理）
 */
const DEFAULT_EC_OLD_PART_DISPOSITION = '5'

/** 合法旧品处理字典值：1=转用 2=废弃 3=返工 4=消耗 5=无处理 9=未定 */
const VALID_EC_OLD_PART_DISPOSITIONS = new Set(['1', '2', '3', '4', '5', '9'])

/**
 * 旧品处理字典值是否合法；非法或空视为需回落默认 5
 * @param disposition 处理方式
 * @returns 是否为 1～5 或 9
 */
function isValidEcOldPartDispositionCode(disposition: string | null | undefined): boolean {
  const mode = String(disposition ?? '').trim()
  return VALID_EC_OLD_PART_DISPOSITIONS.has(mode)
}

/**
 * 解析明细/主表旧品处理；空或非字典合法值回落默认 5
 * @param disposition 原始处理方式
 * @returns 合法字典值
 */
function resolveEcOldPartDispositionOrDefault(disposition: string | null | undefined): string {
  const mode = String(disposition ?? '').trim()
  return isValidEcOldPartDispositionCode(mode) ? mode : DEFAULT_EC_OLD_PART_DISPOSITION
}

/**
 * 旧物料编码是否有效（与后端 TaktEcScopeConstants.HasEffectiveMaterialCode 对齐：排除空与占位「0」）
 * @param materialCode 旧物料编码
 * @returns 是否有效
 */
function isEffectiveOldMaterialCode(materialCode: string | null | undefined): boolean {
  const code = String(materialCode ?? '').trim()
  return code.length > 0 && code !== '0'
}

/**
 * 收集去重有效旧物料编码（排除空与「0」）
 * @param codes 输出编码列表（保持首次出现的大小写）
 * @param seen 已见键（大写）
 * @param rawCode 原始编码
 */
function collectEffectiveOldMaterialCode(
  codes: string[],
  seen: Set<string>,
  rawCode: string | null | undefined,
): void {
  const code = String(rawCode ?? '').trim()
  if (!isEffectiveOldMaterialCode(code)) {
    return
  }
  const key = code.toUpperCase()
  if (seen.has(key)) {
    return
  }
  seen.add(key)
  codes.push(code)
}

/**
 * 解析主表旧品处理文本为物料→处理方式映射
 * @param content 「旧物料:处理方式;…」
 * @returns 映射
 */
function parseTeOldPartDispositionMap(content: string | null | undefined): Map<string, string> {
  const map = new Map<string, string>()
  if (!content || typeof content !== 'string' || !content.trim()) {
    return map
  }
  for (const raw of content.split(/[;\n\r]+/)) {
    const part = raw.trim()
    if (!part || !RegexPatterns.EC_TE_OLD_PART_DISPOSITION_PART.test(part)) {
      continue
    }
    const sep = part.lastIndexOf(':')
    if (sep <= 0) {
      continue
    }
    const material = part.slice(0, sep).trim()
    if (!isEffectiveOldMaterialCode(material)) {
      continue
    }
    map.set(material.toUpperCase(), part.slice(sep + 1).trim())
  }
  return map
}

/**
 * 聚合旧品处理行为主表 ntext
 * @param lines 旧品处理行
 * @returns 「旧物料:处理方式;…」或空串
 */
function composeTeOldPartDisposition(lines: readonly TeOldPartLine[]): string {
  const parts: string[] = []
  const seen = new Set<string>()
  for (const line of lines) {
    const material = String(line.materialCode ?? '').trim()
    const mode = String(line.disposition ?? '').trim()
    if (!isEffectiveOldMaterialCode(material) || !mode) {
      continue
    }
    const key = material.toUpperCase()
    if (seen.has(key)) {
      continue
    }
    const segment = `${material}:${mode}`
    if (!RegexPatterns.EC_TE_OLD_PART_DISPOSITION_PART.test(segment)) {
      continue
    }
    seen.add(key)
    parts.push(segment)
  }
  return parts.length === 0 ? '' : `${parts.join(';')};`
}

/**
 * 从当前设变明细去重有效旧物料（排除「0」）；无内存明细时用后端旧物料组
 * @returns 旧品处理行
 */
function rebuildTeOldPartLines(): TeOldPartLine[] {
  const masterMap = parseTeOldPartDispositionMap(String(formState.ecOldPartDisposition ?? ''))
  const codes: string[] = []
  const seen = new Set<string>()
  const dispositionByCode = new Map<string, string>()

  for (const row of childEcDetailRows.value) {
    const code = String(row.ecOldMaterialCode ?? '').trim()
    collectEffectiveOldMaterialCode(codes, seen, code)
    if (!isEffectiveOldMaterialCode(code)) {
      continue
    }
    const key = code.toUpperCase()
    const rowDisp = String(row.ecOldPartDisposition ?? '').trim()
    // 仅收录合法字典值；非法值（非 1～5/9）不入 map，重建时回落默认 5
    if (isValidEcOldPartDispositionCode(rowDisp) && !dispositionByCode.has(key)) {
      dispositionByCode.set(key, rowDisp)
    }
  }

  // 明细未内嵌（延后导入 / 编辑态服务端分页）：用后端去重旧物料组，保证列出全部有效旧物料
  if (codes.length === 0) {
    const group = String(formState.ecOldMaterialCodeGroup ?? props.formData?.ecOldMaterialCodeGroup ?? '')
    for (const raw of group.split(/[;\n\r]+/)) {
      collectEffectiveOldMaterialCode(codes, seen, raw)
    }
  }

  codes.sort((a, b) => a.localeCompare(b, undefined, { sensitivity: 'base' }))
  return codes.map((materialCode) => {
    const key = materialCode.toUpperCase()
    const fromDetailOrMaster = dispositionByCode.get(key) ?? masterMap.get(key) ?? ''
    return {
      materialCode,
      // 空或非 1/2/3/4/5/9 时默认无处理（5）
      disposition: resolveEcOldPartDispositionOrDefault(fromDetailOrMaster),
    }
  })
}

/** 将旧品处理行同步到主表 ntext 与内存明细行 */
function syncTeOldPartDispositionFromLines() {
  const composed = composeTeOldPartDisposition(oldPartLines.value)
  formState.ecOldPartDisposition = composed
  const map = parseTeOldPartDispositionMap(composed)
  for (const row of childEcDetailRows.value) {
    const code = String(row.ecOldMaterialCode ?? '').trim()
    if (!isEffectiveOldMaterialCode(code)) {
      continue
    }
    const mode = map.get(code.toUpperCase())
    if (mode) {
      row.ecOldPartDisposition = mode
    }
  }
}

/**
 * 旧品处理方式变更
 * @param index 行下标
 * @param value 字典值
 */
function onOldPartDispositionInput(index: number, value: string | number | null | undefined) {
  const line = oldPartLines.value[index]
  if (!line) {
    return
  }
  line.disposition = value == null ? '' : String(value)
  syncTeOldPartDispositionFromLines()
}

/** 明细子表当前页 */
const ecDetailCurrentPage = ref(getTaktDefaultPageIndex())
/** 明细子表每页条数 */
const ecDetailPageSize = ref(getTaktDefaultPageSize())
/** 编辑态明细分页走服务端（详情不内嵌明细，避免把一页当成全量提交） */
const ecDetailUseServerPage = ref(false)
/** 服务端明细当前页 */
const ecDetailPageRows = ref<Record<string, unknown>[]>([])
/** 服务端明细总行数 */
const ecDetailServerTotal = ref(0)
/** 服务端明细加载 */
const ecDetailRowsLoading = ref(false)
/** 明细列表请求序号 */
let ecDetailRowsRequestSeq = 0
/** 明细子表总行数（来源导入走内存行；编辑走服务端总数） */
const ecDetailTableTotal = computed(() =>
  ecDetailUseServerPage.value ? ecDetailServerTotal.value : childEcDetailRows.value.length,
)
/** 明细子表当前页数据（内存分页） */
const paginatedEcDetailRows = computed(() => {
  const rows = childEcDetailRows.value
  if (rows.length === 0) {
    return []
  }
  const size = Math.max(1, ecDetailPageSize.value)
  const start = (ecDetailCurrentPage.value - 1) * size
  return rows.slice(start, start + size)
})
/** 明细表绑定行：编辑按主表分页，来源导入仍用内存行 */
const ecDetailTableRows = computed(() =>
  ecDetailUseServerPage.value ? ecDetailPageRows.value : paginatedEcDetailRows.value,
)

/**
 * 按主表 Id 分页加载未作废设变明细
 * @param ecTeId 设变技术课主表 Id
 */
async function loadEcDetailPage(ecTeId: string): Promise<void> {
  const id = ecTeId.trim()
  if (!id || id === '0') {
    ecDetailPageRows.value = []
    ecDetailServerTotal.value = 0
    return
  }
  const seq = ++ecDetailRowsRequestSeq
  ecDetailRowsLoading.value = true
  try {
    const res = await getEcDetailList({
      ecTeId: id,
      isObsolete: 0,
      pageIndex: ecDetailCurrentPage.value,
      pageSize: ecDetailPageSize.value,
    })
    if (seq !== ecDetailRowsRequestSeq) {
      return
    }
    ecDetailPageRows.value = (res.data ?? []) as Record<string, unknown>[]
    ecDetailServerTotal.value = res.total ?? 0
  } catch (error: unknown) {
    if (seq !== ecDetailRowsRequestSeq) {
      return
    }
    const err = error as { message?: string }
    message.error(err?.message || t('common.feedback.load.data.failed'))
    ecDetailPageRows.value = []
    ecDetailServerTotal.value = 0
  } finally {
    if (seq === ecDetailRowsRequestSeq) {
      ecDetailRowsLoading.value = false
    }
  }
}

/** 明细表宿主（定位弹出窗体并实测 Tab 剩余高度） */
const ecDetailTableHostEl = ref<HTMLElement | null>(null)
/** 附件表宿主（切到附件 Tab 时按同一规则实测剩余高度） */
const ecAttachmentTableHostEl = ref<HTMLElement | null>(null)
/** 弹出窗体 ResizeObserver */
let ecDetailFormHostResizeObserver: ResizeObserver | null = null

/**
 * 明细表 scroll.y：目标为弹出窗体高度 × 5/4，且不得超过 Tab 剩余高度
 * （超出则弹出窗体出现第二套滚动条；❌ 禁止用浏览器视口）
 */
function computeEcDetailTableScrollYPx(hostEl?: HTMLElement | null): number {
  const host = hostEl ?? ecDetailTableHostEl.value
  const ratioY = computeFormHostRatioScrollYPx(host, 5, 4)
  if (host == null || host.clientHeight <= 0) {
    return ratioY
  }
  const tableBody = host.querySelector('.takt-single-table__body') as HTMLElement | null
  if (tableBody == null || tableBody.clientHeight <= 0) {
    return ratioY
  }
  const fittedY = measureHeaderLineLrTableScrollY(host, { reserveSummaryRow: false })
  return Math.max(TAKT_TABLE_SCROLL_Y_MIN, Math.min(ratioY, fittedY))
}

/** 明细表纵向滚动高度（px） */
const ecDetailTableScrollYPx = ref(TAKT_TABLE_SCROLL_Y_MIN)

/** 明细表 scroll 配置 */
const ecDetailTableScroll = computed(() => ({ y: ecDetailTableScrollYPx.value }))

/** 按弹出窗体与 Tab 剩余区重算明细/附件表高度 */
function recalcEcDetailTableScrollY(hostEl?: HTMLElement | null): void {
  ecDetailTableScrollYPx.value = computeEcDetailTableScrollYPx(hostEl)
}

/** 绑定弹出窗体 ResizeObserver（全屏/拖拽改高时重算） */
function bindEcDetailFormHostResizeObserver(): void {
  ecDetailFormHostResizeObserver?.disconnect()
  ecDetailFormHostResizeObserver = null
  const host = (activeTab.value === 'tab-3' ? ecAttachmentTableHostEl.value : ecDetailTableHostEl.value)
    ?? ecDetailTableHostEl.value
  if (host == null || typeof ResizeObserver === 'undefined') {
    return
  }
  const modalTarget =
    (host.closest('.ant-modal-content') as HTMLElement | null)
    ?? (host.closest('.ant-modal') as HTMLElement | null)
    ?? (host.closest('.ant-modal-body') as HTMLElement | null)
  ecDetailFormHostResizeObserver = new ResizeObserver(() => {
    const measureHost = activeTab.value === 'tab-3'
      ? ecAttachmentTableHostEl.value
      : ecDetailTableHostEl.value
    recalcEcDetailTableScrollY(measureHost)
  })
  if (modalTarget != null) {
    ecDetailFormHostResizeObserver.observe(modalTarget)
  }
  ecDetailFormHostResizeObserver.observe(host)
}

onMounted(() => {
  void dictLineStore.loadAllDictLineAsync()
  void nextTick(() => {
    recalcEcDetailTableScrollY()
    bindEcDetailFormHostResizeObserver()
  })
})

/** 切到明细或附件 Tab 时再测一次（弹窗动画/全屏切换后） */
watch(activeTab, (key) => {
  if (key === 'tab-2' || key === 'tab-3') {
    void nextTick(() => {
      recalcEcDetailTableScrollY(key === 'tab-3' ? ecAttachmentTableHostEl.value : ecDetailTableHostEl.value)
      bindEcDetailFormHostResizeObserver()
    })
  }
})

onBeforeUnmount(() => {
  ecDetailFormHostResizeObserver?.disconnect()
  ecDetailFormHostResizeObserver = null
})

const childEcAttachmentRows = ref<Record<string, unknown>[]>([])
/** 附件子表选中行 */
const attachmentSelecmedRowKeys = ref<(string | number)[]>([])
const attachmentSelecmedRows = ref<Record<string, unknown>[]>([])
const attachmentSelecmedRow = ref<Record<string, unknown> | null>(null)
/** 附件子弹窗 */
const attachmentFormVisible = ref(false)
const attachmentFormTitle = ref('')
const attachmentFormData = ref<Record<string, unknown>>({})
const attachmentFormLoading = ref(false)
const attachmentFormRef = ref()

/**
 * 当前编辑行以外的附件文件编码（供弹窗查重）
 */
const attachmentSiblingDocCodes = computed(() => {
  const editing = attachmentFormData.value
  return childEcAttachmentRows.value
    .filter((row, index) => !isSameAttachmentRow(row, editing, index))
    .map((row) => String(row.docCode ?? row.docNo ?? '').trim())
    .filter(Boolean)
})

/**
 * 当前编辑行以外的附件文件名称（供弹窗查重）
 */
const attachmentSiblingFileNames = computed(() => {
  const editing = attachmentFormData.value
  return childEcAttachmentRows.value
    .filter((row, index) => !isSameAttachmentRow(row, editing, index))
    .map((row) => String(row.fileName ?? '').trim())
    .filter(Boolean)
})

/** 主表当前设变号码（供附件 EC 类型自动赋文件编码） */
const currentMasterEcCode = computed(() =>
  String(formState.ecCode ?? formState.ecNo ?? '').trim(),
)

/** 父级传入的编辑 DTO；新增时为 undefined 或空对象 */
interface Props {
  formData?: EcTeFormData | null
  /** 父级提交 loading，禁用表单项 */
  loading?: boolean
  /** 来源设变导入草稿模式：明细只读，附件须上传后保存 */
  sourceImportMode?: boolean
}

const props = withDefaults(defineProps<Props>(), {
  formData: null,
  loading: false,
  sourceImportMode: false,
})

/** 主表 Id（附件 form 外键；未保存时为空） */
const masterEcIdForAttachment = computed(() => props.formData?.ecTeId ?? '')
const attachmentUpdateDisabled = computed(() => attachmentSelecmedRows.value.length !== 1)
const attachmentDeleteDisabled = computed(() => attachmentSelecmedRows.value.length === 0)

/** 明细子表列（与 TaktEcDetail / 来源设变导入草稿对齐） */
const ecDetailTableColumns = computed<TableColumnsType>(() =>
  buildEcDetailTableColumns((field) => pi.columnLabel(field)),
)

/** 内嵌明细 Tab 可见列（显式全列，绕过 TaktSingleTable 默认 8 列截断） */
const ecDetailVisibleColumnKeys = computed(() => [...ECDETAIL_FORM_SUBTABLE_VISIBLE_COLUMN_KEYS])

/** 附件子表默认可见列（与列 dataIndex 一致，避免默认 id 列把业务列挤掉） */
const ecAttachmentVisibleColumnKeys = [
  'plantCode',
  'lineNumber',
  'attachmentType',
  'docCode',
  'fileName',
  'accessUrl',
]
/** 附件列表加载（编辑态按主表 Id 分页拉取，不依赖详情是否内嵌 attachments） */
const attachmentRowsLoading = ref(false)
/** 本次弹窗内用户是否增删改过附件；未改则主表保存不提交附件，避免空表把库内行软删 */
const attachmentRowsTouched = ref(false)
/** 附件列表请求序号（快速切换编辑对象时丢弃过期响应） */
let attachmentRowsRequestSeq = 0

/**
 * 按主表 Id 加载未作废附件（与右侧附件面板同一 list 接口）
 * @param ecTeId 设变技术课主表 Id
 */
async function loadPersistedAttachmentRows(ecTeId: string): Promise<void> {
  const id = ecTeId.trim()
  if (!id || id === '0') {
    return
  }
  const seq = ++attachmentRowsRequestSeq
  attachmentRowsLoading.value = true
  try {
    const res = await getEcAttachmentList({
      ecTeId: id,
      isObsolete: 0,
      pageIndex: getTaktDefaultPageIndex(),
      pageSize: 100,
    })
    if (seq !== attachmentRowsRequestSeq) {
      return
    }
    const rows = (res.data ?? []) as Record<string, unknown>[]
    childEcAttachmentRows.value = normalizeAttachmentRows(rows)
    clearAttachmentSelection()
  } catch (error: unknown) {
    if (seq !== attachmentRowsRequestSeq) {
      return
    }
    const err = error as { message?: string }
    message.error(err?.message || t('common.feedback.load.data.failed'))
  } finally {
    if (seq === attachmentRowsRequestSeq) {
      attachmentRowsLoading.value = false
    }
  }
}

/** 附件子表列（只读展示 + 操作列） */
const ecAttachmentTableColumns = computed<TableColumnsType>(() => {
  const cols: TableColumnsType = [
    {
      title: gi.label('plantCode'),
      dataIndex: 'plantCode',
      key: 'plantCode',
      width: 90,
      ellipsis: true,
      customRender: ({ record }) => formatSubTableCell(record as Record<string, unknown>, 'plantCode'),
    },
    {
      title: ai.label('lineNumber'),
      dataIndex: 'lineNumber',
      key: 'lineNumber',
      width: 90,
      ellipsis: true,
      customRender: ({ record }) => formatSubTableCell(record as Record<string, unknown>, 'lineNumber'),
    },
    {
      title: ai.label('attachmentType'),
      dataIndex: 'attachmentType',
      key: 'attachmentType',
      width: 120,
      ellipsis: true,
      customRender: ({ record }) => h(TaktDictTag, {
        dictHeader: 'logistics_manufacturing_ec_attachment_type',
        value: String((record as Record<string, unknown>).attachmentType ?? ''),
      }),
    },
    {
      title: ai.label('docCode'),
      dataIndex: 'docCode',
      key: 'docCode',
      width: 140,
      ellipsis: true,
      customRender: ({ record }) => renderAttachmentDocCodeCell(record as Record<string, unknown>),
    },
    {
      title: ai.label('fileName'),
      dataIndex: 'fileName',
      key: 'fileName',
      width: 140,
      ellipsis: true,
      customRender: ({ record }) => formatSubTableCell(record as Record<string, unknown>, 'fileName'),
    },
    {
      title: ai.label('accessUrl'),
      dataIndex: 'accessUrl',
      key: 'accessUrl',
      width: 200,
      ellipsis: true,
      customRender: ({ record }) => formatSubTableCell(record as Record<string, unknown>, 'accessUrl'),
    },
  ]
  const actions = [
    {
      key: 'update',
      label: t('common.page.button.edit'),
      shape: 'plain' as const,
      icon: RiEditLine,
      permission: 'logistics:manufacturing:engineering:change:te:update',
      onClick: (record: Record<string, unknown>) => void handleAttachmentEdit(record),
    },
    {
      key: 'delete',
      label: t('common.page.button.delete'),
      shape: 'plain' as const,
      icon: RiDeleteBinLine,
      permission: 'logistics:manufacturing:engineering:change:te:delete',
      onClick: (record: Record<string, unknown>) => void handleAttachmentDeleteOne(record),
    },
  ]
  cols.push(CreateActionColumn({ actions }))
  return cols
})

/**
 * 明细行 row-key
 * @param record 明细行
 * @returns 行 key
 */
function getEcDetailRowKey(record: Record<string, unknown>): string {
  return String(record.ecDetailId ?? record.__rowKey ?? '')
}

/**
 * 附件行 row-key（TaktSingleTable）
 * @param record 附件行
 * @returns 行 key
 */
function getEcAttachmentTableRowKey(record: Record<string, unknown>): string {
  return String(record.__rowKey ?? record.ecAttachmentId ?? '')
}

/**
 * 子表单元格展示文本
 * @param record 行数据
 * @param key 字段名
 * @returns 展示文本
 */
function formatSubTableCell(record: Record<string, unknown>, key: string): string {
  const value = record[key]
  if (value === undefined || value === null || value === '') {
    return '-'
  }
  return String(value)
}

/**
 * 附件子表文件编码：有访问地址且具备 preview 权限时渲染为超链接（鉴权 preview API，不跳转 /uploads 页面）
 * @param record 附件行
 */
function renderAttachmentDocCodeCell(record: Record<string, unknown>): ReturnType<typeof h> | string {
  const code = String(record.docCode ?? record.docNo ?? '').trim()
  const canOpen =
    canPreviewAttachment.value &&
    hasPreviewableAccessUrl(record.accessUrl) &&
    !!code
  if (canOpen) {
    return h(
      'a',
      {
        href: '#',
        class: 'text-primary hover:underline',
        title: t('common.page.button.preview'),
        onClick: (e: MouseEvent) => {
          handleAttachmentDocCodeClick(record, e)
        },
      },
      code,
    )
  }
  return code || '-'
}

/** 规范化附件行（补全 __rowKey） */
function normalizeAttachmentRows(rows: Record<string, unknown>[]): Record<string, unknown>[] {
  const plantCode = String(formState.plantCode ?? '').trim()
  const cultureCode = String(formState.cultureCode ?? '').trim()
  return rows.map((row, index) => {
    const docCode = String(row.docCode ?? row.docNo ?? '').trim()
    return {
      ...row,
      tenantCode: row.tenantCode ?? tenantStore.tenantCode,
      companyCode: row.companyCode ?? tenantStore.companyCode,
      cultureCode: row.cultureCode ?? cultureCode,
      plantCode: row.plantCode ?? plantCode,
      ecCode: row.ecCode ?? row.ecNo ?? '',
      docCode,
      fileName: buildEcAttachmentFileName(docCode, String(row.fileName ?? ''), String(row.accessUrl ?? '')) || row.fileName,
      __rowKey: row.__rowKey ?? row.ecAttachmentId ?? `row-${index}`,
    }
  })
}

/** 重置明细子表分页至第一页 */
function resetEcDetailPagination(): void {
  ecDetailCurrentPage.value = getTaktDefaultPageIndex()
}

/** 编辑态从 formData 同步各子表行 */
function syncChildRowsFromFormData(val: EcTeFormData | null | undefined) {
  const plantCode = String(val?.plantCode ?? formState.plantCode ?? '')
  const ecCode = String(val?.ecCode ?? val?.ecNo ?? formState.ecCode ?? formState.ecNo ?? '')
  childEcDetailRows.value = (((val as any)?.ecDetails ?? []) as Record<string, unknown>[]).map((row, index) => ({
    ...row,
    plantCode: row.plantCode ?? plantCode,
    ecCode: row.ecCode ?? row.ecNo ?? ecCode,
    __rowKey: row.__rowKey ?? row.ecDetailId ?? `detail-row-${index}`,
  }))
  resetEcDetailPagination()
  childEcAttachmentRows.value = normalizeAttachmentRows(((val as any)?.attachments ?? []) as Record<string, unknown>[])
  clearAttachmentSelection()
}

/**
 * 附件行唯一键
 * @param record 附件行
 * @param index 行索引
 * @returns 行 key
 */
function getAttachmentRowKey(record: Record<string, unknown>, index: number): string {
  return String(record.__rowKey ?? record.ecAttachmentId ?? `row-${index}`)
}

/** 清空附件子表选中态 */
function clearAttachmentSelection() {
  attachmentSelecmedRowKeys.value = []
  attachmentSelecmedRows.value = []
  attachmentSelecmedRow.value = null
}

/**
 * 是否同一附件行
 * @param row 列表行
 * @param target 目标行
 * @param index 列表索引
 */
function isSameAttachmentRow(
  row: Record<string, unknown>,
  target: Record<string, unknown>,
  index: number,
): boolean {
  const rowKey = getAttachmentRowKey(row, index)
  const targetKey = getAttachmentRowKey(target, 0)
  if (rowKey === targetKey) {
    return true
  }
  const rowId = String(row.ecAttachmentId ?? '')
  const targetId = String(target.ecAttachmentId ?? '')
  return rowId.length > 0 && rowId === targetId
}

const attachmentRowSelection = computed(() => ({
  selecmedRowKeys: attachmentSelecmedRowKeys.value,
  onChange: (keys: (string | number)[], rows: Record<string, unknown>[]) => {
    attachmentSelecmedRowKeys.value = keys
    attachmentSelecmedRows.value = rows
    attachmentSelecmedRow.value = rows.length === 1 ? (rows[0] ?? null) : null
  },
  onSelect: (record: Record<string, unknown>, selecmed: boolean) => {
    if (selecmed) {
      attachmentSelecmedRow.value = record
    } else if (
      attachmentSelecmedRow.value != null
      && isSameAttachmentRow(record, attachmentSelecmedRow.value, 0)
    ) {
      attachmentSelecmedRow.value = null
    }
  },
  onSelectAll: (selecmed: boolean, rows: Record<string, unknown>[]) => {
    attachmentSelecmedRow.value = selecmed && rows.length === 1 ? (rows[0] ?? null) : null
  },
}))

/**
 * 附件行点击选中
 * @param record 行数据
 */
function onAttachmentClickRow(record: Record<string, unknown>) {
  const index = childEcAttachmentRows.value.findIndex((row, i) => isSameAttachmentRow(row, record, i))
  const key = getAttachmentRowKey(record, index >= 0 ? index : 0)
  return {
    onClick: () => {
      attachmentSelecmedRowKeys.value = [key]
      attachmentSelecmedRows.value = [record]
      attachmentSelecmedRow.value = record
    },
    class: attachmentSelecmedRowKeys.value.includes(key)
      ? 'takt-header-line-table-row-selecmed cursor-pointer'
      : 'cursor-pointer',
  }
}

/** 打开新增附件弹窗 */
function handleAttachmentCreate() {
  attachmentFormTitle.value = t('common.dialog.title.create', { entity: ai.self() })
  const ecCode = String(formState.ecCode ?? formState.ecNo ?? '').trim()
  attachmentFormData.value = {
    tenantCode: String(formState.tenantCode ?? tenantStore.tenantCode ?? ''),
    companyCode: String(formState.companyCode ?? tenantStore.companyCode ?? ''),
    cultureCode: String(formState.cultureCode ?? userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? ''),
    plantCode: String(formState.plantCode ?? ''),
    ecCode,
    attachmentType: 'EC',
    docCode: ecCode,
  }
  attachmentFormVisible.value = true
}

/** 工具栏编辑：打开当前单选附件行 */
function handleAttachmentUpdate() {
  if (attachmentSelecmedRow.value) {
    handleAttachmentEdit(attachmentSelecmedRow.value)
  } else {
    message.warning(t('common.tip.select.to.action', {
      action: t('common.page.button.edit'),
      entity: ai.self(),
    }))
  }
}

/**
 * 打开编辑附件弹窗
 * @param record 附件行
 */
function handleAttachmentEdit(record: Record<string, unknown>) {
  attachmentFormTitle.value = t('common.dialog.title.edit', { entity: ai.self() })
  attachmentFormData.value = { ...record }
  attachmentFormVisible.value = true
}

/** 提交附件子弹窗（内存增改，随主表一并保存） */
async function handleAttachmentFormSubmit() {
  const refInst = attachmentFormRef.value
  if (!refInst?.validate) {
    return
  }
  try {
    await refInst.validate()
  } catch {
    return
  }
  attachmentFormLoading.value = true
  try {
    const values = refInst.getValues?.() ?? {}
    const editing = attachmentFormData.value
    const editingId = editing?.ecAttachmentId
    const editingClientKey = editing?.__rowKey
    const isEdit = !!(editingId || editingClientKey)
    if (isEdit) {
      childEcAttachmentRows.value = childEcAttachmentRows.value.map((row, index) => {
        if (isSameAttachmentRow(row, editing, index)) {
          return {
            ...row,
            ...values,
            ecAttachmentId: row.ecAttachmentId,
            __rowKey: row.__rowKey ?? editingClientKey,
          }
        }
        return row
      })
    } else {
      const rows = childEcAttachmentRows.value
      const maxLine = rows.reduce((max, row) => {
        const line = Number(row.lineNumber)
        return Number.isFinite(line) ? Math.max(max, line) : max
      }, 0)
      const lineNumber = values.lineNumber ?? (maxLine > 0 ? maxLine + 10 : 10)
      childEcAttachmentRows.value = [
        ...rows,
        {
          __rowKey: `client-${crypto.randomUUID()}`,
          ...values,
          lineNumber,
          ecCode: String(formState.ecCode ?? formState.ecNo ?? ''),
        },
      ]
    }
    attachmentRowsTouched.value = true
    attachmentFormVisible.value = false
    attachmentFormData.value = {}
    nextTick(() => attachmentFormRef.value?.resetFields?.())
    clearAttachmentSelection()
  } finally {
    attachmentFormLoading.value = false
  }
}

/** 关闭附件子弹窗 */
function handleAttachmentFormCancel() {
  attachmentFormVisible.value = false
  attachmentFormData.value = {}
  nextTick(() => attachmentFormRef.value?.resetFields?.())
}

/**
 * 从内存列表移除附件行
 * @param records 待删行
 */
function removeAttachmentRows(records: Record<string, unknown>[]) {
  if (records.length === 0) {
    return
  }
  attachmentRowsTouched.value = true
  childEcAttachmentRows.value = childEcAttachmentRows.value.filter(
    (row, index) => !records.some((target) => isSameAttachmentRow(row, target, index)),
  )
  clearAttachmentSelection()
}

/** 工具栏批删附件行 */
function handleAttachmentDelete() {
  if (attachmentSelecmedRows.value.length === 0) {
    message.warning(t('common.tip.select.to.action', {
      action: t('common.page.button.delete'),
      entity: ai.self(),
    }))
    return
  }
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.count', {
      entity: ai.self(),
      count: attachmentSelecmedRows.value.length,
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: () => {
      removeAttachmentRows([...attachmentSelecmedRows.value])
      message.success(t('common.feedback.deleted', { target: ai.self() }))
    },
  })
}

/**
 * 行内删除单条附件
 * @param record 附件行
 */
function handleAttachmentDeleteOne(record: Record<string, unknown>) {
  Modal.confirm({
    title: t('common.tip.confirm.delete.title'),
    content: t('common.tip.confirm.delete.entity', {
      entity: ai.self(),
      name: t('common.tip.this.target', { target: ai.self() }),
    }),
    okText: t('common.page.button.delete'),
    cancelText: t('common.page.button.cancel'),
    onOk: () => {
      removeAttachmentRows([record])
      message.success(t('common.feedback.deleted', { target: ai.self() }))
    },
  })
}

/** 组装 Create/Update 载荷（主表 + 子表数组） */
function buildSubmitPayload() {
  syncTeOldPartDispositionFromLines()
  const masterId = String(props.formData?.ecTeId ?? '').trim()
  const ecIdForChild = masterId || '0'
  const masterEcCode = String(formState.ecCode ?? formState.ecNo ?? '').trim()
  const masterCulture = String(formState.cultureCode ?? userStore.userInfo?.companyDefaultCulture ?? userStore.userInfo?.cultureCode ?? '').trim()
  const masterPlant = String(formState.plantCode ?? '').trim()
  const payload: Record<string, unknown> = {
    ...formState,
    ecCode: masterEcCode,
    cultureCode: masterCulture,
    plantCode: masterPlant,
    ecOldPartDisposition: formState.ecOldPartDisposition ?? '',
    ecDetails: childEcDetailRows.value.map((rest) => {
      const { __rowKey, ecNo, docNo, ...row } = rest
      return {
        ...row,
        tenantCode: row.tenantCode ?? tenantStore.tenantCode,
        companyCode: row.companyCode ?? tenantStore.companyCode,
        cultureCode: row.cultureCode ?? masterCulture,
        plantCode: row.plantCode ?? masterPlant,
        ecCode: row.ecCode ?? ecNo ?? masterEcCode,
        ecTeId: ecIdForChild,
      }
    }),
  }
  const submitAttachments = props.sourceImportMode
    || attachmentRowsTouched.value
    || !props.formData?.ecTeId
  if (!submitAttachments) {
    delete payload.attachments
  } else {
    payload.attachments = childEcAttachmentRows.value.map((rest) => {
      const { __rowKey, ecNo, docNo, ...row } = rest
      const docCode = String(row.docCode ?? docNo ?? '').trim()
      return {
        ...row,
        tenantCode: row.tenantCode ?? tenantStore.tenantCode,
        companyCode: row.companyCode ?? tenantStore.companyCode,
        cultureCode: row.cultureCode ?? masterCulture,
        plantCode: row.plantCode ?? masterPlant,
        ecTeId: ecIdForChild,
        ecCode: row.ecCode ?? ecNo ?? masterEcCode,
        docCode,
        fileName: buildEcAttachmentFileName(docCode, String(row.fileName ?? ''), String(row.accessUrl ?? '')) || row.fileName,
      }
    })
  }
  if (props.sourceImportMode) {
    payload.ecEntryDate = formatLocalTodayYmd()
  }
  // 大明细：不回传 EcDetails，仅带 SourceEcHeaderId，由服务端从来源表物化
  const detailsDeferred = Boolean(formState.detailsDeferred ?? props.formData?.detailsDeferred)
  const sourceEcHeaderId = String(formState.sourceEcHeaderId ?? props.formData?.sourceEcHeaderId ?? '').trim()
  if (detailsDeferred && sourceEcHeaderId) {
    payload.sourceEcHeaderId = sourceEcHeaderId
    payload.detailsDeferred = true
    payload.deferredDetailCount = Number(formState.deferredDetailCount ?? props.formData?.deferredDetailCount ?? 0)
    payload.ecDetails = []
  }
  return payload
}

/** a-form 实例 ref */
const formRef = ref()
/** 表单双向绑定模型 */
const formState = reactive<Record<string, any>>({})
/**
 * 本地当天日期（YYYY-MM-DD）；来源导入录入日期固定为此值
 * @returns 当天日期字符串
 */
function formatLocalTodayYmd(): string {
  const now = new Date()
  const y = String(now.getFullYear())
  const m = String(now.getMonth() + 1).padStart(2, '0')
  const d = String(now.getDate()).padStart(2, '0')
  return `${y}-${m}-${d}`
}

/**
 * 来源导入时将录入日期锁定为当天
 * @param target 表单数据
 */
function applySourceImportEntryDate(target: Record<string, unknown>) {
  if (props.sourceImportMode) {
    target.ecEntryDate = formatLocalTodayYmd()
  }
}

/** 来源导入设变状态默认：发行（字典 logistics_manufacturing_ec_te_status；1=发行，2=执行中，3=完成） */
const SOURCE_IMPORT_EC_STATUS_ISSUED = 1

/** 实施范围默认：全仕向（字典 logistics_manufacturing_ec_impl_scope_category；1=全仕向） */
const DEFAULT_EC_SCOPE_ALL_DESTINATION = 1

/**
 * 来源导入时设变状态默认选中发行（0 / 空视为未选）
 * @param target 表单数据
 */
function applySourceImportEcStatus(target: Record<string, unknown>) {
  if (!props.sourceImportMode) {
    return
  }
  const raw = target.ecStatus
  const num = typeof raw === 'number' ? raw : Number(raw)
  if (num !== 1 && num !== 2 && num !== 3) {
    target.ecStatus = SOURCE_IMPORT_EC_STATUS_ISSUED
  }
}

/** 字典下拉 */
const dictLineStore = useDictLineStore()

/**
 * 字典项转为下拉（数值 value + 翻译后的标签）
 * @param dictHeader 字典类型
 * @param includeValues 仅保留这些值；空则全部
 * @returns {{ label: string; value: number }[]} 选项
 */
function scopeDictOptions(dictHeader: string, includeValues?: readonly number[]) {
  return dictLineStore.getDictOptionsForSelect(dictHeader, {
    valueField: 'dictValue',
    labelField: 'dictLabel',
  }).flatMap((option) => {
    const num = Number(option.value)
    if (!Number.isFinite(num)) {
      return []
    }
    if (includeValues?.length && !includeValues.some((item) => item === num)) {
      return []
    }
    const i18nKey = typeof option.i18nKey === 'string' ? option.i18nKey.trim() : ''
    const translated = i18nKey ? translateLocaleMessage(i18nKey) : ''
    const label = translated && translated !== i18nKey ? translated : String(option.label ?? option.dictLabel ?? num)
    return [{ label, value: num }]
  })
}

/** 实施范围下拉 */
const ecImplScopeSelectOptions = computed(() => scopeDictOptions('logistics_manufacturing_ec_impl_scope_category'))

/** 部门范围可选项（全仕向三项可选；部管仅按成品；内部/技术仅按设变） */
const ecControlScopeIncludeValues = computed(() => taktEcControlScopeChoices(Number(formState.ecImplScope)).allowed)

/** 部管、内部、技术的部门实施范围只有一项，下拉不可改 */
const ecControlScopeLocked = computed(() => Number(formState.ecImplScope) !== TaktEcScope.AllDestination)

/** 设变状态为完成时，实施范围与部门实施范围不可改 */
const ecImplScopeLocked = computed(() => Number(formState.ecStatus) === 3)

/** 部门范围下拉 */
const ecControlScopeSelectOptions = computed(() => scopeDictOptions(
  'logistics_manufacturing_ec_control_scope_category',
  ecControlScopeIncludeValues.value,
))

/**
 * 实施范围对照表：各部门实际控制范围（ResolveForDept）+ 物料编码组回填说明。
 * 全仕向与部管追加非 FERT、停产两行（自动填写）。内部与技术不追加。
 */
const deptScopeRows = computed(() => {
  const ecImplScope = Number(formState.ecImplScope)
  const ecControlScope = Number(formState.ecControlScope)
  const autoFill = t('logistics.manufacturing.engineering-change.ec-te.page.scopeDepts.autoFill')
  const scopeOptions = scopeDictOptions('logistics_manufacturing_ec_control_scope_category')
  const rows = EC_SCOPE_FORM_DEPTS.map((dept) => {
    const display = taktEcDeptDedupDisplay(dept.code, ecImplScope, ecControlScope)
    const scopeLabel = scopeOptions.find((item) => item.value === display.value)?.label ?? ''
    const hintKey = taktEcDeptMaterialGroupHintKey(dept.code)
    const hint = hintKey
      ? t(`logistics.manufacturing.engineering-change.ec-te.page.scopeDepts.${hintKey}`)
      : ''
    const text = hint ? `${scopeLabel}；${hint}` : scopeLabel
    return { ...dept, text }
  })
  if (ecImplScope === TaktEcScope.AllDestination || ecImplScope === TaktEcScope.MaterialControl) {
    rows.push(
      {
        code: 'nonFert',
        labelKey: 'logistics.manufacturing.engineering-change.ec-te.page.scopeDepts.nonFert',
        text: autoFill,
      },
      {
        code: 'discontinued',
        labelKey: 'logistics.manufacturing.engineering-change.ec-te.page.scopeDepts.discontinued',
        text: autoFill,
      },
    )
  }
  return rows
})

/**
 * 切换实施范围时，部门实施范围改选该范围的默认项
 * @param value 实施范围
 */
function handleEcImplScopeChange(value: unknown) {
  const scope = typeof value === 'number' ? value : Number(value)
  formState.ecControlScope = taktEcControlScopeChoices(scope).defaultValue
}

/**
 * 实施范围未选时默认全仕向；部门实施范围不在允许集合内时改为该范围的默认项
 * @param target 表单数据
 */
function applyDefaultEcImplScope(target: Record<string, unknown>) {
  const raw = target.ecImplScope
  const num = typeof raw === 'number' ? raw : Number(raw)
  const scope = num === 1 || num === 2 || num === 3 || num === 4 ? num : DEFAULT_EC_SCOPE_ALL_DESTINATION
  target.ecImplScope = scope
  target.ecControlScope = taktNormalizeEcControlScope(scope, target.ecControlScope)
}

/** 表单字段默认值（来源导入时录入日期固定当天，设变状态默认发行，实施范围默认全仕向，控制范围默认按成品） */
function applyFormDefaults(target: Record<string, unknown>) {
  applySourceImportEntryDate(target)
  applySourceImportEcStatus(target)
  applyDefaultEcImplScope(target)
}

/** 将 API ecCode 映射到表单 ecNo（历史表单字段名） */
function normalizeMasterFormFields(target: Record<string, unknown>): void {
  const ecCode = target.ecCode
  if (typeof ecCode === 'string' && ecCode.trim() && !target.ecNo) {
    target.ecNo = ecCode
  }
  if (!target.ecCode && target.ecNo) {
    target.ecCode = target.ecNo
  }
  if (target.ExtField != null && target.extField == null) {
    target.extField = target.ExtField
    delete target.ExtField
  }
}

/** 编辑态灌入 formData；新增态恢复默认值（须含 ecTeId 才视为编辑） */
watch(
  () => props.formData,
  (val) => {
    if (val?.ecTeId) {
      attachmentRowsTouched.value = false
      const next = { ...val } as Record<string, unknown>
      Object.keys(formState).forEach((k) => delete formState[k])
      delete (next as any).ecDetails
      delete (next as any).attachments
      normalizeMasterFormFields(next)
      applyScopeDefaults(next)
      applyDefaultEcImplScope(next)
      Object.assign(formState, next)
      syncChildRowsFromFormData(val)
      ecDetailUseServerPage.value = !props.sourceImportMode
      if (ecDetailUseServerPage.value) {
        childEcDetailRows.value = []
        resetEcDetailPagination()
        void loadEcDetailPage(String(val.ecTeId ?? ''))
      }
      void loadPersistedAttachmentRows(String(val.ecTeId ?? ''))
      formRef.value?.clearValidate()
    } else {
      Object.keys(formState).forEach((k) => delete formState[k])
      if (val && typeof val === 'object' && Object.keys(val).length > 0) {
        const next = { ...val } as Record<string, unknown>
        delete (next as any).ecDetails
        delete (next as any).attachments
        normalizeMasterFormFields(next)
        Object.assign(formState, next)
        syncChildRowsFromFormData(val)
        ecDetailUseServerPage.value = false
      } else {
        ecDetailUseServerPage.value = false
        ecDetailPageRows.value = []
        ecDetailServerTotal.value = 0
        childEcDetailRows.value = []
        resetEcDetailPagination()
        childEcAttachmentRows.value = []
        clearAttachmentSelection()
      }
      applyFormDefaults(formState)
      applyScopeDefaults(formState as Record<string, unknown>, true)
      formRef.value?.clearValidate()
    }
  },
  { immediate: true }
)

/** 编辑态翻页向服务端重拉明细 */
watch(
  () => [ecDetailCurrentPage.value, ecDetailPageSize.value] as const,
  () => {
    if (!ecDetailUseServerPage.value) {
      return
    }
    const id = String(props.formData?.ecTeId ?? '').trim()
    if (!id) {
      return
    }
    void loadEcDetailPage(id)
  },
)

/** 明细行数变化时校正当前页（避免删行后停留在空页） */
watch(
  () => childEcDetailRows.value.length,
  (total) => {
    if (total === 0) {
      resetEcDetailPagination()
      return
    }
    const size = Math.max(1, ecDetailPageSize.value)
    const maxPage = Math.max(1, Math.ceil(total / size))
    if (ecDetailCurrentPage.value > maxPage) {
      ecDetailCurrentPage.value = maxPage
    }
  },
)

/** 明细旧物料清单或延后旧物料组变化时重建旧品处理页签行 */
watch(
  () => [
    childEcDetailRows.value.length,
    String(formState.ecOldMaterialCodeGroup ?? ''),
    String(props.formData?.ecOldMaterialCodeGroup ?? ''),
    String(props.formData?.ecTeId ?? ''),
    String(props.formData?.ecOldPartDisposition ?? ''),
  ] as const,
  () => {
    oldPartLines.value = rebuildTeOldPartLines()
    // 空处理默认 4 后写回主表 ntext 与内存明细，保证提交落库
    syncTeOldPartDispositionFromLines()
  },
  { immediate: true },
)

/** 公司/租户切换时，新增态表单同步隔离字段 */
watch(
  () => [tenantStore.tenantCode, tenantStore.companyCode, userStore.userInfo?.companyDefaultCulture, userStore.userInfo?.cultureCode] as const,
  () => {
    const isCreate = !props.formData?.ecTeId
    if (isCreate) {
      applyScopeDefaults(formState, true)
    }
  },
)

/** 表单校验规则（与 FluentValidation 必填对齐） */
const rules = computed<Record<string, Rule[]>>(() => ({
  plantCode: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: gi.label('plantCode') }),
      trigger: 'blur'
    }
  ],
  ecNo: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: gi.label('ecCode') }),
      trigger: 'blur'
    }
  ],
  ecIssueDate: [
    {
      required: true,
      message: t('common.page.form.placeholder.select', { field: gi.label('ecIssueDate') }),
      trigger: 'change'
    }
  ],
  changeStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: gi.label('changeStatus') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: gi.label('changeStatus') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  ecTitle: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: gi.label('ecTitle') }),
      trigger: 'blur'
    }
  ],
  ecContent: [
    {
      required: true,
      message: t('common.page.form.placeholder.required', { field: gi.label('ecContent') }),
      trigger: 'blur'
    }
  ],
  ecLeader: [
    {
      required: true,
      message: t('common.page.form.placeholder.select', { field: gi.label('ecLeader') }),
      trigger: 'change'
    }
  ],
  ecLossAmount: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: gi.label('ecLossAmount') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: gi.label('ecLossAmount') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  ecImplScope: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: gi.label('ecImplScope') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: gi.label('ecImplScope') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
  ecEntryDate: [
    {
      required: true,
      message: t('common.page.form.placeholder.select', { field: gi.label('ecEntryDate') }),
      trigger: 'change'
    }
  ],
  ecStatus: [{
    validator: async (_rule, value) => {
      if (value === undefined || value === null || value === '') {
        return Promise.reject(t('common.page.form.placeholder.select', { field: gi.label('ecStatus') }))
      }
      const num = typeof value === 'number' ? value : Number(value)
      if (!Number.isFinite(num)) {
        return Promise.reject(t('common.page.form.placeholder.select', { field: gi.label('ecStatus') }))
      }
      return Promise.resolve()
    },
    trigger: 'change'
  }],
}))

/** 校验表单（失败 throw，供父级 handleFormSubmit 捕获） */
async function validate() {
  syncTeOldPartDispositionFromLines()
  if (props.sourceImportMode) {
    const incomplete = oldPartLines.value.some((line) => !String(line.disposition ?? '').trim())
    if (oldPartLines.value.length === 0 || incomplete) {
      activeTab.value = 'tab-oldpart'
      const msg = t('logistics.manufacturing.engineering-change.ec-te.page.oldPart.dispositionRequired')
      message.warning(msg)
      throw new Error(msg)
    }
  }
  await formRef.value?.validate()
  const attachmentRows = childEcAttachmentRows.value
  if (props.sourceImportMode && attachmentRows.length === 0) {
    activeTab.value = 'tab-3'
    const msg = t('logistics.manufacturing.engineering-change.ec-te.page.sourceEcHeaderInput.attachmentRequired')
    message.warning(msg)
    throw new Error(msg)
  }
  for (let i = 0; i < attachmentRows.length; i += 1) {
    const row = attachmentRows[i]
    const url = String(row.accessUrl ?? '').trim()
    const fileName = String(row.fileName ?? '').trim()
    const attachmentType = String(row.attachmentType ?? '').trim()
    const docCode = String(row.docCode ?? row.docNo ?? '').trim()
    const ecCode = String(formState.ecCode ?? formState.ecNo ?? row.ecCode ?? row.ecNo ?? '').trim()
    if (!props.sourceImportMode && (!attachmentType || !docCode)) {
      activeTab.value = 'tab-3'
      const msg = t('common.page.form.placeholder.required', { field: ai.self() })
      message.warning(msg)
      throw new Error(msg)
    }
    if (attachmentType && docCode && !isValidEcAttachmentDocCode(attachmentType, docCode, ecCode)) {
      activeTab.value = 'tab-3'
      const hintKey = getEcAttachmentDocCodeHintKey(attachmentType)
      const msg = t(`${ATTACHMENT_DOC_CODE_I18N}.formatInvalid`, {
        hint: t(`${ATTACHMENT_DOC_CODE_I18N}.hint.${hintKey}`),
      })
      message.warning(msg)
      throw new Error(msg)
    }
    if (!url || url === '-' || !fileName) {
      activeTab.value = 'tab-3'
      const msg = t('logistics.manufacturing.engineering-change.ec-te.page.sourceEcHeaderInput.attachmentUploadRequired', { row: i + 1 })
      message.warning(msg)
      throw new Error(msg)
    }
  }
  const seenDocCodes = new Set<string>()
  for (let i = 0; i < attachmentRows.length; i += 1) {
    const docCode = String(attachmentRows[i].docCode ?? attachmentRows[i].docNo ?? '').trim()
    if (!docCode) {
      continue
    }
    if (seenDocCodes.has(docCode)) {
      activeTab.value = 'tab-3'
      const msg = t(`${ATTACHMENT_DOC_CODE_I18N}.duplicate`, { code: docCode })
      message.warning(msg)
      throw new Error(msg)
    }
    seenDocCodes.add(docCode)
  }
  return formState
}

/** 映射为 Create/Update DTO */
function getValues(): Record<string, any> {
  const payload = buildSubmitPayload() as Record<string, unknown>
  if ('changeStatus' in payload) {
    const rawchangeStatus = payload.changeStatus
    payload.changeStatus = typeof rawchangeStatus === 'number' ? rawchangeStatus : Number(rawchangeStatus)
  }
  if ('ecLossAmount' in payload) {
    const rawecLossAmount = payload.ecLossAmount
    payload.ecLossAmount = typeof rawecLossAmount === 'number' ? rawecLossAmount : Number(rawecLossAmount)
  }
  if ('ecStatus' in payload) {
    const rawecStatus = payload.ecStatus
    payload.ecStatus = typeof rawecStatus === 'number' ? rawecStatus : Number(rawecStatus)
  }
  if ('ecImplScope' in payload) {
    const rawEcImplScope = payload.ecImplScope
    const parsed = typeof rawEcImplScope === 'number' ? rawEcImplScope : Number(rawEcImplScope)
    payload.ecImplScope = Number.isFinite(parsed) ? parsed : 0
  }
  if ('ecControlScope' in payload) {
    const rawEcControlScope = payload.ecControlScope
    const parsedDept = typeof rawEcControlScope === 'number' ? rawEcControlScope : Number(rawEcControlScope)
    payload.ecControlScope = Number.isFinite(parsedDept) ? parsedDept : 0
  }
  if ('sortOrder' in payload) delete payload.sortOrder
  if ('ecNo' in payload && payload.ecCode) delete payload.ecNo
  return payload
}

/** 重置表单与子表行（弹窗未 destroy 时父级 nextTick 也会调用） */
function resetFields() {
  Object.keys(formState).forEach((k) => delete formState[k])
  if (props.formData && typeof props.formData === 'object') {
    Object.assign(formState, props.formData)
  }
  applyFormDefaults(formState)
  applyScopeDefaults(formState as Record<string, unknown>, !props.formData?.ecTeId)
  attachmentRowsTouched.value = false
  const ecId = String(props.formData?.ecTeId ?? '').trim()
  if (ecId && ecId !== '0') {
    syncChildRowsFromFormData(props.formData)
    ecDetailUseServerPage.value = !props.sourceImportMode
    if (ecDetailUseServerPage.value) {
      childEcDetailRows.value = []
      resetEcDetailPagination()
      void loadEcDetailPage(ecId)
    }
    void loadPersistedAttachmentRows(ecId)
  } else {
    ecDetailUseServerPage.value = false
    ecDetailPageRows.value = []
    ecDetailServerTotal.value = 0
    childEcDetailRows.value = []
    resetEcDetailPagination()
    childEcAttachmentRows.value = []
    clearAttachmentSelection()
  }
  attachmentFormVisible.value = false
  attachmentFormData.value = {}
  oldPartLines.value = rebuildTeOldPartLines()
  syncTeOldPartDispositionFromLines()
  activeTab.value = 'tab-0'
  formRef.value?.clearValidate()
}

defineExpose({ validate, getValues, resetFields })
</script>

<style scoped lang="css">
.ec-form-tabs.ant-tabs {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
  min-width: 0;
}

.ec-form-tabs :deep(.ant-tabs-nav) {
  flex-shrink: 0;
  margin-bottom: 8px;
}

.ec-form-tabs :deep(.ant-tabs-content-holder) {
  flex: 1 1 auto;
  min-height: 0;
  min-width: 0;
  overflow: hidden;
}

.ec-form-tabs :deep(.ant-tabs-content) {
  height: 100%;
  min-height: 0;
  min-width: 0;
}

.ec-form-tabs :deep(.ant-tabs-tabpane-hidden) {
  display: none !important;
}

.ec-form-tabs :deep(.ant-tabs-tabpane-active) {
  display: flex;
  flex-direction: column;
  height: 100%;
  min-height: 0;
  min-width: 0;
  overflow: hidden;
}

.ec-form-tabs :deep(.takt-form-content-rows-10),
.ec-form-tabs :deep(.takt-form-content-rows-5) {
  flex: 1 1 auto;
  min-height: 0;
  overflow: auto;
}

.ec-form-detail-table-wrap {
  min-height: 0;
  min-width: 0;
  height: 100%;
  overflow: hidden;
}
</style>
