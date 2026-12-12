using System.Data;
using Microsoft.Data.SqlClient;

namespace Cinema.DAL.SqlServer;

public sealed class SqlCinemaDatabase(string connectionString)
{
    internal SqlConnection Open()
    {
        var connection = new SqlConnection(connectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    internal List<T> Read<T>(string sql, Func<SqlDataReader, T> map,
        params SqlParameter[] parameters)
    {
        using var connection = Open();
        using var command = Command(connection, sql, parameters);
        using var reader = command.ExecuteReader();
        var rows = new List<T>();
        while (reader.Read())
            rows.Add(map(reader));

        return rows;
    }

    internal int Execute(string sql, params SqlParameter[] parameters)
    {
        using var connection = Open();
        using var command = Command(connection, sql, parameters);
        return command.ExecuteNonQuery();
    }

    internal static SqlCommand Command(SqlConnection connection, string sql,
        params SqlParameter[] parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddRange(parameters);
        return command;
    }

    public static T WithMessage<T>(Func<T> operation)
    {
        try
        {
            return operation();
        }
        catch (SqlException error) when (error.Number is 1205 or 2601 or 2627 or >= 50001 and <= 50013)
        {
            string message = error.Number switch
            {
                1205 => "Dữ liệu đang được cập nhật. Tải lại trước khi thử lại.",
                2601 or 2627 => "Dữ liệu bị trùng. Kiểm tra tên phòng hoặc danh sách ghế.",
                _ => error.Message
            };
            throw new InvalidOperationException(message, error);
        }
    }

    internal static SqlParameter Int(string name, int? value) =>
        new(name, SqlDbType.Int) { Value = (object?)value ?? DBNull.Value };

    internal static SqlParameter Text(string name, int size, string? value) =>
        new(name, SqlDbType.NVarChar, size) { Value = (object?)value ?? DBNull.Value };

    internal static SqlParameter Ascii(string name, int size, string value) =>
        new(name, SqlDbType.VarChar, size) { Value = value };

    internal static SqlParameter Date(string name, DateTime value) =>
        new(name, SqlDbType.DateTime) { Value = value };

    internal static SqlParameter Money(string name, decimal value) =>
        new(name, SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = value };
}
