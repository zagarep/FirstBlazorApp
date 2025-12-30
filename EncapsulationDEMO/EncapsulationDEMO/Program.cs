using System;
namespace Bank_Project
{
    class Bank_Account
    {
        private double balance;

        public double Balance
        {
            get { return balance; }
            private set { balance = value; }
        }
        public Bank_Account(double Iamount)
        {
            Balance = Iamount;
        }
        public void Deposit(double Amount)
        {
            if (Amount > 0)
            {
                balance += Amount;
                Console.WriteLine($"{Amount} diposite and new balance is {balance}");
            }
            else
            {
                Console.WriteLine("invalid amount in account");
            }

        }
        public void Withdrow(double Amount)
        {
            if (Amount >0 && Amount <= Balance)
              
            {
                Balance -= Amount;
                Console.WriteLine($"{Amount} withdrow and remaining balence is {Balance}");
            }
            else
            {
                Console.WriteLine("invalid balance ");
            }
                
        }
    }
    class Program
    {
        static void Main()
        {
            Bank_Account BA = new Bank_Account(2000);
            BA.Deposit(500);
            BA.Withdrow(300);
        }
    }
}