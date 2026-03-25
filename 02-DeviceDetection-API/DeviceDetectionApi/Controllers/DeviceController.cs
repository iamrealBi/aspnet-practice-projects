using Microsoft.AspNetCore.Mvc;
using DeviceDetectionApi.Models;

namespace DeviceDetectionApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeviceController : ControllerBase
{
    // GET: api/device/detect
    [HttpGet("detect")]
    public ActionResult<DeviceInfo> Detect()
    {
        var ua = Request.Headers["User-Agent"].ToString();
        var laDienThoai = ua.Contains("Mobile", StringComparison.OrdinalIgnoreCase);
        var laTablet = ua.Contains("Tablet", StringComparison.OrdinalIgnoreCase)
                    || ua.Contains("iPad", StringComparison.OrdinalIgnoreCase);

        string trinhDuyet;
        if (ua.Contains("Edg")) trinhDuyet = "Microsoft Edge";
        else if (ua.Contains("Chrome")) trinhDuyet = "Google Chrome";
        else if (ua.Contains("Firefox")) trinhDuyet = "Mozilla Firefox";
        else if (ua.Contains("Safari")) trinhDuyet = "Safari";
        else trinhDuyet = "Không xác định";

        var result = new DeviceInfo
        {
            UserAgent = ua,
            LaDienThoai = laDienThoai,
            LaTablet = laTablet,
            LoaiThietBi = laTablet ? "Tablet" : laDienThoai ? "Điện thoại" : "Máy tính",
            TrinhDuyet = trinhDuyet
        };

        return Ok(result);
    }

    // GET: api/device/headers
    [HttpGet("headers")]
    public IActionResult AllHeaders()
    {
        var headers = Request.Headers
            .ToDictionary(h => h.Key, h => h.Value.ToString());
        return Ok(headers);
    }

    // GET: api/device/ip
    [HttpGet("ip")]
    public IActionResult GetIp()
    {
        return Ok(new
        {
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
            Port = HttpContext.Connection.RemotePort
        });
    }
}
