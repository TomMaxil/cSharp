using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
   interface IHuman
    {
        void talk();
    }

    interface IRobot
    {
        void robo();
    }

    class Human : IHuman , IRobot
    {

        public void talk() {

            Console.WriteLine("Human is talking");
        }

        public void robo()
        {
            Console.WriteLine("Human Make Robots in Future");
        }
    }
}
