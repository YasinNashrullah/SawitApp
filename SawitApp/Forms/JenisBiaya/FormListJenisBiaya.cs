using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormListJenisBiaya : Form
    {
        public FormListJenisBiaya()
        {
            InitializeComponent();
            AcceptButton = btnCari;
            LoadData();
        }

        public void LoadData(string keyword = "")
        {
            dgv.Columns.Clear();
            DataTable dt = Koneksi.GetData("SELECT id_jenis_biaya AS [ID], nama_biaya AS [Nama Biaya], kategori AS [Kategori], keterangan AS [Keterangan] FROM tb_jenis_biaya ORDER BY id_jenis_biaya ASC");
            dgv.DataSource = Bantuan.Saring(dt, keyword);
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            LoadData(txtCari.Text);
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            using (var f = new FormEntriJenisBiaya())
            {
                f.ShowDialog();
                LoadData();
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Pilih data yang ingin diubah terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgv.CurrentRow.Cells["ID"].Value.ToString();
            using (var f = new FormEntriJenisBiaya(id))
            {
                f.ShowDialog();
                LoadData();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Pilih data yang ingin dihapus terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgv.CurrentRow.Cells["ID"].Value.ToString();
            string nama = dgv.CurrentRow.Cells["Nama Biaya"].Value.ToString();

            if (Bantuan.MasihDipakai("id_jenis_biaya", id, "tb_pengeluaran")) return;

            var konfirmasi = MessageBox.Show($"Yakin ingin menghapus '{nama}'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi == DialogResult.Yes)
            {
                bool berhasil = Koneksi.ExecuteQuery("DELETE FROM tb_jenis_biaya WHERE id_jenis_biaya = ?", new OleDbParameter("@id", id));
                if (berhasil)
                {
                    MessageBox.Show("Data berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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