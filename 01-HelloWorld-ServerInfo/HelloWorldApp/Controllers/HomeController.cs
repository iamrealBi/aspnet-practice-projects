using Microsoft.AspNetCore.Mvc;
using HelloWorldApp.Models;

namespace HelloWorldApp.Controllers;

public class HomeController : Controller
{
    // GET: / hoặc /Home/Index
    public IActionResult Index()
    {
        return View();
    }

    // GET: /Home/ThongTin
    public IActionResult ThongTin()
    {
        var info = new OSInfo
        {
            SoLuongCPU = Environment.ProcessorCount,
            TenHeDieuHanh = Environment.OSVersion.ToString(),
            TenMay = Environment.MachineName,
            ThoiGianServer = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
            RamMB = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes / 1024 / 1024
        };

        return View(info);
    }
}
