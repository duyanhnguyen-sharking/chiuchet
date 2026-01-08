using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;


namespace LoginRegisterWinform
{
    public partial class FrmHoiDongDanhGia : Form
    {
        private FrmDanhSachHoiDongCon frmDanhSachHoiDong;
        private FrmThanhVienHoiDong frmThanhVien;

        public FrmHoiDongDanhGia()
        {
            InitializeComponent();

        }

        private void FrmHoiDongDanhGia_Load(object sender, EventArgs e)
        {

        }
        void LoadForm(Form f)
        {
            pnlContent.Controls.Clear();
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(f);
            f.Show();
        }

        private void btnHoiDong_Click(object sender, EventArgs e)
        {
            frmDanhSachHoiDong = new FrmDanhSachHoiDongCon();
            LoadForm(frmDanhSachHoiDong);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            /*if (frmDanhSachHoiDong == null || frmDanhSachHoiDong.IsDisposed)
            {
                MessageBox.Show("Vui lòng mở danh sách hội đồng trước");
                return;
            }

            string maHD = frmDanhSachHoiDong.GetSelectedMaHoiDong();

            if (string.IsNullOrWhiteSpace(maHD))
            {
                MessageBox.Show("Vui lòng chọn hội đồng trong danh sách trước");
                return;
            }

            // 🔥 LƯU INSTANCE
            if (frmThanhVien == null || frmThanhVien.IsDisposed)
            {
                frmThanhVien = new FrmThanhVienHoiDong(maHD);
                LoadForm(frmThanhVien);
            }
            else
            {
                frmThanhVien.BringToFront();
            }*/
            if (frmDanhSachHoiDong == null || frmDanhSachHoiDong.IsDisposed)
            {
                MessageBox.Show("Vui lòng mở danh sách hội đồng trước");
                return;
            }

            string maHD = frmDanhSachHoiDong.SelectedMaHoiDong;
            if (string.IsNullOrWhiteSpace(maHD))
            {
                MessageBox.Show("Vui lòng chọn hội đồng trong danh sách trước");
                return;
            }

            if (frmThanhVien == null || frmThanhVien.IsDisposed)
            {
                frmThanhVien = new FrmThanhVienHoiDong(maHD);
            }
            else
            {
                // ★ đổi sang hội đồng mới
                frmThanhVien.LoadForHoiDong(maHD);
            }

            LoadForm(frmThanhVien);
        }
        private void btnQuayLai_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDanhGia_Click(object sender, EventArgs e)
        {
            if (frmThanhVien == null || frmThanhVien.IsDisposed)
            {
                MessageBox.Show("Vui lòng mở danh sách thành viên hội đồng trước");
                return;
            }

            // ✅ KHAI BÁO BIẾN TRƯỚC KHI DÙNG
            string maHoiDong = frmThanhVien.SelectedMaHoiDong;
            string maCB = frmThanhVien.SelectedMaCB;

            if (string.IsNullOrWhiteSpace(maHoiDong) || string.IsNullOrWhiteSpace(maCB))
            {
                MessageBox.Show("Vui lòng bôi đen 1 thành viên hội đồng");
                return;
            }

            // ✅ CHỈ TẠO FORM 1 LẦN
            FrmKetQuaDanhGia frm = new FrmKetQuaDanhGia(maHoiDong, maCB);

            // ✅ NHÚNG VÀO PANEL
            LoadForm(frm);
        }
    }
}
