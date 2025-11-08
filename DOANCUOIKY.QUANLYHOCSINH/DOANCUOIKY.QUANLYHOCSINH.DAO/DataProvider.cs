using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient; 

namespace DOANCUOIKY.QUANLYHOCSINH.DAO
{
    public class DataProvider
    {
        private string connectionString = @"Server=HIEN\SQLEXPRESS;Database=QLHS;Integrated Security=True";
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}