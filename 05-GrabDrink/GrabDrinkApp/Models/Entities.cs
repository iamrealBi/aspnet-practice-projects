using System.ComponentModel.DataAnnotations;

namespace GrabDrinkApp.Models;

// ============ ENTITY: Danh mục ============
public class DanhMuc
{
    public int Id { get; set; }

    [Required] [StringLength(50)]
    public string TenDanhMuc { get; set; } = string.Empty;

    public ICollection<DoUong> DoUongs { get; set; } = new List<DoUong>();
}

// ============ ENTITY: Đồ uống ============
public class DoUong
{
    public int Id { get; set; }

    [Required] [StringLength(100)]
    public string TenDoUong { get; set; } = string.Empty;

    [StringLength(500)]
    public string MoTa { get; set; } = string.Empty;

    [Range(0, 999999)]
    public decimal Gia { get; set; }

    public string HinhAnh { get; set; } = "/images/default-drink.png";

    public bool ConHang { get; set; } = true;

    // FK → DanhMuc
    public int DanhMucId { get; set; }
    public DanhMuc? DanhMuc { get; set; }
}

// ============ ENTITY: Đơn hàng ============
public class DonHang
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTime NgayDat { get; set; } = DateTime.Now;
    public decimal TongTien { get; set; }
    public string TrangThai { get; set; } = "Đang xử lý"; // Đang xử lý | Đang giao | Hoàn thành

    [StringLength(200)]
    public string DiaChi { get; set; } = string.Empty;

    [StringLength(15)]
    public string SoDienThoai { get; set; } = string.Empty;

    public ICollection<ChiTietDon> ChiTietDons { get; set; } = new List<ChiTietDon>();
}

// ============ ENTITY: Chi tiết đơn ============
public class ChiTietDon
{
    public int Id { get; set; }

    public int DonHangId { get; set; }
    public DonHang? DonHang { get; set; }

    public int DoUongId { get; set; }
    public DoUong? DoUong { get; set; }

    public int SoLuong { get; set; }
    public decimal DonGia { get; set; }
}

// ============ ViewModel: Giỏ hàng (Session) ============
public class GioHangItem
{
    public int DoUongId { get; set; }
    public string TenDoUong { get; set; } = string.Empty;
    public decimal Gia { get; set; }
    public int SoLuong { get; set; }
    public string HinhAnh { get; set; } = string.Empty;
}

// ============ ViewModel: Checkout ============
public class CheckoutViewModel
{
    public List<GioHangItem> GioHang { get; set; } = new();
    public decimal TongTien => GioHang.Sum(i => i.Gia * i.SoLuong);

    [Required(ErrorMessage = "Nhập địa chỉ giao hàng!")]
    public string DiaChi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nhập số điện thoại!")]
    [Phone]
    public string SoDienThoai { get; set; } = string.Empty;
}
