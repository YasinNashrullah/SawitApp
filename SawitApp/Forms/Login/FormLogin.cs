using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            AcceptButton = btnMasuk;
            CancelButton = btnKeluar;
        }

        private void btnMasuk_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            if (username == "" || password == "")
            {
                Peringatan("Username dan password wajib diisi!");
                return;
            }

            DataTable dt = Koneksi.GetData("SELECT * FROM tb_pengguna WHERE username = ?", new OleDbParameter("@user", username));
            if (dt.Rows.Count == 0 || !string.Equals(dt.Rows[0]["password"].ToString(), Koneksi.HashPassword(password), StringComparison.OrdinalIgnoreCase))
            {
                Peringatan("Username atau password salah.");
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            DataRow user = dt.Rows[0];
            if (!Convert.ToBoolean(user["status"]))
            {
                Peringatan("Akun Anda belum aktif atau dinonaktifkan. Hubungi Admin.");
                return;
            }

            string role = user["role"].ToString();
            if (role != "Admin" && role != "Petugas" && role != "Pemilik")
            {
                Peringatan("Role akun tidak dikenali. Hubungi Admin.");
                return;
            }

            UserSession.IdPengguna = user["id_pengguna"].ToString();
            UserSession.NamaPengguna = user["nama_pengguna"].ToString();
            UserSession.Username = user["username"].ToString();
            UserSession.Role = role;
            DialogResult = DialogResult.OK;
        }

        private void btnDaftar_Click(object sender, EventArgs e)
        {
            using (var f = new FormDaftar())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    txtUsername.Text = f.UsernameBaru;
                    txtPassword.Clear();
                }
            }
        }

        private void chkLihat_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkLihat.Checked;
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void Peringatan(string pesan)
        {
            MessageBox.Show(pesan, "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
