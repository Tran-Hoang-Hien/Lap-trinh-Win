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
    public partial class frmLapDanhSachLop : Form
    {
        private readonly LopBUS lopBUS;
        private readonly HocSinhBUS hocSinhBUS;
        private readonly PhanLopBUS phanLopBUS;

        public frmLapDanhSachLop()
        {
            InitializeComponent();
            lopBUS = new LopBUS();
            hocSinhBUS = new HocSinhBUS();
            phanLopBUS = new PhanLopBUS();
        }
        private void frmLapDanhSachLop_Load(object sender, EventArgs e)
        {
            LoadDanhSachLopCombobox();
            LoadDanhSachHocSinhChuaPhanLop();
            SetupDataGridView(dgvHocSinhTrongLop);
            SetupDataGridView(dgvHocSinhChuaCoLop);
        }
        private void LoadDanhSachLopCombobox()
        {
            List<LopDTO> dsLop = lopBUS.LayTatCaLop();
            cmbChonLop.DataSource = dsLop;
            cmbChonLop.DisplayMember = "TenLop";
            cmbChonLop.ValueMember = "MaLop";
        }
        private void LoadDanhSachHocSinhChuaPhanLop()
        {
            dgvHocSinhChuaCoLop.DataSource = hocSinhBUS.LayHocSinhChuaPhanLop();
        }
        private void LoadDanhSachHocSinhTrongLop(string maLop)
        {
            dgvHocSinhTrongLop.DataSource = hocSinhBUS.LayHocSinhTheoLop(maLop);
        }
        private void cmbChonLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbChonLop.SelectedItem != null)
            {
                LopDTO lopChon = (LopDTO)cmbChonLop.SelectedItem;
                txtSiSo.Text = lopChon.SiSoHienTai.ToString();
                LoadDanhSachHocSinhTrongLop(lopChon.MaLop);
            }
        }
        private void btnThemVaoLop_Click(object sender, EventArgs e)
        {
            if (dgvHocSinhChuaCoLop.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một học sinh từ danh sách 'Chưa phân lớp'.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maHocSinh = dgvHocSinhChuaCoLop.SelectedRows[0].Cells["MaHocSinh"].Value.ToString();
            string maLop = cmbChonLop.SelectedValue.ToString();
            string ketQua = phanLopBUS.ThemHocSinhVaoLop(maHocSinh, maLop);
            MessageBox.Show(ketQua, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            if (ketQua.Contains("thành công"))
            {
                LoadDanhSachHocSinhChuaPhanLop();
                LoadDanhSachLopCombobox();
                cmbChonLop.SelectedValue = maLop;
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void SetupDataGridView(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
        }
    }
}