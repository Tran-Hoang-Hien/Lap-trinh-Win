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
    public partial class Form1 : Form
    {
        private readonly LopBUS lopBUS;

        public Form1()
        {
            InitializeComponent();
            lopBUS = new LopBUS();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDanhSachLop();
        }
        private void LoadDanhSachLop()
        {
            List<LopDTO> danhSachLop = lopBUS.LayTatCaLop();
            dgvLopHoc.DataSource = danhSachLop;

            if (dgvLopHoc.DataSource != null)
            {
                dgvLopHoc.Columns["MaLop"].HeaderText = "Mã Lớp";
                dgvLopHoc.Columns["TenLop"].HeaderText = "Tên Lớp";
                dgvLopHoc.Columns["Khoi"].HeaderText = "Khối";
                dgvLopHoc.Columns["SiSoHienTai"].HeaderText = "Sĩ Số";
            }
        }
        private void btnThemHocSinh_Click(object sender, EventArgs e)
        {
            frmTiepNhanHocSinh formTiepNhan = new frmTiepNhanHocSinh();
            formTiepNhan.ShowDialog();
        }
        private void btnLapDanhSachLop_Click(object sender, EventArgs e)
        {
            frmLapDanhSachLop formLapLop = new frmLapDanhSachLop();
            formLapLop.ShowDialog();
            LoadDanhSachLop(); 
           
        }
        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            frmTraCuuHocSinh formTraCuu = new frmTraCuuHocSinh();
            formTraCuu.ShowDialog();
        }
        private void btnNhanBangDiem_Click(object sender, EventArgs e)
        {
            frmNhanBangDiemMon formDiem = new frmNhanBangDiemMon();
            formDiem.ShowDialog();
        }
        private void btnLapBaoCao_Click(object sender, EventArgs e)
        {
            frmLapBaoCao formBaoCao = new frmLapBaoCao();
            formBaoCao.ShowDialog();
        }
        private void btnThayDoiQuiDinh_Click(object sender, EventArgs e)
        {
            frmThayDoiQuiDinh formQuiDinh = new frmThayDoiQuiDinh();
            formQuiDinh.ShowDialog();
        }
    }
}