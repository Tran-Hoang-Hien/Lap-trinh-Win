using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOANCUOIKY.QUANLYHOCSINH.DTO;

namespace DOANCUOIKY.QUANLYHOCSINH.DAO
{
    public class MonHocDAO
    {
        private DataProvider dbConnection;

        public MonHocDAO()
        {
            dbConnection = new DataProvider();
        }

        public List<MonHocDTO> GetAllMonHoc()
        {
            List<MonHocDTO> dsMonHoc = new List<MonHocDTO>();
            string query = "SELECT * FROM MONHOC";

            using (SqlConnection conn = dbConnection.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        MonHocDTO mh = new MonHocDTO();
                        mh.MaMonHoc = reader["MaMonHoc"].ToString();
                        mh.TenMonHoc = reader["TenMonHoc"].ToString();
                        dsMonHoc.Add(mh);
                    }
                }
            }
            return dsMonHoc;
        }
    }
}