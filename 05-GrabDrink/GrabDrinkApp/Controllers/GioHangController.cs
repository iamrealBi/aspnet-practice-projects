using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GrabDrinkApp.Data;
using GrabDrinkApp.Helpers;
using GrabDrinkApp.Models;

namespace GrabDrinkApp.Controllers;

public class GioHangController : Controller
{
    private readonly AppDbContext _db;
    private const string CartKey = "GioHang";

    public GioHangController(AppDbContext db) { _db = db; }

    private List<GioHangItem> LayGioHang()
        => HttpContext.Session.GetObject<List<GioHangItem>>(CartKey) ?? new();

    private void LuuGioHang(List<GioHangItem> cart)
        => HttpContext.Session.SetObject(CartKey, cart);

    // POST: /GioHang/Them
    [HttpPost]
    public async Task<IActionResult> Them(int doUongId, int soLuong = 1)
    {
        var doUong = await _db.DoUongs.FindAsync(doUongId);
        if (doUong == null) return NotFound();

        var cart = LayGioHang();
        var existing = cart.FirstOrDefault(i => i.DoUongId == doUongId);

        if (existing != null)
        {
            existing.SoLuong += soLuong;
        }
        else
        {
            cart.Add(new GioHangItem
            {
                DoUongId = doUong.Id,
                TenDoUong = doUong.TenDoUong,
                Gia = doUong.Gia,
                SoLuong = soLuong,
                HinhAnh = doUong.HinhAnh
            });
        }

        LuuGioHang(cart);
        return RedirectToAction("Index");
    }

    // GET: /GioHang
    public IActionResult Index()
    {
        var cart = LayGioHang();
        return View(cart);
    }

    // POST: /GioHang/Xoa
    [HttpPost]
    public IActionResult Xoa(int doUongId)
    {
        var cart = LayGioHang();
        cart.RemoveAll(i => i.DoUongId == doUongId);
        LuuGioHang(cart);
        return RedirectToAction("Index");
    }

    // GET: /GioHang/Checkout
    [Authorize]
    public IActionResult Checkout()
    {
        var cart = LayGioHang();
        if (!cart.Any()) return RedirectToAction("Index");
        var vm = new CheckoutViewModel { GioHang = cart };
        return View(vm);
    }

    // POST: /GioHang/DatHang
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DatHang(CheckoutViewModel vm)
    {
        var cart = LayGioHang();
        vm.GioHang = cart;

        if (!ModelState.IsValid) return View("Checkout", vm);

        var donHang = new DonHang
        {
            UserId = User.Identity!.Name!,
            DiaChi = vm.DiaChi,
            SoDienThoai = vm.SoDienThoai,
            TongTien = cart.Sum(i => i.Gia * i.SoLuong),
            ChiTietDons = cart.Select(i => new ChiTietDon
            {
                DoUongId = i.DoUongId,
                SoLuong = i.SoLuong,
                DonGia = i.Gia
            }).ToList()
        };

        await _db.DonHangs.AddAsync(donHang);
        await _db.SaveChangesAsync();
        HttpContext.Session.Remove(CartKey); // Xóa giỏ hàng

        return RedirectToAction("ThanhCong", new { id = donHang.Id });
    }

    public async Task<IActionResult> ThanhCong(int id)
    {
        var don = await _db.DonHangs.Include(d => d.ChiTietDons)
            .ThenInclude(ct => ct.DoUong)
            .FirstOrDefaultAsync(d => d.Id == id);
        return View(don);
    }
}
