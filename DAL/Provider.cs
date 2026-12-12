using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyRapChieuPhim.DAL
{
    public class Provider
    {
        // Lấy dữ liệu từ SQL Server
        public DataTable Select(
            CommandType commandType,
            string commandText,
            params SqlParameter[] parameters)
        {
            if (commandType != CommandType.Text)
                throw new NotSupportedException(
                    "Chưa hỗ trợ loại lệnh này.");

            return DataProvider.Instance.ExecuteQuery(
                commandText, parameters);
        }

        // Thực hiện INSERT, UPDATE, DELETE
        public int ExecuteNonQuery(
            CommandType commandType,
            string commandText,
            params SqlParameter[] parameters)
        {
            if (commandType != CommandType.Text)
                throw new NotSupportedException(
                    "Chưa hỗ trợ loại lệnh này.");

            return DataProvider.Instance.ExecuteNonQuery(
                commandText, parameters);
        }
    }
}