using System.Collections;

namespace Collection
{
    internal class Program
    {
        //Non generic collection
        static void Main(string[] args)
        {
            var list = new ArrayList();

            list.Add("Bilal");
            list.Add(19);
            list.Add(5.4);
            list.Add(false);
            list.Add("Name");


            list.Remove("Name");
            list.RemoveAt(2);

            list.Insert(2, "Zod");


            //Console.WriteLine(list.Contains("Ahmad"));
            //Console.WriteLine(list.IndexOf(false));


            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}

            var marks = new ArrayList();

            marks.Add(85);
            marks.Add(93);
            marks.Add(72);
            marks.Add(55);
            marks.Add(43);

            //marks.Sort();
            marks.Reverse();

            foreach (var stdmarks in marks)
            {
                Console.WriteLine(stdmarks);
            }
        }
    }
}
