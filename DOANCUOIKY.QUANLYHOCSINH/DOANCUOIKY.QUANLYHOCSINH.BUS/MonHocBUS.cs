using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOANCUOIKY.QUANLYHOCSINH.DAO;
using DOANCUOIKY.QUANLYHOCSINH.DTO;

namespace DOANCUOIKY.QUANLYHOCSINH.BUS
{
    public class MonHocBUS
    {
        private readonly MonHocDAO monHocDAO;

        public MonHocBUS()
        {
            monHocDAO = new MonHocDAO();
        }

        public List<MonHocDTO> LayTatCaMonHoc()
        {
            return monHocDAO.GetAllMonHoc();
        }
    }
}