using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    internal class properties
    {
        public string _name;
        public int _age;
        private int _mobile = 1990-374225;
        private int _bankbalance;

        public string name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int age
        {
            get { return _age; }
            set {
                if (value > 0)
                {
                    _age = value;
                }
                else
                {
                    Console.WriteLine("Please Enter Valid Input");
                }
                
                }
        }

        public int mobile
        {
            get { return _mobile; }  //read only
        }

        public int bankbalance
        {
            set { _bankbalance = value; } //write only
        }
    }
}
