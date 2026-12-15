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
    public partial class allWorkers : UserControl
    {
        private int current;
        private List<Worker> lst;
        public allWorkers()
        {
            InitializeComponent();
            current = 0;
        }

        public allWorkers(int current)
        {
            InitializeComponent();
            this.current = current;
        }

        

     

        public void LoadWorkers()
        {
            lst = WorkerDB.SelectAllWorkers();
            current = Math.Max(0, Math.Min(current, lst.Count - 1));
            CheckButtons();
            if (lst.Count != 0)
            {
                Worker w = lst[current];

                labelID.Text = "ID: " + w.Id;
                labelName.Text = "Name: " + w.Name;
                labelBirthDate.Text = "Birth Date: " + w.BirthDate.ToString();
                labelHourlyPension.Text = "Hourly Pension: " + w.HourlyPension.ToString();
                labelPassword.Text = "Password: hidden";
                labelPhoneNumber.Text = "Phone Number: " + w.PhoneNumber.ToString();

                labelID.Visible = true;
                labelName.Visible = true;
                labelBirthDate.Visible = true;
                labelHourlyPension.Visible = true;
                labelPassword.Visible = true;
                labelPhoneNumber.Visible = true;
            }
            else
            {
                labelTitle.Text = "There is no workers";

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

        private void buttonNext_Click(object sender, EventArgs e)
        {
            current++;
            LoadWorkers();
            CheckButtons();
        }

        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            current--;
            LoadWorkers();
            CheckButtons();
        }

        private void buttonFirst_Click(object sender, EventArgs e)
        {
            current = 0;
            LoadWorkers();
            CheckButtons();
        }

        private void buttonLast_Click(object sender, EventArgs e)
        {
            current = lst.Count - 1;
            LoadWorkers();
            CheckButtons();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            string currentID = lst[current].Id;
            if (!WorkerDB.Delete(currentID)) return;
            lst = WorkerDB.SelectAllWorkers();
            current = Math.Max(0, Math.Min(current, lst.Count - 1));
            LoadWorkers();
            CheckButtons();
            current = 0;
        }

        private void allWorkers_Load_1(object sender, EventArgs e)
        {
            
            LoadWorkers();
            CheckButtons();
            
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Form c = new addworker(this);
            c.Show();

            

        }

        private void labelPhoneNumber_Click(object sender, EventArgs e)
        {

        }
    }
}
