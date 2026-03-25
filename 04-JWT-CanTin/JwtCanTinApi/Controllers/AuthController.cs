using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using JwtCanTinApi.Models;

namespace JwtCanTinApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private const string JwtKey = "CHÌA-KHOÁ-BÍ-MẬT-TỐI-THIỂU-32-KÝ-TỰ!!";

    // POST: api/auth/login — Đăng nhập, nhận vé JWT
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        // Giả lập kiểm tra user (thực tế sẽ hỏi Database)
        if (request.MatKhau != "123456")
        {
            return Unauthorized(new { LoiGi = "Sai mật khẩu!" });
        }

        var hetHan = DateTime.UtcNow.AddHours(2);

        // Bước 1: Ghi thông tin lên vé
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, request.TenNhanVien),
            new Claim("QuyenLuc", "AnComTrua"),
            new Claim(ClaimTypes.Role, "NhanVien")
        };

        // Bước 2: Lấy con dấu bí mật ra
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Bước 3: In vé
        var token = new JwtSecurityToken(
            issuer: "CanTinCongTy",
            audience: "NhanVien",
            claims: claims,
            expires: hetHan,
            signingCredentials: creds);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new LoginResponse
        {
            Token = tokenString,
            HetHan = hetHan,
            TenNhanVien = request.TenNhanVien
        });
    }
}

[ApiController]
[Route("api/[controller]")]
public class CanTinController : ControllerBase
{
    // GET: api/cantin/menu — Ai cũng xem được (không cần vé)
    [HttpGet("menu")]
    public IActionResult Menu()
    {
        return Ok(new[]
        {
            new { Mon = "Cơm tấm sườn", Gia = 35000 },
            new { Mon = "Phở bò tái", Gia = 45000 },
            new { Mon = "Bún bò Huế", Gia = 40000 }
        });
    }

    // GET: api/cantin/dat-com — PHẢI có vé JWT mới vào được!
    [Authorize]
    [HttpGet("dat-com")]
    public IActionResult DatCom()
    {
        var tenUser = User.Identity?.Name;
        return Ok(new
        {
            ThongBao = $"Chào {tenUser}! Bạn đã đặt cơm thành công 🍚",
            Gio = DateTime.Now.ToString("HH:mm:ss")
        });
    }

    // GET: api/cantin/admin — PHẢI có role "Admin" mới vào!
    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public IActionResult Admin()
    {
        return Ok(new { ThongBao = "Chào Admin! Đây là khu vực quản lý căng-tin." });
    }
}
