// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Sales
// 文件名称：TaktSalesQuotationComponentValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesQuotationComponent 关联 DTO FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktSalesQuotationComponent 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Sales;

namespace Takt.Application.Validators.Logistics.Sales;

// ========================================
// SalesQuotationComponent 关联 DTO 验证器
// ========================================

/// <summary>
/// 关联 SalesQuotationComponent DTO 验证器
/// </summary>
public class TaktSalesQuotationComponentDtoValidator : AbstractValidator<TaktSalesQuotationComponentDto>
{
    /// <summary>
    /// 初始化 关联 SalesQuotationComponent 校验规则
    /// </summary>
    public TaktSalesQuotationComponentDtoValidator()
    {
        RuleFor(x => x.SalesQuotationHeaderId)
            .GreaterThan(0).WithMessage("销售报价主表 Id无效");
        RuleFor(x => x.SalesQuotationProductId)
            .GreaterThan(0).WithMessage("销售报价成品/半成品行 Id无效");
        RuleFor(x => x.SalesQuotationCode)
            .NotEmpty().WithMessage("销售报价编码不能为空")
            .MaximumLength(20).WithMessage("销售报价编码长度不能超过20个字符");
        RuleFor(x => x.BomLevel)
            .NotEmpty().WithMessage("层级不能为空")
            .MaximumLength(20).WithMessage("层级长度不能超过20个字符");
        RuleFor(x => x.BomItemCode)
            .NotEmpty().WithMessage("BOM 项目号不能为空")
            .MaximumLength(4).WithMessage("BOM 项目号长度不能超过4个字符");
        RuleFor(x => x.ComponentCode)
            .NotEmpty().WithMessage("组件编码不能为空")
            .MaximumLength(20).WithMessage("组件编码长度不能超过20个字符");
        RuleFor(x => x.PurchaseType)
            .NotEmpty().WithMessage("采购类型不能为空")
            .MaximumLength(1).WithMessage("采购类型长度不能超过1个字符");
        RuleFor(x => x.ProfitCenterCode)
            .NotEmpty().WithMessage("利润中心不能为空")
            .MaximumLength(10).WithMessage("利润中心长度不能超过10个字符");
        RuleFor(x => x.SupplierCode)
            .NotEmpty().WithMessage("供应商编码不能为空")
            .MaximumLength(10).WithMessage("供应商编码长度不能超过10个字符");
        RuleFor(x => x.PurchaseGroup)
            .NotEmpty().WithMessage("采购组不能为空")
            .MaximumLength(3).WithMessage("采购组长度不能超过3个字符");
    }
}
