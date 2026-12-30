using System;
using System.Windows.Forms;
using otomobil_takip.Forms;

namespace otomobil_takip
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (LoginForm loginForm = new LoginForm())
                {
                    DialogResult sonuc = loginForm.ShowDialog();
                    if (sonuc != DialogResult.OK || loginForm.GirisYapanKullanici == null)
                    {
                        break;
                    }

                    using (MainForm mainForm = new MainForm(loginForm.GirisYapanKullanici))
                    {
                        Application.Run(mainForm);
                        if (!mainForm.CikisYapildi)
                        {
                            break;
                        }
                    }
                }
            }
        }
    }
}