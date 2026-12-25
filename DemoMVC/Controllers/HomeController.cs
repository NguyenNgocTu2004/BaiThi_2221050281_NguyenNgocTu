using System.Diagnostics;
using DemoMVC.Data;
using Microsoft.AspNetCore.Mvc;
using DemoMVC.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace DemoMVC.Controllers;

[Authorize(Roles = "Admin,DP")]
public class HomeController : Controller
{
    private readonly AppDbContext _db;
    public HomeController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalStudents = await _db.SinhViens.CountAsync(x => !x.IsDeleted);
        ViewBag.TotalExams = await _db.KyThis.CountAsync(x => !x.IsDeleted);
        ViewBag.TotalAttempts = await _db.KetQuaThis.CountAsync(x => !x.IsDeleted);
        var passedIds = await _db.KetQuaThis.Where(x => !x.IsDeleted && x.KetLuan == "Dat").Select(x => x.SinhVienId).Distinct().CountAsync();
        ViewBag.PassedStudents = passedIds;
        ViewBag.FailedStudents = await _db.SinhViens.CountAsync(x => !x.IsDeleted) - passedIds;
        ViewBag.PassRate = ViewBag.TotalStudents == 0 ? 0 : Math.Round(passedIds * 100.0 / (int)ViewBag.TotalStudents, 1);
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> DashboardData()
    {
        var passed = await _db.KetQuaThis.CountAsync(x => !x.IsDeleted && x.KetLuan == "Dat");
        var failed = await _db.KetQuaThis.CountAsync(x => !x.IsDeleted && x.KetLuan != "Dat");
        var byExam = await _db.KyThis.Where(x => !x.IsDeleted)
            .Select(x => new { name = x.TenKyThi, count = x.KetQuaThis.Count(k => !k.IsDeleted) }).ToListAsync();
        var recentExams = await _db.KyThis.Where(x => !x.IsDeleted).OrderByDescending(x => x.NgayThi).Take(5)
            .Select(x => new { x.MaKyThi, x.TenKyThi, x.NgayThi, x.TrangThai }).ToListAsync();
        return Json(new { passed, failed, byExam, recentExams });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [AllowAnonymous]
    public IActionResult StatusCodePage(int code)
    {
        code = code is 401 or 403 or 404 ? code : StatusCodes.Status500InternalServerError;
        Response.StatusCode = code;
        return View("StatusCode", code);
    }
}
