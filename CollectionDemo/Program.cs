using System;
using System.Collections;
using System.Collections.Generic;

using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionDemo
{

    class Sample

    {
        public int GetNumber()

        {
            return 10;
        }

        public double GetAnotherumber()
        {
            return 10.7;
        }

        public string GetMassage()
        {
            return "Hello";
        }

        public Employee GetEmployee()
        {
            return new Employee() { EmpName = "Pooja" };
        }
    }

    class Employee
    {
        public string EmpName {  get; set; }
    }
    class Program
    {
        static void Main()
        {
            ArrayList arrayList = new ArrayList() {102,"u" ,"Seema"};
            Sample s = new Sample();
            arrayList.Add(s.GetNumber());
            arrayList.Add(s.GetAnotherumber());
            arrayList.Add(s.GetMassage());

            //Console.WriteLine(arrayList.ToString());

            foreach(var item in  arrayList)
            {
                if(item is Employee emp)
                {
                    Console.WriteLine(emp.EmpName);
                }
                else
                {
                    Console.WriteLine(item);
                }


            }











          //  HashSet<string> messages = new HashSet<string>()
          //  {
          //      "Good Morning", "How are you","have good day", "do you"
          //  };

          //  Console.WriteLine("count is :, " + messages.Count);
          //  Console.WriteLine(messages.Contains("do you"));
          //  messages.Add("Good Luck");
          //  messages.Remove("Good Morning");
          //  messages.RemoveWhere(m => m.EndsWith("you"));
          //  messages.RemoveWhere(m => m.StartsWith("How"));
          //  messages.Clear();
          //  Console.WriteLine();
            
          //  foreach (string message in messages)
          //  {
          //      Console.WriteLine(message);
          //  }

          //  HashSet<string> employe2021 = new HashSet<string>() { "Aman", "naman","vaibhav", "Shree", "Sameer" };
          //  HashSet<string> employe2022 = new HashSet<string>() { "Sonali", "visakha", "vaibhav", "Ravindra" };

            

          //employe2021.IntersectWith(employe2022);

          //  //employe2021.UnionWith(employe2022);

          //  foreach (string item in employe2021)
          //  {
          //      Console.WriteLine(item);
          //  }








            //Dictionary<int, string> employee = new Dictionary<int, string>()
            //{
            //    { 102,"Pooja" },
            //    {101,"Poonam" },
            //    {103,"seema" }

            //};
            //foreach (KeyValuePair<int, String> item in employee)
            //{
            //    Console.WriteLine(item.Key + "," + item.Value);
            //}

            //Console.WriteLine("lets start ShortList");
            //Console.WriteLine();

            //SortedList<int, string> Emplyee = new SortedList<int, string>()
            //{
            //    {1001,"Snehal" },
            //    {1004,"Pooja" },
            //    {1008, "Arshi" },
            //    {1005,"trupti" }

            //};

            //Emplyee.Add(1006, "mangal");
            //Emplyee.Remove(1001);
            //bool k = Emplyee.ContainsKey(1006);
            //Console.WriteLine("\n 105 exist: " + k);
           
            //foreach(KeyValuePair <int,string> item in Emplyee)
            //{
            //    Console.WriteLine(item.Key + "," + item.Value);
            //}
 
            //Hashtable Employe = new Hashtable()
            //{
            //    { 31 , "Rahul" },
            //    {32,"sanket" },
            //    {33,"sujata" },
            //    {34,"Rahul" },
            //    {35, "kartki" },
            //    {"Smyua","Rriya"},
            //    {"neema",367 }

            //};

            //foreach( DictionaryEntry item in Employe)
            //{
            //    Console.WriteLine(item.Value + " " + item.Key);
            //}







          //  List<int> myList = new List<int>() { 10, 20, 30, 40, 50 };

          //  int n = myList.IndexOf(40);
          //  Console.WriteLine("40 found" + n);
              

          //  foreach(int i in myList)
          //  {
          //      Console.WriteLine(i);
          //  }

          //  List<int> myList2 = new List<int>() { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
          //  int n3 = myList2.BinarySearch(80);
          //  Console.WriteLine("Binary search of 80 is" + n3);

          //  //Contains Method

          //  bool b = myList2.Contains(20);
          //  Console.WriteLine("20 is fount ;" + b);


          //  List<double> myList4 = new List<double>() { 45, 78, 65, 99, 32, 46, 71,22 };
          //  myList4.Sort();

          //  myList4.Reverse();

          //  Console.WriteLine("Value after sorting");

          //  foreach(double d in myList4)
          //  {
          //      Console.WriteLine(d);
          //  }


          //  //Collection for student mark

          //  List<int> Marks = new List<int>() { 40, 95, 24, 55, 50, 11 };

          //  //check condition

          //  bool c = Marks.Exists(m => m < 35);
          //  {
          //      if(c == true)
          //      {
          //          Console.WriteLine("Student is failed in one or more subject");
          //      }
          //      else
          //      {
          //          Console.WriteLine("student is passed");
          //      }
          //  }
          //  // find method to check first failed subject

          //  int FirstFailedMarks = Marks.Find(m => m < 35);
          //  Console.WriteLine("First failde Maerk :" + FirstFailedMarks);

          //  int firstFailedMarksIndex = Marks.FindIndex(m => m < 35);
          //  Console.WriteLine("first failed mark index is :" + firstFailedMarksIndex);

          //  int LastFaildeMark = Marks.FindLast(m => m < 35);
          //  Console.WriteLine("the last value is : " + LastFaildeMark);

          //  int LastFaildeMarkIndex = Marks.FindLastIndex(m => m < 35);
          //  Console.WriteLine("the last value index is : " + LastFaildeMarkIndex);

          //  List<int> AllFailedMarks = Marks.FindAll(m => m < 35);
          //  foreach (int item in AllFailedMarks)
          //  {
          //      Console.WriteLine(item);
          //  }


          //  //converAll
          //  Console.WriteLine("Lets print convet All method");
          //  List<int> intcollection = new List<int>() { 1, 5, 3, 4, 6,  };

          //List<string> strcollection = intcollection.ConvertAll<string>((h) =>
          //      {
          //          string word;
          //          switch(h)
          //          {
          //              case 1: word = "one";break;
          //              case 2: word = "two";break;
          //              case 3: word = "Three";break;
          //              case 4: word = "Four"; break;
          //              case 5: word = "Five"; break;
          //              case 6: word = "Six";  break;
          //              case 7: word = "Seven";break;
          //              case 8: word = "eight"; break;
          //              case 9: word = "Nine"; break;
          //              default: word = ""; break;


          //          }


          //          return word;

          //      });

          //  foreach(string s in strcollection)
          //  {
          //      Console.WriteLine(s);
          //  }
 



            Console.ReadKey();
         //   //Creating refernrc variable
         //   List<int> myList = new List<int>(10) { 10, 20, 30 }; 

         //   //create object of list class 
         // // new List<int>() {10,20,30 };
         //   myList.Add(34);

         //   List<int>otherList = new List<int>() { 44,45,46};
         //   myList.InsertRange(2,otherList);

         ////AddList method

         //  myList.AddRange(otherList);

         //   //Insert Method

         //   myList.Insert(1, 345);
         //   //List<int> otherList = new List<int>() { 350, 678, 89 };

         //   //Remove Method

         //   myList.Remove(44);
         //   myList.RemoveAt(3);
         //   myList.RemoveRange(2,5);
         //   //myList.RemoveALL(n => n => 20);

            //read elemet of the array

            //foreach (int i in myList)
            //{
            //    Console.WriteLine(i);
            //}

            //insert method

    
            //Console.WriteLine();

            //for (int y = 0; y < myList.Count;y++) 
            //{
            //    Console.WriteLine(myList[y]);
            //}



        }
    }
}
