using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LogicalProgram
{
    class BankAccount
    {
       private decimal _balance;
        private decimal _Pinhash;

        //public propert with validation
        public decimal Balance
        {
            get => _balance;
            private set
            {
                if(value < 0)
                {
                    throw new InvalidOperationException("balnce cannot be negative");
                    _balance = value;
                }
            }
        }
        //controlled operation
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive", nameof(amount));

            Balance += amount; // ✔ Now works
        }

        public void Withdraw(decimal amount, string pin)
        {
            if(!VerifyPin(pin))
                throw new UnauthorizedAccessException("Invalid PIN");
            if(amount > Balance)
            {
                throw new InvalidOperationException("Insufficient funds");
                Balance -= amount;
            }
        }
        private bool VerifyPin(string pin)
        {
            return HashPin(pin) == _Pinhash;
        }
        private decimal HashPin(string pin)
        {
            // Simple simulation — replace by real hashing
            return pin.GetHashCode();
        }
        public void SetPin(string pin)
        {
            _Pinhash = HashPin(pin);
        }

    }
    class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount();
                var acc = new BankAccount();
            acc.SetPin("1234");

            acc.Deposit(500);
            Console.WriteLine(acc.Balance);
            //acc.Withdraw(100, "1234");


            Console.WriteLine(acc.Balance);
        }
    }

}
//    public class Program
//    {
//        static void Main()
//        {
//            var numbers = new[] { 1, 2, 3, 4, 5, 67, 8, 9, 10 };
//            var queryResult = from num in numbers
//                              where num % 2 == 0
//                              orderby num descending
//                              select num * num;

//            foreach (var result in queryResult)
//            {
//                Console.WriteLine(result);
//            }

//            var filter = numbers.Where(n => n > 3 && n < 9);
//            foreach (var item in filter)
//            {
//                Console.WriteLine(item);
//            }

//            var user = new[]
//            {
//                new {name = "pooja",age = 23,domain = "HR"},
//                new {name = "Semma",age = 33,domain = "cleark"}
//            };
//            var userfiletr = user.Where(u => u.age == 23 && u.domain == "HR");
//            foreach (var u in userfiletr)
//            {
//                Console.WriteLine($"{u.name} {u.age} {u.domain}");

//            }
//        }
//    }
//}
////   public class Program
//    {
//        public IEnumerable<int> GetEvenNumbers(int[] numbers)
//        {
//            foreach(var number in numbers)
//            {
//                if (number % 2 == 0)
//                {
//                    yield return number;
//                }
//            }
//        }
//        static void Main(string[] args)
//        {
//            Program p = new Program();
//            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10,13,44 };
//            var evens = p.GetEvenNumbers(numbers);

//            foreach (var e in evens)
//                Console.WriteLine(e);
//        }
//    }
//}
    //public class Program
    //{
    //    public IEnumerable<int> GetInfiniteNuber()
    //    {
    //        int i = 0;
    //        while(true)
    //        {
    //            yield return i++;
    //        }
    //    }
    //    static void Main(string[] args)
    //    {
    //                   Program p = new Program();
    //        var numbers = p.GetInfiniteNuber();
    //        foreach(var num in numbers)
    //        {
    //            if(num > 20)
    //                break;
    //            Console.WriteLine($"Using {num}");
    //        }
    //    }
    //}

    //public class Program
    //{

    //    public IEnumerable<int> GetNumbers()
    //    {
    //        Console.WriteLine("Method started");

    //        for (int i = 1; i <= 5; i++)
    //        {
    //            Console.WriteLine($"Generating {i}");
    //            yield return i;  // Returns one item, pauses execution
    //        }

    //        Console.WriteLine("Method completed");
    //    }
    //    static void Main(string[] args)
    //    {
    //        Program p = new Program();
    //        var numbers = p.GetNumbers();
    //        Console.WriteLine("Got the list");

    //        foreach (var num in numbers)
    //        {
    //            Console.WriteLine($"Using {num}");
    //        }
    //    }
    //}  







    //public class Book
    //{
    //    public string Title { get; set; }
    //    public string Auther { get; set; }
    //    public int Pages { get; set; }
    //}
    



    //class Program
    //{
    //    public static void Main(string[] args)
    //    {
    //        try
    //        {
    //            int[] Numbers = { 1, 2, 3 };
    //            Console.WriteLine(Numbers[10]);
    //        }
    //        catch(IndexOutOfRangeException ex)
    //        {
    //            Console.WriteLine($"Error:{ex.Message}");
    //        }
    //    }
    //}


    //public class GenericList<T>

    //{
    //    private T[] items = new T[10];
    //    private int Count = 0;

    //    public void Add(T item)
    //    {
    //        items[Count++] = item;
    //    }

    //    public T Get(int index)
    //    {
    //        return items[index];

    //    }

    //}   

    //class Peogram
    //{
    //static void Main(string[] args)
    //    {
    //        GenericList<int> nubers = new GenericList<int>();
    //        nubers.Add(12);
    //        nubers.Add(34);
    //        int num = nubers.Get(1);
    //        Console.WriteLine(num);

    //        GenericList<string> names = new GenericList<string>();
    //        names.Add("Pooja");
    //        names.Add("Radha");
    //        string name = names.Get(0);
    //        Console.WriteLine(name);

    //    }
    //}

//    public class FileProcesor
//    {
//        public void ProcessFiles(string[] files, Action<string> OnComplete)
//        {
//            foreach(var file in files)
//            {
//                //proceess file
//                Console.WriteLine($"Processing :{file}");
//                Thread.Sleep(2000); // Simulate time taken to process

//                //callback
//                OnComplete(file);
//            }
//        }
//    }
//    class Program
//    {
//        public static void Main(string[] agrs)
//        {
//            var processor = new FileProcesor();
//            string[] fils = {"file1.txt", "file2.txt", "file3.txt" };

//            processor.ProcessFiles(fils, fileName =>
//            {
//                Console.WriteLine($"✓ Completed: {fileName}");
//            });
//        }
//    }
//}

//    public class VideoEncoder
//    {
//        // Step 1: Declare a delegate
//        public delegate void VideoEncodedEventHandler(object source, EventArgs args);

//        // Step 2: Declare an event based on that delegate
//        public event VideoEncodedEventHandler VideoEncoded;

//        public void Encode(string videoName)
//        {
//            Console.WriteLine($"Encoding video: {videoName}...");
//            Thread.Sleep(3000);  // Simulate encoding

//            // Step 3: Raise the event
//            OnVideoEncoded();
//        }

//        protected virtual void OnVideoEncoded()
//        {
//            if (VideoEncoded != null)  // Check if anyone is listening
//            {
//                VideoEncoded(this, EventArgs.Empty);
//            }
//        }
//    }

//    // Subscriber - listens to the event
//    public class MailService
//    {
//        public void OnVideoEncoded(object source, EventArgs args)
//        {
//            Console.WriteLine("MailService: Sending email about video encoding...");
//        }
//    }

//    public class MessageService
//    {
//        public void OnVideoEncoded(object source, EventArgs args)
//        {
//            Console.WriteLine("MessageService: Sending text message...");
//        }
//    }

//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            var videoEncoder = new VideoEncoder(); // Publisher
//            var mailService = new MailService();   // Subscriber
//            var messageService = new MessageService(); // Subscriber
//            // Step 4: Subscribe to the event
//            videoEncoder.VideoEncoded += mailService.OnVideoEncoded;
//            videoEncoder.VideoEncoded += messageService.OnVideoEncoded;
//            videoEncoder.Encode("myVideo.mp4");
//        }
//    }

//}


//    public class BankAcount
//    {
//        private decimal balance;
//        public void Deposite(decimal amount)
//        {
//            balance += amount;
//        }
//        public decimal GetBalance()
//        {
//            return balance;
//        }
//    }
//    class Program
//    {
//        public double Width;
//        public double Height;

//        public Double Area => Width * Height;
//        public double Perimete => 2 * (Width + Height);

//        public bool IsSquare => Width == Height;

//        public string FirstName;
//        public string Lastname;
//        public string FullName => $"{FirstName} {Lastname}";
//        public static void Main(String[] args)
//        {



//            Program p = new Program { Width = 12, Height = 33 };
//            p.FirstName = "Pooja";
//            p.Lastname = "kale";
//            Console.WriteLine(p.FullName);

//            BankAcount BA = new BankAcount();
//            BA.Deposite(500);
//            BA.GetBalance();



//            var name = "Pooja";
//            Console.WriteLine(name);
//            name = "Radha";
//            Console.WriteLine(name);

//            Console.WriteLine(p.Area);
//            Console.WriteLine(p.IsSquare);
//            Console.WriteLine(p.Perimete);


//            // Check if number is even
//            Predicate<int> isEven = (number) => number % 2 == 0;
//            bool result = isEven(4);  // Returns true
//            Console.WriteLine("Is 4 even? " + result);


//            // Check if string is long
//            Predicate<string> isLongString = (text) => text.Length > 10;
//            bool isLong = isLongString("Hello");  // Returns false
//            Console.WriteLine(isLong);

//            // Real-world: Filter a list
//            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6 };
//            List<int> evenNumbers = numbers.FindAll(isEven);  // [2, 4, 6]
//            Console.WriteLine("Even numbers: " + string.Join(", ", evenNumbers));

//            Func<int, int, int> add = (a, b) => a + b;
//            int sum = add(12, 34);
//            Console.WriteLine(sum);

//            List<int> number = new List<int> { 1, 3, 7, 45, 99 };
//            Console.WriteLine(string.Join(", ", number.Where(n => n % 2 == 0)));
//            Console.WriteLine(string.Join(", ", number.Select(n => n * 2)));


//           public delegate void Notify(string message);

//        public void SendEmail(string message)
//        {
//            Console.WriteLine($"Email: {message}");
//        }

//        public void SendSMS(string message)
//        {
//            Console.WriteLine($"SMS: {message}");
//        }

//        public void LogMessage(string message)
//        {
//            Console.WriteLine($"Log: {message}");
//        }

//        // Combine multiple methods using += operator
//        Notify notifier = SendEmail;
//        notifier += SendSMS;
//        notifier += LogMessage;

//// Call all methods at once
//         notifier("Order placed successfully");

//        // Output:
//        // Email: Order placed successfully
//        // SMS: Order placed successfully
//        // Log: Order placed successfully

//        // Remove a method using -= operator
//        notifier -= SendSMS;
//        notifier("Payment received");

//        // Output:
//        // Email: Payment received
//        // Log: Payment received



//    }
//}









        //Pooja p = new Pooja();
        //p.Name = "radha";
        //p.Diaplay();

        //BankAcount BA = new BankAcount();
        // BA.Deposite(250);
        //decimal bal = BA.GetBalance();
        //Persion persion = new Persion(1);
        //persion.Name = "Jone";
        //persion.age = 23;


        //var 




        /*string s1 = "Hello";
        string s2 = s1;
        Console.WriteLine(s1);
        s2 = "Pooja";
        Console.WriteLine(s2);

        /*//******value type example*******

        int a = 10;
        int b = a; //Crate copy of a

        b = 20; //only b changes
        Console.WriteLine(a);
        Console.WriteLine(b);
        */
    

   


        /*int n = 5;

        for (int i = 1; i <= n; i++)
        {
            // Print spaces
            for (int s = 1; s <= n - i; s++)
            {
                Console.Write(" ");
            }

            // Print stars
            for (int star = 1; star <= 2 * i - 1; star++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }
        */

        /* //**********reverse the string *********
         string str = "Dnyadeo kale";
         string rev = " ";
         for(int i= str.Length-1; i>=0;i--)
         {
             rev += str[i];
         }
         Console.WriteLine(rev);

         /* //Count vowels and consonants

          string str = "Hello World";
          int vowels = 0, consonants = 0;
          foreach (char c in str.ToLower())
          {
              if ("aeiou".Contains(c)) vowels++;
              else if (Char.IsLetter(c)) consonants++;
          }
          Console.WriteLine($"Vowels: {vowels}, Consonants: {consonants}");
         */
        /*
         * //Find largest and smallest in array
        int[] Arry = { 12, 34,34, 60, 77, 55, 43 };
        int max = Arry.Max();
        int min = Arry.Min();
        Console.WriteLine($"Max is ={max},Min is = {min}");
        //Reverser array order
        Array.Reverse(Arry);
        Console.WriteLine(string.Join(",", Arry));

        //sorting the array
        Array.Sort(Arry);
        Console.WriteLine(string.Join(",",Arry));

        //Remove the duplicat from the array
        var distinct = Arry.Distinct().ToArray();
        Console.WriteLine(string.Join(",",distinct));
      */

        /*
         * //To check given nuber is prime or not
        Console.WriteLine("Please Entre the Numbr");
        int num = Convert.ToInt32(Console.ReadLine());
        int count = 0;
        for(int i = 1;i <= num; i++)
        {
           if(num%i == 0)
            {
                count++;
            }
        }
        if(count == 2)
        {
            Console.WriteLine("Prime Number");
        }
        else
        {
            Console.WriteLine("Not prime");
        }

        */
        /*
         //****to check string is palidom or not*******
        Console.WriteLine("please Entre the string ");
        string str = Console.ReadLine();
        str =str.ToLower();

        string rev = "";
        for(int i = str.Length - 1; i >= 0; i--)
        {
            rev = rev + str[i];
        }
        Console.WriteLine(str == rev ? "Palidrom" : "Not Not Palindrome");


        */



        /*// *******Check palindrome number*********

        int num = 12134, rev = 0, temp = num;
        while(num >0)
        {
            int rem = num % 10;
            rev = rev * 10 + rem;
            num = num / 10;

        }
        Console.WriteLine("Reversed number:" + rev);
        if (rev == temp)
        {
            Console.WriteLine("The number is palindrome");
        }
        else
        {
            Console.WriteLine("The number is not palindrome");
        } */

        /* *****to revesed the given nuber*******

         int num = 12345, rev = 0;
         while(num > 0)
         {
             int rem = num % 10;
             rev = rev * 10 + rem;
             num = num / 10;
         }
         Console.WriteLine("Reversd nuber:" + rev);


        /* *********Fibonacci series**********
         int n = 10, a = 0, b = 1, C;
         for(int i =2; i<n;i++)
         {
             C = a + b;
             Console.WriteLine(C +" ");
             a = b;
             b = C;
         }










         /* *********Factorial of a number***********
           Console.WriteLine("Please entre the nuber to calculate factorial");
           int n = Convert.ToInt32(Console.ReadLine());
           int fact = 1;
           for(int i =1;i <=n;i++)
           {
               fact = fact * i;
           }
           Console.WriteLine($"Fcatorial of the  {n} is {fact}");




          /*
           *******Sum of N numbers***********

           int n = 20, sum = 0;
           for(int i = 1;i <=n; i++)
           {
               sum += i;
           }
           Console.WriteLine("Sum = " + sum);

           */

        /* ****** Print numbers from 1 to N***********
        int n = 100;

        for(int i = 1;i<=n;i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i + "This is even number");
            }
            else
                Console.WriteLine(i + "this odd nuber");

        }
        */
    
