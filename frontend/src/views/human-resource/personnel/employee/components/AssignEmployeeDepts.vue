<!-- ======================================== -->
<!-- 项目名称：节拍智控·TaktWise -->
<!-- 命名空间：@/views/human-resource/personnel/employee/components -->
<!-- 文件名称：AssignEmployeeDepts.vue -->
<!-- 功能描述：分配员工所属部门弹窗；对照 AssignRoleCompanies；getDeptOptions(valueField=id) / getEmployeeDeptIds。 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <TaktModal
    v-model:open="visible"
    :title="t('common.page.button.allocatedeptuser')"
    :confirm-loading="loading"
    @ok="handleSubmit"
    @cancel="handleCancel"
  >
    <a-form
      :label-col="{ span: 4 }"
      :wrapper-col="{ span: 20 }"
      layout="horizontal"
    >
      <a-form-item :label="t('entity.employeeheader._self')">
        <a-input
          :value="employeeInfo"
          disabled
        />
      </a-form-item>
      <a-row :gutter="24">
        <a-col :span="24">
          <a-form-item
            :label="t('entity.dept._self')"
            :label-col="{ span: 24 }"
            :wrapper-col="{ span: 24 }"
          >
            <TaktTransfer
              v-model:target-keys="targetKeys"
              :data-source="dataSource"
              :titles="[t('common.tip.transfer.unassigned'), t('common.tip.transfer.assigned')]"
              :loading="optionsLoading"
            />
          </a-form-item>
        </a-col>
      </a-row>
    </a-form>
  </TaktModal>
</template>

<script setup lang="ts">
/**
 * 分配员工所属部门：部门 Transfer（key=部门 Id），提交 assignEmployeeDepts。
 */
import { useI18n } from 'vue-i18n'
import { message } from 'ant-design-vue'
import { getDeptOptions } from '@/api/human-resource/organization/dept.api'
import { getEmployeeAssignableDeptOptions } from '@/api/human-resource/personnel/employeeHeader.api'
import { getEmployeeDeptIds, assignEmployeeDepts } from '@/api/identity/rbac.api'
import type { EmployeeHeader } from '@/types/human-resource/personnel/employeeHeader.types'
import type { EmployeeDept } from '@/types/human-resource/organization/employeeDept.types'
import type { TaktSelectOption } from '@/types/common.types'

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
 * 从员工行解析主键
 * @param employee 员工
 * @returns {string}
 */
function resolveEmployeeHeaderId(
  employee: EmployeeHeader | Record<string, unknown> | null | undefined
): string {
  if (employee == null) return ''
  const row = employee as Record<string, unknown>
  const raw = row.employeeHeaderId ?? row.id ?? row.key
  return raw == null ? '' : String(raw)
}

/** 组件入参 */
interface Props {
  /** 是否显示对话框 */
  open?: boolean
  /** 目标员工 */
  employee?: EmployeeHeader | null
}

const props = withDefaults(defineProps<Props>(), {
  open: false,
  employee: null
})

const emit = defineEmits<{
  'update:open': [value: boolean]
  'success': []
}>()

const { t } = useI18n()
const logger = createLogger('AssignEmployeeDepts')

/** 弹窗显隐 */
const visible = ref(false)
/** 提交 loading */
const loading = ref(false)
/** 选项 loading */
const optionsLoading = ref(false)
/** 已选 deptId */
const targetKeys = ref<string[]>([])
/** 全量部门选项 */
const allOptions = ref<TaktSelectOption[]>([])
/** 员工 id */
const employeeHeaderId = ref('')
/** 员工只读展示 */
const employeeInfo = ref('')

/** Transfer 数据源（valueField=id 时 DictValue=部门 Id） */
const dataSource = computed(() =>
  allOptions.value.map((item) => ({
    key: String(item.dictValue ?? ''),
    title: item.dictLabel ?? '',
    description: String(item.dictValue ?? ''),
  })).filter((row) => row.key.length > 0)
)

watch(() => props.open, (val) => {
  visible.value = val
  if (val && props.employee) {
    void loadEmployeeDepts()
  }
})

watch(visible, (val) => {
  emit('update:open', val)
})

/**
 * 加载部门选项与员工已绑 deptId
 * @returns {Promise<void>}
 */
async function loadEmployeeDepts() {
  const id = resolveEmployeeHeaderId(props.employee)
  if (!id) {
    message.error(t('common.validation.not.found', { field: `${t('entity.employeeheader._self')} ID` }))
    return
  }
  try {
    loading.value = true
    optionsLoading.value = true
    employeeHeaderId.value = id
    const employee = props.employee as EmployeeHeader
    employeeInfo.value = `${employee.employeeName ?? ''}${employee.employeeCode ? `（${employee.employeeCode}）` : ''}`
    let allDepts: TaktSelectOption[] = []
    try {
      allDepts = await getEmployeeAssignableDeptOptions()
    } catch {
      allDepts = await getDeptOptions(undefined, undefined, 'id')
    }
    const employeeDepts = await getEmployeeDeptIds(id)
    allOptions.value = Array.isArray(allDepts) ? allDepts : []
    targetKeys.value = (Array.isArray(employeeDepts) ? employeeDepts : [])
      .map((row: EmployeeDept) => String(row.deptId ?? ''))
      .filter((deptId: string) => deptId.length > 0)
  } catch (error: unknown) {
    logger.error('[AssignEmployeeDepts] 加载失败', undefined, error)
    allOptions.value = []
    targetKeys.value = []
    message.error(
      getErrorMessage(error)
        || t('common.feedback.load.failed', { target: t('entity.employeeheader._self') + t('entity.dept._self') })
    )
  } finally {
    loading.value = false
    optionsLoading.value = false
  }
}

/**
 * 提交 assignEmployeeDepts
 * @returns {Promise<void>}
 */
async function handleSubmit() {
  if (!employeeHeaderId.value) {
    message.error(t('common.validation.not.found', { field: t('entity.employeeheader._self') }))
    return
  }
  try {
    loading.value = true
    await assignEmployeeDepts(employeeHeaderId.value, targetKeys.value)
    message.success(t('common.feedback.assign.success', { target: t('entity.dept._self') }))
    emit('success')
    handleCancel()
  } catch (error: unknown) {
    logger.error('[AssignEmployeeDepts] 分配失败', undefined, error)
    message.error(getErrorMessage(error) || t('common.feedback.assign.failed', { target: t('entity.dept._self') }))
  } finally {
    loading.value = false
  }
}

/** 关闭并重置 */
function handleCancel() {
  visible.value = false
  employeeHeaderId.value = ''
  targetKeys.value = []
  allOptions.value = []
  employeeInfo.value = ''
}
</script>
