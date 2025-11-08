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
    public partial class frmTiepNhanHocSinh : Form
    {
        private readonly HocSinhBUS hocSinhBUS;

        public frmTiepNhanHocSinh()
        {
            InitializeComponent();

            hocSinhBUS = new HocSinhBUS();
        }

        private void frmTiepNhanHocSinh_Load(object sender, EventArgs e)
        {
            cmbGioiTinh.SelectedIndex = 0;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaHocSinh.Text) ||
                string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã HS, Họ Tên và Địa chỉ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            HocSinhDTO hs = new HocSinhDTO();
            hs.MaHocSinh = txtMaHocSinh.Text;
            hs.HoTen = txtHoTen.Text;
            hs.GioiTinh = cmbGioiTinh.SelectedItem.ToString();
            hs.NgaySinh = dtpNgaySinh.Value;
            hs.DiaChi = txtDiaChi.Text;
            hs.Email = txtEmail.Text;
            string ketQua = hocSinhBUS.ThemHocSinh(hs);
            MessageBox.Show(ketQua, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (ketQua.Contains("thành công"))
            {
                txtMaHocSinh.Text = "";
                txtHoTen.Text = "";
                txtDiaChi.Text = "";
                txtEmail.Text = "";
                txtMaHocSinh.Focus();
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
    }
}