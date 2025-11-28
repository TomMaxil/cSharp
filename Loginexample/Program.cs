using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loginexample
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string email = "bilal@gmail.com";
            int password = 1234;

            Console.WriteLine("Enter Your Email");
            string useremail = Console.ReadLine();
            Console.WriteLine("Useremail is : " + useremail);

            Console.WriteLine("Enter Your Password");
            int userpassword = int.Parse(Console.ReadLine());
            Console.WriteLine("Userpassword is : " + userpassword);

            if( email == useremail && password == userpassword)
            {
                Console.WriteLine("Login Sucessfully");
            }
            else { Console.WriteLine("Invalid Email and Password");
            }


            Console.ReadKey();
        }
    }
}
