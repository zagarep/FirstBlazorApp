using System;
using ClassLibrary_Collectionof_object;
using System.Collections.Generic;
namespace StackDemo
{
    //class Student
    //{
    //    public int Marks {  get; set; }
    //    public int Rank {  get; set; }
    }
    public class Program
    {
        static void Main(string[] args)
        {
           //Empty collection
           List<Product> products = new List<Product>();

        // logical loop
        string Choice;
        do
        {
            Console.WriteLine("Entre the product ID");
            int pid = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the Product name");
            string pName = Console.ReadLine();

            Console.WriteLine("Enter the Product price");
            double pprice = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter the Manufacturing Date (yyyy-mm-dd):");
            DateTime dt = DateTime.Parse(Console.ReadLine());

            Product product = new Product() 
            
            { ProductID = pid, 

                ProductName = pName,

                ProductPrice = pprice,

                DateofManufacture = dt 
            };

            products.Add(product);

            Console.WriteLine("Product Added.\n");

            Console.WriteLine("Do you want to continue to next product?(Yes/No)");

            Choice = Console.ReadLine();

        } while (!(Choice.Equals("no", StringComparison.OrdinalIgnoreCase) || Choice.Equals("n", StringComparison.OrdinalIgnoreCase)));


        foreach (Product item in products)
        {
            Console.WriteLine($"" +
                $"{item.ProductID}, " +
                $"{item.ProductName}, " +
                $"{item.ProductPrice:C}, " +
                $"{item.DateofManufacture.ToShortDateString()}");
        }



            //Queue<string> queue = new Queue<string>();

            //queue.Enqueue("Task 5");
            //queue.Enqueue("Task 7");
            //queue.Enqueue("Task 4");
            //queue.Enqueue("Task 2");
            //queue.Enqueue(" Task 1");

            //foreach(string item in queue)
            //{
            //    Console.WriteLine(item);
            //}


            ////Dequeue method

            //string dq = queue.Dequeue();
            //Console.WriteLine("Dequeue :" + dq);

            //string dq1 = queue.Dequeue();
            //Console.WriteLine("Dequeue :" + dq1);

            ////Peek
            //string pk = queue.Peek();
            //Console.WriteLine("Peek : " + pk);

            //foreach(string iteam in queue)
            //{
            //    Console.WriteLine("all item is :" + iteam);
            //}

            //Stack<Student> mark = new Stack<Student>();
            //mark.Push(new Student(){ Marks = 45});
            //mark.Push(new Student() { Marks = 77});
            //mark.Push(new Student() { Marks = 33});

            ////POP
            ////Student st = mark.Pop();
            ////Console.WriteLine("Pop:" + st.Marks);

            ////peek

            //Student stu = mark.Peek();
            //Console.WriteLine("peek :" + stu.Marks );

            //int r = 1;

            //foreach(Student item in  mark)
            //{
            //    item.Rank = r;
            //    Console.WriteLine(item.Marks + " " + item.Rank);
            //    r++;
            //}

        }
    }

