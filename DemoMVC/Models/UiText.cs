namespace DemoMVC.Models;

public static class UiText
{
    public static string Display(string? value) => value switch
    {
        "Tieng Anh" => "Tiếng Anh",
        "Cong nghe thong tin" => "Công nghệ thông tin",
        "Ky thuat phan mem" => "Kỹ thuật phần mềm",
        "Chuan dau ra KTPM" => "Chuẩn đầu ra KTPM",
        "Bo GD&DT" => "Bộ GD&ĐT",
        "Nguyen Minh Anh" => "Nguyễn Minh Anh",
        "Thi VSTEP dot 1" => "Thi VSTEP đợt 1",
        "Thi VSTEP dot 2" => "Thi VSTEP đợt 2",
        "Thi TOEIC dot 1" => "Thi TOEIC đợt 1",
        "Thi IELTS dot 1" => "Thi IELTS đợt 1",
        "Thi tieng Anh chuan dau ra dot 1" => "Thi tiếng Anh chuẩn đầu ra đợt 1",
        "Nu" => "Nữ",
        "Khac" => "Khác",
        "Dang hoc" => "Đang học",
        "Bao luu" => "Bảo lưu",
        "Tot nghiep" => "Tốt nghiệp",
        "Sap dien ra" => "Sắp diễn ra",
        "Dang dang ky" => "Đang đăng ký",
        "Da ket thuc" => "Đã kết thúc",
        "Da huy" => "Đã hủy",
        "Da xac minh" => "Đã xác minh",
        "Cho xac minh" => "Chờ xác minh",
        "Dat" => "Đạt",
        "Chua dat" => "Chưa đạt",
        _ => value ?? string.Empty
    };
}
