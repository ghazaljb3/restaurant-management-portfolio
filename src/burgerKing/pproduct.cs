using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace burgerKing
{
    public class Pproduct
    {
        private string name;
        private string id;
        private string calories;
        private int price;

        public Pproduct(string name, string id, string calories, int price)
        {
            this.name = name;
            this.id = id;
            this.calories = calories;
            this.price = price;
        }

        public string Name { get => name; set => name = value; }
        public string Id { get => id; set => id = value; }
        public string Calories { get => calories; set => calories = value; }
        public int Price { get => price; set => price = value; }
    }
}
