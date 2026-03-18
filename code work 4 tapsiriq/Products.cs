using System;
using System.Collections.Generic;
using System.Text;

namespace code_work_4_tapsiriq
{
    internal class Products
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
        public Products(string name, double price, int stock)
        {

            Name = name;
            Price = price;
            Stock = stock;
        }
    }
}
    

