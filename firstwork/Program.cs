using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace firstwork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string s_name = "Bilal";
            int s_age = 19;

            Console.WriteLine("Welcome to C#");
            Console.WriteLine(s_name);
            Console.WriteLine(s_age);
            Console.WriteLine("Student name is " + s_name);
            Console.WriteLine("Student age is " + s_age);

            Console.Write("Enter Your Name");
            string username = Console.ReadLine();
            Console.WriteLine("Username is :" + username);


            Console.ReadKey();
        }
    }
}
