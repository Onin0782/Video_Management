using System.Data;
using System.Data.SqlClient;

namespace Video_Management
{
    internal static class DB
    {
        private static readonly string connectionString =
            @"Server=Localhost;Database=VideoRentalDB;Integrated Security=True;TrustServerCertificate=True;";


        // SELECT 프로시저용
        public static DataTable GetTable(
            string procedureName,
            params SqlParameter[] parameters)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                SqlCommand cmd =
                    new SqlCommand(procedureName, conn);

                cmd.CommandType =
                    CommandType.StoredProcedure;

                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                SqlDataAdapter adapter =
                    new SqlDataAdapter(cmd);

                DataTable table =
                    new DataTable();

                adapter.Fill(table);

                return table;
            }
        }


        // INSERT / UPDATE / DELETE용
        public static int Execute(
            string procedureName,
            params SqlParameter[] parameters)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                SqlCommand cmd =
                    new SqlCommand(procedureName, conn);

                cmd.CommandType =
                    CommandType.StoredProcedure;

                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                conn.Open();

                return cmd.ExecuteNonQuery();
            }
        }


        // COUNT 같은 값 하나 받아올 때
        public static object Scalar(
            string procedureName,
            params SqlParameter[] parameters)
        {
            using (SqlConnection conn =
                new SqlConnection(connectionString))
            {
                SqlCommand cmd =
                    new SqlCommand(procedureName, conn);

                cmd.CommandType =
                    CommandType.StoredProcedure;

                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                conn.Open();

                return cmd.ExecuteScalar();
            }
        }
    }
}