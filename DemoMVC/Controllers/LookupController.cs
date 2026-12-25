using System.Security.Claims;
using DemoMVC.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Controllers;

[Authorize]
public class LookupController : Controller
{
    private readonly AppDbContext _db;
    public LookupController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Exams = await _db.KyThis.Where(x => !x.IsDeleted).OrderByDescending(x => x.NgayThi).ToListAsync();
        ViewBag.Certificates = await _db.ChungChis.Where(x => !x.IsDeleted).OrderBy(x => x.TenChungChi).ToListAsync();
        ViewBag.IsStudent = User.IsInRole("User");
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? maSinhVien, string? hoTen, int? kyThiId, int? chungChiId)
    {
        var query = _db.KetQuaThis.Include(x => x.SinhVien).ThenInclude(x => x!.LopHoc).ThenInclude(x => x!.NganhHoc)
            .Include(x => x.KyThi).Include(x => x.ChungChi).Where(x => !x.IsDeleted);

        if (User.IsInRole("User"))
        {
            var studentId = User.FindFirstValue("student_id");
            if (!int.TryParse(studentId, out var ownId)) return Forbid();
            query = query.Where(x => x.SinhVienId == ownId);
        }
        else if (!string.IsNullOrWhiteSpace(maSinhVien))
            query = query.Where(x => x.SinhVien!.MaSinhVien.Contains(maSinhVien));
        if (!string.IsNullOrWhiteSpace(hoTen)) query = query.Where(x => x.SinhVien!.HoTen.Contains(hoTen));
        if (kyThiId.HasValue) query = query.Where(x => x.KyThiId == kyThiId);
        if (chungChiId.HasValue) query = query.Where(x => x.ChungChiId == chungChiId);

        var items = await query.OrderByDescending(x => x.KyThi!.NgayThi).Take(100).Select(x => new
        {
            x.SinhVien!.MaSinhVien, x.SinhVien.HoTen, Class = x.SinhVien.LopHoc!.TenLop,
            Major = x.SinhVien.LopHoc.NganhHoc!.TenNganh, Exam = x.KyThi!.TenKyThi, x.KyThi.NgayThi,
            Certificate = x.ChungChi!.TenChungChi, x.TongDiem, x.NgayHetHan, x.TrangThaiXacMinh, x.KetLuan
        }).ToListAsync();
        return Json(items);
    }
}
