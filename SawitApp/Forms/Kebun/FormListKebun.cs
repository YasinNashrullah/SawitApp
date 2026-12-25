using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormListKebun : Form
    {
        public FormListKebun()
        {
            InitializeComponent();
            AcceptButton = btnCari;
            LoadData();
        }

        public void LoadData(string keyword = "")
        {
            dgv.Columns.Clear();
            DataTable dt = Koneksi.GetData("SELECT id_kebun AS [ID], nama_kebun AS [Nama Kebun], lokasi AS [Lokasi], luas_lahan AS [Luas (Ha)], nama_pemilik AS [Pemilik], keterangan AS [Keterangan] FROM tb_kebun ORDER BY id_kebun ASC");
            dgv.DataSource = Bantuan.Saring(dt, keyword);
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            LoadData(txtCari.Text);
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            using (var f = new FormEntriKebun())
            {
                f.ShowDialog();
                LoadData();
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Pilih data kebun yang ingin diubah terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgv.CurrentRow.Cells["ID"].Value.ToString();
            using (var f = new FormEntriKebun(id))
            {
                f.ShowDialog();
                LoadData();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Pilih data kebun yang ingin dihapus terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgv.CurrentRow.Cells["ID"].Value.ToString();
            string nama = dgv.CurrentRow.Cells["Nama Kebun"].Value.ToString();

            if (Bantuan.MasihDipakai("id_kebun", id, "tb_panen", "tb_pengeluaran")) return;

            var konfirmasi = MessageBox.Show($"Yakin ingin menghapus '{nama}'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi == DialogResult.Yes)
            {
                bool berhasil = Koneksi.ExecuteQuery("DELETE FROM tb_kebun WHERE id_kebun = ?", new OleDbParameter("@id", id));
                if (berhasil)
                {
                    MessageBox.Show("Data kebun berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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