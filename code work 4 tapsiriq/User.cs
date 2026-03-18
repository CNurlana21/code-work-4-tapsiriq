using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace code_work_4_tapsiriq
{
    internal class User
    { public string Name {  get; set; }
            

        public string Email {  get; set; }
        private string email 

       {
            get { return email; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    Console.WriteLine("Email cannot be empty");
                else
                {
                    email = value;
                }
            }
        }
    }
}
