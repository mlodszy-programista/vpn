using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using VPN_Client.Properties;

namespace VPN_Client
{
    public partial class Main: Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            var screen = Screen.PrimaryScreen.WorkingArea;

            this.Location = new Point(
                screen.Right - this.Width,
                screen.Bottom - this.Height
            );
        }

        private void minimizeForm_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExitApplication();
        }

        void ExitApplication()
        {
            Environment.Exit(0);
        }

        private void programIcon_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
        }

        private void configButton_Click(object sender, EventArgs e)
        {

        }

        private void toogleConnectionButton_Click(object sender, EventArgs e)
        {
            toogleConnectionButton.Text = "Disconnect VPN";
            statusLabel.Text = "Status: Connected";
            connectToolStripMenuItem.Text = "Disconnect";
            statusLabel.ForeColor = Color.ForestGreen;
            statePicture.Image = Resources.open;
        }

        private void author_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://github.com/mlodszy-programista",
                UseShellExecute = true
            });
        }
    }
}
