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

namespace Final_progect_KH.screens.salesbill
{
    public partial class salesbillsform2 : Form
    {
        public salesbillsform2()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            int invoiceNumber = int.Parse(textBox1.Text);
            DateTime date = dateTimePicker1.Value;
            string customerName = textBox2.Text;
            string productName = textBox3.Text;
            double price = double.Parse(textBox4.Text);
            int quantity = int.Parse(textBox5.Text);

            SalesInvoice invoice = new SalesInvoice(invoiceNumber, date, customerName, productName, price, quantity);
            DataStorage.SalesInvoices.Add(invoice);
            MessageBox.Show("تم حفظ الفاتورة بنجاح!");

        }

        private void Salesbillsform2_Load(object sender, EventArgs e)
        {

        }
    }
}
