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
    public partial class FrmTrangChu : Form
    {
        private Form currentFormChild;
        public FrmTrangChu()
        {
            InitializeComponent();
        }

        private void OpenChildForm(Form childForm)
        {
            // Đóng form cũ nếu có
            if (currentFormChild != null)
                currentFormChild.Close();

            currentFormChild = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panel2.Controls.Clear();
            panel2.Controls.Add(childForm);
            panel2.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();
        }


        private void FrmTrangChu_FormClosed(object sender, FormClosedEventArgs e)
        {

        }
        private void lblThoat_Click(object sender, EventArgs e)
        {
            FrmChaoMung frm = new FrmChaoMung();
            frm.Show();
            this.Hide();

        }

        private void FrmTrangChu_Load(object sender, EventArgs e)
        {
            string connStr = @"Server=LAPTOP-GSBALD78\SQLEXPRESS;Database=NigeriaBasketballAssociation;Trusted_Connection=True;TrustServerCertificate=True;";
        }
        private void lblQuanLyCanBo_Click(object sender, EventArgs e)
        {

            OpenChildForm(new FrmGiangVien());
        }

        private void lblGiaoTrinhTaiLieu_Click(object sender, EventArgs e)
        {

            OpenChildForm(new FrmGiaoTrinh());
        }

        private void lblCongBoKhoaHoc_Click(object sender, EventArgs e)
        {

            OpenChildForm(new FrmCongBoKhoaHoc());
        }

        private void lblSangCheVanBang_Click(object sender, EventArgs e)
        {

            OpenChildForm(new FrmSangChe());
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new DeTaiNCKH());
        }

        private void lblThongKeBaoCao_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmThongKeBaoCao());
        }

        private void lblTongHopGioNCKH_Click(object sender, EventArgs e)
        {

        }

        private void lblGiaHanNhiemVu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmGiaHanNhiemVu());
        }

        private void lblHoidongdanhgia_Click(object sender, EventArgs e)
        {
            /*FrmHoiDongDanhGia frm = new FrmHoiDongDanhGia();
            this.Hide();
            frm.ShowDialog();
            this.Show();*/
            OpenChildForm(new FrmHoiDongDanhGia());
        }

        private void lblNhiemVu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmKeHoachNCKH());
        }

        private void btnTongHopGio_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmTongHopGioNCKH());
        }
    }
}
