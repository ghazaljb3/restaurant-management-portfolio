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
    public partial class LogInPageManager : Form
    {
        public LogInPageManager()
        {
            InitializeComponent();
            Text = "Restaurant capstone - Manager login";
            SessionSecurity.Clear();
            textBox1.UseSystemPasswordChar = true;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                textBox1.UseSystemPasswordChar = false;
            }
            else
            {
                textBox1.UseSystemPasswordChar = true;

            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            Form c = new ManagerNumbers();
            c.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form c = new MainPagee();
            c.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string id = textBox2.Text.Trim();
            string password = textBox1.Text;
            if (id.Length == 0 || id.Length > 32 || password.Length == 0 || password.Length > 128)
            {
                MessageBox.Show("The ID or password is incorrect.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Manager account = ManagerDB.Select(id);
            if (account == null || !PasswordSecurity.Verify(password, account.Password))
            {
                MessageBox.Show("The ID or password is incorrect.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            SessionSecurity.Clear();
            Program.currentManager = account;
            textBox1.Clear();
            new currentManagerPage().Show();
            Close();
        }

        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBoxID_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LogInPageManager_Load(object sender, EventArgs e)
        {

        }

        private void textBoxPassword_TextChanged_1(object sender, EventArgs e)
        {
          
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                textBox1.UseSystemPasswordChar = false;
            }
            else
            {
                textBox1.UseSystemPasswordChar = true;

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string id = textBox2.Text.Trim();
            string password = textBox1.Text;
            if (id.Length == 0 || id.Length > 32 || password.Length == 0 || password.Length > 128)
            {
                MessageBox.Show("The ID or password is incorrect.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Manager account = ManagerDB.Select(id);
            if (account == null || !PasswordSecurity.Verify(password, account.Password))
            {
                MessageBox.Show("The ID or password is incorrect.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            SessionSecurity.Clear();
            Program.currentManager = account;
            textBox1.Clear();
            new currentManagerPage().Show();
            Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form c = new MainPagee();
            c.Show();
            this.Close();
        }
    }
}
