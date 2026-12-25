using DemoMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(AppDbContext db, IConfiguration configuration, IWebHostEnvironment environment)
    {
        await db.Database.EnsureCreatedAsync();
        await EnsureCompatibleSchemaAsync(db);

        var khoa = await db.Khoas.FirstOrDefaultAsync(x => x.MaKhoa == "CNTT");
        if (khoa == null)
        {
            khoa = new Khoa { MaKhoa = "CNTT", TenKhoa = "Công nghệ thông tin", MoTa = "Khoa Công nghệ thông tin" };
            db.Khoas.Add(khoa);
            await db.SaveChangesAsync();
        }

        var nganh = await db.NganhHocs.FirstOrDefaultAsync(x => x.MaNganh == "CNTT");
        if (nganh == null)
        {
            nganh = new NganhHoc { MaNganh = "CNTT", TenNganh = "Công nghệ thông tin", KhoaId = khoa.Id };
            db.NganhHocs.Add(nganh);
            await db.SaveChangesAsync();
        }

        var classA = await GetOrCreateClass(db, nganh.Id, "CNTT-K66A", "CNTT K66A");
        var classB = await GetOrCreateClass(db, nganh.Id, "CNTT-K66B", "CNTT K66B");

        var students = new (string Code, string Name, string Gender, string Birth)[]
        {
            ("2521050001","Nguyễn Minh Anh","Nữ","2007-01-15"), ("2521050002","Trần Đức Anh","Nam","2007-02-22"),
            ("2521050003","Lê Hoàng Nam","Nam","2007-03-08"), ("2521050004","Phạm Quang Huy","Nam","2007-04-19"),
            ("2521050005","Hoàng Minh Đức","Nam","2007-05-27"), ("2521050006","Nguyễn Thành Đạt","Nam","2007-06-11"),
            ("2521050007","Trần Ngọc Linh","Nữ","2007-07-03"), ("2521050008","Phạm Thu Hà","Nữ","2007-08-14"),
            ("2521050009","Đỗ Khánh Vy","Nữ","2007-09-25"), ("2521050010","Nguyễn Hải Đăng","Nam","2007-10-06"),
            ("2521050011","Bùi Quốc Bảo","Nam","2007-11-18"), ("2521050012","Vũ Tuấn Kiệt","Nam","2007-12-09"),
            ("2521050013","Đặng Minh Quân","Nam","2007-01-29"), ("2521050014","Nguyễn Phương Thảo","Nữ","2007-02-13"),
            ("2521050015","Trần Gia Hân","Nữ","2007-03-24"), ("2521050016","Lê Nhật Minh","Nam","2007-04-05"),
            ("2521050017","Phan Anh Tuấn","Nam","2007-05-16"), ("2521050018","Đỗ Minh Châu","Nữ","2007-06-28"),
            ("2521050019","Hoàng Anh Tú","Nam","2007-07-12"), ("2521050020","Nguyễn Khánh Toàn","Nam","2007-08-30")
        };
        var studentsByCode = new Dictionary<string, SinhVien>();
        for (var i = 0; i < students.Length; i++)
        {
            var item = students[i];
            var student = await db.SinhViens.FirstOrDefaultAsync(x => x.MaSinhVien == item.Code);
            if (student == null)
            {
                student = new SinhVien
                {
                    MaSinhVien = item.Code, HoTen = item.Name, GioiTinh = item.Gender,
                    NgaySinh = DateTime.Parse(item.Birth), Email = $"{item.Code}@student.example.edu.vn",
                    DienThoai = $"09{10000000 + i}", KhoaHoc = "2025-2029",
                    LopHocId = i < 10 ? classA.Id : classB.Id, TrangThaiHocTap = "Đang học"
                };
                db.SinhViens.Add(student);
                await db.SaveChangesAsync();
            }
            studentsByCode[item.Code] = student;
        }

        var languages = new Dictionary<string, NgoaiNgu>();
        foreach (var (code, name) in new[] { ("EN", "Tiếng Anh"), ("ZH", "Tiếng Trung"), ("JA", "Tiếng Nhật"), ("KO", "Tiếng Hàn") })
        {
            var language = await db.NgoaiNgus.FirstOrDefaultAsync(x => x.MaNgoaiNgu == code);
            if (language == null)
            {
                language = new NgoaiNgu { MaNgoaiNgu = code, TenNgoaiNgu = name };
                db.NgoaiNgus.Add(language);
                await db.SaveChangesAsync();
            }
            languages[code] = language;
        }

        var certificates = new Dictionary<string, ChungChi>();
        var certificateSeeds = new (string Code, string Name, string Language, decimal Max, decimal Min, int? Years, string Issuer)[]
        {
            ("VSTEP","VSTEP","EN",10m,3m,2,"Bộ Giáo dục và Đào tạo"),
            ("TOEIC","TOEIC","EN",990m,10m,2,"ETS"),
            ("IELTS","IELTS","EN",9m,1m,2,"British Council / IDP"),
            ("TOEFL","TOEFL iBT","EN",120m,0m,2,"ETS"),
            ("HSK","HSK","ZH",9m,1m,2,"Chinese Testing International"),
            ("JLPT","JLPT","JA",5m,1m,null,"Japan Foundation"),
            ("TOPIK","TOPIK","KO",6m,1m,2,"National Institute for International Education")
        };
        foreach (var item in certificateSeeds)
        {
            var certificate = await db.ChungChis.FirstOrDefaultAsync(x => x.MaChungChi == item.Code);
            if (certificate == null)
            {
                certificate = new ChungChi
                {
                    MaChungChi = item.Code, TenChungChi = item.Name, NgoaiNguId = languages[item.Language].Id,
                    ThangDiemToiDa = item.Max, DiemToiThieu = item.Min, ThoiHanHieuLucNam = item.Years,
                    DonViCap = item.Issuer, MoTa = "Dữ liệu danh mục mẫu; cấu hình minh họa, cần đối chiếu quy định áp dụng."
                };
                db.ChungChis.Add(certificate);
                await db.SaveChangesAsync();
            }
            else if (string.IsNullOrWhiteSpace(certificate.MoTa))
            {
                certificate.DiemToiThieu = item.Min;
                certificate.ThoiHanHieuLucNam ??= item.Years;
                certificate.MoTa = "Dữ liệu danh mục mẫu; cấu hình minh họa, cần đối chiếu quy định áp dụng.";
                certificate.UpdatedAt = DateTime.UtcNow;
                await db.SaveChangesAsync();
            }
            certificates[item.Code] = certificate;
        }

        var standards = new[]
        {
            ("CDR-CNTT-2025","Minh họa - CNTT khóa 2025-2029","EN","VSTEP","2025-2029",4.5m),
            ("CDR-CNTT-TOEIC-2025","Minh họa - TOEIC CNTT khóa 2025-2029","EN","TOEIC","2025-2029",450m),
            ("CDR-CNTT-IELTS-2025","Minh họa - IELTS CNTT khóa 2025-2029","EN","IELTS","2025-2029",4.5m)
        };
        foreach (var item in standards)
        {
            if (!await db.ChuanDauRas.AnyAsync(x => x.MaChuan == item.Item1))
                db.ChuanDauRas.Add(new ChuanDauRa
                {
                    MaChuan = item.Item1, TenChuan = item.Item2, NgoaiNguId = languages[item.Item3].Id,
                    ChungChiId = certificates[item.Item4].Id, NganhHocId = nganh.Id, KhoaHocApDung = item.Item5,
                    MucDiemYeuCau = item.Item6, NgayBatDau = new DateTime(2025, 1, 1),
                    MoTa = "ĐIỂM MINH HỌA, không phải quy định chính thức. Quản trị viên cần xác nhận và cập nhật."
                });
        }
        await db.SaveChangesAsync();

        var exams = new Dictionary<string, KyThi>();
        var examSeeds = new[]
        {
            ("VSTEP-2026-01","Thi VSTEP đợt 1 năm 2026","VSTEP",new DateTime(2026,3,14)),
            ("VSTEP-2026-02","Thi VSTEP đợt 2 năm 2026","VSTEP",new DateTime(2026,8,15)),
            ("TOEIC-2026-01","Thi TOEIC đợt 1 năm 2026","TOEIC",new DateTime(2026,5,16)),
            ("IELTS-2026-01","Thi IELTS đợt 1 năm 2026","IELTS",new DateTime(2026,10,10)),
            ("ENG-2027-01","Thi tiếng Anh chuẩn đầu ra đợt 1 năm 2027","VSTEP",new DateTime(2027,3,20))
        };
        foreach (var item in examSeeds)
        {
            var exam = await db.KyThis.FirstOrDefaultAsync(x => x.MaKyThi == item.Item1);
            if (exam == null)
            {
                exam = new KyThi
                {
                    MaKyThi = item.Item1, TenKyThi = item.Item2, DotThi = item.Item1.Split('-').Last(),
                    NgayThi = item.Item4, HanDangKy = item.Item4.AddDays(-14), DiaDiem = "Cơ sở chính",
                    DonViToChuc = "Trung tâm khảo thí", NgoaiNguId = languages["EN"].Id,
                    ChungChiId = certificates[item.Item3].Id,
                    TrangThai = item.Item4.Date < DateTime.Today ? "Da ket thuc" : "Sap dien ra",
                    GhiChu = "Kỳ thi mẫu"
                };
                db.KyThis.Add(exam);
                await db.SaveChangesAsync();
            }
            exams[item.Item1] = exam;
        }

        var registrations = new (int Student, string Exam)[]
        {
            (0,"VSTEP-2026-01"),(1,"VSTEP-2026-01"),(2,"VSTEP-2026-01"),(3,"VSTEP-2026-01"),(4,"VSTEP-2026-01"),
            (5,"TOEIC-2026-01"),(6,"TOEIC-2026-01"),(7,"TOEIC-2026-01"),(8,"IELTS-2026-01"),(9,"IELTS-2026-01"),
            (10,"ENG-2027-01"),(11,"ENG-2027-01")
        };
        for (var i = 0; i < registrations.Length; i++)
        {
            var pair = registrations[i];
            var studentCode = students[pair.Student].Code;
            var student = studentsByCode[studentCode];
            var exam = exams[pair.Exam];
            if (!await db.ThiSinhs.AnyAsync(x => x.SinhVienId == student.Id && x.KyThiId == exam.Id))
                db.ThiSinhs.Add(new ThiSinh { SinhVienId = student.Id, KyThiId = exam.Id });
        }
        await db.SaveChangesAsync();

        var resultSeeds = new (int Student, string Exam, string Certificate, decimal Score, string Verify, string Conclusion)[]
        {
            (0,"VSTEP-2026-01","VSTEP",6.5m,"Da xac minh","Dat"),
            (1,"VSTEP-2026-01","VSTEP",3.5m,"Da xac minh","Chua dat"),
            (2,"VSTEP-2026-01","VSTEP",5m,"Cho xac minh","Cho xac minh"),
            (5,"TOEIC-2026-01","TOEIC",520m,"Da xac minh","Dat"),
            (6,"TOEIC-2026-01","TOEIC",320m,"Da xac minh","Chua dat"),
            (8,"IELTS-2026-01","IELTS",5m,"Da xac minh","Dat")
        };
        for (var i = 0; i < resultSeeds.Length; i++)
        {
            var item = resultSeeds[i];
            var code = students[item.Student].Code;
            var student = studentsByCode[code];
            var exam = exams[item.Exam];
            if (!await db.KetQuaThis.AnyAsync(x => x.SinhVienId == student.Id && x.KyThiId == exam.Id))
            {
                db.KetQuaThis.Add(new KetQuaThi
                {
                    MaKetQua = $"SAMPLE-{i + 1:000}", SinhVienId = student.Id, KyThiId = exam.Id,
                    ChungChiId = certificates[item.Certificate].Id, DiemThanhPhan = item.Score, TongDiem = item.Score,
                    TrangThaiXacMinh = item.Verify, KetLuan = item.Conclusion,
                    NgayCap = item.Verify == "Da xac minh" ? exam.NgayThi.AddDays(10) : null,
                    NgayHetHan = item.Verify == "Da xac minh" ? exam.NgayThi.AddYears(2) : null
                });
            }
        }

        await SeedAccount(db, configuration, environment, "admin", "Admin", null);
        await SeedAccount(db, configuration, environment, "dp", "DP", null);
        if (environment.IsDevelopment())
        {
            var studentPassword = configuration["DemoAccounts:StudentPassword"] ?? "Student123!";
            foreach (var student in studentsByCode.Values)
            {
                var accountName = student.MaSinhVien;
                if (await db.TaiKhoans.AnyAsync(x => x.TenDangNhap == accountName)) continue;
                var account = new TaiKhoan { TenDangNhap = accountName, VaiTro = "User", HoTen = student.HoTen, SinhVienId = student.Id };
                account.MatKhauHash = new PasswordHasher<TaiKhoan>().HashPassword(account, studentPassword);
                db.TaiKhoans.Add(account);
            }
        }
        await db.SaveChangesAsync();
    }

    private static async Task<LopHoc> GetOrCreateClass(AppDbContext db, int majorId, string code, string name)
    {
        var item = await db.LopHocs.FirstOrDefaultAsync(x => x.MaLop == code);
        if (item != null) return item;
        item = new LopHoc { MaLop = code, TenLop = name, KhoaHoc = "2025-2029", NganhHocId = majorId };
        db.LopHocs.Add(item);
        await db.SaveChangesAsync();
        return item;
    }

    private static async Task SeedAccount(AppDbContext db, IConfiguration configuration, IWebHostEnvironment environment, string name, string role, int? studentId)
    {
        if (await db.TaiKhoans.AnyAsync(x => x.TenDangNhap == name)) return;
        var password = configuration[$"DemoAccounts:{name}Password"];
        if (string.IsNullOrEmpty(password) && environment.IsDevelopment())
            password = name == "admin" ? "Admin123!" : "Dp123!";
        if (string.IsNullOrEmpty(password)) return;
        var account = new TaiKhoan { TenDangNhap = name, VaiTro = role, HoTen = role == "Admin" ? "Quản trị viên" : "Cán bộ đào tạo", SinhVienId = studentId };
        account.MatKhauHash = new PasswordHasher<TaiKhoan>().HashPassword(account, password);
        db.TaiKhoans.Add(account);
    }

    private static async Task EnsureCompatibleSchemaAsync(AppDbContext db)
    {
        var columnsToEnsure = new Dictionary<string, string[]>
        {
            ["ChungChis"] = new[] { "DiemToiThieu TEXT NOT NULL DEFAULT '0'", "ThoiHanHieuLucNam INTEGER NULL" },
            ["ChuanDauRas"] = new[] { "ChungChiId INTEGER NULL" },
            ["KyThis"] = new[] { "GhiChu TEXT NULL" }
        };
        var connection = db.Database.GetDbConnection();
        await connection.OpenAsync();
        try
        {
            foreach (var (table, columns) in columnsToEnsure)
            {
                var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                await using (var command = connection.CreateCommand())
                {
                    command.CommandText = $"PRAGMA table_info(\"{table}\")";
                    await using var reader = await command.ExecuteReaderAsync();
                    while (await reader.ReadAsync()) existing.Add(reader.GetString(1));
                }
                foreach (var declaration in columns)
                {
                    var column = declaration.Split(' ')[0];
                    if (existing.Contains(column)) continue;
                    await using var alter = connection.CreateCommand();
                    alter.CommandText = $"ALTER TABLE \"{table}\" ADD COLUMN \"{column}\"{declaration.Substring(column.Length)}";
                    await alter.ExecuteNonQueryAsync();
                }
            }
            await using var create = connection.CreateCommand();
            create.CommandText = """
                CREATE TABLE IF NOT EXISTS "ThiSinhs" (
                    "Id" INTEGER NOT NULL CONSTRAINT "PK_ThiSinhs" PRIMARY KEY AUTOINCREMENT,
                    "SinhVienId" INTEGER NOT NULL,
                    "KyThiId" INTEGER NOT NULL,
                    "RegisteredAt" TEXT NOT NULL,
                    "TrangThai" TEXT NOT NULL,
                    CONSTRAINT "FK_ThiSinhs_SinhViens_SinhVienId" FOREIGN KEY ("SinhVienId") REFERENCES "SinhViens" ("Id") ON DELETE RESTRICT,
                    CONSTRAINT "FK_ThiSinhs_KyThis_KyThiId" FOREIGN KEY ("KyThiId") REFERENCES "KyThis" ("Id") ON DELETE RESTRICT
                );
                CREATE UNIQUE INDEX IF NOT EXISTS "IX_ThiSinhs_SinhVienId_KyThiId" ON "ThiSinhs" ("SinhVienId", "KyThiId");
                """;
            await create.ExecuteNonQueryAsync();
        }
        finally { await connection.CloseAsync(); }
    }
}
