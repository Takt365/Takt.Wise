// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Accounting.Controlling
// 文件名称：TaktMaterialCostBackfillService.cs
// 创建时间：2026-12-03
// 创建人：Takt365(Cursor AI)
// 功能描述：按会计期间新增或重算材料费（汇总利润中心凭证，取 BOM 材料成本计算总材料费与比率；重算覆盖前把旧值完整写入 ExtField）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Text.Json.Nodes;
using Takt.Application.Services.Logistics.Manufacturing.Bom;
using Takt.Domain.Entities.Accounting.Controlling;
using Takt.Domain.Entities.Accounting.Financial;
using Takt.Domain.Entities.Logistics.Manufacturing.Bom;
using Takt.Domain.Entities.Logistics.Materials;
using Takt.Domain.Repositories;

namespace Takt.Application.Services.Accounting.Controlling;

/// <summary>
/// 按会计期间新增材料费：同一工厂、期间、客户、利润中心、机种、物料汇总凭证交易数量与交易金额后写入新行。
/// 单位 BOM 成本取该期间 BOM 材料成本主表（产品编码=物料编码）最新核算日的产品月计算，为 0 时用产品月成本。
/// 总材料费 = 交易数量 × 单位 BOM 成本；材料费比率 = 总材料费 ÷ 交易金额 × 100（交易金额为 0 时取 0）。
/// 新增：同键已存在则跳过。重算：已有行把改前、改后完整字段追加到 ExtField 后再覆盖，没有的行新增。
/// </summary>
public class TaktMaterialCostBackfillService : ITaktMaterialCostBackfillService
{
    private readonly ITaktCompanyRepository<TaktProfitCenterVoucher> _voucherRepository;
    private readonly ITaktCompanyRepository<TaktBomMaterialCostHeader> _bomHeaderRepository;
    private readonly ITaktCompanyRepository<TaktMaterialPlant> _materialPlantRepository;
    private readonly ITaktCompanyRepository<TaktMaterialCost> _materialCostRepository;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="voucherRepository">利润中心凭证仓储</param>
    /// <param name="bomHeaderRepository">BOM 材料成本主表仓储</param>
    /// <param name="materialPlantRepository">物料工厂仓储</param>
    /// <param name="materialCostRepository">材料费仓储</param>
    public TaktMaterialCostBackfillService(
        ITaktCompanyRepository<TaktProfitCenterVoucher> voucherRepository,
        ITaktCompanyRepository<TaktBomMaterialCostHeader> bomHeaderRepository,
        ITaktCompanyRepository<TaktMaterialPlant> materialPlantRepository,
        ITaktCompanyRepository<TaktMaterialCost> materialCostRepository)
    {
        ArgumentNullException.ThrowIfNull(voucherRepository);
        ArgumentNullException.ThrowIfNull(bomHeaderRepository);
        ArgumentNullException.ThrowIfNull(materialPlantRepository);
        ArgumentNullException.ThrowIfNull(materialCostRepository);
        _voucherRepository = voucherRepository;
        _bomHeaderRepository = bomHeaderRepository;
        _materialPlantRepository = materialPlantRepository;
        _materialCostRepository = materialCostRepository;
    }

    /// <summary>
    /// ExtField 重算履历作用域
    /// </summary>
    private const string RecalcHistoryScope = "material_cost";

    /// <summary>
    /// 按会计期间新增材料费
    /// </summary>
    /// <param name="periodCode">会计期间（YYYY-MM）</param>
    /// <returns>新增计数</returns>
    public Task<TaktMaterialCostBackfillResult> BackfillMaterialCostAsync(string periodCode)
    {
        return WriteMaterialCostAsync(periodCode, recalculate: false);
    }

    /// <summary>
    /// 按会计期间重算材料费
    /// </summary>
    /// <param name="periodCode">会计期间（YYYY-MM）</param>
    /// <returns>重算计数</returns>
    public Task<TaktMaterialCostBackfillResult> RecalculateMaterialCostAsync(string periodCode)
    {
        return WriteMaterialCostAsync(periodCode, recalculate: true);
    }

    /// <summary>
    /// 按会计期间写入材料费
    /// </summary>
    /// <param name="periodCode">会计期间（YYYY-MM）</param>
    /// <param name="recalculate">true 时覆盖已有行并写 ExtField 完整履历</param>
    /// <returns>写入计数</returns>
    private async Task<TaktMaterialCostBackfillResult> WriteMaterialCostAsync(string periodCode, bool recalculate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(periodCode);
        var period = periodCode.Trim();
        var vouchers = await _voucherRepository.GetListAsync(x => x.PeriodCode == period);
        var usable = vouchers
            .Where(x => !string.IsNullOrWhiteSpace(x.MaterialCode))
            .ToList();
        var result = new TaktMaterialCostBackfillResult
        {
            PeriodCode = period,
            ScannedVoucherCount = usable.Count,
        };
        if (usable.Count == 0)
        {
            return result;
        }
        var headers = await _bomHeaderRepository.GetListAsync(x => x.PeriodCode == period);
        var bomByKey = headers
            .GroupBy(x => PairKey(x.CompanyCode, x.PlantCode, x.ProductCode))
            .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.Ordinal);
        var groups = usable
            .GroupBy(x => GroupKey(
                x.CompanyCode,
                x.PlantCode,
                period,
                x.CustomerCode,
                x.ProfitCenterCode,
                x.ModelCode,
                x.MaterialCode))
            .ToList();
        var plantCodes = groups.Select(g => g.First().PlantCode).Distinct(StringComparer.Ordinal).ToList();
        var materialPlants = new List<TaktMaterialPlant>();
        foreach (var plantCode in plantCodes)
        {
            var rows = await _materialPlantRepository.GetListAsync(x => x.PlantCode == plantCode);
            materialPlants.AddRange(rows);
        }
        var plantByKey = materialPlants
            .GroupBy(x => PairKey(x.CompanyCode, x.PlantCode, x.MaterialCode))
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        var existing = await _materialCostRepository.GetListAsync(x => x.PeriodCode == period);
        var existingByKey = existing
            .GroupBy(x => GroupKey(x.CompanyCode, x.PlantCode, x.PeriodCode, x.CustomerCode, x.ProfitCenterCode, x.ModelCode, x.MaterialCode), StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
        foreach (var group in groups)
        {
            var sample = group.First();
            var materialCode = sample.MaterialCode.Trim();
            var companyCode = sample.CompanyCode?.Trim() ?? string.Empty;
            var plantCode = sample.PlantCode.Trim();
            var customerCode = sample.CustomerCode?.Trim() ?? string.Empty;
            var profitCenterCode = sample.ProfitCenterCode.Trim();
            var modelCode = sample.ModelCode.Trim();
            var key = GroupKey(companyCode, plantCode, period, customerCode, profitCenterCode, modelCode, materialCode);
            existingByKey.TryGetValue(key, out var existingRow);
            if (existingRow != null && !recalculate)
            {
                result.SkippedExistingCount++;
                continue;
            }
            var quantity = Round5(group.Sum(x => x.TransactionQuantity));
            var amount = Round5(group.Sum(x => x.TransactionAmount));
            var pairKey = PairKey(companyCode, plantCode, materialCode);
            var unitBomCost = 0m;
            if (bomByKey.TryGetValue(pairKey, out var bomRows))
            {
                unitBomCost = ResolveUnitBomCost(bomRows);
            }
            if (unitBomCost == 0)
            {
                result.MissingBomCostCount++;
            }
            unitBomCost = Round5(unitBomCost);
            var totalMaterialCost = Round5(quantity * unitBomCost);
            var rate = amount == 0 ? 0m : Round5(totalMaterialCost / amount * 100m);
            var description = FirstNonEmpty(group.Select(x => x.MaterialDescription));
            var materialType = FirstNonEmpty(group.Select(x => x.MaterialType));
            var discontinued = "Z0";
            if (plantByKey.TryGetValue(pairKey, out var materialPlant))
            {
                if (string.IsNullOrWhiteSpace(description))
                {
                    description = materialPlant.MaterialDescription?.Trim() ?? string.Empty;
                }
                if (!string.IsNullOrWhiteSpace(materialPlant.DiscontinuedStatus))
                {
                    discontinued = materialPlant.DiscontinuedStatus.Trim();
                }
            }
            if (string.IsNullOrWhiteSpace(materialType) && bomByKey.TryGetValue(pairKey, out var typeRows))
            {
                materialType = typeRows
                    .OrderByDescending(x => x.CostingDate)
                    .Select(x => x.MaterialType)
                    .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))
                    ?.Trim() ?? string.Empty;
            }
            if (string.IsNullOrWhiteSpace(materialType))
            {
                materialType = "ROH";
            }
            if (existingRow != null)
            {
                existingRow.ExtField = AppendRecalcHistory(existingRow, description, materialType, discontinued, quantity, amount, unitBomCost, totalMaterialCost, rate);
                existingRow.MaterialDescription = description;
                existingRow.MaterialType = materialType;
                existingRow.DiscontinuedStatus = discontinued;
                existingRow.TransactionQuantity = quantity;
                existingRow.TransactionAmount = amount;
                existingRow.UnitBomCost = unitBomCost;
                existingRow.TotalMaterialCost = totalMaterialCost;
                existingRow.MaterialCostRate = rate;
                await _materialCostRepository.UpdateAsync(existingRow);
                result.UpdatedCount++;
                continue;
            }
            var created = new TaktMaterialCost
            {
                CompanyCode = companyCode,
                PlantCode = plantCode,
                PeriodCode = period,
                CustomerCode = customerCode,
                ProfitCenterCode = profitCenterCode,
                ModelCode = modelCode,
                MaterialCode = materialCode,
                MaterialDescription = description,
                MaterialType = materialType,
                DiscontinuedStatus = discontinued,
                TransactionQuantity = quantity,
                TransactionAmount = amount,
                UnitBomCost = unitBomCost,
                TotalMaterialCost = totalMaterialCost,
                MaterialCostRate = rate,
            };
            await _materialCostRepository.CreateAsync(created);
            result.InsertedCount++;
        }
        return result;
    }

    /// <summary>
    /// 把重算前、重算后的完整业务字段追加到 ExtField._bk.material_cost
    /// </summary>
    /// <param name="row">已有材料费行</param>
    /// <param name="description">新物料描述</param>
    /// <param name="materialType">新物料类型</param>
    /// <param name="discontinued">新停产状态</param>
    /// <param name="quantity">新交易数量</param>
    /// <param name="amount">新交易金额</param>
    /// <param name="unitBomCost">新单位 BOM 成本</param>
    /// <param name="totalMaterialCost">新总材料费</param>
    /// <param name="rate">新材料费比率</param>
    /// <returns>合并后的 ExtField</returns>
    private static string? AppendRecalcHistory(
        TaktMaterialCost row,
        string description,
        string materialType,
        string discontinued,
        decimal quantity,
        decimal amount,
        decimal unitBomCost,
        decimal totalMaterialCost,
        decimal rate)
    {
        var entry = new JsonObject
        {
            ["at"] = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
            ["action"] = "recalc",
            ["period_code"] = row.PeriodCode ?? string.Empty,
            ["plant_code"] = row.PlantCode ?? string.Empty,
            ["customer_code"] = row.CustomerCode ?? string.Empty,
            ["profit_center_code"] = row.ProfitCenterCode ?? string.Empty,
            ["model_code"] = row.ModelCode ?? string.Empty,
            ["material_code"] = row.MaterialCode ?? string.Empty,
            ["before"] = Snapshot(row.MaterialDescription, row.MaterialType, row.DiscontinuedStatus, row.TransactionQuantity, row.TransactionAmount, row.UnitBomCost, row.TotalMaterialCost, row.MaterialCostRate),
            ["after"] = Snapshot(description, materialType, discontinued, quantity, amount, unitBomCost, totalMaterialCost, rate),
        };
        return TaktBomExtFieldBackfillHistoryHelper.Append(row.ExtField, RecalcHistoryScope, entry);
    }

    /// <summary>
    /// 材料费业务字段快照（写入 ExtField 履历）
    /// </summary>
    private static JsonObject Snapshot(
        string? description,
        string? materialType,
        string? discontinued,
        decimal quantity,
        decimal amount,
        decimal unitBomCost,
        decimal totalMaterialCost,
        decimal rate)
    {
        return new JsonObject
        {
            ["material_description"] = description ?? string.Empty,
            ["material_type"] = materialType ?? string.Empty,
            ["discontinued_status"] = discontinued ?? string.Empty,
            ["transaction_quantity"] = quantity,
            ["transaction_amount"] = amount,
            ["unit_bom_cost"] = unitBomCost,
            ["total_material_cost"] = totalMaterialCost,
            ["material_cost_rate"] = rate,
        };
    }

    /// <summary>
    /// 取最新核算日的产品月计算；为 0 时改用产品月成本
    /// </summary>
    /// <param name="headers">同一工厂、同一产品、同一期间的 BOM 材料成本</param>
    /// <returns>单位 BOM 成本</returns>
    private static decimal ResolveUnitBomCost(List<TaktBomMaterialCostHeader> headers)
    {
        var ordered = headers.OrderByDescending(x => x.CostingDate).ToList();
        foreach (var header in ordered)
        {
            if (header.ProductMonthlyCalculation != 0)
            {
                return header.ProductMonthlyCalculation;
            }
        }
        foreach (var header in ordered)
        {
            if (header.ProductMonthlyCost != 0)
            {
                return header.ProductMonthlyCost;
            }
        }
        return 0m;
    }

    /// <summary>
    /// 保留 5 位小数
    /// </summary>
    /// <param name="value">原值</param>
    /// <returns>五位小数</returns>
    private static decimal Round5(decimal value)
    {
        return Math.Round(value, 5, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// 分组键（公司、工厂、期间、客户、利润中心、机种、物料）
    /// </summary>
    private static string GroupKey(
        string? companyCode,
        string? plantCode,
        string? periodCode,
        string? customerCode,
        string? profitCenterCode,
        string? modelCode,
        string? materialCode)
    {
        return string.Join(
            '\u001f',
            (companyCode ?? string.Empty).Trim(),
            (plantCode ?? string.Empty).Trim(),
            (periodCode ?? string.Empty).Trim(),
            (customerCode ?? string.Empty).Trim(),
            (profitCenterCode ?? string.Empty).Trim(),
            (modelCode ?? string.Empty).Trim(),
            (materialCode ?? string.Empty).Trim());
    }

    /// <summary>
    /// 公司 + 工厂 + 物料键
    /// </summary>
    private static string PairKey(string? companyCode, string? plantCode, string? materialCode)
    {
        return string.Join(
            '\u001f',
            (companyCode ?? string.Empty).Trim(),
            (plantCode ?? string.Empty).Trim(),
            (materialCode ?? string.Empty).Trim());
    }

    /// <summary>
    /// 取第一个非空白文本
    /// </summary>
    private static string FirstNonEmpty(IEnumerable<string?> values)
    {
        foreach (var value in values)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }
        }
        return string.Empty;
    }
}
