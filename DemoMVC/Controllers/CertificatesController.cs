using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Controllers;

[Authorize(Roles = "Admin,DP")]
public class CertificatesController : Controller
{
    private readonly AppDbContext _db;
    public CertificatesController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Languages = await _db.NgoaiNgus.Where(x => !x.IsDeleted && x.IsActive).OrderBy(x => x.TenNgoaiNgu).ToListAsync();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? q, int? ngoaiNguId, int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page); pageSize = pageSize is 10 or 20 or 50 ? pageSize : 10;
        var query = _db.ChungChis.Include(x => x.NgoaiNgu).Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.MaChungChi.Contains(q) || x.TenChungChi.Contains(q));
        if (ngoaiNguId.HasValue) query = query.Where(x => x.NgoaiNguId == ngoaiNguId);
        var total = await query.CountAsync();
        var items = await query.OrderBy(x => x.TenChungChi).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new { x.Id, x.MaChungChi, x.TenChungChi, x.NgoaiNguId, NgoaiNgu = x.NgoaiNgu!.TenNgoaiNgu, x.DonViCap, x.ThangDiemToiDa, x.DiemToiThieu, x.ThoiHanHieuLucNam, x.MoTa, x.IsActive })
            .ToListAsync();
        return Json(new { items, total, page, pageSize, pages = (int)Math.Ceiling(total / (double)pageSize) });
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _db.ChungChis.Where(x => x.Id == id && !x.IsDeleted).Select(x => new
        {
            x.Id, x.MaChungChi, x.TenChungChi, x.NgoaiNguId, x.DonViCap, x.ThangDiemToiDa, x.DiemToiThieu,
            x.ThoiHanHieuLucNam, x.MoTa, x.IsActive
        }).FirstOrDefaultAsync();
        return item == null ? NotFound(new { message = "Không tìm thấy chứng chỉ." }) : Json(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] ChungChi model)
    {
        if (!ModelState.IsValid || model.ThangDiemToiDa <= 0 || model.DiemToiThieu < 0 || model.DiemToiThieu > model.ThangDiemToiDa)
            return BadRequest(new { message = "Dữ liệu không hợp lệ; kiểm tra thang điểm và điểm tối thiểu." });
        if (!await _db.NgoaiNgus.AnyAsync(x => x.Id == model.NgoaiNguId && x.IsActive && !x.IsDeleted))
            return BadRequest(new { message = "Ngoại ngữ không hợp lệ." });
        if (await _db.ChungChis.AnyAsync(x => x.MaChungChi == model.MaChungChi && x.Id != model.Id))
            return BadRequest(new { message = "Mã chứng chỉ đã tồn tại." });

        if (model.Id == 0) _db.ChungChis.Add(model);
        else
        {
            var current = await _db.ChungChis.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted);
            if (current == null) return NotFound(new { message = "Không tìm thấy chứng chỉ." });
            current.MaChungChi = model.MaChungChi; current.TenChungChi = model.TenChungChi;
            current.NgoaiNguId = model.NgoaiNguId; current.DonViCap = model.DonViCap;
            current.ThangDiemToiDa = model.ThangDiemToiDa; current.DiemToiThieu = model.DiemToiThieu;
            current.ThoiHanHieuLucNam = model.ThoiHanHieuLucNam; current.MoTa = model.MoTa;
            current.IsActive = model.IsActive; current.UpdatedAt = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "Đã lưu chứng chỉ." });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.ChungChis.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (item == null) return NotFound(new { message = "Không tìm thấy chứng chỉ." });
        if (await _db.KetQuaThis.AnyAsync(x => x.ChungChiId == id) || await _db.KyThis.AnyAsync(x => x.ChungChiId == id) || await _db.ChuanDauRas.AnyAsync(x => x.ChungChiId == id))
            return Conflict(new { message = "Chứng chỉ đang được kỳ thi, kết quả hoặc chuẩn đầu ra sử dụng; không thể xóa." });
        item.IsDeleted = true; item.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "Đã xóa chứng chỉ." });
    }
}
