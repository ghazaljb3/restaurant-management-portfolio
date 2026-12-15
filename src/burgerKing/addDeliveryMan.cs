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
    public partial class addDeliveryMan : Form
    {
        allDeliveryMen f;

        public addDeliveryMan()
        {
            InitializeComponent();
            textBoxPassword.UseSystemPasswordChar = true;
        }
        public addDeliveryMan(allDeliveryMen f)
        {
            this.f = f;
            InitializeComponent();
            textBoxPassword.UseSystemPasswordChar = true;
        }

  

        private void addDeliveryMan_Load(object sender, EventArgs e)
        {

        }

        private void buttonAdd_Click_1(object sender, EventArgs e)
        {
            deliveryMen addingNewDeliveryMan = new deliveryMen(textBoxName.Text,
                                               textBoxID.Text,
                                               InputValidation.Number(textBoxPhoneNumber.Text),
                                               InputValidation.Number(textBoxHourlyPension.Text),
                                               textBoxPassword.Text,
                                               dateTimePicker1.Value.Date);

            if (deliveryManDB.Add(addingNewDeliveryMan))
            {
                MessageBox.Show("The delivery man Added Successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);

        
                f?.LoadDeliveryMen();
                Close();

            }
            else
            {
                MessageBox.Show("Failed, try again!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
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
