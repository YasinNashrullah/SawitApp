using System;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormEntriPanen : Form
    {
        private string _idPanen = "";

        public FormEntriPanen()
        {
            InitializeComponent();
            AturInput();
            LoadComboBoxData();
        }

        public FormEntriPanen(string idPanen)
        {
            InitializeComponent();
            AturInput();
            _idPanen = idPanen;
            LoadComboBoxData();
            LoadDataEdit();
        }

        private void LoadComboBoxData()
        {
            // Isi ComboBox Kebun dari tb_kebun
            DataTable dtKebun = Koneksi.GetData("SELECT id_kebun, nama_kebun FROM tb_kebun ORDER BY nama_kebun ASC");
            cmbKebun.DataSource = dtKebun;
            cmbKebun.DisplayMember = "nama_kebun";
            cmbKebun.ValueMember = "id_kebun";

            // Isi ComboBox Pengguna (Petugas / Admin) dari tb_pengguna
            DataTable dtPengguna = Koneksi.GetData("SELECT id_pengguna, nama_pengguna FROM tb_pengguna WHERE status = True OR id_pengguna IN (SELECT id_pengguna FROM tb_panen WHERE id_panen = ?) ORDER BY nama_pengguna ASC", new OleDbParameter("@id", _idPanen));
            cmbPengguna.DataSource = dtPengguna;
            cmbPengguna.DisplayMember = "nama_pengguna";
            cmbPengguna.ValueMember = "id_pengguna";

            // Otomatis pilih user yang sedang login jika tersedia di daftar
            if (!string.IsNullOrEmpty(UserSession.IdPengguna))
            {
                cmbPengguna.SelectedValue = UserSession.IdPengguna;
            }
            cmbPengguna.Enabled = Akses.IsAdmin; // Petugas tidak bisa mencatat atas nama orang lain

            // Isi ComboBox Tarif (kategori Pendapatan) dari tb_tarif
            DataTable dtTarif = Koneksi.GetData("SELECT id_tarif, nama_tarif FROM tb_tarif WHERE kategori = 'Pendapatan' AND (status = True OR id_tarif IN (SELECT id_tarif FROM tb_panen WHERE id_panen = ?)) ORDER BY nama_tarif ASC", new OleDbParameter("@id", _idPanen));
            cmbTarif.DataSource = dtTarif;
            cmbTarif.DisplayMember = "nama_tarif";
            cmbTarif.ValueMember = "id_tarif";
        }

        private void LoadDataEdit()
        {
            DataTable dt = Koneksi.GetData("SELECT * FROM tb_panen WHERE id_panen = ?", new OleDbParameter("@id", _idPanen));
            if (dt.Rows.Count > 0)
            {
                cmbKebun.SelectedValue = dt.Rows[0]["id_kebun"].ToString();
                cmbPengguna.SelectedValue = dt.Rows[0]["id_pengguna"].ToString();
                cmbTarif.SelectedValue = dt.Rows[0]["id_tarif"].ToString();
                dtpTanggalPanen.Value = Convert.ToDateTime(dt.Rows[0]["tanggal_panen"]);
                txtTonase.Text = dt.Rows[0]["tonase"].ToString();

                IsianAbu.Pasang(txtTonase);
            }
        }

        private void AturInput()
        {
            txtTonase.MaxLength = 10;
            Validasi.HanyaAngka(txtTonase);
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (!Akses.BisaInput) return;

            if (cmbKebun.SelectedValue == null || cmbPengguna.SelectedValue == null || cmbTarif.SelectedValue == null)
            {
                MessageBox.Show("Pastikan data Kebun, Petugas, dan Tarif sudah dipilih!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Validasi.Tanggal(dtpTanggalPanen, "Tanggal panen")) return;
            if (!Validasi.Desimal(txtTonase, "Tonase", 1000, out double tonase)) return;

            string idKebun = cmbKebun.SelectedValue.ToString();
            string idPengguna = cmbPengguna.SelectedValue.ToString();
            string idTarif = cmbTarif.SelectedValue.ToString();
            DateTime tanggal = dtpTanggalPanen.Value.Date;

            bool berhasil;
            if (string.IsNullOrEmpty(_idPanen))
            {
                string idBaru = Koneksi.GenerateId("tb_panen", "id_panen", "PNN");
                string query = "INSERT INTO tb_panen (id_panen, id_kebun, id_pengguna, id_tarif, tanggal_panen, tonase) VALUES (?, ?, ?, ?, ?, ?)";
                berhasil = Koneksi.ExecuteQuery(query,
                    new OleDbParameter("@id", idBaru),
                    new OleDbParameter("@kebun", idKebun),
                    new OleDbParameter("@pengguna", idPengguna),
                    new OleDbParameter("@tarif", idTarif),
                    new OleDbParameter("@tanggal", OleDbType.Date) { Value = tanggal },
                    new OleDbParameter("@tonase", tonase)
                );
            }
            else
            {
                string query = "UPDATE tb_panen SET id_kebun = ?, id_pengguna = ?, id_tarif = ?, tanggal_panen = ?, tonase = ? WHERE id_panen = ?";
                berhasil = Koneksi.ExecuteQuery(query,
                    new OleDbParameter("@kebun", idKebun),
                    new OleDbParameter("@pengguna", idPengguna),
                    new OleDbParameter("@tarif", idTarif),
                    new OleDbParameter("@tanggal", OleDbType.Date) { Value = tanggal },
                    new OleDbParameter("@tonase", tonase),
                    new OleDbParameter("@id", _idPanen)
                );
            }

            if (berhasil)
            {
                MessageBox.Show("Data panen berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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