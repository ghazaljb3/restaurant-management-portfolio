using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace burgerKing
{
    public class customer
    {
        private string name;
        private string id;
        private int phoneNumber;
        private string password;
        private DateTime birthDate;

        public customer(string name, string id, int phoneNumber, string password, DateTime birthDate)
        {
            this.name = name;
            this.id = id;
            this.phoneNumber = phoneNumber;
            this.password = password;
            this.birthDate = birthDate;
        }

        public string Name { get => name; set => name = value; }
        public string Id { get => id; set => id = value; }
        public int PhoneNumber { get => phoneNumber; set => phoneNumber = value; }
        public string Password { get => password; set => password = value; }
        public DateTime BirthDate { get => birthDate; set => birthDate = value; }
    }
}
