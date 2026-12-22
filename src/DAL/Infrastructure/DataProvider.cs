using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyRapChieuPhim.DAL
{
    public class DataProvider
    {
        private static DataProvider instance;
        public static DataProvider Instance
        {
            get { if (instance == null) instance = new DataProvider(); return instance; }
            private set { instance = value; }
        }

        private readonly string connectionSTR = ConfigurationManager.ConnectionStrings["CinemaDBConnection"].ConnectionString;

        private DataProvider() { }
        public string GetConnectionString()
        {
            return connectionSTR;
        }
        public DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(data);
                }
            }
            return data;
        }

        internal async Task<List<T>> ReadAsync<T>(string query, Func<SqlDataReader, T> map,
            CancellationToken cancellation, params SqlParameter[] parameters)
        {
            using var connection = new SqlConnection(connectionSTR);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddRange(parameters);
            await connection.OpenAsync(cancellation).ConfigureAwait(false);
            using var reader = await command.ExecuteReaderAsync(cancellation).ConfigureAwait(false);
            var results = new List<T>();
            while (await reader.ReadAsync(cancellation).ConfigureAwait(false))
                results.Add(map(reader));
            return results;
        }

        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            int data = 0;
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    data = command.ExecuteNonQuery();
                }
            }
            return data;
        }

        public object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            object data = null;
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    data = command.ExecuteScalar();
                }
            }
            return data;
        }
    }
}
