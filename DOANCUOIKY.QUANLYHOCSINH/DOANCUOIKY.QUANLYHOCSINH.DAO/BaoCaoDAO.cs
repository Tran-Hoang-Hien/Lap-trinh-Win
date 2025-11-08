using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOANCUOIKY.QUANLYHOCSINH.DTO;

namespace DOANCUOIKY.QUANLYHOCSINH.DAO
{
    public class BaoCaoDAO
    {
        private DataProvider dbConnection;

        public BaoCaoDAO()
        {
            dbConnection = new DataProvider();
        }
        public List<BaoCaoDTO> GetBaoCaoMon(string maMonHoc, int maHocKy)
        {
            List<BaoCaoDTO> ketQua = new List<BaoCaoDTO>();
            string query = @"
                ;WITH BangDiem AS (
                    SELECT 
                        pl.MaLop, 
                        d.DiemTrungBinh
                    FROM DIEM d
                    INNER JOIN PHANLOP pl ON d.MaHocSinh = pl.MaHocSinh
                    WHERE d.MaMonHoc = @MaMonHoc AND d.MaHocKy = @MaHocKy
                ),
                BangDat AS (
                    SELECT 
                        MaLop,
                        COUNT(CASE WHEN DiemTrungBinh >= (SELECT GiaTri FROM THAMSO WHERE TenThamSo = 'DiemDatMon') THEN 1 ELSE NULL END) AS SoLuongDat
                    FROM BangDiem
                    GROUP BY MaLop
                )
                SELECT 
                    l.TenLop,
                    l.SiSoHienTai AS SiSo,
                    ISNULL(bd.SoLuongDat, 0) AS SoLuongDat,
                    CAST(ISNULL(bd.SoLuongDat, 0) * 100.0 / l.SiSoHienTai AS decimal(5, 2)) AS TyLe
                FROM LOP l
                LEFT JOIN BangDat bd ON l.MaLop = bd.MaLop
                ORDER BY l.MaLop";

            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaMonHoc", maMonHoc);
                cmd.Parameters.AddWithValue("@MaHocKy", maHocKy);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BaoCaoDTO dto = new BaoCaoDTO();
                        dto.TenLop = reader["TenLop"].ToString();
                        dto.SiSo = Convert.ToInt32(reader["SiSo"]);
                        dto.SoLuongDat = Convert.ToInt32(reader["SoLuongDat"]);
                        dto.TyLe = Convert.ToDouble(reader["TyLe"]);
                        ketQua.Add(dto);
                    }
                }
            }
            return ketQua;
        }
        public List<BaoCaoDTO> GetBaoCaoHocKy(int maHocKy)
        {
            List<BaoCaoDTO> ketQua = new List<BaoCaoDTO>();
            string query = @"
                ;WITH DiemTBHocSinh AS (
                    SELECT 
                        pl.MaLop,
                        d.MaHocSinh,
                        AVG(d.DiemTrungBinh) AS TBChungHocKy
                    FROM DIEM d
                    INNER JOIN PHANLOP pl ON d.MaHocSinh = pl.MaHocSinh
                    WHERE d.MaHocKy = @MaHocKy
                    GROUP BY pl.MaLop, d.MaHocSinh
                ),
                BangDat AS (
                    SELECT
                        MaLop,
                        COUNT(CASE WHEN TBChungHocKy >= (SELECT GiaTri FROM THAMSO WHERE TenThamSo = 'DiemDatMon') THEN 1 ELSE NULL END) AS SoLuongDat
                    FROM DiemTBHocSinh
                    GROUP BY MaLop
                )
                SELECT 
                    l.TenLop,
                    l.SiSoHienTai AS SiSo,
                    ISNULL(bd.SoLuongDat, 0) AS SoLuongDat,
                    CAST(ISNULL(bd.SoLuongDat, 0) * 100.0 / l.SiSoHienTai AS decimal(5, 2)) AS TyLe
                FROM LOP l
                LEFT JOIN BangDat bd ON l.MaLop = bd.MaLop
                ORDER BY l.MaLop";

            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHocKy", maHocKy);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BaoCaoDTO dto = new BaoCaoDTO();
                        dto.TenLop = reader["TenLop"].ToString();
                        dto.SiSo = Convert.ToInt32(reader["SiSo"]);
                        dto.SoLuongDat = Convert.ToInt32(reader["SoLuongDat"]);
                        dto.TyLe = Convert.ToDouble(reader["TyLe"]);
                        ketQua.Add(dto);
                    }
                }
            }
            return ketQua;
        }
    }
}