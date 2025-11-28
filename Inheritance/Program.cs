namespace Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Toyota toyota = new Toyota();
            toyota.vModel = "Mark X";
            toyota.vYear = "2025";
            toyota.durability = "9 Star";

            toyota.printdetails();

            Console.WriteLine("------------");

            Audi audi = new Audi();
            audi.vModel = "A4";
            audi.vYear = "2022";
            audi.luxury = "10 out of 10";

            audi.audiDetails();

            Console.WriteLine("-------------");

            Cat mycat = new Cat();
            mycat.name = "kiki";
            mycat.sound = "Meon Meon";

            mycat.catDetails();
        }
    }

    class Vehicle
    {
        public string vModel;
        public string vYear;

    }

    class Toyota : Vehicle {

        public string durability;
    
        public void printdetails()
        {
            Console.WriteLine("Toyota {0}, year {1} get {2} ratings.",
                this.vModel,this.vYear,this.durability);
        }
    }

    class Audi : Vehicle {

        public string luxury;

        public void audiDetails()
        {
            Console.WriteLine("Audi {0}, year {1} is known for {2}",
                this.vModel,this.vYear,this.luxury);
        }
    
    
    }
}
