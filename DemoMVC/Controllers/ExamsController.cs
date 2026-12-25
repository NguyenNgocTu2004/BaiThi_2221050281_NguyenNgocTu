using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Controllers;

[Authorize(Roles = "Admin,DP")]
public class ExamsController : Controller
{
    private readonly AppDbContext _db;
    public ExamsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Certificates = await _db.ChungChis.Include(x => x.NgoaiNgu).Where(x => !x.IsDeleted && x.IsActive).ToListAsync();
        ViewBag.Languages = await _db.NgoaiNgus.Where(x => !x.IsDeleted && x.IsActive).ToListAsync();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? q, int? certificateId, string? status, int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page); pageSize = pageSize is 10 or 20 or 50 ? pageSize : 10;
        var query = _db.KyThis.Include(x => x.ChungChi).Include(x => x.NgoaiNgu).Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.MaKyThi.Contains(q) || x.TenKyThi.Contains(q));
        if (certificateId.HasValue) query = query.Where(x => x.ChungChiId == certificateId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(x => x.TrangThai == status);
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.NgayThi).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new { x.Id, x.MaKyThi, x.TenKyThi, x.ChungChiId, Certificate = x.ChungChi == null ? "" : x.ChungChi.TenChungChi, x.NgoaiNguId, Language = x.NgoaiNgu!.TenNgoaiNgu, x.NgayThi, x.HanDangKy, x.DiaDiem, x.DonViToChuc, x.TrangThai, x.GhiChu, Participants = x.ThiSinhs.Count })
            .ToListAsync();
        return Json(new { items, total, page, pageSize, pages = (int)Math.Ceiling(total / (double)pageSize) });
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _db.KyThis.Where(x => x.Id == id && !x.IsDeleted).Select(x => new
        {
            x.Id, x.MaKyThi, x.TenKyThi, x.ChungChiId, x.NgoaiNguId, x.NgayThi, x.HanDangKy,
            x.DiaDiem, x.DonViToChuc, x.TrangThai, x.GhiChu, Participants = x.ThiSinhs.Count
        }).FirstOrDefaultAsync();
        return item == null ? NotFound(new { message = "Không tìm thấy kỳ thi." }) : Json(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] KyThi model)
    {
        if (!ModelState.IsValid || model.NgayThi == default)
            return BadRequest(new { message = "Thông tin kỳ thi không hợp lệ." });
        var cert = await _db.ChungChis.FirstOrDefaultAsync(x => x.Id == model.ChungChiId && !x.IsDeleted && x.IsActive);
        if (cert == null || cert.NgoaiNguId != model.NgoaiNguId)
            return BadRequest(new { message = "Chứng chỉ và ngoại ngữ không khớp." });
        if (await _db.KyThis.AnyAsync(x => x.MaKyThi == model.MaKyThi && x.Id != model.Id))
            return BadRequest(new { message = "Mã kỳ thi đã tồn tại." });
        if (model.Id == 0) _db.KyThis.Add(model);
        else
        {
            var current = await _db.KyThis.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);
            if (current == null) return NotFound(new { message = "Không tìm thấy kỳ thi." });
            current.MaKyThi = model.MaKyThi; current.TenKyThi = model.TenKyThi;
            current.ChungChiId = model.ChungChiId; current.NgoaiNguId = model.NgoaiNguId;
            current.NgayThi = model.NgayThi; current.HanDangKy = model.HanDangKy;
            current.DiaDiem = model.DiaDiem; current.DonViToChuc = model.DonViToChuc;
            current.TrangThai = model.TrangThai; current.GhiChu = model.GhiChu; current.UpdatedAt = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "Đã lưu kỳ thi." });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.KyThis.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (item == null) return NotFound(new { message = "Không tìm thấy kỳ thi." });
        if (await _db.KetQuaThis.AnyAsync(x => x.KyThiId == id)) return Conflict(new { message = "Kỳ thi đã có kết quả; không thể xóa." });
        if (await _db.ThiSinhs.AnyAsync(x => x.KyThiId == id)) return Conflict(new { message = "Kỳ thi có thí sinh đăng ký; hãy hủy đăng ký trước khi xóa." });
        item.IsDeleted = true; item.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "Đã xóa kỳ thi." });
    }

    [HttpGet]
    public async Task<IActionResult> Students(int examId)
    {
        var query = _db.ThiSinhs.Include(x => x.SinhVien).ThenInclude(x => x!.LopHoc).Where(x => x.KyThiId == examId);
        var items = await query.OrderBy(x => x.SinhVien!.MaSinhVien).Select(x => new
        {
            x.SinhVienId, x.SinhVien!.MaSinhVien, x.SinhVien.HoTen, Class = x.SinhVien.LopHoc!.TenLop, x.TrangThai
        }).ToListAsync();
        return Json(items);
    }

    [HttpGet]
    public async Task<IActionResult> StudentOptions(string? q)
    {
        var query = _db.SinhViens.Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.MaSinhVien.Contains(q) || x.HoTen.Contains(q));
        var items = await query.OrderBy(x => x.MaSinhVien).Take(20)
            .Select(x => new { x.Id, x.MaSinhVien, x.HoTen, Class = x.LopHoc!.TenLop }).ToListAsync();
        return Json(items);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddStudent([FromBody] RegistrationRequest model)
    {
        if (!await _db.KyThis.AnyAsync(x => x.Id == model.ExamId && !x.IsDeleted))
            return NotFound(new { message = "Không tìm thấy kỳ thi." });
        if (!await _db.SinhViens.AnyAsync(x => x.Id == model.StudentId && !x.IsDeleted))
            return NotFound(new { message = "Không tìm thấy sinh viên." });
        if (await _db.ThiSinhs.AnyAsync(x => x.KyThiId == model.ExamId && x.SinhVienId == model.StudentId))
            return Conflict(new { message = "Sinh viên đã đăng ký kỳ thi này." });
        _db.ThiSinhs.Add(new ThiSinh { KyThiId = model.ExamId, SinhVienId = model.StudentId });
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "Đã thêm thí sinh." });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveStudent([FromBody] RegistrationRequest model)
    {
        var item = await _db.ThiSinhs.FirstOrDefaultAsync(x => x.KyThiId == model.ExamId && x.SinhVienId == model.StudentId);
        if (item == null) return NotFound(new { message = "Không tìm thấy đăng ký." });
        if (await _db.KetQuaThis.AnyAsync(x => x.KyThiId == model.ExamId && x.SinhVienId == model.StudentId))
            return Conflict(new { message = "Đã có kết quả cho thí sinh này; không thể hủy đăng ký." });
        _db.ThiSinhs.Remove(item);
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "Đã hủy đăng ký." });
    }

    public sealed class RegistrationRequest { public int ExamId { get; set; } public int StudentId { get; set; } }
}
