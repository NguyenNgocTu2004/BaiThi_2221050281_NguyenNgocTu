using Microsoft.EntityFrameworkCore;
using DemoMVC.Models;

namespace DemoMVC.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Khoa> Khoas => Set<Khoa>();
    public DbSet<NganhHoc> NganhHocs => Set<NganhHoc>();
    public DbSet<LopHoc> LopHocs => Set<LopHoc>();
    public DbSet<SinhVien> SinhViens => Set<SinhVien>();
    public DbSet<TaiKhoan> TaiKhoans => Set<TaiKhoan>();
    public DbSet<NgoaiNgu> NgoaiNgus => Set<NgoaiNgu>();
    public DbSet<ChungChi> ChungChis => Set<ChungChi>();
    public DbSet<ChuanDauRa> ChuanDauRas => Set<ChuanDauRa>();
    public DbSet<KyThi> KyThis => Set<KyThi>();
    public DbSet<KetQuaThi> KetQuaThis => Set<KetQuaThi>();
    public DbSet<ThiSinh> ThiSinhs => Set<ThiSinh>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Khoa>().HasIndex(x => x.MaKhoa).IsUnique();
        b.Entity<NganhHoc>().HasIndex(x => x.MaNganh).IsUnique();
        b.Entity<LopHoc>().HasIndex(x => x.MaLop).IsUnique();
        b.Entity<SinhVien>().HasIndex(x => x.MaSinhVien).IsUnique();
        b.Entity<NgoaiNgu>().HasIndex(x => x.MaNgoaiNgu).IsUnique();
        b.Entity<ChungChi>().HasIndex(x => x.MaChungChi).IsUnique();
        b.Entity<KyThi>().HasIndex(x => x.MaKyThi).IsUnique();
        b.Entity<KetQuaThi>().HasIndex(x => x.MaKetQua).IsUnique();
        b.Entity<TaiKhoan>().HasIndex(x => x.TenDangNhap).IsUnique();
        b.Entity<ThiSinh>().HasIndex(x => new { x.SinhVienId, x.KyThiId }).IsUnique();
        b.Entity<ThiSinh>().HasOne(x => x.SinhVien).WithMany().HasForeignKey(x => x.SinhVienId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ThiSinh>().HasOne(x => x.KyThi).WithMany(x => x.ThiSinhs).HasForeignKey(x => x.KyThiId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<KetQuaThi>().HasOne(x => x.SinhVien).WithMany(x => x.KetQuaThis).HasForeignKey(x => x.SinhVienId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<KetQuaThi>().HasOne(x => x.KyThi).WithMany(x => x.KetQuaThis).HasForeignKey(x => x.KyThiId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ChuanDauRa>().HasOne(x => x.ChungChi).WithMany().HasForeignKey(x => x.ChungChiId).OnDelete(DeleteBehavior.Restrict);
    }
}
