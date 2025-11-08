using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOANCUOIKY.QUANLYHOCSINH.DTO;
namespace DOANCUOIKY.QUANLYHOCSINH.DAO
{
    public class HocSinhDAO
    {
        private DataProvider dbConnection;

        public HocSinhDAO()
        {
            dbConnection = new DataProvider();
        }
        public bool ThemHocSinh(HocSinhDTO hs)
        {
            string query = "INSERT INTO HOCSINH (MaHocSinh, HoTen, GioiTinh, NgaySinh, DiaChi, Email)"
                         + " VALUES (@MaHocSinh, @HoTen, @GioiTinh, @NgaySinh, @DiaChi, @Email)";

            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHocSinh", hs.MaHocSinh);
                cmd.Parameters.AddWithValue("@HoTen", hs.HoTen);
                cmd.Parameters.AddWithValue("@GioiTinh", hs.GioiTinh);
                cmd.Parameters.AddWithValue("@NgaySinh", hs.NgaySinh);
                cmd.Parameters.AddWithValue("@DiaChi", hs.DiaChi);
                cmd.Parameters.AddWithValue("@Email", hs.Email);

                try
                {
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0; 
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi khi thêm học sinh: " + ex.Message);
                    return false;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        public List<HocSinhDTO> LayHocSinhTheoLop(string maLop)
        {
            List<HocSinhDTO> dsHocSinh = new List<HocSinhDTO>();
            string query = "SELECT hs.* FROM HOCSINH hs " +
                           "INNER JOIN PHANLOP pl ON hs.MaHocSinh = pl.MaHocSinh " +
                           "WHERE pl.MaLop = @MaLop";

            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaLop", maLop);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        HocSinhDTO hs = new HocSinhDTO();
                        hs.MaHocSinh = reader["MaHocSinh"].ToString();
                        hs.HoTen = reader["HoTen"].ToString();
                        hs.GioiTinh = reader["GioiTinh"].ToString();
                        hs.NgaySinh = Convert.ToDateTime(reader["NgaySinh"]);
                        hs.DiaChi = reader["DiaChi"].ToString();
                        hs.Email = reader["Email"].ToString();
                        dsHocSinh.Add(hs);
                    }
                }
            }
            return dsHocSinh;
        }
        public List<HocSinhDTO> LayHocSinhChuaPhanLop()
        {
            List<HocSinhDTO> dsHocSinh = new List<HocSinhDTO>();
            string query = "SELECT * FROM HOCSINH " +
                           "WHERE MaHocSinh NOT IN (SELECT MaHocSinh FROM PHANLOP)";

            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        HocSinhDTO hs = new HocSinhDTO();
                        hs.MaHocSinh = reader["MaHocSinh"].ToString();
                        hs.HoTen = reader["HoTen"].ToString();
                        hs.GioiTinh = reader["GioiTinh"].ToString();
                        hs.NgaySinh = Convert.ToDateTime(reader["NgaySinh"]);
                        hs.DiaChi = reader["DiaChi"].ToString();
                        hs.Email = reader["Email"].ToString();
                        dsHocSinh.Add(hs);
                    }
                }
            }
            return dsHocSinh;
        }
        public List<HocSinhTraCuuDTO> TraCuuHocSinh(string tenTimKiem)
        {
            List<HocSinhTraCuuDTO> ketQua = new List<HocSinhTraCuuDTO>();
            string query = @"
        SELECT 
            hs.HoTen, 
            l.TenLop,
            AVG(CASE WHEN d.MaHocKy = 1 THEN d.DiemTrungBinh ELSE NULL END) AS TBHocKy1,
            AVG(CASE WHEN d.MaHocKy = 2 THEN d.DiemTrungBinh ELSE NULL END) AS TBHocKy2
        FROM 
            HOCSINH hs
        LEFT JOIN 
            PHANLOP pl ON hs.MaHocSinh = pl.MaHocSinh
        LEFT JOIN 
            LOP l ON pl.MaLop = l.MaLop
        LEFT JOIN 
            DIEM d ON hs.MaHocSinh = d.MaHocSinh
        WHERE 
            hs.HoTen LIKE @TenTimKiem
        GROUP BY 
            hs.MaHocSinh, hs.HoTen, l.TenLop"; 

            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenTimKiem", "%" + tenTimKiem + "%");

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        HocSinhTraCuuDTO hs = new HocSinhTraCuuDTO();
                        hs.HoTen = reader["HoTen"].ToString();
                        hs.TenLop = reader["TenLop"] == DBNull.Value ? "Chưa phân lớp" : reader["TenLop"].ToString();
                        hs.TBHocKy1 = reader["TBHocKy1"] == DBNull.Value ? (double?)null : Convert.ToDouble(reader["TBHocKy1"]);
                        hs.TBHocKy2 = reader["TBHocKy2"] == DBNull.Value ? (double?)null : Convert.ToDouble(reader["TBHocKy2"]);

                        ketQua.Add(hs);
                    }
                }
            }
            return ketQua;
        }
    }
}