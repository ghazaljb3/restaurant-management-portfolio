using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace burgerKing
{
    public class median
    {
        private string idOfProduct;
        private int idOfOrder;

        public median(string idOfProduct, int idOfOrder)
        {
            this.idOfProduct = idOfProduct;
            this.idOfOrder = idOfOrder;
        }

        public string IdOfProduct { get => idOfProduct; set => idOfProduct = value; }
        public int IdOfOrder { get => idOfOrder; set => idOfOrder = value; }
    }
}
