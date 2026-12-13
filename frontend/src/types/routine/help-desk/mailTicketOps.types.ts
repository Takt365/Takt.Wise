// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/routine/help-desk
// 文件名称：mailTicketOps.types.ts
// 创建时间：2026-12-12
// 创建人：Takt365(Cursor AI)
// 功能描述：邮件工单扩展能力类型（手工维护；generate-from-backend 勿覆盖）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

/**
 * 邮件密码复杂度策略（与后端 PasswordPolicy 一致）
 * @description 对应后端 TaktMailTicketPolicyDto
 */
export interface MailTicketPolicy {
  /** 最小密码长度 */
  minLength: number;
  /** 最大密码长度 */
  maxLength: number;
  /** 是否要求包含数字 */
  requireDigit: boolean;
  /** 是否要求包含小写字母 */
  requireLowercase: boolean;
  /** 是否要求包含大写字母 */
  requireUppercase: boolean;
  /** 是否要求包含特殊字符（非字母数字） */
  requireSpecialCharacter: boolean;
  /** 特殊字符最多个数（0 表示不限制） */
  maxSpecialCharacters: number;
  /** 是否禁止连续 3 位及以上的字母/数字顺序或倒序序列 */
  forbidSequentialCharacters: boolean;
  /** 最多重复字符数（同一字符连续出现上限；0 表示不限制） */
  maxRepeatedCharacters: number;
  /** 最少相异字符数（0 表示不限制） */
  minDistinctCharacters: number;
  /** 最少字母字符数（0 表示不限制） */
  minLetterCharacters: number;
  /** 最少数字字符数（0 表示不限制） */
  minDigitCharacters: number;
  /** 不允许使用的字符（空表示不限制） */
  forbiddenCharacters: string;
  /** 必需的字符（空表示不限制） */
  requiredCharacters: string;
  /** 限制为字符（密码只能由这些字符组成；空表示不限制） */
  allowedCharacters: string;
  /** 以字符开头（空表示不限制） */
  mustStartWith: string;
  /** 四类字符至少包含几类（0 表示不限制） */
  minCategoryCount: number;
  /** 是否禁用用户名（邮箱账号部分） */
  forbidUserName: boolean;
  /** 是否禁用用户标识（完整邮箱地址） */
  forbidUserId: boolean;
  /** 是否在字典中禁用 */
  forbidInDictionary: boolean;
}

/**
 * 密码强度检查结果
 * @description 对应后端 TaktMailTicketCheckResultDto
 */
export interface MailTicketCheckResult {
  /** 违反的规则码列表（空表示满足全部规则） */
  violations: string[];
}

/**
 * 按密码规则生成的密码结果
 * @description 对应后端 TaktMailTicketGenerateResultDto
 */
export interface MailTicketGenerateResult {
  /** 生成的明文密码（仅本次返回，不落库） */
  password: string;
}

/**
 * 重置全部邮件密码结果
 * @description 对应后端 TaktMailTicketResetResultDto
 */
export interface MailTicketResetResult {
  /** 本次处理的邮件账号总数 */
  totalCount: number;
  /** 密码已更新并成功发送邮件的数量 */
  successCount: number;
  /** 失败数量（邮件发送失败的账号密码不变更） */
  failCount: number;
  /** 失败明细（邮箱地址 + 原因） */
  errors: string[];
  /** 重置清单 Excel 文件名（含时间戳；无账号可处理时为空） */
  fileName: string;
  /** 重置清单 Excel 内容（Base64；含新密码，仅管理员可得） */
  fileContent: string;
}

/**
 * 凭一次性链接获取邮件密码结果
 * @description 对应后端 TaktMailTicketRetrieveResultDto
 */
export interface MailTicketRetrieveResult {
  /** 邮箱地址 */
  email: string;
  /** 新密码明文（仅本次返回，链接随即失效） */
  password: string;
}
