<!-- ======================================== -->
<!-- 项目名称：节拍智控·TaktWise -->
<!-- 命名空间：@/views/human-resource/organization/post/components -->
<!-- 文件名称：AssignPostEmployees.vue -->
<!-- 功能描述：分配岗位员工弹窗；对照 AssignRoleCompanies；Transfer + getEmployeeHeaderOptions / getPostEmployeeIds。 -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- 免责声明：此软件使用 MIT License，作者不承担任何使用风险。 -->
<!-- ======================================== -->

<template>
  <TaktModal
    v-model:open="visible"
    :title="t('common.page.button.allocatepostuser')"
    :confirm-loading="loading"
    @ok="handleSubmit"
    @cancel="handleCancel"
  >
    <a-form
      :label-col="{ span: 4 }"
      :wrapper-col="{ span: 20 }"
      layout="horizontal"
    >
      <a-form-item :label="t('entity.post._self')">
        <a-input
          :value="postInfo"
          disabled
        />
      </a-form-item>
      <a-row :gutter="24">
        <a-col :span="24">
          <a-form-item
            :label="t('entity.employeeheader._self')"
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
 * 分配岗位员工：员工 Transfer，提交 assignPostEmployees（employeeHeaderId 列表）。
 */
import { useI18n } from 'vue-i18n'
import { message } from 'ant-design-vue'
import { getPostAssignableEmployeeOptions } from '@/api/human-resource/organization/post.api'
import { getEmployeeHeaderOptions } from '@/api/human-resource/personnel/employeeHeader.api'
import { getPostEmployeeIds, assignPostEmployees } from '@/api/identity/rbac.api'
import type { Post } from '@/types/human-resource/organization/post.types'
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
 * 从岗位行解析主键
 * @param post 岗位
 * @returns {string}
 */
function resolvePostId(post: Post | Record<string, unknown> | null | undefined): string {
  if (post == null) return ''
  const row = post as Record<string, unknown>
  const raw = row.postId ?? row.id ?? row.key
  return raw == null ? '' : String(raw)
}

/** 组件入参 */
interface Props {
  /** 是否显示对话框 */
  open?: boolean
  /** 目标岗位 */
  post?: Post | null
}

const props = withDefaults(defineProps<Props>(), {
  open: false,
  post: null
})

const emit = defineEmits<{
  'update:open': [value: boolean]
  'success': []
}>()

const { t } = useI18n()
const logger = createLogger('AssignPostEmployees')

/** 弹窗显隐 */
const visible = ref(false)
/** 提交 loading */
const loading = ref(false)
/** 选项 loading */
const optionsLoading = ref(false)
/** 已选 employeeHeaderId */
const targetKeys = ref<string[]>([])
/** 全量员工选项 */
const allOptions = ref<TaktSelectOption[]>([])
/** 岗位 id */
const postId = ref('')
/** 岗位只读展示 */
const postInfo = ref('')

/** Transfer 数据源（与 AssignRoleCompanies 同构：key=DictValue） */
const dataSource = computed(() =>
  allOptions.value.map((item) => ({
    key: String(item.dictValue ?? ''),
    title: item.dictLabel ?? '',
    description: String(item.dictValue ?? ''),
  })).filter((row) => row.key.length > 0)
)

watch(() => props.open, (val) => {
  visible.value = val
  if (val && props.post) {
    void loadPostEmployees()
  }
})

watch(visible, (val) => {
  emit('update:open', val)
})

/**
 * 加载员工选项与岗位已绑 employeeHeaderId
 * @returns {Promise<void>}
 */
async function loadPostEmployees() {
  const id = resolvePostId(props.post)
  if (!id) {
    message.error(t('common.validation.not.found', { field: `${t('entity.post._self')} ID` }))
    return
  }
  try {
    loading.value = true
    optionsLoading.value = true
    postId.value = id
    const post = props.post as Post
    postInfo.value = `${post.postName ?? ''}${post.postCode ? `（${post.postCode}）` : ''}`
    let allEmployees: TaktSelectOption[] = []
    try {
      allEmployees = await getPostAssignableEmployeeOptions()
    } catch {
      allEmployees = await getEmployeeHeaderOptions()
    }
    const employeePosts = await getPostEmployeeIds(id)
    allOptions.value = Array.isArray(allEmployees) ? allEmployees : []
    targetKeys.value = (Array.isArray(employeePosts) ? employeePosts : [])
      .map((row: EmployeePost) => String(row.employeeHeaderId ?? ''))
      .filter((employeeId: string) => employeeId.length > 0)
  } catch (error: unknown) {
    logger.error('[AssignPostEmployees] 加载失败', undefined, error)
    allOptions.value = []
    targetKeys.value = []
    message.error(
      getErrorMessage(error)
        || t('common.feedback.load.failed', { target: t('entity.post._self') + t('entity.employeeheader._self') })
    )
  } finally {
    loading.value = false
    optionsLoading.value = false
  }
}

/**
 * 提交 assignPostEmployees
 * @returns {Promise<void>}
 */
async function handleSubmit() {
  if (!postId.value) {
    message.error(t('common.validation.not.found', { field: t('entity.post._self') }))
    return
  }
  try {
    loading.value = true
    await assignPostEmployees(postId.value, targetKeys.value)
    message.success(t('common.feedback.assign.success', { target: t('entity.employeeheader._self') }))
    emit('success')
    handleCancel()
  } catch (error: unknown) {
    logger.error('[AssignPostEmployees] 分配失败', undefined, error)
    message.error(getErrorMessage(error) || t('common.feedback.assign.failed', { target: t('entity.employeeheader._self') }))
  } finally {
    loading.value = false
  }
}

/** 关闭并重置 */
function handleCancel() {
  visible.value = false
  postId.value = ''
  targetKeys.value = []
  allOptions.value = []
  postInfo.value = ''
}
</script>
