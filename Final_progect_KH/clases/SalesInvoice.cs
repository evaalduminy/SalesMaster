using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_progect_KH.clases
{
    // كلاس فاتورة المبيعات
    class SalesInvoice
    {
        private string customerName;
        private string productName;
        private double price;

        public SalesInvoice(int invoiceNumber, DateTime date, string customerName, string productName, double price, int quantity)
        {
            InvoiceNumber = invoiceNumber;
            Date = date;
            this.customerName = customerName;
            this.productName = productName;
            this.price = price;
            Quantity = quantity;
        }

        public int InvoiceNumber { get; set; }
        public DateTime Date { get; set; }
        public Customer Customer { get; set; }
        public Product Product { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total => Price * Quantity;

    }
}
