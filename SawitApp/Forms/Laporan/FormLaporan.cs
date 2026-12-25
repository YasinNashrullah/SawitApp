using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace SawitApp
{
    // Laporan hanya membaca data (read-only)
    public partial class FormLaporan : Form
    {
        private static readonly CultureInfo Id = new CultureInfo("id-ID");
        private DataTable _panen, _pengeluaran, _tarif, _jenis;
        private Dictionary<string, string> _kebun;

        public FormLaporan()
        {
            InitializeComponent();
            // Format angka diterapkan setelah kolom tabel terbentuk
            dgvPanen.DataBindingComplete += (s, e) => Format(dgvPanen, "Harga/Ton", "Pendapatan");
            dgvPengeluaran.DataBindingComplete += (s, e) => Format(dgvPengeluaran, "Total Biaya");
            MuatData();
        }

        private void MuatData()
        {
            _panen = Koneksi.GetData("SELECT * FROM tb_panen ORDER BY tanggal_panen ASC");
            _pengeluaran = Koneksi.GetData("SELECT * FROM tb_pengeluaran ORDER BY tanggal_pengeluaran ASC");
            _tarif = Koneksi.GetData("SELECT id_tarif, nominal FROM tb_tarif");
            _jenis = Koneksi.GetData("SELECT id_jenis_biaya, nama_biaya FROM tb_jenis_biaya");
            _kebun = Bantuan.Kamus("tb_kebun", "id_kebun", "nama_kebun");

            var pilihan = new List<KeyValuePair<string, string>> { new KeyValuePair<string, string>("", "Semua Kebun") };
            pilihan.AddRange(_kebun);
            cmbKebun.DisplayMember = "Value";
            cmbKebun.ValueMember = "Key";
            cmbKebun.DataSource = pilihan;

            // Periode awal mencakup seluruh transaksi yang ada
            DateTime awal = DateTime.Today, akhir = DateTime.Today;
            Rentang(_panen, "tanggal_panen", ref awal, ref akhir);
            Rentang(_pengeluaran, "tanggal_pengeluaran", ref awal, ref akhir);
            dtpDari.Value = awal;
            dtpSampai.Value = akhir;
            Tampilkan();
        }

        private static void Rentang(DataTable dt, string kolom, ref DateTime awal, ref DateTime akhir)
        {
            foreach (DataRow row in dt.Rows)
            {
                if (row[kolom] == DBNull.Value) continue;
                DateTime t = Convert.ToDateTime(row[kolom]).Date;
                if (t < awal) awal = t;
                if (t > akhir) akhir = t;
            }
        }

        private bool Cocok(DataRow row, string kolomTanggal)
        {
            if (row[kolomTanggal] == DBNull.Value) return false;
            DateTime t = Convert.ToDateTime(row[kolomTanggal]).Date;
            string kebun = cmbKebun.SelectedValue as string;
            return t >= dtpDari.Value.Date && t <= dtpSampai.Value.Date
                && (string.IsNullOrEmpty(kebun) || row["id_kebun"].ToString() == kebun);
        }

        private string NamaKebun(string id)
        {
            return _kebun.TryGetValue(id, out string nama) ? nama : id;
        }

        private static string Cari(DataTable dt, string id, int kolom)
        {
            foreach (DataRow row in dt.Rows)
                if (row[0].ToString() == id) return row[kolom].ToString();
            return "";
        }

        private void Tampilkan()
        {
            var panen = new DataTable();
            panen.Columns.Add("Tanggal");
            panen.Columns.Add("Kebun");
            panen.Columns.Add("Tonase", typeof(double));
            panen.Columns.Add("Harga/Ton", typeof(decimal));
            panen.Columns.Add("Pendapatan", typeof(decimal));

            var biaya = new DataTable();
            biaya.Columns.Add("Tanggal");
            biaya.Columns.Add("Kebun");
            biaya.Columns.Add("Jenis Biaya");
            biaya.Columns.Add("Jumlah", typeof(double));
            biaya.Columns.Add("Total Biaya", typeof(decimal));

            decimal kotor = 0, keluar = 0;
            foreach (DataRow row in _panen.Rows)
            {
                if (!Cocok(row, "tanggal_panen")) continue;
                double tonase = row["tonase"] == DBNull.Value ? 0 : Convert.ToDouble(row["tonase"]);
                decimal.TryParse(Cari(_tarif, row["id_tarif"].ToString(), 1), out decimal harga);
                decimal nilai = (decimal)tonase * harga;
                kotor += nilai;
                panen.Rows.Add(Tanggal(row["tanggal_panen"]), NamaKebun(row["id_kebun"].ToString()), tonase, harga, nilai);
            }
            foreach (DataRow row in _pengeluaran.Rows)
            {
                if (!Cocok(row, "tanggal_pengeluaran")) continue;
                double jumlah = row["jumlah"] == DBNull.Value ? 0 : Convert.ToDouble(row["jumlah"]);
                decimal total = row["total_biaya"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_biaya"]);
                keluar += total;
                biaya.Rows.Add(Tanggal(row["tanggal_pengeluaran"]), NamaKebun(row["id_kebun"].ToString()),
                    Cari(_jenis, row["id_jenis_biaya"].ToString(), 1), jumlah, total);
            }

            dgvPanen.DataSource = panen;
            dgvPengeluaran.DataSource = biaya;

            lblKotor.Text = "Pendapatan Kotor\n" + Rupiah(kotor);
            lblKeluar.Text = "Total Pengeluaran\n" + Rupiah(keluar);
            lblBersih.Text = "Pendapatan Bersih\n" + Rupiah(kotor - keluar);
        }

        private static string Tanggal(object nilai)
        {
            return Convert.ToDateTime(nilai).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        }

        private static string Rupiah(decimal nilai)
        {
            return (nilai < 0 ? "-Rp " : "Rp ") + Math.Abs(nilai).ToString("N0", Id);
        }

        private static void Format(DataGridView grid, params string[] kolom)
        {
            foreach (string k in kolom)
            {
                if (grid.Columns[k] == null) continue;
                grid.Columns[k].DefaultCellStyle.Format = "N0";
                grid.Columns[k].DefaultCellStyle.FormatProvider = Id;
            }
        }

        private void btnTampilkan_Click(object sender, EventArgs e)
        {
            if (dtpDari.Value.Date > dtpSampai.Value.Date)
            {
                MessageBox.Show("Tanggal 'Dari' tidak boleh melewati 'Sampai'.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Tampilkan();
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
