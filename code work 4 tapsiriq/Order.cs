using System;
using System.Collections.Generic;
using System.Text;

namespace code_work_4_tapsiriq
{
    internal class Order
    {
        public Customer Customer;
        public Product Product;
        
        public int Quantity;
            public double TotalPrice { get { return Product.Price * Quantity; } }
        public Order (Customer customer, Product product, int quantity)
        {

             if (quantity<=0)
            { Console.WriteLine("Quantity>0");
                return;
            }
             if (quantity>product.Stock) {
                Console.WriteLine("Not enough stock");
                return;
        }
       
            Customer = customer;
            Product = product;
            Quantity = quantity;
            Product.Stock -= quantity;
          
        }
    }
}
