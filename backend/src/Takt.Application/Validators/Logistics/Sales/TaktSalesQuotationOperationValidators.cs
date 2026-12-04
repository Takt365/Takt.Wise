// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Sales
// 文件名称：TaktSalesQuotationOperationValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesQuotationOperation 关联 DTO FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktSalesQuotationOperation 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Sales;

namespace Takt.Application.Validators.Logistics.Sales;

// ========================================
// SalesQuotationOperation 关联 DTO 验证器
// ========================================

/// <summary>
/// 关联 SalesQuotationOperation DTO 验证器
/// </summary>
public class TaktSalesQuotationOperationDtoValidator : AbstractValidator<TaktSalesQuotationOperationDto>
{
    /// <summary>
    /// 初始化 关联 SalesQuotationOperation 校验规则
    /// </summary>
    public TaktSalesQuotationOperationDtoValidator()
    {
        RuleFor(x => x.SalesQuotationHeaderId)
            .GreaterThan(0).WithMessage("销售报价主表 Id无效");
        RuleFor(x => x.SalesQuotationProductId)
            .GreaterThan(0).WithMessage("销售报价成品/半成品行 Id无效");
        RuleFor(x => x.SalesQuotationCode)
            .NotEmpty().WithMessage("销售报价编码不能为空")
            .MaximumLength(20).WithMessage("销售报价编码长度不能超过20个字符");
        RuleFor(x => x.RoutingCode)
            .NotEmpty().WithMessage("工艺路线编码不能为空")
            .MaximumLength(30).WithMessage("工艺路线编码长度不能超过30个字符");
        RuleFor(x => x.WorkCenter)
            .NotEmpty().WithMessage("工作中心不能为空")
            .MaximumLength(10).WithMessage("工作中心长度不能超过10个字符");
    }
}
