using System;
using System.Windows.Forms;

namespace SawitApp
{
    public partial class FormMenu : Form
    {
        public bool Logout { get; private set; }

        public FormMenu()
        {
            InitializeComponent();
            TerapkanHakAkses();
        }

        // Tampilkan hanya menu yang boleh diakses, lalu susun ulang tanpa celah
        private void TerapkanHakAkses()
        {
            lblUser.Text = $"{UserSession.NamaPengguna}  ({UserSession.Role})";

            var menu = new (Control tombol, bool boleh)[]
            {
                (btnPengguna, Akses.IsAdmin),
                (btnKebun, Akses.IsAdmin),
                (btnTarif, Akses.IsAdmin),
                (btnJenisBiaya, Akses.IsAdmin),
                (btnPanen, true),
                (btnPengeluaran, true),
                (btnLaporan, Akses.BisaLaporan),
                (btnLogout, true),
                (btnKeluar, true)
            };

            // Jarak mengikuti ukuran tombol yang sudah diskalakan (aman untuk layar DPI tinggi)
            int y = lblUser.Bottom + btnKeluar.Height / 3;
            foreach (var item in menu)
            {
                item.tombol.Visible = item.boleh;
                if (!item.boleh) continue;
                item.tombol.Top = y;
                y += item.tombol.Height * 4 / 3;
            }
            ClientSize = new System.Drawing.Size(ClientSize.Width, y + btnKeluar.Height / 4);
        }

        private void btnLaporan_Click(object sender, EventArgs e) { new FormLaporan().ShowDialog(); }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Logout = true;
            Close();
        }

        private void btnPengguna_Click(object sender, EventArgs e) { if (Akses.IsAdmin) new FormListPengguna().ShowDialog(); }

        private void btnKebun_Click(object sender, EventArgs e) { if (Akses.IsAdmin) new FormListKebun().ShowDialog(); }

        private void btnPanen_Click(object sender, EventArgs e) { new FormListPanen().ShowDialog(); }

        private void btnTarif_Click(object sender, EventArgs e) { if (Akses.IsAdmin) new FormListTarif().ShowDialog(); }

        private void btnJenisBiaya_Click(object sender, EventArgs e) { if (Akses.IsAdmin) new FormListJenisBiaya().ShowDialog(); }

        private void btnPengeluaran_Click(object sender, EventArgs e) { new FormListPengeluaran().ShowDialog(); }

        private void btnKeluar_Click(object sender, EventArgs e) { Close(); }
    }
}
