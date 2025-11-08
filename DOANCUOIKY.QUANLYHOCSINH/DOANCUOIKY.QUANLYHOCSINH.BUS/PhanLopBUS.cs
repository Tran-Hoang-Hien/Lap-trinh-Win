using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOANCUOIKY.QUANLYHOCSINH.DAO;
using DOANCUOIKY.QUANLYHOCSINH.DTO;

namespace DOANCUOIKY.QUANLYHOCSINH.BUS
{
    public class PhanLopBUS
    {
        private readonly PhanLopDAO phanLopDAO;
        private readonly LopBUS lopBUS;
        private readonly ThamSoBUS thamSoBUS;

        public PhanLopBUS()
        {
            phanLopDAO = new PhanLopDAO();
            lopBUS = new LopBUS();
            thamSoBUS = new ThamSoBUS();
        }

        public string ThemHocSinhVaoLop(string maHocSinh, string maLop)
        {
            int siSoToiDa = thamSoBUS.LayGiaTri("SiSoToiDa");
            LopDTO lop = lopBUS.LayThongTinLop(maLop);
            if (lop == null)
            {
                return "Lỗi: Không tìm thấy thông tin lớp.";
            }

            if (lop.SiSoHienTai >= siSoToiDa)
            {
                return $"Lỗi: Lớp {lop.TenLop} đã đầy. Sĩ số tối đa là {siSoToiDa}.";
            }

            bool themThanhCong = phanLopDAO.ThemPhanLop(maHocSinh, maLop);

            if (themThanhCong)
            {
                lopBUS.TangSiSo(maLop);
                return "Thêm học sinh vào lớp thành công!";
            }
            else
            {
                return "Lỗi: Không thể thêm học sinh vào lớp.";
            }
        }
    }
}