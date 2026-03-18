using System;
using System.Collections.Generic;
using System.Text;

namespace code_work_4_tapsiriq
{
    class Customer:User
    {
        private double balance;
            public double Balance 
        {
            get => balance;
            set
            {
                if (value < 0)
                    Console.WriteLine("balance menfi ola bilmez");
                else
                    balance = value;
            }

        }
         
    }
}
