using DOANCUOIKY.QUANLYHOCSINH.DTO; 
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOANCUOIKY.QUANLYHOCSINH.DAO
{
    public class LopDAO
    {
        private DataProvider dbConnection;

        public LopDAO()
        {
            dbConnection = new DataProvider();
        }
        public List<LopDTO> GetAllLop()
        {
            List<LopDTO> danhSachLop = new List<LopDTO>();
            string query = "SELECT * FROM LOP"; 
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                try
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader(); 
                    while (reader.Read())
                    {
                        LopDTO lop = new LopDTO();
                        lop.MaLop = reader["MaLop"].ToString();
                        lop.TenLop = reader["TenLop"].ToString();
                        lop.Khoi = Convert.ToInt32(reader["Khoi"]);
                        lop.SiSoHienTai = Convert.ToInt32(reader["SiSoHienTai"]);
                        danhSachLop.Add(lop);
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi khi lấy danh sách lớp: " + ex.Message);
                }
                finally
                {
                    conn.Close(); 
                }
            }

            return danhSachLop;
        }
        public bool TangSiSo(string maLop)
        {
            string query = "UPDATE LOP SET SiSoHienTai = SiSoHienTai + 1 WHERE MaLop = @MaLop";
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaLop", maLop);

                try
                {
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi khi tăng sĩ số: " + ex.Message);
                    return false;
                }
            }
        }
        public LopDTO GetLopTheoMa(string maLop)
        {
            LopDTO lop = null;
            string query = "SELECT * FROM LOP WHERE MaLop = @MaLop";

            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaLop", maLop);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read()) 
                    {
                        lop = new LopDTO();
                        lop.MaLop = reader["MaLop"].ToString();
                        lop.TenLop = reader["TenLop"].ToString();
                        lop.Khoi = Convert.ToInt32(reader["Khoi"]);
                        lop.SiSoHienTai = Convert.ToInt32(reader["SiSoHienTai"]);
                    }
                }
            }
            return lop; 
        }
    }
}