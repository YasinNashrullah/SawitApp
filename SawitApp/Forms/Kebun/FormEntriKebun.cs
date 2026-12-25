using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormEntriKebun : Form
    {
        private string _idKebun = "";

        public FormEntriKebun()
        {
            InitializeComponent();
            AturInput();
        }

        public FormEntriKebun(string idKebun)
        {
            InitializeComponent();
            AturInput();
            _idKebun = idKebun;
            LoadDataEdit();
        }

        private void LoadDataEdit()
        {
            DataTable dt = Koneksi.GetData("SELECT * FROM tb_kebun WHERE id_kebun = ?", new OleDbParameter("@id", _idKebun));
            if (dt.Rows.Count > 0)
            {
                txtNamaKebun.Text = dt.Rows[0]["nama_kebun"].ToString();
                txtLokasi.Text = dt.Rows[0]["lokasi"].ToString();
                txtLuasLahan.Text = dt.Rows[0]["luas_lahan"].ToString();
                txtNamaPemilik.Text = dt.Rows[0]["nama_pemilik"].ToString();
                txtKeterangan.Text = dt.Rows[0]["keterangan"].ToString();

                IsianAbu.Pasang(txtNamaKebun);
                IsianAbu.Pasang(txtLokasi);
                IsianAbu.Pasang(txtLuasLahan);
                IsianAbu.Pasang(txtNamaPemilik);
                IsianAbu.Pasang(txtKeterangan, false);
            }
        }

        private void AturInput()
        {
            txtNamaKebun.MaxLength = 100;
            txtLokasi.MaxLength = 150;
            txtNamaPemilik.MaxLength = 100;
            txtKeterangan.MaxLength = 255;
            Validasi.HanyaAngka(txtLuasLahan);
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (!Validasi.Teks(txtNamaKebun, "Nama kebun", 3)) return;
            if (!Validasi.BelumAda(txtNamaKebun, "Nama kebun", "tb_kebun", "nama_kebun", "id_kebun", _idKebun)) return;
            if (!Validasi.Teks(txtLokasi, "Lokasi", 3)) return;
            if (!Validasi.Desimal(txtLuasLahan, "Luas lahan", 100000, out double luasLahan)) return;
            if (!Validasi.NamaOrang(txtNamaPemilik, "Nama pemilik")) return;

            bool berhasil;
            if (string.IsNullOrEmpty(_idKebun))
            {
                string query = "INSERT INTO tb_kebun (id_kebun, nama_kebun, lokasi, luas_lahan, nama_pemilik, keterangan) VALUES (?, ?, ?, ?, ?, ?)";
                berhasil = Koneksi.ExecuteQuery(query,
                    new OleDbParameter("@idBaru", Koneksi.GenerateId("tb_kebun", "id_kebun", "KBN")),
                    new OleDbParameter("@nama", txtNamaKebun.Text.Trim()),
                    new OleDbParameter("@lokasi", txtLokasi.Text.Trim()),
                    new OleDbParameter("@luas", luasLahan),
                    new OleDbParameter("@pemilik", txtNamaPemilik.Text.Trim()),
                    new OleDbParameter("@ket", txtKeterangan.Text.Trim())
                );
            }
            else
            {
                string query = "UPDATE tb_kebun SET nama_kebun = ?, lokasi = ?, luas_lahan = ?, nama_pemilik = ?, keterangan = ? WHERE id_kebun = ?";
                berhasil = Koneksi.ExecuteQuery(query,
                    new OleDbParameter("@nama", txtNamaKebun.Text.Trim()),
                    new OleDbParameter("@lokasi", txtLokasi.Text.Trim()),
                    new OleDbParameter("@luas", luasLahan),
                    new OleDbParameter("@pemilik", txtNamaPemilik.Text.Trim()),
                    new OleDbParameter("@ket", txtKeterangan.Text.Trim()),
                    new OleDbParameter("@id", _idKebun)
                );
            }

            if (berhasil)
            {
                MessageBox.Show("Data kebun berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}