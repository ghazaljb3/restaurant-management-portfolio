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
    public partial class currentCustomerPage : Form
    {
        public currentCustomerPage()
        {
            InitializeComponent();
            Text = "Restaurant capstone - Customer";
            Disposed += (sender, args) => pictureBox1.Image?.Dispose();
        }

        private void bunifuAppBar1_IconClick(object sender, EventArgs e)
        {

        }

        private void navigtionMenu1_OnItemSelected(object sender, string path, EventArgs e)
        {
          
        }

        private void currentCustomerPage_Load(object sender, EventArgs e)
        {
            UserControl c = new pprroodduuccttss();
            panel7.Controls.Add(c);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            while (panel7.Controls.Count > 0) panel7.Controls[0].Dispose();
            panelSlide.Location = new Point(15, 140);

            UserControl c = new pprroodduuccttss();
            panel7.Controls.Add(c);


    
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
 


        }



        private void button1_Click(object sender, EventArgs e)
        {
    
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }



        private void button2_Click(object sender, EventArgs e)
        {
            while (panel7.Controls.Count > 0) panel7.Controls[0].Dispose();
            panelSlide.Location = new Point(15, 219);
            UserControl c = new currentCustomerDetails();
            panel7.Controls.Add(c);

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form c = new ManagerNumbers();
            c.Show();
            this.Close();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SessionSecurity.Clear();
            Form c = new LogInPageCustomer();
            c.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            while (panel7.Controls.Count > 0) panel7.Controls[0].Dispose();
            panelSlide.Location = new Point(15, 291);
            UserControl c = new olderOrders();
            panel7.Controls.Add(c);

        }
    }
}
