using System.Collections;

namespace HashTablee
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var contactList = new Hashtable();

            contactList.Add("Bilal",038820644);
            contactList.Add("Ahmad",92008311);


            Console.WriteLine(contactList["Ahmad"]);
        }
    }
}
