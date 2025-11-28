using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace objectandclasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Students std1 = new Students();  //object 1
            std1.id = 1;
            std1.name = "Bilal";

            std1.studentsDetails();

            Students std2 = new Students();  //object 2
            std2.id = 2;
            std2.name = "Ahmad";

           std2.studentsDetails();

            // class 2 objects

            //Vehicle company1 = new Vehicle(); call Simple Constructor
            //company1.setDetails("Honda", "Civic");

            //company1.getDetails();

            //Vehicle company2 = new Vehicle();
            //company2.setDetails("Toyota", "Yaris");

            //company2.getDetails();

            Vehicle company1 = new Vehicle("Toyota","Grande");
            Console.WriteLine(company1);

            Console.ReadKey();

        }
    }

    class Students
    {
        public int id; //property 1
        public string name; //property 2

        public void studentsDetails() //method without parameter
        {
            Console.WriteLine("Student id is {0} and name is {1}", this.id, this.name);
        }
    }

    class Vehicle
    {
        public string company;
        public string model;

        //public void setDetails(string companyname,string modelname) //method with parameter
        //{
        //    this.company = companyname;
        //    this.model = modelname;
        //}

        //public void getDetails()
        //{
        //    Console.WriteLine("{0} is very fast because company is {1}", this.model, this.company);
        //}

        public Vehicle() //special method called simple Constructor
        {
            Console.WriteLine("Main Automatically Chalta Houn");
        }

        public Vehicle(string companyname, string modelname) // Constructor With Parameter
        {
            this.company = companyname;
            this.model = modelname;

            Console.WriteLine("{0} is very fast because company is {1}", this.model, this.company);
        }
    }
}
