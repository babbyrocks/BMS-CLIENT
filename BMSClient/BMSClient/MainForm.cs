using System;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Windows.Forms;

namespace BMSClient
{
    public partial class MainForm : Form
    {
        private TextBox txtIP;
        private TextBox txtPort;
        private Button btnConnect;
        private Label lblStatus;

        private readonly string StoragePath = @"C:\IBS\bms\ebo";

        public MainForm()
        {
            InitializeUI();
            CreateStorageFolder();
        }

        private void InitializeUI()
        {
            this.Text = "BMS Client";
            this.Size = new Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;

            // IP Label + TextBox
            var lblIP = new Label { Text = "IP Address:", Location = new Point(50, 60), AutoSize = true };
            txtIP = new TextBox { Location = new Point(170, 60), Width = 200, Text = "127.0.0.1" };

            // Port Label + TextBox
            var lblPort = new Label { Text = "Port:", Location = new Point(50, 100), AutoSize = true };
            txtPort = new TextBox { Location = new Point(170, 100), Width = 200, Text = "8080" };

            // Connect Button
            btnConnect = new Button { Text = "Connect", Location = new Point(170, 160), Width = 120, Height = 40 };
            btnConnect.Click += BtnConnect_Click;

            // Status Label
            lblStatus = new Label { Text = "", Location = new Point(50, 220), AutoSize = true, ForeColor = Color.Green };

            this.Controls.Add(lblIP);
            this.Controls.Add(txtIP);
            this.Controls.Add(lblPort);
            this.Controls.Add(txtPort);
            this.Controls.Add(btnConnect);
            this.Controls.Add(lblStatus);
        }

        private void CreateStorageFolder()
        {
            try
            {
                if (!Directory.Exists(StoragePath))
                {
                    Directory.CreateDirectory(StoragePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot create folder: " + ex.Message);
            }
        }

        private async void BtnConnect_Click(object sender, EventArgs e)
        {
            string ip = txtIP.Text.Trim();
            if (!int.TryParse(txtPort.Text, out int port))
            {
                MessageBox.Show("Port must be a number!");
                return;
            }

            lblStatus.Text = "Connecting...";
            btnConnect.Enabled = false;

            try
            {
                using (var client = new TcpClient())
                {
                    await client.ConnectAsync(ip, port);
                    lblStatus.Text = $"✅ Connected to {ip}:{port}";

                    // Save log
                    string logFile = Path.Combine(StoragePath, "connection_log.txt");
                    File.AppendAllText(logFile, $"{DateTime.Now} - Connected to {ip}:{port}\n");
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌ Failed";
                MessageBox.Show("Connection Error: " + ex.Message);
            }

            btnConnect.Enabled = true;
        }
    }
}