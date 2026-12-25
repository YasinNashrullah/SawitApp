using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormListPengguna : Form
    {
        public FormListPengguna()
        {
            InitializeComponent();
            AcceptButton = btnCari;
            LoadData();
        }

        public void LoadData(string keyword = "")
        {
            dgv.Columns.Clear();
            // Hash password sengaja tidak ditampilkan
            DataTable dt = Koneksi.GetData(@"SELECT id_pengguna AS [ID], 
                                 nama_pengguna AS [Nama Pengguna], 
                                 username AS [Username], 
                                 role AS [Role], 
                                 IIF(status = True, 'Aktif', 'Nonaktif') AS [Status] 
                          FROM tb_pengguna 
                          ORDER BY id_pengguna ASC");
            dt = Bantuan.Saring(dt, keyword);

            dgv.DataSource = dt;
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            LoadData(txtCari.Text);
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            using (var f = new FormEntriPengguna())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Pilih data pengguna yang ingin diubah terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgv.CurrentRow.Cells["ID"].Value.ToString();
            using (var f = new FormEntriPengguna(id))
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Pilih data pengguna yang ingin dihapus terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgv.CurrentRow.Cells["ID"].Value.ToString();
            string nama = dgv.CurrentRow.Cells["Nama Pengguna"].Value.ToString();

            if (id == UserSession.IdPengguna)
            {
                MessageBox.Show("Anda tidak dapat menghapus akun yang sedang digunakan login!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Bantuan.MasihDipakai("id_pengguna", id, "tb_panen", "tb_pengeluaran")) return;

            var konfirmasi = MessageBox.Show($"Yakin ingin menghapus pengguna '{nama}'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi == DialogResult.Yes)
            {
                bool berhasil = Koneksi.ExecuteQuery("DELETE FROM tb_pengguna WHERE id_pengguna = ?", new OleDbParameter("@id", id));
                if (berhasil)
                {
                    MessageBox.Show("Data pengguna berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
            }
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}