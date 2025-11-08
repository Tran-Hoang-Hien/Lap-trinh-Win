using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOANCUOIKY.QUANLYHOCSINH.DAO;
using DOANCUOIKY.QUANLYHOCSINH.DTO;

namespace DOANCUOIKY.QUANLYHOCSINH.BUS
{
    public class HocKyBUS
    {
        private readonly HocKyDAO hocKyDAO;

        public HocKyBUS()
        {
            hocKyDAO = new HocKyDAO();
        }

        public List<HocKyDTO> LayTatCaHocKy()
        {
            return hocKyDAO.GetAllHocKy();
        }
    }
}