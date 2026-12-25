using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormEntriTarif : Form
    {
        private string _idTarif = "";

        public FormEntriTarif()
        {
            InitializeComponent();
            AturInput();
            IsiCombo();
            chkStatus.Checked = true;
        }

        public FormEntriTarif(string idTarif)
        {
            InitializeComponent();
            AturInput();
            IsiCombo();
            _idTarif = idTarif;
            LoadDataEdit();
        }

        private void IsiCombo()
        {
            cmbKategori.Items.Clear();
            cmbKategori.Items.AddRange(new object[] { "Pendapatan", "Pengeluaran" });
            cmbKategori.SelectedIndex = 0;

            cmbSatuan.Items.Clear();
            cmbSatuan.Items.AddRange(new object[] { "Per Ton", "Per Hektar", "Per Periode" });
            cmbSatuan.SelectedIndex = 0;
        }

        private void LoadDataEdit()
        {
            DataTable dt = Koneksi.GetData("SELECT * FROM tb_tarif WHERE id_tarif = ?", new OleDbParameter("@id", _idTarif));
            if (dt.Rows.Count > 0)
            {
                txtNamaTarif.Text = dt.Rows[0]["nama_tarif"].ToString();
                cmbKategori.SelectedIndex = cmbKategori.FindStringExact(dt.Rows[0]["kategori"].ToString());
                txtNominal.Text = Convert.ToDecimal(dt.Rows[0]["nominal"]).ToString("0");
                cmbSatuan.SelectedIndex = cmbSatuan.FindStringExact(dt.Rows[0]["satuan"].ToString());
                chkStatus.Checked = Convert.ToBoolean(dt.Rows[0]["status"]);

                IsianAbu.Pasang(txtNamaTarif);
                IsianAbu.Pasang(txtNominal);
            }
        }

        private void AturInput()
        {
            txtNamaTarif.MaxLength = 100;
            txtNominal.MaxLength = 17;
            Validasi.HanyaAngka(txtNominal);
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (!Validasi.Teks(txtNamaTarif, "Nama tarif", 3)) return;
            if (!Validasi.BelumAda(txtNamaTarif, "Nama tarif", "tb_tarif", "nama_tarif", "id_tarif", _idTarif)) return;
            if (!Validasi.Uang(txtNominal, "Nominal tarif", out decimal nominal)) return;

            bool statusAktif = chkStatus.Checked;
            bool berhasil;

            if (string.IsNullOrEmpty(_idTarif))
            {
                string query = "INSERT INTO tb_tarif (id_tarif, nama_tarif, kategori, nominal, satuan, status) VALUES (?, ?, ?, ?, ?, ?)";
                berhasil = Koneksi.ExecuteQuery(query,
                    new OleDbParameter("@idBaru", Koneksi.GenerateId("tb_tarif", "id_tarif", "TRF")),
                    new OleDbParameter("@nama", txtNamaTarif.Text.Trim()),
                    new OleDbParameter("@kategori", cmbKategori.SelectedItem.ToString()),
                    new OleDbParameter("@nominal", OleDbType.Currency) { Value = nominal },
                    new OleDbParameter("@satuan", cmbSatuan.SelectedItem.ToString()),
                    new OleDbParameter("@status", OleDbType.Boolean) { Value = statusAktif }
                );
            }
            else
            {
                string query = "UPDATE tb_tarif SET nama_tarif = ?, kategori = ?, nominal = ?, satuan = ?, status = ? WHERE id_tarif = ?";
                berhasil = Koneksi.ExecuteQuery(query,
                    new OleDbParameter("@nama", txtNamaTarif.Text.Trim()),
                    new OleDbParameter("@kategori", cmbKategori.SelectedItem.ToString()),
                    new OleDbParameter("@nominal", OleDbType.Currency) { Value = nominal },
                    new OleDbParameter("@satuan", cmbSatuan.SelectedItem.ToString()),
                    new OleDbParameter("@status", OleDbType.Boolean) { Value = statusAktif },
                    new OleDbParameter("@id", _idTarif)
                );
            }

            if (berhasil)
            {
                MessageBox.Show("Data tarif berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}