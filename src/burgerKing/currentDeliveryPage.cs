using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace burgerKing
{
    public partial class currentDeliveryPage : Form
    {
        public currentDeliveryPage()
        {
            InitializeComponent();
            Text = "Restaurant capstone - Delivery";
            Disposed += (sender, args) => pictureBox1.Image?.Dispose();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            while (panel2.Controls.Count > 0) panel2.Controls[0].Dispose();
            UserControl c = new currentDeliveryManDetailsPage();
            panel2.Controls.Add(c);

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SessionSecurity.Clear();
            Form c = new LogInPageDeliveryMancs();
            c.Show();
            this.Close();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void currentDeliveryPage_Load(object sender, EventArgs e)
        {
            UserControl c = new currentDeliveryManDetailsPage();
            panel2.Controls.Add(c);
        }
    }
}
