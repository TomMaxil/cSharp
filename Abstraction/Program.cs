namespace Abstraction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Monkey mymonkey = new Monkey();
            mymonkey.eat();

            Console.WriteLine("------------");

            Elephant myelephant = new Elephant();
            myelephant.eat();
            myelephant.Sound();

            Console.WriteLine("-------------");

            Android myphone = new Android();
            myphone.charging();

            Console.WriteLine("--------------");

            Human myint = new Human();
            myint.talk();
            myint.robo();
        }
    }
}
