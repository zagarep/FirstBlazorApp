using System;
namespace Demo

{
    class Person
    {
        private String Name;
        private int age;
        public Person(string name,int age)
        { 
            this.Name = name;
            this.age = age;
        }

        public string GetName
        {
            get { return Name; }

            set
            {
                if (age >= 18)
                {
                    Console.WriteLine("Age is valid");
                }

                else
                {
                    Console.WriteLine("Please enter the age more than 18");
                }

            }

        }
    }

          class program
    {
        static void Main()

        {
            Person p = new Person("Pooja",21);
        }
    }
}
    
        

    








    









