using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Controllers;

[Authorize(Roles = "Admin,DP")]
public class ResultsController : Controller
{
    private readonly AppDbContext _db;
    public ResultsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.SinhViens = await _db.SinhViens.Where(x => !x.IsDeleted).ToListAsync();
        ViewBag.KyThis = await _db.KyThis.Where(x => !x.IsDeleted).ToListAsync();
        ViewBag.ChungChis = await _db.ChungChis.Where(x => !x.IsDeleted).ToListAsync();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? q, int? kyThiId, int? chungChiId, string? ketLuan, int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page); pageSize = pageSize is 10 or 20 or 50 ? pageSize : 10;
        var query = _db.KetQuaThis.Include(x => x.SinhVien).Include(x => x.KyThi).Include(x => x.ChungChi)
            .Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(x => x.SinhVien!.MaSinhVien.Contains(q) || x.SinhVien!.HoTen.Contains(q));
        if (kyThiId.HasValue) query = query.Where(x => x.KyThiId == kyThiId);
        if (chungChiId.HasValue) query = query.Where(x => x.ChungChiId == chungChiId);
        if (!string.IsNullOrWhiteSpace(ketLuan)) query = query.Where(x => x.KetLuan == ketLuan);
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(x => x.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).Select(x => new {
            x.Id, x.MaKetQua, Student = x.SinhVien!.HoTen, StudentCode = x.SinhVien!.MaSinhVien,
            Exam = x.KyThi!.TenKyThi, ExamDate = x.KyThi.NgayThi, Certificate = x.ChungChi!.TenChungChi,
            x.DiemThanhPhan, x.TongDiem, x.XepLoai, x.SoHieuChungChi, x.NgayCap, x.NgayHetHan,
            x.TrangThaiXacMinh, x.KetLuan
        }).ToListAsync();
        return Json(new { items, total, page, pageSize, pages = (int)Math.Ceiling(total / (double)pageSize) });
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var item = await _db.KetQuaThis.Where(x => x.Id == id && !x.IsDeleted).Select(x => new {
            x.Id, x.SinhVienId, x.KyThiId, x.ChungChiId, x.DiemThanhPhan, x.TongDiem,
            x.XepLoai, x.SoHieuChungChi, x.NgayCap, x.NgayHetHan, x.TrangThaiXacMinh
        }).FirstOrDefaultAsync();
        return item == null ? NotFound(new { message = "Không tìm thấy kết quả." }) : Json(item);
    }

    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<IActionResult> Save([FromBody] KetQuaThi model)
    {
        if (string.IsNullOrWhiteSpace(model.MaKetQua)) model.MaKetQua = "PENDING";
        ModelState.Remove(nameof(model.MaKetQua));
        if (!ModelState.IsValid || model.SinhVienId <= 0 || model.KyThiId <= 0 || model.ChungChiId <= 0 || model.TongDiem < 0 || model.DiemThanhPhan < 0)
            return BadRequest(new { success = false, message = "Dữ liệu kết quả không hợp lệ." });

        var student = await _db.SinhViens.Include(x => x.LopHoc).ThenInclude(x => x!.NganhHoc)
            .FirstOrDefaultAsync(x => x.Id == model.SinhVienId && !x.IsDeleted);
        var exam = await _db.KyThis.FirstOrDefaultAsync(x => x.Id == model.KyThiId && !x.IsDeleted);
        var certificate = await _db.ChungChis.FirstOrDefaultAsync(x => x.Id == model.ChungChiId && !x.IsDeleted);
        if (student == null || exam == null || certificate == null)
            return BadRequest(new { success = false, message = "Sinh viên, kỳ thi hoặc chứng chỉ không hợp lệ." });
        if (exam.ChungChiId != certificate.Id || exam.NgoaiNguId != certificate.NgoaiNguId)
            return BadRequest(new { success = false, message = "Chứng chỉ phải khớp với kỳ thi." });
        if (model.TongDiem > certificate.ThangDiemToiDa || model.DiemThanhPhan > certificate.ThangDiemToiDa)
            return BadRequest(new { success = false, message = "Điểm vượt quá thang điểm của chứng chỉ." });
        if (model.NgayCap.HasValue && model.NgayHetHan.HasValue && model.NgayHetHan.Value < model.NgayCap.Value)
            return BadRequest(new { success = false, message = "Ngày hết hạn không thể trước ngày cấp." });
        if (!model.NgayHetHan.HasValue && model.NgayCap.HasValue && certificate.ThoiHanHieuLucNam.HasValue)
            model.NgayHetHan = model.NgayCap.Value.AddYears(certificate.ThoiHanHieuLucNam.Value);

        var standardQuery = _db.ChuanDauRas.Where(x => !x.IsDeleted && x.IsActive &&
            x.NgoaiNguId == certificate.NgoaiNguId && (x.ChungChiId == certificate.Id || x.ChungChiId == null) &&
            (x.NganhHocId == null || x.NganhHocId == student.LopHoc!.NganhHocId) &&
            (x.KhoaHocApDung == null || x.KhoaHocApDung == student.KhoaHoc) &&
            x.NgayBatDau <= exam.NgayThi && (!x.NgayKetThuc.HasValue || x.NgayKetThuc >= exam.NgayThi));
        var standard = await standardQuery.OrderByDescending(x => x.NganhHocId.HasValue)
            .ThenByDescending(x => x.KhoaHocApDung != null).FirstOrDefaultAsync();
        model.KetLuan = model.TrangThaiXacMinh != "Da xac minh" || standard == null ? "Cho xac minh" :
            model.TongDiem >= standard.MucDiemYeuCau &&
            (!model.NgayHetHan.HasValue || model.NgayHetHan.Value.Date >= DateTime.Today) ? "Dat" : "Chua dat";

        if (model.Id == 0)
        {
            model.MaKetQua = "KQ" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
            model.CreatedAt = model.UpdatedAt = DateTime.UtcNow;
            _db.KetQuaThis.Add(model);
            if (!await _db.ThiSinhs.AnyAsync(x => x.SinhVienId == model.SinhVienId && x.KyThiId == model.KyThiId))
                _db.ThiSinhs.Add(new ThiSinh { SinhVienId = model.SinhVienId, KyThiId = model.KyThiId });
        }
        else
        {
            var existing = await _db.KetQuaThis.FindAsync(model.Id);
            if (existing == null) return NotFound(new { success = false, message = "Khong tim thay ket qua." });
            existing.SinhVienId = model.SinhVienId; existing.KyThiId = model.KyThiId; existing.ChungChiId = model.ChungChiId;
            existing.DiemThanhPhan = model.DiemThanhPhan; existing.TongDiem = model.TongDiem;
            existing.XepLoai = model.XepLoai; existing.SoHieuChungChi = model.SoHieuChungChi;
            existing.NgayCap = model.NgayCap; existing.NgayHetHan = model.NgayHetHan;
            existing.TrangThaiXacMinh = model.TrangThaiXacMinh; existing.KetLuan = model.KetLuan; existing.UpdatedAt = DateTime.UtcNow;
        }
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "Đã lưu kết quả thi.", ketLuan = model.KetLuan });
    }

    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.KetQuaThis.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (item == null) return NotFound(new { message = "Không tìm thấy kết quả." });
        item.IsDeleted = true; item.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Json(new { success = true, message = "Đã xóa kết quả." });
    }
}
