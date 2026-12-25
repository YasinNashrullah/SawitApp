using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SawitApp
{
    // Satu tempat untuk semua aturan hak akses
    public static class Akses
    {
        public static bool IsAdmin { get { return UserSession.Role == "Admin"; } }
        public static bool IsPetugas { get { return UserSession.Role == "Petugas"; } }
        public static bool IsPemilik { get { return UserSession.Role == "Pemilik"; } }

        public static bool BisaInput { get { return IsAdmin || IsPetugas; } }   // tambah & ubah transaksi
        public static bool BisaHapus { get { return IsAdmin; } }                // hapus transaksi
        public static bool BisaLaporan { get { return IsAdmin || IsPemilik; } }

        public static void Keluar()
        {
            UserSession.IdPengguna = null;
            UserSession.NamaPengguna = null;
            UserSession.Username = null;
            UserSession.Role = null;
        }
    }

    public static class Bantuan
    {
        // Kamus ID -> nama, untuk menampilkan nama (bukan kode) di tabel
        public static Dictionary<string, string> Kamus(string tabel, string kolomId, string kolomNama)
        {
            var hasil = new Dictionary<string, string>();
            foreach (DataRow row in Koneksi.GetData($"SELECT {kolomId}, {kolomNama} FROM {tabel}").Rows)
                hasil[row[0].ToString()] = row[1].ToString();
            return hasil;
        }

        public static void GantiDenganNama(DataTable dt, string kolom, Dictionary<string, string> kamus)
        {
            foreach (DataRow row in dt.Rows)
                if (kamus.TryGetValue(row[kolom].ToString(), out string nama))
                    row[kolom] = nama;
        }

        // Pencarian di semua kolom yang tampil
        public static DataTable Saring(DataTable dt, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return dt;
            string cari = keyword.Trim();
            DataTable hasil = dt.Clone();
            foreach (DataRow row in dt.Rows)
                foreach (object nilai in row.ItemArray)
                    if (nilai.ToString().IndexOf(cari, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        hasil.ImportRow(row);
                        break;
                    }
            return hasil;
        }

        // Cek apakah data master masih dipakai, agar transaksi tidak kehilangan acuan
        public static bool MasihDipakai(string kolom, string id, params string[] tabel)
        {
            foreach (string t in tabel)
            {
                if (Koneksi.GetData($"SELECT {kolom} FROM {t} WHERE {kolom} = ?", new OleDbParameter("@id", id)).Rows.Count > 0)
                {
                    MessageBox.Show("Data ini sudah dipakai pada transaksi sehingga tidak bisa dihapus.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return true;
                }
            }
            return false;
        }
    }
}
