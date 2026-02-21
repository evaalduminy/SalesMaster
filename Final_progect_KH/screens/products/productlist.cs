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
    public partial class productlist : Form
    {
        public productlist()
        {
            InitializeComponent();
        }

        private void Label12_Click(object sender, EventArgs e)
        {

        }

        private void GroupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {

        }

        private void Button2_Click(object sender, EventArgs e)
        {
            string searchName = textBox2.Text;
            var product = DataStorage.Products.FirstOrDefault(p => p.Name == searchName);

            if (product != null)
            {
                textBox2.Text = product.Name;
            }
            else
            {
                MessageBox.Show("المنتج غير موجود!");
            }

        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Button3_Click(object sender, EventArgs e)
        {

        }

        private void Label10_Click(object sender, EventArgs e)
        {

        }

        private void Label9_Click(object sender, EventArgs e)
        {

        }

        private void Label8_Click(object sender, EventArgs e)
        {

        }

        private void TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label7_Click(object sender, EventArgs e)
        {

        }

        private void TextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void TextBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label5_Click(object sender, EventArgs e)
        {

        }

        private void Label6_Click(object sender, EventArgs e)
        {

        }

        private void Button4_Click(object sender, EventArgs e)
        {

            Product newProduct = new Product();
            newProduct.Name = text2.Text;
            newProduct.Price = decimal.Parse(textBox5.Text);
            newProduct.Quantity = int.Parse(textBox4.Text);
            newProduct.ProductImage = pictureBox1.Image;

            DataStorage.Products.Add(newProduct);
            MessageBox.Show("تم حفظ المنتج!");
            //LoadProducts();

        }

        private void PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Label4_Click(object sender, EventArgs e)
        {

        }

        private void Textpass_TextChanged(object sender, EventArgs e)
        {

        }

        private void Textuser_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label3_Click(object sender, EventArgs e)
        {

        }

        private void Label11_Click(object sender, EventArgs e)
        {

        }

        private void Button5_Click(object sender, EventArgs e)
        {

            string name = text2.Text;
            var product = DataStorage.Products.FirstOrDefault(p => p.Name == name);

            if (product != null)
            {
                DataStorage.Products.Remove(product);
                MessageBox.Show("تم حذف المنتج بنجاح!");
            }
            else
            {
                MessageBox.Show("المنتج غير موجود!");
            }

        }

        private void Productlist_Load(object sender, EventArgs e)
        {

        }
    }
}
