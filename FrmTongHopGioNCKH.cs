using Microsoft.Data.SqlClient;
using OfficeOpenXml;
using OfficeOpenXml.Style;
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
    public partial class FrmTongHopGioNCKH : Form
    {
        string connStr =
@"Server=LAPTOP-GSBALD78\SQLEXPRESS;
Database=NigeriaBasketballAssociation;
Trusted_Connection=True;TrustServerCertificate=True;";

        DataTable dtTongHop = new DataTable();
        public FrmTongHopGioNCKH()
        {
            InitializeComponent();
        }

        private void FrmTongHopGioNCKH_Load(object sender, EventArgs e)
        {
            // Không tự sinh cột, dùng cột đã thiết kế
            dgvTongHop.AutoGenerateColumns = false;
            dgvTongHop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTongHop.ReadOnly = true;
            dgvTongHop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Gán DataPropertyName cho từng cột
            colMaCB.DataPropertyName = "MaCB";
            colHoTen.DataPropertyName = "HoTen";
            colGioDeTai.DataPropertyName = "GioDeTai";
            colGioGiaoTrinh.DataPropertyName = "GioGiaoTrinh";
            colGioCongBo.DataPropertyName = "GioCongBo";
            colTongGioNCKH.DataPropertyName = "TongGioNCKH";
            colGioDeTai.DefaultCellStyle.Format = "N2";
            colGioGiaoTrinh.DefaultCellStyle.Format = "N2";
            colGioCongBo.DefaultCellStyle.Format = "N2";
            colTongGioNCKH.DefaultCellStyle.Format = "N2";
            LoadTongHop();
        }
        // ===== LẤY DỮ LIỆU TỪ VIEW TongHopGioNCKH =====
        DataTable GetTongHopGio()
        {
            using var conn = new SqlConnection(connStr);
            string sql = @"
SELECT 
    MaCB,
    HoTen,
    GioDeTai,
    GioGiaoTrinh,
    GioCongBo,
    TongGioNCKH
FROM TongHopGioNCKH
ORDER BY HoTen";

            using var da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        void LoadTongHop()
        {
            dtTongHop = GetTongHopGio();
            dgvTongHop.DataSource = dtTongHop;
            CapNhatThongKeTong();
        }

        // ===== CẬP NHẬT TỔNG SỐ GV & TỔNG GIỜ =====
        void CapNhatThongKeTong()
        {
            if (dtTongHop == null || dtTongHop.Rows.Count == 0)
            {
                lblSoGV.Text = "0";
                lblTongGio.Text = "0";
                return;
            }

            int soGV = dtTongHop.Rows.Count;

            decimal tongGio = dtTongHop.AsEnumerable()
                .Sum(r => r.Field<decimal>("TongGioNCKH"));

            lblSoGV.Text = soGV.ToString();
            lblTongGio.Text = tongGio.ToString("N2");
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            if (dtTongHop == null || dtTongHop.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // EPPlus 7+
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            using SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel (*.xlsx)|*.xlsx";
            sfd.FileName = "TongHopGioNCKH.xlsx";

            if (sfd.ShowDialog() != DialogResult.OK) return;

            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("TỔNG HỢP GIỜ NCKH");

            int row = 1;

            // --- Tiêu đề ---
            ws.Cells[row, 1].Value = "BÁO CÁO TỔNG HỢP GIỜ NCKH";
            ws.Cells[row, 1, row, 6].Merge = true;
            ws.Cells[row, 1].Style.Font.Size = 18;
            ws.Cells[row, 1].Style.Font.Bold = true;
            ws.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            // --- Thông tin tổng ---
            row += 2;
            ws.Cells[row, 1].Value = "Tổng số giảng viên:";
            ws.Cells[row, 2].Value = lblSoGV.Text;
            ws.Cells[row, 1].Style.Font.Bold = true;

            ws.Cells[row + 1, 1].Value = "Tổng giờ NCKH:";
            ws.Cells[row + 1, 2].Value = lblTongGio.Text;
            ws.Cells[row + 1, 1].Style.Font.Bold = true;

            // --- Bảng dữ liệu ---
            row += 3;
            ws.Cells[row, 1].Value = "Danh sách tổng hợp giờ NCKH";
            ws.Cells[row, 1].Style.Font.Bold = true;

            row += 2;

            string[] headers = new string[]
            {
                "Mã CB", "Họ tên",
                "Giờ đề tài","Giờ giáo trình",
                "Giờ công bố","Tổng giờ NCKH"
            };

            for (int col = 0; col < headers.Length; col++)
            {
                ws.Cells[row, col + 1].Value = headers[col];
                ws.Cells[row, col + 1].Style.Font.Bold = true;
                ws.Cells[row, col + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[row, col + 1].Style.Fill.BackgroundColor
                    .SetColor(Color.LightBlue);
                ws.Cells[row, col + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }

            row++;

            foreach (DataRow r in dtTongHop.Rows)
            {
                ws.Cells[row, 1].Value = r["MaCB"].ToString();
                ws.Cells[row, 2].Value = r["HoTen"].ToString();
                ws.Cells[row, 3].Value = r["GioDeTai"];
                ws.Cells[row, 4].Value = r["GioGiaoTrinh"];
                ws.Cells[row, 5].Value = r["GioCongBo"];
                ws.Cells[row, 6].Value = r["TongGioNCKH"];

                ws.Cells[row, 3].Style.Numberformat.Format = "#,##0.00";
                ws.Cells[row, 4].Style.Numberformat.Format = "#,##0.00";
                ws.Cells[row, 5].Style.Numberformat.Format = "#,##0.00";
                ws.Cells[row, 6].Style.Numberformat.Format = "#,##0.00";

                for (int col = 1; col <= 6; col++)
                    ws.Cells[row, col].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                row++;
            }

            ws.Cells.AutoFitColumns();

            File.WriteAllBytes(sfd.FileName, package.GetAsByteArray());

            MessageBox.Show("Xuất báo cáo thành công!",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

