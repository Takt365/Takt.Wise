// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Shared.Helpers
// 文件名称：TaktProductionStatHelper.cs
// 创建时间：2026-06-29
// 创建人：Takt365(Cursor AI)
// 功能描述：生产统计达成率计算（MonthProdActualQty / MonthStdCapacity）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using Takt.Shared.Constants;

namespace Takt.Shared.Helpers;

/// <summary>
/// 生产统计辅助（达成率 = 实际产量 / 标准产能 × 100%）
/// </summary>
public static class TaktProductionStatHelper
{
    /// <summary>
    /// 组立标准生产稼动率类型：人员（OperationType=1）
    /// </summary>
    public const int AssyStandardOperationRateTypePersonnel = 1;

    /// <summary>
    /// 生产类别：试产（字典 logistics_manufacturing_prod_category / EPP）
    /// </summary>
    public const string AssyProdCategoryTrial = "EPP";

    /// <summary>
    /// 生产类别：常规生产（字典 logistics_manufacturing_prod_category / FPP）
    /// </summary>
    public const string AssyProdCategoryRegular = "FPP";

    /// <summary>
    /// 生产类别：返工生产（字典 logistics_manufacturing_prod_category / RWP）
    /// </summary>
    public const string AssyProdCategoryRework = "RWP";

    /// <summary>
    /// 生产类别：改修生产（字典 logistics_manufacturing_prod_category / MDP）
    /// </summary>
    public const string AssyProdCategoryModification = "MDP";

    /// <summary>
    /// 生产类别：清机生产（字典 logistics_manufacturing_prod_category / CPP）
    /// </summary>
    public const string AssyProdCategoryCleaning = "CPP";

    /// <summary>
    /// 组立返工物料下拉：标准工时工序描述须包含此关键字（制一）
    /// </summary>
    public const string AssyReworkMaterialOperationDescContains = "制一";

    /// <summary>
    /// 组立返工工单类别（字典 logistics_manufacturing_prod_order_type / ZDTB 改造改修）
    /// </summary>
    public const string AssyReworkProdOrderType = "ZDTB";

    /// <summary>
    /// 组立试产/常规工单号前缀（编码规则 LG-APS-ASSY-STD：44+5位序号，1～29999，不重置）
    /// </summary>
    public const string AssyStdProdOrderCodeHead = "44";

    /// <summary>
    /// 组立改修工单号前缀（编码规则 LG-APS-ASSY-MDP：54+5位序号，1～29999，不重置）
    /// </summary>
    public const string AssyModificationProdOrderCodeHead = "54";

    /// <summary>
    /// 组立返工工单号前缀（编码规则 LG-APS-ASSY-RWP：64+5位序号，1～29999，不重置）
    /// </summary>
    public const string AssyReworkProdOrderCodeHead = "64";

    /// <summary>
    /// PCBA试产/常规工单号前缀（编码规则 LG-APS-PCBA-STD：47+5位序号，1～29999，不重置）
    /// </summary>
    public const string PcbaStdProdOrderCodeHead = "47";

    /// <summary>
    /// PCBA改修工单号前缀（编码规则 LG-APS-PCBA-MDP：57+5位序号，1～29999，不重置）
    /// </summary>
    public const string PcbaModificationProdOrderCodeHead = "57";

    /// <summary>
    /// PCBA返工工单号前缀（编码规则 LG-APS-PCBA-RWP：67+5位序号，1～29999，不重置）
    /// </summary>
    public const string PcbaReworkProdOrderCodeHead = "67";

    /// <summary>
    /// 组立返工工单编码规则码（TaktNumberingSeedData / LG-APS-ASSY-RWP）
    /// </summary>
    public const string AssyReworkProdOrderNumberingRuleCode = "LG-APS-ASSY-RWP";

    /// <summary>
    /// 组立/PCBA 类别工单流水位数（5；对齐种子 SequenceLength）
    /// </summary>
    public const int CategoryProdOrderSequenceLength = 5;

    /// <summary>
    /// 组立/PCBA 类别工单序号上限（1～29999；不重置）
    /// </summary>
    public const int CategoryProdOrderSequenceMax = 29999;

    /// <summary>
    /// 组立/PCBA 类别工单号最大长度（前缀2位+5位序号=7；落在 ProdOrderCode Length=12 内）
    /// </summary>
    public const int CategoryProdOrderCodeMaxLength = 7;

    /// <summary>
    /// 组立返工工单号最大长度（同 CategoryProdOrderCodeMaxLength）
    /// </summary>
    public const int AssyReworkProdOrderCodeMaxLength = CategoryProdOrderCodeMaxLength;

    /// <summary>
    /// 是否返工生产类别（RWP）
    /// </summary>
    /// <param name="prodCategory">生产类别 DictValue</param>
    /// <returns>是返工时为 true</returns>
    public static bool IsAssyReworkProdCategory(string? prodCategory)
    {
        return string.Equals(
            prodCategory?.Trim(),
            AssyProdCategoryRework,
            StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 组立返工工单号前缀（64）
    /// </summary>
    /// <returns>前缀</returns>
    public static string BuildAssyReworkProdOrderCodePrefix()
    {
        return AssyReworkProdOrderCodeHead;
    }

    /// <summary>
    /// 组立返工工单号：64 + 5位序号（例 6400001，对齐 LG-APS-ASSY-RWP；序号 1～29999，不重置）
    /// </summary>
    /// <param name="sequence">序号（1～29999）</param>
    /// <returns>工单号</returns>
    /// <exception cref="ArgumentOutOfRangeException">序号不在 1～29999</exception>
    public static string BuildAssyReworkProdOrderCode(int sequence)
    {
        if (sequence < 1 || sequence > CategoryProdOrderSequenceMax)
        {
            throw new ArgumentOutOfRangeException(
                nameof(sequence),
                $"返工工单序号须在 1～{CategoryProdOrderSequenceMax}");
        }
        var code = BuildAssyReworkProdOrderCodePrefix()
            + sequence.ToString("D" + CategoryProdOrderSequenceLength.ToString(CultureInfo.InvariantCulture));
        if (code.Length > AssyReworkProdOrderCodeMaxLength)
        {
            throw new InvalidOperationException("返工工单号超过最大长度 7");
        }
        return code;
    }

    /// <summary>
    /// 从组立返工工单号解析序号；非 64 前缀、超上限或解析失败返回 0
    /// </summary>
    /// <param name="prodOrderCode">工单号</param>
    /// <returns>序号；无法解析为 0</returns>
    public static int TryParseAssyReworkProdOrderSequence(string? prodOrderCode)
    {
        var code = prodOrderCode?.Trim() ?? string.Empty;
        var prefix = BuildAssyReworkProdOrderCodePrefix();
        if (code.Length != AssyReworkProdOrderCodeMaxLength
            || !code.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return 0;
        }
        if (!int.TryParse(code.AsSpan(prefix.Length), out var sequence)
            || sequence < 1
            || sequence > CategoryProdOrderSequenceMax)
        {
            return 0;
        }
        return sequence;
    }

    /// <summary>
    /// 机种去掉连接符「-」（返工序列号/批次用）
    /// </summary>
    /// <param name="modelCode">机种</param>
    /// <returns>去连接符后的机种</returns>
    public static string StripAssyReworkModelConnectors(string? modelCode)
    {
        return (modelCode ?? string.Empty).Replace("-", string.Empty, StringComparison.Ordinal).Trim();
    }

    /// <summary>
    /// 返工批次月份码：1～9=数字；10=X 11=Y 12=Z
    /// </summary>
    /// <param name="month">月份 1～12</param>
    /// <returns>月份码；非法月份为空</returns>
    public static string BuildAssyReworkMonthCode(int month)
    {
        return month switch
        {
            >= 1 and <= 9 => month.ToString(CultureInfo.InvariantCulture),
            10 => "X",
            11 => "Y",
            12 => "Z",
            _ => string.Empty,
        };
    }

    /// <summary>
    /// 返工批次：机种去「-」+ yy + 月份码（例 TD-SC2 / 2026-11 → TDSC226Y）
    /// </summary>
    /// <param name="modelCode">机种</param>
    /// <param name="prodDate">生产日期</param>
    /// <returns>批次；机种空则空串</returns>
    public static string BuildAssyReworkProdBatch(string? modelCode, DateTime prodDate)
    {
        var model = StripAssyReworkModelConnectors(modelCode);
        if (model.Length == 0)
        {
            return string.Empty;
        }
        var monthCode = BuildAssyReworkMonthCode(prodDate.Month);
        if (monthCode.Length == 0)
        {
            return string.Empty;
        }
        return model + prodDate.ToString("yy") + monthCode;
    }

    /// <summary>
    /// 返工序列号：机种去「-」+ 001~台数（例 TDSC2001~30）
    /// </summary>
    /// <param name="modelCode">机种</param>
    /// <param name="prodOrderQty">订单台数</param>
    /// <returns>序列号；机种空或台数&lt;1 则空串</returns>
    public static string BuildAssyReworkSerialCode(string? modelCode, decimal prodOrderQty)
    {
        var model = StripAssyReworkModelConnectors(modelCode);
        var qty = (int)decimal.Truncate(prodOrderQty);
        if (model.Length == 0 || qty < 1)
        {
            return string.Empty;
        }
        return model + "001~" + qty.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 是否应将明细标准产能强制为实际产量（达成率 100%）：
    /// 试产/返工/改修/清机一律强制；常规生产仅 MixedProd≠0 时强制
    /// </summary>
    /// <param name="prodCategory">主表生产类别 DictValue</param>
    /// <param name="mixedProd">明细混合生产笔数</param>
    /// <returns>应强制时为 true</returns>
    public static bool ShouldForceAssyStdCapacityEqualProdActualQty(string? prodCategory, int mixedProd)
    {
        var category = prodCategory?.Trim() ?? string.Empty;
        if (string.Equals(category, AssyProdCategoryTrial, StringComparison.OrdinalIgnoreCase)
            || string.Equals(category, AssyProdCategoryRework, StringComparison.OrdinalIgnoreCase)
            || string.Equals(category, AssyProdCategoryModification, StringComparison.OrdinalIgnoreCase)
            || string.Equals(category, AssyProdCategoryCleaning, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }
        if (string.Equals(category, AssyProdCategoryRegular, StringComparison.OrdinalIgnoreCase)
            && mixedProd != 0)
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 标准生产稼动率启用状态（字典 sys_normal_disable=1）
    /// </summary>
    public const int StandardOperationRateStatusEnabled = 1;

    /// <summary>
    /// 标准工时审批通过状态（流程归档 ApprovalStatus=2）
    /// </summary>
    public const int StandardOperationTimeApprovalCompleted = 2;
    /// <summary>
    /// PCBA完成状态：未完成（字典 logistics_manufacturing_pcba_completed_status=0）
    /// </summary>
    public const int PcbaCompletedStatusNotCompleted = 0;

    /// <summary>
    /// PCBA完成状态：部分完成（字典 logistics_manufacturing_pcba_completed_status=1）
    /// </summary>
    public const int PcbaCompletedStatusPartial = 1;

    /// <summary>
    /// PCBA完成状态：已完成（字典 logistics_manufacturing_pcba_completed_status=2）
    /// </summary>
    public const int PcbaCompletedStatusCompleted = 2;

    /// <summary>
    /// 汇总 PCBA 明细当日完成数得到累计完成数（保留 1 位小数）
    /// </summary>
    /// <param name="dailyCompletedQuantities">桶内各明细当日完成数</param>
    /// <returns>累计完成数</returns>
    public static decimal CalculatePcbaTotalCompletedQty(IEnumerable<decimal> dailyCompletedQuantities)
    {
        ArgumentNullException.ThrowIfNull(dailyCompletedQuantities);
        decimal total = 0;
        foreach (var qty in dailyCompletedQuantities)
        {
            total = decimal.Round(total + qty, 1, MidpointRounding.AwayFromZero);
        }
        return total;
    }

    /// <summary>
    /// 按累计完成数与批次数量解析 PCBA 完成状态（字典 logistics_manufacturing_pcba_completed_status）
    /// </summary>
    /// <param name="totalCompletedQty">累计完成数</param>
    /// <param name="batchQty">批次数量</param>
    /// <returns>0=未完成；1=部分完成；2=已完成</returns>
    public static int ResolvePcbaCompletedStatus(decimal totalCompletedQty, decimal batchQty)
    {
        if (totalCompletedQty <= 0)
        {
            return PcbaCompletedStatusNotCompleted;
        }
        if (batchQty > 0 && totalCompletedQty >= batchQty)
        {
            return PcbaCompletedStatusCompleted;
        }
        return PcbaCompletedStatusPartial;
    }

    /// <summary>
    /// 计算达成率（百分比，保留 2 位小数；标准产能为 0 时返回 0）
    /// </summary>
    /// <param name="prodActualQty">实际生产数量</param>
    /// <param name="stdCapacity">标准产能</param>
    /// <returns>达成率(%)</returns>
    public static decimal CalculateAchievementRatePercent(decimal prodActualQty, decimal stdCapacity)
    {
        if (stdCapacity <= 0)
        {
            return 0;
        }
        var rate = prodActualQty / stdCapacity * 100m;
        return Math.Round(rate, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// 生产统计计划台数是否计入该明细标准产能：
    /// ActualMinutes=0 时仅统计生产数量不为 0 的行；ActualMinutes≠0 时一律计入（即使产量为 0）
    /// </summary>
    /// <param name="actualMinutes">实际工时(分钟)</param>
    /// <param name="prodActualQty">实际生产数量</param>
    /// <returns>应计入计划台数时为 true</returns>
    public static bool ShouldIncludeAssyStdCapacityInPlanQty(decimal actualMinutes, decimal prodActualQty)
    {
        return actualMinutes != 0 || prodActualQty != 0;
    }

    /// <summary>
    /// 生产统计计划台数贡献值（不符合计入规则时返回 0；混合生产行的 StdCapacity 已在组立日报录入时写成实际产量）
    /// </summary>
    /// <param name="stdCapacity">明细标准产能</param>
    /// <param name="actualMinutes">实际工时(分钟)</param>
    /// <param name="prodActualQty">实际生产数量</param>
    /// <returns>计入计划台数的标准产能</returns>
    public static decimal ResolveAssyPlanQtyContribution(
        decimal stdCapacity,
        decimal actualMinutes,
        decimal prodActualQty)
    {
        return ShouldIncludeAssyStdCapacityInPlanQty(actualMinutes, prodActualQty) ? stdCapacity : 0;
    }

    /// <summary>
    /// 组立日报明细是否无产量且无报工（投入/实际工时为 0）
    /// </summary>
    /// <param name="prodActualQty">实际生产数量</param>
    /// <param name="confirmMinutes">报工工时(分钟)</param>
    /// <returns>无产量且无报工时为 true</returns>
    public static bool IsAssyDetailWithoutProduction(decimal prodActualQty, decimal confirmMinutes)
    {
        return prodActualQty <= 0 && confirmMinutes <= 0;
    }

    /// <summary>
    /// 组立日报明细是否无产出但有报工工时（需同步生产切换记录）
    /// </summary>
    /// <param name="prodActualQty">实际生产数量</param>
    /// <param name="confirmMinutes">报工工时(分钟)</param>
    /// <returns>无产出且报工工时大于 0 时为 true</returns>
    public static bool IsAssyChangeoverCandidate(decimal prodActualQty, decimal confirmMinutes)
    {
        return prodActualQty <= 0 && confirmMinutes > 0;
    }

    /// <summary>
    /// 计算组立日报明细投入工时（分钟）：无产量且无报工时为 0；报工工时大于 0 时等于报工工时，否则为直接人员×60
    /// </summary>
    /// <param name="directLabor">主表直接人员</param>
    /// <param name="confirmMinutes">报工工时(分钟)</param>
    /// <param name="prodActualQty">实际生产数量</param>
    /// <returns>投入工时(分钟)</returns>
    public static decimal CalculateAssyInputMinutes(int directLabor, decimal confirmMinutes = 0, decimal prodActualQty = 0)
    {
        if (IsAssyDetailWithoutProduction(prodActualQty, confirmMinutes))
        {
            return 0;
        }
        if (confirmMinutes > 0)
        {
            return confirmMinutes;
        }
        return checked(directLabor * 60);
    }

    /// <summary>
    /// 计算组立日报明细实际工时（分钟）：报工工时大于 0 时取报工工时减停线时间，否则取投入工时减停线时间；结果不小于 0；有产量时兜底投入工时减停线时间
    /// </summary>
    /// <param name="inputMinutes">投入工时(分钟)</param>
    /// <param name="confirmMinutes">报工工时(分钟)</param>
    /// <param name="downtimeMinutes">停线时间(分钟)</param>
    /// <param name="prodActualQty">实际生产数量（大于 0 时不允许实际工时为 0 或负数）</param>
    /// <returns>实际工时(分钟)</returns>
    public static decimal CalculateAssyActualMinutes(
        decimal inputMinutes,
        decimal confirmMinutes,
        int downtimeMinutes,
        decimal prodActualQty = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(downtimeMinutes);
        if (IsAssyDetailWithoutProduction(prodActualQty, confirmMinutes))
        {
            return 0;
        }
        var baseMinutes = confirmMinutes > 0 ? confirmMinutes : inputMinutes;
        var actual = baseMinutes - downtimeMinutes;
        if (actual < 0)
        {
            actual = 0;
        }
        if (prodActualQty > 0 && actual <= 0 && inputMinutes > 0)
        {
            actual = inputMinutes - downtimeMinutes;
            if (actual < 0)
            {
                actual = 0;
            }
        }
        return actual;
    }

    /// <summary>
    /// 计算组立日报明细间接工时（分钟）：无产量且无报工时为 0；否则为间接人数×向下取整(实际工时÷直接人数)
    /// </summary>
    /// <param name="indirectLabor">主表间接人员</param>
    /// <param name="directLabor">主表直接人员</param>
    /// <param name="actualMinutes">实际工时(分钟)</param>
    /// <param name="confirmMinutes">报工工时(分钟)</param>
    /// <param name="prodActualQty">实际生产数量</param>
    /// <returns>间接工时(分钟)</returns>
    public static decimal CalculateAssyIndirectMinutes(
        int indirectLabor,
        int directLabor,
        decimal actualMinutes,
        decimal confirmMinutes = 0,
        decimal prodActualQty = 0)
    {
        if (IsAssyDetailWithoutProduction(prodActualQty, confirmMinutes))
        {
            return 0;
        }
        if (indirectLabor <= 0 || directLabor <= 0)
        {
            return 0;
        }
        var perDirectLabor = Math.Floor(actualMinutes / directLabor);
        return checked(indirectLabor * perDirectLabor);
    }

    /// <summary>
    /// 计算组立日报明细标准产能：默认快照主表 StdCapacity；有报工工时时按报工工时÷标准工时×稼动率重算该行
    /// </summary>
    /// <param name="stdMinutes">主表标准工时(分钟)</param>
    /// <param name="masterHourlyStdCapacity">主表小时标准产能（表头 StdCapacity）</param>
    /// <param name="confirmMinutes">报工工时(分钟)</param>
    /// <param name="operationRate">标准生产稼动率（比例或历史百分数）</param>
    /// <param name="prodActualQty">实际生产数量（保留参数，与调用方签名对齐；本公式不参与分支）</param>
    /// <returns>明细标准产能（保留 2 位小数，四舍五入）</returns>
    public static decimal CalculateAssyDetailStdCapacity(
        decimal stdMinutes,
        decimal masterHourlyStdCapacity,
        decimal confirmMinutes,
        decimal operationRate,
        decimal prodActualQty = 0)
    {
        _ = prodActualQty;
        if (confirmMinutes > 0)
        {
            var rateFactor = NormalizeStandardOperationRate(operationRate);
            if (stdMinutes <= 0 || rateFactor <= 0)
            {
                return 0;
            }
            var capacity = confirmMinutes / stdMinutes * rateFactor;
            return Math.Round(capacity, 2, MidpointRounding.AwayFromZero);
        }
        return masterHourlyStdCapacity > 0
            ? Math.Round(masterHourlyStdCapacity, 2, MidpointRounding.AwayFromZero)
            : 0;
    }

    /// <summary>
    /// 根据同班组同生产时段桶内有产量/报工明细总数计算混合生产笔数
    /// </summary>
    /// <param name="activeDetailCount">桶内有产量/报工明细总数（含当前行）</param>
    /// <returns>0=非混合；N≥2 表示同时段共有 N 笔有产量/报工</returns>
    public static int CalculateAssyMixedProdCount(int activeDetailCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(activeDetailCount);
        return activeDetailCount >= 2 ? activeDetailCount : 0;
    }

    /// <summary>
    /// 是否为组立日报固定清洁停线生产时段
    /// </summary>
    /// <param name="timePeriod">生产时段</param>
    /// <returns>是清洁时段时为 true</returns>
    public static bool IsAssyCleaningTimePeriod(string? timePeriod)
    {
        return TaktAssyOutputHeaderTimePeriodConstants.IsCleaningTimePeriod(timePeriod);
    }

    /// <summary>
    /// 计算清洁时段停线时间（分钟）：直接人员×4
    /// </summary>
    /// <param name="directLabor">主表直接人员</param>
    /// <returns>停线时间(分钟)</returns>
    public static int CalculateAssyCleaningDowntimeMinutes(int directLabor)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(directLabor);
        return checked(directLabor * TaktAssyOutputHeaderTimePeriodConstants.CleaningDowntimeMinutesPerDirectLabor);
    }

    /// <summary>
    /// 组立混合生产桶备注：同生产时段多笔报工时写入「工单号-生产时段」，多项以中文逗号分隔
    /// </summary>
    /// <param name="bucketEntries">桶内各明细的工单号与生产时段</param>
    /// <returns>混合生产备注；不足 2 笔时返回空串</returns>
    public static string BuildAssyMixedProdBucketRemark(IEnumerable<(string ProdOrderCode, string TimePeriod)> bucketEntries)
    {
        ArgumentNullException.ThrowIfNull(bucketEntries);
        var tokens = bucketEntries
            .Select(entry =>
            {
                var orderCode = entry.ProdOrderCode?.Trim() ?? string.Empty;
                var timePeriod = entry.TimePeriod?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(orderCode) || string.IsNullOrEmpty(timePeriod))
                {
                    return string.Empty;
                }
                return $"{orderCode}-{timePeriod}";
            })
            .Where(token => !string.IsNullOrEmpty(token))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(token => token, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return tokens.Count > 1 ? string.Join('，', tokens) : string.Empty;
    }

    /// <summary>
    /// 判断备注是否为组立混合生产自动备注（格式：工单号-生产时段，多项以中文逗号分隔）
    /// </summary>
    /// <param name="remark">备注</param>
    /// <returns>符合自动备注格式时为 true</returns>
    public static bool IsAssyMixedProdAutoRemark(string? remark)
    {
        if (string.IsNullOrWhiteSpace(remark))
        {
            return false;
        }
        var segments = remark.Split('，', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (segments.Length == 0)
        {
            return false;
        }
        foreach (var segment in segments)
        {
            var separatorIndex = segment.LastIndexOf('-');
            if (separatorIndex <= 0 || separatorIndex >= segment.Length - 1)
            {
                return false;
            }
            var timePeriod = segment[(separatorIndex + 1)..];
            if (!timePeriod.Contains('~', StringComparison.Ordinal))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// 将标准生产稼动率规范为比例（0.85=85%）；历史百分数存值（如 85）自动除以 100
    /// </summary>
    /// <param name="operationRate">稼动率（比例或历史百分数）</param>
    /// <returns>比例值</returns>
    public static decimal NormalizeStandardOperationRate(decimal operationRate)
    {
        if (operationRate <= 0)
        {
            return 0;
        }
        return operationRate > 1m ? operationRate / 100m : operationRate;
    }

    /// <summary>
    /// 计算组立日报小时标准产能：DirectLabor×60÷StdMinutes×稼动率比例；标准工时为 0 或稼动率为 0 时返回 0
    /// </summary>
    /// <param name="directLabor">直接人员</param>
    /// <param name="stdMinutes">标准工时(分钟)</param>
    /// <param name="operationRate">标准生产稼动率（比例，如 0.85 表示 85%）</param>
    /// <returns>标准产能（小时产能，保留 2 位小数，四舍五入）</returns>
    public static decimal CalculateAssyStdCapacity(int directLabor, decimal stdMinutes, decimal operationRate)
    {
        var rateFactor = NormalizeStandardOperationRate(operationRate);
        if (directLabor <= 0 || stdMinutes <= 0 || rateFactor <= 0)
        {
            return 0;
        }
        var capacity = directLabor * 60m / stdMinutes * rateFactor;
        return Math.Round(capacity, 2, MidpointRounding.AwayFromZero);
    }
}
