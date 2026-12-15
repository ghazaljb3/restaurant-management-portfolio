using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace burgerKing
{
    public partial class pprroodduuccttss : UserControl
    {
 

        
        private int current;
        private List<Pproduct> lst;
        public pprroodduuccttss()
        {
            InitializeComponent();
            Disposed += (sender, args) => pictureBox1.Image?.Dispose();
            current = 0;

        }
        int totalPricce = 0;
         void calproducts ()
        {
            int total = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
                if (!row.IsNewRow) total = checked(total + Convert.ToInt32(row.Cells[3].Value));
            totalPricce = total;
            labeltotalprice.Text = "Total Price: " + total + "₪";
            bool hasItems = dataGridView1.Rows.Count > 0;
            buttonOrder.Enabled = buttonClear.Enabled = buttonDELETE.Enabled = hasItems;
        }
        private void pprroodduuccttss_Load(object sender, EventArgs e)
        {
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Columns[0].FillWeight = 120;
            dataGridView1.Columns[1].FillWeight = 110;
            dataGridView1.Columns[2].FillWeight = 55;
            dataGridView1.Columns[3].FillWeight = 60;
            buttonClear.Enabled = false;
            

            buttonDELETE.Enabled = false;
            buttonOrder.Enabled = false;
            lst = ProductDB.AllProducts();
            LoadProduct();
            CheckButtons();
            calproducts();
        }
        private void LoadProduct()
        {
            current = Math.Max(0, Math.Min(current, lst.Count - 1));
            buttonBuy.Enabled = lst.Count > 0;
            if (lst.Count != 0)
            {
                Pproduct w = lst[current];
                labelproductname.Text =  w.Name;
                labelcalories.Text = "Calories: " + w.Calories;
                labelprice.Text = "Price: " + w.Price + "₪";

                Image previous = pictureBox1.Image;
                pictureBox1.Image = DemoArtwork.Product(w.Name);
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                previous?.Dispose();

                labelproductname.Visible = true;
                labelcalories.Visible = true;
                labelprice.Visible = true;


                buttonFirst.Enabled = true;
                buttonLast.Enabled = true;
                buttonNext.Enabled = true;
                buttonPrevious.Enabled = true;
            }
            else
            {

                labelproductname.Visible = false;
                labelcalories.Visible = false;
                labelprice.Visible = false;

                buttonFirst.Enabled = false;
                buttonLast.Enabled = false;
                buttonNext.Enabled = false;
                buttonPrevious.Enabled = false;
            }


        }
        private void CheckButtons()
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
            
        }
        private void buttonNext_Click(object sender, EventArgs e)
        {
            current++;
            LoadProduct();
            CheckButtons();

        }

        private void buttonFirst_Click(object sender, EventArgs e)
        {
            current = 0;
            LoadProduct();
            CheckButtons();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string currenId = lst[current].Id;
            ProductDB.Delete(currenId);
            lst = ProductDB.AllProducts();
            LoadProduct();
            CheckButtons();
        }


        private void button1_Click_1(object sender, EventArgs e)
        {


            if (lst.Count != 0)
            {
                Pproduct w = lst[current];
                buttonOrder.Enabled = true;
                buttonClear.Enabled = true;
                buttonDELETE.Enabled = true;

                dataGridView1.Rows.Add(w.Name, w.Id, w.Calories, w.Price);
                //totalprice += w.Price;

                //labeltotalprice.Text = "Total Price: " + totalprice.ToString() + "₪";
                calproducts();

                //dataGridView1.Rows.Add(w.Calories);
                //dataGridView1.Rows.Add(w.Price);



            }


        }


        private void buttonNext_Click_1(object sender, EventArgs e)
        {
            current++;
            LoadProduct();
            CheckButtons();
            buttonBuy.Enabled = true;
        }

        private void buttonLast_Click(object sender, EventArgs e)
        {
            current = lst.Count - 1;
            LoadProduct();
            CheckButtons();
            buttonBuy.Enabled = true;
        }

        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            current--;
            LoadProduct();
            CheckButtons();
            buttonBuy.Enabled = true;
        }

        private void buttonFirst_Click_1(object sender, EventArgs e)
        {
            current = 0;
            LoadProduct();
            CheckButtons();
            buttonBuy.Enabled = true;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

       

        private void buttonDELETE_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow) return;
            if (MessageBox.Show("Remove this cart item?", "Cart", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                calproducts();
            }
        }

        private void buttonOrder_Click_1(object sender, EventArgs e)
        {
            var ids = new List<string>();
            foreach (DataGridViewRow row in dataGridView1.Rows)
                if (!row.IsNewRow) ids.Add(Convert.ToString(row.Cells[1].Value));
            if (ids.Count == 0) return;
            var workers = WorkerDB.SelectAllWorkers();
            var delivery = deliveryManDB.SelectAllDeliveryMen();
            if (workers.Count == 0 || delivery.Count == 0)
            {
                MessageBox.Show("A worker and delivery staff member are needed before ordering.", "Orders");
                return;
            }
            calproducts();
            var random = new Random();
            var value = new order(0, workers[random.Next(workers.Count)].Id, Program.currentCustomer.Id,
                delivery[random.Next(delivery.Count)].Id, totalPricce);
            if (orderDB.Place(value, ids))
            {
                MessageBox.Show("Your order is coming for you! Thank you for buying from us. Have a nice day :)", "Order confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataGridView1.Rows.Clear();
                calproducts();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            calproducts();
        }
    }

    
    
}
