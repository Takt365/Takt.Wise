// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Manufacturing.Bom
// 文件名称：TaktBillOfMaterialLineValidators.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：BillOfMaterialLine 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktBillOfMaterialLine 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Manufacturing.Bom;

namespace Takt.Application.Validators.Logistics.Manufacturing.Bom;

// ========================================
// 创建BillOfMaterialLine 验证器
// ========================================

/// <summary>
/// 创建BillOfMaterialLine DTO 验证器
/// </summary>
public class TaktBillOfMaterialLineCreateValidator : AbstractValidator<TaktBillOfMaterialLineCreateDto>
{
    /// <summary>
    /// 初始化 创建BillOfMaterialLine 校验规则
    /// </summary>
    public TaktBillOfMaterialLineCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.BillOfMaterialHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.BillOfMaterialHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.BillOfMaterialHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("物料清单ID不能为负数");
        RuleFor(x => x.BomCode)
            .NotEmpty().WithMessage("BOM编码不能为空")
            .MaximumLength(50).WithMessage("BOM编码长度不能超过50个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("子项物料编码不能为空")
            .MaximumLength(20).WithMessage("子项物料编码长度不能超过20个字符");
        RuleFor(x => x.MaterialUnit)
            .NotEmpty().WithMessage("单位不能为空")
            .MaximumLength(20).WithMessage("单位长度不能超过20个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新BillOfMaterialLine 验证器
// ========================================

/// <summary>
/// 更新BillOfMaterialLine DTO 验证器
/// </summary>
public class TaktBillOfMaterialLineUpdateValidator : AbstractValidator<TaktBillOfMaterialLineUpdateDto>
{
    /// <summary>
    /// 初始化 更新BillOfMaterialLine 校验规则
    /// </summary>
    public TaktBillOfMaterialLineUpdateValidator()
    {
        RuleFor(x => x.BillOfMaterialLineId)
            .GreaterThan(0).WithMessage("BillOfMaterialLineID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.BillOfMaterialHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.BillOfMaterialHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.BillOfMaterialHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("物料清单ID不能为负数");
        RuleFor(x => x.BomCode)
            .NotEmpty().WithMessage("BOM编码不能为空")
            .MaximumLength(50).WithMessage("BOM编码长度不能超过50个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("子项物料编码不能为空")
            .MaximumLength(20).WithMessage("子项物料编码长度不能超过20个字符");
        RuleFor(x => x.MaterialUnit)
            .NotEmpty().WithMessage("单位不能为空")
            .MaximumLength(20).WithMessage("单位长度不能超过20个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入BillOfMaterialLine 验证器
// ========================================

/// <summary>
/// 导入BillOfMaterialLine DTO 验证器
/// </summary>
public class TaktBillOfMaterialLineImportValidator : AbstractValidator<TaktBillOfMaterialLineImportDto>
{
    /// <summary>
    /// 初始化 导入BillOfMaterialLine 校验规则
    /// </summary>
    public TaktBillOfMaterialLineImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.BillOfMaterialHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("物料清单ID不能为负数");
        RuleFor(x => x.BomCode)
            .NotEmpty().WithMessage("BOM编码不能为空")
            .MaximumLength(50).WithMessage("BOM编码长度不能超过50个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("子项物料编码不能为空")
            .MaximumLength(20).WithMessage("子项物料编码长度不能超过20个字符");
        RuleFor(x => x.MaterialUnit)
            .NotEmpty().WithMessage("单位不能为空")
            .MaximumLength(20).WithMessage("单位长度不能超过20个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
