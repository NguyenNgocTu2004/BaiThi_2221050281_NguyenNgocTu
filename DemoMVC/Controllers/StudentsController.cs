using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Controllers;

[Authorize(Roles = "Admin,DP")]
public class StudentsController : Controller
{
    private readonly AppDbContext _db;
    public StudentsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Khoas = await _db.Khoas.Where(x => !x.IsDeleted).ToListAsync();
        ViewBag.NganhHocs = await _db.NganhHocs.Where(x => !x.IsDeleted).ToListAsync();
        ViewBag.LopHocs = await _db.LopHocs.Where(x => !x.IsDeleted).ToListAsync();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? q, int? khoaId, int? nganhId, int? lopId, int page = 1, int pageSize = 10)
    {
        var query = _db.SinhViens.Include(x => x.LopHoc).ThenInclude(x => x!.NganhHoc).ThenInclude(x => x!.Khoa)
            .Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(x => x.MaSinhVien.Contains(q) || x.HoTen.Contains(q));
        if (lopId.HasValue) query = query.Where(x => x.LopHocId == lopId);
        if (nganhId.HasValue) query = query.Where(x => x.LopHoc!.NganhHocId == nganhId);
        if (khoaId.HasValue) query = query.Where(x => x.LopHoc!.NganhHoc!.KhoaId == khoaId);

        var count = await query.CountAsync();
        var items = await query.OrderBy(x => x.MaSinhVien).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new {
                x.Id, x.MaSinhVien, x.HoTen, x.Email, x.DienThoai, x.KhoaHoc, x.TrangThaiHocTap,
                Lop = x.LopHoc!.TenLop, Nganh = x.LopHoc!.NganhHoc!.TenNganh, Khoa = x.LopHoc!.NganhHoc!.Khoa!.TenKhoa
            }).ToListAsync();
        return Json(new { items, total = count, page, pageSize, pages = (int)Math.Ceiling(count / (double)pageSize) });
    }

    [HttpGet]
    public async Task<IActionResult> GetById(int id) => Json(await _db.SinhViens.FindAsync(id));

    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<IActionResult> Save([FromBody] SinhVien model)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { success = false, message = "Dữ liệu không hợp lệ.", errors = ModelState });
        if (await _db.SinhViens.AnyAsync(x => x.MaSinhVien == model.MaSinhVien && x.Id != model.Id))
            return BadRequest(new { success = false, message = "Mã sinh viên đã tồn tại." });

        if (model.Id == 0)
        {
            model.CreatedAt = model.UpdatedAt = DateTime.UtcNow;
            _db.SinhViens.Add(model);
        }
        else
        {
            var existing = await _db.SinhViens.FindAsync(model.Id);
            if (existing == null) return NotFound(new { success = false, message = "Không tìm thấy sinh viên." });
            existing.MaSinhVien = model.MaSinhVien; existing.HoTen = model.HoTen;
            existing.NgaySinh = model.NgaySinh; existing.GioiTinh = model.GioiTinh;
            existing.Email = model.Email; existing.DienThoai = model.DienThoai;
            existing.LopHocId = model.LopHocId; existing.KhoaHoc = model.KhoaHoc;
            existing.TrangThaiHocTap = model.TrangThaiHocTap; existing.UpdatedAt = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = model.Id == 0 ? "Thêm sinh viên thành công." : "Cập nhật sinh viên thành công." });
    }

    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.SinhViens.FindAsync(id);
        if (item == null) return NotFound(new { success = false, message = "Không tìm thấy sinh viên." });
        if (await _db.KetQuaThis.AnyAsync(x => x.SinhVienId == id))
            return BadRequest(new { success = false, message = "Không thể xóa sinh viên đã có kết quả thi." });
        item.IsDeleted = true; item.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "Đã xóa sinh viên." });
    }

    [HttpGet]
    public async Task<IActionResult> NgànhByKhoa(int khoaId) =>
        Json(await _db.NganhHocs.Where(x => x.KhoaId == khoaId && !x.IsDeleted).Select(x => new { x.Id, x.TenNganh }).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> LopByNganh(int nganhId) =>
        Json(await _db.LopHocs.Where(x => x.NganhHocId == nganhId && !x.IsDeleted).Select(x => new { x.Id, x.TenLop }).ToListAsync());
}
