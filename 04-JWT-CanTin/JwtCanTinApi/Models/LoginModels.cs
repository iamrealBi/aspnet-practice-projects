namespace JwtCanTinApi.Models;

public class LoginRequest
{
    public string TenNhanVien { get; set; } = string.Empty;
    public string MatKhau { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime HetHan { get; set; }
    public string TenNhanVien { get; set; } = string.Empty;
}
