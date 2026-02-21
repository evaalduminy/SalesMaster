using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_progect_KH.clases
{
    class Supplier
    {
        private string imagePath;

        public Supplier(string name, string address, string phone, string company, string email, string imagePath)
        {
            Name = name;
            Address = address;
            Phone = phone;
            Company = company;
            Email = email;
            this.imagePath = imagePath;
        }

        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Company { get; set; }
        public string Email { get; set; }
        public Image SupplierImage { get; set; }

    }
}
