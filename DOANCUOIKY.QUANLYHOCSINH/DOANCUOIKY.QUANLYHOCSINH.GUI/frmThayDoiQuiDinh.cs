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

namespace DOANCUOIKY.QUANLYHOCSINH.GUI
{
    public partial class frmThayDoiQuiDinh : Form
    {
        private readonly ThamSoBUS thamSoBUS;

        public frmThayDoiQuiDinh()
        {
            InitializeComponent();
            thamSoBUS = new ThamSoBUS();
        }
        private void frmThayDoiQuiDinh_Load(object sender, EventArgs e)
        {
            LoadQuiDinhHienHanh();
        }
        private void LoadQuiDinhHienHanh()
        {
            numTuoiToiThieu.Value = thamSoBUS.LayGiaTri("TuoiToiThieu");
            numTuoiToiDa.Value = thamSoBUS.LayGiaTri("TuoiToiDa");
            numSiSoToiDa.Value = thamSoBUS.LayGiaTri("SiSoToiDa");
            numDiemDatMon.Value = thamSoBUS.LayGiaTri("DiemDatMon");
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                int tuoiMin = (int)numTuoiToiThieu.Value;
                int tuoiMax = (int)numTuoiToiDa.Value;
                int siSoMax = (int)numSiSoToiDa.Value;
                int diemDat = (int)numDiemDatMon.Value;
                if (tuoiMin >= tuoiMax)
                {
                    MessageBox.Show("Tuổi tối thiểu phải nhỏ hơn tuổi tối đa.", "Lỗi Logic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                thamSoBUS.CapNhatGiaTri("TuoiToiThieu", tuoiMin);
                thamSoBUS.CapNhatGiaTri("TuoiToiDa", tuoiMax);
                thamSoBUS.CapNhatGiaTri("SiSoToiDa", siSoMax);
                thamSoBUS.CapNhatGiaTri("DiemDatMon", diemDat);

                MessageBox.Show("Đã lưu thay đổi qui định thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}