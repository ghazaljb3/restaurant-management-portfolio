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
    public partial class currentCustomerDetails : UserControl
    {
        public currentCustomerDetails()
        {
            InitializeComponent();
            textBoxPassword.UseSystemPasswordChar = true;
        }
        private void LoadCustomer()
        {
            labelName.Text = "Name: " + Program.currentCustomer.Name;
            labelID.Text = "ID: " + Program.currentCustomer.Id;
            labelPassword.Text = "Password: hidden";
            labelPhoneNumber.Text = "Phone Number: " + Program.currentCustomer.PhoneNumber;

        }
        private void currentCustomerDetails_Load(object sender, EventArgs e)
        {
            LoadCustomer();
            textBoxName.Text = Program.currentCustomer.Name;
            textBoxID.Text = Program.currentCustomer.Id;
            textBoxID.ReadOnly = true;
            textBoxPhoneNumber.Text = Program.currentCustomer.PhoneNumber.ToString();
            dateTimePicker12.Value = Program.currentCustomer.BirthDate;
            textBoxPassword.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            customer newCustomer = new customer(textBoxName.Text,
                                             textBoxID.Text,
                                             InputValidation.Number(textBoxPhoneNumber.Text),
                                             textBoxPassword.Text,
                                             dateTimePicker12.Value.Date);
            if (customerDB.Update(Program.currentCustomer, newCustomer))
            {
                Program.currentCustomer = newCustomer;
                LoadCustomer();
                textBoxPassword.Clear();

                MessageBox.Show("Updated successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Update failed, try again or call us!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void labelPhoneNumber_Click(object sender, EventArgs e)
        {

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
