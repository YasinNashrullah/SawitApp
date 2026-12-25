using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormEntriPengguna : Form
    {
        private string _idPengguna = "";

        public FormEntriPengguna()
        {
            InitializeComponent();
            AturInput();
            IsiComboRole();
            chkStatus.Checked = true;
        }

        public FormEntriPengguna(string idPengguna)
        {
            InitializeComponent();
            AturInput();
            IsiComboRole();
            _idPengguna = idPengguna;
            LoadDataEdit();
        }

        private void IsiComboRole()
        {
            cmbRole.Items.Clear();
            // Sesuai struktur tabel tb_pengguna di laporan: Admin, Petugas, Pemilik
            cmbRole.Items.AddRange(new object[] { "Admin", "Petugas", "Pemilik" });
            cmbRole.SelectedIndex = 0;
        }

        private void LoadDataEdit()
        {
            DataTable dt = Koneksi.GetData("SELECT * FROM tb_pengguna WHERE id_pengguna = ?", new OleDbParameter("@id", _idPengguna));

            // Admin tidak boleh menurunkan role / menonaktifkan akunnya sendiri
            cmbRole.Enabled = chkStatus.Enabled = _idPengguna != UserSession.IdPengguna;
            if (dt.Rows.Count > 0)
            {
                txtNamaPengguna.Text = dt.Rows[0]["nama_pengguna"].ToString();
                txtUsername.Text = dt.Rows[0]["username"].ToString();
                // Kosongkan txtPassword agar hash tidak terlihat; isi hanya jika ingin mengganti password
                txtPassword.Text = "";
                cmbRole.SelectedItem = dt.Rows[0]["role"].ToString();
                chkStatus.Checked = Convert.ToBoolean(dt.Rows[0]["status"]);

                IsianAbu.Pasang(txtNamaPengguna);
                IsianAbu.Pasang(txtUsername);
                lblPassword.Text = "Password Baru";
            }
        }

        private bool IsUsernameSudahAda(string username, string excludeId)
        {
            DataTable dt = Koneksi.GetData("SELECT id_pengguna FROM tb_pengguna WHERE username = ? AND id_pengguna <> ?",
                new OleDbParameter("@user", username),
                new OleDbParameter("@id", excludeId));
            return dt.Rows.Count > 0;
        }

        private void AturInput()
        {
            txtNamaPengguna.MaxLength = 100;
            txtUsername.MaxLength = 50;
            txtPassword.MaxLength = 100;
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            string nama = txtNamaPengguna.Text.Trim();
            string username = txtUsername.Text.Trim();
            string rawPassword = txtPassword.Text.Trim();
            bool isModeTambah = string.IsNullOrEmpty(_idPengguna);

            if (!Validasi.NamaOrang(txtNamaPengguna, "Nama pengguna")) return;
            if (!Validasi.Username(txtUsername)) return;
            // Saat Ubah, password boleh kosong (artinya tidak diganti)
            if ((isModeTambah || rawPassword != "") && !Validasi.Password(txtPassword)) return;

            if (IsUsernameSudahAda(username, _idPengguna))
            {
                MessageBox.Show("Username sudah digunakan oleh pengguna lain. Gunakan username berbeda.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool statusAktif = chkStatus.Checked;
            bool berhasil;

            if (isModeTambah)
            {
                // Simpan password dalam bentuk SHA-256 hash sesuai spesifikasi laporan
                string hashedPassword = Koneksi.HashPassword(rawPassword);
                string query = "INSERT INTO tb_pengguna (id_pengguna, nama_pengguna, username, [password], role, status) VALUES (?, ?, ?, ?, ?, ?)";
                berhasil = Koneksi.ExecuteQuery(query,
                    new OleDbParameter("@id", Koneksi.GenerateId("tb_pengguna", "id_pengguna", "USR")),
                    new OleDbParameter("@nama", nama),
                    new OleDbParameter("@user", username),
                    new OleDbParameter("@pass", hashedPassword),
                    new OleDbParameter("@role", cmbRole.SelectedItem.ToString()),
                    new OleDbParameter("@status", OleDbType.Boolean) { Value = statusAktif }
                );
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(rawPassword))
                {
                    // Update beserta password baru (di-hash)
                    string hashedPassword = Koneksi.HashPassword(rawPassword);
                    string query = "UPDATE tb_pengguna SET nama_pengguna = ?, username = ?, [password] = ?, role = ?, status = ? WHERE id_pengguna = ?";
                    berhasil = Koneksi.ExecuteQuery(query,
                        new OleDbParameter("@nama", nama),
                        new OleDbParameter("@user", username),
                        new OleDbParameter("@pass", hashedPassword),
                        new OleDbParameter("@role", cmbRole.SelectedItem.ToString()),
                        new OleDbParameter("@status", OleDbType.Boolean) { Value = statusAktif },
                        new OleDbParameter("@id", _idPengguna)
                    );
                }
                else
                {
                    // Update data tanpa mengubah password lama
                    string query = "UPDATE tb_pengguna SET nama_pengguna = ?, username = ?, role = ?, status = ? WHERE id_pengguna = ?";
                    berhasil = Koneksi.ExecuteQuery(query,
                        new OleDbParameter("@nama", nama),
                        new OleDbParameter("@user", username),
                        new OleDbParameter("@role", cmbRole.SelectedItem.ToString()),
                        new OleDbParameter("@status", OleDbType.Boolean) { Value = statusAktif },
                        new OleDbParameter("@id", _idPengguna)
                    );
                }
            }

            if (berhasil)
            {
                MessageBox.Show("Data pengguna berhasil disimpan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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