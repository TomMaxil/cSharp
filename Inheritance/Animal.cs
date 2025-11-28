using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// mutli level inheritance

namespace Inheritance
{
    internal class Animal
    {

        public string name;
        public string sound;
    }

    class Mammals : Animal
    {

    }

    class Cat : Mammals
    {
        public void catDetails()
        {
            Console.WriteLine("Cat name is {0}," + "Sound is {1}",
                this.name,this.sound);
        }
    }
}
