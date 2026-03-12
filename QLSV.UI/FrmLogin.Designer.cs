namespace QLSV.UI;

partial class FrmLogin
{
    private System.ComponentModel.IContainer components = null;

    private Label lblTitle;
    private Label lblUsername;
    private Label lblPassword;
    private TextBox txtUsername;
    private TextBox txtPassword;
    private Button btnLogin;
    private TableLayoutPanel tableLayoutPanel1;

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
        lblTitle = new Label();
        lblUsername = new Label();
        lblPassword = new Label();
        txtUsername = new TextBox();
        txtPassword = new TextBox();
        btnLogin = new Button();
        tableLayoutPanel1 = new TableLayoutPanel();
        tableLayoutPanel1.SuspendLayout();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        tableLayoutPanel1.SetColumnSpan(lblTitle, 2);
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTitle.Location = new Point(3, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Padding = new Padding(0, 6, 0, 0);
        lblTitle.Size = new Size(378, 44);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "HỆ THỐNG QUẢN LÝ SINH VIÊN";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblUsername
        // 
        lblUsername.Dock = DockStyle.Fill;
        lblUsername.Location = new Point(3, 44);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(110, 44);
        lblUsername.TabIndex = 1;
        lblUsername.Text = "Tài khoản";
        lblUsername.TextAlign = ContentAlignment.MiddleLeft;
        lblUsername.Click += lblUsername_Click;
        // 
        // lblPassword
        // 
        lblPassword.Dock = DockStyle.Fill;
        lblPassword.Location = new Point(3, 88);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(110, 44);
        lblPassword.TabIndex = 2;
        lblPassword.Text = "Mật khẩu";
        lblPassword.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtUsername
        // 
        txtUsername.Dock = DockStyle.Fill;
        txtUsername.Location = new Point(119, 55);
        txtUsername.Margin = new Padding(3, 11, 3, 3);
        txtUsername.Name = "txtUsername";
        txtUsername.PlaceholderText = "Username";
        txtUsername.Size = new Size(262, 23);
        txtUsername.TabIndex = 3;
        // 
        // txtPassword
        // 
        txtPassword.Dock = DockStyle.Fill;
        txtPassword.Location = new Point(119, 99);
        txtPassword.Margin = new Padding(3, 11, 3, 3);
        txtPassword.Name = "txtPassword";
        txtPassword.PlaceholderText = "Password";
        txtPassword.Size = new Size(262, 23);
        txtPassword.TabIndex = 4;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // btnLogin
        // 
        btnLogin.Anchor = AnchorStyles.Right;
        btnLogin.Location = new Point(273, 141);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(108, 32);
        btnLogin.TabIndex = 5;
        btnLogin.Text = "Đăng nhập";
        btnLogin.UseVisualStyleBackColor = true;
        // 
        // tableLayoutPanel1
        // 
        tableLayoutPanel1.ColumnCount = 2;
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
        tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableLayoutPanel1.Controls.Add(lblTitle, 0, 0);
        tableLayoutPanel1.Controls.Add(lblUsername, 0, 1);
        tableLayoutPanel1.Controls.Add(lblPassword, 0, 2);
        tableLayoutPanel1.Controls.Add(txtUsername, 1, 1);
        tableLayoutPanel1.Controls.Add(txtPassword, 1, 2);
        tableLayoutPanel1.Controls.Add(btnLogin, 1, 3);
        tableLayoutPanel1.Dock = DockStyle.Fill;
        tableLayoutPanel1.Location = new Point(16, 16);
        tableLayoutPanel1.Name = "tableLayoutPanel1";
        tableLayoutPanel1.RowCount = 5;
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tableLayoutPanel1.Size = new Size(384, 188);
        tableLayoutPanel1.TabIndex = 6;
        // 
        // FrmLogin
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(416, 220);
        Controls.Add(tableLayoutPanel1);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FrmLogin";
        Padding = new Padding(16);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập";
        tableLayoutPanel1.ResumeLayout(false);
        tableLayoutPanel1.PerformLayout();
        ResumeLayout(false);
    }
}

