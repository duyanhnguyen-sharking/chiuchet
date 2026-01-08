using Microsoft.Data.SqlClient;
using System.Data;

namespace LoginRegisterWinform
{
    public partial class FrmLoginRegister : Form
    {
        public FrmLoginRegister()
        {
            InitializeComponent();
        }
        void BatCheDoSang()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);

            foreach (Control c in this.Controls)
            {
                if (c is Label lbl)
                {
                    if (lbl.Tag?.ToString() == "link")
                        lbl.ForeColor = Color.Black;
                    else
                        lbl.ForeColor = Color.Black;
                }
                if (c is CheckBox chk)
                {
                    chk.ForeColor = Color.Black;
                }
                if (c is TextBox txt)
                {
                    txt.BackColor = Color.White;
                    txt.ForeColor = Color.Black;
                }
                if (c is Button btn)
                {
                    btn.BackColor = Color.FromArgb(0, 160, 80);
                    btn.ForeColor = Color.White;
                }
            }
        }
        void BatCheDoToi()
        {
            this.BackColor = Color.FromArgb(9, 58, 77);

            foreach (Control c in this.Controls)
            {
                if (c is Label lbl)
                {
                    if (lbl.Tag?.ToString() == "link")
                        lbl.ForeColor = Color.Black;
                    else
                        lbl.ForeColor = Color.White;
                }

                if (c is CheckBox)
                    c.ForeColor = Color.White;

                if (c is TextBox)
                {
                    c.BackColor = Color.FromArgb(245, 245, 245);
                    c.ForeColor = Color.Black;
                }

                if (c is Button)
                {
                    c.BackColor = Color.FromArgb(0, 160, 80);
                    c.ForeColor = Color.White;
                }
            }
        }
        private void FrmLoginRegister_Load(object sender, EventArgs e)
        {
            chkDarkMode.Checked = false;
            BatCheDoSang();

        }
        private void lblChuyenDangKy_Click_1(object sender, EventArgs e)
        {
            FrmDangKy frm = new FrmDangKy();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtTenDangNhap.Text = frm.TenDangNhap;
                txtMatKhau.Text = frm.MatKhau;
            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text) ||
                string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            string username = txtTenDangNhap.Text.Trim();
            string passwordHash = MaHoaMatKhau.HashPassword(txtMatKhau.Text);

            string sql = @"SELECT 1
                   FROM DangNhap
                   WHERE TenDangNhap = @user 
                   AND MatKhau = @pass";

            string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;
                       Database=NigeriaBasketballAssociation;
                       Trusted_Connection=True;
                       TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@user", SqlDbType.VarChar, 100).Value = username;
                cmd.Parameters.Add("@pass", SqlDbType.VarChar, 255).Value = passwordHash;

                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    MessageBox.Show("Đăng nhập thành công!");

                    FrmTrangChu frm = new FrmTrangChu();
                    frm.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
                }
            }
        }


        private void chkDarkMode_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDarkMode.Checked)
                BatCheDoToi();
            else
                BatCheDoSang();
        }

        private void lblHienMatKhauLogin_Click(object sender, EventArgs e)
        {
            if (txtMatKhau.PasswordChar == '*')
            {
                txtMatKhau.PasswordChar = '\0';
                lblHienMatKhau.Text = "Ẩn";
            }
            else
            {
                txtMatKhau.PasswordChar = '*';
                lblHienMatKhau.Text = "Hiện";
            }
        }

        private void lblHienMatKhauLogin_MouseDown(object sender, MouseEventArgs e)
        {
            txtMatKhau.PasswordChar = '\0';

        }

        private void lblHienMatKhauLogin_MouseUp(object sender, MouseEventArgs e)
        {
            txtMatKhau.PasswordChar = '*';

        }

    }
}
