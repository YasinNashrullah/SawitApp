using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormEntriJenisBiaya : Form
    {
        private string _idJenisBiaya = "";

        public FormEntriJenisBiaya()
        {
            InitializeComponent();
            AturInput();
            IsiComboKategori();
        }

        public FormEntriJenisBiaya(string idJenisBiaya)
        {
            InitializeComponent();
            AturInput();
            IsiComboKategori();
            _idJenisBiaya = idJenisBiaya;
            LoadDataEdit();
        }

        private void IsiComboKategori()
        {
            cmbKategori.Items.Clear();
            cmbKategori.Items.AddRange(new object[] { "Operasional", "Manen", "Perawatan" });
            cmbKategori.SelectedIndex = 0;
        }

        private void LoadDataEdit()
        {
            DataTable dt = Koneksi.GetData("SELECT * FROM tb_jenis_biaya WHERE id_jenis_biaya = ?", new OleDbParameter("@id", _idJenisBiaya));
            if (dt.Rows.Count > 0)
            {
                txtNamaBiaya.Text = dt.Rows[0]["nama_biaya"].ToString();
                cmbKategori.SelectedItem = dt.Rows[0]["kategori"].ToString();
                txtKeterangan.Text = dt.Rows[0]["keterangan"].ToString();

                IsianAbu.Pasang(txtNamaBiaya);
                IsianAbu.Pasang(txtKeterangan, false);
            }
        }

        private void AturInput()
        {
            txtNamaBiaya.MaxLength = 100;
            txtKeterangan.MaxLength = 255;
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (!Validasi.Teks(txtNamaBiaya, "Nama biaya", 3)) return;
            if (!Validasi.BelumAda(txtNamaBiaya, "Nama biaya", "tb_jenis_biaya", "nama_biaya", "id_jenis_biaya", _idJenisBiaya)) return;

            bool berhasil;
            if (string.IsNullOrEmpty(_idJenisBiaya))
            {
                string query = "INSERT INTO tb_jenis_biaya (id_jenis_biaya, nama_biaya, kategori, keterangan) VALUES (?, ?, ?, ?)";
                berhasil = Koneksi.ExecuteQuery(query,
                    new OleDbParameter("@idBaru", Koneksi.GenerateId("tb_jenis_biaya", "id_jenis_biaya", "JBY")),
                    new OleDbParameter("@nama", txtNamaBiaya.Text.Trim()),
                    new OleDbParameter("@kategori", cmbKategori.SelectedItem.ToString()),
                    new OleDbParameter("@ket", txtKeterangan.Text.Trim())
                );
            }
            else
            {
                string query = "UPDATE tb_jenis_biaya SET nama_biaya = ?, kategori = ?, keterangan = ? WHERE id_jenis_biaya = ?";
                berhasil = Koneksi.ExecuteQuery(query,
                    new OleDbParameter("@nama", txtNamaBiaya.Text.Trim()),
                    new OleDbParameter("@kategori", cmbKategori.SelectedItem.ToString()),
                    new OleDbParameter("@ket", txtKeterangan.Text.Trim()),
                    new OleDbParameter("@id", _idJenisBiaya)
                );
            }

            if (berhasil)
            {
                MessageBox.Show("Data berhasil disimpan ke database.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}