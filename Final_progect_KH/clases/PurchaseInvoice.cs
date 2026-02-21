using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_progect_KH.clases
{
    // كلاس فاتورة المشتريات
    class PurchaseInvoice
    {
        public int InvoiceNumber { get; set; }
        public DateTime Date { get; set; }
        public Supplier Supplier { get; set; }
        public Product Product { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total => Price * Quantity;

    }
}
