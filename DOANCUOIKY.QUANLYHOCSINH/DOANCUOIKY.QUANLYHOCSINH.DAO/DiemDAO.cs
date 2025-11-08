using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOANCUOIKY.QUANLYHOCSINH.DTO;

namespace DOANCUOIKY.QUANLYHOCSINH.DAO
{
    public class DiemDAO
    {
        private DataProvider dbConnection;

        public DiemDAO()
        {
            dbConnection = new DataProvider();
        }
        public List<BangDiemMonDTO> GetBangDiemMon(string maLop, string maMonHoc, int maHocKy)
        {
            List<BangDiemMonDTO> bangDiem = new List<BangDiemMonDTO>();
            string query = @"
                SELECT 
                    hs.MaHocSinh, 
                    hs.HoTen, 
                    d.Diem15Phut, 
                    d.Diem1Tiet, 
                    d.DiemCuoiKy,
                    d.DiemTrungBinh
                FROM 
                    HOCSINH hs
                INNER JOIN 
                    PHANLOP pl ON hs.MaHocSinh = pl.MaHocSinh
                LEFT JOIN 
                    DIEM d ON hs.MaHocSinh = d.MaHocSinh 
                         AND d.MaMonHoc = @MaMonHoc 
                         AND d.MaHocKy = @MaHocKy
                WHERE 
                    pl.MaLop = @MaLop";

            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaLop", maLop);
                cmd.Parameters.AddWithValue("@MaMonHoc", maMonHoc);
                cmd.Parameters.AddWithValue("@MaHocKy", maHocKy);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BangDiemMonDTO diem = new BangDiemMonDTO();
                        diem.MaHocSinh = reader["MaHocSinh"].ToString();
                        diem.HoTen = reader["HoTen"].ToString();
                        diem.Diem15Phut = reader["Diem15Phut"] == DBNull.Value ? (double?)null : Convert.ToDouble(reader["Diem15Phut"]);
                        diem.Diem1Tiet = reader["Diem1Tiet"] == DBNull.Value ? (double?)null : Convert.ToDouble(reader["Diem1Tiet"]);
                        diem.DiemCuoiKy = reader["DiemCuoiKy"] == DBNull.Value ? (double?)null : Convert.ToDouble(reader["DiemCuoiKy"]);
                        diem.DiemTrungBinh = reader["DiemTrungBinh"] == DBNull.Value ? (double?)null : Convert.ToDouble(reader["DiemTrungBinh"]);
                        bangDiem.Add(diem);
                    }
                }
            }
            return bangDiem;
        }
        public bool LuuBangDiem(List<BangDiemMonDTO> bangDiem, string maMonHoc, int maHocKy)
        {
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    string query = @"
                        IF EXISTS (SELECT 1 FROM DIEM WHERE MaHocSinh = @MaHocSinh AND MaMonHoc = @MaMonHoc AND MaHocKy = @MaHocKy)
                        BEGIN
                            UPDATE DIEM
                            SET Diem15Phut = @Diem15Phut, 
                                Diem1Tiet = @Diem1Tiet, 
                                DiemCuoiKy = @DiemCuoiKy, 
                                DiemTrungBinh = @DiemTrungBinh
                            WHERE MaHocSinh = @MaHocSinh AND MaMonHoc = @MaMonHoc AND MaHocKy = @MaHocKy
                        END
                        ELSE
                        BEGIN
                            INSERT INTO DIEM (MaHocSinh, MaMonHoc, MaHocKy, Diem15Phut, Diem1Tiet, DiemCuoiKy, DiemTrungBinh)
                            VALUES (@MaHocSinh, @MaMonHoc, @MaHocKy, @Diem15Phut, @Diem1Tiet, @DiemCuoiKy, @DiemTrungBinh)
                        END";

                    foreach (var diem in bangDiem)
                    {
                        SqlCommand cmd = new SqlCommand(query, conn, transaction);
                        cmd.Parameters.AddWithValue("@MaHocSinh", diem.MaHocSinh);
                        cmd.Parameters.AddWithValue("@MaMonHoc", maMonHoc);
                        cmd.Parameters.AddWithValue("@MaHocKy", maHocKy);
                        cmd.Parameters.AddWithValue("@Diem15Phut", (object)diem.Diem15Phut ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@Diem1Tiet", (object)diem.Diem1Tiet ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DiemCuoiKy", (object)diem.DiemCuoiKy ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@DiemTrungBinh", (object)diem.DiemTrungBinh ?? DBNull.Value);

                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit(); 
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi khi lưu bảng điểm: " + ex.Message);
                    transaction.Rollback(); 
                    return false;
                }
            }
        }
    }
}