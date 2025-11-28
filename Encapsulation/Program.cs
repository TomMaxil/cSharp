using Microsoft.VisualBasic;

namespace Encapsulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student myst = new Student();
            //myst.name = "Bilal";
            //myst.age = -19;

            //Console.WriteLine(myst.age);

            //myst.setDetails("Hamza", -20);

            properties myprop = new properties();
            myprop.name = "Huzaifa";
            myprop.age = 22;

            Console.WriteLine(myprop.mobile);

            Console.WriteLine("------------");

            myprop.bankbalance = 25000;
            Console.WriteLine(/*myprop.bankbalance*/); //yai kaam nhin ho sakta
            
        }
    }

    class Student
    {
        private string name;  //Feilds
        private int age;

        public void setDetails(string stdname,int stdage) {

           if (stdage > 0)
            {
                name = stdname;
                age = stdage;

                getDetails();
            }
            else
            {
                Console.WriteLine("Please Enter Valid Input");
            }
        }

        private void getDetails() {

            Console.WriteLine("Student name is {0} & age is {1}",this.name,this.age);
        }
    }
}
