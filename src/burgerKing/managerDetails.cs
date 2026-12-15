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
    public partial class managerDetails : UserControl
    {
        public managerDetails()
        {
            InitializeComponent();
            textBoxPassword.UseSystemPasswordChar = true;
        }
        private void LoadManager()
        {

            labelName.Text = "Name: " + Program.currentManager.Name;
            labelBirthDAte.Text = "BirthDate: " + Program.currentManager.BirthDate.ToString();
            labelHourlyPension.Text = "Hourly Pension: " + Program.currentManager.HourlyPension.ToString();
            labelID.Text = "ID: " + Program.currentManager.Id;
            labelPhoneNumber.Text = "Phone Number: " + Program.currentManager.PhoneNumber;
            labelPassword.Text = "Password: hidden";



        }




  

        private void managerDetails_Load(object sender, EventArgs e)
        {
            LoadManager();
            textBoxName.Text = Program.currentManager.Name;
            textBoxID.Text = Program.currentManager.Id;
            textBoxID.ReadOnly = true;
            textBoxPhoneNumber.Text = Program.currentManager.PhoneNumber.ToString();
            dateTimePicker1.Value = Program.currentManager.BirthDate;
            textBoxPassword.Clear();
            textBoxHourlyPension.Text = Program.currentManager.HourlyPension.ToString();
        }

        private void textBoxHourlyPension_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

        }

       

        private void button1_Click_1(object sender, EventArgs e)
        {

            Manager newManager = new Manager(textBoxName.Text,
                                              textBoxID.Text,
                                              InputValidation.Number(textBoxPhoneNumber.Text),
                                              InputValidation.Number(textBoxHourlyPension.Text),
                                              textBoxPassword.Text,
                                              dateTimePicker1.Value.Date);
            if (ManagerDB.Update(Program.currentManager, newManager))
            {

                Program.currentManager = newManager;
                LoadManager();
                textBoxPassword.Clear();


                MessageBox.Show("Updated successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Update failed, try again!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxHourlyPension_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBoxPhoneNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
