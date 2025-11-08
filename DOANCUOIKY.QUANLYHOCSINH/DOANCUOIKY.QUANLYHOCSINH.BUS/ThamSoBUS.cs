using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOANCUOIKY.QUANLYHOCSINH.DAO; 

namespace DOANCUOIKY.QUANLYHOCSINH.BUS
{
    public class ThamSoBUS
    {
        private readonly ThamSoDAO thamSoDAO;

        public ThamSoBUS()
        {
            thamSoDAO = new ThamSoDAO();
        }
        public int LayGiaTri(string tenThamSo)
        {
            return thamSoDAO.LayGiaTri(tenThamSo);
        }
        public bool CapNhatGiaTri(string tenThamSo, int giaTriMoi)
        {
            return thamSoDAO.CapNhatGiaTri(tenThamSo, giaTriMoi);
        }
    }
}