using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOANCUOIKY.QUANLYHOCSINH.DAO;
using DOANCUOIKY.QUANLYHOCSINH.DTO;

namespace DOANCUOIKY.QUANLYHOCSINH.BUS
{
    public class BaoCaoBUS
    {
        private readonly BaoCaoDAO baoCaoDAO;

        public BaoCaoBUS()
        {
            baoCaoDAO = new BaoCaoDAO();
        }
        public List<BaoCaoDTO> LayBaoCaoMon(string maMonHoc, int maHocKy)
        {
            return baoCaoDAO.GetBaoCaoMon(maMonHoc, maHocKy);
        }
        public List<BaoCaoDTO> LayBaoCaoHocKy(int maHocKy)
        {
            return baoCaoDAO.GetBaoCaoHocKy(maHocKy);
        }
    }
}