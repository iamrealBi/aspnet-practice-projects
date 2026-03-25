using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NhatKyApp.Data;
using NhatKyApp.Models;

namespace NhatKyApp.Controllers;

public class BaiVanController : Controller
{
    private readonly AppDbContext _db;

    public BaiVanController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /BaiVan — Danh sách tất cả bài
    public async Task<IActionResult> Index()
    {
        var danhSach = await _db.BaiVans
            .OrderByDescending(b => b.NgayTao)
            .ToListAsync();
        return View(danhSach);
    }

    // GET: /BaiVan/Create — Form tạo bài mới
    public IActionResult Create()
    {
        return View();
    }

    // POST: /BaiVan/Create — Nhận form, lưu DB
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BaiVan baiVan)
    {
        if (!ModelState.IsValid)
        {
            return View(baiVan);
        }

        baiVan.NgayTao = DateTime.Now;
        await _db.BaiVans.AddAsync(baiVan);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: /BaiVan/Detail/5 — Xem chi tiết
    public async Task<IActionResult> Detail(int id)
    {
        var baiVan = await _db.BaiVans.FindAsync(id);
        if (baiVan == null) return NotFound();
        return View(baiVan);
    }

    // GET: /BaiVan/Edit/5 — Form sửa
    public async Task<IActionResult> Edit(int id)
    {
        var baiVan = await _db.BaiVans.FindAsync(id);
        if (baiVan == null) return NotFound();
        return View(baiVan);
    }

    // POST: /BaiVan/Edit/5 — Nhận form sửa, cập nhật DB
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BaiVan baiVan)
    {
        if (id != baiVan.Id) return NotFound();
        if (!ModelState.IsValid) return View(baiVan);

        _db.BaiVans.Update(baiVan);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // POST: /BaiVan/Delete/5 — Xóa bài
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var baiVan = await _db.BaiVans.FindAsync(id);
        if (baiVan == null) return NotFound();
        _db.BaiVans.Remove(baiVan);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
