using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace BankThreadingSimulation
{
    // Custom exception for insufficient funds
    public class InsufficientFundsException : Exception
    {
        public InsufficientFundsException(string message) : base(message) { }
    }

    // BankAccount class
    public class BankAccount
    {
        private static int nextAccountNumber = 1;
        private static readonly object accountNumberLock = new object();
        private readonly object balanceLock = new object();

        public int AccountNumber { get; }
        public double Balance { get; private set; }

        public BankAccount(double initialBalance)
        {
            lock (accountNumberLock)
            {
                AccountNumber = nextAccountNumber++;
            }
            Balance = initialBalance;
        }

        public void Deposit(double amount)
        {
            lock (balanceLock)
            {
                Balance += amount;
                Console.WriteLine($"Deposited ${amount} into Account {AccountNumber}. Updated Balance: {Balance}");
            }
        }

        public void Withdraw(double amount)
        {
            lock (balanceLock)
            {
                if (amount > Balance)
                    throw new InsufficientFundsException($"Insufficient funds in Account {AccountNumber}.");

                Balance -= amount;
                Console.WriteLine($"Withdrawn ${amount} from Account {AccountNumber}. Updated Balance: {Balance}");
            }
        }

        public void TransferTo(BankAccount destination, double amount)
        {
            if (this == destination) return; // Skip if same account

            lock (balanceLock)
            {
                if (amount > Balance)
                    throw new InsufficientFundsException($"Insufficient funds in Account {AccountNumber}.");

                Balance -= amount;
            }

            destination.Deposit(amount);
            Console.WriteLine($"Transferred ${amount} from Account {AccountNumber} to Account {destination.AccountNumber}. Source Balance: {Balance}");
        }
    }

    // Bank class to manage accounts
    public class Bank
    {
        private readonly List<BankAccount> accounts = new List<BankAccount>();
        private readonly object bankLock = new object();

        public BankAccount OpenAccount(double initialBalance)
        {
            var account = new BankAccount(initialBalance);
            lock (bankLock)
            {
                accounts.Add(account);
            }
            return account;
        }

        public void CloseAccount(int accountNumber)
        {
            lock (bankLock)
            {
                var acc = accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);
                if (acc != null)
                    accounts.Remove(acc);
            }
        }

        public double GetTotalBalance()
        {
            lock (bankLock)
            {
                return accounts.Sum(a => a.Balance);
            }
        }

        public void Transfer(int sourceAccountNumber, int destinationAccountNumber, double amount)
        {
            var source = GetAccountByNumber(sourceAccountNumber);
            var dest = GetAccountByNumber(destinationAccountNumber);

            source.TransferTo(dest, amount);
        }

        public double GetAccountBalance(int accountNumber)
        {
            return GetAccountByNumber(accountNumber).Balance;
        }

        private BankAccount GetAccountByNumber(int accountNumber)
        {
            lock (bankLock)
            {
                return accounts.First(a => a.AccountNumber == accountNumber);
            }
        }

        public List<BankAccount> GetAllAccounts()
        {
            lock (bankLock)
            {
                return new List<BankAccount>(accounts);
            }
        }
    }

    class Program
    {
        private static Bank bank = new Bank();
        private static Random random = new Random();
        private static bool stopThreads = false;

        static void Main(string[] args)
        {
            for (int i = 0; i < 5; i++)
                bank.OpenAccount(1000);

            Thread depositThread = new Thread(DepositLoop);
            Thread withdrawalThread = new Thread(WithdrawLoop);
            Thread transferThread = new Thread(TransferLoop);
            Thread monitorThread = new Thread(MonitorLoop);

            depositThread.Start();
            withdrawalThread.Start();
            transferThread.Start();
            monitorThread.Start();

            Thread.Sleep(60000);
            stopThreads = true;

            depositThread.Join();
            withdrawalThread.Join();
            transferThread.Join();
            monitorThread.Join();

            Console.WriteLine("All threads have completed their tasks.");
            Console.ReadKey();
        }

        static void DepositLoop()
        {
            while (!stopThreads)
            {
                var acc = GetRandomAccount();
                acc.Deposit(random.Next(10, 100));
                Thread.Sleep(random.Next(100, 500));
            }
        }

        static void WithdrawLoop()
        {
            while (!stopThreads)
            {
                try
                {
                    var acc = GetRandomAccount();
                    acc.Withdraw(random.Next(10, 100));
                }
                catch (InsufficientFundsException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Thread.Sleep(random.Next(100, 500));
            }
        }

        static void TransferLoop()
        {
            while (!stopThreads)
            {
                try
                {
                    var accounts = bank.GetAllAccounts();
                    var src = accounts[random.Next(accounts.Count)];
                    var dest = accounts[random.Next(accounts.Count)];
                    src.TransferTo(dest, random.Next(5, 75));
                }
                catch (InsufficientFundsException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                Thread.Sleep(random.Next(100, 500));
            }
        }

        static void MonitorLoop()
        {
            while (!stopThreads)
            {
                Console.WriteLine($"Total Balance in the Bank: ${bank.GetTotalBalance()}");
                Thread.Sleep(5000);
            }
            Console.WriteLine("Monitoring thread was interrupted.");
        }

        static BankAccount GetRandomAccount()
        {
            var accounts = bank.GetAllAccounts();
            return accounts[random.Next(accounts.Count)];
        }
    }
}


