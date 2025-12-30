namespace ImmutableDemo
{

    readonly struct BankAccount
    {

        
        
        //private readonly fields
        private readonly int _accountNumber;
        private readonly double _currentBalance; 

        //Constructor

        public BankAccount(int  accountNumber, double currentBalance)
        {
            _accountNumber = accountNumber;
            _currentBalance = currentBalance;
        }

        //public properties
        public int AccountNumber
        {
            get => _accountNumber;
            init => _accountNumber = value;
        }

        public BankAccount()
        {
            _accountNumber = 0;
        }
        public double CuurentBalance
        {
            get => _currentBalance;
            init
            {
                if (value >= 0)
                {
                    _currentBalance = value;
                }

            }
        }
        

        
    }
    class DataStorage
    {
        public static List<BankAccount> GetBankAccounts()
        {
            return new List<BankAccount>()
            {
             new BankAccount(),
             new BankAccount(2,2000)
            };
        }
        public static double GetCurrentBalance(BankAccount bankAccount)
        {
            //bankAccount.AccountNumber = 1;
            return bankAccount.CuurentBalance;
        }
    }
    class Program
    {
        static void Main()
        {
            List<BankAccount>bankAccounts = DataStorage.GetBankAccounts();
            BankAccount firstBankAccount = bankAccounts[0];
            BankAccount secondBankAccount = bankAccounts[1];

            double bal = DataStorage.GetCurrentBalance(firstBankAccount);
            double bal2 = DataStorage.GetCurrentBalance(secondBankAccount);
            Console.WriteLine(bal);
            Console.WriteLine(bal2);
            Console.ReadKey();




        }
    }

         


    

     
}
