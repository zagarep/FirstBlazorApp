using System;
using System.Threading.Channels;
namespace Practical_intrview_Quetions
{
    /* public  class Constructor_Demo
      {
          int a, b;
          public  Constructor_Demo(int c,int d)
          {
              a = 1;b = 2;

              Console.WriteLine(a+b);
              Console.WriteLine(c + d);


              Console.WriteLine("Constructor called");
          }

      }

      public class Reverstring
      {
          string Input;
          public void  Reverse_string_Method()
          {
               Input = "Dnyandeo";
              Console.WriteLine($"The reverse vale of the {Input} string is");
              for (int i = Input.Length - 1; i >= 0; i--)
              {

                  Console.Write(Input[i].ToString().ToUpper());


              }


          }

           public void AnotherMethod()
          {

              string input = "Hello";
              string reveersed = "";
              for (int i = input.Length - 1; i >= 0; i--)
              {
                  reveersed += input[i];
              }
              Console.WriteLine(reveersed);
          }
      }
    */
    public class Program
    {
        static void Main(string[] args)
        {
            /* Reverstring reverstring = new Reverstring();
             reverstring.Reverse_string_Method();
             reverstring.AnotherMethod();
             //Console.WriteLine();

             //string input = "Hello";
             //string reveersed = "";
             //for( int i = input.Length - 1;i>=0;i--)
             //{
             //    Console.WriteLine(input[i]);
             //}
             //Console.WriteLine(reveersed);

             int[] arr = { 1, 2, 34, 70, 33, 67 };

             Constructor_Demo constructor_Demo = new Constructor_Demo(11,12);
             Constructor_Demo cd = new Constructor_Demo(12,13);*/


            int x = 10;
            object obj = x;
            Console.WriteLine(obj);
            Console.ReadKey();
        }

    }
}
