namespace polymorphism
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculater mycalculater = new Calculater();
            mycalculater.calculate(15, 65);

            mycalculater.calculate(15.5f, 20.8f);

            mycalculater.calculate(20.5f, 15);

            mycalculater.calculate(4, 8, 7);

            Console.WriteLine("--------------");

            Cat mycat = new Cat();
            mycat.Sound();

            Dog mydog = new Dog();
            mydog.Sound();
            
        }
    }

    class Calculater
    {
        public void calculate(int a, int b)
        {
            Console.WriteLine(a+b);
        }

        public void calculate(float a, float b)
        {
            Console.WriteLine(a+b);
        }

        public void calculate(float a, int b)
        {
            Console.WriteLine(a+b);
        }

        public void calculate(int a, int b, int c)
        {
            Console.WriteLine(a+b+c);
        }
    }
}
