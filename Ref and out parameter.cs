using System;
using System.Collections.Generic;
namespace PRACTICE
{
    public class Study
    {
        //Using ref variable
        public void doubleValue(ref int number) 
        {
            number = number * 2;
        }

      public  void Divide(int divident, int divisor, out int quotiont, out int remiander)
        {
            quotiont = divident / divisor;
            remiander = divident % divisor;
        }       


    }
    public class DuplicateChars
    {
        public static void Main(string[] args)
        {

            Study study = new Study();
            int Mynumber = 3; //Firets need to initializded variable

            study.doubleValue(ref Mynumber); //passedby refernce
            Console.WriteLine($"The double value is {Mynumber}");

            int quotiont,remiander;
            study.Divide(12, 3, out quotiont, out remiander);
            Console.WriteLine($"the divide method value is {quotiont},{remiander}");



            Console.ReadKey();
        }
    }
}