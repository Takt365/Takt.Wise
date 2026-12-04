// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Validators.Accounting.Financial
// 文件名称：TaktProfitCenterVoucherValidators.cs
// 创建时间：2026-12-04
// 创建人：Takt365(Auto Generated)
// 功能描述：ProfitCenterVoucher 模块 FluentValidation 验证器（由 generate-validators-from-entity.cjs 根据 TaktProfitCenterVoucher 生成，请按需审阅）
// 
// 版权信息：Copyright (c) 2025 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Application.Dtos.Accounting.Financial;

namespace Takt.Application.Validators.Accounting.Financial;

// ========================================
// 创建ProfitCenterVoucher 验证器
// ========================================

/// <summary>
/// 创建ProfitCenterVoucher DTO 验证器
/// </summary>
public class TaktProfitCenterVoucherCreateValidator : AbstractValidator<TaktProfitCenterVoucherCreateDto>
{
    /// <summary>
    /// 初始化 创建ProfitCenterVoucher 校验规则
    /// </summary>
    public TaktProfitCenterVoucherCreateValidator()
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
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("会计期间不能为空")
            .MaximumLength(7).WithMessage("会计期间长度不能超过7个字符");
        RuleFor(x => x.ProfitCenterVoucherCode)
            .NotEmpty().WithMessage("凭证编号不能为空")
            .MaximumLength(40).WithMessage("凭证编号长度不能超过40个字符");
        RuleFor(x => x.ProfitCenterCode)
            .NotEmpty().WithMessage("利润中心不能为空")
            .MaximumLength(10).WithMessage("利润中心长度不能超过10个字符");
        RuleFor(x => x.ProfitCenterName)
            .NotEmpty().WithMessage("利润中心描述不能为空")
            .MaximumLength(100).WithMessage("利润中心描述长度不能超过100个字符");
        RuleFor(x => x.ModelCode)
            .NotEmpty().WithMessage("机种编码不能为空")
            .MaximumLength(40).WithMessage("机种编码长度不能超过40个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("物料编码不能为空")
            .MaximumLength(20).WithMessage("物料编码长度不能超过20个字符");
        RuleFor(x => x.MaterialDescription)
            .NotEmpty().WithMessage("物料描述不能为空")
            .MaximumLength(40).WithMessage("物料描述长度不能超过40个字符");
        RuleFor(x => x.BaseUnit)
            .NotEmpty().WithMessage("基本单位不能为空")
            .MaximumLength(5).WithMessage("基本单位长度不能超过5个字符");
        RuleFor(x => x.TransactionCurrencyCode)
            .NotEmpty().WithMessage("交易币种不能为空")
            .MaximumLength(3).WithMessage("交易币种长度不能超过3个字符");
        RuleFor(x => x.ReferenceVoucherCode)
            .NotEmpty().WithMessage("参考凭证不能为空")
            .MaximumLength(40).WithMessage("参考凭证长度不能超过40个字符");
        RuleFor(x => x.DebitCreditIndicator)
            .NotEmpty().WithMessage("借贷方不能为空")
            .MaximumLength(20).WithMessage("借贷方长度不能超过20个字符");
        RuleFor(x => x.AccountTitleCode)
            .NotEmpty().WithMessage("科目编码不能为空")
            .MaximumLength(50).WithMessage("科目编码长度不能超过50个字符");
        RuleFor(x => x.AccountTitleName)
            .NotEmpty().WithMessage("科目描述不能为空")
            .MaximumLength(200).WithMessage("科目描述长度不能超过200个字符");
        RuleFor(x => x.ProfitCenterVoucherType)
            .NotEmpty().WithMessage("凭证类型不能为空")
            .MaximumLength(20).WithMessage("凭证类型长度不能超过20个字符");
        RuleFor(x => x.ProfitCenterVoucherName)
            .NotEmpty().WithMessage("凭证名称不能为空")
            .MaximumLength(40).WithMessage("凭证名称长度不能超过40个字符");
        RuleFor(x => x.MaterialType)
            .NotEmpty().WithMessage("物料类型不能为空")
            .MaximumLength(4).WithMessage("物料类型长度不能超过4个字符");
        RuleFor(x => x.PostedBy)
            .NotEmpty().WithMessage("过帐人不能为空")
            .MaximumLength(40).WithMessage("过帐人长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 更新ProfitCenterVoucher 验证器
// ========================================

/// <summary>
/// 更新ProfitCenterVoucher DTO 验证器
/// </summary>
public class TaktProfitCenterVoucherUpdateValidator : AbstractValidator<TaktProfitCenterVoucherUpdateDto>
{
    /// <summary>
    /// 初始化 更新ProfitCenterVoucher 校验规则
    /// </summary>
    public TaktProfitCenterVoucherUpdateValidator()
    {
        RuleFor(x => x.ProfitCenterVoucherId)
            .GreaterThan(0).WithMessage("ProfitCenterVoucherID无效");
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
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("会计期间不能为空")
            .MaximumLength(7).WithMessage("会计期间长度不能超过7个字符");
        RuleFor(x => x.ProfitCenterVoucherCode)
            .NotEmpty().WithMessage("凭证编号不能为空")
            .MaximumLength(40).WithMessage("凭证编号长度不能超过40个字符");
        RuleFor(x => x.ProfitCenterCode)
            .NotEmpty().WithMessage("利润中心不能为空")
            .MaximumLength(10).WithMessage("利润中心长度不能超过10个字符");
        RuleFor(x => x.ProfitCenterName)
            .NotEmpty().WithMessage("利润中心描述不能为空")
            .MaximumLength(100).WithMessage("利润中心描述长度不能超过100个字符");
        RuleFor(x => x.ModelCode)
            .NotEmpty().WithMessage("机种编码不能为空")
            .MaximumLength(40).WithMessage("机种编码长度不能超过40个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("物料编码不能为空")
            .MaximumLength(20).WithMessage("物料编码长度不能超过20个字符");
        RuleFor(x => x.MaterialDescription)
            .NotEmpty().WithMessage("物料描述不能为空")
            .MaximumLength(40).WithMessage("物料描述长度不能超过40个字符");
        RuleFor(x => x.BaseUnit)
            .NotEmpty().WithMessage("基本单位不能为空")
            .MaximumLength(5).WithMessage("基本单位长度不能超过5个字符");
        RuleFor(x => x.TransactionCurrencyCode)
            .NotEmpty().WithMessage("交易币种不能为空")
            .MaximumLength(3).WithMessage("交易币种长度不能超过3个字符");
        RuleFor(x => x.ReferenceVoucherCode)
            .NotEmpty().WithMessage("参考凭证不能为空")
            .MaximumLength(40).WithMessage("参考凭证长度不能超过40个字符");
        RuleFor(x => x.DebitCreditIndicator)
            .NotEmpty().WithMessage("借贷方不能为空")
            .MaximumLength(20).WithMessage("借贷方长度不能超过20个字符");
        RuleFor(x => x.AccountTitleCode)
            .NotEmpty().WithMessage("科目编码不能为空")
            .MaximumLength(50).WithMessage("科目编码长度不能超过50个字符");
        RuleFor(x => x.AccountTitleName)
            .NotEmpty().WithMessage("科目描述不能为空")
            .MaximumLength(200).WithMessage("科目描述长度不能超过200个字符");
        RuleFor(x => x.ProfitCenterVoucherType)
            .NotEmpty().WithMessage("凭证类型不能为空")
            .MaximumLength(20).WithMessage("凭证类型长度不能超过20个字符");
        RuleFor(x => x.ProfitCenterVoucherName)
            .NotEmpty().WithMessage("凭证名称不能为空")
            .MaximumLength(40).WithMessage("凭证名称长度不能超过40个字符");
        RuleFor(x => x.MaterialType)
            .NotEmpty().WithMessage("物料类型不能为空")
            .MaximumLength(4).WithMessage("物料类型长度不能超过4个字符");
        RuleFor(x => x.PostedBy)
            .NotEmpty().WithMessage("过帐人不能为空")
            .MaximumLength(40).WithMessage("过帐人长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符");
    }
}

// ========================================
// 导入ProfitCenterVoucher 验证器
// ========================================

/// <summary>
/// 导入ProfitCenterVoucher DTO 验证器
/// </summary>
public class TaktProfitCenterVoucherImportValidator : AbstractValidator<TaktProfitCenterVoucherImportDto>
{
    /// <summary>
    /// 初始化 导入ProfitCenterVoucher 校验规则
    /// </summary>
    public TaktProfitCenterVoucherImportValidator()
    {
        RuleFor(x => x.TenantCode)
            .MaximumLength(3).WithMessage("租户编码长度不能超过3个字符").When(x => !string.IsNullOrWhiteSpace(x.TenantCode));
        RuleFor(x => x.CompanyCode)
            .MaximumLength(4).WithMessage("公司代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.CompanyCode));
        RuleFor(x => x.CultureCode)
            .MaximumLength(5).WithMessage("区域文化编码长度不能超过5个字符").When(x => !string.IsNullOrWhiteSpace(x.CultureCode));
        RuleFor(x => x.PlantCode)
            .MaximumLength(4).WithMessage("工厂代码长度不能超过4个字符").When(x => !string.IsNullOrWhiteSpace(x.PlantCode));
        RuleFor(x => x.PeriodCode)
            .NotEmpty().WithMessage("会计期间不能为空")
            .MaximumLength(7).WithMessage("会计期间长度不能超过7个字符");
        RuleFor(x => x.ProfitCenterVoucherCode)
            .NotEmpty().WithMessage("凭证编号不能为空")
            .MaximumLength(40).WithMessage("凭证编号长度不能超过40个字符");
        RuleFor(x => x.ProfitCenterCode)
            .NotEmpty().WithMessage("利润中心不能为空")
            .MaximumLength(10).WithMessage("利润中心长度不能超过10个字符");
        RuleFor(x => x.ProfitCenterName)
            .NotEmpty().WithMessage("利润中心描述不能为空")
            .MaximumLength(100).WithMessage("利润中心描述长度不能超过100个字符");
        RuleFor(x => x.ModelCode)
            .NotEmpty().WithMessage("机种编码不能为空")
            .MaximumLength(40).WithMessage("机种编码长度不能超过40个字符");
        RuleFor(x => x.MaterialCode)
            .NotEmpty().WithMessage("物料编码不能为空")
            .MaximumLength(20).WithMessage("物料编码长度不能超过20个字符");
        RuleFor(x => x.MaterialDescription)
            .NotEmpty().WithMessage("物料描述不能为空")
            .MaximumLength(40).WithMessage("物料描述长度不能超过40个字符");
        RuleFor(x => x.BaseUnit)
            .NotEmpty().WithMessage("基本单位不能为空")
            .MaximumLength(5).WithMessage("基本单位长度不能超过5个字符");
        RuleFor(x => x.TransactionCurrencyCode)
            .NotEmpty().WithMessage("交易币种不能为空")
            .MaximumLength(3).WithMessage("交易币种长度不能超过3个字符");
        RuleFor(x => x.ReferenceVoucherCode)
            .NotEmpty().WithMessage("参考凭证不能为空")
            .MaximumLength(40).WithMessage("参考凭证长度不能超过40个字符");
        RuleFor(x => x.DebitCreditIndicator)
            .NotEmpty().WithMessage("借贷方不能为空")
            .MaximumLength(20).WithMessage("借贷方长度不能超过20个字符");
        RuleFor(x => x.AccountTitleCode)
            .NotEmpty().WithMessage("科目编码不能为空")
            .MaximumLength(50).WithMessage("科目编码长度不能超过50个字符");
        RuleFor(x => x.AccountTitleName)
            .NotEmpty().WithMessage("科目描述不能为空")
            .MaximumLength(200).WithMessage("科目描述长度不能超过200个字符");
        RuleFor(x => x.ProfitCenterVoucherType)
            .NotEmpty().WithMessage("凭证类型不能为空")
            .MaximumLength(20).WithMessage("凭证类型长度不能超过20个字符");
        RuleFor(x => x.ProfitCenterVoucherName)
            .NotEmpty().WithMessage("凭证名称不能为空")
            .MaximumLength(40).WithMessage("凭证名称长度不能超过40个字符");
        RuleFor(x => x.MaterialType)
            .NotEmpty().WithMessage("物料类型不能为空")
            .MaximumLength(4).WithMessage("物料类型长度不能超过4个字符");
        RuleFor(x => x.PostedBy)
            .NotEmpty().WithMessage("过帐人不能为空")
            .MaximumLength(40).WithMessage("过帐人长度不能超过40个字符");
        RuleFor(x => x.ExtField)
            .MaximumLength(4000).WithMessage("扩展字段JSON长度不能超过4000个字符").When(x => !string.IsNullOrWhiteSpace(x.ExtField));
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("备注长度不能超过500个字符").When(x => !string.IsNullOrWhiteSpace(x.Remark));
    }
}
