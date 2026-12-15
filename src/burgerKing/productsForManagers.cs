using System;
using System.Windows.Forms;

namespace burgerKing
{
    public partial class productsForManagers : UserControl
    {
        public productsForManagers() { InitializeComponent(); }
        public productsForManagers(int current) : this() { }
        public void LoadProduct()
        {
            dataGridView1.Rows.Clear();
            foreach (Pproduct product in ProductDB.AllProducts())
                dataGridView1.Rows.Add(product.Name, product.Id, product.Calories, product.Price);
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToDeleteRows = false;
            buttonDELETE.Enabled = dataGridView1.Rows.Count > 0;
        }
        private void productsForManagers_Load(object sender, EventArgs e) { LoadProduct(); }
        private void labelTitle_Click(object sender, EventArgs e) { }
        private void buttonAdd_Click_1(object sender, EventArgs e) { new addProduct(this).Show(); }
        private void buttonDELETE_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow) return;
            string id = Convert.ToString(dataGridView1.CurrentRow.Cells[1].Value);
            if (MessageBox.Show("Delete this product? Products used by existing orders cannot be deleted.", "Products", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (ProductDB.Delete(id)) LoadProduct();
        }
    }
}
