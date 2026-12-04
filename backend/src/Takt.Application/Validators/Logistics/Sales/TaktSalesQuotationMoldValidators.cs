// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Sales
// 文件名称：TaktSalesQuotationMoldValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesQuotationMold 关联 DTO FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktSalesQuotationMold 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Sales;

namespace Takt.Application.Validators.Logistics.Sales;

// ========================================
// SalesQuotationMold 关联 DTO 验证器
// ========================================

/// <summary>
/// 关联 SalesQuotationMold DTO 验证器
/// </summary>
public class TaktSalesQuotationMoldDtoValidator : AbstractValidator<TaktSalesQuotationMoldDto>
{
    /// <summary>
    /// 初始化 关联 SalesQuotationMold 校验规则
    /// </summary>
    public TaktSalesQuotationMoldDtoValidator()
    {
        RuleFor(x => x.SalesQuotationHeaderId)
            .GreaterThan(0).WithMessage("销售报价主表 Id无效");
        RuleFor(x => x.SalesQuotationProductId)
            .GreaterThan(0).WithMessage("销售报价成品/半成品行 Id无效");
        RuleFor(x => x.SalesQuotationCode)
            .NotEmpty().WithMessage("销售报价编码不能为空")
            .MaximumLength(20).WithMessage("销售报价编码长度不能超过20个字符");
        RuleFor(x => x.MoldCode)
            .NotEmpty().WithMessage("模具编码不能为空")
            .MaximumLength(40).WithMessage("模具编码长度不能超过40个字符");
    }
}
