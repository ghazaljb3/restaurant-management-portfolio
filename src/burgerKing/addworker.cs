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
    public partial class addworker : Form
    {
        allWorkers f;
        public addworker()
        {
            InitializeComponent();
            textBoxPassword.UseSystemPasswordChar = true;
        }

        public addworker(allWorkers f)
        {
            this.f = f;
            InitializeComponent();
            textBoxPassword.UseSystemPasswordChar = true;
        }


        private void buttonAdd_Click(object sender, EventArgs e)
        {

            //WorkerDB.Add(addingNewWorker)

            Worker addingNewWorker = new Worker(textBoxName.Text,
                                                textBoxID.Text,
                                                InputValidation.Number(textBoxPhoneNumber.Text),
                                                InputValidation.Number(textBoxHourlyPension.Text),
                                                textBoxPassword.Text,
                                                dateTimePicker1.Value.Date);

            if (WorkerDB.Add(addingNewWorker))
            {
                MessageBox.Show("The Worker Added Successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);

                f?.LoadWorkers();
                Close();

            }
            else
            {
                MessageBox.Show("Failed, try again!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBoxHourlyPension_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBoxHourlyPension_TextChanged(object sender, EventArgs e)
        {

        }

        private void addworker_Load(object sender, EventArgs e)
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
