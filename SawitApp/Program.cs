using System;
using System.Windows.Forms;

namespace SawitApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Login -> Menu. Setelah logout kembali ke Login.
            while (true)
            {
                using (var login = new FormLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK) break;
                }

                using (var menu = new FormMenu())
                {
                    Application.Run(menu);
                    if (!menu.Logout) break;
                }
                Akses.Keluar();
            }
        }
    }
}
