using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace burgerKing
{
    public class deliveryMen
    {
        private string name;
        private string id;
        private int phoneNumber;
        private int hourlyPension;
        private string password;
        private DateTime birthDate;

        public deliveryMen(string name, string id, int phoneNumber, int hourlyPension, string password, DateTime birthDate)
        {
            this.name = name;
            this.id = id;
            this.phoneNumber = phoneNumber;
            this.hourlyPension = hourlyPension;
            this.password = password;
            this.birthDate = birthDate;
        }

        public string Name { get => name; set => name = value; }
        public string Id { get => id; set => id = value; }
        public int PhoneNumber { get => phoneNumber; set => phoneNumber = value; }
        public int HourlyPension { get => hourlyPension; set => hourlyPension = value; }
        public string Password { get => password; set => password = value; }
        public DateTime BirthDate { get => birthDate; set => birthDate = value; }
    }
}
