using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace burgerKing
{
    public partial class olderOrders : UserControl
    {
        private int current;
        private List<order> lst = new List<order>();
        public olderOrders() { InitializeComponent(); }

        public void LoadOlderOrders()
        {
            if (Program.currentCustomer == null) throw new InvalidOperationException("Log in as a customer to view your orders.");
            lst = orderDB.ForCustomer(Program.currentCustomer.Id);
            current = Math.Max(0, Math.Min(current, lst.Count - 1));
            bool hasOrders = lst.Count > 0;
            labelTitle.Text = hasOrders ? "Older orders" : "There are no older orders";
            labelPrice.Visible = labelIDofdeliveryman.Visible = labelidofworker.Visible = labelidoforder.Visible = hasOrders;
            if (hasOrders)
            {
                order value = lst[current];
                labelIDofdeliveryman.Text = "ID of delivery man: " + value.IdOfDeliveryMan;
                labelidoforder.Text = "ID of order: " + value.Id;
                labelidofworker.Text = "ID of worker: " + value.IdOfWorker;
                labelPrice.Text = "Price: " + value.Price + "₪";
            }
            CheckButtons();
        }
        public void CheckButtons()
        {
            buttonPrevious.Enabled = buttonFirst.Enabled = current > 0;
            buttonNext.Enabled = buttonLast.Enabled = current < lst.Count - 1;
            buttonDelete.Enabled = lst.Count > 0;
        }
        private void olderOrders_Load(object sender, EventArgs e) { LoadOlderOrders(); }
        private void buttonNext_Click(object sender, EventArgs e) { current++; LoadOlderOrders(); }
        private void buttonPrevious_Click(object sender, EventArgs e) { current--; LoadOlderOrders(); }
        private void buttonFirst_Click(object sender, EventArgs e) { current = 0; LoadOlderOrders(); }
        private void buttonLast_Click(object sender, EventArgs e) { current = lst.Count - 1; LoadOlderOrders(); }
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (lst.Count == 0) return;
            if (MessageBox.Show("Delete this demonstration order?", "Orders", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (orderDB.Delete(lst[current].Id.ToString())) LoadOlderOrders();
        }
    }
}
