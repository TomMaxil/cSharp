using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace moreoperators
{
    internal class Program
    {
        static void Main(string[] args) 
        {
            //ConditionalOperators

            if (20 > 10 && 30 < 50) {
                Console.WriteLine("Both Conditions Are True");
            }
            else
            {
                Console.WriteLine("Both Conditions Are False");
            }

            Console.WriteLine("------Contitional Or------");

            if (5 > 10 || 40 < 50)
            {
                Console.WriteLine("Both Conditons Are True");
            }
            else
            {
                Console.WriteLine("Both Conditions Are False");
            }

            //Increment And Decrement Operators

            Console.WriteLine("-------------");

            int a = 5;
            //post inc
            Console.WriteLine("The Value of a is : {0}",a++);
            Console.WriteLine("The Value of a is : {0}", a); //6

            Console.WriteLine("-------------");

            //pre inc
            Console.WriteLine("The Value of a is : {0}", ++a); //7

            Console.WriteLine("-------------");

            int b = 3;
            //post dec
            Console.WriteLine("The Value of a is : {0}", b--);
            Console.WriteLine("The Value of a is : {0}", b); //-2

            Console.WriteLine("-------------");

            //pre dec
            Console.WriteLine("The Value of a is : {0}", --b); //-1

            //Compound Assingment Operator
            Console.WriteLine("-------------");

            int value = 5;
            value += 5;

            Console.WriteLine("The Result is : {0}",value);

            int value2 = 5;
            value2 -= 5;

            Console.WriteLine("The Result is -= : {0}",value2);

            int value3 = 5;
            value3 *= 5;

            Console.WriteLine("The Result is *= : {0}",value3);

            int value4 = 12;
            value4 /= 5;

            Console.WriteLine("The Result is /= {0}",value4);



            Console.ReadKey();
        }
    }
}
