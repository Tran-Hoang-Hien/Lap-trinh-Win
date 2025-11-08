using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOANCUOIKY.QUANLYHOCSINH.DTO
{
    public class BangDiemMonDTO
    {
        public string MaHocSinh { get; set; }
        public string HoTen { get; set; }
        public double? Diem15Phut { get; set; }
        public double? Diem1Tiet { get; set; }
        public double? DiemCuoiKy { get; set; }
        public double? DiemTrungBinh { get; set; }
    }
}