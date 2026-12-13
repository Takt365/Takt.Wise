// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Manufacturing.Mds
// 文件名称：TaktSalesForecastLineValidators.cs
// 创建时间：2026-12-12
// 创建人：Takt365(Auto Generated)
// 功能描述：SalesForecastLine 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktSalesForecastLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Manufacturing.Mds;

namespace Takt.Application.Validators.Logistics.Manufacturing.Mds;

// ========================================
// 创建SalesForecastLine 验证器
// ========================================

/// <summary>
/// 创建SalesForecastLine DTO 验证器
/// </summary>
public class TaktSalesForecastLineCreateValidator : AbstractValidator<TaktSalesForecastLineCreateDto>
{
    /// <summary>
    /// 初始化 创建SalesForecastLine 校验规则
    /// </summary>
    public TaktSalesForecastLineCreateValidator()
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
        RuleFor(x => x.SalesForecastHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("销售预测ID不能为负数");
        RuleFor(x => x.SalesForecastCode)
            .NotEmpty().WithMessage("销售预测编码不能为空")
            .MaximumLength(20).WithMessage("销售预测编码长度不能超过20个字符");
        RuleFor(x => x.ProductCategoryCode)
            .NotEmpty().WithMessage("产品类别不能为空")
            .MaximumLength(4).WithMessage("产品类别长度不能超过4个字符");
        RuleFor(x => x.ProfitCenterCode)
            .NotEmpty().WithMessage("利润中心不能为空")
            .MaximumLength(10).WithMessage("利润中心长度不能超过10个字符");
        RuleFor(x => x.ModelCode)
            .NotEmpty().WithMessage("机种编码不能为空")
            .MaximumLength(40).WithMessage("机种编码长度不能超过40个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("物料编码不能为空")
            .MaximumLength(20).WithMessage("物料编码长度不能超过20个字符");
        RuleFor(x => x.MaterialDescription)
            .NotEmpty().WithMessage("物料描述不能为空")
            .MaximumLength(40).WithMessage("物料描述长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新SalesForecastLine 验证器
// ========================================

/// <summary>
/// 更新SalesForecastLine DTO 验证器
/// </summary>
public class TaktSalesForecastLineUpdateValidator : AbstractValidator<TaktSalesForecastLineUpdateDto>
{
    /// <summary>
    /// 初始化 更新SalesForecastLine 校验规则
    /// </summary>
    public TaktSalesForecastLineUpdateValidator()
    {
        RuleFor(x => x.SalesForecastLineId)
            .GreaterThan(0).WithMessage("SalesForecastLineID无效");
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
        RuleFor(x => x.SalesForecastHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("销售预测ID不能为负数");
        RuleFor(x => x.SalesForecastCode)
            .NotEmpty().WithMessage("销售预测编码不能为空")
            .MaximumLength(20).WithMessage("销售预测编码长度不能超过20个字符");
        RuleFor(x => x.ProductCategoryCode)
            .NotEmpty().WithMessage("产品类别不能为空")
            .MaximumLength(4).WithMessage("产品类别长度不能超过4个字符");
        RuleFor(x => x.ProfitCenterCode)
            .NotEmpty().WithMessage("利润中心不能为空")
            .MaximumLength(10).WithMessage("利润中心长度不能超过10个字符");
        RuleFor(x => x.ModelCode)
            .NotEmpty().WithMessage("机种编码不能为空")
            .MaximumLength(40).WithMessage("机种编码长度不能超过40个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("物料编码不能为空")
            .MaximumLength(20).WithMessage("物料编码长度不能超过20个字符");
        RuleFor(x => x.MaterialDescription)
            .NotEmpty().WithMessage("物料描述不能为空")
            .MaximumLength(40).WithMessage("物料描述长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入SalesForecastLine 验证器
// ========================================

/// <summary>
/// 导入SalesForecastLine DTO 验证器
/// </summary>
public class TaktSalesForecastLineImportValidator : AbstractValidator<TaktSalesForecastLineImportDto>
{
    /// <summary>
    /// 初始化 导入SalesForecastLine 校验规则
    /// </summary>
    public TaktSalesForecastLineImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.SalesForecastHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("销售预测ID不能为负数");
        RuleFor(x => x.SalesForecastCode)
            .NotEmpty().WithMessage("销售预测编码不能为空")
            .MaximumLength(20).WithMessage("销售预测编码长度不能超过20个字符");
        RuleFor(x => x.ProductCategoryCode)
            .NotEmpty().WithMessage("产品类别不能为空")
            .MaximumLength(4).WithMessage("产品类别长度不能超过4个字符");
        RuleFor(x => x.ProfitCenterCode)
            .NotEmpty().WithMessage("利润中心不能为空")
            .MaximumLength(10).WithMessage("利润中心长度不能超过10个字符");
        RuleFor(x => x.ModelCode)
            .NotEmpty().WithMessage("机种编码不能为空")
            .MaximumLength(40).WithMessage("机种编码长度不能超过40个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("物料编码不能为空")
            .MaximumLength(20).WithMessage("物料编码长度不能超过20个字符");
        RuleFor(x => x.MaterialDescription)
            .NotEmpty().WithMessage("物料描述不能为空")
            .MaximumLength(40).WithMessage("物料描述长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
