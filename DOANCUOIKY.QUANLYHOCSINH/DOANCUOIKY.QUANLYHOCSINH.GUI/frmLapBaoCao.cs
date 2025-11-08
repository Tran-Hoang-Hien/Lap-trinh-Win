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
    public partial class frmLapBaoCao : Form
    {
        private readonly MonHocBUS monHocBUS;
        private readonly HocKyBUS hocKyBUS;
        private readonly BaoCaoBUS baoCaoBUS;

        public frmLapBaoCao()
        {
            InitializeComponent();
            monHocBUS = new MonHocBUS();
            hocKyBUS = new HocKyBUS();
            baoCaoBUS = new BaoCaoBUS();
        }
        private void frmLapBaoCao_Load(object sender, EventArgs e)
        {
            LoadAllComboBoxData();
        }
        private void LoadAllComboBoxData()
        {
            List<MonHocDTO> dsMonHoc = monHocBUS.LayTatCaMonHoc();
            List<HocKyDTO> dsHocKy = hocKyBUS.LayTatCaHocKy();
            cmbMonHoc_Tab1.DataSource = dsMonHoc;
            cmbMonHoc_Tab1.DisplayMember = "TenMonHoc";
            cmbMonHoc_Tab1.ValueMember = "MaMonHoc";
            cmbHocKy_Tab1.DataSource = new List<HocKyDTO>(dsHocKy);
            cmbHocKy_Tab1.DisplayMember = "TenHocKy";
            cmbHocKy_Tab1.ValueMember = "MaHocKy";
            cmbHocKy_Tab2.DataSource = new List<HocKyDTO>(dsHocKy); 
            cmbHocKy_Tab2.DisplayMember = "TenHocKy";
            cmbHocKy_Tab2.ValueMember = "MaHocKy";
        }
        private void btnXem_Tab1_Click(object sender, EventArgs e)
        {
            string maMonHoc = cmbMonHoc_Tab1.SelectedValue.ToString();
            int maHocKy = (int)cmbHocKy_Tab1.SelectedValue;

            List<BaoCaoDTO> ketQua = baoCaoBUS.LayBaoCaoMon(maMonHoc, maHocKy);
            dgvBaoCaoMon.DataSource = ketQua;
            if (dgvBaoCaoMon.DataSource != null)
            {
                FormatBaoCaoGrid(dgvBaoCaoMon);
            }
        }
        private void btnXem_Tab2_Click(object sender, EventArgs e)
        {
            int maHocKy = (int)cmbHocKy_Tab2.SelectedValue;

            List<BaoCaoDTO> ketQua = baoCaoBUS.LayBaoCaoHocKy(maHocKy);
            dgvBaoCaoHocKy.DataSource = ketQua;
            if (dgvBaoCaoHocKy.DataSource != null)
            {
                FormatBaoCaoGrid(dgvBaoCaoHocKy);
            }
        }
        private void FormatBaoCaoGrid(DataGridView dgv)
        {
            dgv.Columns["TenLop"].HeaderText = "Lớp";
            dgv.Columns["SiSo"].HeaderText = "Sĩ Số";
            dgv.Columns["SoLuongDat"].HeaderText = "Số Lượng Đạt";
            dgv.Columns["TyLe"].HeaderText = "Tỷ Lệ (%)";

            dgv.Columns["TyLe"].DefaultCellStyle.Format = "N2"; 
        }
    }
}