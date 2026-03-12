using QLSV.BLL;
using QLSV.DTO;

namespace QLSV.UI;

public partial class FrmMain : Form
{
    private readonly string _username;

    private readonly SinhVienService _svService = new();
    private readonly LopService _lopService = new();

    private List<LopDto> _lops = [];

    public FrmMain(string username)
    {
        _username = username;

        InitializeComponent();
        Text = $"QLSV - Xin chào {_username}";

        dgvSv.AutoGenerateColumns = true;
        dgvLop.AutoGenerateColumns = true;

        cboGioiTinh.SelectedIndex = 0;

        btnSvAdd.Click += (_, _) => AddStudent();
        btnSvEdit.Click += (_, _) => EditStudent();
        btnSvDelete.Click += (_, _) => DeleteStudent();
        btnSvRefresh.Click += (_, _) => ClearStudentInputs();

        txtSearch.TextChanged += (_, _) => ReloadStudents();
        dgvSv.SelectionChanged += (_, _) => FillStudentInputsFromGrid();

        btnLopAdd.Click += (_, _) => AddClass();
        btnLopEdit.Click += (_, _) => EditClass();
        btnLopDelete.Click += (_, _) => DeleteClass();
        btnLopRefresh.Click += (_, _) => { ClearClassInputs(); ReloadLops(); ReloadClasses(); };

        txtSearchLop.TextChanged += (_, _) => ReloadClasses();
        dgvLop.SelectionChanged += (_, _) => FillClassInputsFromGrid();

        dgvSv.DoubleClick += (_, _) => EditStudent();
        dgvLop.DoubleClick += (_, _) => EditClass();

        Load += (_, _) =>
        {
            ReloadLops();
            ReloadStudents();
            ReloadClasses();
            ClearStudentInputs();
        };
    }

    private void ReloadLops()
    {
        _lops = _lopService.GetAll();

        cboLop.DataSource = _lops;
        cboLop.DisplayMember = nameof(LopDto.TenLop);
        cboLop.ValueMember = nameof(LopDto.MaLop);
    }

    private void ReloadStudents()
    {
        var keyword = txtSearch.Text?.Trim();
        if (string.IsNullOrWhiteSpace(keyword)) keyword = null;

        var data = _svService.GetAll(null, keyword)
            .Select(sv => new
            {
                sv.MaSV,
                sv.HoTen,
                NgaySinh = sv.NgaySinh.ToString("yyyy-MM-dd"),
                GioiTinh = sv.GioiTinh ? "Nam" : "Nữ",
                sv.DiaChi,
                sv.MaLop,
                sv.TenLop
            })
            .ToList();

        dgvSv.DataSource = data;
        dgvSv.Columns["MaLop"]!.Visible = false;
    }

    private void ReloadClasses()
    {
        var keyword = txtSearchLop.Text?.Trim();
        if (string.IsNullOrWhiteSpace(keyword)) keyword = null;

        var data = _lopService.GetAll()
            .Where(l => keyword == null || l.TenLop.Contains(keyword, StringComparison.CurrentCultureIgnoreCase))
            .Select(l => new { l.MaLop, l.TenLop })
            .ToList();
        dgvLop.DataSource = data;
    }

    private string? GetSelectedMaSv()
    {
        if (dgvSv.CurrentRow?.DataBoundItem is null) return null;
        return Convert.ToString(dgvSv.CurrentRow.Cells["MaSV"].Value);
    }

    private string? GetSelectedMaLop()
    {
        if (dgvLop.CurrentRow?.DataBoundItem is null) return null;
        return Convert.ToString(dgvLop.CurrentRow.Cells["MaLop"].Value);
    }

    private void AddStudent()
    {
        try
        {
            var sv = GetStudentFromInputs(isUpdate: false);
            _svService.Add(sv);
            ReloadStudents();
            ClearStudentInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void EditStudent()
    {
        try
        {
            var sv = GetStudentFromInputs(isUpdate: true);
            _svService.Update(sv);
            ReloadStudents();
            ClearStudentInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteStudent()
    {
        var maSv = txtMaSV.Text.Trim();
        if (string.IsNullOrWhiteSpace(maSv)) return;

        if (MessageBox.Show($"Xóa sinh viên mã {maSv}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        _svService.Delete(maSv);
        ReloadStudents();
        ClearStudentInputs();
    }

    private void AddClass()
    {
        try
        {
            var ma = txtMaLop.Text.Trim();
            var ten = txtTenLop.Text.Trim();
            _lopService.Add(ma, ten);
            ClearClassInputs();
            ReloadLops();
            ReloadClasses();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void EditClass()
    {
        var maLop = GetSelectedMaLop();
        if (maLop is null) return;

        try
        {
            var ten = txtTenLop.Text.Trim();
            _lopService.Update(maLop, ten);
            ClearClassInputs();
            ReloadLops();
            ReloadClasses();
            ReloadStudents();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteClass()
    {
        var maLop = GetSelectedMaLop();
        if (maLop is null) return;

        if (MessageBox.Show($"Xóa lớp mã {maLop}?\n(Lưu ý: chỉ xóa được nếu lớp chưa có sinh viên)", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            return;

        _lopService.Delete(maLop);
        ReloadLops();
        ReloadClasses();
        ReloadStudents();
    }

    private void FillClassInputsFromGrid()
    {
        if (dgvLop.CurrentRow?.DataBoundItem is null) return;
        txtMaLop.Text = Convert.ToString(dgvLop.CurrentRow.Cells["MaLop"].Value) ?? "";
        txtTenLop.Text = Convert.ToString(dgvLop.CurrentRow.Cells["TenLop"].Value) ?? "";
    }

    private void ClearClassInputs()
    {
        txtMaLop.Text = "";
        txtTenLop.Text = "";
    }

    private void FillStudentInputsFromGrid()
    {
        if (dgvSv.CurrentRow?.DataBoundItem is null) return;
        txtMaSV.Text = Convert.ToString(dgvSv.CurrentRow.Cells["MaSV"].Value) ?? "";
        txtHoTen.Text = Convert.ToString(dgvSv.CurrentRow.Cells["HoTen"].Value) ?? "";

        var ns = Convert.ToString(dgvSv.CurrentRow.Cells["NgaySinh"].Value) ?? "";
        if (DateTime.TryParse(ns, out var d)) dtNgaySinh.Value = d;

        var gt = Convert.ToString(dgvSv.CurrentRow.Cells["GioiTinh"].Value) ?? "Nam";
        cboGioiTinh.SelectedIndex = string.Equals(gt, "Nữ", StringComparison.OrdinalIgnoreCase) ? 1 : 0;

        txtDiaChi.Text = Convert.ToString(dgvSv.CurrentRow.Cells["DiaChi"].Value) ?? "";
        var maLop = Convert.ToString(dgvSv.CurrentRow.Cells["MaLop"].Value);
        if (!string.IsNullOrEmpty(maLop))
            cboLop.SelectedValue = maLop;
    }

    private void ClearStudentInputs()
    {
        txtMaSV.Text = "";
        txtHoTen.Text = "";
        dtNgaySinh.Value = DateTime.Today;
        cboGioiTinh.SelectedIndex = 0;
        txtDiaChi.Text = "";
        if (_lops.Count > 0) cboLop.SelectedIndex = 0;
    }

    private SinhVienDto GetStudentFromInputs(bool isUpdate)
    {
        if (_lops.Count == 0) throw new InvalidOperationException("Chưa có lớp. Vui lòng thêm lớp trước.");

        var hoTen = txtHoTen.Text.Trim();
        if (string.IsNullOrWhiteSpace(hoTen)) throw new ArgumentException("Họ tên không được rỗng.");

        var maLop = Convert.ToString(cboLop.SelectedValue) ?? "";
        if (string.IsNullOrWhiteSpace(maLop)) throw new ArgumentException("Vui lòng chọn lớp.");

        var gioiTinh = cboGioiTinh.SelectedIndex != 1; // 0=Nam, 1=Nữ

        var maSv = "";
        if (isUpdate)
        {
            maSv = txtMaSV.Text.Trim();
            if (string.IsNullOrWhiteSpace(maSv))
                throw new ArgumentException("Vui lòng chọn sinh viên cần sửa.");
        }

        return new SinhVienDto
        {
            MaSV = isUpdate ? maSv : txtMaSV.Text.Trim(),
            HoTen = hoTen,
            NgaySinh = dtNgaySinh.Value.Date,
            GioiTinh = gioiTinh,
            DiaChi = txtDiaChi.Text.Trim(),
            MaLop = maLop
        };
    }
}

