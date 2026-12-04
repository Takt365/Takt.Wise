// ========================================
// 项目名称：节拍智控·TaktWise
// 命名空间：Takt.WebApi.Controllers.Logistics.Quality.Operation
// 文件名称：TaktOperationsController.cs
// 创建时间：2026-12-02
// 创建人：Takt365(Cursor AI)
// 功能描述：品质作业控制器。进货检验、制程检验、出货检验数量计算
// 
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.AspNetCore.Mvc;
using Takt.Application.Services.Logistics.Quality.Operation;
using Takt.Shared.Constants;

namespace Takt.WebApi.Controllers.Logistics.Quality.Operation;

/// <summary>
/// 品质作业控制器
/// </summary>
[ApiModule(4, "后勤管理")]
[Route("api/[controller]", Name = "品质作业")]
public class TaktOperationsController : TaktControllerBase
{
    private readonly ITaktOperationRoundingService _operationRoundingService;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="operationRoundingService">品质作业舍入服务</param>
    public TaktOperationsController(ITaktOperationRoundingService operationRoundingService)
    {
        _operationRoundingService = operationRoundingService;
    }

    /// <summary>
    /// 计算进货检验进货总数、总抽样数量、总合格数量、总不合格数量、总验退数量，以及明细不合格数量、验退数量
    /// </summary>
    /// <param name="dto">明细进货数量、抽样数量、合格数量</param>
    /// <returns>计算结果</returns>
    [TaktPermission("logistics:quality:operation:iqc:order:query", "计算进货检验数量")]
    [HttpPost("iqc-order")]
    public IActionResult CalculateIqcOrderRounding([FromBody] TaktIqcOrderRoundingRequestDto dto)
    {
        try
        {
            var result = _operationRoundingService.CalculateIqcOrderRounding(dto);
            return Success(result, "计算成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 计算制程检验生产总数、总抽样数量、总合格数量、总不合格数量、总验退数量，以及明细不合格数量、验退数量
    /// </summary>
    /// <param name="dto">明细生产数量、抽样数量、合格数量</param>
    /// <returns>计算结果</returns>
    [TaktPermission("logistics:quality:operation:ipqc:order:query", "计算制程检验数量")]
    [HttpPost("ipqc-order")]
    public IActionResult CalculateIpqcOrderRounding([FromBody] TaktIpqcOrderRoundingRequestDto dto)
    {
        try
        {
            var result = _operationRoundingService.CalculateIpqcOrderRounding(dto);
            return Success(result, "计算成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    /// <summary>
    /// 计算出货检验总入库数、总抽样数量、总合格数量、总不合格数量、总验退数量，以及明细不合格数量、验退数量
    /// </summary>
    /// <param name="dto">明细入库数量、抽样数量、合格数量</param>
    /// <returns>计算结果</returns>
    [TaktPermission("logistics:quality:operation:fqc:order:query", "计算出货检验数量")]
    [HttpPost("fqc-order")]
    public IActionResult CalculateFqcOrderRounding([FromBody] TaktFqcOrderRoundingRequestDto dto)
    {
        try
        {
            var result = _operationRoundingService.CalculateFqcOrderRounding(dto);
            return Success(result, "计算成功");
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }
}
