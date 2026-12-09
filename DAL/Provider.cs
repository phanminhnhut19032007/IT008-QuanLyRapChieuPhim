using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace QuanLyRapChieuPhim.DAL
{
    public class Provider
    {
        public static string ConnectionString { get; set; } = @"Data Source=localhost\SQL2025DEV;Initial Catalog=CinemaDB;Integrated Security=True;TrustServerCertificate=True;";
        SqlConnection? Connection { get; set; }
        public void Connect()
        {
            try
            {
                if (Connection == null)
                    Connection = new SqlConnection(ConnectionString);
                if (Connection.State != ConnectionState.Closed)
                    Connection.Close();
                Connection.Open();
            }
            catch (Exception ex)
            {
                throw new Exception("Error connecting to database: " + ex.Message);
            }
        }
        public void Disconnect()
        {
            try
            {
                if (Connection != null && Connection.State != ConnectionState.Closed)
                    Connection.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error disconnecting from database: " + ex.Message);
            }
        }
        public DataTable Select(CommandType commandType, string commandText, params SqlParameter[] parameters)
        {
            DataTable dt;
            try
            {
                Connect();
                SqlCommand cmd = Connection.CreateCommand();
                cmd.CommandType = commandType;
                cmd.CommandText = commandText;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while selecting data: " + ex.Message);
            }
            finally
            {
                Disconnect();
            }
            return dt;
        }
        public int ExecuteNonQuery(CommandType commandType, string commandText, params SqlParameter[] parameters)
        {
            int nRow = 0;
            try
            {
                Connect();
                SqlCommand cmd = Connection.CreateCommand();
                cmd.CommandType = commandType;
                cmd.CommandText = commandText;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                nRow = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while executing non-query: " + ex.Message);
            }
            finally
            {
                Disconnect();
            }
            return nRow;
        }
    }
}
