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
    public partial class allDeliveryMen : UserControl
    {
        private int current;
        private List<deliveryMen> lst;
        public allDeliveryMen()
        {
            InitializeComponent();
            current = 0;
        }

        public allDeliveryMen(int current)
        {
            InitializeComponent();
            this.current = current;
        }

        public void LoadDeliveryMen()
        {
            lst = deliveryManDB.SelectAllDeliveryMen();
            current = Math.Max(0, Math.Min(current, lst.Count - 1));
            CheckButtons();
            if (lst.Count != 0)
            {
                deliveryMen d = lst[current];

                labelID.Text = "ID: " + d.Id;
                labelName.Text = "Name: " + d.Name;
                labelBirthDate.Text = "Birth Date: " + d.BirthDate.ToString();
                labelHourlyPension.Text = "Hourly Pension: " + d.HourlyPension.ToString();
                labelPassword.Text = "Password: hidden";
                labelPhoneNumber.Text = "Phone Number: " + d.PhoneNumber.ToString();

                labelID.Visible = true;
                labelName.Visible = true;
                labelBirthDate.Visible = true;
                labelHourlyPension.Visible = true;
                labelPassword.Visible = true;
                labelPhoneNumber.Visible = true;
            }
            else
            {
                labelTitle.Text = "There is no delivery men";

                labelID.Visible = false;
                labelName.Visible = false;
                labelBirthDate.Visible = false;
                labelHourlyPension.Visible = false;
                labelPassword.Visible = false;
                labelPhoneNumber.Visible = false;
            }
        }
        public void CheckButtons()
        {
            if (current <= 0)
            {
                buttonPrevious.Enabled = false;
                buttonFirst.Enabled = false;
            }
            else
            {
                buttonPrevious.Enabled = true;
                buttonFirst.Enabled = true;
            }

            if (current >= lst.Count - 1)
            {
                buttonNext.Enabled = false;
                buttonLast.Enabled = false;
            }
            else
            {
                buttonNext.Enabled = true;
                buttonLast.Enabled = true;
            }
            if (lst.Count > 0)
                buttonDelete.Enabled = true;
            else
                buttonDelete.Enabled = false;
        }
  

     

  

  

  
        private void allDeliveryMen_Load(object sender, EventArgs e)
        {
            LoadDeliveryMen();
            CheckButtons();
        }

      

        private void buttonNext_Click_1(object sender, EventArgs e)
        {
            current++;
            LoadDeliveryMen();
            CheckButtons();
        }

        private void buttonLast_Click_1(object sender, EventArgs e)
        {
            current = lst.Count - 1;
            LoadDeliveryMen();
            CheckButtons();
        }

        private void buttonPrevious_Click_1(object sender, EventArgs e)
        {
            current--;
            LoadDeliveryMen();
            CheckButtons();
        }

        private void buttonFirst_Click_1(object sender, EventArgs e)
        {
            current = 0;
            LoadDeliveryMen();
            CheckButtons();
        }

        private void buttonAdd_Click_1(object sender, EventArgs e)
        {
          

            Form f = new addDeliveryMan(this);
            f.Show();
        }

        private void buttonDelete_Click_1(object sender, EventArgs e)
        {
            string currentID = lst[current].Id;
            if (!deliveryManDB.Delete(currentID)) return;
            lst = deliveryManDB.SelectAllDeliveryMen();
            current = Math.Max(0, Math.Min(current, lst.Count - 1));
            LoadDeliveryMen();
            CheckButtons();
            current = 0;
        }
    }
}
