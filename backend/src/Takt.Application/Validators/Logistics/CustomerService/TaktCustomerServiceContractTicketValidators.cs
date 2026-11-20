// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.CustomerService
// 文件名称：TaktCustomerServiceContractTicketValidators.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：CustomerServiceContractTicket 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktCustomerServiceContractTicket 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.CustomerService;

namespace Takt.Application.Validators.Logistics.CustomerService;

// ========================================
// 创建CustomerServiceContractTicket 验证器
// ========================================

/// <summary>
/// 创建CustomerServiceContractTicket DTO 验证器
/// </summary>
public class TaktCustomerServiceContractTicketCreateValidator : AbstractValidator<TaktCustomerServiceContractTicketCreateDto>
{
    /// <summary>
    /// 初始化 创建CustomerServiceContractTicket 校验规则
    /// </summary>
    public TaktCustomerServiceContractTicketCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.AssignedEmployeeId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.AssignedEmployeeId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.ServiceTicketCode)
            .NotEmpty().WithMessage("服务工单编码不能为空")
            .MaximumLength(50).WithMessage("服务工单编码长度不能超过50个字符");
        RuleFor(x => x.ClientCode)
            .NotEmpty().WithMessage("客户端编码不能为空")
            .MaximumLength(10).WithMessage("客户端编码长度不能超过10个字符");
        RuleFor(x => x.ClientName1)
            .NotEmpty().WithMessage("客户端名称1不能为空")
            .MaximumLength(140).WithMessage("客户端名称1长度不能超过140个字符");
        RuleFor(x => x.CustomerServiceContractRequestId)
            .GreaterThanOrEqualTo(0).WithMessage("关联服务请求ID不能为负数");
        RuleFor(x => x.CustomerServiceContractOrderId)
            .GreaterThanOrEqualTo(0).WithMessage("关联服务订单ID不能为负数");
        RuleFor(x => x.CustomerServiceContractHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("服务合同主表 ID不能为负数");
        RuleFor(x => x.ServiceContractCode)
            .NotEmpty().WithMessage("服务合同编码不能为空")
            .MaximumLength(50).WithMessage("服务合同编码长度不能超过50个字符");
        RuleFor(x => x.TicketSubject)
            .NotEmpty().WithMessage("工单主题不能为空")
            .MaximumLength(200).WithMessage("工单主题长度不能超过200个字符");
        RuleFor(x => x.AssignedEmployeeId)
            .GreaterThanOrEqualTo(0).WithMessage("指派服务人员工ID不能为负数");
        RuleFor(x => x.AcceptedByEmployeeId)
            .GreaterThanOrEqualTo(0).WithMessage("验收人不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新CustomerServiceContractTicket 验证器
// ========================================

/// <summary>
/// 更新CustomerServiceContractTicket DTO 验证器
/// </summary>
public class TaktCustomerServiceContractTicketUpdateValidator : AbstractValidator<TaktCustomerServiceContractTicketUpdateDto>
{
    /// <summary>
    /// 初始化 更新CustomerServiceContractTicket 校验规则
    /// </summary>
    public TaktCustomerServiceContractTicketUpdateValidator()
    {
        RuleFor(x => x.CustomerServiceContractTicketId)
            .GreaterThan(0).WithMessage("CustomerServiceContractTicketID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.AssignedEmployeeId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.AssignedEmployeeId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.ServiceTicketCode)
            .NotEmpty().WithMessage("服务工单编码不能为空")
            .MaximumLength(50).WithMessage("服务工单编码长度不能超过50个字符");
        RuleFor(x => x.ClientCode)
            .NotEmpty().WithMessage("客户端编码不能为空")
            .MaximumLength(10).WithMessage("客户端编码长度不能超过10个字符");
        RuleFor(x => x.ClientName1)
            .NotEmpty().WithMessage("客户端名称1不能为空")
            .MaximumLength(140).WithMessage("客户端名称1长度不能超过140个字符");
        RuleFor(x => x.CustomerServiceContractRequestId)
            .GreaterThanOrEqualTo(0).WithMessage("关联服务请求ID不能为负数");
        RuleFor(x => x.CustomerServiceContractOrderId)
            .GreaterThanOrEqualTo(0).WithMessage("关联服务订单ID不能为负数");
        RuleFor(x => x.CustomerServiceContractHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("服务合同主表 ID不能为负数");
        RuleFor(x => x.ServiceContractCode)
            .NotEmpty().WithMessage("服务合同编码不能为空")
            .MaximumLength(50).WithMessage("服务合同编码长度不能超过50个字符");
        RuleFor(x => x.TicketSubject)
            .NotEmpty().WithMessage("工单主题不能为空")
            .MaximumLength(200).WithMessage("工单主题长度不能超过200个字符");
        RuleFor(x => x.AssignedEmployeeId)
            .GreaterThanOrEqualTo(0).WithMessage("指派服务人员工ID不能为负数");
        RuleFor(x => x.AcceptedByEmployeeId)
            .GreaterThanOrEqualTo(0).WithMessage("验收人不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入CustomerServiceContractTicket 验证器
// ========================================

/// <summary>
/// 导入CustomerServiceContractTicket DTO 验证器
/// </summary>
public class TaktCustomerServiceContractTicketImportValidator : AbstractValidator<TaktCustomerServiceContractTicketImportDto>
{
    /// <summary>
    /// 初始化 导入CustomerServiceContractTicket 校验规则
    /// </summary>
    public TaktCustomerServiceContractTicketImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.ServiceTicketCode)
            .NotEmpty().WithMessage("服务工单编码不能为空")
            .MaximumLength(50).WithMessage("服务工单编码长度不能超过50个字符");
        RuleFor(x => x.ClientCode)
            .NotEmpty().WithMessage("客户端编码不能为空")
            .MaximumLength(10).WithMessage("客户端编码长度不能超过10个字符");
        RuleFor(x => x.ClientName1)
            .NotEmpty().WithMessage("客户端名称1不能为空")
            .MaximumLength(140).WithMessage("客户端名称1长度不能超过140个字符");
        RuleFor(x => x.CustomerServiceContractRequestId)
            .GreaterThanOrEqualTo(0).WithMessage("关联服务请求ID不能为负数");
        RuleFor(x => x.CustomerServiceContractOrderId)
            .GreaterThanOrEqualTo(0).WithMessage("关联服务订单ID不能为负数");
        RuleFor(x => x.CustomerServiceContractHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("服务合同主表 ID不能为负数");
        RuleFor(x => x.ServiceContractCode)
            .NotEmpty().WithMessage("服务合同编码不能为空")
            .MaximumLength(50).WithMessage("服务合同编码长度不能超过50个字符");
        RuleFor(x => x.TicketSubject)
            .NotEmpty().WithMessage("工单主题不能为空")
            .MaximumLength(200).WithMessage("工单主题长度不能超过200个字符");
        RuleFor(x => x.AssignedEmployeeId)
            .GreaterThanOrEqualTo(0).WithMessage("指派服务人员工ID不能为负数");
        RuleFor(x => x.AcceptedByEmployeeId)
            .GreaterThanOrEqualTo(0).WithMessage("验收人不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
