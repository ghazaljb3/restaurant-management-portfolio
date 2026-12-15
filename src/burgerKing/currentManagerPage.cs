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
    public partial class currentManagerPage : Form
    {
        public currentManagerPage()
        {
            InitializeComponent();
            Text = "Restaurant capstone - Manager";
            Disposed += (sender, args) => pictureBox1.Image?.Dispose();
        }

        private void currentManagerPage_Load(object sender, EventArgs e)
        {
            UserControl c = new managerDetails();
            panel2.Controls.Add(c);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
          
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SessionSecurity.Clear();
            Form c = new LogInPageManager();
            c.Show();
            this.Close();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
           
        }

        private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form c = new ManagerNumbers();
            c.Show();
            this.Close();
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SessionSecurity.Clear();
            Form c = new LogInPageManager();
            c.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            while (panel2.Controls.Count > 0) panel2.Controls[0].Dispose();
            panelSlide.Location = new Point(15, 140);
            UserControl c = new managerDetails();
            panel2.Controls.Add(c);

        }

        private void button3_Click(object sender, EventArgs e)
        {


            while (panel2.Controls.Count > 0) panel2.Controls[0].Dispose();
            panelSlide.Location = new Point(15, 219);
            UserControl c = new allWorkers();
            panel2.Controls.Add(c);


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

            //panelSlide.Location = new Point(15, 294);
            //UserControl c = new alldeliverymen();
            //while (panel2.Controls.Count > 0) panel2.Controls[0].Dispose();

            //panel2.Controls.Add(c);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            panelSlide.Location = new Point(15, 346);
            UserControl c = new productsForManagers();
            while (panel2.Controls.Count > 0) panel2.Controls[0].Dispose();

            panel2.Controls.Add(c);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            panelSlide.Location = new Point(15, 283);
            UserControl c = new allDeliveryMen();
            while (panel2.Controls.Count > 0) panel2.Controls[0].Dispose();

            panel2.Controls.Add(c);
        }
    }
}
