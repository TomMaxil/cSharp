using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace datetime
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var today = DateTime.Now;

            Console.WriteLine(today);
            Console.WriteLine("Month and Date is : {0:m}",today);
            Console.WriteLine("Time is : {0:t}",today);
            Console.WriteLine("Time is : {0:T}", today);
            Console.WriteLine("Month and Year is : {0:y}",today);
            Console.WriteLine("Current Day is : {0:dddd}", today);

            Console.ReadLine();
        }
    }
}
