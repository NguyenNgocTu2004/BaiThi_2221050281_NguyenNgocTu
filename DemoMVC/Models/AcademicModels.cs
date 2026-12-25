using System.ComponentModel.DataAnnotations;

namespace DemoMVC.Models;

public abstract class BaseEntity
{
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class Khoa : BaseEntity
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string MaKhoa { get; set; } = "";
    [Required, StringLength(150)] public string TenKhoa { get; set; } = "";
    [StringLength(500)] public string? MoTa { get; set; }
    public ICollection<NganhHoc> NganhHocs { get; set; } = new List<NganhHoc>();
}

public class NganhHoc : BaseEntity
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string MaNganh { get; set; } = "";
    [Required, StringLength(150)] public string TenNganh { get; set; } = "";
    [StringLength(500)] public string? MoTa { get; set; }
    public int KhoaId { get; set; }
    public Khoa? Khoa { get; set; }
    public ICollection<LopHoc> LopHocs { get; set; } = new List<LopHoc>();
}

public class LopHoc : BaseEntity
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string MaLop { get; set; } = "";
    [Required, StringLength(150)] public string TenLop { get; set; } = "";
    [StringLength(20)] public string? KhoaHoc { get; set; }
    [StringLength(150)] public string? CoVan { get; set; }
    public int NganhHocId { get; set; }
    public NganhHoc? NganhHoc { get; set; }
    public ICollection<SinhVien> SinhViens { get; set; } = new List<SinhVien>();
}

public class SinhVien : BaseEntity
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string MaSinhVien { get; set; } = "";
    [Required, StringLength(150)] public string HoTen { get; set; } = "";
    [DataType(DataType.Date)] public DateTime? NgaySinh { get; set; }
    [StringLength(10)] public string? GioiTinh { get; set; }
    [EmailAddress, StringLength(150)] public string? Email { get; set; }
    [Phone, StringLength(20)] public string? DienThoai { get; set; }
    [StringLength(20)] public string? KhoaHoc { get; set; }
    [StringLength(30)] public string TrangThaiHocTap { get; set; } = "Dang hoc";
    public int LopHocId { get; set; }
    public LopHoc? LopHoc { get; set; }
    public ICollection<KetQuaThi> KetQuaThis { get; set; } = new List<KetQuaThi>();
}

public class TaiKhoan : BaseEntity
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string TenDangNhap { get; set; } = "";
    [Required] public string MatKhauHash { get; set; } = "";
    [Required, StringLength(20)] public string VaiTro { get; set; } = "User";
    [StringLength(150)] public string? HoTen { get; set; }
    public int? SinhVienId { get; set; }
    public SinhVien? SinhVien { get; set; }
}
