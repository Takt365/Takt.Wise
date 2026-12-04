// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/stores/identity
// 文件名称：useUserStore.ts
// 创建时间：2026-05-22
// 创建人：Takt365(Cursor AI)
// 功能描述：用户状态管理（OAuth2 Bearer Token + RBAC 权限）
//
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import { getCurrentUser, getLoginPreviewLocale } from '@/api/identity/auth.api';
import type { UserInfoResponse, LoginPreviewLocale } from '@/types/identity/login.types';
import { useTenantStore } from '@/stores/identity/useTenantStore';
import type { MenuTree } from '@/types/identity/menu.types';
import { hasPermissionCode } from '@/utils/permission';
import { normalizeUserInfoProfile } from '@/utils/taktUserProfileNormalize';
import { useLocaleStore } from '@/stores/foundation/useLocaleStore';
import { useSettingStore } from '@/stores/common/useSettingStore';
import type { HolidayTheme } from '@/types/human-resource/attendance/holiday.types';
import {
  TAKT_ACCESS_TOKEN_STORAGE_KEY,
  TAKT_REFRESH_TOKEN_STORAGE_KEY,
  TAKT_TOKEN_EXPIRES_STORAGE_KEY,
} from '@/utils/common';

/** 资料加载单飞 Promise */
let profileLoadPromise: Promise<void> | null = null;

/** 登录预览（假日主题/默认语言）请求序号，丢弃过期响应 */
let loginPreviewSyncSeq = 0;

/**
 * 按需加载假日主题 API（避免 main 入口静态拉取 attendance/holiday 模块树）
 * @param tenantCode 租户编码
 * @param companyCode 公司编码
 * @param cultureCode 区域文化（界面语言；假日按语言区分）
 * @returns {Promise<HolidayTheme>} 假日主题 DTO
 */
async function fetchHolidayThemeAsync(
  tenantCode: string,
  companyCode: string,
  cultureCode?: string,
): Promise<HolidayTheme> {
  const { getHolidayTheme } = await import('@/api/human-resource/attendance/holiday.api');
  return getHolidayTheme(tenantCode, companyCode, cultureCode);
}

/**
 * 构建登录预览上下文键（租户 + 用户名）
 * @param tenantCode 租户编码
 * @param userName 用户名
 */
function buildLoginPreviewKey(tenantCode: string, userName: string): string {
  return `${tenantCode.trim()}|${userName.trim()}`;
}

/**
 * 登录预览上下文是否仍有效（防竞态覆盖）
 * @param seq 请求序号
 * @param tenantCode 租户编码
 * @param userName 用户名
 * @param previewKey 预览上下文键
 */
function isPreviewContextValid(
  seq: number,
  tenantCode: string,
  userName: string,
  previewKey: string,
): boolean {
  if (seq !== loginPreviewSyncSeq) {
    return false;
  }

  const tenantStore = useTenantStore();
  if (tenantStore.tenantCode.trim() !== tenantCode.trim()) {
    return false;
  }

  return buildLoginPreviewKey(tenantCode, userName) === previewKey;
}

/**
 * 用户状态管理
 */
export const useUserStore = defineStore('user', () => {
  const token = ref<string>(localStorage.getItem(TAKT_ACCESS_TOKEN_STORAGE_KEY) || '');
  const refreshToken = ref<string>(localStorage.getItem(TAKT_REFRESH_TOKEN_STORAGE_KEY) || '');
  const tokenExpiresAt = ref<number>(Number(localStorage.getItem(TAKT_TOKEN_EXPIRES_STORAGE_KEY) || 0));
  const userId = ref<string>('');
  const userName = ref<string>('');
  /** 当前登录用户类型（来自 GET /me，字典 sys_user_type） */
  const userType = ref<number>(0);
  const permissions = ref<string[]>([]);
  const roles = ref<string[]>([]);
  const routePaths = ref<string[]>([]);
  const menus = ref<MenuTree[]>([]);
  const profileLoaded = ref(false);
  /** 当前登录用户完整资料（GET /me，供头像、工作流等读取） */
  const userInfo = ref<UserInfoResponse | null>(null);
  /** 当前会话假日信息（公开 API 或登录后同步，供工作台问候与主题色） */
  const holidayFromToken = ref<HolidayTheme | null>(null);
  /** 登录预览解析出的默认公司（语言切换时按该公司+当前语言重拉假日） */
  const loginPreviewCompanyCode = ref('');

  const isLoggedIn = computed(() => !!token.value);

  const hasPermission = computed(() => {
    return (permission: string) => hasPermissionCode(permissions.value, permission);
  });

  /**
   * 写入 OAuth 令牌（Authorization Code + PKCE）
   */
  function setOAuthTokens(data: {
    accessToken: string;
    refreshToken?: string;
    expiresIn: number;
  }) {
    token.value = data.accessToken;
    localStorage.setItem(TAKT_ACCESS_TOKEN_STORAGE_KEY, data.accessToken);

    if (data.refreshToken) {
      refreshToken.value = data.refreshToken;
      localStorage.setItem(TAKT_REFRESH_TOKEN_STORAGE_KEY, data.refreshToken);
    }

    const expiresAt = Date.now() + data.expiresIn * 1000;
    tokenExpiresAt.value = expiresAt;
    localStorage.setItem(TAKT_TOKEN_EXPIRES_STORAGE_KEY, String(expiresAt));
  }

  /**
   * 写入用户资料（权限、菜单、路由）
   */
  function setUserProfile(profile: UserInfoResponse) {
    const normalized = normalizeUserInfoProfile(profile);
    userId.value = String(normalized.userId);
    userName.value = normalized.userName;
    userType.value = normalized.userType ?? 0;
    permissions.value = normalized.permissions ?? [];
    roles.value = normalized.roles ?? [];
    routePaths.value = normalized.routePaths ?? [];
    menus.value = normalized.menus ?? [];
    userInfo.value = normalized;
    profileLoaded.value = true;
  }

  /**
   * 从服务端加载当前用户资料（路由守卫 / 登录回调使用）
   * @param force 是否强制刷新
   */
  async function loadUserProfile(force = false): Promise<void> {
    if (!token.value) {
      return;
    }

    if (profileLoadPromise) {
      await profileLoadPromise;
      if (!force || profileLoaded.value) {
        return;
      }
    }

    if (profileLoaded.value && !force) {
      return;
    }

    profileLoadPromise = (async () => {
      const profile = normalizeUserInfoProfile(await getCurrentUser());
      setUserProfile(profile);
      const tenantStore = useTenantStore();
      tenantStore.syncFromUserProfile(profile);
      tenantStore.clearOAuthTenantCode();
      await tenantStore.refreshBusinessContextAsync().catch(() => undefined);
      await loadHolidayThemeForCurrentSession().catch(() => undefined);
      await useLocaleStore().loadCultureOptionsAsync({ force: true }).catch(() => undefined);
      const userCulture = profile.defaultCulture?.trim() || profile.companyDefaultCulture?.trim();
      if (userCulture) {
        useLocaleStore().applyUserProfileLocale(userCulture);
      }
      // hydrate 回调在 setting.hydrating 期间同步应用语言，避免 store 互引与偏好回写
      await useSettingStore()
        .hydrateFromServer((locale) => {
          useLocaleStore().setLocale(locale);
        })
        .catch(() => undefined);
    })();

    try {
      await profileLoadPromise;
    } finally {
      profileLoadPromise = null;
    }
  }

  function logout() {
    profileLoadPromise = null;
    loginPreviewSyncSeq += 1;
    token.value = '';
    refreshToken.value = '';
    tokenExpiresAt.value = 0;
    userId.value = '';
    userName.value = '';
    userType.value = 0;
    permissions.value = [];
    roles.value = [];
    routePaths.value = [];
    menus.value = [];
    userInfo.value = null;
    profileLoaded.value = false;
    holidayFromToken.value = null;
    loginPreviewCompanyCode.value = '';
    localStorage.removeItem(TAKT_ACCESS_TOKEN_STORAGE_KEY);
    localStorage.removeItem(TAKT_REFRESH_TOKEN_STORAGE_KEY);
    localStorage.removeItem(TAKT_TOKEN_EXPIRES_STORAGE_KEY);
    useTenantStore().resetCompanySelection();
  }

  function updatePermissions(next: string[]) {
    permissions.value = next;
  }

  /**
   * 使已缓存的用户资料失效（租户切换等需重新拉取 /me）
   */
  function invalidateUserProfile(): void {
    profileLoaded.value = false;
  }

  /**
   * 写入假日 DTO（有假日主题则主色走假日；无则回落 AppSetting 自定义主题）
   * @param holidayDto 假日主题 DTO；无匹配记录时可为空对象或 null
   */
  function applyHolidayThemeSideEffects(holidayDto: HolidayTheme | null): void {
    holidayFromToken.value = holidayDto;
  }

  /**
   * 登录页预览：租户已校验后，按「租户+用户名」解析默认公司与用户 CultureCode；
   * 先落定界面语言，再按「租户+公司+当前语言」拉当日假日——有假日走假日主题，无则自定义主题。
   * @param tenantCode 已校验的租户编码
   * @param userName 登录用户名
   * @param previewKey 预览上下文键（租户+用户名）
   * @returns {Promise<LoginPreviewLocale | null>} 预览解析结果；上下文失效时返回 null
   */
  async function syncLoginPreviewAsync(
    tenantCode: string,
    userName: string,
    previewKey?: string,
  ): Promise<LoginPreviewLocale | null> {
    const trimmedTenant = tenantCode.trim();
    const trimmedUser = userName.trim();
    if (!trimmedTenant || !trimmedUser) {
      return null;
    }

    const expectedKey = previewKey ?? buildLoginPreviewKey(trimmedTenant, trimmedUser);
    const seq = ++loginPreviewSyncSeq;
    const localeStore = useLocaleStore();

    const localeDto = await getLoginPreviewLocale(trimmedTenant, trimmedUser);
    if (!isPreviewContextValid(seq, trimmedTenant, trimmedUser, expectedKey)) {
      return null;
    }

    const companyCode = localeDto.companyCode?.trim() ?? '';
    loginPreviewCompanyCode.value = companyCode;

    if (!localeDto.cultureCode?.trim() && !companyCode) {
      holidayFromToken.value = null;
      return localeDto;
    }

    // 先落定语言（用户手动切换过则不会被覆盖），假日必须按最终界面语言区分
    const cultureFromPreview = localeDto.cultureCode?.trim();
    if (cultureFromPreview) {
      localeStore.applyLoginUserLocale(cultureFromPreview, {
        tenantCode: trimmedTenant,
        userName: trimmedUser,
        companyCode,
        previewKey: expectedKey,
      });
    }

    if (!companyCode) {
      holidayFromToken.value = null;
      return localeDto;
    }

    const cultureCode = localeStore.currentLocale?.trim() || cultureFromPreview || '';
    try {
      const holidayDto = await fetchHolidayThemeAsync(trimmedTenant, companyCode, cultureCode);
      if (!isPreviewContextValid(seq, trimmedTenant, trimmedUser, expectedKey)) {
        return null;
      }
      applyHolidayThemeSideEffects(holidayDto);
    } catch {
      if (!isPreviewContextValid(seq, trimmedTenant, trimmedUser, expectedKey)) {
        return null;
      }
      holidayFromToken.value = null;
    }

    return localeDto;
  }

  /**
   * 按租户、公司与语言加载当日假日主题（登录页语言切换 / 已登录会话）
   * @param tenantCode 租户编码
   * @param companyCode 公司编码
   * @param cultureCode 区域文化；省略则用当前界面语言
   * @returns {Promise<void>}
   */
  async function loadHolidayThemeByCompany(
    tenantCode: string,
    companyCode: string,
    cultureCode?: string,
  ): Promise<void> {
    const trimmedTenant = tenantCode.trim();
    const trimmedCompany = companyCode.trim();
    if (!trimmedTenant || !trimmedCompany) {
      holidayFromToken.value = null;
      return;
    }

    const culture = (cultureCode ?? useLocaleStore().currentLocale ?? '').trim();
    try {
      const holidayDto = await fetchHolidayThemeAsync(trimmedTenant, trimmedCompany, culture);
      applyHolidayThemeSideEffects(holidayDto);
    } catch {
      holidayFromToken.value = null;
    }
  }

  /**
   * 按当前会话租户、公司与界面语言拉取当日假日（登录后 / 切换公司后）
   * @returns {Promise<void>}
   */
  async function loadHolidayThemeForCurrentSession(): Promise<void> {
    const tenantStore = useTenantStore();
    await loadHolidayThemeByCompany(
      tenantStore.tenantCode,
      tenantStore.companyCode,
      useLocaleStore().currentLocale,
    );
  }

  /**
   * 登录页语言切换后：按预览公司 + 新语言重拉假日（有假日主题锁定配置，无则自定义）
   * @param cultureCode 新选中的区域文化
   * @returns {Promise<void>}
   */
  async function reloadLoginHolidayThemeAsync(cultureCode: string): Promise<void> {
    const tenantStore = useTenantStore();
    const tenantCode = tenantStore.tenantCode.trim();
    const companyCode = loginPreviewCompanyCode.value.trim() || tenantStore.companyCode.trim();
    const culture = cultureCode.trim();
    if (!tenantCode || !companyCode || !culture) {
      holidayFromToken.value = null;
      return;
    }
    await loadHolidayThemeByCompany(tenantCode, companyCode, culture);
  }

  /** 作废进行中的登录预览请求（租户或用户名变更时调用） */
  function invalidateLoginPreview(): void {
    loginPreviewSyncSeq += 1;
    holidayFromToken.value = null;
    loginPreviewCompanyCode.value = '';
  }

  return {
    token,
    refreshToken,
    tokenExpiresAt,
    userId,
    userName,
    userType,
    permissions,
    roles,
    routePaths,
    menus,
    profileLoaded,
    userInfo,
    holidayFromToken,
    loginPreviewCompanyCode,
    isLoggedIn,
    hasPermission,
    setOAuthTokens,
    setUserProfile,
    loadUserProfile,
    logout,
    updatePermissions,
    invalidateUserProfile,
    syncLoginPreviewAsync,
    loadHolidayThemeByCompany,
    loadHolidayThemeForCurrentSession,
    reloadLoginHolidayThemeAsync,
    invalidateLoginPreview,
  };
});
