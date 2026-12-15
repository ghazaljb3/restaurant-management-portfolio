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
    public partial class currentDeliveryManDetailsPage : UserControl
    {
        public currentDeliveryManDetailsPage()
        {
            InitializeComponent();
            textBoxPassword.UseSystemPasswordChar = true;
        }

        private void LoadDeliveryMan()
        {

            labelName.Text = "Name: " + Program.currentDeliveryMan.Name;
            labelBirthDAte.Text = "BirthDate: " + Program.currentDeliveryMan.BirthDate.ToString();
            labelHourlyPension.Text = "Hourly Pension: " + Program.currentDeliveryMan.HourlyPension.ToString();
            labelID.Text = "ID: " + Program.currentDeliveryMan.Id;
            labelPhoneNumber.Text = "Phone Number: " + Program.currentDeliveryMan.PhoneNumber;
            labelPassword.Text = "Password: hidden";




        }

        private void currentDeliveryManDetailsPage_Load(object sender, EventArgs e)
        {
            LoadDeliveryMan();
            textBoxName.Text = Program.currentDeliveryMan.Name;
            textBoxID.Text = Program.currentDeliveryMan.Id;
            textBoxID.ReadOnly = true;
            textBoxPhoneNumber.Text = Program.currentDeliveryMan.PhoneNumber.ToString();
            dateTimePicker1.Value = Program.currentDeliveryMan.BirthDate;
            textBoxPassword.Clear();
            textBoxHourlyPension.Text = Program.currentDeliveryMan.HourlyPension.ToString();
            textBoxHourlyPension.ReadOnly = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            deliveryMen newDeliveryMan = new deliveryMen(textBoxName.Text,
                                              textBoxID.Text,
                                              InputValidation.Number(textBoxPhoneNumber.Text),
                                              Program.currentDeliveryMan.HourlyPension,
                                              textBoxPassword.Text,
                                              dateTimePicker1.Value.Date);
            if (deliveryManDB.Update(Program.currentDeliveryMan, newDeliveryMan))
            {

                Program.currentDeliveryMan = newDeliveryMan;
                LoadDeliveryMan();
                textBoxPassword.Clear();


                MessageBox.Show("Updated successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Update failed, try again!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxPhoneNumber_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBoxHourlyPension_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
