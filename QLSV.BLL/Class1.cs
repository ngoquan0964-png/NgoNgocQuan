using QLSV.DAL;
using QLSV.DTO;

namespace QLSV.BLL;

public sealed class AuthService
{
    private readonly TaiKhoanRepository _repo = new();

    public bool Login(string username, string password, out string error)
    {
        error = "";
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            error = "Vui lòng nhập đầy đủ Username và Password.";
            return false;
        }

        var tk = _repo.GetByUsername(username.Trim());
        if (tk is null || !tk.IsActive)
        {
            error = "Tài khoản không tồn tại hoặc đã bị khóa.";
            return false;
        }

        var hash = PasswordHasher.Sha256Hex(password);
        if (!string.Equals(hash, tk.PasswordHash, StringComparison.OrdinalIgnoreCase))
        {
            error = "Sai mật khẩu.";
            return false;
        }

        return true;
    }
}

public sealed class LopService
{
    private readonly LopRepository _repo = new();

    public List<LopDto> GetAll() => _repo.GetAll();

    public void Add(string maLop, string tenLop)
    {
        if (string.IsNullOrWhiteSpace(maLop))
            throw new ArgumentException("Mã lớp không được rỗng.");
        if (string.IsNullOrWhiteSpace(tenLop))
            throw new ArgumentException("Tên lớp không được rỗng.");
        _repo.Insert(maLop.Trim(), tenLop.Trim());
    }

    public void Update(string maLop, string tenLop)
    {
        if (string.IsNullOrWhiteSpace(maLop)) throw new ArgumentException("Mã lớp không hợp lệ.");
        if (string.IsNullOrWhiteSpace(tenLop))
            throw new ArgumentException("Tên lớp không được rỗng.");
        _repo.Update(maLop.Trim(), tenLop.Trim());
    }

    public void Delete(string maLop)
    {
        if (string.IsNullOrWhiteSpace(maLop)) throw new ArgumentException("Mã lớp không hợp lệ.");
        _repo.Delete(maLop.Trim());
    }
}

public sealed class SinhVienService
{
    private readonly SinhVienRepository _repo = new();

    public List<SinhVienDto> GetAll(string? maLop = null, string? keyword = null)
        => _repo.GetAll(maLop, keyword);

    public void Add(SinhVienDto sv)
    {
        Validate(sv, isUpdate: false);
        _repo.Insert(sv);
    }

    public void Update(SinhVienDto sv)
    {
        Validate(sv, isUpdate: true);
        _repo.Update(sv);
    }

    public void Delete(string maSv)
    {
        if (string.IsNullOrWhiteSpace(maSv)) throw new ArgumentException("Mã SV không hợp lệ.");
        _repo.Delete(maSv.Trim());
    }

    private static void Validate(SinhVienDto sv, bool isUpdate)
    {
        if (string.IsNullOrWhiteSpace(sv.MaSV)) throw new ArgumentException("Mã SV không được rỗng.");
        if (string.IsNullOrWhiteSpace(sv.HoTen)) throw new ArgumentException("Họ tên không được rỗng.");
        if (string.IsNullOrWhiteSpace(sv.MaLop)) throw new ArgumentException("Vui lòng chọn lớp.");
        if (sv.NgaySinh.Year < 1900 || sv.NgaySinh > DateTime.Today)
            throw new ArgumentException("Ngày sinh không hợp lệ.");
    }
}
