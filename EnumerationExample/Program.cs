using System;

namespace EnumerationExample
{
    public class Persion
    {
        public int age;
    }
    class Program
    {

        static void Main(string[] args)
        {
            Persion p1 = null; 
            Console.WriteLine(p1?.age);

            Console.ReadKey();
        }
    }
}






        //{
        //    Sample sample = new Sample();
        //    Employee emp = new Employee() { Salary = 1000};
        //    Student stu = new Student() { Mark = 23 };
        //    Sample.PrintData<Employee>(emp);
        //    Sample.PrintData<Student>(stu);
















            //MarkPrinter<GraduateStudent> mp = new MarkPrinter<GraduateStudent>();
            //mp.stu = new GraduateStudent() { Marks = 30};
            //mp.PrintMark();



            //User<int,int> user1 = new User<int,int>();
            //User<bool,string> user2 = new User<bool,string>();

            //user1.RegistrationStatus = 1235;
            //user2.RegistrationStatus = false;

            //user1.Age = 34;
            //user2.Age = "35 to 40";

            //Console.WriteLine(user1.RegistrationStatus);
            //Console.WriteLine(user2.RegistrationStatus);

            //Console.WriteLine(user1.Age);
            //Console.WriteLine(user2.Age);

           

            
            //object obj = 10;

            //int x = (int)obj;
           
            //Console.WriteLine(obj);
            //Console.WriteLine(x);
            //Console.ReadKey();
            //System.Object obj = new People() { peopelName = "pooja", Email = "poojazagare2002@gmail.com" };

            //Console.WriteLine(obj.Equals(new People() { peopelName = "pooja", Email = "poojazagare2002@gmail.com" }));
            //Console.WriteLine(obj.GetHashCode());
            //Console.WriteLine(obj.ToString());
            //Console.WriteLine(obj.GetType());

        
    


            //Structure1 structure1;
            //structure1.x = 12;
            //structure1.y = 13;

            ////creating class object
            //Class1 class1 = new Class1();
            //class1.x = 24;
            //class1.y = 25;

            //Class1 class2;
            //class2 = class1;

            //class2.x = 50;
            //class2.y = 46;

            //Console.WriteLine(class1.x);
            //Console.WriteLine(class1.y);
            //Console.WriteLine(class2.x);
            //Console.WriteLine(class2.y);

            ////create second instance of struct
            //Structure1 structure2 = new Structure1();

            ////copy th data 
            //structure2 = structure1;

            ////modifiying the sructure 2

            //structure2.x = 400;
            //structure2.y = 890;

            //Console.WriteLine($"the value of structure one is {structure1.x}");
            //Console.WriteLine($"the value of structure one is {structure1.y}");
            //Console.WriteLine($"the value of structure one is {structure2.x}");
            //Console.WriteLine($"the value of structure one is {structure2.y}");


            //Category category = new Category(20,"Pooja");

            ////category.CategoryID = 23;
            ////category.CategoryName = "poonam";

            //Console.WriteLine(category.CategoryID);
            //Console.WriteLine(category.CategoryName);
            //Console.WriteLine(category.GetCategoryNameLength());

        
    

