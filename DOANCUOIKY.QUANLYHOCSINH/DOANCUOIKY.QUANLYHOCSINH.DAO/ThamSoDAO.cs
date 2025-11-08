using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOANCUOIKY.QUANLYHOCSINH.DAO
{
    public class ThamSoDAO
    {
        private DataProvider dbConnection;

        public ThamSoDAO()
        {
            dbConnection = new DataProvider();
        }
        public int LayGiaTri(string tenThamSo)
        {
            int giaTri = 0;
            string query = "SELECT GiaTri FROM THAMSO WHERE TenThamSo = @TenThamSo";

            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenThamSo", tenThamSo);

                try
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        giaTri = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi khi lấy tham số: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
            return giaTri;
        }
        public bool CapNhatGiaTri(string tenThamSo, int giaTriMoi)
        {
            string query = "UPDATE THAMSO SET GiaTri = @GiaTri WHERE TenThamSo = @TenThamSo";

            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@GiaTri", giaTriMoi);
                cmd.Parameters.AddWithValue("@TenThamSo", tenThamSo);

                try
                {
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0; 
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi khi cập nhật tham số: " + ex.Message);
                    return false;
                }
            }
        }
    }
}