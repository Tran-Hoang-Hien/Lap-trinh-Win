using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOANCUOIKY.QUANLYHOCSINH.DTO;

namespace DOANCUOIKY.QUANLYHOCSINH.DAO
{
    public class HocKyDAO
    {
        private DataProvider dbConnection;

        public HocKyDAO()
        {
            dbConnection = new DataProvider();
        }

        public List<HocKyDTO> GetAllHocKy()
        {
            List<HocKyDTO> dsHocKy = new List<HocKyDTO>();
            string query = "SELECT * FROM HOCKY";

            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        HocKyDTO hk = new HocKyDTO();
                        hk.MaHocKy = Convert.ToInt32(reader["MaHocKy"]);
                        hk.TenHocKy = reader["TenHocKy"].ToString();
                        dsHocKy.Add(hk);
                    }
                }
            }
            return dsHocKy;
        }
    }
}