namespace QLSV.DTO;

public sealed class TaiKhoanDto
{
    public required string Username { get; init; }
    public required string PasswordHash { get; init; }
    public bool IsActive { get; init; }
}

public sealed class LopDto
{
    public required string MaLop { get; init; }
    public required string TenLop { get; init; }
}

public sealed class SinhVienDto
{
    public required string MaSV { get; init; }
    public required string HoTen { get; init; }
    public DateTime NgaySinh { get; init; }
    public bool GioiTinh { get; init; }
    public string DiaChi { get; init; } = "";
    public required string MaLop { get; init; }
    public string? TenLop { get; init; }
}
