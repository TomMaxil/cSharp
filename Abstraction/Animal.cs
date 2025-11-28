using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abstraction
{
    abstract class Animal
    {
        public void Sound()
        {
            Console.WriteLine("Animal Sound");
        }

        public abstract void eat();
    }

    class Monkey : Animal
    {
        public override void eat()
        {
            Console.WriteLine("Monkey's eat banana");
        }
    }

    class Elephant : Animal
    {
        public override void eat()
        {
            Console.WriteLine("Elephant's like Peanuts");
        }
    }
}
