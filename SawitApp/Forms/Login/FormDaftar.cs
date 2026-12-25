using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormDaftar : Form
    {
        public string UsernameBaru { get; private set; }

        public FormDaftar()
        {
            InitializeComponent();
            // Admin sengaja tidak tersedia: hanya Admin yang boleh membuat akun Admin
            cmbRole.Items.AddRange(new object[] { "Petugas", "Pemilik" });
            cmbRole.SelectedIndex = 0;
            AcceptButton = btnDaftar;
            CancelButton = btnBatal;
        }

        private void btnDaftar_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (!Validasi.NamaOrang(txtNama, "Nama lengkap")) return;
            if (!Validasi.Username(txtUsername)) return;
            if (!Validasi.Password(txtPassword)) return;
            if (password != txtUlangi.Text.Trim())
            {
                Peringatan("Ulangi Password tidak sama.");
                return;
            }
            if (Koneksi.GetData("SELECT id_pengguna FROM tb_pengguna WHERE username = ?", new OleDbParameter("@user", username)).Rows.Count > 0)
            {
                Peringatan("Username sudah digunakan.");
                return;
            }

            // Akun baru nonaktif sampai disetujui Admin
            bool berhasil = Koneksi.ExecuteQuery(
                "INSERT INTO tb_pengguna (id_pengguna, nama_pengguna, username, [password], role, status) VALUES (?, ?, ?, ?, ?, ?)",
                new OleDbParameter("@id", Koneksi.GenerateId("tb_pengguna", "id_pengguna", "USR")),
                new OleDbParameter("@nama", nama),
                new OleDbParameter("@user", username),
                new OleDbParameter("@pass", Koneksi.HashPassword(password)),
                new OleDbParameter("@role", cmbRole.SelectedItem.ToString()),
                new OleDbParameter("@status", OleDbType.Boolean) { Value = false });

            if (berhasil)
            {
                MessageBox.Show("Pendaftaran berhasil. Akun bisa dipakai setelah diaktifkan oleh Admin.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UsernameBaru = username;
                DialogResult = DialogResult.OK;
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void Peringatan(string pesan)
        {
            MessageBox.Show(pesan, "Daftar Akun", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
