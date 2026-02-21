using Final_progect_KH.clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_progect_KH.screens.products
{
    public partial class product : Form
    {
        public product()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {

            string name = text2.Text;
            double price = double.Parse(text3.Text);
            int quantity = int.Parse(text4.Text);
            string imagePath = pictureBox1.ImageLocation;

            DataStorage.Products.Add(new Product(name, price, quantity, imagePath));
            MessageBox.Show("تمت إضافة المنتج بنجاح!");

        }
    }
}
