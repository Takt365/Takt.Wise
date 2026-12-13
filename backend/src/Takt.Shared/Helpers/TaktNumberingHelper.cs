// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Shared.Helpers
// 文件名称：TaktNumberingHelper.cs
// 创建时间：2025-01-20
// 创建人：Takt365(Cursor AI)
// 功能描述：编码规则归一化、段配置、业务编码拼接与流水计算（无 I/O；与 TaktNumberingService / TaktNumberingGenerator 一致）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Shared.Exceptions;
using Takt.Shared.Models;

namespace Takt.Shared.Helpers;

/// <summary>
/// 编码规则辅助（DateFormat/ResetPeriod 对齐、段配置、编码拼接与流水计算）
/// </summary>
public static class TaktNumberingHelper
{
    private static readonly string[] DefaultSegmentKeys =
    {
        "CompanyCode",
        "DeptCode",
        "PrefixCode",
        "DateSequence",
    };

    private const string DefaultSegmentsDescription =
        "segments:CompanyCode,DeptCode,PrefixCode,DateSequence";

    private const string SegmentsCompanyLevelDescription =
        "segments:CompanyCode,PrefixCode,DateSequence";

    private const string SegmentsCompanyNoDateDescription =
        "segments:CompanyCode,PrefixCode,Sequence";

    private const string SegmentsWithDepartmentNoDateDescription =
        "segments:CompanyCode,DeptCode,PrefixCode,Sequence";

    /// <summary>
    /// 归一化日期格式键（none/空 → none；其余去空白）
    /// </summary>
    /// <param name="dateFormat">日期格式</param>
    /// <returns>归一化键</returns>
    public static string NormalizeDateFormatKey(string? dateFormat)
    {
        if (string.IsNullOrWhiteSpace(dateFormat))
        {
            return "none";
        }
        var trimmed = dateFormat.Trim();
        return trimmed.Equals("none", StringComparison.OrdinalIgnoreCase) ? "none" : trimmed;
    }

    /// <summary>
    /// 归一化重置周期（字典 sys_reset_period：None|Annually|Quarterly|Weekly|Monthly|Daily；兼容 legacy）
    /// </summary>
    /// <param name="resetPeriod">重置周期</param>
    /// <returns>标准值 None/Annually/Quarterly/Weekly/Monthly/Daily</returns>
    public static string NormalizeResetPeriod(string? resetPeriod)
    {
        if (string.IsNullOrWhiteSpace(resetPeriod))
        {
            return "None";
        }
        return resetPeriod.Trim().ToLowerInvariant() switch
        {
            "none" => "None",
            "annually" or "year" or "yearly" => "Annually",
            "monthly" or "month" => "Monthly",
            "weekly" or "week" => "Weekly",
            "quarterly" or "quarter" => "Quarterly",
            "daily" or "day" => "Daily",
            // 已废弃 hour：按日重置
            "hour" or "hourly" or "minutely" or "minute" => "Daily",
            _ => resetPeriod.Trim(),
        };
    }

    /// <summary>
    /// 归一化并迁移已废弃的日期格式（yyyyMMddHHmm → yyyyMMddHH）
    /// </summary>
    /// <param name="dateFormat">日期格式</param>
    /// <returns>none 时为 null；否则为支持的格式键</returns>
    public static string? NormalizeSupportedDateFormat(string? dateFormat)
    {
        if (string.IsNullOrWhiteSpace(dateFormat))
        {
            return null;
        }
        var trimmed = dateFormat.Trim();
        if (trimmed.Equals("none", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }
        if (trimmed.Equals("yyyyMMddHHmm", StringComparison.OrdinalIgnoreCase))
        {
            return "yyyyMMddHH";
        }
        return trimmed;
    }

    /// <summary>
    /// 根据 DateFormat 解析与之匹配的重置周期
    /// </summary>
    /// <param name="dateFormat">日期格式</param>
    /// <param name="resetPeriod">匹配的重置周期</param>
    /// <returns>是否支持该日期格式</returns>
    public static bool TryResolveRequiredResetPeriod(string? dateFormat, out string resetPeriod)
    {
        resetPeriod = "None";
        var formatKey = NormalizeSupportedDateFormat(dateFormat);
        if (formatKey == null)
        {
            return Assign("None", out resetPeriod);
        }
        return formatKey.ToLowerInvariant() switch
        {
            "yyyy" => Assign("Annually", out resetPeriod),
            "yyyyq" => Assign("Quarterly", out resetPeriod),
            "yyyyww" => Assign("Weekly", out resetPeriod),
            "yyyywwmw" => Assign("Weekly", out resetPeriod),
            "yyyyMM" => Assign("Monthly", out resetPeriod),
            "yyyymm" => Assign("Monthly", out resetPeriod),
            "yyyyMMdd" => Assign("Daily", out resetPeriod),
            "yyyymmdd" => Assign("Daily", out resetPeriod),
            // 年月日时无独立 Hour 字典项，按日重置
            "yyyyMMddHH" => Assign("Daily", out resetPeriod),
            "yyyymmddhh" => Assign("Daily", out resetPeriod),
            _ => false,
        };
    }

    /// <summary>
    /// 根据 DateFormat 返回必须使用的重置周期
    /// </summary>
    /// <param name="dateFormat">日期格式</param>
    /// <returns>重置周期</returns>
    /// <exception cref="ArgumentException">不支持的日期格式</exception>
    public static string ResolveRequiredResetPeriod(string? dateFormat)
    {
        if (!TryResolveRequiredResetPeriod(dateFormat, out var resetPeriod))
        {
            throw new ArgumentException($"不支持的日期格式: {dateFormat}", nameof(dateFormat));
        }
        return resetPeriod;
    }

    /// <summary>
    /// 重置周期是否与 DateFormat 粒度匹配
    /// </summary>
    /// <param name="dateFormat">日期格式</param>
    /// <param name="resetPeriod">重置周期</param>
    /// <returns>是否匹配</returns>
    public static bool IsResetPeriodMatched(string? dateFormat, string? resetPeriod)
    {
        if (!TryResolveRequiredResetPeriod(dateFormat, out var required))
        {
            return false;
        }
        return string.Equals(NormalizeResetPeriod(resetPeriod), required, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 归一化单据类型：菜单 Id（全数字）原样返回；兼容旧版数字领域码 → 领域名（遗留数据）
    /// </summary>
    /// <param name="documentType">菜单 Id、业务领域或旧版数字</param>
    /// <returns>标准 DocumentType（优先菜单 Id）</returns>
    public static string NormalizeDocumentType(string? documentType)
    {
        if (string.IsNullOrWhiteSpace(documentType))
        {
            return string.Empty;
        }
        var trimmed = documentType.Trim();
        // 菜单 Id（雪花/长数字）不作旧版领域映射
        if (trimmed.Length > 2 && trimmed.All(char.IsDigit))
        {
            return trimmed;
        }
        if (int.TryParse(trimmed, out var legacyCode))
        {
            return legacyCode switch
            {
                1 or 9 => "Foundation",
                2 => "Routine",
                3 => "Accounting",
                4 => "Logistics",
                5 => "HumanResource",
                6 => "Identity",
                7 => "Workflow",
                8 => "Code",
                _ => string.Empty,
            };
        }
        return trimmed;
    }

    /// <summary>
    /// 归一化编码段键（兼容旧版 Prefix/Suffix 段名）
    /// </summary>
    /// <param name="segmentKey">段键</param>
    /// <returns>标准段名</returns>
    public static string NormalizeSegmentKey(string segmentKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(segmentKey);
        if (segmentKey.Equals("Prefix", StringComparison.OrdinalIgnoreCase))
        {
            return "PrefixCode";
        }
        if (segmentKey.Equals("Suffix", StringComparison.OrdinalIgnoreCase))
        {
            return "SuffixCode";
        }
        return segmentKey.Trim();
    }

    /// <summary>
    /// 归一化 segments 描述中的段名（Prefix → PrefixCode）
    /// </summary>
    /// <param name="description">Description 字段</param>
    /// <returns>归一化后的段配置</returns>
    public static string NormalizeSegmentDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return description ?? string.Empty;
        }
        var text = description.Trim();
        if (!text.StartsWith("segments:", StringComparison.OrdinalIgnoreCase))
        {
            return text;
        }
        const string marker = "segments:";
        var body = text[marker.Length..];
        var keys = body.Split(new[] { ',', '|', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (keys.Length == 0)
        {
            return text;
        }
        return marker + string.Join(",", keys.Select(NormalizeSegmentKey));
    }

    /// <summary>
    /// 规范化编码规则快照默认值
    /// </summary>
    /// <param name="rule">编码规则快照</param>
    public static void NormalizeNumberingModel(TaktNumberingModel rule)
    {
        if (rule.SequenceLength <= 0)
        {
            rule.SequenceLength = 6;
        }
        if (rule.SequenceStep <= 0)
        {
            rule.SequenceStep = 1;
        }
        if (string.IsNullOrWhiteSpace(rule.ResetPeriod))
        {
            rule.ResetPeriod = "None";
        }
        if (string.Equals(rule.DateFormat?.Trim(), "none", StringComparison.OrdinalIgnoreCase))
        {
            rule.DateFormat = null;
        }
        else
        {
            rule.DateFormat = NormalizeSupportedDateFormat(rule.DateFormat);
        }
        if (TryResolveRequiredResetPeriod(rule.DateFormat, out var requiredResetPeriod))
        {
            rule.ResetPeriod = requiredResetPeriod;
        }
        else
        {
            rule.ResetPeriod = NormalizeResetPeriod(rule.ResetPeriod);
        }
        rule.Description = NormalizeSegmentDescription(
            ResolveEffectiveSegmentDescription(rule.Description));
        rule.DocumentType = NormalizeDocumentType(rule.DocumentType);
        if (rule.Separator == null)
        {
            rule.Separator = "-";
        }
        else if (rule.Separator.Length > 0 && string.IsNullOrWhiteSpace(rule.Separator))
        {
            rule.Separator = "-";
        }
    }

    /// <summary>
    /// 按编码规则拼接业务编码
    /// </summary>
    /// <param name="rule">编码规则快照</param>
    /// <param name="sequence">流水号</param>
    /// <param name="referenceTime">参考时间</param>
    /// <returns>业务编码</returns>
    public static string FormatBusinessCode(TaktNumberingModel rule, long sequence, DateTime? referenceTime = null)
    {
        if (sequence < 0)
        {
            throw new TaktBusinessException("流水号不能小于 0");
        }
        var time = referenceTime ?? DateTime.Now;
        var length = rule.SequenceLength <= 0 ? 6 : rule.SequenceLength;
        var separator = rule.Separator == null
            ? "-"
            : (rule.Separator.Length == 0 ? string.Empty : (string.IsNullOrWhiteSpace(rule.Separator) ? "-" : rule.Separator.Trim()));
        var parts = new List<string>();
        foreach (var segmentKey in ResolveSegmentKeys(rule))
        {
            var part = ResolveSegmentValue(rule, segmentKey, sequence, length, time);
            if (!string.IsNullOrWhiteSpace(part))
            {
                parts.Add(part);
            }
        }
        var code = string.IsNullOrEmpty(separator)
            ? string.Concat(parts)
            : string.Join(separator, parts);
        var suffixCode = rule.SuffixCode?.Trim();
        if (!string.IsNullOrWhiteSpace(suffixCode))
        {
            code += suffixCode.StartsWith(separator, StringComparison.Ordinal) ? suffixCode : suffixCode;
        }
        return code;
    }

    /// <summary>
    /// 从业务表已有编码解析最大已占用流水（可按当前日期段过滤；无数据返回 0）
    /// </summary>
    /// <param name="codes">业务表编码集合</param>
    /// <param name="sequenceLength">流水位数</param>
    /// <param name="separator">分隔符</param>
    /// <param name="dateFormat">日期格式（有值时只统计含当前日期段的编码）</param>
    /// <param name="referenceTime">参考时间</param>
    /// <returns>最大已占用流水；无有效编码为 0</returns>
    public static long ResolveMaxSequenceFromBusinessCodes(
        IEnumerable<string?>? codes,
        int sequenceLength,
        string? separator,
        string? dateFormat = null,
        DateTime? referenceTime = null)
    {
        if (codes == null)
        {
            return 0;
        }
        var datePart = string.IsNullOrWhiteSpace(dateFormat)
            ? null
            : FormatDateSegment(dateFormat, referenceTime ?? DateTime.Now);
        long max = 0;
        foreach (var raw in codes)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                continue;
            }
            var code = raw.Trim();
            if (!string.IsNullOrEmpty(datePart)
                && code.IndexOf(datePart, StringComparison.Ordinal) < 0)
            {
                continue;
            }
            if (TryParseSequenceFromBusinessCode(code, sequenceLength, separator, out var seq)
                && seq > max)
            {
                max = seq;
            }
        }
        return max;
    }

    /// <summary>
    /// 计算预览用下一个流水号（不持久化；仅业务表 max，空则为 SequenceStep）
    /// </summary>
    /// <param name="rule">编码规则快照</param>
    /// <param name="now">当前时间</param>
    /// <param name="businessMaxSequence">业务表最大已占用流水；空/0 → 下一号为 SequenceStep（通常 1）</param>
    /// <returns>预览流水号</returns>
    public static long ComputePreviewSequence(
        TaktNumberingModel rule,
        DateTime now,
        long businessMaxSequence = 0)
    {
        var step = rule.SequenceStep <= 0 ? 1 : rule.SequenceStep;
        return checked(Math.Max(0L, businessMaxSequence) + step);
    }

    /// <summary>
    /// 解析创建/导入时的起始编码样例
    /// </summary>
    /// <param name="rule">编码规则快照</param>
    /// <param name="startingNumberInput">起始编码输入</param>
    /// <param name="autoGenerateWhenEmpty">为空时是否自动生成</param>
    /// <returns>起始编码样例</returns>
    public static string ResolveStartingNumberOnCreate(
        TaktNumberingModel rule,
        string? startingNumberInput,
        bool autoGenerateWhenEmpty)
    {
        var now = DateTime.Now;
        if (string.IsNullOrWhiteSpace(startingNumberInput))
        {
            if (!autoGenerateWhenEmpty)
            {
                throw new TaktBusinessException("起始编码不能为空");
            }
            return BuildInitialStartingNumber(rule, now);
        }
        var startingNumber = startingNumberInput.Trim();
        if (!TryParseSequenceFromBusinessCode(
                startingNumber,
                rule.SequenceLength,
                rule.Separator,
                out _))
        {
            throw new TaktBusinessException("起始编码末段须为有效流水号");
        }
        return startingNumber;
    }

    /// <summary>
    /// 按规则生成初始起始编码样例（业务表为空时的首号，流水=SequenceStep）
    /// </summary>
    /// <param name="rule">编码规则快照</param>
    /// <param name="referenceTime">参考时间</param>
    /// <returns>起始编码样例</returns>
    public static string BuildInitialStartingNumber(
        TaktNumberingModel rule,
        DateTime referenceTime)
    {
        var step = rule.SequenceStep <= 0 ? 1 : rule.SequenceStep;
        return FormatBusinessCode(rule, step, referenceTime);
    }

    /// <summary>
    /// 按业务表最大已占用流水生成下一编码（max=0 → 发出 SequenceStep，通常为 1）
    /// </summary>
    /// <param name="rule">编码规则快照（段配置/步长）</param>
    /// <param name="now">当前时间</param>
    /// <param name="businessMaxSequence">业务表最大已占用流水；无数据传 0</param>
    /// <returns>业务编码与本次发出流水</returns>
    public static (string BusinessCode, long IssuedSequence) BuildNextBusinessCode(
        TaktNumberingModel rule,
        DateTime now,
        long businessMaxSequence = 0)
    {
        var step = rule.SequenceStep <= 0 ? 1 : rule.SequenceStep;
        var issueSequence = checked(Math.Max(0L, businessMaxSequence) + step);
        var length = rule.SequenceLength <= 0 ? 6 : rule.SequenceLength;
        if (issueSequence > MaxSequenceValue(length))
        {
            throw new TaktBusinessException($"流水号已用尽，最大为 {new string('9', length)}");
        }
        var code = FormatBusinessCode(rule, issueSequence, now);
        return (code, issueSequence);
    }

    /// <summary>
    /// 从业务编码解析流水号（取分隔后末段；若日期与流水粘连如 2026000001，则取末 SequenceLength 位）
    /// </summary>
    /// <param name="businessCode">业务编码</param>
    /// <param name="sequenceLength">流水位数</param>
    /// <param name="separator">分隔符</param>
    /// <param name="sequence">解析出的流水号</param>
    /// <returns>是否解析成功</returns>
    public static bool TryParseSequenceFromBusinessCode(
        string businessCode,
        int sequenceLength,
        string? separator,
        out long sequence)
    {
        sequence = 0;
        if (string.IsNullOrWhiteSpace(businessCode))
        {
            return false;
        }
        var trimmed = businessCode.Trim();
        var lastSegment = trimmed;
        var sep = separator?.Trim();
        if (!string.IsNullOrEmpty(sep) && sep.Length == 1)
        {
            var idx = trimmed.LastIndexOf(sep[0]);
            if (idx >= 0)
            {
                lastSegment = trimmed[(idx + 1)..];
            }
        }
        else
        {
            var lastSeparator = Math.Max(trimmed.LastIndexOf('-'), trimmed.LastIndexOf('_'));
            lastSegment = lastSeparator >= 0 ? trimmed[(lastSeparator + 1)..] : trimmed;
        }
        if (string.IsNullOrWhiteSpace(lastSegment))
        {
            return false;
        }
        for (var i = 0; i < lastSegment.Length; i++)
        {
            if (!char.IsDigit(lastSegment[i]))
            {
                return false;
            }
        }
        // 日期+流水粘连（如 yyyy + 000001 → 2026000001）：只取末尾流水位数
        var digits = lastSegment;
        if (sequenceLength > 0 && digits.Length > sequenceLength)
        {
            digits = digits[^sequenceLength..];
        }
        if (digits.Length > 18)
        {
            return false;
        }
        if (!long.TryParse(digits, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var parsed)
            || parsed < 0)
        {
            return false;
        }
        sequence = parsed;
        return true;
    }

    /// <summary>
    /// 流水位数对应的最大流水（10 位为 9999999999）
    /// </summary>
    /// <param name="sequenceLength">流水位数</param>
    /// <returns>该位数的最大流水</returns>
    private static long MaxSequenceValue(int sequenceLength)
    {
        if (sequenceLength <= 0 || sequenceLength > 18)
        {
            throw new TaktBusinessException("流水位数无效");
        }
        long max = 0;
        for (var i = 0; i < sequenceLength; i++)
        {
            max = checked(max * 10 + 9);
        }
        return max;
    }

    private static bool Assign(string value, out string resetPeriod)
    {
        resetPeriod = value;
        return true;
    }

    private static bool ShouldResetSequence(string resetPeriod, DateTime? lastUpdatedAt, DateTime now)
    {
        var period = NormalizeResetPeriod(resetPeriod).ToLowerInvariant();
        if (period == "none" || !lastUpdatedAt.HasValue)
        {
            return false;
        }
        var last = lastUpdatedAt.Value;
        return period switch
        {
            "daily" or "day" => last.Date < now.Date,
            "weekly" or "week" => FormatYearWeek(last) != FormatYearWeek(now),
            "quarterly" or "quarter" => FormatYearQuarter(last) != FormatYearQuarter(now),
            "monthly" or "month" => last.Year < now.Year || (last.Year == now.Year && last.Month < now.Month),
            "annually" or "year" or "yearly" => last.Year < now.Year,
            _ => false,
        };
    }

    private static IReadOnlyList<string> ResolveSegmentKeys(TaktNumberingModel rule)
    {
        var fromDescription = TryParseSegmentKeysFromDescription(ResolveEffectiveSegmentDescription(rule.Description));
        return fromDescription ?? DefaultSegmentKeys;
    }

    private static string? ResolveSegmentValue(
        TaktNumberingModel rule,
        string segmentKey,
        long sequence,
        int sequenceLength,
        DateTime time)
    {
        if (segmentKey.Equals("Sequence", StringComparison.OrdinalIgnoreCase))
        {
            return sequence.ToString().PadLeft(sequenceLength, '0');
        }
        if (segmentKey.Equals("DateSequence", StringComparison.OrdinalIgnoreCase))
        {
            var datePart = FormatDateSegment(rule.DateFormat, time);
            var seqPart = sequence.ToString().PadLeft(sequenceLength, '0');
            var combined = string.Concat(datePart, seqPart);
            return string.IsNullOrWhiteSpace(combined) ? null : combined;
        }
        if (segmentKey.Equals("DateFormat", StringComparison.OrdinalIgnoreCase))
        {
            return FormatDateSegment(rule.DateFormat, time);
        }
        if (segmentKey.Equals("CompanyCode", StringComparison.OrdinalIgnoreCase)
            || segmentKey.Equals("CompanyShortName", StringComparison.OrdinalIgnoreCase))
        {
            // 业务编码公司段：优先当前公司简称，无简称时回退公司代码
            var text = !string.IsNullOrWhiteSpace(rule.CompanyShortName)
                ? rule.CompanyShortName.Trim()
                : rule.CompanyCode?.Trim();
            return string.IsNullOrWhiteSpace(text) ? null : text;
        }
        if (segmentKey.Equals("DeptCode", StringComparison.OrdinalIgnoreCase)
            || segmentKey.Equals("DepartmentCode", StringComparison.OrdinalIgnoreCase))
        {
            var text = rule.DeptCode?.Trim();
            return string.IsNullOrWhiteSpace(text) ? null : text;
        }
        if (segmentKey.Equals("PrefixCode", StringComparison.OrdinalIgnoreCase)
            || segmentKey.Equals("Prefix", StringComparison.OrdinalIgnoreCase))
        {
            var text = rule.PrefixCode?.Trim();
            return string.IsNullOrWhiteSpace(text) ? null : TrimTrailingSeparators(text);
        }
        if (segmentKey.Equals("DocumentType", StringComparison.OrdinalIgnoreCase))
        {
            var text = rule.DocumentType?.Trim();
            return string.IsNullOrWhiteSpace(text) ? null : text;
        }
        return null;
    }

    private static string ResolveEffectiveSegmentDescription(string? description)
    {
        var text = description?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(text)
            || !text.StartsWith("segments:", StringComparison.OrdinalIgnoreCase))
        {
            return DefaultSegmentsDescription;
        }
        var body = text["segments:".Length..];
        var isLegacy = body.Contains("DocumentType", StringComparison.OrdinalIgnoreCase)
            || body.Contains("DateFormat,Sequence", StringComparison.OrdinalIgnoreCase);
        if (!isLegacy)
        {
            return text;
        }
        var hasDepartment = body.Contains("DeptCode", StringComparison.OrdinalIgnoreCase)
            || body.Contains("DepartmentCode", StringComparison.OrdinalIgnoreCase);
        var hasDate = body.Contains("DateFormat", StringComparison.OrdinalIgnoreCase)
            || body.Contains("DateSequence", StringComparison.OrdinalIgnoreCase);
        if (hasDepartment)
        {
            return hasDate ? DefaultSegmentsDescription : SegmentsWithDepartmentNoDateDescription;
        }
        return hasDate ? SegmentsCompanyLevelDescription : SegmentsCompanyNoDateDescription;
    }

    private static string[]? TryParseSegmentKeysFromDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return null;
        }
        var text = description.Trim();
        const string prefix = "segments:";
        if (!text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }
        var body = text[prefix.Length..].Trim();
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }
        var keys = body.Split(new[] { ',', '|', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return keys.Length == 0 ? null : keys;
    }

    private static string FormatDateSegment(string? dateFormat, DateTime time)
    {
        if (string.IsNullOrWhiteSpace(dateFormat)
            || dateFormat.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
        {
            return string.Empty;
        }
        return dateFormat.Trim().ToLowerInvariant() switch
        {
            "yyyy" => time.ToString("yyyy"),
            "yyyyq" => FormatYearQuarter(time),
            "yyyyww" => FormatYearWeek(time),
            "yyyywwmw" => FormatYearWeekMonthWeek(time),
            "yyyymm" => time.ToString("yyyyMM"),
            "yyyymmdd" => time.ToString("yyyyMMdd"),
            "yyyymmddhh" => time.ToString("yyyyMMddHH"),
            _ => time.ToString(dateFormat.Trim()),
        };
    }

    /// <summary>
    /// 自然年加一位季度（1～4；如 20264 表示 2026 年第 4 季）
    /// </summary>
    /// <param name="time">参考时间</param>
    /// <returns>yyyy + 一位季度</returns>
    public static string FormatYearQuarter(DateTime time)
    {
        var quarter = (time.Month - 1) / 3 + 1;
        return $"{time.Year:0000}{quarter}";
    }

    /// <summary>
    /// 自然年加两位周次（ISO 周，周一为一周之始；如 202648）
    /// </summary>
    /// <param name="time">参考时间</param>
    /// <returns>yyyy + 两位周次</returns>
    public static string FormatYearWeek(DateTime time)
    {
        var (year, week) = GetIsoYearWeek(time);
        return $"{year:0000}{week:00}";
    }

    /// <summary>
    /// 自然年 + 两位年内周次 + 两位月内周次（如 20264804）。
    /// 年内周次为 ISO 周。月内周次取该周周四的日历日：1～7 为 01，8～14 为 02，15～21 为 03，22～28 为 04，29～31 为 05。
    /// 同一周内任意一天得到同一编码。2026 年第 48 周的周四是 11 月 26 日，11 月 24 日也在这一周，属月内第 4 周。
    /// </summary>
    /// <param name="time">参考时间</param>
    /// <returns>yyyy + 两位年内周次 + 两位月内周次</returns>
    public static string FormatYearWeekMonthWeek(DateTime time)
    {
        var thursday = GetIsoWeekThursday(time);
        var (year, week) = GetIsoYearWeek(thursday);
        var monthWeek = (thursday.Day - 1) / 7 + 1;
        return $"{year:0000}{week:00}{monthWeek:00}";
    }

    /// <summary>
    /// 该日所在 ISO 周的周四（周次与周年都由周四决定）
    /// </summary>
    /// <param name="time">参考时间</param>
    /// <returns>周四的日期</returns>
    private static DateTime GetIsoWeekThursday(DateTime time)
    {
        var date = time.Date;
        var day = date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;
        return date.AddDays(4 - day);
    }

    /// <summary>
    /// ISO 周年与周次（周四所在自然年；周次 1～53）
    /// </summary>
    /// <param name="time">参考时间</param>
    /// <returns>周年与周次</returns>
    public static (int Year, int Week) GetIsoYearWeek(DateTime time)
    {
        var thursday = GetIsoWeekThursday(time);
        var year = thursday.Year;
        var yearStart = new DateTime(year, 1, 1);
        var yearStartDay = yearStart.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)yearStart.DayOfWeek;
        var firstThursday = yearStart.AddDays(4 - yearStartDay);
        var week = (thursday - firstThursday).Days / 7 + 1;
        return (year, week);
    }

    private static string TrimTrailingSeparators(string value)
    {
        return value.TrimEnd('-', '_', '/', ' ');
    }
}
