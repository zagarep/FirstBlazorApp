using System;
using System.Text;
using System.IO;
using System.Text.Encodings;

namespace BnaryProjectDemo
{
    public class Pooja
    {
        public int Add(int a,int b)
        {
           return a +b;
        }

        static void Main(string[] args)
        {

            string filepath = @"c:\Practice\dog.txt";
            FileStream filestream = File.Create(filepath);
            


            Console.ReadLine();
        }
    }
}
