using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace burgerKing
{
    public class branches
    {
        private string idofbranch;
        private string idofadmin;
        private string nameofbranch;

        public branches(string idofbranch, string idofadmin, string nameofbranch)
        {
            this.idofbranch = idofbranch;
            this.idofadmin = idofadmin;
            this.nameofbranch = nameofbranch;
        }

        public string Idofbranch { get => idofbranch; set => idofbranch = value; }
        public string Idofadmin { get => idofadmin; set => idofadmin = value; }
        public string Nameofbranch { get => nameofbranch; set => nameofbranch = value; }
    }
}
