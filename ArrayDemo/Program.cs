using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[][] z = new int[5][];
            z[0] = new int[3] { 10, 20, 30 };
            z[1] = new int[5] { 12, 13, 14, 15, 16 };
            z[2] = new int[4] { 34, 35, 36, 37 };
            z[3] = new int[2] { 56, 57 };
            z[4] = new int[3] { 6,7,8,};

            for(int i = 0; i < 5; i++)
            {
                for(int j = 0; j < z[i].Length;j++)
                {
                    Console.Write(z[i][j]);
                    Console.Write(" ");
                }
                Console.WriteLine();
            }




            int[] a = new int[] { 10, 20, 30 };

            //Array.Sort(a);
          Array.Reverse(a);

            foreach(var item  in a)
            {
                Console.WriteLine(item);
            }

            int[,] b = new int[4, 3]
            {
                {10,45,67 },
                {23,24,25 },
                {76,77,78 },
                {21,20,19 }
            };
            
            //int[] a = new int[] { 12, 13, 14, 15, 16, 17 };
            //Array.Clear(a, 1, 4);
            //foreach(int i in a)
            //{
            //    Console.WriteLine(i);
            //}
            Console.ReadKey();










            //int[] a = new int[] { 12, 45, 67, 78, 98, 98 };

            //int n = Array.BinarySearch(a, 78);
            //Console.WriteLine("the pooja" + n);

            //int n2 = Array.BinarySearch(a, 100);
            //Console.WriteLine("the array value" + n2);
            //    //Console.WriteLine("45 index found in " + n);
            

            //foreach(int i in a)
            //{
            //    Console.WriteLine(i);
            //}
            //for (int i = 0; i < a.Length; i++)
            //{
                
            //    Console.WriteLine(a[i]);
            //}
            //for(int i = a.Length -1;i>=0;i--)
            //{
            //    Console.WriteLine(a[i]);
            //}


            

        }
    }
}
