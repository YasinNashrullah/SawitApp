using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormListPengeluaran : Form
    {
        public FormListPengeluaran()
        {
            InitializeComponent();
            AcceptButton = btnCari;
            btnTambah.Visible = btnUbah.Visible = Akses.BisaInput;
            btnHapus.Visible = Akses.BisaHapus;
            LoadData();
        }

        public void LoadData(string keyword = "")
        {
            dgv.Columns.Clear();
            DataTable dt = Koneksi.GetData(@"SELECT id_pengeluaran AS [ID Pengeluaran], 
                                 id_kebun AS [Kebun], 
                                 id_pengguna AS [Petugas], 
                                 IIF(ISNULL(id_tarif), '-', id_tarif) AS [Tarif],
                                 id_jenis_biaya AS [Jenis Biaya], 
                                 FORMAT(tanggal_pengeluaran, 'dd/MM/yyyy') AS [Tanggal Pengeluaran], 
                                 jumlah AS [Jumlah], 
                                 FORMAT(total_biaya, '#,##0') AS [Total Biaya]
                          FROM tb_pengeluaran 
                          ORDER BY id_pengeluaran ASC");

            Bantuan.GantiDenganNama(dt, "Kebun", Bantuan.Kamus("tb_kebun", "id_kebun", "nama_kebun"));
            Bantuan.GantiDenganNama(dt, "Petugas", Bantuan.Kamus("tb_pengguna", "id_pengguna", "nama_pengguna"));
            Bantuan.GantiDenganNama(dt, "Tarif", Bantuan.Kamus("tb_tarif", "id_tarif", "nama_tarif"));
            Bantuan.GantiDenganNama(dt, "Jenis Biaya", Bantuan.Kamus("tb_jenis_biaya", "id_jenis_biaya", "nama_biaya"));
            dt = Bantuan.Saring(dt, keyword);

            dgv.DataSource = dt;
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            LoadData(txtCari.Text);
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            using (var f = new FormEntriPengeluaran())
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
                MessageBox.Show("Pilih data pengeluaran yang ingin diubah terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgv.CurrentRow.Cells["ID Pengeluaran"].Value.ToString();
            using (var f = new FormEntriPengeluaran(id))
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
                MessageBox.Show("Pilih data pengeluaran yang ingin dihapus terlebih dahulu.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgv.CurrentRow.Cells["ID Pengeluaran"].Value.ToString();
            string jenis = dgv.CurrentRow.Cells["Jenis Biaya"].Value.ToString();
            string tgl = dgv.CurrentRow.Cells["Tanggal Pengeluaran"].Value.ToString();

            var konfirmasi = MessageBox.Show($"Yakin ingin menghapus pengeluaran '{id}' (Jenis: {jenis}, Tanggal: {tgl})?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (konfirmasi == DialogResult.Yes)
            {
                bool berhasil = Koneksi.ExecuteQuery("DELETE FROM tb_pengeluaran WHERE id_pengeluaran = ?", new OleDbParameter("@id", id));
                if (berhasil)
                {
                    MessageBox.Show("Data pengeluaran berhasil dihapus.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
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