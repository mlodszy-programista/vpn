using System;
using System.Threading;
using System.Windows.Forms;

namespace VPN_Client
{
    static class Program
    {
        private static Mutex mutex;

        [STAThread]
        static void Main()
        {
            bool createdNew;

            mutex = new Mutex(true, "VPN", out createdNew);

            if (!createdNew)
            {
                MessageBox.Show(
                    "The application has already been launched.",
                    "Warning!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Main());
            mutex.ReleaseMutex();
        }
    }
}
