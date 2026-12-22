using System;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace QuanLyRapChieuPhim.GUI;

// Mỗi người dùng Windows có một bản ghi riêng, nằm ngoài thư mục ứng dụng.
internal static class GhiNhoDangNhap
{
    private static string DuongDan
    {
        get
        {
            string root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrEmpty(root)) throw new IOException();
            return Path.Combine(root, "CinemaStar", "login.v1.dat");
        }
    }

    internal static bool CoBanLuu
    {
        get
        {
            try { return File.Exists(DuongDan); }
            catch (Exception ex) when (LaLoiLuuTru(ex)) { return false; }
        }
    }

    internal static (string Ten, string MatKhau)? Doc()
    {
        string path = DuongDan;
        if (!File.Exists(path)) return null;

        byte[] data = ProtectedData.Unprotect(File.ReadAllBytes(path), null,
            DataProtectionScope.CurrentUser);
        try
        {
            var values = JsonSerializer.Deserialize<string[]>(data);
            if (values == null || values.Length != 2 ||
                string.IsNullOrWhiteSpace(values[0]) || string.IsNullOrWhiteSpace(values[1]))
                throw new InvalidDataException();
            return (values[0], values[1]);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(data);
        }
    }

    internal static void Luu(string ten, string matKhau)
    {
        string path = DuongDan;
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        byte[] data = JsonSerializer.SerializeToUtf8Bytes(new[] { ten, matKhau });
        byte[] encrypted;
        try
        {
            encrypted = ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(data);
        }

        // Chỉ thay bản cũ sau khi đã ghi xong bản mã hóa.
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllBytes(temp, encrypted);
            File.Move(temp, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    internal static bool ThuXoa(string chiXoaChoTaiKhoan = null)
    {
        try
        {
            if (chiXoaChoTaiKhoan != null)
            {
                var info = Doc();
                if (!info.HasValue || !string.Equals(info.Value.Ten, chiXoaChoTaiKhoan,
                    StringComparison.OrdinalIgnoreCase)) return true;
            }
            File.Delete(DuongDan);
            return true;
        }
        catch (DirectoryNotFoundException) { return true; }
        catch (Exception ex) when (LaLoiLuuTru(ex)) { return false; }
    }

    internal static bool LaLoiLuuTru(Exception ex) =>
        ex is IOException or InvalidDataException or UnauthorizedAccessException
            or CryptographicException or JsonException or System.Security.SecurityException
            or PlatformNotSupportedException;
}
