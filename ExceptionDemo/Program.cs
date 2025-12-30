using System;
using System.Collections;
namespace CollectionDemo
{
    class Programm
    {
        static void Main(String[] args)
        {
            ArrayList al = new ArrayList(4);
            al.Add("ppooja");
            al.Add(12);
            al.Add(23);
            al.Add(22);
            al.Add("Poonam");
            al.Add("poo");
            al.Add(23);
            al.Add(22);
            al.Add("Ku");
            al.RemoveAt(7);
            al.Sort();
            for(int i = 0;i<al.Count;i++)
            {
                Console.WriteLine(al[i]);
            }
            
            Console.WriteLine(al.Capacity + " " + al.Count);
        }
    }

    class HashTableProgram
    {
        static void Main(string[] args)
        {
            Hashtable ht = new Hashtable();
            ht.Add(101, "s1");
            ht.Add(102, "s2");
            ht.Add(103, "s3");
            ht.Add(104, "s4");
            ht.Add(105, "s5");
            ht.Remove(104);
            foreach(DictionaryEntry  de in ht)
            {
                int key =(int)de.Key;
                string value =(string)de.Value;
                Console.WriteLine(key + " " + value);
      
            }


        }
    }
}












/*using System;

namespace ExceptionDemo
{
    class BankAccount
    {
        public string AccountName { get; set; }
        public int AccountNumber { get; set; }
        public double CurrentBalance { get; set; }
    }

    class FundsTransfer
    {
        public void Transfer(BankAccount sourceAccount, BankAccount destinationAccount, double amount)
        {
            if (sourceAccount == null || destinationAccount == null)
            {
                throw new ArgumentNullException("One of the bank accounts is null.");
            }

            if (sourceAccount.CurrentBalance < amount)
            {
                throw new InvalidOperationException("Insufficient balance.");
            }

            sourceAccount.CurrentBalance -= amount;
            destinationAccount.CurrentBalance += amount;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                BankAccount BOBBankAccount = new BankAccount { AccountNumber = 101, AccountName = "Seema", CurrentBalance = 100000 };
                BankAccount SBIBankAccount = new BankAccount { AccountNumber = 102, AccountName = "Pooja", CurrentBalance = 50000 };
                //BankAccount stevenBankAccount = null;

                FundsTransfer fundsTransfer = new FundsTransfer();

                // This will throw ArgumentNullException because destination is null
                fundsTransfer.Transfer(BOBBankAccount, SBIBankAccount, 1000);

                Console.WriteLine("Fund transfer successful.");
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("General error: " + ex.Message);
            }
        }
    }
}*/
