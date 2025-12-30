using System;
using TupoleClassLibrary;

namespace ToupleDemo
{
    public class Program
    {
      static void Main(string[] args)
        {
            Customer cu =new Customer();
            (int CustomerId, string CustomerName,_,string email)  = cu.GetCustomerDetail();

           // Console.WriteLine(Salary);
            Console.WriteLine(CustomerName);
            Console.WriteLine(CustomerId);

            Console.ReadKey();

        }

    }
}