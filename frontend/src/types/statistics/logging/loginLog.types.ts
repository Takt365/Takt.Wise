// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/statistics/logging
// 文件名称：loginLog.types.ts
// 创建时间：2026-06-12
// 创建人：Takt365(Auto Generated)
// 功能描述：statistics/logging 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';

/**
 * 登录日志实体
 * 对应前端 TaktLoginLogDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 LoginLog
 * @description 对应后端 TaktLoginLogDto
 */
export interface LoginLog extends CompanyDtoBase {
  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string

  /**
   * 用户名（登录账号）
   */
  userName: string;

  /**
   * 登录方式
   */
  loginType?: string;

  /**
   * 浏览器
   */
  browser?: string;

  /**
   * 操作系统（TaktConstants.OperatingSystem）
   */
  os?: string;

  /**
   * 用户代理（User-Agent）
   */
  userAgent?: string;

  /**
   * 登录结果
   */
  loginResult: string;

  /**
   * 登录结果消息
   */
  loginMessage?: string;

  /**
   * 登录IP地址
   */
  loginIp?: string;

  /**
   * 登录地点（IP解析，如：中国-广东省-深圳市）
   */
  loginLocation?: string;

  /**
   * 登出时间
   */
  logoutAt?: string;

  /**
   * 扩展字段JSON
   */
  ExtField?: string;

  /**
   * 备注
   */
  remark?: string;

}

/**
 * 更新LoginLog DTO
 * 继承 TaktLoginLogCreateDto，添加 LoginLogId 字段
 * 对应前端 LoginLogUpdate
 * @description 对应后端 TaktLoginLogUpdateDto
 */
export interface LoginLogUpdate extends LoginLogCreate {
  /**
   * LoginLogID（标识要更新的实体）
   */
  loginLogId: string;

}

/**
 * LoginLog 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 LoginLogExport
 * @description 对应后端 TaktLoginLogExportDto
 */
export interface LoginLogExport {
  /**
   * LoginLogID
   */
  loginLogId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 用户名（登录账号）
   */
  userName: string;

  /**
   * 登录方式
   */
  loginType?: string;

  /**
   * 浏览器
   */
  browser?: string;

  /**
   * 操作系统（TaktConstants.OperatingSystem）
   */
  os?: string;

  /**
   * 用户代理（User-Agent）
   */
  userAgent?: string;

  /**
   * 登录结果
   */
  loginResult: string;

  /**
   * 登录结果消息
   */
  loginMessage?: string;

  /**
   * 登录IP地址
   */
  loginIp?: string;

  /**
   * 登录地点（IP解析，如：中国-广东省-深圳市）
   */
  loginLocation?: string;

  /**
   * 登出时间
   */
  logoutAt?: string;

  /**
   * 扩展字段JSON
   */
  ExtField?: string;

  /**
   * 备注
   */
  remark?: string;

  /**
   * 创建时间
   */
  createdAt: string;

}

/**
 * LoginLogQuery
 * @description 对应后端 TaktLoginLogQueryDto
 */
export interface LoginLogQuery extends TaktPagedQuery {
  /**
   * /// 租户编码 ///
   */
  tenantCode?: string;

  /**
   * /// 公司代码 ///
   */
  companyCode?: string;

  /**
   * /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容） ///
   */
  cultureCode?: string;

  /**
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码） ///
   */
  plantCode?: string;

  /**
   * /// 用户名（登录账号） ///
   */
  userName?: string;

  /**
   * /// 登录方式（TaktConstants.LoginType，如 password=账号密码、refreshtoken=刷新令牌） ///
   */
  loginType?: string;

  /**
   * /// 浏览器（TaktConstants.BrowserType，默认 unknown） ///
   */
  browser?: string;

  /**
   * /// 操作系统（TaktConstants.OperatingSystem，默认 unknown） ///
   */
  os?: string;

  /**
   * /// 用户代理（User-Agent） ///
   */
  userAgent?: string;

  /**
   * /// 登录结果（TaktConstants.LoginResult，如 success=成功、passworderror=密码错误） ///
   */
  loginResult?: string;

  /**
   * /// 登录结果消息 ///
   */
  loginMessage?: string;

  /**
   * /// 登录IP地址 ///
   */
  loginIp?: string;

  /**
   * /// 登录地点（IP解析，如：中国-广东省-深圳市） ///
   */
  loginLocation?: string;

  /**
   * /// 登出时间（未登出时为 null；登出成功时由 CloseOpenLoginSessionAsync 回填，对齐 TaktOnline.DisconnectTime）（范围查询-开始） ///
   */
  logoutAtStart?: string;

  /**
   * /// 登出时间（未登出时为 null；登出成功时由 CloseOpenLoginSessionAsync 回填，对齐 TaktOnline.DisconnectTime）（范围查询-结束） ///
   */
  logoutAtEnd?: string;

  /**
   * /// 创建时间（范围查询-开始） ///
   */
  createdAtStart?: string;

  /**
   * /// 创建时间（范围查询-结束） ///
   */
  createdAtEnd?: string;

  /**
   * /// 扩展字段JSON ///
   */
  extField?: string;

  /**
   * /// 备注（模糊查询） ///
   */
  remark?: string;
}

/**
 * LoginLogCreate
 * @description 对应后端 TaktLoginLogCreateDto
 */
export interface LoginLogCreate {
  /**
   * /// 租户编码（登录上下文注入，对应请求头 X-Tenant-Code） ///
   */
  tenantCode: string;

  /**
   * /// 公司（选项 TaktCompanies/options；DictValue=CompanyCode） ///
   */
  companyCode: string;

  /**
   * /// 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容） ///
   */
  cultureCode: string;

  /**
   * /// 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；公司合并口径可用约定码） ///
   */
  plantCode: string;

  /**
   * /// 用户名（登录账号） ///
   */
  userName: string;

  /**
   * /// 登录方式（TaktConstants.LoginType，如 password=账号密码、refreshtoken=刷新令牌） ///
   */
  loginType: string;

  /**
   * /// 浏览器（TaktConstants.BrowserType，默认 unknown） ///
   */
  browser: string;

  /**
   * /// 操作系统（TaktConstants.OperatingSystem，默认 unknown） ///
   */
  os: string;

  /**
   * /// 用户代理（User-Agent） ///
   */
  userAgent: string;

  /**
   * /// 登录结果（TaktConstants.LoginResult，如 success=成功、passworderror=密码错误） ///
   */
  loginResult: string;

  /**
   * /// 登录结果消息 ///
   */
  loginMessage: string;

  /**
   * /// 登录IP地址 ///
   */
  loginIp: string;

  /**
   * /// 登录地点（IP解析，如：中国-广东省-深圳市） ///
   */
  loginLocation: string;

  /**
   * /// 登出时间（未登出时为 null；登出成功时由 CloseOpenLoginSessionAsync 回填，对齐 TaktOnline.DisconnectTime） ///
   */
  logoutAt?: string;

  /**
   * /// 扩展字段JSON ///
   */
  extField?: string;

  /**
   * /// 备注 ///
   */
  remark?: string;
}
