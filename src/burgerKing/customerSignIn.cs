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
    public partial class customerSignIn : Form
    {
        public customerSignIn()
        {
            InitializeComponent();
            textBoxPassword.UseSystemPasswordChar = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
   
            customer newCustomer = new customer(textBoxName.Text,
                                             textBoxID.Text,
                                             InputValidation.Number(textBoxPhoneNumber.Text),
                                             textBoxPassword.Text,
                                             dateTimePicker12.Value.Date);

            if (customerDB.Add(newCustomer))
            {
                MessageBox.Show("You sign in Successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                new LogInPageCustomer().Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed, try again!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form c = new LogInPageCustomer();
            c.Show();
            this.Close();
        }
    }
}
