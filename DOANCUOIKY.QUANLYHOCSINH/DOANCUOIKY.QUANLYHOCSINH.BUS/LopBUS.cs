using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOANCUOIKY.QUANLYHOCSINH.DTO;
using DOANCUOIKY.QUANLYHOCSINH.DAO; 

namespace DOANCUOIKY.QUANLYHOCSINH.BUS
{
    public class LopBUS
    {
        private readonly LopDAO lopDAO;

        public LopBUS()
        {
            lopDAO = new LopDAO();
        }
        public List<LopDTO> LayTatCaLop()
        {
            return lopDAO.GetAllLop();
        }
        public LopDTO LayThongTinLop(string maLop)
        {
            return lopDAO.GetLopTheoMa(maLop);
        }

        public bool TangSiSo(string maLop)
        {
            return lopDAO.TangSiSo(maLop);
        }
    }
}