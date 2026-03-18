using System;
using System.Collections.Generic;
using System.Text;

namespace code_work_4_tapsiriq
{
    internal class Phone:Products
    {
     public string Brand {  get; set; }
        public Phone(string name, double price,int stock,string brand): base(name,price,stock)
        { Brand = brand; }
       

    }
}
