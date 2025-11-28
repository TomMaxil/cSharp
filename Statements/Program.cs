using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Statements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name = "Bilal";
            Console.WriteLine(name);

            var result = 20 + 50;
            Console.WriteLine(result);


            Console.WriteLine("-------Arthmetic Operators-------");

            int value1 = 20;
            int value2 = 10;

            Console.WriteLine("The Result of Addition is : "+ (value1 + value2));
            Console.WriteLine("The Result of Subtraction is : " + (value1 - value2));
            Console.WriteLine("The Result of Multiply is : " + (value1 * value2));
            Console.WriteLine("The Result of Division is : " + (value1 / value2));
            Console.WriteLine("The Result of Modules is : " + (value1 % value2));


            Console.WriteLine("-------Relational Operators-------");

            Console.WriteLine("The Result of == is :" + (value1 == value2));
            Console.WriteLine("The Result of == is :" + (value1 != value2));
            Console.WriteLine("The Result of > is :" + (value1 > value2));
            Console.WriteLine("The Result of < is :" + (value1 < value2));
            Console.WriteLine("The Result of >= is :" + (value1 >= value2));
            Console.WriteLine("The Result of <= is :" + (value1 <= value2));


            Console.WriteLine("-------Logical Operators-------");

            Console.WriteLine((value1 > value2) & (value1 == value2));
            Console.WriteLine((value1 > value2) & (value1 != value2));
            Console.WriteLine((value1 < value2) & (value1 == value2));
           
            
            Console.WriteLine("-------Logical OR Operators-------");

            Console.WriteLine((value1 > value2) | (value1 == value2));
            Console.WriteLine((value1 < value2) & (value1 == value2));
            Console.WriteLine((value1 > value2) & (value1 != value2));






            Console.ReadKey();
        }
    }
}
