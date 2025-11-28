using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    abstract class Mobile
    {
        public abstract void phone();

        public void charging()
        {
            Console.WriteLine("Phone is on Charging");
            phone();
        }
    }

    class Android : Mobile {

        public override void phone()
        {
            Console.WriteLine("Phone starts charge when you apply charger in board");
        }
    }
}
