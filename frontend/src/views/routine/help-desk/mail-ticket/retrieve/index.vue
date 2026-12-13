<!-- ======================================== -->
<!-- 项目名称：节拍智控 · TaktWise (TDF) -->
<!-- 命名空间：@/views/routine/help-desk/mail-ticket/retrieve -->
<!-- 文件名称：index.vue -->
<!-- 功能描述：邮件密码获取公开页（自带 en/zh/ja；主题跟浏览器 prefers-color-scheme；开源字体；宽高按文案） -->
<!-- 版权信息：Copyright (c) 2025 Takt  All rights reserved. -->
<!-- ======================================== -->

<template>
  <!-- 主题仅跟浏览器 prefers-color-scheme：嵌套 ConfigProvider + 本页根节点 CSS 变量（不改全局 :root） -->
  <a-config-provider :theme="pageAntdTheme">
  <div
    ref="pageRootRef"
    class="box-border flex min-h-dvh w-full items-center justify-center bg-page p-4 sm:p-6"
    :data-theme="browserTheme"
    :style="{ fontFamily: pageSansFontFamily, colorScheme: browserTheme }"
  >
    <RetrievePageThemeSync :target="pageRootRef" />
    <!-- 宽高按文案内容撑开；正文按语言用开源字体栈 -->
    <!-- 间距主次：主区块 gap-8；组内次级 gap-3；紧邻辅文 gap-1 -->
    <div
      class="box-border inline-flex w-max max-w-[96vw] flex-col gap-8 rounded-lg border border-border bg-container p-5 shadow-sm sm:p-8"
    >
      <div class="flex flex-wrap items-start justify-between gap-3">
        <!-- 主：页面标题 -->
        <h1 class="w-max max-w-full text-2xl font-bold whitespace-nowrap text-text sm:text-3xl">
          {{ m.title }}
        </h1>
        <a-radio-group v-model:value="pageLocale" class="shrink-0" option-type="button">
          <a-radio-button
            v-for="item in localeSwitchItems"
            :key="item.value"
            :value="item.value"
          >
            <a-tooltip :title="item.label">
              <span
                class="inline-flex items-center justify-center"
                :aria-label="item.label"
              >
                <span
                  v-if="item.flagClass"
                  :class="item.flagClass"
                  class="text-base leading-none"
                  aria-hidden="true"
                />
              </span>
            </a-tooltip>
          </a-radio-button>
        </a-radio-group>
      </div>
      <a-spin :spinning="loading">
        <template v-if="!linkValid">
          <a-result status="warning" :title="m.missingToken" />
        </template>
        <!-- 已取回/已复制后再打开：链接失效，仅展示温馨提示 -->
        <template v-else-if="linkConsumed">
          <a-result status="warning" :title="m.tipOnce" />
        </template>
        <template v-else>
          <div class="flex flex-col gap-8">
            <!-- 次：步骤条（与下方主内容拉开） -->
            <a-steps :current="currentStep" size="small" class="w-max max-w-full text-sm">
              <a-step :title="m.stepEmail" />
              <a-step :title="m.stepPassword" />
            </a-steps>

            <template v-if="currentStep === 0">
              <div class="flex flex-col gap-8">
                <!-- 说明与输入紧邻（gap-2）；操作组内部 gap-3；警告仍在底部主间距 -->
                <div class="flex w-full min-w-[16rem] flex-col gap-2">
                  <p class="w-max max-w-full text-sm leading-relaxed text-text-secondary sm:text-base">
                    {{ m.tip }}
                  </p>
                  <div class="flex w-full flex-col items-stretch gap-3">
                    <div class="flex w-full flex-col gap-1">
                      <a-input
                        v-model:value="inputEmail"
                        class="w-full"
                        size="large"
                        autocomplete="email"
                        :placeholder="m.emailPlaceholder"
                        @press-enter="handleSubmit"
                      >
                        <template #addonBefore>
                          <RiMailLine class="takt-remix-icon text-text-secondary" />
                        </template>
                      </a-input>
                      <div
                        class="box-border flex min-h-10 w-full items-start"
                        aria-live="polite"
                      >
                        <a-alert
                          v-if="errorMessage"
                          class="w-full max-w-full text-sm"
                          type="error"
                          show-icon
                          :message="errorMessage"
                        />
                      </div>
                    </div>
                    <a-button
                      class="!inline-flex !h-12 !w-full !items-center !justify-center !gap-3 text-base [&_.ant-btn-icon]:!m-0"
                      type="primary"
                      size="large"
                      block
                      :loading="loading"
                      @click="handleSubmit"
                    >
                      <template #icon>
                        <RiLockPasswordLine class="takt-remix-icon shrink-0" />
                      </template>
                      {{ m.button }}
                    </a-button>
                  </div>
                </div>
                <a-alert
                  class="w-max max-w-full text-sm"
                  type="warning"
                  show-icon
                  :message="m.tipOnce"
                />
              </div>
            </template>

            <template v-else>
              <div class="flex w-max max-w-full flex-col items-center gap-8 text-center">
                <!-- 成功信息组：标题与邮箱紧邻 -->
                <div class="flex flex-col items-center gap-1">
                  <p class="text-base font-semibold text-text sm:text-lg">
                    {{ m.success }}
                  </p>
                  <p class="text-sm text-text-secondary">
                    {{ resultEmail }}
                  </p>
                </div>
                <!-- 密码主区块：标签与密码次级间距；旁侧复制按钮可再次复制 -->
                <div class="flex flex-col items-center gap-3">
                  <p class="text-xs font-medium tracking-wide text-text-secondary uppercase sm:text-sm">
                    {{ m.passwordLabel }}
                  </p>
                  <a-typography-paragraph
                    class="mb-0! w-max max-w-full break-all text-center text-5xl! font-bold tracking-widest text-[var(--ant-color-success)]! sm:text-6xl!"
                    :style="{ fontFamily: pageMonoFontFamily }"
                    :copyable="passwordCopyable"
                  >
                    {{ resultPassword }}
                  </a-typography-paragraph>
                </div>
                <!-- 自动/手动复制成功提示（强制自动复制后展示） -->
                <a-alert
                  v-if="passwordCopiedHintVisible"
                  class="w-max max-w-full text-left text-sm"
                  type="success"
                  show-icon
                  :message="m.copySuccess"
                  :description="m.saveFileRequired"
                />
                <a-alert
                  class="w-max max-w-full text-left text-sm"
                  type="warning"
                  show-icon
                  :message="m.onceWarning"
                />
              </div>
            </template>
          </div>
        </template>
      </a-spin>
    </div>
  </div>
  </a-config-provider>
</template>

<script setup lang="ts">
/**
 * 邮件密码获取公开页：Steps 两步；文案仅来自 ./locales；
 * 主题：浏览器 prefers-color-scheme → 本页 ConfigProvider 算法 + 根节点 CSS 变量（与项目默认暗色隔离）；
 * 字体：英 Inter、中 Noto Sans SC、日 Noto Sans JP、密码 JetBrains Mono（均为 OFL 开源）
 */
import { useRoute } from 'vue-router'
import { usePreferredDark } from '@vueuse/core'
import { message, theme as antdThemeApi } from 'ant-design-vue'
import type { ThemeConfig } from 'ant-design-vue/es/config-provider/context'
import { RiLockPasswordLine, RiMailLine } from '@remixicon/vue'
import {
  confirmMailTicketCopied,
  retrieveMailTicket,
} from '@/api/routine/help-desk/mailTicketOps.api'
import { useThemeColorStore } from '@/stores/common/useThemeColorStore'
import { TAKT_FONT_MONO, resolveTaktSansFontFamily } from '@/utils/taktFonts'
import { resolveCultureFlagClass } from '@/utils/taktLocaleFlag'
import type { TaktResolvedTheme } from '@/utils/theme'
import RetrievePageThemeSync from './components/RetrievePageThemeSync.vue'
import {
  MAIL_TICKET_RETRIEVE_LOCALES,
  MAIL_TICKET_RETRIEVE_MESSAGES,
  resolveMailTicketRetrieveLocale,
  type MailTicketRetrieveLocale,
} from './locales'

/** 路由 */
const route = useRoute()

/** 主题色（仅主色，明暗跟浏览器） */
const themeColorStore = useThemeColorStore()

/** 本页根节点（CSS 变量挂载点） */
const pageRootRef = ref<HTMLElement | null>(null)

/** 浏览器系统是否偏好暗色 */
const prefersDark = usePreferredDark()

/** 本页实际主题：仅跟浏览器系统，不跟项目默认暗色 */
const browserTheme = computed<TaktResolvedTheme>(() => (prefersDark.value ? 'dark' : 'light'))

/** 本页 Ant Design 主题（嵌套 ConfigProvider；算法跟浏览器，主色沿用品牌色） */
const pageAntdTheme = computed<ThemeConfig>(() => ({
  algorithm:
    browserTheme.value === 'dark' ? antdThemeApi.darkAlgorithm : antdThemeApi.defaultAlgorithm,
  token: {
    colorPrimary: themeColorStore.colorPrimary,
  },
}))

/** 页内语言（默认跟浏览器 languages 偏好，可切换） */
const pageLocale = ref<MailTicketRetrieveLocale>(
  resolveMailTicketRetrieveLocale()
)

/** 当前语文案 */
const m = computed(() => MAIL_TICKET_RETRIEVE_MESSAGES[pageLocale.value])

/** 正文字体：en/zh → Inter + Noto Sans SC；ja → Inter + Noto Sans JP */
const pageSansFontFamily = computed(() => resolveTaktSansFontFamily(pageLocale.value))

/** 密码等宽字体：JetBrains Mono（OFL） */
const pageMonoFontFamily = TAKT_FONT_MONO

/** 语言切换项（flag-icons + 文案） */
const localeSwitchItems = computed(() =>
  MAIL_TICKET_RETRIEVE_LOCALES.map((value) => {
    const label =
      value === 'en-US' ? m.value.langEn : value === 'zh-CN' ? m.value.langZh : m.value.langJa
    return {
      value,
      label,
      flagClass: resolveCultureFlagClass(value),
    }
  })
)

/** loading */
const loading = ref(false)
/** 当前步骤（0=邮箱 1=密码） */
const currentStep = ref(0)
/** 错误文案 */
const errorMessage = ref('')
/** 邮箱输入 */
const inputEmail = ref('')
/** 结果邮箱 */
const resultEmail = ref('')
/** 结果密码 */
const resultPassword = ref('')
/** 已自动/手动复制成功（展示「你已复制成功…」） */
const passwordCopiedHintVisible = ref(false)
/** 链接已复制确认作废（再打开只显示温馨提示） */
const linkConsumed = ref(false)

/**
 * 密码旁复制按钮：可再次复制（与自动复制同一套确认逻辑）
 */
const passwordCopyable = computed(() => ({
  text: resultPassword.value,
  onCopy: () => {
    void handlePasswordCopied()
  },
}))

/**
 * 读取 query
 * @param {string} key 参数名
 * @returns {string}
 */
function readQuery(key: string): string {
  const raw = route.query[key]
  return typeof raw === 'string' ? raw.trim() : Array.isArray(raw) ? String(raw[0] ?? '').trim() : ''
}

/**
 * 本页 session 标记：token 已成功取回（同浏览器再开链接触发失效态）
 * @param {string} token 链接令牌
 * @returns {string}
 */
function usedTokenStorageKey(token: string): string {
  return `takt-mail-ticket-used:${token}`
}

/**
 * 持久化「本 token 已取回」（供同浏览器再次打开识别）
 */
function persistTokenUsed(): void {
  const token = readQuery('token')
  if (!token || typeof sessionStorage === 'undefined') {
    return
  }
  sessionStorage.setItem(usedTokenStorageKey(token), '1')
}

/**
 * 进入失效态：写 session 并展示温馨提示（用于再打开 / 服务端判定已使用）
 */
function enterLinkConsumed(): void {
  persistTokenUsed()
  linkConsumed.value = true
  currentStep.value = 0
  resultPassword.value = ''
  resultEmail.value = ''
  passwordCopiedHintVisible.value = false
}

/**
 * 是否已在本会话取回过该 token
 * @returns {boolean}
 */
function isTokenMarkedUsed(): boolean {
  const token = readQuery('token')
  if (!token || typeof sessionStorage === 'undefined') {
    return false
  }
  return sessionStorage.getItem(usedTokenStorageKey(token)) === '1'
}

/**
 * 服务端错误是否为「已使用/仅展示一次」类提示
 * @param {string} messageText 错误原文
 * @returns {boolean}
 */
function isUsedLinkServerMessage(messageText: string): boolean {
  return (
    messageText.includes('已使用完毕')
    || messageText.includes('already been used')
    || messageText.includes('使用済み')
    || messageText.includes('仅展示一次')
    || messageText.includes('only be displayed once')
    || messageText.includes('一度のみ表示')
  )
}

/**
 * 链接是否带齐 token/tenant/company
 */
const linkValid = computed(
  () => !!(readQuery('token') && readQuery('tenant') && readQuery('company'))
)

/**
 * 同步浏览器标题（仅本页）
 */
function syncDocumentTitle(): void {
  document.title = m.value.title
}

/**
 * 服务端英/中/日三行错误取当前页语言行
 * @param {string} messageText 原文
 * @returns {string}
 */
function pickServerMessageLine(messageText: string): string {
  const lines = messageText.split(/\r?\n/).map((line) => line.trim()).filter((line) => line.length > 0)
  if (lines.length === 0) {
    return m.value.failed
  }
  if (lines.length < 3) {
    return lines[0] ?? m.value.failed
  }
  if (pageLocale.value === 'ja-JP') {
    return lines[2] ?? lines[0]!
  }
  if (pageLocale.value === 'zh-CN') {
    return lines[1] ?? lines[0]!
  }
  return lines[0]!
}

/**
 * 写入系统剪贴板（优先 Clipboard API，失败则 execCommand 兜底）
 * @param {string} text 明文
 * @returns {Promise<boolean>} 是否写入成功
 */
async function writeClipboard(text: string): Promise<boolean> {
  try {
    await navigator.clipboard.writeText(text)
    return true
  } catch {
    try {
      const ta = document.createElement('textarea')
      ta.value = text
      ta.setAttribute('readonly', '')
      ta.style.position = 'fixed'
      ta.style.left = '-9999px'
      document.body.appendChild(ta)
      ta.select()
      const ok = document.execCommand('copy')
      document.body.removeChild(ta)
      return ok
    } catch {
      return false
    }
  }
}

/**
 * 本地文件名：邮箱 @ 前名称 + 时间戳，如 cjh-20261212.txt
 * @param {string} email 邮箱地址
 * @returns {string}
 */
function buildPasswordSaveFileName(email: string): string {
  const localPart = (email.split('@')[0] ?? '').trim()
  // 去掉路径非法字符，避免另存为失败
  const safeName = localPart.replace(/[<>:"/\\|?*\x00-\x1f]/g, '').replace(/\s+/g, '') || 'mail'
  const now = new Date()
  const y = now.getFullYear()
  const mo = String(now.getMonth() + 1).padStart(2, '0')
  const d = String(now.getDate()).padStart(2, '0')
  return `${safeName}-${y}${mo}${d}.txt`
}

/**
 * 下载兜底：浏览器默认下载目录，文件名为当日日期 .txt
 * @param {Blob} blob 文本内容
 * @param {string} fileName 建议文件名
 */
function downloadPasswordBlob(blob: Blob, fileName: string): void {
  const url = URL.createObjectURL(blob)
  const a = document.createElement('a')
  a.href = url
  a.download = fileName
  a.rel = 'noopener'
  document.body.appendChild(a)
  a.click()
  document.body.removeChild(a)
  URL.revokeObjectURL(url)
}

/**
 * 强制将密码回写到本地文本文件：可另存为选路径；取消则反复弹出直至保存成功；不支持则下载
 * @param {string} password 明文密码
 * @returns {Promise<void>}
 */
async function savePasswordToLocalFile(password: string): Promise<void> {
  const fileName = buildPasswordSaveFileName(resultEmail.value || inputEmail.value)
  const blob = new Blob([password], { type: 'text/plain;charset=utf-8' })
  const pickerWindow = window as Window & {
    showSaveFilePicker?: (options?: {
      suggestedName?: string
      types?: Array<{ description?: string; accept: Record<string, string[]> }>
    }) => Promise<{
      createWritable: () => Promise<{
        write: (data: Blob) => Promise<void>
        close: () => Promise<void>
      }>
    }>
  }

  if (typeof pickerWindow.showSaveFilePicker !== 'function') {
    downloadPasswordBlob(blob, fileName)
    message.success(m.value.saveFileSuccess)
    return
  }

  // 强制保存：取消另存为则再次弹出，直至写入成功
  // eslint-disable-next-line no-constant-condition
  while (true) {
    try {
      const handle = await pickerWindow.showSaveFilePicker({
        suggestedName: fileName,
        types: [
          {
            description: 'Text',
            accept: { 'text/plain': ['.txt'] },
          },
        ],
      })
      const writable = await handle.createWritable()
      await writable.write(blob)
      await writable.close()
      message.success(m.value.saveFileSuccess)
      return
    } catch (err: unknown) {
      const name =
        err && typeof err === 'object' && 'name' in err ? String((err as { name: unknown }).name) : ''
      if (name === 'AbortError') {
        message.warning(m.value.saveFileRequired)
        continue
      }
      // 其它错误：回退下载一次即视为完成
      downloadPasswordBlob(blob, fileName)
      message.success(m.value.saveFileSuccess)
      return
    }
  }
}

/**
 * 本地文件保存成功后立即关闭本页（脚本开窗可 close；否则 about:blank 清空，绝不跳回获取流程）
 */
function closePageAfterSaveSuccess(): void {
  persistTokenUsed()
  resultPassword.value = ''
  resultEmail.value = ''
  passwordCopiedHintVisible.value = false
  window.setTimeout(() => {
    window.close()
    window.setTimeout(() => {
      if (window.closed) {
        return
      }
      try {
        window.location.replace('about:blank')
      } catch {
        message.warning(m.value.closeFallback)
        enterLinkConsumed()
      }
    }, 120)
  }, 300)
}

/**
 * 复制密码并上报确认（成功后链接完全失效；可重复点按钮再写剪贴板，确认接口幂等）
 * @returns {Promise<boolean>} 剪贴板是否写入成功
 */
async function copyPasswordAndConfirm(): Promise<boolean> {
  const pwd = resultPassword.value
  if (!pwd) {
    return false
  }
  const copied = await writeClipboard(pwd)
  if (!copied) {
    message.error(m.value.copyFailed)
    return false
  }
  try {
    await confirmMailTicketCopied(
      readQuery('token'),
      readQuery('tenant'),
      readQuery('company')
    )
    persistTokenUsed()
  } catch {
    // 本地已复制；确认失败时历史仍为未成功获取（0），可重试确认
    message.warning(m.value.closeFallback)
  }
  passwordCopiedHintVisible.value = true
  message.success(m.value.copySuccess)
  // 强制另存为本地文件（不可取消）；保存成功后立即关页
  await savePasswordToLocalFile(pwd)
  closePageAfterSaveSuccess()
  return true
}

/**
 * 手动再复制（密码旁按钮）
 */
async function handlePasswordCopied(): Promise<void> {
  await copyPasswordAndConfirm()
}

/**
 * 提交邮箱 → 进入第 2 步 → 强制自动复制并提示
 */
async function handleSubmit(): Promise<void> {
  errorMessage.value = ''
  if (!inputEmail.value.trim()) {
    errorMessage.value = m.value.emailRequired
    return
  }
  loading.value = true
  try {
    const result = await retrieveMailTicket(
      readQuery('token'),
      readQuery('tenant'),
      readQuery('company'),
      inputEmail.value.trim()
    )
    resultEmail.value = result.email
    resultPassword.value = result.password
    passwordCopiedHintVisible.value = false
    currentStep.value = 1
    await nextTick()
    // 显示密码后强制自动复制；失败则提示用旁侧按钮再复制
    await copyPasswordAndConfirm()
  } catch (error: unknown) {
    const err = error as { message?: string }
    const raw = err?.message?.trim() ?? ''
    if (raw && isUsedLinkServerMessage(raw)) {
      enterLinkConsumed()
      errorMessage.value = ''
      return
    }
    errorMessage.value = raw ? pickServerMessageLine(raw) : m.value.failed
  } finally {
    loading.value = false
  }
}

watch(pageLocale, () => {
  syncDocumentTitle()
  errorMessage.value = ''
})

onMounted(() => {
  // 再按浏览器偏好校正一次（避免构建期/预渲染拿到错误默认值）
  pageLocale.value = resolveMailTicketRetrieveLocale()
  syncDocumentTitle()
  if (isTokenMarkedUsed()) {
    linkConsumed.value = true
  }
})

</script>
