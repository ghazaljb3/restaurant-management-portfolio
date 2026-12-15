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
    public partial class currentWorkerPage : Form
    {
        public currentWorkerPage()
        {
            InitializeComponent();
            Text = "Restaurant capstone - Worker";
            Disposed += (sender, args) => pictureBox1.Image?.Dispose();
    



        }

        private void currentWorkerPage_Load(object sender, EventArgs e)
        {
            UserControl c = new currentWorkerDetailsPage();
            panel2.Controls.Add(c);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SessionSecurity.Clear();
            Form c = new LogInPageWorker();
            c.Show();
            this.Close();
        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form c = new ManagerNumbers();
            c.Show();
            this.Close();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SessionSecurity.Clear();
            Form c = new LogInPageWorker();
            c.Show();
            this.Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            while (panel2.Controls.Count > 0) panel2.Controls[0].Dispose();
            UserControl c = new currentWorkerDetailsPage();
            panel2.Controls.Add(c);
            

    


       
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
        

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
