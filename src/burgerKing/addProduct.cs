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
    public partial class addProduct : Form
    {
        productsForManagers b;
     
        public addProduct()
        {
            InitializeComponent();
        }

        public addProduct(productsForManagers b)
        {
            this.b = b;
            InitializeComponent();
        }




        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Pproduct addingNewProduct = new Pproduct(textBoxname.Text,
                                                                    textBoxid.Text,
                                                                    textBoxcalories.Text,
                                                                    InputValidation.Number(textBoxprice.Text));

            if (ProductDB.Add(addingNewProduct))
            {
                MessageBox.Show("The Product Added Successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        

                b?.LoadProduct();
                Close();
               
        

            }
            else
            {
                MessageBox.Show("Failed, try again!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBoxprice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void addProduct_Load(object sender, EventArgs e)
        {

        }

        private void textBoxcalories_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
