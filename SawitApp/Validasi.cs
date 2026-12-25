using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SawitApp
{
    // Nilai lama tampil abu-abu pada form Ubah; begitu diketik, langsung diganti dari awal
    public static class IsianAbu
    {
        // wajib = true: jika dikosongkan lalu pindah kolom, nilai lama muncul kembali
        public static void Pasang(TextBox box, bool wajib = true)
        {
            if (box.ReadOnly || box.Text == "") return;

            string lama = box.Text;
            Color warnaAsli = box.ForeColor;
            bool abu = true;
            box.ForeColor = Color.Gray;
            box.ContextMenuStrip = new ContextMenuStrip(); // cegah tempel lewat klik kanan yang menyambung teks lama
            box.Select(0, 0);

            box.KeyDown += (s, e) =>
            {
                if (abu && (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || (e.Control && e.KeyCode == Keys.V) || (e.Shift && e.KeyCode == Keys.Insert)))
                    box.SelectAll();
            };
            box.KeyPress += (s, e) =>
            {
                // e.Handled = karakter ditolak filter angka, nilai lama dibiarkan
                if (abu && !e.Handled && (!char.IsControl(e.KeyChar) || e.KeyChar == '\b'))
                    box.SelectAll();
            };
            box.TextChanged += (s, e) =>
            {
                abu = false;
                box.ForeColor = warnaAsli;
                box.ContextMenuStrip = null;
            };
            box.Leave += (s, e) =>
            {
                if (!wajib || box.Text.Trim() != "") return;
                box.Text = lama;
                abu = true;
                box.ForeColor = Color.Gray;
                box.ContextMenuStrip = new ContextMenuStrip();
            };
        }
    }

    // Aturan validasi yang dipakai bersama oleh semua form
    public static class Validasi
    {
        private static bool Gagal(Control kolom, string pesan)
        {
            MessageBox.Show(pesan, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            kolom.Focus();
            return false;
        }

        public static bool Teks(TextBox box, string nama, int min)
        {
            if (box.Text.Trim() == "") return Gagal(box, nama + " wajib diisi!");
            if (box.Text.Trim().Length < min) return Gagal(box, $"{nama} minimal {min} karakter.");
            return true;
        }

        public static bool NamaOrang(TextBox box, string nama)
        {
            if (!Teks(box, nama, 3)) return false;
            if (!Regex.IsMatch(box.Text.Trim(), @"^[\p{L} .,'-]+$")) return Gagal(box, nama + " hanya boleh berisi huruf, spasi, dan tanda baca nama.");
            return true;
        }

        public static bool Username(TextBox box)
        {
            if (!Teks(box, "Username", 4)) return false;
            if (!Regex.IsMatch(box.Text.Trim(), @"^[A-Za-z0-9_.]+$")) return Gagal(box, "Username hanya boleh huruf, angka, titik, dan garis bawah (tanpa spasi).");
            return true;
        }

        public static bool Password(TextBox box)
        {
            return Teks(box, "Password", 6);
        }

        // Angka desimal, koma atau titik sebagai pemisah desimal (tanpa pemisah ribuan)
        public static bool Desimal(TextBox box, string nama, double maks, out double nilai)
        {
            if (!double.TryParse(box.Text.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out nilai) || nilai <= 0)
                return Gagal(box, nama + " harus berupa angka lebih dari 0 (contoh: 12,5).");
            if (nilai > maks) return Gagal(box, $"{nama} terlalu besar (maksimal {maks:N0}).");
            return true;
        }

        // Rupiah bulat: 2650000 atau 2.650.000
        public static bool Uang(TextBox box, string nama, out decimal nilai)
        {
            nilai = 0;
            string teks = box.Text.Trim();
            if (!Regex.IsMatch(teks, @"^(\d+|\d{1,3}(\.\d{3})+|\d{1,3}(,\d{3})+)$")
                || !decimal.TryParse(teks.Replace(".", "").Replace(",", ""), out nilai) || nilai <= 0)
                return Gagal(box, nama + " harus berupa angka bulat lebih dari 0 (contoh: 250000).");
            if (nilai > 1000000000000m) return Gagal(box, nama + " terlalu besar.");
            return true;
        }

        public static bool Tanggal(DateTimePicker dtp, string nama)
        {
            if (dtp.Value.Date > DateTime.Today) return Gagal(dtp, nama + " tidak boleh melewati hari ini.");
            return true;
        }

        public static bool BelumAda(TextBox box, string nama, string tabel, string kolom, string kolomId, string idSendiri)
        {
            DataTable dt = Koneksi.GetData($"SELECT {kolomId} FROM {tabel} WHERE {kolom} = ? AND {kolomId} <> ?",
                new OleDbParameter("@nilai", box.Text.Trim()),
                new OleDbParameter("@id", idSendiri));
            if (dt.Rows.Count > 0) return Gagal(box, nama + " sudah ada. Gunakan yang lain.");
            return true;
        }

        // Tolak ketikan selain angka (dan pemisah)
        public static void HanyaAngka(TextBox box)
        {
            box.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
                    e.Handled = true;
            };
        }
    }
}
