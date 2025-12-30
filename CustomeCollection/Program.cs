using System;
using System.Collections.Generic;
using System.Collections;
namespace CustomeCollection
{
    public enum TypeOfCustomer
    {
        RegularCustomer,VIPCustomer
    }

    public class Customer
    {
        public string CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public TypeOfCustomer customertype { get; set; }

    }
    //Costome Collection class
    public class CustomerList : IList<Customer>
    {
        //private collection as field
        private List<Customer> customers1 = new List<Customer>();
        
         public int Count => customers1.Count;

        public bool IsReadOnly => false;

        public Customer this[int index] 
        { 
            get => customers1[index];
            set => customers1[index] = value;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
           return this.GetEnumerator();

        }
        public IEnumerator<Customer>GetEnumerator()
        {
            for (int i = 0; i < customers1.Count; i++)
            {
                yield return customers1[i];
            }

        }
        public void Add(Customer cust)
        {
            if(cust.CustomerID.StartsWith("A")|| cust.CustomerID.StartsWith("a"))
            {
                customers1.Add(cust);
            }
            else
            {
                Console.WriteLine("Invalid Customer ID");
            }
        }
        public void Clear()
        {
            customers1.Clear();
        }
           public bool Contains(Customer item)
        {
            return customers1.Contains(item);
        }

        public void CopyTo(Customer[] array, int arrayIndex)
        {
            customers1.CopyTo(array, arrayIndex);
        }

        public bool Remove(Customer item)
        {
            return customers1.Remove(item);
        }

        public Customer Find(Predicate<Customer>match)
        {
            return customers1.Find(match);
        }

        public Customer FindAll(Predicate<Customer> match)
        {
            return customers1.Find(match);
        }

        public int IndexOf(Customer item)
        {
            return customers1.IndexOf(item);
        }

        public void Insert(int index, Customer item)
        {
           if(index<0)
            {
                Console.WriteLine("invalid index");
            }
            else
            {
                customers1.Insert(index, item);
            }
        }

        public void RemoveAt(int index)
        {
            if(index < 0)
            {
                Console.WriteLine("invalid index");
            }
            else
            {
                customers1.RemoveAt(index);
            }
        }
    }
    public  class Program
    {
        
       static void Main(string[] args)
        {

            CustomerList customerList = new CustomerList()
            {
                new Customer() { CustomerID = "A101", CustomerName = "Punya", Email = "Punya@gmail.com", customertype = TypeOfCustomer.RegularCustomer },

                new Customer()
                {
                    CustomerID = "A102",
                    CustomerName = "Punit",
                    Email =
                    "Punit@gmail.com",
                    customertype = TypeOfCustomer.VIPCustomer
                },
                new Customer() { CustomerID = "A103", CustomerName = "Rohit", Email = "Rohit@gmail.com", customertype = TypeOfCustomer.RegularCustomer }
            };

                Customer new_cust = new Customer() { CustomerID = "A107", CustomerName = "Riya", Email = "Riya@gmail.com", customertype = TypeOfCustomer.VIPCustomer };
            
            customerList.Add(new_cust);

            Console.WriteLine(customerList.Count + "Customer found");
            Console.WriteLine("Contains Methos" + customerList.Contains(new_cust));
            Console.WriteLine(customerList.Remove(new_cust));
            Customer matchingCustomer = customerList.Find(new_cust => new_cust.CustomerID == "A101");
            if (matchingCustomer != null)
            {
                Console.WriteLine(matchingCustomer.CustomerName + "," + matchingCustomer.CustomerName);
            }

            Console.WriteLine();
            foreach(Customer customer in customerList)
            {
                Console.WriteLine(customer.CustomerID + "," + customer.CustomerName + "," + customer.Email + "," + customer.customertype);
            }
            
        }
     }
}

