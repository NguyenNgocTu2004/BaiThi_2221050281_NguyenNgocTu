using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Controllers;

[Authorize(Roles = "Admin,DP")]
public class StandardsController : Controller
{
    private readonly AppDbContext _db;
    public StandardsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Languages = await _db.NgoaiNgus.Where(x => !x.IsDeleted && x.IsActive).ToListAsync();
        ViewBag.Certificates = await _db.ChungChis.Where(x => !x.IsDeleted && x.IsActive).ToListAsync();
        ViewBag.Majors = await _db.NganhHocs.Where(x => !x.IsDeleted && x.IsActive).ToListAsync();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? q, int? nganhId, string? khoaHoc, int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page); pageSize = pageSize is 10 or 20 or 50 ? pageSize : 10;
        var query = _db.ChuanDauRas.Include(x => x.NgoaiNgu).Include(x => x.ChungChi).Include(x => x.NganhHoc).Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.MaChuan.Contains(q) || x.TenChuan.Contains(q));
        if (nganhId.HasValue) query = query.Where(x => x.NganhHocId == nganhId);
        if (!string.IsNullOrWhiteSpace(khoaHoc)) query = query.Where(x => x.KhoaHocApDung == khoaHoc);
        var total = await query.CountAsync();
        var items = await query.OrderBy(x => x.MaChuan).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new { x.Id, x.MaChuan, x.TenChuan, x.NgoaiNguId, Language = x.NgoaiNgu!.TenNgoaiNgu, x.ChungChiId, Certificate = x.ChungChi == null ? "" : x.ChungChi.TenChungChi, x.NganhHocId, Major = x.NganhHoc == null ? "Toàn trường" : x.NganhHoc.TenNganh, x.KhoaHocApDung, x.MucDiemYeuCau, x.NgayBatDau, x.NgayKetThuc, x.IsActive, x.MoTa })
            .ToListAsync();
        return Json(new { items, total, page, pageSize, pages = (int)Math.Ceiling(total / (double)pageSize) });
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _db.ChuanDauRas.Where(x => x.Id == id && !x.IsDeleted).Select(x => new
        {
            x.Id, x.MaChuan, x.TenChuan, x.NgoaiNguId, x.ChungChiId, x.NganhHocId, x.KhoaHocApDung,
            x.MucDiemYeuCau, x.NgayBatDau, x.NgayKetThuc, x.IsActive, x.MoTa
        }).FirstOrDefaultAsync();
        return item == null ? NotFound(new { message = "Không tìm thấy chuẩn đầu ra." }) : Json(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] ChuanDauRa model)
    {
        if (!ModelState.IsValid || model.MucDiemYeuCau < 0 || (model.NgayKetThuc.HasValue && model.NgayKetThuc < model.NgayBatDau))
            return BadRequest(new { message = "Thông tin chuẩn đầu ra không hợp lệ." });
        if (await _db.ChuanDauRas.AnyAsync(x => x.MaChuan == model.MaChuan && x.Id != model.Id))
            return Conflict(new { message = "Mã chuẩn đầu ra đã tồn tại." });
        var certificate = await _db.ChungChis.FirstOrDefaultAsync(x => x.Id == model.ChungChiId && !x.IsDeleted);
        if (certificate == null || certificate.NgoaiNguId != model.NgoaiNguId)
            return BadRequest(new { message = "Chứng chỉ và ngoại ngữ không khớp." });
        if (model.NganhHocId.HasValue && !await _db.NganhHocs.AnyAsync(x => x.Id == model.NganhHocId && !x.IsDeleted))
            return BadRequest(new { message = "Ngành học không tồn tại." });
        if (model.Id == 0) _db.ChuanDauRas.Add(model);
        else
        {
            var current = await _db.ChuanDauRas.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);
            if (current == null) return NotFound(new { message = "Không tìm thấy chuẩn đầu ra." });
            current.MaChuan = model.MaChuan; current.TenChuan = model.TenChuan;
            current.NgoaiNguId = model.NgoaiNguId; current.ChungChiId = model.ChungChiId;
            current.NganhHocId = model.NganhHocId; current.KhoaHocApDung = model.KhoaHocApDung;
            current.MucDiemYeuCau = model.MucDiemYeuCau; current.NgayBatDau = model.NgayBatDau;
            current.NgayKetThuc = model.NgayKetThuc; current.IsActive = model.IsActive;
            current.MoTa = model.MoTa; current.UpdatedAt = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "Đã lưu chuẩn đầu ra." });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.ChuanDauRas.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (item == null) return NotFound(new { message = "Không tìm thấy chuẩn đầu ra." });
        item.IsDeleted = true; item.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "Đã xóa chuẩn đầu ra." });
    }

    [HttpGet]
    public async Task<IActionResult> Majors(int facultyId) =>
        Json(await _db.NganhHocs.Where(x => x.KhoaId == facultyId && !x.IsDeleted).Select(x => new { x.Id, x.TenNganh }).ToListAsync());
}
