using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DOANCUOIKY.QUANLYHOCSINH.BUS;
using DOANCUOIKY.QUANLYHOCSINH.DTO;

namespace DOANCUOIKY.QUANLYHOCSINH.GUI
{
    public partial class frmTraCuuHocSinh : Form
    {
        private readonly HocSinhBUS hocSinhBUS;

        public frmTraCuuHocSinh()
        {
            InitializeComponent();
            hocSinhBUS = new HocSinhBUS();
        }

        private void frmTraCuuHocSinh_Load(object sender, EventArgs e)
        {
            PerformSearch();
        }
        private void PerformSearch()
        {
            string tenTimKiem = txtTimKiem.Text.Trim();
            List<HocSinhTraCuuDTO> ketQua = hocSinhBUS.TraCuuHocSinh(tenTimKiem);
            dgvKetQua.DataSource = ketQua;
            if (dgvKetQua.DataSource != null)
            {
                dgvKetQua.Columns["HoTen"].HeaderText = "Họ Tên";
                dgvKetQua.Columns["TenLop"].HeaderText = "Lớp";
                dgvKetQua.Columns["TBHocKy1"].HeaderText = "TB Học Kỳ 1";
                dgvKetQua.Columns["TBHocKy2"].HeaderText = "TB Học Kỳ 2";
                dgvKetQua.Columns["TBHocKy1"].DefaultCellStyle.Format = "N1";
                dgvKetQua.Columns["TBHocKy2"].DefaultCellStyle.Format = "N1";
            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }
        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PerformSearch();
                e.SuppressKeyPress = true;
            }
        }
    }
}