using System;
using System.Collections.Generic;

namespace ItratorDemo              //IEnnumrableDemo
{
    public class Sample
    {
        public List<double> Price { get; set; } = new List<double>() { 90, 50, 40, 34 };

        public IEnumerable<double> Method()
        {
            double sum = 0;
            foreach(double price in Price)
            {
                Console.WriteLine(sum += price);
                yield return price;
            }
            
        }
    }

    public  class Program
    {
        static void Main(string[] args)
        {
            Sample s = new Sample();
            var enumerable1 = s.Method();
            var enumerator1 = enumerable1.GetEnumerator();
            enumerator1.MoveNext();
            Console.WriteLine("total price of all product" + enumerator1.Current);



            //while (enumerator1.MoveNext())
            //{
            //    Console.WriteLine(enumerator1.Current);
            //}

















            //IEnumerable<string> messages = new List<string>() { "How are you", "Have grate day", "thank you" };
            //Console.WriteLine("IEnumerable:");
            //foreach(string  item in messages)
            //{
            //    Console.WriteLine(item);
            //}

            ////IEnumerator
            //Console.WriteLine("IEnumerator");
            //IEnumerator<string>enumerator = messages.GetEnumerator();
            //enumerator.Reset();
            //while (enumerator.MoveNext())
            //{
            //    Console.WriteLine(enumerator.Current);
            //}
           
            Console.ReadKey();



            
        }
    }
}
