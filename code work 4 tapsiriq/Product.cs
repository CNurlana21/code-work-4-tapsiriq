using System;
using System.Collections.Generic;
using System.Text;

namespace code_work_4_tapsiriq
{
    internal class Product
    { public string Name { get; set; }
        private double price;
        private int stock;
        public double Price 
            
        {
            get { return price; }
            set
            {
                if (value > 0)
                    price = value;
            }
        }
         public int Stock
        { get { return stock; }
            set { if (value > 0) stock = value; }

        }
    }

}
