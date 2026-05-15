using System;
using System.Drawing;
using System.Windows.Forms;

namespace BMSClient
{
    public partial class SplashForm : Form
    {
        public SplashForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Loading...";
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(600, 400);           // Change to match your image size
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.TopMost = true;

            try
            {
                this.BackgroundImage = Image.FromFile("splash.png");
            }
            catch
            {
                this.BackColor = Color.DarkBlue;
            }
        }
    }
}