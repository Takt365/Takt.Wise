// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Materials
// 文件名称：TaktWarehouseHeaderValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：WarehouseHeader 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktWarehouseHeader 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Materials;

namespace Takt.Application.Validators.Logistics.Materials;

// ========================================
// 创建WarehouseHeader 验证器
// ========================================

/// <summary>
/// 创建WarehouseHeader DTO 验证器
/// </summary>
public class TaktWarehouseHeaderCreateValidator : AbstractValidator<TaktWarehouseHeaderCreateDto>
{
    /// <summary>
    /// 初始化 创建WarehouseHeader 校验规则
    /// </summary>
    public TaktWarehouseHeaderCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.ManagerUserId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.ManagerUserId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.WarehouseCode)
            .NotEmpty().WithMessage("存货地点编码不能为空")
            .MaximumLength(4).WithMessage("存货地点编码长度不能超过4个字符");
        RuleFor(x => x.WarehouseName)
            .NotEmpty().WithMessage("仓库名称不能为空")
            .MaximumLength(80).WithMessage("仓库名称长度不能超过80个字符");
        RuleFor(x => x.ManagerUserId)
            .GreaterThanOrEqualTo(0).WithMessage("仓库负责人不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新WarehouseHeader 验证器
// ========================================

/// <summary>
/// 更新WarehouseHeader DTO 验证器
/// </summary>
public class TaktWarehouseHeaderUpdateValidator : AbstractValidator<TaktWarehouseHeaderUpdateDto>
{
    /// <summary>
    /// 初始化 更新WarehouseHeader 校验规则
    /// </summary>
    public TaktWarehouseHeaderUpdateValidator()
    {
        RuleFor(x => x.WarehouseHeaderId)
            .GreaterThan(0).WithMessage("WarehouseHeaderID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.ManagerUserId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.ManagerUserId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.WarehouseCode)
            .NotEmpty().WithMessage("存货地点编码不能为空")
            .MaximumLength(4).WithMessage("存货地点编码长度不能超过4个字符");
        RuleFor(x => x.WarehouseName)
            .NotEmpty().WithMessage("仓库名称不能为空")
            .MaximumLength(80).WithMessage("仓库名称长度不能超过80个字符");
        RuleFor(x => x.ManagerUserId)
            .GreaterThanOrEqualTo(0).WithMessage("仓库负责人不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入WarehouseHeader 验证器
// ========================================

/// <summary>
/// 导入WarehouseHeader DTO 验证器
/// </summary>
public class TaktWarehouseHeaderImportValidator : AbstractValidator<TaktWarehouseHeaderImportDto>
{
    /// <summary>
    /// 初始化 导入WarehouseHeader 校验规则
    /// </summary>
    public TaktWarehouseHeaderImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.WarehouseCode)
            .NotEmpty().WithMessage("存货地点编码不能为空")
            .MaximumLength(4).WithMessage("存货地点编码长度不能超过4个字符");
        RuleFor(x => x.WarehouseName)
            .NotEmpty().WithMessage("仓库名称不能为空")
            .MaximumLength(80).WithMessage("仓库名称长度不能超过80个字符");
        RuleFor(x => x.ManagerUserId)
            .GreaterThanOrEqualTo(0).WithMessage("仓库负责人不能为负数");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
