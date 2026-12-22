using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AracKiralama
{
    public partial class MainForm : Form
    {
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        public MainForm()
        {
            InitializeComponent();
            panel2.MouseDown += panel2_MouseDown;
        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && WindowState != FormWindowState.Maximized)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnAraclar_Click(object sender, EventArgs e)
        {
            Ac(new AracForm());
            btnKiralama.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnRaporlar.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnAraclar.BackColor = System.Drawing.Color.FromArgb(90, 40, 217);
        }

        private void btnKiralama_Click(object sender, EventArgs e)
        {
            Ac(new KiralamaForm());
            btnAraclar.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnRaporlar.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnKiralama.BackColor = System.Drawing.Color.FromArgb(90, 40, 217);
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            Ac(new RaporForm());
            btnAraclar.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnKiralama.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            btnRaporlar.BackColor = System.Drawing.Color.FromArgb(90, 40, 217);
        }

        private void btnBuyut_Click(object sender, EventArgs e)
        {
            WindowState = WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnKucult_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void Ac(Form form)
        {
            while (panel1.Controls.Count > 0)
                ((Form)panel1.Controls[0]).Close();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panel1.Controls.Add(form);
            form.Show();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}