using System;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormEntriPengeluaran : Form
    {
        private string _idPengeluaran = "";
        private DataTable _dtTarif;

        public FormEntriPengeluaran()
        {
            InitializeComponent();
            AturInput();
            LoadComboBoxData();
            PasangEventHitungOtomatis();
        }

        public FormEntriPengeluaran(string idPengeluaran)
        {
            InitializeComponent();
            AturInput();
            _idPengeluaran = idPengeluaran;
            LoadComboBoxData();
            PasangEventHitungOtomatis();
            LoadDataEdit();
        }

        private void PasangEventHitungOtomatis()
        {
            cmbTarif.SelectedIndexChanged += (s, e) => { AturTotalManual(); HitungTotalOtomatis(); };
            txtJumlah.TextChanged += (s, e) => HitungTotalOtomatis();
            AturTotalManual();
        }

        // Total hanya bisa diketik jika tidak memakai tarif
        private void AturTotalManual()
        {
            txtTotalBiaya.ReadOnly = !string.IsNullOrEmpty(cmbTarif.SelectedValue?.ToString());
        }

        private void HitungTotalOtomatis()
        {
            if (cmbTarif.SelectedValue == null || cmbTarif.SelectedValue == DBNull.Value) return;

            string idTarif = cmbTarif.SelectedValue.ToString();
            if (string.IsNullOrEmpty(idTarif)) return; // Tanpa tarif (input manual)

            if (double.TryParse(txtJumlah.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double jumlah))
            {
                DataRow[] rows = _dtTarif.Select($"id_tarif = '{idTarif.Replace("'", "''")}'");
                if (rows.Length > 0 && rows[0]["nominal"] != DBNull.Value)
                {
                    decimal nominal = Convert.ToDecimal(rows[0]["nominal"]);
                    txtTotalBiaya.Text = ((decimal)jumlah * nominal).ToString("0");
                }
            }
        }

        private void LoadComboBoxData()
        {
            // 1. Kebun
            DataTable dtKebun = Koneksi.GetData("SELECT id_kebun, (id_kebun & ' - ' & nama_kebun) AS tampil_kebun FROM tb_kebun ORDER BY id_kebun ASC");
            cmbKebun.DataSource = dtKebun;
            cmbKebun.DisplayMember = "tampil_kebun";
            cmbKebun.ValueMember = "id_kebun";

            // 2. Pengguna
            DataTable dtPengguna = Koneksi.GetData("SELECT id_pengguna, (id_pengguna & ' - ' & nama_pengguna) AS tampil_pengguna FROM tb_pengguna WHERE status = True OR id_pengguna IN (SELECT id_pengguna FROM tb_pengeluaran WHERE id_pengeluaran = ?) ORDER BY id_pengguna ASC", new OleDbParameter("@id", _idPengeluaran));
            cmbPengguna.DataSource = dtPengguna;
            cmbPengguna.DisplayMember = "tampil_pengguna";
            cmbPengguna.ValueMember = "id_pengguna";

            if (!string.IsNullOrEmpty(UserSession.IdPengguna))
            {
                cmbPengguna.SelectedValue = UserSession.IdPengguna;
            }
            cmbPengguna.Enabled = Akses.IsAdmin;

            // 3. Tarif (Opsional - tambahkan pilihan "(kosong)" di baris pertama)
            _dtTarif = Koneksi.GetData("SELECT id_tarif, (id_tarif & ' - ' & nama_tarif) AS tampil_tarif, nominal FROM tb_tarif WHERE kategori = 'Pengeluaran' AND (status = True OR id_tarif IN (SELECT id_tarif FROM tb_pengeluaran WHERE id_pengeluaran = ?)) ORDER BY id_tarif ASC", new OleDbParameter("@id", _idPengeluaran));
            DataRow rowKosong = _dtTarif.NewRow();
            rowKosong["id_tarif"] = "";
            rowKosong["tampil_tarif"] = "(kosong / input manual)";
            rowKosong["nominal"] = 0;
            _dtTarif.Rows.InsertAt(rowKosong, 0);

            cmbTarif.DataSource = _dtTarif;
            cmbTarif.DisplayMember = "tampil_tarif";
            cmbTarif.ValueMember = "id_tarif";

            // 4. Jenis Biaya
            DataTable dtJenisBiaya = Koneksi.GetData("SELECT id_jenis_biaya, (id_jenis_biaya & ' - ' & nama_biaya) AS tampil_biaya FROM tb_jenis_biaya ORDER BY id_jenis_biaya ASC");
            cmbJenisBiaya.DataSource = dtJenisBiaya;
            cmbJenisBiaya.DisplayMember = "tampil_biaya";
            cmbJenisBiaya.ValueMember = "id_jenis_biaya";
        }

        private void LoadDataEdit()
        {
            DataTable dt = Koneksi.GetData("SELECT * FROM tb_pengeluaran WHERE id_pengeluaran = ?", new OleDbParameter("@id", _idPengeluaran));
            if (dt.Rows.Count > 0)
            {
                cmbKebun.SelectedValue = dt.Rows[0]["id_kebun"].ToString();
                cmbPengguna.SelectedValue = dt.Rows[0]["id_pengguna"].ToString();
                cmbJenisBiaya.SelectedValue = dt.Rows[0]["id_jenis_biaya"].ToString();

                if (dt.Rows[0]["id_tarif"] == DBNull.Value || string.IsNullOrEmpty(dt.Rows[0]["id_tarif"].ToString()))
                    cmbTarif.SelectedValue = "";
                else
                    cmbTarif.SelectedValue = dt.Rows[0]["id_tarif"].ToString();

                dtpTanggalPengeluaran.Value = Convert.ToDateTime(dt.Rows[0]["tanggal_pengeluaran"]);
                txtJumlah.Text = dt.Rows[0]["jumlah"].ToString();
                txtTotalBiaya.Text = Convert.ToDecimal(dt.Rows[0]["total_biaya"]).ToString("0");

                IsianAbu.Pasang(txtJumlah);
                IsianAbu.Pasang(txtTotalBiaya);
            }
        }

        private void AturInput()
        {
            txtJumlah.MaxLength = 10;
            txtTotalBiaya.MaxLength = 17;
            Validasi.HanyaAngka(txtJumlah);
            Validasi.HanyaAngka(txtTotalBiaya);
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (!Akses.BisaInput) return;

            if (cmbKebun.SelectedValue == null || cmbPengguna.SelectedValue == null || cmbJenisBiaya.SelectedValue == null)
            {
                MessageBox.Show("Pastikan Kebun, Petugas, dan Jenis Biaya sudah dipilih!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Validasi.Tanggal(dtpTanggalPengeluaran, "Tanggal pengeluaran")) return;
            if (!Validasi.Desimal(txtJumlah, "Jumlah", 100000, out double jumlah)) return;
            if (!Validasi.Uang(txtTotalBiaya, "Total biaya", out decimal totalBiaya)) return;

            string idKebun = cmbKebun.SelectedValue.ToString();
            string idPengguna = cmbPengguna.SelectedValue.ToString();
            string idJenisBiaya = cmbJenisBiaya.SelectedValue.ToString();
            string idTarif = cmbTarif.SelectedValue?.ToString() ?? "";
            object paramTarif = string.IsNullOrEmpty(idTarif) ? (object)DBNull.Value : idTarif;
            DateTime tanggal = dtpTanggalPengeluaran.Value.Date;

            bool berhasil;
            if (string.IsNullOrEmpty(_idPengeluaran))
            {
                string idBaru = Koneksi.GenerateId("tb_pengeluaran", "id_pengeluaran", "PGL");
                string query = "INSERT INTO tb_pengeluaran (id_pengeluaran, id_kebun, id_pengguna, id_tarif, id_jenis_biaya, tanggal_pengeluaran, jumlah, total_biaya) VALUES (?, ?, ?, ?, ?, ?, ?, ?)";
                berhasil = Koneksi.ExecuteQuery(query,
                    new OleDbParameter("@id", idBaru),
                    new OleDbParameter("@kebun", idKebun),
                    new OleDbParameter("@pengguna", idPengguna),
                    new OleDbParameter("@tarif", paramTarif),
                    new OleDbParameter("@jenis", idJenisBiaya),
                    new OleDbParameter("@tanggal", OleDbType.Date) { Value = tanggal },
                    new OleDbParameter("@jumlah", jumlah),
                    new OleDbParameter("@total", OleDbType.Currency) { Value = totalBiaya }
                );
            }
            else
            {
                string query = "UPDATE tb_pengeluaran SET id_kebun = ?, id_pengguna = ?, id_tarif = ?, id_jenis_biaya = ?, tanggal_pengeluaran = ?, jumlah = ?, total_biaya = ? WHERE id_pengeluaran = ?";
                berhasil = Koneksi.ExecuteQuery(query,
                    new OleDbParameter("@kebun", idKebun),
                    new OleDbParameter("@pengguna", idPengguna),
                    new OleDbParameter("@tarif", paramTarif),
                    new OleDbParameter("@jenis", idJenisBiaya),
                    new OleDbParameter("@tanggal", OleDbType.Date) { Value = tanggal },
                    new OleDbParameter("@jumlah", jumlah),
                    new OleDbParameter("@total", OleDbType.Currency) { Value = totalBiaya },
                    new OleDbParameter("@id", _idPengeluaran)
                );
            }

            if (berhasil)
            {
                MessageBox.Show("Data pengeluaran berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}