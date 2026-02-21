using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_progect_KH.clases
{
    class Product
    {
        private double price;
        private string imagePath;

        public Product()
        {
        }

        public Product(string name, double price, int quantity, string imagePath)
        {
            Name = name;
            this.price = price;
            Quantity = quantity;
            this.imagePath = imagePath;
        }

        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public Image ProductImage { get; set; }

    }
}
