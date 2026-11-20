// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Manufacturing.Bom
// 文件名称：TaktBomMaterialCostsController.cs
// 创建时间：2026-11-18
// 创建人：Takt365(Cursor AI)
// 功能描述：材料成本机种选项、产品选项与 BOM 树（仅登录鉴权，供报价等页面联动）
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Dtos.Logistics.Manufacturing.Bom;
using Takt.Application.Services.Logistics.Manufacturing.Bom;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Manufacturing.Bom;

/// <summary>
/// 材料成本机种、产品与 BOM 树
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "材料成本选项")]
public class TaktBomMaterialCostsController : TaktControllerBase
{
    private readonly ITaktBomMaterialCostService _bomMaterialCostService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="bomMaterialCostService">材料成本选项与树</param>
    public TaktBomMaterialCostsController(ITaktBomMaterialCostService bomMaterialCostService)
    {
        _bomMaterialCostService = bomMaterialCostService;
    }

    /// <summary>
    /// 机种选项
    /// </summary>
    /// <param name="queryDto">工厂；关键字可空</param>
    /// <returns>机种选项</returns>
    [HttpGet("model-options")]
    public async Task<IActionResult> GetBomMaterialCostModelOptionsAsync([FromQuery] TaktBomMaterialCostOptionQueryDto queryDto)
    {
        try
        {
            var result = await _bomMaterialCostService.GetBomMaterialCostModelOptionsAsync(queryDto?.PlantCode, queryDto?.Keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 产品选项（须机种）
    /// </summary>
    /// <param name="queryDto">工厂 + 机种</param>
    /// <returns>产品选项</returns>
    [HttpGet("product-options")]
    public async Task<IActionResult> GetBomMaterialCostProductOptionsAsync([FromQuery] TaktBomMaterialCostOptionQueryDto queryDto)
    {
        try
        {
            var result = await _bomMaterialCostService.GetBomMaterialCostProductOptionsAsync(
                queryDto?.PlantCode,
                queryDto?.ModelCode,
                queryDto?.Keyword);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// BOM 树（须产品）
    /// </summary>
    /// <param name="queryDto">工厂 + 产品；机种可空</param>
    /// <returns>树</returns>
    [HttpGet("tree")]
    public async Task<IActionResult> GetBomMaterialCostTreeAsync([FromQuery] TaktBomMaterialCostOptionQueryDto queryDto)
    {
        try
        {
            var result = await _bomMaterialCostService.GetBomMaterialCostTreeAsync(
                queryDto?.PlantCode,
                queryDto?.ProductCode,
                queryDto?.ModelCode);
            return Success(result, "查询成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
