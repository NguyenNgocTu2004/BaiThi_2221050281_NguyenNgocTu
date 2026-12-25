using ClosedXML.Excel;
using DemoMVC.Data;
using DemoMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Controllers;

[Authorize(Roles = "Admin,DP")]
public class DataController : Controller
{
    private readonly AppDbContext _db;
    public DataController(AppDbContext db) => _db = db;

    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> ExportStudents()
    {
        var items = await _db.SinhViens.Include(x => x.LopHoc).ThenInclude(x => x!.NganhHoc).ThenInclude(x => x!.Khoa)
            .Where(x => !x.IsDeleted).ToListAsync();
        using var wb = new XLWorkbook();
        var ws = wb.AddWorksheet("Sinh viên");
        var headers = new[] { "Mã sinh viên", "Họ và tên", "Ngày sinh", "Giới tính", "Email", "Điện thoại", "Khoa", "Ngành học", "Lớp học", "Khóa học", "Trạng thái" };
        for (var i = 0; i < headers.Length; i++) ws.Cell(1, i + 1).Value = headers[i];
        for (var r = 0; r < items.Count; r++)
        {
            var x = items[r]; var row = r + 2;
            ws.Cell(row, 1).Value = x.MaSinhVien; ws.Cell(row, 2).Value = x.HoTen;
            ws.Cell(row, 3).Value = x.NgaySinh?.ToString("dd/MM/yyyy") ?? "";
            ws.Cell(row, 4).Value = UiText.Display(x.GioiTinh); ws.Cell(row, 5).Value = x.Email ?? ""; ws.Cell(row, 6).Value = x.DienThoai ?? "";
            ws.Cell(row, 7).Value = UiText.Display(x.LopHoc?.NganhHoc?.Khoa?.TenKhoa);
            ws.Cell(row, 8).Value = UiText.Display(x.LopHoc?.NganhHoc?.TenNganh); ws.Cell(row, 9).Value = x.LopHoc?.TenLop ?? "";
            ws.Cell(row, 10).Value = x.KhoaHoc ?? ""; ws.Cell(row, 11).Value = UiText.Display(x.TrangThaiHocTap);
        }
        ws.RangeUsed()?.SetAutoFilter(); ws.Columns().AdjustToContents();
        using var stream = new MemoryStream(); wb.SaveAs(stream);
        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "DanhSachSinhVien.xlsx");
    }

    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<IActionResult> ImportStudents(IFormFile file)
    {
        if (file == null || file.Length == 0) return BadRequest(new { success = false, message = "Vui lòng chọn tệp Excel." });
        if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase)) return BadRequest(new { success = false, message = "Chỉ hỗ trợ tệp .xlsx." });
        using var stream = file.OpenReadStream();
        using var wb = new XLWorkbook(stream);
        var ws = wb.Worksheet(1);
        var preview = new List<object>();
        var valid = 0;
        for (var row = 2; row <= ws.LastRowUsed()?.RowNumber(); row++)
        {
            var code = ws.Cell(row, 1).GetString().Trim();
            var name = ws.Cell(row, 2).GetString().Trim();
            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name)) continue;
            valid++;
            preview.Add(new { row, code, name, status = "Hợp lệ" });
        }
        await Task.CompletedTask;
        return Json(new { success = true, valid, preview });
    }
}
