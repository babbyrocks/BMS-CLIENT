using System;
using System.Windows.Forms;

namespace BMSClient
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Show Splash Screen for 3 seconds
            using (var splash = new SplashForm())
            {
                splash.Show();
                Application.DoEvents();
                System.Threading.Thread.Sleep(3000); // 3 seconds
                splash.Close();
            }

            Application.Run(new MainForm());
        }
    }
}