using QLSV.BLL;

namespace QLSV.UI;

public partial class FrmLogin : Form
{
    private readonly AuthService _auth = new();

    public FrmLogin()
    {
        InitializeComponent();

        btnLogin.Click += (_, _) => DoLogin();
        txtPassword.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            DoLogin();
        };
    }

    private void DoLogin()
    {
        try
        {
            if (!_auth.Login(txtUsername.Text, txtPassword.Text, out var error))
            {
                MessageBox.Show(error, "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Hide();
            using var main = new FrmMain(txtUsername.Text.Trim());
            main.ShowDialog(this);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void lblUsername_Click(object sender, EventArgs e)
    {

    }
}

