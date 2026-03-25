using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GrabDrinkApp.Data;
using GrabDrinkApp.Models;

namespace GrabDrinkApp.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) { _db = db; }

    // GET: /Admin — Dashboard
    public async Task<IActionResult> Index()
    {
        ViewBag.TongDoUong = await _db.DoUongs.CountAsync();
        ViewBag.TongDonHang = await _db.DonHangs.CountAsync();
        ViewBag.DoanhThu = await _db.DonHangs.SumAsync(d => d.TongTien);
        return View();
    }

    // GET: /Admin/DoUong — Quản lý đồ uống
    public async Task<IActionResult> DoUong()
    {
        var list = await _db.DoUongs.Include(d => d.DanhMuc).ToListAsync();
        return View(list);
    }

    // GET: /Admin/ThemDoUong
    public async Task<IActionResult> ThemDoUong()
    {
        ViewBag.DanhMucs = await _db.DanhMucs.ToListAsync();
        return View();
    }

    // POST: /Admin/ThemDoUong
    [HttpPost] [ValidateAntiForgeryToken]
    public async Task<IActionResult> ThemDoUong(DoUong doUong)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.DanhMucs = await _db.DanhMucs.ToListAsync();
            return View(doUong);
        }
        await _db.DoUongs.AddAsync(doUong);
        await _db.SaveChangesAsync();
        return RedirectToAction("DoUong");
    }

    // GET: /Admin/DonHang — Quản lý đơn hàng
    public async Task<IActionResult> DonHang()
    {
        var list = await _db.DonHangs
            .Include(d => d.ChiTietDons).ThenInclude(ct => ct.DoUong)
            .OrderByDescending(d => d.NgayDat)
            .ToListAsync();
        return View(list);
    }

    // POST: /Admin/CapNhatTrangThai
    [HttpPost]
    public async Task<IActionResult> CapNhatTrangThai(int id, string trangThai)
    {
        var don = await _db.DonHangs.FindAsync(id);
        if (don != null)
        {
            don.TrangThai = trangThai;
            await _db.SaveChangesAsync();
        }
        return RedirectToAction("DonHang");
    }
}
