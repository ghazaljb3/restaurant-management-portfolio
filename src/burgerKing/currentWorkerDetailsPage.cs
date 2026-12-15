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
    public partial class currentWorkerDetailsPage : UserControl
    {
        public currentWorkerDetailsPage()
        {
            InitializeComponent();
            textBoxPassword.UseSystemPasswordChar = true;
        }
        private void LoadWorker()
        {

            labelName.Text = "Name: " + Program.currentWorker.Name;
            labelBirthDAte.Text = "BirthDate: " + Program.currentWorker.BirthDate.ToString();
            labelHourlyPension.Text = "Hourly Pension: " + Program.currentWorker.HourlyPension.ToString();
            labelID.Text = "ID: " + Program.currentWorker.Id;
            labelPhoneNumber.Text = "Phone Number: " + Program.currentWorker.PhoneNumber;
            labelPassword.Text = "Password: hidden";




        }
        private void currentWorkerDetailsPage_Load(object sender, EventArgs e)
        {
            LoadWorker();
            textBoxName.Text = Program.currentWorker.Name;
            textBoxID.Text = Program.currentWorker.Id;
            textBoxID.ReadOnly = true;
            textBoxPhoneNumber.Text = Program.currentWorker.PhoneNumber.ToString();
            dateTimePicker1.Value = Program.currentWorker.BirthDate;
            textBoxPassword.Clear();
            textBoxHourlyPension.Text = Program.currentWorker.HourlyPension.ToString();
            textBoxHourlyPension.ReadOnly = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Worker newWorker = new Worker(textBoxName.Text,
                                              textBoxID.Text,
                                              InputValidation.Number(textBoxPhoneNumber.Text),
                                              Program.currentWorker.HourlyPension,
                                              textBoxPassword.Text,
                                              dateTimePicker1.Value.Date);
            if (WorkerDB.Update(Program.currentWorker, newWorker))
            {

                Program.currentWorker = newWorker;
                LoadWorker();
                textBoxPassword.Clear();


                MessageBox.Show("Updated successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Update failed, try again!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxHourlyPension_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void textBoxHourlyPension_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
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
