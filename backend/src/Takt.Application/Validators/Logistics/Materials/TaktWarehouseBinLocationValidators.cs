// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Logistics.Materials
// 文件名称：TaktWarehouseBinLocationValidators.cs
// 创建时间：2026-11-16
// 创建人：Takt365(Auto Generated)
// 功能描述：WarehouseBinLocation 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktWarehouseBinLocation 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Logistics.Materials;

namespace Takt.Application.Validators.Logistics.Materials;

// ========================================
// 创建WarehouseBinLocation 验证器
// ========================================

/// <summary>
/// 创建WarehouseBinLocation DTO 验证器
/// </summary>
public class TaktWarehouseBinLocationCreateValidator : AbstractValidator<TaktWarehouseBinLocationCreateDto>
{
    /// <summary>
    /// 初始化 创建WarehouseBinLocation 校验规则
    /// </summary>
    public TaktWarehouseBinLocationCreateValidator()
    {
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.WarehouseHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.WarehouseHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.WarehouseHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("仓库主表 ID不能为负数");
        RuleFor(x => x.WarehouseCode)
            .NotEmpty().WithMessage("仓库编码不能为空")
            .MaximumLength(4).WithMessage("仓库编码长度不能超过4个字符");
        RuleFor(x => x.LocationCode)
            .NotEmpty().WithMessage("库位编码不能为空")
            .MaximumLength(40).WithMessage("库位编码长度不能超过40个字符");
        RuleFor(x => x.LocationName)
            .NotEmpty().WithMessage("库位名称不能为空")
            .MaximumLength(100).WithMessage("库位名称长度不能超过100个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新WarehouseBinLocation 验证器
// ========================================

/// <summary>
/// 更新WarehouseBinLocation DTO 验证器
/// </summary>
public class TaktWarehouseBinLocationUpdateValidator : AbstractValidator<TaktWarehouseBinLocationUpdateDto>
{
    /// <summary>
    /// 初始化 更新WarehouseBinLocation 校验规则
    /// </summary>
    public TaktWarehouseBinLocationUpdateValidator()
    {
        RuleFor(x => x.WarehouseBinLocationId)
            .GreaterThan(0).WithMessage("WarehouseBinLocationID无效");
        RuleFor(x => x.TenantCode)
            .NotEmpty().WithMessage("租户编码不能为空")
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符");
        RuleFor(x => x.CompanyCode)
            .NotEmpty().WithMessage("公司代码不能为空")
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符");
        RuleFor(x => x.CultureCode)
            .NotEmpty().WithMessage("区域文化编码不能为空").When(x => x.WarehouseHeaderId <= 0)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符");
        RuleFor(x => x.PlantCode)
            .NotEmpty().WithMessage("工厂代码不能为空").When(x => x.WarehouseHeaderId <= 0)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符");
        RuleFor(x => x.WarehouseHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("仓库主表 ID不能为负数");
        RuleFor(x => x.WarehouseCode)
            .NotEmpty().WithMessage("仓库编码不能为空")
            .MaximumLength(4).WithMessage("仓库编码长度不能超过4个字符");
        RuleFor(x => x.LocationCode)
            .NotEmpty().WithMessage("库位编码不能为空")
            .MaximumLength(40).WithMessage("库位编码长度不能超过40个字符");
        RuleFor(x => x.LocationName)
            .NotEmpty().WithMessage("库位名称不能为空")
            .MaximumLength(100).WithMessage("库位名称长度不能超过100个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入WarehouseBinLocation 验证器
// ========================================

/// <summary>
/// 导入WarehouseBinLocation DTO 验证器
/// </summary>
public class TaktWarehouseBinLocationImportValidator : AbstractValidator<TaktWarehouseBinLocationImportDto>
{
    /// <summary>
    /// 初始化 导入WarehouseBinLocation 校验规则
    /// </summary>
    public TaktWarehouseBinLocationImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.WarehouseHeaderId)
            .GreaterThanOrEqualTo(0).WithMessage("仓库主表 ID不能为负数");
        RuleFor(x => x.WarehouseCode)
            .NotEmpty().WithMessage("仓库编码不能为空")
            .MaximumLength(4).WithMessage("仓库编码长度不能超过4个字符");
        RuleFor(x => x.LocationCode)
            .NotEmpty().WithMessage("库位编码不能为空")
            .MaximumLength(40).WithMessage("库位编码长度不能超过40个字符");
        RuleFor(x => x.LocationName)
            .NotEmpty().WithMessage("库位名称不能为空")
            .MaximumLength(100).WithMessage("库位名称长度不能超过100个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
