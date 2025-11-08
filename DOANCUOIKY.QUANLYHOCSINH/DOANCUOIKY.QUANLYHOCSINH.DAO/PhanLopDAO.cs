using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOANCUOIKY.QUANLYHOCSINH.DAO
{
    public class PhanLopDAO
    {
        private DataProvider dbConnection;

        public PhanLopDAO()
        {
            dbConnection = new DataProvider();
        }
        public bool ThemPhanLop(string maHocSinh, string maLop)
        {
            string query = "INSERT INTO PHANLOP (MaHocSinh, MaLop) VALUES (@MaHocSinh, @MaLop)";
            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHocSinh", maHocSinh);
                cmd.Parameters.AddWithValue("@MaLop", maLop);

                try
                {
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi khi thêm phân lớp: " + ex.Message);
                    return false;
                }
            }
        }
    }
}