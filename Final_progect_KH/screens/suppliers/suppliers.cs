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

namespace Final_progect_KH.screens.suppliers
{
    public partial class suppliers : Form
    {
        public suppliers()
        {
            InitializeComponent();
        }

        private void Button6_Click(object sender, EventArgs e)
        {
            string name = text1.Text;
            string address = textBox4.Text;
            string phone = text2.Text;
            string company = textBox6.Text;
            string email = textBox7.Text;
            string imagePath = pictureBox1.ImageLocation;

            // إنشاء كائن مورد وإضافته إلى القائمة
            Supplier supplier = new Supplier(name, address, phone, company, email, imagePath);
            DataStorage.Suppliers.Add(supplier);

            MessageBox.Show("تمت إضافة المورد بنجاح!");

        }

        private void Button2_Click(object sender, EventArgs e)
        {
            string searchName = textBox2.Text;
            var supplier = DataStorage.Suppliers.FirstOrDefault(s => s.Name == searchName);

            if (supplier != null)
            {
                textBox2.Text = supplier.Name;
               
            }
            else
            {
                MessageBox.Show("المورد غير موجود!");
            }

        }

        private void Button5_Click(object sender, EventArgs e)
        {

        }

        private void Button4_Click(object sender, EventArgs e)
        {
            string name = text1.Text;
            var supplier = DataStorage.Suppliers.FirstOrDefault(s => s.Name == name);

            if (supplier != null)
            {
                DataStorage.Suppliers.Remove(supplier);
                MessageBox.Show("تم حذف المورد بنجاح!");
            }
            else
            {
                MessageBox.Show("المورد غير موجود!");
            }

        }
    }
}
