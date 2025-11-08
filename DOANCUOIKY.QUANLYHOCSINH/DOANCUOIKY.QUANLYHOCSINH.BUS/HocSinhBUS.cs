using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOANCUOIKY.QUANLYHOCSINH.DTO;
using DOANCUOIKY.QUANLYHOCSINH.DAO;

namespace DOANCUOIKY.QUANLYHOCSINH.BUS
{
    public class HocSinhBUS
    {
        private readonly HocSinhDAO hocSinhDAO;
        private readonly ThamSoBUS thamSoBUS; 

        public HocSinhBUS()
        {
            hocSinhDAO = new HocSinhDAO();
            thamSoBUS = new ThamSoBUS(); 
        }
        public string ThemHocSinh(HocSinhDTO hs)
        {
            int tuoiToiThieu = thamSoBUS.LayGiaTri("TuoiToiThieu");
            int tuoiToiDa = thamSoBUS.LayGiaTri("TuoiToiDa");
            int tuoi = DateTime.Now.Year - hs.NgaySinh.Year;
            if (hs.NgaySinh.Date > DateTime.Now.Date.AddYears(-tuoi))
            {
                tuoi--; 
            }

            if (tuoi < tuoiToiThieu || tuoi > tuoiToiDa)
            {
                return $"Tuổi của học sinh phải nằm trong khoảng từ {tuoiToiThieu} đến {tuoiToiDa}.";
            }
            if (hocSinhDAO.ThemHocSinh(hs))
            {
                return "Thêm học sinh thành công!";
            }
            else
            {
                return "Thêm thất bại. (Có thể do trùng Mã Học Sinh)";
            }
        }
        public List<HocSinhDTO> LayHocSinhTheoLop(string maLop)
        {
            return hocSinhDAO.LayHocSinhTheoLop(maLop);
        }
        public List<HocSinhDTO> LayHocSinhChuaPhanLop()
        {
            return hocSinhDAO.LayHocSinhChuaPhanLop();
        }
        public List<HocSinhTraCuuDTO> TraCuuHocSinh(string tenTimKiem)
        {
            return hocSinhDAO.TraCuuHocSinh(tenTimKiem);
        }
    }
}

