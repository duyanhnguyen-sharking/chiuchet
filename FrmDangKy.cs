using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginRegisterWinform
{
    public partial class FrmDangKy : Form
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }

        public FrmDangKy()
        {
            InitializeComponent();
        }
        // ===== CHẾ ĐỘ SÁNG =====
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
                        lbl.ForeColor = Color.FromArgb(30, 30, 30);
                }

                if (c is CheckBox)
                    c.ForeColor = Color.FromArgb(30, 30, 30);

                if (c is TextBox)
                {
                    c.BackColor = Color.White;
                    c.ForeColor = Color.Black;
                }

                if (c is Button)
                {
                    c.BackColor = Color.FromArgb(0, 160, 80);
                    c.ForeColor = Color.White;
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


        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDangNhapDK.Text) ||
                string.IsNullOrWhiteSpace(txtMatKhauDK.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            string username = txtTenDangNhapDK.Text.Trim();
            string passwordHash = MaHoaMatKhau.HashPassword(txtMatKhauDK.Text);

            string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;
                       Database=NigeriaBasketballAssociation;
                       Trusted_Connection=True;
                       TrustServerCertificate=True;";

            string sql = @"INSERT INTO DangNhap(TenDangNhap, MatKhau)
                   VALUES(@user, @pass)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", passwordHash);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Đăng ký thành công!");
                    this.Close();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        MessageBox.Show("Tên đăng nhập đã tồn tại!");
                    }
                    else
                    {
                        MessageBox.Show("Lỗi đăng ký: " + ex.Message);
                    }
                }
            }
        }

        private void FrmDangKy_Load(object sender, EventArgs e)
        {
            chkDarkMode.Checked = false;
            BatCheDoSang();
        }

        private void lblHienMatKhauDK_Click(object sender, EventArgs e)
        {
            if (txtMatKhauDK.PasswordChar == '*')
            {
                txtMatKhauDK.PasswordChar = '\0';
                lblHienMatKhauDK.Text = "Ẩn";
            }
            else
            {
                txtMatKhauDK.PasswordChar = '*';
                lblHienMatKhauDK.Text = "Hiện";
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkDarkMode.Checked)
                BatCheDoToi();
            else
                BatCheDoSang();
        }
    }
}