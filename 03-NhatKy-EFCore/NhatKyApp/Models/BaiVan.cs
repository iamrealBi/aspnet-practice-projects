using System.ComponentModel.DataAnnotations;

namespace NhatKyApp.Models;

public class BaiVan
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tiêu đề bắt buộc!")]
    [StringLength(100, ErrorMessage = "Tiêu đề tối đa 100 ký tự")]
    public string TieuDe { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nội dung bắt buộc!")]
    public string NoiDung { get; set; } = string.Empty;

    public DateTime NgayTao { get; set; } = DateTime.Now;
}
