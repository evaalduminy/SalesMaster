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

namespace Final_progect_KH.screens.customer
{
    public partial class customermangement : Form
    {
        public customermangement()
        {
            InitializeComponent();
        }

        private void TextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label13_Click(object sender, EventArgs e)
        {

        }

        private void Label7_Click(object sender, EventArgs e)
        {

        }

        private void Label5_Click(object sender, EventArgs e)
        {

        }

        private void TextBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void TextBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void Label9_Click(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {
            //string searchTerm = textBox1.Text.ToLower();
            //var results = DataStorage.Customers
            //    .Where(c => c.Name.ToLower().Contains(searchTerm))
            //    .ToList();
            //dataGridView1.DataSource = results;

        }

        private void Button2_Click(object sender, EventArgs e)
        {

            string searchName = textBox2.Text;
            var customer = DataStorage.Customers.FirstOrDefault(c => c.Name == searchName);

            if (customer != null)
            {
                textBox2.Text = customer.Name;
            }
            else
            {
                MessageBox.Show("العميل غير موجود!");
            }


        }

        private void Button6_Click(object sender, EventArgs e)
        {
            string name = text1.Text;
            string address = textBox4.Text;
            string phone = text2.Text;
            string company = textBox6.Text;
            string email = textBox7.Text;
            string imagePath = pictureBox1.ImageLocation;

            DataStorage.Customers.Add(new Customer(name, address, phone, company, email, imagePath));
            MessageBox.Show("تم حفظ العميل بنجاح!");

        }

        private void Button4_Click(object sender, EventArgs e)
        {
            {
                string name = text1.Text;
                var customer = DataStorage.Customers.FirstOrDefault(c => c.Name == name);

                if (customer != null)
                {
                    DataStorage.Customers.Remove(customer);
                    MessageBox.Show("تم حذف العميل بنجاح!");
                }
                else
                {
                    MessageBox.Show("العميل غير موجود!");
                }

            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {

        }
    }
}
