namespace QLSV.UI;

partial class FrmMain
{
    private System.ComponentModel.IContainer components = null;

    private TabControl tabs;
    private TabPage tabSinhVien;
    private TabPage tabLop;
    private DataGridView dgvSv;
    private DataGridView dgvLop;

    // SinhVien layout (like screenshot)
    private SplitContainer splitSv;
    private GroupBox grpSv;
    private TableLayoutPanel tblSv;
    private Label lblMaSv;
    private Label lblHoTen;
    private Label lblNgaySinh;
    private Label lblGioiTinh;
    private Label lblDiaChi;
    private Label lblLop;
    private TextBox txtMaSV;
    private TextBox txtHoTen;
    private DateTimePicker dtNgaySinh;
    private ComboBox cboGioiTinh;
    private TextBox txtDiaChi;
    private ComboBox cboLop;
    private FlowLayoutPanel pnlSvButtons;
    private Button btnSvAdd;
    private Button btnSvEdit;
    private Button btnSvDelete;
    private Button btnSvRefresh;
    private Panel pnlSvRightTop;
    private Label lblSearch;
    private TextBox txtSearch;

    // Lop tab layout (similar to SinhVien)
    private SplitContainer splitLop;
    private GroupBox grpLop;
    private TableLayoutPanel tblLop;
    private Label lblMaLop;
    private Label lblTenLop;
    private TextBox txtMaLop;
    private TextBox txtTenLop;
    private FlowLayoutPanel pnlLopButtons;
    private Button btnLopAdd;
    private Button btnLopEdit;
    private Button btnLopDelete;
    private Button btnLopRefresh;
    private Panel pnlLopRightTop;
    private Label lblSearchLop;
    private TextBox txtSearchLop;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tabs = new TabControl();
        tabSinhVien = new TabPage();
        splitSv = new SplitContainer();
        grpSv = new GroupBox();
        tblSv = new TableLayoutPanel();
        lblMaSv = new Label();
        txtMaSV = new TextBox();
        lblHoTen = new Label();
        txtHoTen = new TextBox();
        lblNgaySinh = new Label();
        dtNgaySinh = new DateTimePicker();
        lblGioiTinh = new Label();
        cboGioiTinh = new ComboBox();
        lblDiaChi = new Label();
        txtDiaChi = new TextBox();
        lblLop = new Label();
        cboLop = new ComboBox();
        pnlSvButtons = new FlowLayoutPanel();
        btnSvAdd = new Button();
        btnSvEdit = new Button();
        btnSvDelete = new Button();
        btnSvRefresh = new Button();
        dgvSv = new DataGridView();
        pnlSvRightTop = new Panel();
        txtSearch = new TextBox();
        lblSearch = new Label();
        tabLop = new TabPage();
        splitLop = new SplitContainer();
        grpLop = new GroupBox();
        tblLop = new TableLayoutPanel();
        lblMaLop = new Label();
        txtMaLop = new TextBox();
        lblTenLop = new Label();
        txtTenLop = new TextBox();
        pnlLopButtons = new FlowLayoutPanel();
        btnLopAdd = new Button();
        btnLopEdit = new Button();
        btnLopDelete = new Button();
        btnLopRefresh = new Button();
        dgvLop = new DataGridView();
        pnlLopRightTop = new Panel();
        txtSearchLop = new TextBox();
        lblSearchLop = new Label();
        tabs.SuspendLayout();
        tabSinhVien.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitSv).BeginInit();
        splitSv.Panel1.SuspendLayout();
        splitSv.Panel2.SuspendLayout();
        splitSv.SuspendLayout();
        grpSv.SuspendLayout();
        tblSv.SuspendLayout();
        pnlSvButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvSv).BeginInit();
        pnlSvRightTop.SuspendLayout();
        tabLop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitLop).BeginInit();
        splitLop.Panel1.SuspendLayout();
        splitLop.Panel2.SuspendLayout();
        splitLop.SuspendLayout();
        grpLop.SuspendLayout();
        tblLop.SuspendLayout();
        pnlLopButtons.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLop).BeginInit();
        pnlLopRightTop.SuspendLayout();
        SuspendLayout();
        // 
        // tabs
        // 
        tabs.Controls.Add(tabSinhVien);
        tabs.Controls.Add(tabLop);
        tabs.Dock = DockStyle.Fill;
        tabs.Location = new Point(0, 0);
        tabs.Name = "tabs";
        tabs.SelectedIndex = 0;
        tabs.Size = new Size(1100, 650);
        tabs.TabIndex = 0;
        // 
        // tabSinhVien
        // 
        tabSinhVien.Controls.Add(splitSv);
        tabSinhVien.Location = new Point(4, 24);
        tabSinhVien.Name = "tabSinhVien";
        tabSinhVien.Padding = new Padding(3);
        tabSinhVien.Size = new Size(1092, 622);
        tabSinhVien.TabIndex = 0;
        tabSinhVien.Text = "Sinh viên";
        tabSinhVien.UseVisualStyleBackColor = true;
        // 
        // splitSv
        // 
        splitSv.Dock = DockStyle.Fill;
        splitSv.FixedPanel = FixedPanel.Panel1;
        splitSv.Location = new Point(3, 3);
        splitSv.Name = "splitSv";
        // 
        // splitSv.Panel1
        // 
        splitSv.Panel1.Controls.Add(grpSv);
        // 
        // splitSv.Panel2
        // 
        splitSv.Panel2.Controls.Add(dgvSv);
        splitSv.Panel2.Controls.Add(pnlSvRightTop);
        splitSv.Size = new Size(1086, 616);
        splitSv.SplitterDistance = 360;
        splitSv.TabIndex = 0;
        // 
        // grpSv
        // 
        grpSv.Controls.Add(tblSv);
        grpSv.Dock = DockStyle.Fill;
        grpSv.Location = new Point(0, 0);
        grpSv.Name = "grpSv";
        grpSv.Padding = new Padding(10);
        grpSv.Size = new Size(360, 616);
        grpSv.TabIndex = 0;
        grpSv.TabStop = false;
        grpSv.Text = "Thông tin sinh viên";
        // 
        // tblSv
        // 
        tblSv.ColumnCount = 2;
        tblSv.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        tblSv.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblSv.Controls.Add(lblMaSv, 0, 0);
        tblSv.Controls.Add(txtMaSV, 1, 0);
        tblSv.Controls.Add(lblHoTen, 0, 1);
        tblSv.Controls.Add(txtHoTen, 1, 1);
        tblSv.Controls.Add(lblNgaySinh, 0, 2);
        tblSv.Controls.Add(dtNgaySinh, 1, 2);
        tblSv.Controls.Add(lblGioiTinh, 0, 3);
        tblSv.Controls.Add(cboGioiTinh, 1, 3);
        tblSv.Controls.Add(lblDiaChi, 0, 4);
        tblSv.Controls.Add(txtDiaChi, 1, 4);
        tblSv.Controls.Add(lblLop, 0, 5);
        tblSv.Controls.Add(cboLop, 1, 5);
        tblSv.Controls.Add(pnlSvButtons, 1, 6);
        tblSv.Dock = DockStyle.Top;
        tblSv.Location = new Point(10, 26);
        tblSv.Name = "tblSv";
        tblSv.RowCount = 8;
        tblSv.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tblSv.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tblSv.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tblSv.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tblSv.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tblSv.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tblSv.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
        tblSv.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblSv.Size = new Size(340, 330);
        tblSv.TabIndex = 0;
        // 
        // lblMaSv
        // 
        lblMaSv.Dock = DockStyle.Fill;
        lblMaSv.Location = new Point(3, 0);
        lblMaSv.Name = "lblMaSv";
        lblMaSv.Size = new Size(84, 40);
        lblMaSv.TabIndex = 0;
        lblMaSv.Text = "Mã SV";
        lblMaSv.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtMaSV
        // 
        txtMaSV.Dock = DockStyle.Fill;
        txtMaSV.Location = new Point(93, 3);
        txtMaSV.Name = "txtMaSV";
        txtMaSV.Size = new Size(244, 23);
        txtMaSV.TabIndex = 1;
        // 
        // lblHoTen
        // 
        lblHoTen.Dock = DockStyle.Fill;
        lblHoTen.Location = new Point(3, 40);
        lblHoTen.Name = "lblHoTen";
        lblHoTen.Size = new Size(84, 40);
        lblHoTen.TabIndex = 2;
        lblHoTen.Text = "Họ tên";
        lblHoTen.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtHoTen
        // 
        txtHoTen.Dock = DockStyle.Fill;
        txtHoTen.Location = new Point(93, 43);
        txtHoTen.Name = "txtHoTen";
        txtHoTen.Size = new Size(244, 23);
        txtHoTen.TabIndex = 3;
        // 
        // lblNgaySinh
        // 
        lblNgaySinh.Dock = DockStyle.Fill;
        lblNgaySinh.Location = new Point(3, 80);
        lblNgaySinh.Name = "lblNgaySinh";
        lblNgaySinh.Size = new Size(84, 40);
        lblNgaySinh.TabIndex = 4;
        lblNgaySinh.Text = "Ngày sinh";
        lblNgaySinh.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // dtNgaySinh
        // 
        dtNgaySinh.Dock = DockStyle.Left;
        dtNgaySinh.Format = DateTimePickerFormat.Short;
        dtNgaySinh.Location = new Point(93, 83);
        dtNgaySinh.Name = "dtNgaySinh";
        dtNgaySinh.Size = new Size(160, 23);
        dtNgaySinh.TabIndex = 5;
        // 
        // lblGioiTinh
        // 
        lblGioiTinh.Dock = DockStyle.Fill;
        lblGioiTinh.Location = new Point(3, 120);
        lblGioiTinh.Name = "lblGioiTinh";
        lblGioiTinh.Size = new Size(84, 40);
        lblGioiTinh.TabIndex = 6;
        lblGioiTinh.Text = "Giới tính";
        lblGioiTinh.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cboGioiTinh
        // 
        cboGioiTinh.Dock = DockStyle.Left;
        cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
        cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
        cboGioiTinh.Location = new Point(93, 123);
        cboGioiTinh.Name = "cboGioiTinh";
        cboGioiTinh.Size = new Size(160, 23);
        cboGioiTinh.TabIndex = 7;
        // 
        // lblDiaChi
        // 
        lblDiaChi.Dock = DockStyle.Fill;
        lblDiaChi.Location = new Point(3, 160);
        lblDiaChi.Name = "lblDiaChi";
        lblDiaChi.Size = new Size(84, 40);
        lblDiaChi.TabIndex = 8;
        lblDiaChi.Text = "Địa chỉ";
        lblDiaChi.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtDiaChi
        // 
        txtDiaChi.Dock = DockStyle.Fill;
        txtDiaChi.Location = new Point(93, 163);
        txtDiaChi.Name = "txtDiaChi";
        txtDiaChi.Size = new Size(244, 23);
        txtDiaChi.TabIndex = 9;
        // 
        // lblLop
        // 
        lblLop.Dock = DockStyle.Fill;
        lblLop.Location = new Point(3, 200);
        lblLop.Name = "lblLop";
        lblLop.Size = new Size(84, 40);
        lblLop.TabIndex = 10;
        lblLop.Text = "Lớp";
        lblLop.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cboLop
        // 
        cboLop.Dock = DockStyle.Left;
        cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLop.Location = new Point(93, 203);
        cboLop.Name = "cboLop";
        cboLop.Size = new Size(220, 23);
        cboLop.TabIndex = 11;
        // 
        // pnlSvButtons
        // 
        pnlSvButtons.Controls.Add(btnSvAdd);
        pnlSvButtons.Controls.Add(btnSvEdit);
        pnlSvButtons.Controls.Add(btnSvDelete);
        pnlSvButtons.Controls.Add(btnSvRefresh);
        pnlSvButtons.Dock = DockStyle.Fill;
        pnlSvButtons.Location = new Point(93, 243);
        pnlSvButtons.Name = "pnlSvButtons";
        pnlSvButtons.Size = new Size(244, 84);
        pnlSvButtons.TabIndex = 12;
        // 
        // btnSvAdd
        // 
        btnSvAdd.Location = new Point(3, 3);
        btnSvAdd.Name = "btnSvAdd";
        btnSvAdd.Size = new Size(80, 28);
        btnSvAdd.TabIndex = 0;
        btnSvAdd.Text = "Thêm";
        // 
        // btnSvEdit
        // 
        btnSvEdit.Location = new Point(89, 3);
        btnSvEdit.Name = "btnSvEdit";
        btnSvEdit.Size = new Size(80, 28);
        btnSvEdit.TabIndex = 1;
        btnSvEdit.Text = "Sửa";
        // 
        // btnSvDelete
        // 
        btnSvDelete.Location = new Point(3, 37);
        btnSvDelete.Name = "btnSvDelete";
        btnSvDelete.Size = new Size(80, 28);
        btnSvDelete.TabIndex = 2;
        btnSvDelete.Text = "Xóa";
        // 
        // btnSvRefresh
        // 
        btnSvRefresh.Location = new Point(89, 37);
        btnSvRefresh.Name = "btnSvRefresh";
        btnSvRefresh.Size = new Size(80, 28);
        btnSvRefresh.TabIndex = 3;
        btnSvRefresh.Text = "Làm mới";
        // 
        // dgvSv
        // 
        dgvSv.AllowUserToAddRows = false;
        dgvSv.AllowUserToDeleteRows = false;
        dgvSv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvSv.Dock = DockStyle.Fill;
        dgvSv.Location = new Point(0, 44);
        dgvSv.MultiSelect = false;
        dgvSv.Name = "dgvSv";
        dgvSv.ReadOnly = true;
        dgvSv.RowHeadersWidth = 51;
        dgvSv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSv.Size = new Size(722, 572);
        dgvSv.TabIndex = 2;
        // 
        // pnlSvRightTop
        // 
        pnlSvRightTop.Controls.Add(txtSearch);
        pnlSvRightTop.Controls.Add(lblSearch);
        pnlSvRightTop.Dock = DockStyle.Top;
        pnlSvRightTop.Location = new Point(0, 0);
        pnlSvRightTop.Name = "pnlSvRightTop";
        pnlSvRightTop.Padding = new Padding(8, 8, 8, 0);
        pnlSvRightTop.Size = new Size(722, 44);
        pnlSvRightTop.TabIndex = 3;
        // 
        // txtSearch
        // 
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Location = new Point(80, 9);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(1152, 23);
        txtSearch.TabIndex = 1;
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(8, 12);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(57, 15);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Tìm kiếm";
        // 
        // tabLop
        // 
        tabLop.Controls.Add(splitLop);
        tabLop.Location = new Point(4, 24);
        tabLop.Name = "tabLop";
        tabLop.Padding = new Padding(3);
        tabLop.Size = new Size(1092, 622);
        tabLop.TabIndex = 1;
        tabLop.Text = "Lớp";
        tabLop.UseVisualStyleBackColor = true;
        // 
        // splitLop
        // 
        splitLop.Dock = DockStyle.Fill;
        splitLop.FixedPanel = FixedPanel.Panel1;
        splitLop.Location = new Point(3, 3);
        splitLop.Name = "splitLop";
        // 
        // splitLop.Panel1
        // 
        splitLop.Panel1.Controls.Add(grpLop);
        // 
        // splitLop.Panel2
        // 
        splitLop.Panel2.Controls.Add(dgvLop);
        splitLop.Panel2.Controls.Add(pnlLopRightTop);
        splitLop.Size = new Size(1086, 616);
        splitLop.SplitterDistance = 360;
        splitLop.TabIndex = 0;
        // 
        // grpLop
        // 
        grpLop.Controls.Add(tblLop);
        grpLop.Dock = DockStyle.Fill;
        grpLop.Location = new Point(0, 0);
        grpLop.Name = "grpLop";
        grpLop.Padding = new Padding(10);
        grpLop.Size = new Size(360, 616);
        grpLop.TabIndex = 0;
        grpLop.TabStop = false;
        grpLop.Text = "Thông tin lớp";
        // 
        // tblLop
        // 
        tblLop.ColumnCount = 2;
        tblLop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        tblLop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblLop.Controls.Add(lblMaLop, 0, 0);
        tblLop.Controls.Add(txtMaLop, 1, 0);
        tblLop.Controls.Add(lblTenLop, 0, 1);
        tblLop.Controls.Add(txtTenLop, 1, 1);
        tblLop.Controls.Add(pnlLopButtons, 1, 2);
        tblLop.Dock = DockStyle.Top;
        tblLop.Location = new Point(10, 26);
        tblLop.Name = "tblLop";
        tblLop.RowCount = 4;
        tblLop.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tblLop.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        tblLop.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
        tblLop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblLop.Size = new Size(340, 190);
        tblLop.TabIndex = 0;
        // 
        // lblMaLop
        // 
        lblMaLop.Dock = DockStyle.Fill;
        lblMaLop.Location = new Point(3, 0);
        lblMaLop.Name = "lblMaLop";
        lblMaLop.Size = new Size(84, 40);
        lblMaLop.TabIndex = 0;
        lblMaLop.Text = "Mã lớp";
        lblMaLop.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtMaLop
        // 
        txtMaLop.Dock = DockStyle.Fill;
        txtMaLop.Location = new Point(93, 3);
        txtMaLop.Name = "txtMaLop";
        txtMaLop.Size = new Size(244, 23);
        txtMaLop.TabIndex = 1;
        // 
        // lblTenLop
        // 
        lblTenLop.Dock = DockStyle.Fill;
        lblTenLop.Location = new Point(3, 40);
        lblTenLop.Name = "lblTenLop";
        lblTenLop.Size = new Size(84, 40);
        lblTenLop.TabIndex = 2;
        lblTenLop.Text = "Tên lớp";
        lblTenLop.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtTenLop
        // 
        txtTenLop.Dock = DockStyle.Fill;
        txtTenLop.Location = new Point(93, 43);
        txtTenLop.Name = "txtTenLop";
        txtTenLop.Size = new Size(244, 23);
        txtTenLop.TabIndex = 3;
        // 
        // pnlLopButtons
        // 
        pnlLopButtons.Controls.Add(btnLopAdd);
        pnlLopButtons.Controls.Add(btnLopEdit);
        pnlLopButtons.Controls.Add(btnLopDelete);
        pnlLopButtons.Controls.Add(btnLopRefresh);
        pnlLopButtons.Dock = DockStyle.Fill;
        pnlLopButtons.Location = new Point(93, 83);
        pnlLopButtons.Name = "pnlLopButtons";
        pnlLopButtons.Size = new Size(244, 84);
        pnlLopButtons.TabIndex = 4;
        // 
        // btnLopAdd
        // 
        btnLopAdd.Location = new Point(3, 3);
        btnLopAdd.Name = "btnLopAdd";
        btnLopAdd.Size = new Size(90, 25);
        btnLopAdd.TabIndex = 0;
        btnLopAdd.Text = "Thêm lớp";
        btnLopAdd.UseVisualStyleBackColor = true;
        // 
        // btnLopEdit
        // 
        btnLopEdit.Location = new Point(99, 3);
        btnLopEdit.Name = "btnLopEdit";
        btnLopEdit.Size = new Size(90, 25);
        btnLopEdit.TabIndex = 1;
        btnLopEdit.Text = "Sửa lớp";
        btnLopEdit.UseVisualStyleBackColor = true;
        // 
        // btnLopDelete
        // 
        btnLopDelete.Location = new Point(3, 34);
        btnLopDelete.Name = "btnLopDelete";
        btnLopDelete.Size = new Size(90, 25);
        btnLopDelete.TabIndex = 2;
        btnLopDelete.Text = "Xóa lớp";
        btnLopDelete.UseVisualStyleBackColor = true;
        // 
        // btnLopRefresh
        // 
        btnLopRefresh.Location = new Point(99, 34);
        btnLopRefresh.Name = "btnLopRefresh";
        btnLopRefresh.Size = new Size(90, 25);
        btnLopRefresh.TabIndex = 3;
        btnLopRefresh.Text = "Tải lại";
        btnLopRefresh.UseVisualStyleBackColor = true;
        // 
        // dgvLop
        // 
        dgvLop.AllowUserToAddRows = false;
        dgvLop.AllowUserToDeleteRows = false;
        dgvLop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvLop.Dock = DockStyle.Fill;
        dgvLop.Location = new Point(0, 44);
        dgvLop.MultiSelect = false;
        dgvLop.Name = "dgvLop";
        dgvLop.ReadOnly = true;
        dgvLop.RowHeadersWidth = 51;
        dgvLop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLop.Size = new Size(722, 572);
        dgvLop.TabIndex = 2;
        // 
        // pnlLopRightTop
        // 
        pnlLopRightTop.Controls.Add(txtSearchLop);
        pnlLopRightTop.Controls.Add(lblSearchLop);
        pnlLopRightTop.Dock = DockStyle.Top;
        pnlLopRightTop.Location = new Point(0, 0);
        pnlLopRightTop.Name = "pnlLopRightTop";
        pnlLopRightTop.Padding = new Padding(8, 8, 8, 0);
        pnlLopRightTop.Size = new Size(722, 44);
        pnlLopRightTop.TabIndex = 3;
        // 
        // txtSearchLop
        // 
        txtSearchLop.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearchLop.Location = new Point(80, 9);
        txtSearchLop.Name = "txtSearchLop";
        txtSearchLop.Size = new Size(630, 23);
        txtSearchLop.TabIndex = 1;
        // 
        // lblSearchLop
        // 
        lblSearchLop.AutoSize = true;
        lblSearchLop.Location = new Point(8, 12);
        lblSearchLop.Name = "lblSearchLop";
        lblSearchLop.Size = new Size(57, 15);
        lblSearchLop.TabIndex = 0;
        lblSearchLop.Text = "Tìm kiếm";
        // 
        // FrmMain
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1100, 650);
        Controls.Add(tabs);
        Name = "FrmMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "QLSV";
        WindowState = FormWindowState.Maximized;
        tabs.ResumeLayout(false);
        tabSinhVien.ResumeLayout(false);
        splitSv.Panel1.ResumeLayout(false);
        splitSv.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitSv).EndInit();
        splitSv.ResumeLayout(false);
        grpSv.ResumeLayout(false);
        tblSv.ResumeLayout(false);
        tblSv.PerformLayout();
        pnlSvButtons.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvSv).EndInit();
        pnlSvRightTop.ResumeLayout(false);
        pnlSvRightTop.PerformLayout();
        tabLop.ResumeLayout(false);
        splitLop.Panel1.ResumeLayout(false);
        splitLop.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitLop).EndInit();
        splitLop.ResumeLayout(false);
        grpLop.ResumeLayout(false);
        tblLop.ResumeLayout(false);
        tblLop.PerformLayout();
        pnlLopButtons.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvLop).EndInit();
        pnlLopRightTop.ResumeLayout(false);
        pnlLopRightTop.PerformLayout();
        ResumeLayout(false);
    }
}

