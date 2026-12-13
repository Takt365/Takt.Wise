// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastHeaderValidators.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesForecastHeader 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktSalesForecastHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Manufacturing.Mds;

namespace Takt.Application.Validators.Logistics.Manufacturing.Mds;

// ========================================
// 创建SalesForecastHeader 验证器
// ========================================

/// <summary>
/// 创建SalesForecastHeader DTO 验证器
/// </summary>
public class TaktSalesForecastHeaderCreateValidator : AbstractValidator<TaktSalesForecastHeaderCreateDto>
{
    /// <summary>
    /// 初始化 创建SalesForecastHeader 校验规则
    /// </summary>
    public TaktSalesForecastHeaderCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空")
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空")
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.SalesForecastCode)
            .NotEmpty().WithMessage("销售预测编码不能为空")
            .MaximumLength(20).WithMessage("销售预测编码长度不能超过20个字符");
        RuleFor(x => x.FiscalYear)
            .NotEmpty().WithMessage("财年不能为空")
            .MaximumLength(6).WithMessage("财年长度不能超过6个字符");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("本位货币不能为空")
            .MaximumLength(3).WithMessage("本位货币长度不能超过3个字符");
        RuleFor(x => x.SupplierCode)
            .NotEmpty().WithMessage("供应商编码不能为空")
            .MaximumLength(10).WithMessage("供应商编码长度不能超过10个字符");
        RuleFor(x => x.SupplierName1)
            .NotEmpty().WithMessage("供应商名称不能为空")
            .MaximumLength(140).WithMessage("供应商名称长度不能超过140个字符");
        RuleFor(x => x.PlanVersionCode)
            .NotEmpty().WithMessage("计划版本编码不能为空")
            .MaximumLength(3).WithMessage("计划版本编码长度不能超过3个字符");
        RuleFor(x => x.PlanVersionName)
            .NotEmpty().WithMessage("计划版本名称不能为空")
            .MaximumLength(40).WithMessage("计划版本名称长度不能超过40个字符");
        RuleFor(x => x.SalesProduct)
            .NotEmpty().WithMessage("销售产品不能为空")
            .MaximumLength(7).WithMessage("销售产品长度不能超过7个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新SalesForecastHeader 验证器
// ========================================

/// <summary>
/// 更新SalesForecastHeader DTO 验证器
/// </summary>
public class TaktSalesForecastHeaderUpdateValidator : AbstractValidator<TaktSalesForecastHeaderUpdateDto>
{
    /// <summary>
    /// 初始化 更新SalesForecastHeader 校验规则
    /// </summary>
    public TaktSalesForecastHeaderUpdateValidator()
    {
        RuleFor(x => x.SalesForecastHeaderId)
            .GreaterThan(0).WithMessage("SalesForecastHeaderID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空")
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空")
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.SalesForecastCode)
            .NotEmpty().WithMessage("销售预测编码不能为空")
            .MaximumLength(20).WithMessage("销售预测编码长度不能超过20个字符");
        RuleFor(x => x.FiscalYear)
            .NotEmpty().WithMessage("财年不能为空")
            .MaximumLength(6).WithMessage("财年长度不能超过6个字符");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("本位货币不能为空")
            .MaximumLength(3).WithMessage("本位货币长度不能超过3个字符");
        RuleFor(x => x.SupplierCode)
            .NotEmpty().WithMessage("供应商编码不能为空")
            .MaximumLength(10).WithMessage("供应商编码长度不能超过10个字符");
        RuleFor(x => x.SupplierName1)
            .NotEmpty().WithMessage("供应商名称不能为空")
            .MaximumLength(140).WithMessage("供应商名称长度不能超过140个字符");
        RuleFor(x => x.PlanVersionCode)
            .NotEmpty().WithMessage("计划版本编码不能为空")
            .MaximumLength(3).WithMessage("计划版本编码长度不能超过3个字符");
        RuleFor(x => x.PlanVersionName)
            .NotEmpty().WithMessage("计划版本名称不能为空")
            .MaximumLength(40).WithMessage("计划版本名称长度不能超过40个字符");
        RuleFor(x => x.SalesProduct)
            .NotEmpty().WithMessage("销售产品不能为空")
            .MaximumLength(7).WithMessage("销售产品长度不能超过7个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入SalesForecastHeader 验证器
// ========================================

/// <summary>
/// 导入SalesForecastHeader DTO 验证器
/// </summary>
public class TaktSalesForecastHeaderImportValidator : AbstractValidator<TaktSalesForecastHeaderImportDto>
{
    /// <summary>
    /// 初始化 导入SalesForecastHeader 校验规则
    /// </summary>
    public TaktSalesForecastHeaderImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.SalesForecastCode)
            .NotEmpty().WithMessage("销售预测编码不能为空")
            .MaximumLength(20).WithMessage("销售预测编码长度不能超过20个字符");
        RuleFor(x => x.FiscalYear)
            .NotEmpty().WithMessage("财年不能为空")
            .MaximumLength(6).WithMessage("财年长度不能超过6个字符");
        RuleFor(x => x.CurrencyCode)
            .NotEmpty().WithMessage("本位货币不能为空")
            .MaximumLength(3).WithMessage("本位货币长度不能超过3个字符");
        RuleFor(x => x.SupplierCode)
            .NotEmpty().WithMessage("供应商编码不能为空")
            .MaximumLength(10).WithMessage("供应商编码长度不能超过10个字符");
        RuleFor(x => x.SupplierName1)
            .NotEmpty().WithMessage("供应商名称不能为空")
            .MaximumLength(140).WithMessage("供应商名称长度不能超过140个字符");
        RuleFor(x => x.PlanVersionCode)
            .NotEmpty().WithMessage("计划版本编码不能为空")
            .MaximumLength(3).WithMessage("计划版本编码长度不能超过3个字符");
        RuleFor(x => x.PlanVersionName)
            .NotEmpty().WithMessage("计划版本名称不能为空")
            .MaximumLength(40).WithMessage("计划版本名称长度不能超过40个字符");
        RuleFor(x => x.SalesProduct)
            .NotEmpty().WithMessage("销售产品不能为空")
            .MaximumLength(7).WithMessage("销售产品长度不能超过7个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
