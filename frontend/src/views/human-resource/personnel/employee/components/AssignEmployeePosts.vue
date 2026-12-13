<!-- ======================================== -->
<!-- 项目名称：节拍智控·TaktWise -->
<!-- 命名空间：@/views/human-resource/personnel/employee/components -->
<!-- 文件名称：AssignEmployeePosts.vue -->
<!-- 功能描述：分配员工岗位弹窗；对照 AssignEmployeeDepts；getPostOptions(valueField=id) / getEmployeePostIds。 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <TaktModal
    v-model:open="visible"
    :title="t('common.page.button.allocateemployeepost')"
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
            :label="t('entity.post._self')"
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
 * 分配员工岗位：岗位 Transfer（key=岗位 Id），提交 assignEmployeePosts。
 */
import { useI18n } from 'vue-i18n'
import { message } from 'ant-design-vue'
import { getPostOptions } from '@/api/human-resource/organization/post.api'
import { getEmployeeAssignablePostOptions } from '@/api/human-resource/personnel/employeeHeader.api'
import { getEmployeePostIds, assignEmployeePosts } from '@/api/identity/rbac.api'
import type { EmployeeHeader } from '@/types/human-resource/personnel/employeeHeader.types'
import type { EmployeePost } from '@/types/human-resource/organization/employeePost.types'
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
const logger = createLogger('AssignEmployeePosts')

/** 弹窗显隐 */
const visible = ref(false)
/** 提交 loading */
const loading = ref(false)
/** 选项 loading */
const optionsLoading = ref(false)
/** 已选 postId */
const targetKeys = ref<string[]>([])
/** 全量岗位选项 */
const allOptions = ref<TaktSelectOption[]>([])
/** 员工 id */
const employeeHeaderId = ref('')
/** 员工只读展示 */
const employeeInfo = ref('')

/** Transfer 数据源（valueField=id 时 DictValue=岗位 Id） */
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
    void loadEmployeePosts()
  }
})

watch(visible, (val) => {
  emit('update:open', val)
})

/**
 * 加载岗位选项与员工已绑 postId
 * @returns {Promise<void>}
 */
async function loadEmployeePosts() {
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
    let allPosts: TaktSelectOption[] = []
    try {
      allPosts = await getEmployeeAssignablePostOptions()
    } catch {
      allPosts = await getPostOptions(undefined, undefined, 'id')
    }
    const employeePosts = await getEmployeePostIds(id)
    allOptions.value = Array.isArray(allPosts) ? allPosts : []
    targetKeys.value = (Array.isArray(employeePosts) ? employeePosts : [])
      .map((row: EmployeePost) => String(row.postId ?? ''))
      .filter((postId: string) => postId.length > 0)
  } catch (error: unknown) {
    logger.error('[AssignEmployeePosts] 加载失败', undefined, error)
    allOptions.value = []
    targetKeys.value = []
    message.error(
      getErrorMessage(error)
        || t('common.feedback.load.failed', { target: t('entity.employeeheader._self') + t('entity.post._self') })
    )
  } finally {
    loading.value = false
    optionsLoading.value = false
  }
}

/**
 * 提交 assignEmployeePosts
 * @returns {Promise<void>}
 */
async function handleSubmit() {
  if (!employeeHeaderId.value) {
    message.error(t('common.validation.not.found', { field: t('entity.employeeheader._self') }))
    return
  }
  try {
    loading.value = true
    await assignEmployeePosts(employeeHeaderId.value, targetKeys.value)
    message.success(t('common.feedback.assign.success', { target: t('entity.post._self') }))
    emit('success')
    handleCancel()
  } catch (error: unknown) {
    logger.error('[AssignEmployeePosts] 分配失败', undefined, error)
    message.error(getErrorMessage(error) || t('common.feedback.assign.failed', { target: t('entity.post._self') }))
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
