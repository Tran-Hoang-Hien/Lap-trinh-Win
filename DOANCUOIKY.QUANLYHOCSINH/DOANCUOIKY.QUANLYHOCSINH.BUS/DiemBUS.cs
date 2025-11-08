using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOANCUOIKY.QUANLYHOCSINH.DAO;
using DOANCUOIKY.QUANLYHOCSINH.DTO;

namespace DOANCUOIKY.QUANLYHOCSINH.BUS
{
    public class DiemBUS
    {
        private readonly DiemDAO diemDAO;

        public DiemBUS()
        {
            diemDAO = new DiemDAO();
        }
        public List<BangDiemMonDTO> LayBangDiemMon(string maLop, string maMonHoc, int maHocKy)
        {
            return diemDAO.GetBangDiemMon(maLop, maMonHoc, maHocKy);
        }
        public bool LuuBangDiem(List<BangDiemMonDTO> bangDiem, string maMonHoc, int maHocKy)
        {
            foreach (var diem in bangDiem)
            {
                if (diem.Diem15Phut != null && diem.Diem1Tiet != null && diem.DiemCuoiKy != null)
                {
                    double diem15 = diem.Diem15Phut.Value;
                    double diem1Tiet = diem.Diem1Tiet.Value;
                    double diemCuoiKy = diem.DiemCuoiKy.Value;
                    diem.DiemTrungBinh = Math.Round((diem15 + diem1Tiet * 2 + diemCuoiKy * 3) / 6.0, 1);
                }
                else
                {
                    diem.DiemTrungBinh = null; 
                }
            }
            return diemDAO.LuuBangDiem(bangDiem, maMonHoc, maHocKy);
        }
    }
}