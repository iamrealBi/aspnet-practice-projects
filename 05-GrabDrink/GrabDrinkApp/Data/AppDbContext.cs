using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GrabDrinkApp.Models;

namespace GrabDrinkApp.Data;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<DanhMuc> DanhMucs { get; set; }
    public DbSet<DoUong> DoUongs { get; set; }
    public DbSet<DonHang> DonHangs { get; set; }
    public DbSet<ChiTietDon> ChiTietDons { get; set; }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb); // Identity tables

        // Seed data — hàng mẫu
        mb.Entity<DanhMuc>().HasData(
            new DanhMuc { Id = 1, TenDanhMuc = "Trà sữa" },
            new DanhMuc { Id = 2, TenDanhMuc = "Cà phê" },
            new DanhMuc { Id = 3, TenDanhMuc = "Nước ép" }
        );

        mb.Entity<DoUong>().HasData(
            new DoUong { Id = 1, TenDoUong = "Trà sữa trân châu", MoTa = "Trà sữa đài loan truyền thống với trân châu đen dẻo", Gia = 35000, DanhMucId = 1 },
            new DoUong { Id = 2, TenDoUong = "Trà sữa matcha", MoTa = "Matcha Nhật Bản pha trà sữa thơm ngon", Gia = 40000, DanhMucId = 1 },
            new DoUong { Id = 3, TenDoUong = "Cà phê sữa đá", MoTa = "Cà phê phin truyền thống Việt Nam", Gia = 25000, DanhMucId = 2 },
            new DoUong { Id = 4, TenDoUong = "Cappuccino", MoTa = "Espresso + sữa bọt cream Ý", Gia = 45000, DanhMucId = 2 },
            new DoUong { Id = 5, TenDoUong = "Nước ép cam", MoTa = "Cam vắt tươi 100%", Gia = 30000, DanhMucId = 3 },
            new DoUong { Id = 6, TenDoUong = "Sinh tố bơ", MoTa = "Bơ sáp Đắk Lắk xay kem", Gia = 35000, DanhMucId = 3 }
        );
    }
}
