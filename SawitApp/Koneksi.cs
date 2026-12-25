using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace SawitApp
{
    public class Koneksi
    {
        // Otomatis mencari DbSawit.mdb di folder aplikasi (.exe), jika tidak ada cek folder PLanjut
        private static string GetDatabasePath()
        {
            // Cari dari folder .exe lalu naik ke folder induk (bin\Debug -> ... -> folder proyek)
            DirectoryInfo dir = new DirectoryInfo(Application.StartupPath);
            while (dir != null)
            {
                string path = Path.Combine(dir.FullName, "DbSawit.mdb");
                if (File.Exists(path))
                    return path;
                dir = dir.Parent;
            }

            return @"C:\Users\afifa\OneDrive\Documents\tugaskampus\sem3\PLanjut\DbSawit.mdb";
        }

        public static OleDbConnection GetConnection()
        {
            string connString = $"Provider=Microsoft.Jet.OLEDB.4.0;Data Source={GetDatabasePath()};";
            return new OleDbConnection(connString);
        }

        // Helper praktis untuk mengambil data (SELECT) ke DataTable (mendukung opsional parameter)
        public static DataTable GetData(string query, params OleDbParameter[] parameters)
        {
            DataTable dt = new DataTable();
            try
            {
                using (OleDbConnection conn = GetConnection())
                {
                    conn.Open();
                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengambil data database:\n" + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        // Helper praktis untuk eksekusi INSERT, UPDATE, DELETE
        public static bool ExecuteQuery(string query, params OleDbParameter[] parameters)
        {
            try
            {
                using (OleDbConnection conn = GetConnection())
                {
                    conn.Open();
                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan perubahan ke database:\n" + ex.Message, "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Helper umum untuk membuat ID otomatis 3 digit + huruf prefix (misal: USR001, KBN001, PNN001)
        public static string GenerateId(string namaTabel, string namaKolomId, string prefix)
        {
            // Dibandingkan sebagai angka supaya tetap benar setelah nomor 999
            int terbesar = 0;
            foreach (DataRow row in GetData($"SELECT {namaKolomId} FROM {namaTabel}").Rows)
            {
                string id = row[0].ToString();
                if (id.StartsWith(prefix) && int.TryParse(id.Substring(prefix.Length), out int nomor) && nomor > terbesar)
                    terbesar = nomor;
            }
            return prefix + (terbesar + 1).ToString("D3");
        }

        // Fungsi Hash SHA-256 sesuai spesifikasi kolom password pada tabel tb_pengguna di laporan
        public static string HashPassword(string plainPassword)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(plainPassword));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }

    // Menyimpan sesi pengguna yang sedang login untuk pembatasan hak akses (Admin, Petugas, Pemilik)
    public static class UserSession
    {
        public static string IdPengguna { get; set; }
        public static string NamaPengguna { get; set; }
        public static string Username { get; set; }
        public static string Role { get; set; }
    }
}