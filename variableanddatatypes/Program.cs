using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace variableanddatatypes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-------Data Types Explicit-------");

            string stdname = "Bilal";
            int age = 19;
            bool status = true;
            //double height = 5.6;
            float height = 5.6f;

            Console.Write("Data type of " + stdname);
            Console.WriteLine(" " + stdname.GetType());

            Console.Write("Data type of " + age);
            Console.WriteLine(" " + age.GetType());

            Console.Write("Data type of " + status);
            Console.WriteLine(" " +  status.GetType());

            Console.Write("Data type of " + height);
            Console.WriteLine(" " +  height.GetType());

            Console.WriteLine("-------Data Types Implicit Guess By Compilor-------");

            var uname = "Bilal";

            Console.Write("Data type of " + uname);
            Console.WriteLine(" " + uname.GetType());

            Console.WriteLine("-------Escape Sequence-------");

            Console.WriteLine("Bilal is a \"good\" Student");

            Console.WriteLine("-------Placeholder-------");

            Console.WriteLine("{0} is {1} years old ,\n Status is {2} and Height is {3}",stdname,age,status,height);

            Console.WriteLine("-------Convert Methods-------");

            Console.WriteLine("Enter Your Age");
            //var myage = int.Parse(Console.ReadLine());
            var myage = Convert.ToInt32(Console.ReadLine());
           
            Console.WriteLine(myage.GetType());


            Console.ReadKey();
        }
    }
}
