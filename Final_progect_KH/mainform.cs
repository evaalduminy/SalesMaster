using Final_progect_KH.screens.customer;
using Final_progect_KH.screens.products;
using Final_progect_KH.screens.salesbill;
using Final_progect_KH.screens.suppliers;
using Final_progect_KH.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Final_progect_KH
{
    public partial class mainform : Form
    {
        public mainform()
        {
            InitializeComponent();
        }

        private void جديدToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Button4_Click(object sender, EventArgs e)
        {
            productlist productsForm = new productlist();
            productsForm.Show();
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            customermangement customerform = new customermangement();
            customerform.Show();
        }

        private void Button5_Click(object sender, EventArgs e)
        {
            suppliers suppliersform = new suppliers();
            suppliersform.Show();
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            salesbillsform2 salesbillsform2form = new salesbillsform2();
            salesbillsform2form.Show();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            salesbillsform1 salesbillsform1form = new salesbillsform1();
            salesbillsform1form.Show();
        }

        private void إضافةمستخدمجديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            newuser newuser = new newuser();
            newuser.Show();
        }

        private void إضافهمنتججديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            product newproduct = new product();
            newproduct.Show();
        }

        private void قائمةالمنتجاتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            productlist productsForm = new productlist();
            productsForm.Show();
        }

        private void فاتورةالمشترياتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            salesbillsform2 salesbillsform2form = new salesbillsform2();
            salesbillsform2form.Show();
        }

        private void فاتورةالمبيعاتللعملاءToolStripMenuItem_Click(object sender, EventArgs e)
        {
            salesbillsform1 salesbillsform1form = new salesbillsform1();
            salesbillsform1form.Show();
        }

        private void العملاءToolStripMenuItem_Click(object sender, EventArgs e)
        {
            customermangement customerform = new customermangement();
            customerform.Show();
        }

        private void الموردينToolStripMenuItem_Click(object sender, EventArgs e)
        {
            suppliers suppliersform = new suppliers();
            suppliersform.Show();
        }
    }
}
