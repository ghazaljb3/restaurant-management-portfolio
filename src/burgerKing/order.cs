using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace burgerKing
{
    public class order
    {
        private int id;
        private string idOfWorker;
        private string idOfCustomer;
        private string idOfDeliveryMan;
        private int price;

        public order(int id, string idOfWorker, string idOfCustomer, string idOfDeliveryMan, int price)
        {
            this.id = id;
            this.idOfWorker = idOfWorker;
            this.idOfCustomer = idOfCustomer;
            this.idOfDeliveryMan = idOfDeliveryMan;
            this.price = price;
        }

        public int Id { get => id; set => id = value; }
        public string IdOfWorker { get => idOfWorker; set => idOfWorker = value; }
        public string IdOfCustomer { get => idOfCustomer; set => idOfCustomer = value; }
        public string IdOfDeliveryMan { get => idOfDeliveryMan; set => idOfDeliveryMan = value; }
        public int Price { get => price; set => price = value; }
    }
}
