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
    public partial class frmNhanBangDiemMon : Form
    {
        private readonly LopBUS lopBUS;
        private readonly MonHocBUS monHocBUS;
        private readonly HocKyBUS hocKyBUS;
        private readonly DiemBUS diemBUS;

        public frmNhanBangDiemMon()
        {
            InitializeComponent();
            lopBUS = new LopBUS();
            monHocBUS = new MonHocBUS();
            hocKyBUS = new HocKyBUS();
            diemBUS = new DiemBUS();
        }
        private void frmNhanBangDiemMon_Load(object sender, EventArgs e)
        {
            LoadComboBoxData();
        }
        private void LoadComboBoxData()
        {
            cmbLop.DataSource = lopBUS.LayTatCaLop();
            cmbLop.DisplayMember = "TenLop";
            cmbLop.ValueMember = "MaLop";
            cmbMonHoc.DataSource = monHocBUS.LayTatCaMonHoc();
            cmbMonHoc.DisplayMember = "TenMonHoc";
            cmbMonHoc.ValueMember = "MaMonHoc";
            cmbHocKy.DataSource = hocKyBUS.LayTatCaHocKy();
            cmbHocKy.DisplayMember = "TenHocKy";
            cmbHocKy.ValueMember = "MaHocKy";
        }
        private void btnHienThi_Click(object sender, EventArgs e)
        {
            string maLop = cmbLop.SelectedValue.ToString();
            string maMonHoc = cmbMonHoc.SelectedValue.ToString();
            int maHocKy = (int)cmbHocKy.SelectedValue;
            List<BangDiemMonDTO> bangDiem = diemBUS.LayBangDiemMon(maLop, maMonHoc, maHocKy);
            dgvBangDiem.DataSource = bangDiem;
            if (dgvBangDiem.DataSource != null)
            {
                dgvBangDiem.Columns["Diem15Phut"].ReadOnly = false;
                dgvBangDiem.Columns["Diem1Tiet"].ReadOnly = false;
                dgvBangDiem.Columns["DiemCuoiKy"].ReadOnly = false;
                dgvBangDiem.Columns["MaHocSinh"].ReadOnly = true;
                dgvBangDiem.Columns["HoTen"].ReadOnly = true;
                dgvBangDiem.Columns["DiemTrungBinh"].ReadOnly = true; // Điểm
                dgvBangDiem.Columns["MaHocSinh"].HeaderText = "Mã HS";
                dgvBangDiem.Columns["HoTen"].HeaderText = "Họ Tên";
                dgvBangDiem.Columns["Diem15Phut"].HeaderText = "Điểm 15'";
                dgvBangDiem.Columns["Diem1Tiet"].HeaderText = "Điểm 1 Tiết";
                dgvBangDiem.Columns["DiemCuoiKy"].HeaderText = "Điểm Cuối Kỳ";
                dgvBangDiem.Columns["DiemTrungBinh"].HeaderText = "Điểm TB";
            }
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            List<BangDiemMonDTO> bangDiem = (List<BangDiemMonDTO>)dgvBangDiem.DataSource;
            if (bangDiem == null || bangDiem.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để lưu. Vui lòng nhấn 'Hiển thị' trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maMonHoc = cmbMonHoc.SelectedValue.ToString();
            int maHocKy = (int)cmbHocKy.SelectedValue;
            bool ketQua = diemBUS.LuuBangDiem(bangDiem, maMonHoc, maHocKy);

            if (ketQua)
            {
                MessageBox.Show("Lưu điểm thành công! Điểm trung bình đã được cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnHienThi_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Lưu điểm thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}