// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.Application.Services.Logistics.Manufacturing.Bom
// 文件名称：TaktBomMaterialCostService.cs
// 创建时间：2026-11-18
// 创建人：Takt365(Cursor AI)
// 功能描述：材料成本机种选项、联动产品选项与 BOM 树
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Application.Dtos.Logistics.Manufacturing.Bom;
using Takt.Domain.Entities.Logistics.Manufacturing.Bom;
using Takt.Domain.Entities.Logistics.Materials;
using Takt.Domain.Interfaces;
using Takt.Domain.Repositories;
using Takt.Shared.Helpers;
using Takt.Shared.Models.Logistics.Manufacturing;
using Takt.Shared.Options;

namespace Takt.Application.Services.Logistics.Manufacturing.Bom;

/// <summary>
/// 材料成本机种、产品与 BOM 树。数据来自成本头与成本明细，不走分析页的期间必填选项。
/// </summary>
public class TaktBomMaterialCostService : TaktServiceBase, ITaktBomMaterialCostService
{
    private readonly ITaktCompanyRepository<TaktBomMaterialCostHeader> _headerRepository;
    private readonly ITaktCompanyRepository<TaktBomMaterialCostLine> _lineRepository;
    private readonly ITaktTenantRepository<TaktModelDestination> _modelDestinationRepository;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="headerRepository">材料成本头</param>
    /// <param name="lineRepository">材料成本明细</param>
    /// <param name="modelDestinationRepository">机种名称</param>
    /// <param name="userContext">用户上下文</param>
    /// <param name="localizationService">本地化</param>
    public TaktBomMaterialCostService(
        ITaktCompanyRepository<TaktBomMaterialCostHeader> headerRepository,
        ITaktCompanyRepository<TaktBomMaterialCostLine> lineRepository,
        ITaktTenantRepository<TaktModelDestination> modelDestinationRepository,
        ITaktUserContext? userContext = null,
        ITaktLocalizationService? localizationService = null)
        : base(userContext, localizationService)
    {
        _headerRepository = headerRepository;
        _lineRepository = lineRepository;
        _modelDestinationRepository = modelDestinationRepository;
    }

    /// <summary>
    /// 机种选项
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="keyword">编码或名称</param>
    /// <returns>机种选项</returns>
    public async Task<List<TaktSelectOption>> GetBomMaterialCostModelOptionsAsync(string? plantCode = null, string? keyword = null)
    {
        var window = await ResolveBomMaterialCostOptionMonthAsync(plantCode);
        if (window == null)
        {
            return [];
        }
        var headers = await LoadWindowHeadersAsync(plantCode!.Trim(), window, null, null);
        var names = await BuildModelNameLookupAsync();
        var kw = keyword?.Trim();
        return headers
            .Where(x => !string.IsNullOrWhiteSpace(x.ModelCode))
            .GroupBy(x => x.ModelCode.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(g =>
            {
                var code = g.Key;
                names.TryGetValue(code, out var name);
                name = string.IsNullOrWhiteSpace(name) ? code : name.Trim();
                return (Code: code, Name: name);
            })
            .Where(x => string.IsNullOrEmpty(kw)
                || x.Code.Contains(kw, StringComparison.OrdinalIgnoreCase)
                || x.Name.Contains(kw, StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.Code, StringComparer.Ordinal)
            .Select(x => new TaktSelectOption
            {
                DictValue = x.Code,
                DictLabel = string.Equals(x.Name, x.Code, StringComparison.OrdinalIgnoreCase) ? x.Code : $"{x.Code} {x.Name}",
                ExtValue = window.PeriodCode,
                ExtLabel = x.Name,
            })
            .ToList();
    }

    /// <summary>
    /// 产品选项（未选机种时为空）
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="modelCode">机种</param>
    /// <param name="keyword">编码或描述</param>
    /// <returns>产品选项</returns>
    public async Task<List<TaktSelectOption>> GetBomMaterialCostProductOptionsAsync(string? plantCode = null, string? modelCode = null, string? keyword = null)
    {
        var model = modelCode?.Trim() ?? string.Empty;
        if (model.Length == 0)
        {
            return [];
        }
        var window = await ResolveBomMaterialCostOptionMonthAsync(plantCode, model);
        if (window == null)
        {
            return [];
        }
        var headers = await LoadWindowHeadersAsync(plantCode!.Trim(), window, model, null);
        var kw = keyword?.Trim();
        return headers
            .Where(x => !string.IsNullOrWhiteSpace(x.ProductCode))
            .GroupBy(x => x.ProductCode.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(g => g.OrderByDescending(x => x.CostingDate).ThenBy(x => x.Id).First())
            .Where(x =>
            {
                if (string.IsNullOrEmpty(kw))
                {
                    return true;
                }
                var description = x.ProductDescription?.Trim() ?? string.Empty;
                return x.ProductCode.Contains(kw, StringComparison.OrdinalIgnoreCase)
                    || description.Contains(kw, StringComparison.OrdinalIgnoreCase);
            })
            .OrderBy(x => x.ProductCode, StringComparer.OrdinalIgnoreCase)
            .Select(x =>
            {
                var code = x.ProductCode.Trim();
                var description = x.ProductDescription?.Trim() ?? string.Empty;
                return new TaktSelectOption
                {
                    DictValue = code,
                    DictLabel = string.IsNullOrWhiteSpace(description) ? code : $"{code} - {description}",
                    ExtValue = x.ModelCode?.Trim() ?? model,
                    ExtLabel = x.MaterialType?.Trim() ?? string.Empty,
                };
            })
            .ToList();
    }

    /// <summary>
    /// BOM 树
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="productCode">产品编码</param>
    /// <param name="modelCode">机种</param>
    /// <returns>产品根节点</returns>
    public async Task<List<TaktBomMaterialCostTreeNodeDto>> GetBomMaterialCostTreeAsync(string? plantCode = null, string? productCode = null, string? modelCode = null)
    {
        var plant = plantCode?.Trim() ?? string.Empty;
        var product = productCode?.Trim() ?? string.Empty;
        if (plant.Length == 0 || product.Length == 0)
        {
            return [];
        }
        var model = modelCode?.Trim();
        var window = await ResolveBomMaterialCostOptionMonthAsync(plant, string.IsNullOrEmpty(model) ? null : model, product);
        if (window == null)
        {
            return [];
        }
        var headers = await LoadWindowHeadersAsync(plant, window, string.IsNullOrEmpty(model) ? null : model, product);
        var header = headers.OrderByDescending(x => x.CostingDate).ThenBy(x => x.Id).FirstOrDefault();
        if (header == null)
        {
            return [];
        }
        var day = header.CostingDate.Date;
        var nextDay = day.AddDays(1);
        var codes = TaktBomMaterialCostLineCostHelper.ExpandProductCodeLookupVariants(product).ToList();
        var lines = await _lineRepository.GetListAsync(x =>
            x.PlantCode == plant
            && x.CostingDate >= day
            && x.CostingDate < nextDay
            && codes.Contains(x.ProductCode));
        var roots = TaktBomTreeHelper.Build(lines, x => x.BomLevel, x => x.LineNumber);
        var children = roots.Select(MapLineNode).ToList();
        return
        [
            new TaktBomMaterialCostTreeNodeDto
            {
                NodeKey = product,
                ProductCode = product,
                ComponentCode = product,
                ComponentDescription = header.ProductDescription?.Trim() ?? string.Empty,
                Depth = 0,
                IsLeaf = children.Count == 0,
                Children = children,
            },
        ];
    }

    /// <summary>
    /// 解析取数月份
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="modelCode">机种</param>
    /// <param name="productCode">产品</param>
    /// <returns>月份窗口</returns>
    public async Task<TaktBomMaterialCostMonthWindowDto?> ResolveBomMaterialCostOptionMonthAsync(string? plantCode, string? modelCode = null, string? productCode = null)
    {
        EnsureThreeLayerContext();
        var plant = plantCode?.Trim() ?? string.Empty;
        if (plant.Length == 0)
        {
            return null;
        }
        var model = modelCode?.Trim();
        var product = productCode?.Trim();
        // 必须在库侧按机种/产品过滤；禁止拉全厂成本头再内存筛（工厂级可达十万行）
        List<TaktBomMaterialCostHeader> rows;
        if (!string.IsNullOrEmpty(product))
        {
            rows = await _headerRepository.GetListAsync(x =>
                x.PlantCode == plant && x.ProductCode == product);
        }
        else if (!string.IsNullOrEmpty(model))
        {
            rows = await _headerRepository.GetListAsync(x =>
                x.PlantCode == plant && x.ModelCode == model);
        }
        else
        {
            rows = await _headerRepository.GetListAsync(x =>
                x.PlantCode == plant && x.ModelCode != null && x.ModelCode != string.Empty);
        }
        if (rows.Count == 0)
        {
            return null;
        }
        var previousStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-1);
        var previousEnd = previousStart.AddMonths(1);
        var latest = rows.Max(x => x.CostingDate);
        var monthStart = rows.Any(x => x.CostingDate >= previousStart && x.CostingDate < previousEnd)
            ? previousStart
            : new DateTime(latest.Year, latest.Month, 1);
        return new TaktBomMaterialCostMonthWindowDto
        {
            MonthStart = monthStart,
            MonthEndExclusive = monthStart.AddMonths(1),
            PeriodCode = monthStart.ToString("yyyy-MM"),
        };
    }

    /// <summary>
    /// 取月份窗口内的成本头
    /// </summary>
    /// <param name="plantCode">工厂</param>
    /// <param name="window">月份</param>
    /// <param name="modelCode">机种</param>
    /// <param name="productCode">产品</param>
    /// <returns>成本头</returns>
    private async Task<List<TaktBomMaterialCostHeader>> LoadWindowHeadersAsync(
        string plantCode,
        TaktBomMaterialCostMonthWindowDto window,
        string? modelCode,
        string? productCode)
    {
        var headers = await _headerRepository.GetListAsync(x =>
            x.PlantCode == plantCode
            && x.CostingDate >= window.MonthStart
            && x.CostingDate < window.MonthEndExclusive);
        return headers.Where(x =>
        {
            if (!string.IsNullOrEmpty(modelCode)
                && !string.Equals(x.ModelCode?.Trim(), modelCode, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            if (!string.IsNullOrEmpty(productCode)
                && !string.Equals(x.ProductCode?.Trim(), productCode, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            return true;
        }).ToList();
    }

    /// <summary>
    /// 机种编码到名称
    /// </summary>
    /// <returns>名称字典</returns>
    private async Task<Dictionary<string, string>> BuildModelNameLookupAsync()
    {
        var list = await _modelDestinationRepository.GetListAsync(x => x.TenantCode == CurrentTenantCode);
        return list
            .Where(x => !string.IsNullOrWhiteSpace(x.ModelCode))
            .GroupBy(x => x.ModelCode.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                g => g.Key,
                g => g.First().ModelName?.Trim() ?? g.Key,
                StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 明细行映射为树节点
    /// </summary>
    /// <param name="node">通用树节点</param>
    /// <returns>材料成本树节点</returns>
    private static TaktBomMaterialCostTreeNodeDto MapLineNode(TaktBomTreeNodeDto<TaktBomMaterialCostLine> node)
    {
        var children = node.Children.Select(MapLineNode).ToList();
        var line = node.Item;
        return new TaktBomMaterialCostTreeNodeDto
        {
            NodeKey = node.NodeKey,
            BomLevel = node.BomLevel,
            LineNumber = node.LineNumber,
            Depth = node.Depth == int.MaxValue ? 0 : node.Depth,
            BomItemCode = line.BomItemCode?.Trim() ?? string.Empty,
            ProductCode = line.ProductCode?.Trim() ?? string.Empty,
            ComponentCode = line.ComponentCode?.Trim() ?? string.Empty,
            ComponentDescription = line.ComponentDescription?.Trim() ?? string.Empty,
            ComponentQuantity = line.ComponentQuantity,
            IsLeaf = children.Count == 0,
            Children = children,
        };
    }
}
