using QuanLyRapChieuPhim.GUI;
using QuanLyRapChieuPhim.BUS;

using QuanLyRapChieuPhim.DAL;
using System.Collections.Generic;
namespace QuanLyRapChieuPhim
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            ApplicationConfiguration.Initialize();
          
            Application.Run(new frmDangNhap());


        }
    }
}