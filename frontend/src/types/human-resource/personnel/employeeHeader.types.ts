// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：frontend/src/types/human-resource/personnel
// 文件名称：employeeHeader.types.ts
// 创建时间：2026-08-22
// 创建人：Takt365(Auto Generated)
// 功能描述：human-resource/personnel 模块类型定义（自动生成；类型名去 Takt 前缀与末尾 Dto，如 TaktCompanyDto → Company）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

import type {
  CompanyDtoBase,
  TaktPagedQuery
} from '@/types/common.types';
import type { EmployeeAddressUpdate } from '@/types/human-resource/personnel/employeeAddress.types';

import type { EmployeeEducationUpdate } from '@/types/human-resource/personnel/employeeEducation.types';

import type { EmployeeFamilyUpdate } from '@/types/human-resource/personnel/employeeFamily.types';

import type { EmployeeExperienceUpdate } from '@/types/human-resource/personnel/employeeExperience.types';

import type { EmployeeSkillUpdate } from '@/types/human-resource/personnel/employeeSkill.types';

import type { EmployeeContractUpdate } from '@/types/human-resource/personnel/employeeContract.types';

import type { EmployeeJoinedUpdate } from '@/types/human-resource/personnel/employeeJoined.types';

import type { EmployeeOnboardingUpdate } from '@/types/human-resource/personnel/employeeOnboarding.types';

import type { EmployeeReassignmentUpdate } from '@/types/human-resource/personnel/employeeReassignment.types';

import type { EmployeeResignationUpdate } from '@/types/human-resource/personnel/employeeResignation.types';

import type { EmployeeAttachmentUpdate } from '@/types/human-resource/personnel/employeeAttachment.types';

import type { EmployeeDelegationUpdate } from '@/types/human-resource/personnel/employeeDelegation.types';

/**
 * 员工实体（人事主档，公司级档案非审批单） 仅保留身份与档案基本属性；明细见导航子表： 教育→Education；地址→Address；家庭/紧急联系人→Family； 上岗日期/试用/转正/主部门岗位→Joined；离职→Resignation； 合同→Contract；调动→Reassignment；技能→Skill；履历→Experience； 附件→Attachment；代理→Delegation；入职待办→Onboarding
 * 对应前端 TaktEmployeeHeaderDto
 * 继承 TaktCompanyDtoBase
 * 对应前端 EmployeeHeader
 * @description 对应后端 TaktEmployeeHeaderDto
 */
export interface EmployeeHeader extends CompanyDtoBase {
  /**
   * EmployeeID（适配实体 Id，序列化为 string 以避免 Javascript 精度问题）
   */
  employeeHeaderId: string;

  /**
   * 员工编码（租户+公司内唯一）
   */
  employeeCode: string;

  /**
   * 姓名（2–80 位）
   */
  employeeName: string;

  /**
   * 性别（字典 sys_user_gender；0=未知 1=男 2=女）
   */
  gender: number;

  /**
   * 出生日期（人事档案必填）
   */
  birthDate: string;

  /**
   * 身份证号（人事档案必填）
   */
  idCardCode: string;

  /**
   * 手机号码（人事档案必填）
   */
  mobile: string;

  /**
   * 电子邮箱
   */
  email?: string;

  /**
   * 籍贯（字典 humanresource_personnel_native_place_code；列存 6 位 GB 行政区划代码，人事档案必填；与住址子表无关）
   */
  nativePlace: string;

  /**
   * 民族（字典 humanresource_personnel_ethnic_code；DictValue 1～56）
   */
  ethnicity: number;

  /**
   * 政治面貌（字典 humanresource_personnel_political_affiliation；0～12；人事档案必填）
   */
  politicalAffiliation: number;

  /**
   * 婚姻状况（字典 humanresource_personnel_marital_status；0=未婚 1=已婚 2=离异 3=丧偶；人事档案必填）
   */
  maritalStatus: number;

  /**
   * 员工状态（字典 humanresource_personnel_employee_status；1=试用期 2=正式 3=离职 4=退休）
   */
  employeeStatus: number;

  /**
   * 内置（字典 sys_yes_no；0=否 1=是；种子员工不可删）
   */
  isBuiltIn: number;

  /**
   * 头像URL（展示用；档案附件明细见 EmployeeAttachments）
   */
  avatar?: string;

  /**
   * 员工部门关联（RBAC，表 takt_human_resource_organization_employeedept） （RBAC：TaktEmployeeDept）
   */
  employeeDepts?: EmployeeDept[];

  /**
   * 员工岗位关联（RBAC，表 takt_human_resource_organization_employeepost） （RBAC：TaktEmployeePost）
   */
  employeePosts?: EmployeePost[];

  /**
   * 员工地址（家庭/工作/常住） （子表：TaktEmployeeAddress）
   */
  employeeAddresses?: EmployeeAddress[];

  /**
   * 教育经历（含最高学历 IsHighest） （子表：TaktEmployeeEducation）
   */
  employeeEducations?: EmployeeEducation[];

  /**
   * 家庭成员（含紧急联系人 IsEmergencyContact） （子表：TaktEmployeeFamily）
   */
  employeeFamilies?: EmployeeFamily[];

  /**
   * 外部工作经历 （子表：TaktEmployeeExperience）
   */
  employeeExperiences?: EmployeeExperience[];

  /**
   * 技能与证书 （子表：TaktEmployeeSkill）
   */
  employeeSkills?: EmployeeSkill[];

  /**
   * 劳动合同 （子表：TaktEmployeeContract）
   */
  employeeContracts?: EmployeeContract[];

  /**
   * 入职上岗办理（实际上岗日/试用/转正/部门岗位） （子表：TaktEmployeeJoined）
   */
  employeeJoineds?: EmployeeJoined[];

  /**
   * 入职待办 （子表：TaktEmployeeOnboarding）
   */
  employeeOnboardings?: EmployeeOnboarding[];

  /**
   * 调动记录 （子表：TaktEmployeeReassignment）
   */
  employeeReassignments?: EmployeeReassignment[];

  /**
   * 离职办理 （子表：TaktEmployeeResignation）
   */
  employeeResignations?: EmployeeResignation[];

  /**
   * 档案附件 （子表：TaktEmployeeAttachment）
   */
  employeeAttachments?: EmployeeAttachment[];

  /**
   * 员工代理（被代理人视角；外键 OriginalEmployeeHeaderId） （子表：TaktEmployeeDelegation）
   */
  employeeDelegations?: EmployeeDelegation[];

}

/**
 * EmployeeHeader 分页查询 DTO
 * 继承 TaktPagedQuery
 * 对应前端 EmployeeHeaderQuery
 * @description 对应后端 TaktEmployeeHeaderQueryDto
 */
export interface EmployeeHeaderQuery extends TaktPagedQuery {
  /**
   * 租户编码
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
   */
  plantCode?: string;

  /**
   * 员工编码（租户+公司内唯一）
   */
  employeeCode?: string;

  /**
   * 姓名（2–80 位）
   */
  employeeName?: string;

  /**
   * 性别（字典 sys_user_gender；0=未知 1=男 2=女）
   */
  gender?: number;

  /**
   * 出生日期（人事档案必填）（范围查询-开始）
   */
  birthDateStart?: string;

  /**
   * 出生日期（人事档案必填）（范围查询-结束）
   */
  birthDateEnd?: string;

  /**
   * 身份证号（人事档案必填）
   */
  idCardCode?: string;

  /**
   * 手机号码（人事档案必填）
   */
  mobile?: string;

  /**
   * 电子邮箱
   */
  email?: string;

  /**
   * 籍贯（字典 humanresource_personnel_native_place_code；列存 6 位 GB 行政区划代码，人事档案必填；与住址子表无关）
   */
  nativePlace?: string;

  /**
   * 民族（字典 humanresource_personnel_ethnic_code；DictValue 1～56）
   */
  ethnicity?: number;

  /**
   * 政治面貌（字典 humanresource_personnel_political_affiliation；0～12；人事档案必填）
   */
  politicalAffiliation?: number;

  /**
   * 婚姻状况（字典 humanresource_personnel_marital_status；0=未婚 1=已婚 2=离异 3=丧偶；人事档案必填）
   */
  maritalStatus?: number;

  /**
   * 员工状态（字典 humanresource_personnel_employee_status；1=试用期 2=正式 3=离职 4=退休）
   */
  employeeStatus?: number;

  /**
   * 内置（字典 sys_yes_no；0=否 1=是；种子员工不可删）
   */
  isBuiltIn?: number;

  /**
   * 头像URL（展示用；档案附件明细见 EmployeeAttachments）
   */
  avatar?: string;

  /**
   * 创建时间（范围查询-开始）
   */
  createdAtStart?: string;

  /**
   * 创建时间（范围查询-结束）
   */
  createdAtEnd?: string;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注（模糊查询）
   */
  remark?: string;

}

/**
 * 创建EmployeeHeader DTO
 * 对应前端 EmployeeHeaderCreate
 * @description 对应后端 TaktEmployeeHeaderCreateDto
 */
export interface EmployeeHeaderCreate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode: string;

  /**
   * 员工编码（租户+公司内唯一）
   */
  employeeCode: string;

  /**
   * 姓名（2–80 位）
   */
  employeeName: string;

  /**
   * 性别（字典 sys_user_gender；0=未知 1=男 2=女）
   */
  gender: number;

  /**
   * 出生日期（人事档案必填）
   */
  birthDate: string;

  /**
   * 身份证号（人事档案必填）
   */
  idCardCode: string;

  /**
   * 手机号码（人事档案必填）
   */
  mobile: string;

  /**
   * 电子邮箱
   */
  email?: string;

  /**
   * 籍贯（字典 humanresource_personnel_native_place_code；列存 6 位 GB 行政区划代码，人事档案必填；与住址子表无关）
   */
  nativePlace: string;

  /**
   * 民族（字典 humanresource_personnel_ethnic_code；DictValue 1～56）
   */
  ethnicity: number;

  /**
   * 政治面貌（字典 humanresource_personnel_political_affiliation；0～12；人事档案必填）
   */
  politicalAffiliation: number;

  /**
   * 婚姻状况（字典 humanresource_personnel_marital_status；0=未婚 1=已婚 2=离异 3=丧偶；人事档案必填）
   */
  maritalStatus: number;

  /**
   * 员工状态（字典 humanresource_personnel_employee_status；1=试用期 2=正式 3=离职 4=退休）
   */
  employeeStatus: number;

  /**
   * 内置（字典 sys_yes_no；0=否 1=是；种子员工不可删）
   */
  isBuiltIn: number;

  /**
   * 头像URL（展示用；档案附件明细见 EmployeeAttachments）
   */
  avatar?: string;

  /**
   * 员工部门关联（RBAC 全量覆盖，分配走 ITaktRbacService）
   */
  employeeDeptIds?: string[];

  /**
   * 员工岗位关联（RBAC 全量覆盖，分配走 ITaktRbacService）
   */
  employeePostIds?: string[];

  /**
   * 员工地址（家庭/工作/常住）（子表，级联保存）
   */
  employeeAddresses?: EmployeeAddressCreate[];

  /**
   * 教育经历（含最高学历 IsHighest）（子表，级联保存）
   */
  employeeEducations?: EmployeeEducationCreate[];

  /**
   * 家庭成员（含紧急联系人 IsEmergencyContact）（子表，级联保存）
   */
  employeeFamilies?: EmployeeFamilyCreate[];

  /**
   * 外部工作经历（子表，级联保存）
   */
  employeeExperiences?: EmployeeExperienceCreate[];

  /**
   * 技能与证书（子表，级联保存）
   */
  employeeSkills?: EmployeeSkillCreate[];

  /**
   * 劳动合同（子表，级联保存）
   */
  employeeContracts?: EmployeeContractCreate[];

  /**
   * 入职上岗办理（实际上岗日/试用/转正/部门岗位）（子表，级联保存）
   */
  employeeJoineds?: EmployeeJoinedCreate[];

  /**
   * 入职待办（子表，级联保存）
   */
  employeeOnboardings?: EmployeeOnboardingCreate[];

  /**
   * 调动记录（子表，级联保存）
   */
  employeeReassignments?: EmployeeReassignmentCreate[];

  /**
   * 离职办理（子表，级联保存）
   */
  employeeResignations?: EmployeeResignationCreate[];

  /**
   * 档案附件（子表，级联保存）
   */
  employeeAttachments?: EmployeeAttachmentCreate[];

  /**
   * 员工代理（被代理人视角；外键 OriginalEmployeeHeaderId）（子表，级联保存）
   */
  employeeDelegations?: EmployeeDelegationCreate[];

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}

/**
 * 更新EmployeeHeader DTO
 * 继承 TaktEmployeeHeaderCreateDto，添加 EmployeeHeaderId 字段
 * 对应前端 EmployeeHeaderUpdate
 * @description 对应后端 TaktEmployeeHeaderUpdateDto
 */
export interface EmployeeHeaderUpdate extends EmployeeHeaderCreate {
  /**
   * EmployeeID（标识要更新的实体）
   */
  employeeHeaderId: string;

  /**
   * 员工地址（家庭/工作/常住）（子表，级联保存）
   */
  employeeAddresses?: EmployeeAddressUpdate[];

  /**
   * 教育经历（含最高学历 IsHighest）（子表，级联保存）
   */
  employeeEducations?: EmployeeEducationUpdate[];

  /**
   * 家庭成员（含紧急联系人 IsEmergencyContact）（子表，级联保存）
   */
  employeeFamilies?: EmployeeFamilyUpdate[];

  /**
   * 外部工作经历（子表，级联保存）
   */
  employeeExperiences?: EmployeeExperienceUpdate[];

  /**
   * 技能与证书（子表，级联保存）
   */
  employeeSkills?: EmployeeSkillUpdate[];

  /**
   * 劳动合同（子表，级联保存）
   */
  employeeContracts?: EmployeeContractUpdate[];

  /**
   * 入职上岗办理（实际上岗日/试用/转正/部门岗位）（子表，级联保存）
   */
  employeeJoineds?: EmployeeJoinedUpdate[];

  /**
   * 入职待办（子表，级联保存）
   */
  employeeOnboardings?: EmployeeOnboardingUpdate[];

  /**
   * 调动记录（子表，级联保存）
   */
  employeeReassignments?: EmployeeReassignmentUpdate[];

  /**
   * 离职办理（子表，级联保存）
   */
  employeeResignations?: EmployeeResignationUpdate[];

  /**
   * 档案附件（子表，级联保存）
   */
  employeeAttachments?: EmployeeAttachmentUpdate[];

  /**
   * 员工代理（被代理人视角；外键 OriginalEmployeeHeaderId）（子表，级联保存）
   */
  employeeDelegations?: EmployeeDelegationUpdate[];

}

/**
 * EmployeeHeader 状态更新 DTO
 * 对应前端 EmployeeStatus
 * @description 对应后端 TaktEmployeeHeaderStatusDto
 */
export interface EmployeeStatus {
  /**
   * EmployeeID
   */
  employeeHeaderId: string;

  /**
   * 婚姻状况（字典 humanresource_personnel_marital_status；0=未婚 1=已婚 2=离异 3=丧偶；人事档案必填）
   */
  maritalStatus: number;

}

/**
 * EmployeeHeader 导入模板行 DTO
 * 对应前端 EmployeeHeaderTemplate
 * @description 对应后端 TaktEmployeeHeaderTemplateDto
 */
export interface EmployeeHeaderTemplate {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 员工编码（租户+公司内唯一）
   */
  employeeCode?: string;

  /**
   * 姓名（2–80 位）
   */
  employeeName?: string;

  /**
   * 性别（字典 sys_user_gender；0=未知 1=男 2=女）
   */
  gender?: number;

  /**
   * 出生日期（人事档案必填）
   */
  birthDate?: string;

  /**
   * 身份证号（人事档案必填）
   */
  idCardCode?: string;

  /**
   * 手机号码（人事档案必填）
   */
  mobile?: string;

  /**
   * 电子邮箱
   */
  email?: string;

  /**
   * 籍贯（字典 humanresource_personnel_native_place_code；列存 6 位 GB 行政区划代码，人事档案必填；与住址子表无关）
   */
  nativePlace?: string;

  /**
   * 民族（字典 humanresource_personnel_ethnic_code；DictValue 1～56）
   */
  ethnicity?: number;

  /**
   * 政治面貌（字典 humanresource_personnel_political_affiliation；0～12；人事档案必填）
   */
  politicalAffiliation?: number;

  /**
   * 婚姻状况（字典 humanresource_personnel_marital_status；0=未婚 1=已婚 2=离异 3=丧偶；人事档案必填）
   */
  maritalStatus?: number;

  /**
   * 员工状态（字典 humanresource_personnel_employee_status；1=试用期 2=正式 3=离职 4=退休）
   */
  employeeStatus?: number;

  /**
   * 内置（字典 sys_yes_no；0=否 1=是；种子员工不可删）
   */
  isBuiltIn?: number;

  /**
   * 头像URL（展示用；档案附件明细见 EmployeeAttachments）
   */
  avatar?: string;

  /**
   * 员工部门关联（RBAC 全量覆盖，分配走 ITaktRbacService）
   */
  employeeDeptIds?: string[];

  /**
   * 员工岗位关联（RBAC 全量覆盖，分配走 ITaktRbacService）
   */
  employeePostIds?: string[];

  /**
   * 员工地址（家庭/工作/常住）（子表，级联保存）
   */
  employeeAddresses?: EmployeeAddressCreate[];

  /**
   * 教育经历（含最高学历 IsHighest）（子表，级联保存）
   */
  employeeEducations?: EmployeeEducationCreate[];

  /**
   * 家庭成员（含紧急联系人 IsEmergencyContact）（子表，级联保存）
   */
  employeeFamilies?: EmployeeFamilyCreate[];

  /**
   * 外部工作经历（子表，级联保存）
   */
  employeeExperiences?: EmployeeExperienceCreate[];

  /**
   * 技能与证书（子表，级联保存）
   */
  employeeSkills?: EmployeeSkillCreate[];

  /**
   * 劳动合同（子表，级联保存）
   */
  employeeContracts?: EmployeeContractCreate[];

  /**
   * 入职上岗办理（实际上岗日/试用/转正/部门岗位）（子表，级联保存）
   */
  employeeJoineds?: EmployeeJoinedCreate[];

  /**
   * 入职待办（子表，级联保存）
   */
  employeeOnboardings?: EmployeeOnboardingCreate[];

  /**
   * 调动记录（子表，级联保存）
   */
  employeeReassignments?: EmployeeReassignmentCreate[];

  /**
   * 离职办理（子表，级联保存）
   */
  employeeResignations?: EmployeeResignationCreate[];

  /**
   * 档案附件（子表，级联保存）
   */
  employeeAttachments?: EmployeeAttachmentCreate[];

  /**
   * 员工代理（被代理人视角；外键 OriginalEmployeeHeaderId）（子表，级联保存）
   */
  employeeDelegations?: EmployeeDelegationCreate[];

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}

/**
 * EmployeeHeader 导入 DTO（独立实现，不继承 TemplateDto）
 * 对应前端 EmployeeHeaderImport
 * @description 对应后端 TaktEmployeeHeaderImportDto
 */
export interface EmployeeHeaderImport {
  /**
   * 租户编码（登录上下文注入，对应请求头 X-Tenant-Code）
   */
  tenantCode?: string;

  /**
   * 公司（选项 TaktCompanies/options；DictValue=CompanyCode）
   */
  companyCode?: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode?: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode；空则仓储按公司 RelatedPlant 注入）
   */
  plantCode?: string;

  /**
   * 员工编码（租户+公司内唯一）
   */
  employeeCode?: string;

  /**
   * 姓名（2–80 位）
   */
  employeeName?: string;

  /**
   * 性别（字典 sys_user_gender；0=未知 1=男 2=女）
   */
  gender?: number;

  /**
   * 出生日期（人事档案必填）
   */
  birthDate?: string;

  /**
   * 身份证号（人事档案必填）
   */
  idCardCode?: string;

  /**
   * 手机号码（人事档案必填）
   */
  mobile?: string;

  /**
   * 电子邮箱
   */
  email?: string;

  /**
   * 籍贯（字典 humanresource_personnel_native_place_code；列存 6 位 GB 行政区划代码，人事档案必填；与住址子表无关）
   */
  nativePlace?: string;

  /**
   * 民族（字典 humanresource_personnel_ethnic_code；DictValue 1～56）
   */
  ethnicity?: number;

  /**
   * 政治面貌（字典 humanresource_personnel_political_affiliation；0～12；人事档案必填）
   */
  politicalAffiliation?: number;

  /**
   * 婚姻状况（字典 humanresource_personnel_marital_status；0=未婚 1=已婚 2=离异 3=丧偶；人事档案必填）
   */
  maritalStatus?: number;

  /**
   * 员工状态（字典 humanresource_personnel_employee_status；1=试用期 2=正式 3=离职 4=退休）
   */
  employeeStatus?: number;

  /**
   * 内置（字典 sys_yes_no；0=否 1=是；种子员工不可删）
   */
  isBuiltIn?: number;

  /**
   * 头像URL（展示用；档案附件明细见 EmployeeAttachments）
   */
  avatar?: string;

  /**
   * 员工部门关联（RBAC 全量覆盖，分配走 ITaktRbacService）
   */
  employeeDeptIds?: string[];

  /**
   * 员工岗位关联（RBAC 全量覆盖，分配走 ITaktRbacService）
   */
  employeePostIds?: string[];

  /**
   * 员工地址（家庭/工作/常住）（子表，级联保存）
   */
  employeeAddresses?: EmployeeAddressCreate[];

  /**
   * 教育经历（含最高学历 IsHighest）（子表，级联保存）
   */
  employeeEducations?: EmployeeEducationCreate[];

  /**
   * 家庭成员（含紧急联系人 IsEmergencyContact）（子表，级联保存）
   */
  employeeFamilies?: EmployeeFamilyCreate[];

  /**
   * 外部工作经历（子表，级联保存）
   */
  employeeExperiences?: EmployeeExperienceCreate[];

  /**
   * 技能与证书（子表，级联保存）
   */
  employeeSkills?: EmployeeSkillCreate[];

  /**
   * 劳动合同（子表，级联保存）
   */
  employeeContracts?: EmployeeContractCreate[];

  /**
   * 入职上岗办理（实际上岗日/试用/转正/部门岗位）（子表，级联保存）
   */
  employeeJoineds?: EmployeeJoinedCreate[];

  /**
   * 入职待办（子表，级联保存）
   */
  employeeOnboardings?: EmployeeOnboardingCreate[];

  /**
   * 调动记录（子表，级联保存）
   */
  employeeReassignments?: EmployeeReassignmentCreate[];

  /**
   * 离职办理（子表，级联保存）
   */
  employeeResignations?: EmployeeResignationCreate[];

  /**
   * 档案附件（子表，级联保存）
   */
  employeeAttachments?: EmployeeAttachmentCreate[];

  /**
   * 员工代理（被代理人视角；外键 OriginalEmployeeHeaderId）（子表，级联保存）
   */
  employeeDelegations?: EmployeeDelegationCreate[];

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

}

/**
 * EmployeeHeader 导出 DTO（独立实现，不继承响应 Dto）
 * 对应前端 EmployeeHeaderExport
 * @description 对应后端 TaktEmployeeHeaderExportDto
 */
export interface EmployeeHeaderExport {
  /**
   * EmployeeID
   */
  employeeHeaderId: string;

  /**
   * 公司代码
   */
  companyCode: string;

  /**
   * 工厂代码（选项 TaktPlants/options；DictValue=PlantCode）
   */
  plantCode: string;

  /**
   * 区域文化编码（业务字段；字典 sys_culture_code；BCP47 如 zh-CN、en-US、ja-JP；DictLine 另可用 mul=多种语言内容）
   */
  cultureCode: string;

  /**
   * 员工编码（租户+公司内唯一）
   */
  employeeCode: string;

  /**
   * 姓名（2–80 位）
   */
  employeeName: string;

  /**
   * 性别（字典 sys_user_gender；0=未知 1=男 2=女）
   */
  gender: number;

  /**
   * 出生日期（人事档案必填）
   */
  birthDate: string;

  /**
   * 身份证号（人事档案必填）
   */
  idCardCode: string;

  /**
   * 手机号码（人事档案必填）
   */
  mobile: string;

  /**
   * 电子邮箱
   */
  email?: string;

  /**
   * 籍贯（字典 humanresource_personnel_native_place_code；列存 6 位 GB 行政区划代码，人事档案必填；与住址子表无关）
   */
  nativePlace: string;

  /**
   * 民族（字典 humanresource_personnel_ethnic_code；DictValue 1～56）
   */
  ethnicity: number;

  /**
   * 政治面貌（字典 humanresource_personnel_political_affiliation；0～12；人事档案必填）
   */
  politicalAffiliation: number;

  /**
   * 婚姻状况（字典 humanresource_personnel_marital_status；0=未婚 1=已婚 2=离异 3=丧偶；人事档案必填）
   */
  maritalStatus: number;

  /**
   * 员工状态（字典 humanresource_personnel_employee_status；1=试用期 2=正式 3=离职 4=退休）
   */
  employeeStatus: number;

  /**
   * 内置（字典 sys_yes_no；0=否 1=是；种子员工不可删）
   */
  isBuiltIn: number;

  /**
   * 头像URL（展示用；档案附件明细见 EmployeeAttachments）
   */
  avatar?: string;

  /**
   * 扩展字段JSON
   */
  extField?: string;

  /**
   * 备注
   */
  remark?: string;

  /**
   * 创建时间
   */
  createdAt: string;

}

