using System.Security.Claims;
using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;
    public AccountController(AppDbContext db) => _db = db;

    [HttpGet]
    public IActionResult Login(string? returnUrl = null) { ViewBag.ReturnUrl = returnUrl; return View(); }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string username, string password, string? returnUrl = null)
    {
        var account = await _db.TaiKhoans.Include(x => x.SinhVien).FirstOrDefaultAsync(x => x.TenDangNhap == username && x.IsActive && !x.IsDeleted);
        if (account == null || new PasswordHasher<TaiKhoan>().VerifyHashedPassword(account, account.MatKhauHash, password) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không chính xác.");
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, account.Id.ToString()),
            new(ClaimTypes.Name, account.HoTen ?? account.TenDangNhap),
            new(ClaimTypes.Role, account.VaiTro)
        };
        if (account.SinhVienId.HasValue) claims.Add(new Claim("student_id", account.SinhVienId.Value.ToString()));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
        return account.VaiTro == "User" ? RedirectToAction("Index", "Lookup") : RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied() => StatusCode(StatusCodes.Status403Forbidden, "Bạn không có quyền truy cập chức năng này.");
}
