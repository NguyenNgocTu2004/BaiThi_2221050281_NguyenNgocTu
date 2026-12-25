using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoMVC.Models;

public class NgoaiNgu : BaseEntity
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string MaNgoaiNgu { get; set; } = "";
    [Required, StringLength(100)] public string TenNgoaiNgu { get; set; } = "";
    [StringLength(500)] public string? MoTa { get; set; }
    public ICollection<ChungChi> ChungChis { get; set; } = new List<ChungChi>();
}

public class ChungChi : BaseEntity
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string MaChungChi { get; set; } = "";
    [Required, StringLength(100)] public string TenChungChi { get; set; } = "";
    [StringLength(150)] public string? DonViCap { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal ThangDiemToiDa { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal DiemToiThieu { get; set; }
    public int? ThoiHanHieuLucNam { get; set; }
    [StringLength(500)] public string? MoTa { get; set; }
    public int NgoaiNguId { get; set; }
    public NgoaiNgu? NgoaiNgu { get; set; }
}

public class ChuanDauRa : BaseEntity
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string MaChuan { get; set; } = "";
    [Required, StringLength(150)] public string TenChuan { get; set; } = "";
    public int NgoaiNguId { get; set; }
    public NgoaiNgu? NgoaiNgu { get; set; }
    public int? NganhHocId { get; set; }
    public NganhHoc? NganhHoc { get; set; }
    public int? ChungChiId { get; set; }
    public ChungChi? ChungChi { get; set; }
    [StringLength(20)] public string? KhoaHocApDung { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal MucDiemYeuCau { get; set; }
    [DataType(DataType.Date)] public DateTime NgayBatDau { get; set; }
    [DataType(DataType.Date)] public DateTime? NgayKetThuc { get; set; }
    [StringLength(500)] public string? MoTa { get; set; }
}

public class KyThi : BaseEntity
{
    public int Id { get; set; }
    [Required, StringLength(20)] public string MaKyThi { get; set; } = "";
    [Required, StringLength(150)] public string TenKyThi { get; set; } = "";
    [StringLength(50)] public string? DotThi { get; set; }
    [DataType(DataType.Date)] public DateTime NgayThi { get; set; }
    [StringLength(200)] public string? DiaDiem { get; set; }
    [StringLength(150)] public string? DonViToChuc { get; set; }
    [DataType(DataType.Date)] public DateTime? HanDangKy { get; set; }
    [StringLength(30)] public string TrangThai { get; set; } = "Sap dien ra";
    [StringLength(500)] public string? GhiChu { get; set; }
    public int NgoaiNguId { get; set; }
    public NgoaiNgu? NgoaiNgu { get; set; }
    public int? ChungChiId { get; set; }
    public ChungChi? ChungChi { get; set; }
    public ICollection<KetQuaThi> KetQuaThis { get; set; } = new List<KetQuaThi>();
    public ICollection<ThiSinh> ThiSinhs { get; set; } = new List<ThiSinh>();
}

public class ThiSinh
{
    public int Id { get; set; }
    public int SinhVienId { get; set; }
    public SinhVien? SinhVien { get; set; }
    public int KyThiId { get; set; }
    public KyThi? KyThi { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    [StringLength(30)] public string TrangThai { get; set; } = "Da dang ky";
}

public class KetQuaThi : BaseEntity
{
    public int Id { get; set; }
    [Required, StringLength(30)] public string MaKetQua { get; set; } = "";
    public int SinhVienId { get; set; }
    public SinhVien? SinhVien { get; set; }
    public int KyThiId { get; set; }
    public KyThi? KyThi { get; set; }
    public int ChungChiId { get; set; }
    public ChungChi? ChungChi { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal DiemThanhPhan { get; set; }
    [Column(TypeName = "decimal(18,2)")] public decimal TongDiem { get; set; }
    [StringLength(50)] public string? XepLoai { get; set; }
    [StringLength(100)] public string? SoHieuChungChi { get; set; }
    [DataType(DataType.Date)] public DateTime? NgayCap { get; set; }
    [DataType(DataType.Date)] public DateTime? NgayHetHan { get; set; }
    [StringLength(30)] public string TrangThaiXacMinh { get; set; } = "Cho xac minh";
    [StringLength(30)] public string KetLuan { get; set; } = "Cho xac minh";
    [StringLength(500)] public string? TepMinhChung { get; set; }
}
