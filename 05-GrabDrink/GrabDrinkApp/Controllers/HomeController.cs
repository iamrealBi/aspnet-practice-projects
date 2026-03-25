using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GrabDrinkApp.Data;

namespace GrabDrinkApp.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> Index()
    {
        var danhMucs = await _db.DanhMucs
            .Include(dm => dm.DoUongs.Where(d => d.ConHang))
            .ToListAsync();
        return View(danhMucs);
    }
}
