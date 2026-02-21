using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Final_progect_KH.clases
{
    class DataStorage
    {
        public static List<User> Users = new List<User>
        {
            new User{Username="Hawa",Password="123",UserImage=null},
            new User{Username="Khawlah",Password="123",UserImage=null}
        };
        
        public static List<Customer> Customers = new List<Customer>();
        public static List<Product> Products = new List<Product>();
        public static List<Supplier> Suppliers = new List<Supplier>();
        public static List<PurchaseInvoice> PurchaseInvoices = new List<PurchaseInvoice>();
        public static List<SalesInvoice> SalesInvoices = new List<SalesInvoice>();

    }
}
 