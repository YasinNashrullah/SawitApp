using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormListTarif : Form
    {
        public FormListTarif()
        {
            InitializeComponent();
            AcceptButton = btnCari;
            LoadData();
        }

        public void LoadData(string keyword = "")
        {
            dgv.Columns.Clear();
            string query = @"SELECT id_tarif AS [ID], 
                                    nama_tarif AS [Nama Tarif], 
                                    kategori AS [Kategori], 
                                    nominal AS [Nominal], 
                                    satuan AS [Satuan], 
                                    IIF(status = True, 'Aktif', 'Nonaktif') AS [Status] 
                             FROM tb_tarif 
                             ORDER BY id_tarif ASC";

            DataTable dt = Koneksi.GetData(query);
            dgv.DataSource = Bantuan.Saring(dt, keyword);
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            LoadData(txtCari.Text);
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            using (var f = new FormEntriTarif())
            {
                f.ShowDialog();
                LoadData();
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Pilih data tarif yang ingin diubah terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgv.CurrentRow.Cells["ID"].Value.ToString();
            using (var f = new FormEntriTarif(id))
            {
                f.ShowDialog();
                LoadData();
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null)
            {
                MessageBox.Show("Pilih data tarif yang ingin dihapus terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgv.CurrentRow.Cells["ID"].Value.ToString();
            string nama = dgv.CurrentRow.Cells["Nama Tarif"].Value.ToString();

            if (Bantuan.MasihDipakai("id_tarif", id, "tb_panen", "tb_pengeluaran")) return;

            var konfirmasi = MessageBox.Show($"Yakin ingin menghapus tarif '{nama}'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi == DialogResult.Yes)
            {
                bool berhasil = Koneksi.ExecuteQuery("DELETE FROM tb_tarif WHERE id_tarif = ?", new OleDbParameter("@id", id));
                if (berhasil)
                {
                    MessageBox.Show("Data tarif berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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