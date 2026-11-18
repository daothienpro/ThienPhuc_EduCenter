using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThienPhuc_EduCenter.DAL
{
    public class DataProvider
    {
        //Phúc 
        //private string connectionSTR = @"Data Source=DESKTOP-3K3SSH6;Initial Catalog=ThienPhucEdu_DB;Integrated Security=True;Trust Server Certificate=True";

        //Thiện 
        private string connectionSTR = @"Data Source=localhost;Initial Catalog=QuanLyTrungTam_ThienPhuc;Integrated Security=True;TrustServerCertificate=True";


        public DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);

                // Thêm parameters nếu có
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(data);
            }
            return data;
        }

        public int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            int data = 0;
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);

                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                data = command.ExecuteNonQuery();
            }
            return data;
        }

    }
}
