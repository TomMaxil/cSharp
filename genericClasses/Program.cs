namespace genericClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* Box mybox = new Box();
            int result = mybox.setSize(10);

             Console.WriteLine(result);*/

            //genericClass Object
            Box<string> mybox1 = new Box<string>();
           string result = mybox1.setSize("Five");
            Console.WriteLine("Box size is : "+ result);

            Console.WriteLine("-----------------------");

            Box<Double> mybox2 = new Box<double>();
            Double result1 = mybox2.setSize(4.5);
            Console.WriteLine("Boxsize in double : "+ result1);
            


        }
    }

    class Box<T> { //genericClass
        public T boxsize;

        public T setSize( T size) {
            this.boxsize = size;
            return boxsize;
                }
    }
    
}
