using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace constructs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //if else
            bool request = true;
            string mode = "bad";

            if (request) {
               if(mode == "good")
                {
                    Console.WriteLine("Mode is Awesome");
                }
                else
                {
                    Console.WriteLine("Mode is Average");
                }
            }
            else
            {
                if (mode == "good")
                {
                    Console.WriteLine("Mode is more Awesome");
                }
                else
                {
                    Console.WriteLine("Mode is not good");
                }
            }

            //Switch Case
            Console.WriteLine("-----------------");

            var fav_food = "Biryani";

            switch (fav_food) {
                case "karahi":
                    Console.WriteLine("Karahi is my fav food");
                break;
                case "BBQ":
                    Console.WriteLine("BBQ is my fav food");
                    break;
                case "Pizza":
                    Console.WriteLine("Pizza is my fav food");
                    break;
                case "Biryani":
                    Console.WriteLine("Biryani is my fav food");
                    break;
                default:
                    Console.WriteLine("Everything is my fav");
                    break; 
            }

            //Loops
            Console.WriteLine("------------");

            //for(int a = 0; a <= 10; a++)
            //{
            //    Console.WriteLine(a);
            //}

            int table = 2;

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(table + "x" + i + "=" + table*i );
            }

            //While
            Console.WriteLine("------------");
            /*   int b = 1;
               while(b < 10)
               {
                   Console.WriteLine("Number :" + b);
                   b++;
               }*/

            //do While
            int c = 1;

            do
            {
                Console.WriteLine("Number : " + c);
                c++;
            } while (c < 10);

            //Odd Even Number
            Console.WriteLine("-----------");

            int totalcount = 10;

            for (int i = 1; i < totalcount; i++)
            {
                if (i%2==0)
                {
                    Console.WriteLine("Number {0} is Odd",i);
                }
                else
                {
                    Console.WriteLine("Number {0} is Even",i);
                }
            }







            Console.ReadKey();
        }
    }
}
